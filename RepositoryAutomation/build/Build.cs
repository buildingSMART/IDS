using Nuke.Common;
using Nuke.Common.IO;
using Nuke.Common.Tooling;
using Nuke.Common.Tools.DotNet;
using Octokit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Text.RegularExpressions;

class Build : NukeBuild
{
	public static int Main() => Execute<Build>(x => x.AuditAllIdsFiles);

	[Parameter("Configuration to build - Default is 'Debug' (local) or 'Release' (server)")]
	private readonly Configuration Configuration = IsLocalBuild ? Configuration.Debug : Configuration.Release;

	[Parameter("Expand combinatorial IFC modeling variations - Default is false")]
	private readonly bool ExpandVariations = false;

	private Tool IdsTool => ToolResolver.GetNuGetTool("ids-tool.CommandLine", "tools/net8.0/any/ids-tool.dll");

	private Tool SchemaTool => ToolResolver.GetNuGetTool("dotnet-xscgen", "tools/net8.0/any/xscgen.dll");

	static AbsolutePath SchemaProjectFolder { get; } = RepositoryRootDirectory / "RepositoryAutomation" / "SchemaProject";
	static AbsolutePath SchemaProjectFileName { get; } = SchemaProjectFolder / "SchemaProject.csproj";
	static AbsolutePath IfcGeneratorProjectFileName { get; } = RepositoryRootDirectory / "RepositoryAutomation" / "IfcGenerator" / "IfcGenerator.csproj";

	static AbsolutePath RepositoryRootDirectory
	{
		get
		{
			AbsolutePath tmp = RootDirectory;
			while (tmp != null)
			{
				var p = tmp / "RepositoryAutomation";
				if (p.Exists("*directory"))
					return tmp;
				tmp = tmp.Parent;
			}
			// fall back on root directory if not found.
			return RootDirectory;
		}
	}

	/// <summary>
	/// Produces c# IDS schema files starting from the XSD format.
	/// The tool is deployed by the annotated <see cref="SchemaTool"/>.
	/// The schema is loaded from the repository to ensure internal coherence.
	/// </summary>
	Target CleanSchemaProject => _ => _
		.AssuredAfterFailure()
		.Executes(() =>
		{
			// ======= Preparing IDS Schema
			Console.WriteLine($"RepositoryRootDirectory is {RepositoryRootDirectory}");

			// development samples
			var schemaFile = RepositoryRootDirectory / "Schema" / "ids.xsd";
			var schemaContent = File.ReadAllText(schemaFile);

			// min/max cardinality hack
			// we replace the xs version with our own added at the bottom of the schema
			//
			schemaContent = schemaContent.Replace("</xs:schema>", $"{cardinalityHack}\r\n</xs:schema>"); // add our own implementation
			schemaContent = schemaContent.Replace( // point to our implementation instead of xs
				"""<xs:attributeGroup ref="xs:occurs"/>""",
				"""<xs:attributeGroup ref="ids:minmaxAttributesGroup"/>"""
				);

			// replace xs:restriction type with xs:int type to allow XSD processing
			//
			// Later in the code we fix the generated csharp to use restriction instead of the int.
			//
			schemaContent = schemaContent.Replace(
				"xs:element ref=\"xs:restriction\"",
				"xs:element name=\"restriction\" type=\"xs:int\""
				);

			// remove schema imports that are not required
			//
			foreach (var schemaString in RemoveSchemas)
				schemaContent = schemaContent.Replace(schemaString, "");

			// we save the modified version of the schema to a temp file
			//
			var hackedSchemaFileName = Path.ChangeExtension(schemaFile, ".ren.xsd");
			using (var fixedSchemaFile = File.CreateText(hackedSchemaFileName))
			{
				fixedSchemaFile.Write(schemaContent);
			}

			// run dotnet-xscgen against the hacked schema file 
			//
			var arguments = $"\"{hackedSchemaFileName}\" --verbose --netCore --order --nullable --nullableReferenceAttributes --output=\"{SchemaProjectFolder}\"";
			SchemaTool(arguments);

			// the hacked file can be deleted (it was temporary)
			//
			File.Delete(hackedSchemaFileName);

			// fix the generated csharp to use restriction instead of the int (see above)
			//
			var csSchemaFile = SchemaProjectFolder / "ids.cs";
			var csSource = "#nullable enable" + Environment.NewLine + File.ReadAllText(csSchemaFile);
			csSource = csSource.Replace("public int RestrictionValue {", "public Restriction? RestrictionValue {");
			csSource = csSource.Replace(
				"XmlElementAttribute(\"restriction\", Order=1",
				"XmlElementAttribute(\"restriction\", Order=1, Namespace = \"http://www.w3.org/2001/XMLSchema\""
				);
			csSource = csSource.Replace(
				"System.Nullable<int> Restriction",
				"Restriction? Restriction"
				);
			csSource = csSource.Replace(
				"this.RestrictionValue = value.GetValueOrDefault();",
				"this.RestrictionValue = value;"
				);
			csSource = csSource.Replace(
				"this.RestrictionValueSpecified = value.HasValue;",
				"this.RestrictionValueSpecified = value is not null;"
				);
			File.WriteAllText(csSchemaFile, csSource);
		});

	string[] RemoveSchemas = new[]
	{
		"""<xs:import namespace="http://www.w3.org/2001/XMLSchema" schemaLocation="http://www.w3.org/2001/XMLSchema.xsd"/>""",
		"""<xs:import namespace="http://www.w3.org/2001/XMLSchema-instance" schemaLocation="http://www.w3.org/2001/XMLSchema-instance"/>""",
	};


	const string cardinalityHack = """
			<!--  cardinalityHack to remove xs elements -->
			<xs:simpleType name="allNNI">
				<xs:annotation>
					<xs:documentation>for maxOccurs</xs:documentation>
				</xs:annotation>
				<xs:union memberTypes="xs:nonNegativeInteger">
					<xs:simpleType>
						<xs:restriction base="xs:NMTOKEN">
							<xs:enumeration value="unbounded"/>
						</xs:restriction>
					</xs:simpleType>
				</xs:union>
			</xs:simpleType>

			<xs:attributeGroup name="minmaxAttributesGroup">
				<xs:attribute name="minOccurs" type="xs:nonNegativeInteger" default="1"/>
				<xs:attribute name="maxOccurs" type="ids:allNNI" default="1"/>
			</xs:attributeGroup>
		""";

	Target CompileSchemaProject => _ => _
		.DependsOn(CleanSchemaProject)
		.Executes(() =>
		{
			DotNetTasks.DotNetBuild(s => s
				.SetProjectFile(SchemaProjectFileName).SetConfiguration("Release")
			);
		});

	Target CreateTestCases => _ => _
		.DependsOn(CleanSchemaProject)
		.Executes(() =>
		{
			DotNetTasks.DotNetRun(s => s
				.SetProjectFile(SchemaProjectFileName)
				.SetConfiguration("Release")
				.EnableNoLaunchProfile()
			);
		});

	// private string IdsToolPath => Path.GetDirectoryName(ToolPathResolver.Get ("ids-tool.CommandLine", "tools/net8.0/ids-tool.dll"));

	/// <summary>
	/// Audits the validity of development folder in the repository, using ids-tool.
	/// The tool is deployed by the annotated <see cref="IdsTool"/>.
	/// The schema is loaded from the repository to ensure internal coherence.
	/// </summary>
	Target AuditExamples => _ => _
		.AssuredAfterFailure()
		.Executes(() =>
		{
			// development samples
			var schemaFile = RepositoryRootDirectory / "Schema" / "ids.xsd";
			var inputFolder = RepositoryRootDirectory / "Examples";
			ArgumentStringHandler arguments = $"audit \"{inputFolder}\" -x \"{schemaFile}\"";
			IdsTool.Invoke(arguments);
		});

	static AbsolutePath TestCasesFolder => RepositoryRootDirectory / "Tests";

	private static List<string> GetInvalidIdsRelativePathsFromTestSuite()
	{
		var testSuiteFile = TestCasesFolder / "test-suite.json";
		if (!File.Exists(testSuiteFile))
			throw new FileNotFoundException($"Test suite file not found at {testSuiteFile}");

		using var doc = JsonDocument.Parse(File.ReadAllText(testSuiteFile));
		var invalidIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		if (doc.RootElement.TryGetProperty("tests", out var tests))
		{
			foreach (var test in tests.EnumerateArray())
			{
				if (!test.TryGetProperty("ids", out var idsProp) || !test.TryGetProperty("outcomes", out var outcomesProp))
					continue;

				var idsRelPath = idsProp.GetString();
				if (string.IsNullOrWhiteSpace(idsRelPath))
					continue;

				foreach (var outcome in outcomesProp.EnumerateArray())
				{
					if (outcome.TryGetProperty("expected", out var expProp) &&
						string.Equals(expProp.GetString(), "invalid_ids", StringComparison.Ordinal))
					{
						invalidIds.Add(idsRelPath);
						break;
					}
				}
			}
		}

		return invalidIds.OrderBy(p => p, StringComparer.Ordinal).ToList();
	}

	/// <summary>
	/// Audits the validity of Tests folder in the repository, using ids-tool.
	/// Invalid IDS files are identified from test-suite.json rather than filename prefixes.
	/// </summary>
	Target AuditDocTestCases => _ => _
		.AssuredAfterFailure()
		.Executes(() =>
		{
			var schemaFile = RepositoryRootDirectory / "Schema" / "ids.xsd";
			var inputFolder = TestCasesFolder;
			var invalidIds = GetInvalidIdsRelativePathsFromTestSuite();

			// Build a regex matching the exact relative paths of test-suite-declared invalid IDS files
			var omitPattern = string.Join("|", invalidIds.Select(relPath =>
			{
				var parts = relPath.Split('/', '\\').Select(Regex.Escape);
				return string.Join(@"[\\/]", parts) + "$";
			}));

			if (string.IsNullOrEmpty(omitPattern))
				IdsTool($"audit \"{inputFolder}\" -x \"{schemaFile}\"");
			else
				IdsTool($"audit \"{inputFolder}\" --omitContentAuditPattern \"{omitPattern}\" -x \"{schemaFile}\"");
		});

	/// <summary>
	/// Verifies that every IDS file marked with expected "invalid_ids" in test-suite.json fails ids-tool content audit with exit code 16.
	/// </summary>
	Target TestAccurateInvalid => _ => _
		.AssuredAfterFailure()
		.Executes(() =>
		{
			var schemaFile = RepositoryRootDirectory / "Schema" / "ids.xsd";
			var invalidIds = GetInvalidIdsRelativePathsFromTestSuite();

			foreach (var relPath in invalidIds)
			{
				var invalidFile = TestCasesFolder / relPath;
				if (!File.Exists(invalidFile))
					throw new FileNotFoundException($"test-suite.json references missing invalid IDS file: {invalidFile}");

				Console.WriteLine(invalidFile);
				ArgumentStringHandler arguments = $"audit \"{invalidFile}\" -x \"{schemaFile}\"";
				var failedAsExpected = false;
				try
				{
					IdsTool(arguments);
				}
				catch (ProcessException ex)
				{
					if (ex.ExitCode != 16)
						throw new Exception($"Unexpected exit code {ex.ExitCode} for {relPath} (expected 16).", ex);
					failedAsExpected = true;
				}

				if (!failedAsExpected)
					throw new Exception($"Expected audit failure (exit code 16) for invalid IDS '{relPath}', but ids-tool succeeded.");
			}
		});

	/// <summary>
	/// Generates deterministic multi-schema IFC test fixtures via IfcGenerator (Xbim.Essentials FluentModelBuilder).
	/// </summary>
	Target GenerateIfcModels => _ => _
		.Triggers(UpdateCertificationCases)
		.Executes(() =>
		{
			DotNetTasks.DotNetRun(s =>
			{
				var cfg = s
					.SetProjectFile(IfcGeneratorProjectFileName)
					.SetConfiguration("Release")
					.EnableNoLaunchProfile();
				return ExpandVariations ? cfg.SetApplicationArguments("--expand-variations") : cfg;
			});
		});

	/// <summary>
	/// Regenerates TestCases/certification-cases.json: the flat list of (IDS file, IFC file, expected outcome) triplets
	/// resolved from test-suite.json and the files on disk, following the rules in certification.md.
	/// Triggered automatically after <see cref="GenerateIfcModels"/>; <see cref="CreateTestCases"/> also refreshes it.
	/// Run it manually after editing test-suite.json.
	/// </summary>
	Target UpdateCertificationCases => _ => _
		.DependsOn(CleanSchemaProject)
		.Executes(() =>
		{
			DotNetTasks.DotNetRun(s => s
				.SetProjectFile(SchemaProjectFileName)
				.SetConfiguration("Release")
				.EnableNoLaunchProfile()
				.SetApplicationArguments("--update-certification-cases")
			);
		});

	/// <summary>
	/// Validates test-suite.json references, STEP FILE_SCHEMA headers, outcome rules, ensures no uncovered IDS or IFC files exist,
	/// and that certification-cases.json is up to date.
	/// </summary>
	Target ValidateTestSuite => _ => _
		.AssuredAfterFailure()
		.DependsOn(CleanSchemaProject)
		.Executes(() =>
		{
			DotNetTasks.DotNetRun(s => s
				.SetProjectFile(SchemaProjectFileName)
				.SetConfiguration("Release")
				.EnableNoLaunchProfile()
				.SetApplicationArguments("--validate-only")
			);
		});

	/// <summary>
	/// Perform all quality assurance of published IDS files; this is the one invoked by default
	/// </summary>
	Target AuditAllIdsFiles => _ => _
		.AssuredAfterFailure()
		.DependsOn(ValidateTestSuite)
		.DependsOn(AuditDocTestCases)
		.DependsOn(AuditExamples)
		.DependsOn(TestAccurateInvalid)
		.Executes(() =>
		{
			Console.WriteLine("This is an utility target that launches all available IDS auditing targets.");
		});
}
