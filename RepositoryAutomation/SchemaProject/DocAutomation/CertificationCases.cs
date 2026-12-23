using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SchemaProject.DocAutomation
{
	/// <summary>
	/// Expands test-suite.json into the flat list of concrete (IDS file, IFC file, expected outcome) triplets
	/// that a certification runner must execute, applying the resolution rules defined in certification.md.
	/// The result is persisted as certification-cases.json next to test-suite.json.
	/// </summary>
	public class CertificationCases
	{
		public const string FileName = "certification-cases.json";
		public const string SchemaFileName = "certification-cases.schema.json";
		public const string FormatVersion = "1.0";

		private static readonly string[] SchemasOrdered = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };

		private static readonly JsonSerializerOptions SerializerOptions = new()
		{
			WriteIndented = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		};

		[JsonPropertyName("$schema")]
		public string Schema { get; set; } = "./" + SchemaFileName;

		[JsonPropertyName("version")]
		public string Version { get; set; } = FormatVersion;

		[JsonPropertyName("source")]
		public string Source { get; set; } = "test-suite.json";

		[JsonPropertyName("cases")]
		public List<CertificationCase> Cases { get; set; } = new();

		/// <summary>
		/// Builds the triplets from test-suite.json and the IDS/IFC files currently on disk.
		/// </summary>
		public static CertificationCases Build(DirectoryInfo testCasesFolder)
		{
			var suitePath = Path.Combine(testCasesFolder.FullName, "test-suite.json");
			var suite = TestSuite.Load(suitePath) ?? throw new InvalidOperationException("test-suite.json deserialized to null.");

			var result = new CertificationCases();
			var idsSchemasCache = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
			var modelFilesCache = new Dictionary<string, List<(string Schema, string FullPath)>>(StringComparer.Ordinal);

			foreach (var test in suite.Tests)
			{
				// 1. Intentionally invalid IDS: the runner asserts rejection, no IFC is involved.
				if (test.Outcomes.Any(o => o.Expected == "invalid_ids"))
				{
					result.Cases.Add(new CertificationCase
					{
						TestId = test.Id,
						Ids = test.Ids,
						Expected = "invalid_ids",
						Description = test.Outcomes.First(o => o.Expected == "invalid_ids").Description ?? test.Description,
					});
					continue;
				}

				// 2. Only schemas declared in the IDS ifcVersion are tested.
				if (!idsSchemasCache.TryGetValue(test.Ids, out var idsSchemas))
				{
					var idsFullPath = Path.Combine(testCasesFolder.FullName, test.Ids.Replace('/', Path.DirectorySeparatorChar));
					idsSchemas = TestSuite.ParseIdsIfcVersions(idsFullPath);
					idsSchemasCache[test.Ids] = idsSchemas;
				}

				if (!modelFilesCache.TryGetValue(test.Ifc, out var modelFiles))
				{
					modelFiles = TestSuite.ResolveModelFiles(testCasesFolder, test.Ifc).ToList();
					modelFilesCache[test.Ifc] = modelFiles;
				}

				var defaultOutcome = test.Outcomes.FirstOrDefault(o => string.IsNullOrWhiteSpace(o.IfcSchema));
				foreach (var schema in SchemasOrdered.Where(idsSchemas.Contains))
				{
					// 3. Schema-specific outcome overrides the schema-less default.
					var outcome = test.Outcomes.FirstOrDefault(o => o.IfcSchema == schema) ?? defaultOutcome;
					if (outcome is null || (outcome.Expected != "pass" && outcome.Expected != "fail"))
						continue; // no outcome declared, or not_applicable: skipped

					// 4. Every discovered file (baseline and variations) is an independent execution.
					foreach (var (fileSchema, fullPath) in modelFiles.Where(m => m.Schema == schema))
					{
						result.Cases.Add(new CertificationCase
						{
							TestId = test.Id,
							Ids = test.Ids,
							Ifc = Path.GetRelativePath(testCasesFolder.FullName, fullPath).Replace('\\', '/'),
							IfcSchema = fileSchema,
							Expected = outcome.Expected,
							Description = outcome.Description ?? test.Description,
						});
					}
				}
			}

			return result;
		}

		public string ToJson()
		{
			// LF line endings and a trailing newline, matching test-suite.json, so output is byte-stable across platforms.
			var json = JsonSerializer.Serialize(this, SerializerOptions).Replace("\r\n", "\n");
			return json + "\n";
		}

		public static string GetPath(DirectoryInfo testCasesFolder) => Path.Combine(testCasesFolder.FullName, FileName);

		/// <summary>
		/// Writes certification-cases.json; returns true if the file content changed.
		/// </summary>
		public static bool Write(DirectoryInfo testCasesFolder, out int caseCount)
		{
			var cases = Build(testCasesFolder);
			caseCount = cases.Cases.Count;
			var path = GetPath(testCasesFolder);
			var content = cases.ToJson();
			if (File.Exists(path) && NormalizeEol(File.ReadAllText(path)) == content)
				return false;
			File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return true;
		}

		/// <summary>
		/// Returns null if the committed certification-cases.json matches what would be generated, otherwise an error message.
		/// </summary>
		public static string? CheckUpToDate(DirectoryInfo testCasesFolder)
		{
			var path = GetPath(testCasesFolder);
			if (!File.Exists(path))
				return $"{FileName} is missing. Run the UpdateCertificationCases build target.";

			var expected = Build(testCasesFolder).ToJson();
			if (NormalizeEol(File.ReadAllText(path)) != expected)
				return $"{FileName} is out of date with test-suite.json and the IDS/IFC files on disk. Run the UpdateCertificationCases build target and commit the result.";
			return null;
		}

		private static string NormalizeEol(string s) => s.Replace("\r\n", "\n");
	}

	public class CertificationCase
	{
		[JsonPropertyName("testId")]
		public string TestId { get; set; } = "";

		[JsonPropertyName("ids")]
		public string Ids { get; set; } = "";

		[JsonPropertyName("ifc")]
		public string? Ifc { get; set; }

		[JsonPropertyName("ifcSchema")]
		public string? IfcSchema { get; set; }

		[JsonPropertyName("expected")]
		public string Expected { get; set; } = "";

		[JsonPropertyName("description")]
		public string? Description { get; set; }
	}
}
