using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Ifc.Fluent;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Fixtures for all 5 ids theme models.
    /// </summary>
    public static class IdsFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            yield return new WallNameWaldoFixture();
            yield return new WallNameWaldoDescFoobarFixture();
            yield return new TwoWallsOneWaldoFixture();
            yield return new TwoWallsBothWaldoFixture();
            yield return new SlabNameWaldoFixture();
        }

        private sealed class WallNameWaldoFixture : IIfcFixture
        {
            public string ModelId => "ids/wall_name_waldo";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w => w.Name = "Waldo")
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                });
            }
        }

        private sealed class WallNameWaldoDescFoobarFixture : IIfcFixture
        {
            public string ModelId => "ids/wall_name_waldo_desc_foobar";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w =>
                    {
                        w.Name = "Waldo";
                        w.Description = "Foobar";
                    })
                    .WithDefaultPredefinedType(ctx)
                    .ContainedIn(storey, factory);
                });
            }
        }

        private sealed class TwoWallsOneWaldoFixture : IIfcFixture
        {
            public string ModelId => "ids/two_walls_one_waldo";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall().WithDefaultPredefinedType(ctx).ContainedIn(storey, factory);
                    factory.Wall(w => w.Name = "Waldo").WithDefaultPredefinedType(ctx).ContainedIn(storey, factory);
                });
            }
        }

        private sealed class TwoWallsBothWaldoFixture : IIfcFixture
        {
            public string ModelId => "ids/two_walls_both_waldo";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w => w.Name = "Waldo").WithDefaultPredefinedType(ctx).ContainedIn(storey, factory);
                    factory.Wall(w => w.Name = "Waldo").WithDefaultPredefinedType(ctx).ContainedIn(storey, factory);
                });
            }
        }

        private sealed class SlabNameWaldoFixture : IIfcFixture
        {
            public string ModelId => "ids/slab_name_waldo";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Slab(s => s.Name = "Waldo")
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                });
            }
        }
    }
}
