using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xbim.Common.Enumerations;
using Xbim.Common.Step21;
using Xbim.Ifc;
using Xbim.Ifc.Fluent;

namespace IfcGenerator.Core
{
    public static class FixtureRunner
    {
        private static readonly string[] AllKnownSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };
        private static readonly Regex IfcVersionAttrRegex = new(@"ifcVersion\s*=\s*""([^""]+)""", RegexOptions.Compiled);
        private static readonly Guid StableSeed = new("11111111-2222-3333-4444-555555555555");
        private static readonly DateTime StableTimestamp = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private static readonly XbimEditorCredentials DefaultEditor = new()
        {
            ApplicationDevelopersName = "buildingSMART International",
            ApplicationFullName = "IDS Test Suite Generator",
            ApplicationIdentifier = "IDS-TestSuite-Generator",
            ApplicationVersion = "1.0",
            EditorsFamilyName = "TestSuite",
            EditorsGivenName = "IDS",
            EditorsOrganisationName = "buildingSMART"
        };

        public static XbimSchemaVersion ParseSchema(string schema) => schema switch
        {
            "IFC2X3" => XbimSchemaVersion.Ifc2X3,
            "IFC4" => XbimSchemaVersion.Ifc4,
            "IFC4X3_ADD2" => XbimSchemaVersion.Ifc4x3,
            _ => throw new ArgumentException($"Unsupported IFC schema '{schema}'.", nameof(schema))
        };

        public static int GenerateAll(DirectoryInfo testCasesFolder, IEnumerable<IIfcFixture> fixtures, bool expandVariations = false)
        {
            var generatedCount = 0;
            var allowedSchemasByModel = LoadAllowedSchemasByModel(testCasesFolder);
            var fixtureErrors = new List<string>();

            foreach (var fixture in fixtures.OrderBy(f => f.ModelId, StringComparer.Ordinal))
            {
                var relBase = fixture.ModelId.Replace('/', Path.DirectorySeparatorChar);

                // Clean all known schema outputs first so previously generated out-of-scope schemas are removed
                foreach (var knownSchema in AllKnownSchemas)
                    CleanExistingOutputs(testCasesFolder, relBase, knownSchema);

                if (!allowedSchemasByModel.TryGetValue(fixture.ModelId, out var allowedSchemas))
                {
                    fixtureErrors.Add($"Fixture '{fixture.ModelId}' is not referenced by any test in test-suite.json.");
                    continue;
                }

                var targetSchemas = fixture.TargetSchemas
                    .Where(s => allowedSchemas.Contains(s))
                    .ToList();

                if (targetSchemas.Count == 0)
                {
                    fixtureErrors.Add(
                        $"Fixture '{fixture.ModelId}' produced 0 files: no overlap between TargetSchemas ([{string.Join(", ", fixture.TargetSchemas)}]) " +
                        $"and referencing IDS ifcVersion schemas ([{string.Join(", ", allowedSchemas.OrderBy(s => s, StringComparer.Ordinal))}]).");
                    continue;
                }

                foreach (var schemaName in targetSchemas)
                {
                    var schemaVersion = ParseSchema(schemaName);

                    var selection = new List<int>();
                    IReadOnlyList<int> optionCounts;

                    do
                    {
                        var fluent = new FluentModelBuilder()
                            .AssignEditor(DefaultEditor)
                            .UseStableGuids(StableSeed)
                            .UseStableDateTime(StableTimestamp);

                        var fileBuilder = fluent.CreateModel(schemaVersion);
                        try
                        {
                            fileBuilder.SetOwnerHistory(DefaultEditor);
                            fileBuilder.SetHeaders(
                                fn =>
                                {
                                    fn.AuthorName.Add("buildingSMART IDS Test Suite");
                                    fn.Organization.Add("buildingSMART International");
                                    fn.OriginatingSystem = "Xbim.Essentials FluentModelBuilder";
                                    fn.PreprocessorVersion = "Xbim.Ifc";
                                },
                                null);

                            var ctx = new FixtureBuildContext(fileBuilder, schemaVersion, selection, expandVariations);
                            fixture.Build(ctx);
                            optionCounts = ctx.DiscoveredOptionCounts;

                            var variationSegment = string.IsNullOrWhiteSpace(ctx.VariationId) ? "" : $".{ctx.VariationId}";
                            var outputPath = Path.Combine(testCasesFolder.FullName, $"{relBase}{variationSegment}.{schemaName}.ifc");
                            var dir = Path.GetDirectoryName(outputPath);
                            if (!string.IsNullOrEmpty(dir))
                                Directory.CreateDirectory(dir);

                            fileBuilder.AssertValid(ValidationFlags.Properties);
                            fileBuilder.Transaction?.Commit();

                            // Ensure deterministic portable header (no local machine path or wall-clock timestamp)
                            fileBuilder.Model.Header.FileName.Name = Path.GetFileName(outputPath);
                            fileBuilder.Model.Header.FileName.TimeStamp = StableTimestamp.ToString("yyyy-MM-ddTHH:mm:ss");

                            using (var ms = new MemoryStream())
                            {
                                fileBuilder.Model.SaveAsIfc(ms);
                                var content = Encoding.UTF8.GetString(ms.ToArray());
                                content = ctx.ApplyStep21Transforms(content);
                                File.WriteAllText(outputPath, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                            }

                            Console.WriteLine($"Generated: {fixture.ModelId}{variationSegment}.{schemaName}.ifc");
                            generatedCount++;
                        }
                        finally
                        {
                            fileBuilder.Discard();
                        }
                    } while (FixtureBuildContext.TryAdvance(selection, optionCounts));
                }
            }

            if (fixtureErrors.Count > 0)
                throw new InvalidOperationException("IFC fixture generation failed with configuration errors:\n- " + string.Join("\n- ", fixtureErrors));

            return generatedCount;
        }

        private static void CleanExistingOutputs(DirectoryInfo testCasesFolder, string relBase, string schemaName)
        {
            var exactPath = Path.Combine(testCasesFolder.FullName, $"{relBase}.{schemaName}.ifc");
            if (File.Exists(exactPath))
                File.Delete(exactPath);

            var dir = Path.GetDirectoryName(exactPath);
            var stem = Path.GetFileName(relBase);
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                return;

            var prefix = $"{stem}.";
            var suffix = $".{schemaName}.ifc";
            foreach (var candidate in Directory.GetFiles(dir, $"{stem}.*.{schemaName}.ifc"))
            {
                var fileName = Path.GetFileName(candidate);
                if (!fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                    !fileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                    continue;

                var variation = fileName.Substring(prefix.Length, fileName.Length - prefix.Length - suffix.Length);
                if (variation.Length > 0 && !variation.Contains('.'))
                    File.Delete(candidate);
            }
        }

        /// <summary>
        /// Reads test-suite.json and the referenced .ids files to compute, for each logical model ID,
        /// the union of IFC schema versions declared in ifcVersion attributes across all associated IDS files.
        /// </summary>
        private static Dictionary<string, HashSet<string>> LoadAllowedSchemasByModel(DirectoryInfo testCasesFolder)
        {
            var result = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
            var suitePath = Path.Combine(testCasesFolder.FullName, "test-suite.json");
            if (!File.Exists(suitePath))
                return result;

            var idsSchemaCache = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            using var doc = JsonDocument.Parse(File.ReadAllText(suitePath));
            if (!doc.RootElement.TryGetProperty("tests", out var testsEl) || testsEl.ValueKind != JsonValueKind.Array)
                return result;

            foreach (var testEl in testsEl.EnumerateArray())
            {
                if (!testEl.TryGetProperty("ifc", out var ifcEl) || !testEl.TryGetProperty("ids", out var idsEl))
                    continue;

                var modelId = ifcEl.GetString();
                var idsRel = idsEl.GetString();
                if (string.IsNullOrWhiteSpace(modelId) || string.IsNullOrWhiteSpace(idsRel))
                    continue;

                if (!idsSchemaCache.TryGetValue(idsRel, out var idsSchemas))
                {
                    var idsFullPath = Path.Combine(testCasesFolder.FullName, idsRel.Replace('/', Path.DirectorySeparatorChar));
                    idsSchemas = ParseIdsIfcVersions(idsFullPath);
                    idsSchemaCache[idsRel] = idsSchemas;
                }

                if (!result.TryGetValue(modelId, out var modelAllowed))
                {
                    modelAllowed = new HashSet<string>(StringComparer.Ordinal);
                    result[modelId] = modelAllowed;
                }

                foreach (var schema in idsSchemas)
                    modelAllowed.Add(schema);
            }

            return result;
        }

        private static HashSet<string> ParseIdsIfcVersions(string idsPath)
        {
            var schemas = new HashSet<string>(StringComparer.Ordinal);
            if (!File.Exists(idsPath))
                return schemas;

            try
            {
                var xml = XDocument.Load(idsPath);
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
                // Fallback for intentionally malformed invalid_ids XML files
                var raw = File.ReadAllText(idsPath);
                foreach (Match match in IfcVersionAttrRegex.Matches(raw))
                {
                    foreach (var token in match.Groups[1].Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                        schemas.Add(token);
                }
            }

            return schemas;
        }
    }
}
