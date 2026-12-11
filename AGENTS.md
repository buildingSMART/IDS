# Instructions for AI Agents

## Project Context

This is buildingSMART International's **Information Delivery Specification (IDS)** repository. IDS is an XML-based standard for expressing computer-interpretable information requirements for IFC models. This repository maintains the IDS XSD, user and implementer documentation, examples, conformance test cases, and repository automation.

Before making changes, read [README.md](./README.md), the [Contributing Guidelines](./.github/CONTRIBUTING.md), particularly [AI-Assisted Contributions](./.github/CONTRIBUTING.md#ai-assisted-contributions), and the [Branching Policy](./.github/BRANCHING.md). Follow the [Code of Conduct](./.github/CODE_OF_CONDUCT.md) and [License](./LICENSE.md).

The documented development branch is `development`; maintained version branches use names such as `ver/1.1.x`, and official releases are identified by tags. Confirm the actual target branch and schema version before making version-specific changes. Follow the repository's Semantic Versioning policy for IDS releases, and distinguish development proposals from approved releases. Do not infer the release status from the XSD version alone.

## Repository Layout and Sources

- [Schema/ids.xsd](./Schema/ids.xsd): the editable IDS XML Schema, including element structure, types, constraints, namespaces, and version metadata.
- [Documentation/UserManual](./Documentation/UserManual): explanations and guidance for IDS users, including graphics.
- [Documentation/ImplementersDocumentation](./Documentation/ImplementersDocumentation): implementation behaviour, data types, tolerances, and IFC mappings. Start with the [developer guide](./Documentation/ImplementersDocumentation/developer-guide.md).
- [Examples](./Examples): example IDS content.
- [Tests](./Tests): IDS/IFC test pairs grouped by topic, including entity, attribute, property, classification, material, part-of, restrictions, and tolerance.
- [Tests/scripts.md](./Tests/scripts.md): documented test definitions used to generate IDS test files. Read [Tests/contributing.md](./Tests/contributing.md) before adding or modifying cases.
- [RepositoryAutomation](./RepositoryAutomation): .NET/NUKE build targets, IDS auditing integration, and schema/test-case generation code.
- `.github/workflows/`: repository workflows, including the IDS audit workflow.

Preserve directory capitalization in paths and links. Some existing documentation and automation still refer to former locations under `Documentation/`; inspect the actual files and code rather than repeating those paths in new guidance.

## General Principles

- Make minimal, focused changes and preserve useful existing content. Avoid unrelated refactoring, formatting churn, or dependencies.
- Keep the XSD, implementation guidance, user documentation, examples, and test expectations consistent for the target IDS version.
- Preserve interoperability and compatibility with standard-compliant IDS producers and checkers. Do not introduce proprietary extensions or vendor-specific interpretations.
- Distinguish editorial corrections from changes to normative behaviour. A wording or test-expectation change can alter the meaning of the standard even if the XSD is unchanged.
- Do not independently redefine IDS or IFC semantics. Explain ambiguities and proposed normative changes for maintainer review.

## Schema and Semantic Changes

- Edit `Schema/ids.xsd` as the schema source. Preserve XML namespaces, element names, `xs:sequence` ordering, restrictions, and version identifiers unless the requested change requires altering them.
- Review changes to applicability separately from changes to requirements. Check specification cardinality and facet cardinality against the target version's documentation and tests; do not assume they are interchangeable.
- Consider all affected facets: entity, attribute, property, classification, material, and part-of. Check IFC-version-specific behaviour, occurrence/type relationships, data types, restrictions, units, and numeric tolerances where relevant.
- Consult [DataTypes.md](./Documentation/ImplementersDocumentation/DataTypes.md), [tolerance.md](./Documentation/ImplementersDocumentation/tolerance.md), and the relevant test cases before changing value comparisons or restrictions. Do not substitute a programming language's regex or numeric behaviour for the documented IDS behaviour.
- Distinguish three checks: XML/XSD conformance, IDS content validity established by auditing, and satisfaction of IDS requirements by an IFC model. Passing one does not establish the others.
- Update affected documentation and examples, and add or adjust focused conformance cases for behavioural changes. Explain compatibility effects and the intended expected results.
- Preserve information when reading and writing IDS documents; do not silently discard fields or repair invalid input without making the recovery explicit.

## Test Cases and Generated Files

- Follow `Tests/contributing.md` and the conventions in `Tests/scripts.md`. A test contribution should include its documented definition and a minimal matching IFC fixture where applicable.
- Preserve the meaning of test prefixes: `pass-` means the model satisfies the requirements, `fail-` means at least one requirement fails, and `invalid-` denotes an invalid IDS according to the audit conventions. A failing IFC check is not automatically an invalid IDS.
- Keep test filenames, IDS definitions, IFC fixtures, and documented expectations aligned. Preserve explicit IFC schema tokens such as `IFC2X3`, `IFC4`, and `IFC4X3_ADD2`.
- Update the documented source definitions and regenerate IDS fixtures using the repository's generator when applicable. Do not change generated IDS files alone and leave `Tests/scripts.md` inconsistent.
- Schema-derived C# output such as `RepositoryAutomation/SchemaProject/ids.cs` is generated by the build targets. Fix the XSD or generation logic rather than hand-editing generated output as a lasting solution.
- Review generated diffs for unintended changes. Never change expected outcomes, weaken checks, or remove negative cases solely to make validation pass.

## Validation and Tooling

Use the checked-out [audit workflow](./.github/workflows/check-test-cases.yml), [build targets](./RepositoryAutomation/build/Build.cs), and project files as the reference for commands and dependencies.

The current workflow invokes `./RepositoryAutomation/build.cmd AuditAllIdsFiles` from the repository root. For local use, invoke the platform wrapper from `RepositoryAutomation/`:

| Task | PowerShell | Bash |
| --- | --- | --- |
| Audit IDS files | `./build.ps1 AuditAllIdsFiles` | `./build.sh AuditAllIdsFiles` |
| Generate test cases | `./build.ps1 CreateTestCases` | `./build.sh CreateTestCases` |
| Generate and compile schema code | `./build.ps1 CompileSchemaProject` | `./build.sh CompileSchemaProject` |

These targets can restore tools and packages, and generation targets modify files. Inspect the target and working tree before running them. Use the SDK/runtime requirements in the checked-out project files: currently the NUKE build project targets `net9.0` and `SchemaProject` targets `net8.0`. The .NET 6 guidance in `Tests/contributing.md` is older than these project settings.

**Check input paths before relying on results.** In the current code, audit targets reference `Documentation/Examples` and `Documentation/ImplementersDocumentation/TestCases`, and the test generator also searches for the latter path. The repository now contains root-level `Examples/` and `Tests/`. Verify that the selected target processes the intended files. If stale paths prevent that, report the limitation and fix them only when within task scope; do not claim a successful audit or generation based on empty or missing input directories.

- For documentation-only changes, check links, referenced definitions, and consistency with the target IDS version. Use `.markdownlint.json` when running Markdown linting.
- For XSD changes, check schema validity, affected IDS examples, auditing behaviour, and generated schema code as appropriate.
- For test-case changes, check source/fixture consistency and the expected pass, fail, or invalid outcome. IDS auditing alone does not execute IFC-model conformance checks; identify the checker and version when reporting such results.
- For automation changes, run the affected targets against real inputs and verify their outputs and failure handling.
- Report exactly what ran, what files it covered, and any failures or missing dependencies. Do not claim full conformance or successful validation from a command that did not exercise the relevant content.

## Documentation and Naming

- Write in English using clear, precise buildingSMART terminology. Distinguish normative requirements, informative explanations, recommendations, and implementation limitations.
- Use `buildingSMART`, `bSI`, `openBIM`, `IDS`, `IFC`, and `bSDD` with their official capitalization where relevant.
- In prose, use a space between a standard and its version, such as `IDS 1.0.0` or `IFC 4.3`. Preserve exact XML names, namespace URIs, schema tokens, filenames, and identifiers in code and examples.
- Follow the existing Markdown structure and preserve fenced `ids` blocks used by test generation.
- Cite the relevant repository definition, test, issue, or versioned specification when explaining semantic changes. If sources conflict, describe the conflict rather than silently choosing a new interpretation.

## Security and Data Protection

- Never expose secrets, credentials, tokens, or confidential information.
- Treat external IDS/XML documents, IFC models, and user input as potentially untrusted. Avoid introducing unsafe XML parsing or unneeded external resource access.
- Do not upload repository contents or user models to external services unless explicitly authorised.
- Follow the private vulnerability reporting process in [SECURITY.md](./.github/SECURITY.md).

## Contributions and Pull Requests

- Follow the contribution and branching policies, including issue references, the CLA process, and human review.
- Explain the problem and resulting behaviour, identify the target IDS version, and distinguish editorial, schema, semantic, test, and automation changes.
- Describe validation performed, compatibility effects, and unresolved decisions requiring maintainer input.
- Disclose substantial AI assistance in the pull request. Human contributors must review, understand, test, and verify the work; AI tools must not be listed as authors, co-authors, or signatories.
- Do not merge pull requests, publish releases, change release identifiers, or make other consequential repository changes without explicit authorisation.

## When in Doubt

Consult the target branch's XSD, implementer documentation, test definitions, and automation. If they disagree or a change could alter IDS semantics or IFC interoperability, explain the uncertainty and seek maintainer clarification before proceeding with that change.

The objective is a consistent, interoperable IDS specification with clear requirements and reliable conformance evidence.
