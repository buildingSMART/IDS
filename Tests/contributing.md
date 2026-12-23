# Contributing test cases

Test cases in this folder are decoupled into three parts, linked together by [test-suite.json](test-suite.json) (validated against [test-suite.schema.json](test-suite.schema.json)):

1. **IDS specifications** — generated programmatically from [ids-definitions.md](ids-definitions.md) into semantic, prefix-free `.ids` files (e.g. `attribute/required_name.ids`).
2. **IFC test models** — generated programmatically across valid IFC schemas (`IFC2X3`, `IFC4`, `IFC4X3_ADD2`) by the fluent IFC generator in `RepositoryAutomation/IfcGenerator/` into semantic, prefix-free `.ifc` files (e.g. `shared/wall_minimal.IFC4.ifc`).
3. **Expected outcomes** — declared in [test-suite.json](test-suite.json), pairing an IDS file with an IFC model and expected outcome (`pass`, `fail`, `not_applicable`, or `invalid_ids`), optionally scoped per IFC schema.

If possible, contributions to the test suite should come as a Pull Request.

> **Instrumenting a test runner / certification harness?** See [certification.md](certification.md) for the `test-suite.json` resolution rules, `ifcVersion` scoping, expected-outcome semantics, and reference pseudocode.

---

## 1. Authoring IDS specifications (`ids-definitions.md`)

A documentation script snippet looks like the following:

```` text
### Logical attribute LayerOn

An optional (but welcome) description of the rationale of the test.

``` ids attribute/logical_attribute_layer_on.ids
Logical attribute LayerOn
IFC4
Entity: ''IFCPRESENTATIONLAYERWITHSTYLE''
Requirements:
Attribute: ''LayerOn''
```
````

> **Naming convention**: `.ids` and `.ifc` filenames must use semantic, outcome-free names (no `pass-`, `fail-`, or `invalid-` prefixes). Expected outcomes live in [test-suite.json](test-suite.json), allowing a single IDS specification or IFC model to be reused across multiple pass/fail/not-applicable tests.

Each code block commencing with ```` ``` ids ```` followed by a relative `.ids` path will be converted into an IDS XML file. The syntax within the [fenced code block](https://docs.github.com/en/get-started/writing-on-github/working-with-advanced-formatting/creating-and-highlighting-code-blocks#fenced-code-blocks) is:

### Title

The first line is always interpreted as the title of the IDS and the name of the specification included. This is a required line.

### Schemas

If the following line is a sequence of `IFC2X3`, `IFC4`, and `IFC4X3_ADD2` tokens, in any order, it defines the `ifcVersion` schemas for the specification.
This line is optional; when omitted, the default schemas of the IDS are `IFC2X3 IFC4 IFC4X3_ADD2`. Note that capitalization matters.

### Applicability cardinality

If the following line is one of `Optional`, `Required`, or `Prohibited`, it defines the cardinality for the applicability of the IDS.
This line is optional; when omitted, the default cardinality is `Required`. Capitalization matters.

### Applicability facets

Each subsequent line is interpreted as an applicability facet until the `Requirements:` token is encountered.

### Requirements facets

Once `Requirements:` has been found, each subsequent line is interpreted as a requirement facet.

---

## 2. Authoring IFC test models (`RepositoryAutomation/IfcGenerator`)

All canonical IFC models are generated deterministically from C# fixtures built on `Xbim.Essentials` (`Xbim.Ifc.Fluent` + `MemoryModel`) with stable GUIDs, fixed timestamps, portable `FILE_NAME` headers, and built-in `AssertValid` checks.

### Project layout

- `RepositoryAutomation/IfcGenerator/Fixtures/` — Theme-organized fixture classes (`AttributeFixtures.cs`, `ClassificationFixtures.cs`, `EntityFixtures.cs`, `IdsFixtures.cs`, `MaterialFixtures.cs`, `PartOfFixtures.cs`, `PropertyFixtures.cs`, `RestrictionFixtures.cs`, `SharedFixtures.cs`, `ToleranceFixtures.cs`), registered in `Program.cs`.
- `RepositoryAutomation/IfcGenerator/XbimFluentExtensions/` — Pure, schema-aware fluent extensions (`SpatialExtensions`, `RelationshipExtensions`, `PropertyExtensions`, `MaterialExtensions`, `ClassificationExtensions`) with no test-harness dependencies.
- `RepositoryAutomation/IfcGenerator/VariantExtensions/` — Choice-point helpers (`VariantEntityExtensions`, `VariantPropertyExtensions`, `VariantMaterialExtensions`, `VariantClassificationExtensions`) that preserve exact 1:1 defaults when `ExpandVariations = false` and expand combinatorial IFC variations (e.g. `direct` vs `via_type`, `unset` vs `notdefined` `PredefinedType`, IFC2X3 vs IFC4+ classification/material structures, `*Usage` wrappers, multi-item sets, STEP21 real-literal and non-ASCII encodings) when `--expand-variations` is enabled.

### Minimal IFC context & conventions

- Use `model.CreateMinimalSpatialStructure()` for standard element fixtures (creates `IfcProject` → `IfcSite` → `IfcBuilding` → `IfcBuildingStorey` with minimal SI units and no 3D geometric representation context).
- Use `model.CreateMinimalProject()` when a test explicitly controls spatial containment, aggregation, nesting, or grouping (such as `partof/` negative tests).
- Use `.WithDefaultPredefinedType(ctx)` on entities with optional `PredefinedType` so the default output preserves `$` and expands `.NOTDEFINED.` under `--expand-variations`.
- Only target schemas where the tested IFC entities/attributes exist (`IFC2X3`, `IFC4`, `IFC4X3_ADD2`). Generated files are written as `<theme>/<stem>.<schema>.ifc` (or `<theme>/<stem>.<variation>.<schema>.ifc` when variations are expanded).

> **Important**: `GenerateIfcModels` only emits `.ifc` files for schemas that are declared in at least one `.ids` file referencing that fixture's `ModelId` in [test-suite.json](test-suite.json) (`fixture.TargetSchemas ∩ ids_schemas`). A registered fixture with no matching entry in `test-suite.json` (or zero overlapping schemas because its referenced `.ids` files have not been generated yet via `CreateTestCases`) will fail `GenerateIfcModels` with an error. Always add the `test-suite.json` entry and run `CreateTestCases` before running `GenerateIfcModels`.

---

## 3. Registering tests in `test-suite.json`

Every `.ids` and `.ifc` file in `Tests/` must be referenced by an entry in [test-suite.json](test-suite.json) — uncovered files or broken references are treated as hard validation errors.

Add an entry under `"tests"` with:

- a unique `"id"`,
- `"ids"` — relative `.ids` path,
- `"ifc"` — logical model stem matching the fixture's `ModelId` (e.g. `"shared/wall_minimal"`, which resolves on disk to `<ifc>.<schema>.ifc` or `<ifc>.<variation>.<schema>.ifc`),
- optional `"description"`, and
- `"outcomes"` — array of `{ "expected": "pass" | "fail" | "not_applicable" | "invalid_ids", "ifcSchema"?: ... }`.

`GenerateIfcModels` automatically intersects each fixture's `TargetSchemas` with the `ifcVersion` schemas declared in its associated `.ids` files, so no separate `"models"` table needs to be maintained in `test-suite.json`.

---

## 4. Build & validation automation

Running the build targets requires the **.NET 8.0 and .NET 9.0 SDKs** (available for Windows, macOS, and Linux).

Run the NUKE build wrapper from any folder inside the repository (paths below are relative to the root):

- **Windows PowerShell**: `.\RepositoryAutomation\build.ps1 <Target>`
- **Windows Command Prompt**: `RepositoryAutomation\build.cmd <Target>`
- **macOS / Linux**: `./RepositoryAutomation/build.sh <Target>`

### Common targets

The targets you need for test-case work are below. [RepositoryAutomation/README.md](../RepositoryAutomation/README.md) documents every target, the console apps and the GitHub workflows.

| Target | Purpose |
| --- | --- |
| `CreateTestCases` | Generates `.ids` files from `ids-definitions.md`, reports any extra/unscripted `.ids` files as HTML diffs, and refreshes [certification-cases.json](certification-cases.json). |
| `GenerateIfcModels` | Generates `.ifc` models for each fixture's `TargetSchemas` intersected with its referencing `.ids` `ifcVersion` schemas, prunes stale out-of-scope `.ifc` files, and runs xBIM `AssertValid` on every file. Pass `--expand-variations` to generate all combinatorial variations. Triggers `UpdateCertificationCases` when done. |
| `UpdateCertificationCases` | Regenerates [certification-cases.json](certification-cases.json), the resolved IDS/IFC/expected triplets described in [certification.md](certification.md). Run it after editing `test-suite.json`. |
| `ValidateTestSuite` | Validates `test-suite.json`, enforces that every `.ids` and `.ifc` file on disk is covered, rejects stale out-of-scope `.ifc` schema files, ensures every executable test matches at least one `.ifc` file in its `.ids` `ifcVersion`, and fails if `certification-cases.json` is out of date. |
| `AuditAllIdsFiles` | Runs `ValidateTestSuite`, IDS XML auditing, and invalid-IDS verification (also executed on every PR by `.github/workflows/check-test-cases.yml`). |

Example full local workflow after adding or editing a test case:

```powershell
.\RepositoryAutomation\build.ps1 CreateTestCases
.\RepositoryAutomation\build.ps1 GenerateIfcModels
.\RepositoryAutomation\build.ps1 AuditAllIdsFiles
```

### Converting an existing `.ids` file to `ids-definitions.md` syntax

If you drop an unscripted `.ids` file into a theme subfolder and run `CreateTestCases`, the output prints an `Extra IDS report generated:` HTML file containing the converted scripting syntax and any diff against your original `.ids`, which you can paste into [ids-definitions.md](ids-definitions.md).

---

## 5. On-demand buildingSMART IFC validation (`ifc-gherkin-rules`)

In addition to xBIM's built-in `AssertValid`, generated `.ifc` files can be validated against the official [buildingSMART/ifc-gherkin-rules](https://github.com/buildingSMART/ifc-gherkin-rules) (used by `validate.buildingsmart.org`):

- **On GitHub Actions**: Manually trigger the **validate-ifc-bsi** workflow (`.github/workflows/validate-ifc-bsi.yml`) from the **Actions** tab, choosing a `theme` (or `all`), `schema`, `rule_type`, and optional `expand_variations`. A grouped Markdown report with clickable links to each bSI rule definition is published to the workflow summary and uploaded as an artifact.
- **Locally** (requires [`uv`](https://docs.astral.sh/uv/)):

  ```powershell
  git clone --depth 1 --recurse-submodules https://github.com/buildingSMART/ifc-gherkin-rules.git /tmp/ifc-gherkin-rules
  uv run --python 3.12 --with-requirements /tmp/ifc-gherkin-rules/requirements.txt --with ifcopenshell `
    python RepositoryAutomation/scripts/validate_bsi_ifc.py `
      --rules-dir /tmp/ifc-gherkin-rules `
      --filter "classification/*" `
      --output-md bsi-validation-report.md
  ```
