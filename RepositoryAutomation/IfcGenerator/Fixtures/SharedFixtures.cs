using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Ifc.Fluent;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Fixtures for all 4 shared cross-theme models (refraction_index_42, wall_minimal, wall_name_bar, wall_name_foo).
    /// </summary>
    public static class SharedFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            yield return new RefractionIndex42Fixture();
            yield return new WallMinimalFixture();
            yield return new WallNameBarFixture();
            yield return new WallNameFooFixture();
        }

        private sealed class RefractionIndex42Fixture : IIfcFixture
        {
            public string ModelId => "shared/refraction_index_42";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                var literal = ctx.Choose(
                    ("dec_dot", "42."),
                    ("dec_zero", "42.0"),
                    ("sci", "4.2E+01"));

                ctx.Builder.CreateEntities((factory, model) =>
                {
                    model.CreateMinimalSpatialStructure();
                    factory.SurfaceStyleRefraction(s => s.RefractionIndex = 42.0);
                });

                if (literal != "42.")
                {
                    ctx.AddStep21Transform(step =>
                        step.Replace("IFCSURFACESTYLEREFRACTION(42.,$);", $"IFCSURFACESTYLEREFRACTION({literal},$);"));
                }
            }
        }

        private sealed class WallMinimalFixture : IIfcFixture
        {
            public string ModelId => "shared/wall_minimal";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w =>
                    {
                        // Preserved explicitly for attribute/globalids_are_treated_as_strings_and_not_expanded
                        w.GlobalId = "1hqIFTRjfV6AWq_bMtnZwI";
                    })
                    .WithDefaultPredefinedType(ctx)
                    .ContainedIn(storey, factory);
                });
            }
        }

        private sealed class WallNameBarFixture : IIfcFixture
        {
            public string ModelId => "shared/wall_name_bar";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w => w.Name = "Bar")
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                });
            }
        }

        private sealed class WallNameFooFixture : IIfcFixture
        {
            public string ModelId => "shared/wall_name_foo";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w => w.Name = "Foo")
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                });
            }
        }
    }
}
