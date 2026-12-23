using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Ifc.Fluent;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Parameterized fixtures for all 13 restriction theme models (9 named walls + 4 refraction indices).
    /// </summary>
    public static class RestrictionFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };

        private static readonly (string ModelId, string WallName)[] WallNameCases =
        {
            ("restriction/wall_name_a", "A"),
            ("restriction/wall_name_a5", "A5"),
            ("restriction/wall_name_ab", "AB"),
            ("restriction/wall_name_abc", "ABC"),
            ("restriction/wall_name_abcd", "ABCD"),
            ("restriction/wall_name_baz", "Baz"),
            ("restriction/wall_name_uppercase_bar", "BAR"),
            ("restriction/wall_name_wt01", "WT01"),
            ("restriction/wall_name_xy99", "XY99"),
        };

        private static readonly (string ModelId, double RefractionIndex)[] RefractionCases =
        {
            ("restriction/refraction_index_0", 0.0),
            ("restriction/refraction_index_5", 5.0),
            ("restriction/refraction_index_10", 10.0),
            ("restriction/refraction_index_100", 100.0),
        };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            foreach (var (modelId, wallName) in WallNameCases)
                yield return new NamedWallFixture(modelId, wallName);

            foreach (var (modelId, index) in RefractionCases)
                yield return new RefractionIndexFixture(modelId, index);
        }

        private sealed class NamedWallFixture : IIfcFixture
        {
            private readonly string _wallName;

            public NamedWallFixture(string modelId, string wallName)
            {
                ModelId = modelId;
                _wallName = wallName;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w => w.Name = _wallName)
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                });
            }
        }

        private sealed class RefractionIndexFixture : IIfcFixture
        {
            private readonly double _refractionIndex;

            public RefractionIndexFixture(string modelId, double refractionIndex)
            {
                ModelId = modelId;
                _refractionIndex = refractionIndex;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    model.CreateMinimalSpatialStructure();
                    factory.SurfaceStyleRefraction(r => r.RefractionIndex = _refractionIndex);
                });
            }
        }
    }
}
