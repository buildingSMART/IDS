using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using IfcGenerator.Core;
using IfcGenerator.Fixtures;
using Xbim.Common.Configuration;

namespace IfcGenerator
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            XbimServices.Current.ConfigureServices(s => s.AddXbimToolkit(c => c.AddMemoryModel()));

            var testCasesFolder = FindTestCasesFolder();
            if (testCasesFolder is null)
            {
                Console.Error.WriteLine("Directory of Test Cases not found. Execution cancelled.");
                return 1;
            }

            var expandVariations = Array.Exists(args, a => a.Equals("--expand-variations", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"IFC fixture generation started in: {testCasesFolder.FullName} (expandVariations={expandVariations})");

            var fixtures = GetAllFixtures();
            var count = FixtureRunner.GenerateAll(testCasesFolder, fixtures, expandVariations);
            Console.WriteLine($"Generated {count} IFC file(s).");
            return 0;
        }

        private static IEnumerable<IIfcFixture> GetAllFixtures() =>
            AttributeFixtures.GetAll()
                .Concat(ClassificationFixtures.GetAll())
                .Concat(EntityFixtures.GetAll())
                .Concat(IdsFixtures.GetAll())
                .Concat(MaterialFixtures.GetAll())
                .Concat(PartOfFixtures.GetAll())
                .Concat(PropertyFixtures.GetAll())
                .Concat(RestrictionFixtures.GetAll())
                .Concat(SharedFixtures.GetAll())
                .Concat(ToleranceFixtures.GetAll());

        private static DirectoryInfo? FindTestCasesFolder()
        {
            var dir = new DirectoryInfo(".");
            while (dir is not null)
            {
                var candidate = new DirectoryInfo(Path.Combine(dir.FullName, "Tests"));
                if (candidate.Exists)
                    return candidate;
                dir = dir.Parent;
            }
            return null;
        }
    }
}
