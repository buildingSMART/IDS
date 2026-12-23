# Repository automation

This folder holds the tooling that generates, validates and audits the IDS test cases in [Tests/](../Tests). For how to write a test case, see [contributing.md](../Tests/contributing.md). For how implementers consume the test suite, see [certification.md](../Tests/certification.md).

## Contents

| Path | What it is |
| --- | --- |
| [build/](build) | .NET 9 [NUKE](https://nuke.build) build project. [Build.cs](build/Build.cs) defines every target listed below. |
| `build.ps1`, `build.cmd`, `build.sh` | Wrappers that bootstrap and run the NUKE build. |
| [SchemaProject/](SchemaProject) | .NET 8 console app: generates `.ids` files from `ids-definitions.md`, validates `test-suite.json`, writes `certification-cases.json`. |
| [IfcGenerator/](IfcGenerator) | .NET 8 console app: generates the `.ifc` fixtures with xBIM. One fixture class per theme in `Fixtures/`. |
| [scripts/validate_bsi_ifc.py](scripts/validate_bsi_ifc.py) | Validates generated `.ifc` files against [buildingSMART/ifc-gherkin-rules](https://github.com/buildingSMART/ifc-gherkin-rules). |

## Running targets

Requires the .NET 8.0 and .NET 9.0 SDKs. The examples use paths relative to the repository root:

```powershell
.\RepositoryAutomation\build.ps1 <Target>      # Windows PowerShell
RepositoryAutomation\build.cmd <Target>        # Windows Command Prompt
./RepositoryAutomation/build.sh <Target>       # macOS / Linux
```

The scripts can be launched from any folder inside the repository: NUKE finds the root by searching upwards for the `.nuke` folder. From outside the repository, add `--root <path to repository>`.

With no target, `AuditAllIdsFiles` runs. Targets listed as dependencies run first; triggered targets run afterwards.

## Targets

### Generating test data

| Target | Runs | What it does |
| --- | --- | --- |
| `CreateTestCases` | after `CleanSchemaProject` | Regenerates every `.ids` file from the scripts in `ids-definitions.md`. A `.ids` file with no script gets an HTML report next to it with its contents converted to script syntax, ready to paste into `ids-definitions.md`. Then validates `test-suite.json` and rewrites `certification-cases.json`. |
| `GenerateIfcModels` | triggers `UpdateCertificationCases` | Generates the `.ifc` fixtures. Each fixture is written for the schemas in its `TargetSchemas` that are also declared in the `ifcVersion` of an IDS file referencing it. Deletes out-of-scope files and runs xBIM `AssertValid` on every file. Fails if a fixture is not referenced in `test-suite.json`. Pass `--expand-variations` to write every combinatorial variation instead of the baseline files. |
| `UpdateCertificationCases` | after `CleanSchemaProject` | Validates `test-suite.json`, then writes `certification-cases.json`: the IDS file / IFC file / expected outcome triplets defined in certification.md. Run it after editing `test-suite.json`. |

### Validating and auditing

| Target | Runs | What it does |
| --- | --- | --- |
| `ValidateTestSuite` | after `CleanSchemaProject` | Checks `test-suite.json`: every reference resolves, every `.ids` and `.ifc` file is covered by a test, `FILE_SCHEMA` headers match filenames, no `.ifc` file is outside its IDS `ifcVersion`, every executable test has at least one `.ifc` file, and `certification-cases.json` is up to date. |
| `AuditDocTestCases` | | Audits every `.ids` file in TestCases with [ids-tool](https://github.com/buildingSMART/IDS-Audit-tool). Files expected to be `invalid_ids` are only checked against the XSD, not audited for content. |
| `TestAccurateInvalid` | | Checks that ids-tool rejects every `invalid_ids` file with exit code 16. |
| `AuditExamples` | | Audits the `.ids` files in `Examples` with ids-tool. |
| `AuditAllIdsFiles` | after the four targets above | The default target, run on every PR. |

### Maintaining the schema classes

| Target | Runs | What it does |
| --- | --- | --- |
| `CleanSchemaProject` | | Regenerates the C# classes in `SchemaProject/Ids.cs` from `Schema/ids.xsd` using `dotnet-xscgen`. The XSD is patched in a temporary copy first, because xscgen cannot handle its `xs:occurs` and `xs:restriction` references. |
| `CompileSchemaProject` | after `CleanSchemaProject` | Builds SchemaProject. Useful to check that a change to `ids.xsd` still compiles. |

## Typical workflow

After adding or editing a test case:

```powershell
.\RepositoryAutomation\build.ps1 CreateTestCases      # .ids files
.\RepositoryAutomation\build.ps1 GenerateIfcModels    # .ifc files, then certification-cases.json
.\RepositoryAutomation\build.ps1 AuditAllIdsFiles     # what CI will run
```

If only `test-suite.json` changed, `UpdateCertificationCases` replaces the first two steps.

Commit the generated `.ids`, `.ifc` and `certification-cases.json` files with the change. CI regenerates nothing; it fails if they are out of date.

## Running the console apps directly

The targets wrap `dotnet run`. To debug, run the projects directly. Both find the TestCases folder by searching upwards from the working directory, so run them from inside the repository. The `--project` paths below are relative to the repository root.

| Command | Effect |
| --- | --- |
| `dotnet run --project RepositoryAutomation/SchemaProject` | Same as `CreateTestCases`. |
| `... SchemaProject -- --delete-ids-first` | Deletes every `.ids` file before regenerating, so files with no script disappear instead of getting a report. |
| `... SchemaProject -- --validate-only` | Same as `ValidateTestSuite`. |
| `... SchemaProject -- --update-certification-cases` | Same as `UpdateCertificationCases`. |
| `dotnet run --project RepositoryAutomation/IfcGenerator [-- --expand-variations]` | Same as `GenerateIfcModels`, but does not update `certification-cases.json`. |

`SchemaProject/Properties/launchSettings.json` has a debug profile for each SchemaProject option. The direct runs skip `CleanSchemaProject`: if `ids.xsd` changed, run that target first.

## GitHub workflows

| Workflow | Trigger | What it does |
| --- | --- | --- |
| [check-test-cases.yml](../.github/workflows/check-test-cases.yml) | Every PR; pushes to `master`, `development` and release branches; manual | Runs `AuditAllIdsFiles`. |
| [validate-ifc-bsi.yml](../.github/workflows/validate-ifc-bsi.yml) | Manual | Validates the `.ifc` fixtures against buildingSMART's ifc-gherkin-rules, filtered by theme, schema and rule type, optionally after expanding variations. Publishes a Markdown report to the run summary and as an artifact. See [contributing.md](../Tests/contributing.md) section 5 for running it locally. |
| [AI issue review.yml](../.github/workflows/AI%20issue%20review.yml) | Manual, with an issue number | Summarises an issue's discussion with GitHub Copilot, posts the summary as a comment and sets one status label: `consensus reached`, `needs decision` or `solution needed`. Not related to the test cases. |
