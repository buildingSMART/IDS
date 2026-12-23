using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SchemaProject.DocAutomation
{
    public class TestSuite
    {
        private static readonly HashSet<string> ValidOutcomes = new(StringComparer.Ordinal)
        {
            "pass",
            "fail",
            "not_applicable",
            "invalid_ids"
        };

        private static readonly string[] ValidSchemasOrdered =
        {
            "IFC2X3",
            "IFC4",
            "IFC4X3_ADD2"
        };

        private static readonly HashSet<string> ValidSchemas = new(ValidSchemasOrdered, StringComparer.Ordinal);

        private static readonly Regex FileSchemaRegex = new(@"FILE_SCHEMA\s*\(\('([^']+)'\)\)", RegexOptions.Compiled);
        private static readonly Regex IfcVersionAttrRegex = new(@"ifcVersion\s*=\s*""([^""]+)""", RegexOptions.Compiled);

        [JsonPropertyName("version")]
        public string Version { get; set; } = "";

        [JsonPropertyName("tests")]
        public List<TestCaseEntry> Tests { get; set; } = new();

        public static TestSuite? Load(string testSuitePath)
        {
            var json = File.ReadAllText(testSuitePath);
            return JsonSerializer.Deserialize<TestSuite>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        /// <summary>
        /// Discovers all concrete .ifc files on disk for a logical model stem (e.g. "shared/wall_minimal"):
        /// matches &lt;stem&gt;.&lt;schema&gt;.ifc and/or &lt;stem&gt;.&lt;variation&gt;.&lt;schema&gt;.ifc across all supported schemas.
        /// </summary>
        public static IEnumerable<(string Schema, string FullPath)> ResolveModelFiles(DirectoryInfo testCasesFolder, string modelId)
        {
            var baseFullPath = Path.GetFullPath(Path.Combine(testCasesFolder.FullName, modelId.Replace('/', Path.DirectorySeparatorChar)));
            var dir = Path.GetDirectoryName(baseFullPath) ?? testCasesFolder.FullName;
            var stem = Path.GetFileName(baseFullPath);
            if (!Directory.Exists(dir))
                yield break;

            foreach (var schema in ValidSchemasOrdered)
            {
                var exactPath = Path.Combine(dir, $"{stem}.{schema}.ifc");
                if (File.Exists(exactPath))
                    yield return (schema, exactPath);

                // Discover filesystem variations: <stem>.<variation>.<schema>.ifc (single dot-free variation segment)
                var suffix = $".{schema}.ifc";
                var prefix = $"{stem}.";
                foreach (var candidate in Directory.GetFiles(dir, $"{stem}.*.{schema}.ifc").OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                {
                    var fileName = Path.GetFileName(candidate);
                    if (!fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                        !fileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                        continue;

                    var variation = fileName.Substring(prefix.Length, fileName.Length - prefix.Length - suffix.Length);
                    if (variation.Length > 0 && !variation.Contains('.'))
                        yield return (schema, Path.GetFullPath(candidate));
                }
            }
        }

        public static string? ReadIfcFileSchema(string ifcFullPath)
        {
            foreach (var line in File.ReadLines(ifcFullPath))
            {
                var match = FileSchemaRegex.Match(line);
                if (match.Success)
                    return match.Groups[1].Value;
                if (line.TrimStart().StartsWith("DATA;", StringComparison.OrdinalIgnoreCase))
                    break;
            }
            return null;
        }

        public static HashSet<string> ParseIdsIfcVersions(string idsFullPath)
        {
            var schemas = new HashSet<string>(StringComparer.Ordinal);
            if (!File.Exists(idsFullPath))
                return schemas;

            try
            {
                var xml = XDocument.Load(idsFullPath);
                foreach (var spec in xml.Descendants().Where(e => e.Name.LocalName == "specification"))
                {
                    var attr = spec.Attribute("ifcVersion")?.Value;
                    if (string.IsNullOrWhiteSpace(attr))
                        continue;
                    foreach (var token in attr.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                        schemas.Add(token);
                }
            }
            catch
            {
                var raw = File.ReadAllText(idsFullPath);
                foreach (Match match in IfcVersionAttrRegex.Matches(raw))
                {
                    foreach (var token in match.Groups[1].Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                        schemas.Add(token);
                }
            }

            return schemas;
        }

        public static TestSuiteValidationResult Validate(DirectoryInfo testCasesFolder)
        {
            var result = new TestSuiteValidationResult();
            var suitePath = Path.Combine(testCasesFolder.FullName, "test-suite.json");
            if (!File.Exists(suitePath))
            {
                result.Errors.Add($"Test suite file not found: {suitePath}");
                return result;
            }

            TestSuite? suite;
            try
            {
                suite = Load(suitePath);
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Failed to parse test-suite.json: {ex.Message}");
                return result;
            }

            if (suite is null)
            {
                result.Errors.Add("test-suite.json deserialized to null.");
                return result;
            }

            var referencedIdsFullPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var referencedIfcFullPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var referencedModels = new HashSet<string>(StringComparer.Ordinal);
            var modelFilesCache = new Dictionary<string, List<(string Schema, string FullPath)>>(StringComparer.Ordinal);
            var idsSchemasCache = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            var allowedSchemasByModel = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
            var seenTestIds = new HashSet<string>(StringComparer.Ordinal);

            // Validate tests
            foreach (var test in suite.Tests)
            {
                if (string.IsNullOrWhiteSpace(test.Id))
                {
                    result.Errors.Add("A test entry has an empty id.");
                    continue;
                }

                if (!seenTestIds.Add(test.Id))
                    result.Errors.Add($"Duplicate test id: '{test.Id}'.");

                // Validate IDS reference
                HashSet<string>? idsSchemas = null;
                if (string.IsNullOrWhiteSpace(test.Ids))
                {
                    result.Errors.Add($"Test '{test.Id}' has an empty ids path.");
                }
                else
                {
                    var idsFullPath = Path.GetFullPath(Path.Combine(testCasesFolder.FullName, test.Ids.Replace('/', Path.DirectorySeparatorChar)));
                    referencedIdsFullPaths.Add(idsFullPath);
                    if (!File.Exists(idsFullPath))
                    {
                        result.Errors.Add($"Test '{test.Id}' references missing IDS file: {test.Ids}");
                    }
                    else
                    {
                        if (!idsSchemasCache.TryGetValue(idsFullPath, out idsSchemas))
                        {
                            idsSchemas = ParseIdsIfcVersions(idsFullPath);
                            idsSchemasCache[idsFullPath] = idsSchemas;
                        }
                    }
                }

                // Validate IFC model reference
                List<(string Schema, string FullPath)>? modelFiles = null;
                if (string.IsNullOrWhiteSpace(test.Ifc))
                {
                    result.Errors.Add($"Test '{test.Id}' has an empty ifc model stem.");
                }
                else
                {
                    referencedModels.Add(test.Ifc);
                    if (!modelFilesCache.TryGetValue(test.Ifc, out modelFiles))
                    {
                        modelFiles = ResolveModelFiles(testCasesFolder, test.Ifc).ToList();
                        modelFilesCache[test.Ifc] = modelFiles;
                    }

                    if (idsSchemas is not null)
                    {
                        if (!allowedSchemasByModel.TryGetValue(test.Ifc, out var modelAllowed))
                        {
                            modelAllowed = new HashSet<string>(StringComparer.Ordinal);
                            allowedSchemasByModel[test.Ifc] = modelAllowed;
                        }
                        foreach (var s in idsSchemas)
                            modelAllowed.Add(s);
                    }
                }

                // Validate outcomes
                if (test.Outcomes.Count == 0)
                {
                    result.Errors.Add($"Test '{test.Id}' must declare at least one outcome.");
                    continue;
                }

                var hasDefaultOutcome = false;
                var explicitSchemas = new HashSet<string>(StringComparer.Ordinal);
                foreach (var outcome in test.Outcomes)
                {
                    if (string.IsNullOrWhiteSpace(outcome.Expected) || !ValidOutcomes.Contains(outcome.Expected))
                        result.Errors.Add($"Test '{test.Id}' has invalid expected outcome '{outcome.Expected}'.");

                    if (string.IsNullOrWhiteSpace(outcome.IfcSchema))
                    {
                        if (hasDefaultOutcome)
                            result.Errors.Add($"Test '{test.Id}' has multiple default (schema-less) outcomes.");
                        hasDefaultOutcome = true;
                    }
                    else
                    {
                        if (!ValidSchemas.Contains(outcome.IfcSchema))
                            result.Errors.Add($"Test '{test.Id}' outcome has unsupported ifcSchema '{outcome.IfcSchema}'.");
                        if (!explicitSchemas.Add(outcome.IfcSchema))
                            result.Errors.Add($"Test '{test.Id}' has duplicate outcome for ifcSchema '{outcome.IfcSchema}'.");
                    }
                }

                if (modelFiles is not null && !hasDefaultOutcome)
                {
                    foreach (var schema in modelFiles.Select(m => m.Schema).Distinct(StringComparer.Ordinal))
                    {
                        if (!explicitSchemas.Contains(schema))
                            result.Errors.Add($"Test '{test.Id}' has no outcome covering discovered model schema '{schema}'.");
                    }
                }

                // Verify that every non-invalid_ids test with executable (pass/fail) outcomes matches >= 1 IFC file in its IDS ifcVersion
                var isInvalidIdsTest = test.Outcomes.Any(o => string.Equals(o.Expected, "invalid_ids", StringComparison.Ordinal));
                var hasExecutableOutcome = test.Outcomes.Any(o =>
                    string.Equals(o.Expected, "pass", StringComparison.Ordinal) ||
                    string.Equals(o.Expected, "fail", StringComparison.Ordinal));

                if (!isInvalidIdsTest && hasExecutableOutcome && idsSchemas is not null && modelFiles is not null)
                {
                    var modelSchemaSet = new HashSet<string>(modelFiles.Select(m => m.Schema), StringComparer.Ordinal);
                    var defaultOutcome = test.Outcomes.FirstOrDefault(o => string.IsNullOrWhiteSpace(o.IfcSchema));

                    var hasExecutableMatch = false;
                    foreach (var schema in idsSchemas)
                    {
                        if (!modelSchemaSet.Contains(schema))
                            continue;
                        var resolved = test.Outcomes.FirstOrDefault(o => string.Equals(o.IfcSchema, schema, StringComparison.Ordinal))
                            ?? defaultOutcome;
                        if (resolved is not null &&
                            (string.Equals(resolved.Expected, "pass", StringComparison.Ordinal) ||
                             string.Equals(resolved.Expected, "fail", StringComparison.Ordinal)))
                        {
                            hasExecutableMatch = true;
                            break;
                        }
                    }

                    if (!hasExecutableMatch)
                    {
                        result.Errors.Add(
                            $"Test '{test.Id}' has no executable IFC file matching its IDS ifcVersion ([{string.Join(", ", idsSchemas.OrderBy(s => s, StringComparer.Ordinal))}]) " +
                            $"for model '{test.Ifc}' (found on disk: [{string.Join(", ", modelSchemaSet.OrderBy(s => s, StringComparer.Ordinal))}]).");
                    }
                }
            }

            // Validate concrete IFC files and STEP FILE_SCHEMA headers for all referenced models
            foreach (var modelId in referencedModels.OrderBy(m => m, StringComparer.Ordinal))
            {
                var files = modelFilesCache[modelId];
                if (files.Count == 0)
                {
                    result.Errors.Add($"Model '{modelId}' has no matching .ifc files on disk.");
                    continue;
                }

                allowedSchemasByModel.TryGetValue(modelId, out var allowedSchemas);

                foreach (var (filenameSchema, fullPath) in files)
                {
                    referencedIfcFullPaths.Add(fullPath);

                    if (allowedSchemas is not null && allowedSchemas.Count > 0 && !allowedSchemas.Contains(filenameSchema))
                    {
                        result.Errors.Add(
                            $"Model '{modelId}' has out-of-scope IFC file '{Path.GetFileName(fullPath)}' " +
                            $"(schema '{filenameSchema}' is not declared in any referencing IDS file: [{string.Join(", ", allowedSchemas.OrderBy(s => s, StringComparer.Ordinal))}]). " +
                            $"Run GenerateIfcModels to prune stale files.");
                    }

                    var actualSchema = ReadIfcFileSchema(fullPath);
                    if (actualSchema is null)
                    {
                        result.Errors.Add($"Model '{modelId}' IFC file has no readable FILE_SCHEMA header: {fullPath}");
                    }
                    else if (!string.Equals(actualSchema, filenameSchema, StringComparison.Ordinal))
                    {
                        result.Errors.Add($"Model '{modelId}' schema mismatch: filename declares '{filenameSchema}', IFC header has '{actualSchema}' ({fullPath}).");
                    }
                }
            }

            // Error for every .ids and .ifc file on disk not covered by any test in test-suite.json
            var unreferencedIds = testCasesFolder.GetFiles("*.ids", SearchOption.AllDirectories)
                .Select(f => Path.GetFullPath(f.FullName))
                .Where(p => !referencedIdsFullPaths.Contains(p))
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var unreferencedIfc = testCasesFolder.GetFiles("*.ifc", SearchOption.AllDirectories)
                .Select(f => Path.GetFullPath(f.FullName))
                .Where(p => !referencedIfcFullPaths.Contains(p))
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var idsPath in unreferencedIds)
            {
                var relPath = Path.GetRelativePath(testCasesFolder.FullName, idsPath).Replace('\\', '/');
                result.Errors.Add($"IDS file not covered by any test in test-suite.json: {relPath}");
            }

            foreach (var ifcPath in unreferencedIfc)
            {
                var relPath = Path.GetRelativePath(testCasesFolder.FullName, ifcPath).Replace('\\', '/');
                result.Errors.Add($"IFC file not covered by any test in test-suite.json: {relPath}");
            }

            result.TestCount = suite.Tests.Count;
            result.ModelCount = referencedModels.Count;
            result.ReferencedIdsCount = referencedIdsFullPaths.Count;
            result.UnreferencedIdsCount = unreferencedIds.Count;
            result.UnreferencedIfcCount = unreferencedIfc.Count;

            return result;
        }
    }

    public class TestCaseEntry
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("ids")]
        public string Ids { get; set; } = "";

        [JsonPropertyName("ifc")]
        public string Ifc { get; set; } = "";

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("outcomes")]
        public List<TestOutcomeEntry> Outcomes { get; set; } = new();
    }

    public class TestOutcomeEntry
    {
        [JsonPropertyName("ifcSchema")]
        public string? IfcSchema { get; set; }

        [JsonPropertyName("expected")]
        public string Expected { get; set; } = "";

        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class TestSuiteValidationResult
    {
        public int TestCount { get; set; }
        public int ModelCount { get; set; }
        public int ReferencedIdsCount { get; set; }
        public int UnreferencedIdsCount { get; set; }
        public int UnreferencedIfcCount { get; set; }
        public List<string> Errors { get; } = new();
        public List<string> Warnings { get; } = new();
        public bool IsValid => Errors.Count == 0;
    }
}
