#!/usr/bin/env python3
"""
Run buildingSMART ifc-gherkin-rules validation locally or in CI against generated IFC test cases.

Usage (with uv):
    uv run --with-requirements <ifc-gherkin-rules>/requirements.txt --with ifcopenshell \
        python RepositoryAutomation/scripts/validate_bsi_ifc.py \
        --rules-dir <path-to-ifc-gherkin-rules> \
        --filter "classification/*" \
        --output-md bsi-validation-report.md
"""

from __future__ import annotations

import argparse
import base64
import concurrent.futures
import fnmatch
import html
import json
import os
import re
import subprocess
import sys
import tempfile
from collections import defaultdict
from pathlib import Path
from typing import Any


RULE_TYPE_TAGS = {
    "ALL": [],
    "INFORMAL_PROPOSITION": ["@informal-proposition"],
    "IMPLEMENTER_AGREEMENT": ["@implementer-agreement"],
    "CRITICAL": ["@critical"],
    "INDUSTRY_PRACTICE": ["@industry-practice"],
}


def decode_embedded(element: dict[str, Any], key: str) -> list[Any]:
    entries = element.get(key)
    if not entries:
        return []
    raw = entries[0].get("data", "")
    if not raw:
        return []
    return json.loads(base64.b64decode(raw).decode("utf-8"))


def validate_single_file(
    ifc_path: Path,
    testcases_dir: Path,
    rules_dir: Path,
    rule_type: str,
    max_outcomes: int,
    timeout_seconds: int,
) -> dict[str, Any]:
    rel = ifc_path.relative_to(testcases_dir).as_posix()
    fd, json_path = tempfile.mkstemp(suffix=".json", prefix="bsi_val_")
    os.close(fd)

    cmd = [
        sys.executable,
        "-m",
        "behave",
        "--tags=-disabled",
    ]
    tags = RULE_TYPE_TAGS.get(rule_type, [])
    if tags:
        cmd.append("--tags=" + " and ".join(tags))

    cmd.extend([
        "--define", f"input={ifc_path.resolve()}",
        "--define", "execution_mode=ExecutionMode.TESTING",
        "--define", f"max_outcomes_per_rule={max_outcomes}",
        "--define", "purepythonparser=False",
        "-f", "outcome_embedding_json",
        "-o", json_path,
    ])

    try:
        proc = subprocess.run(
            cmd,
            cwd=str(rules_dir),
            capture_output=True,
            text=True,
            timeout=timeout_seconds,
        )
        with open(json_path, "r", encoding="utf-8") as f:
            content = f.read().strip()

        if not content:
            return {
                "file": rel,
                "status": "runner_error",
                "error": (proc.stderr or proc.stdout or f"behave exited with {proc.returncode}").strip()[:1000],
                "rules": [],
            }

        log = json.loads(content)
        rules: list[dict[str, Any]] = []
        for feature in log:
            feature_name = feature.get("name", "unknown")
            feature_tags = feature.get("tags", [])
            if "disabled" in feature_tags:
                continue
            feature_location = feature.get("location", "").split(":")[0].replace("\\", "/")

            outcomes: list[dict[str, Any]] = []
            errors: list[Any] = []
            for el in feature.get("elements", []):
                # protocol_errors only checks ifc-gherkin-rules' internal unit-test filename conventions;
                # only caught_exceptions represent real runtime errors during rule evaluation.
                errors.extend(decode_embedded(el, "caught_exceptions"))
                outcomes.extend(decode_embedded(el, "validation_outcomes"))

            # Determine feature status for this file using ifc-gherkin-rules severities:
            # ERROR -> fail, WARNING -> warning, EXECUTED -> pass, NOT_APPLICABLE -> not_applicable.
            # Runtime caught_exceptions are tracked separately so they don't obscure real validation findings.
            severities = {
                str(o.get("severity", "")).upper()
                for o in outcomes
            }
            if "ERROR" in severities:
                status = "fail"
            elif "WARNING" in severities:
                status = "warning"
            elif "EXECUTED" in severities or "PASSED" in severities:
                status = "pass"
            elif errors:
                status = "exception"
            else:
                status = "not_applicable"

            rules.append({
                "feature": feature_name,
                "location": feature_location,
                "status": status,
                "outcomes": outcomes,
                "errors": errors,
            })

        return {
            "file": rel,
            "status": "ok",
            "rules": rules,
        }
    except subprocess.TimeoutExpired:
        return {
            "file": rel,
            "status": "timeout",
            "error": f"Timed out after {timeout_seconds}s",
            "rules": [],
        }
    except Exception as exc:
        return {
            "file": rel,
            "status": "runner_error",
            "error": str(exc),
            "rules": [],
        }
    finally:
        if os.path.exists(json_path):
            try:
                os.unlink(json_path)
            except OSError:
                pass


def index_fixture_locations(fixtures_dir: Path, repo_root: Path) -> dict[str, tuple[str, int]]:
    """Map model IDs (e.g. 'classification/wall_overrides_type_classification') to (rel_cs_path, line_no)."""
    index: dict[str, tuple[str, int]] = {}
    if not fixtures_dir.is_dir():
        return index

    pattern = re.compile(r'"([a-z]+/[a-z0-9_]+)"')
    for cs_file in sorted(fixtures_dir.glob("*.cs")):
        rel_cs = cs_file.resolve().relative_to(repo_root.resolve()).as_posix()
        for line_no, line in enumerate(cs_file.read_text(encoding="utf-8").splitlines(), start=1):
            for match in pattern.finditer(line):
                model_id = match.group(1)
                index.setdefault(model_id, (rel_cs, line_no))
    return index


def extract_model_id(rel_ifc_path: str) -> str:
    """Convert 'theme/stem[.variation].SCHEMA.ifc' -> 'theme/stem'."""
    parts = rel_ifc_path.split("/")
    if len(parts) < 2:
        return rel_ifc_path
    theme = parts[0]
    stem = parts[-1].split(".")[0]
    return f"{theme}/{stem}"


def build_markdown_report(
    results: list[dict[str, Any]],
    args: argparse.Namespace,
    fixture_index: dict[str, tuple[str, int]],
) -> str:
    lines: list[str] = []
    lines.append("# buildingSMART IFC Validation Report (`ifc-gherkin-rules`)")
    lines.append("")
    lines.append(f"- **Filter**: `{args.filter}`")
    lines.append(f"- **Schema**: `{args.schema}`")
    lines.append(f"- **Rule Type**: `{args.rule_type}`")
    lines.append(f"- **Files Checked**: **{len(results)}**")

    runner_errors = [r for r in results if r["status"] != "ok"]
    if runner_errors:
        lines.append(f"- **Runner Errors / Timeouts**: **{len(runner_errors)}**")
    lines.append("")

    by_rule: dict[str, dict[str, list[str]]] = defaultdict(
        lambda: {"pass": [], "fail": [], "warning": [], "exception": [], "not_applicable": []}
    )
    rule_locations: dict[str, str] = {}
    sample_messages: dict[str, str] = {}

    for res in results:
        rel = res["file"]
        for rule in res.get("rules", []):
            fname = rule["feature"]
            st = rule["status"]
            by_rule[fname][st].append(rel)
            if rule.get("location") and fname not in rule_locations:
                rule_locations[fname] = rule["location"]
            if st in ("fail", "warning") and fname not in sample_messages:
                matching = [o for o in rule["outcomes"] if str(o.get("severity", "")).upper() in ("ERROR", "WARNING")]
                if matching:
                    o = matching[0]
                    code = o.get("outcome_code", "")
                    exp = o.get("expected")
                    obs = o.get("observed")
                    sample_messages[fname] = f"{code}: expected={exp}, observed={obs}"[:180].replace("|", "/")

    def format_rule_link(name: str) -> str:
        loc = rule_locations.get(name, "")
        if loc:
            url = f"https://github.com/buildingSMART/ifc-gherkin-rules/blob/main/{loc}"
            return f'<a href="{url}" target="_blank" rel="noopener noreferrer"><code>{html.escape(name)}</code></a>'
        return f"`{name}`"

    gh_server = os.environ.get("GITHUB_SERVER_URL", "https://github.com").rstrip("/")
    gh_repo = os.environ.get("GITHUB_REPOSITORY", "")
    gh_ref = os.environ.get("GITHUB_REF_NAME") or os.environ.get("GITHUB_SHA") or ""
    repo_blob_base = f"{gh_server}/{gh_repo}/blob/{gh_ref}" if (gh_repo and gh_ref) else ""

    def format_model_link(rel_ifc: str) -> str:
        if repo_blob_base:
            model_id = extract_model_id(rel_ifc)
            loc = fixture_index.get(model_id)
            if loc:
                rel_cs, line_no = loc
                url = f"{repo_blob_base}/{rel_cs}#L{line_no}"
                return f'<a href="{url}" target="_blank" rel="noopener noreferrer"><code>{html.escape(rel_ifc)}</code></a>'
        return f"`{rel_ifc}`"

    failing_rules = [(n, s) for n, s in sorted(by_rule.items()) if s["fail"]]
    warning_rules = [(n, s) for n, s in sorted(by_rule.items()) if not s["fail"] and s["warning"]]
    passing_rules = [(n, s) for n, s in sorted(by_rule.items()) if not s["fail"] and not s["warning"] and s["pass"]]
    exception_rules = [(n, s) for n, s in sorted(by_rule.items()) if not s["fail"] and not s["warning"] and not s["pass"] and s["exception"]]

    lines.append(
        f"## Summary: {len(failing_rules)} failing rules, {len(warning_rules)} warning rules, "
        f"{len(passing_rules)} passing rules"
        + (f", {len(exception_rules)} rule runner exceptions" if exception_rules else "")
    )
    lines.append("")

    if failing_rules:
        lines.append("### Failing Rules (`ERROR`)")
        lines.append("")
        lines.append("| Rule | Fail | Pass | N/A | Sample Detail | Sample Models (up to 3) |")
        lines.append("| --- | ---: | ---: | ---: | --- | --- |")
        for name, stats in sorted(failing_rules, key=lambda x: -len(x[1]["fail"])):
            affected = stats["fail"]
            sample = ", ".join(format_model_link(m) for m in affected[:3])
            if len(affected) > 3:
                sample += f" *(+{len(affected) - 3} more)*"
            detail = sample_messages.get(name, "")
            lines.append(
                f"| {format_rule_link(name)} | {len(stats['fail'])} | {len(stats['pass'])} | {len(stats['not_applicable'])} | {detail} | {sample} |"
            )
        lines.append("")

    if warning_rules:
        lines.append("### Warning Rules (`WARNING`)")
        lines.append("")
        lines.append("| Rule | Warning | Pass | N/A | Sample Detail | Sample Models (up to 3) |")
        lines.append("| --- | ---: | ---: | ---: | --- | --- |")
        for name, stats in warning_rules:
            sample = ", ".join(format_model_link(m) for m in stats["warning"][:3])
            if len(stats["warning"]) > 3:
                sample += f" *(+{len(stats['warning']) - 3} more)*"
            detail = sample_messages.get(name, "")
            lines.append(
                f"| {format_rule_link(name)} | {len(stats['warning'])} | {len(stats['pass'])} | {len(stats['not_applicable'])} | {detail} | {sample} |"
            )
        lines.append("")

    if passing_rules:
        lines.append("### Passing Rules (`EXECUTED`)")
        lines.append("")
        for name, stats in passing_rules:
            lines.append(f"- {format_rule_link(name)} ({len(stats['pass'])} passed, {len(stats['not_applicable'])} N/A)")
        lines.append("")

    if exception_rules:
        lines.append(f"<details><summary>Rule runner exceptions ({len(exception_rules)} rules)</summary>")
        lines.append("")
        for name, stats in exception_rules:
            lines.append(f"- {format_rule_link(name)} ({len(stats['exception'])} file(s))")
        lines.append("")
        lines.append("</details>")
        lines.append("")

    if runner_errors:
        lines.append("### Runner Errors / Timeouts")
        lines.append("")
        for r in runner_errors[:20]:
            lines.append(f"- `{r['file']}` ({r['status']}): `{r.get('error', '')}`")
        lines.append("")

    return "\n".join(lines) + "\n"


def main() -> int:
    parser = argparse.ArgumentParser(description="Validate generated IFC models using buildingSMART ifc-gherkin-rules.")
    parser.add_argument("--rules-dir", required=True, type=Path, help="Path to cloned buildingSMART/ifc-gherkin-rules repo")
    parser.add_argument(
        "--testcases-dir",
        type=Path,
        default=Path("Tests"),
        help="Path to TestCases directory",
    )
    parser.add_argument("--filter", default="*", help="Glob filter on relative .ifc path (e.g. 'classification/*')")
    parser.add_argument("--schema", default="ALL", choices=["ALL", "IFC2X3", "IFC4", "IFC4X3_ADD2"])
    parser.add_argument("--rule-type", default="ALL", choices=list(RULE_TYPE_TAGS.keys()))
    parser.add_argument("--max-outcomes", type=int, default=5)
    parser.add_argument("--workers", type=int, default=min(4, os.cpu_count() or 2))
    parser.add_argument("--timeout", type=int, default=120, help="Per-file timeout in seconds")
    parser.add_argument("--limit", type=int, default=0, help="Optional cap on number of files to validate (0 = all)")
    parser.add_argument("--output-md", type=Path, default=None)
    parser.add_argument("--output-json", type=Path, default=None)
    args = parser.parse_args()

    if not args.rules_dir.is_dir():
        print(f"Error: rules-dir not found: {args.rules_dir}", file=sys.stderr)
        return 2

    all_ifcs = sorted(args.testcases_dir.rglob("*.ifc"))
    matched: list[Path] = []
    for p in all_ifcs:
        rel = p.relative_to(args.testcases_dir).as_posix()
        if args.filter != "*" and not fnmatch.fnmatch(rel, args.filter):
            continue
        if args.schema != "ALL" and not rel.endswith(f".{args.schema}.ifc"):
            continue
        matched.append(p)

    if args.limit > 0:
        matched = matched[: args.limit]

    print(f"Validating {len(matched)} IFC file(s) with ifc-gherkin-rules (rule_type={args.rule_type}, workers={args.workers})...")
    if not matched:
        print("No matching IFC files found.")
        return 0

    results: list[dict[str, Any]] = []
    with concurrent.futures.ThreadPoolExecutor(max_workers=args.workers) as pool:
        futures = {
            pool.submit(
                validate_single_file,
                p,
                args.testcases_dir,
                args.rules_dir,
                args.rule_type,
                args.max_outcomes,
                args.timeout,
            ): p
            for p in matched
        }
        completed = 0
        for fut in concurrent.futures.as_completed(futures):
            completed += 1
            res = fut.result()
            results.append(res)
            fail_cnt = sum(1 for r in res.get("rules", []) if r["status"] in ("fail", "error"))
            print(f"[{completed}/{len(matched)}] {res['file']} -> status={res['status']}, failing_rules={fail_cnt}")

    results.sort(key=lambda r: r["file"])
    repo_root = Path.cwd()
    fixture_index = index_fixture_locations(repo_root / "RepositoryAutomation" / "IfcGenerator" / "Fixtures", repo_root)
    md = build_markdown_report(results, args, fixture_index)

    if args.output_md:
        args.output_md.parent.mkdir(parents=True, exist_ok=True)
        args.output_md.write_text(md, encoding="utf-8")
        print(f"Markdown report written to {args.output_md}")
    else:
        print("\n" + md)

    if args.output_json:
        args.output_json.parent.mkdir(parents=True, exist_ok=True)
        args.output_json.write_text(json.dumps(results, indent=2), encoding="utf-8")
        print(f"JSON report written to {args.output_json}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
