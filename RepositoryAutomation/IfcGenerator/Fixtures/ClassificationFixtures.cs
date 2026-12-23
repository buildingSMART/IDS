using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Ifc.Fluent;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Fixtures for all 5 classification theme models.
    /// Models using IFC4+ features (direct IfcClassification association on IfcRelAssociatesClassification,
    /// nested IfcClassificationReference subreferences, or IfcExternalReferenceRelationship on IfcMaterial)
    /// target IFC4 and IFC4X3_ADD2; models using flat IfcClassificationReference target all 3 schemas.
    /// </summary>
    public static class ClassificationFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };
        private static readonly string[] Ifc4PlusSchemas = { "IFC4", "IFC4X3_ADD2" };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            yield return new MultiEntityClassificationsFixture();
            yield return new WallClassificationEmptyNameFixture();
            yield return new ProjectClassificationNullNameFixture();
            yield return new ProjectClassificationExpectedValueFixture();
            yield return new WallOverridesTypeClassificationFixture();
        }

        private sealed class MultiEntityClassificationsFixture : IIfcFixture
        {
            public string ModelId => "classification/multi_entity_classifications";
            public IReadOnlyList<string> TargetSchemas => Ifc4PlusSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var project = model.Instances.FirstOrDefault<IIfcProject>()!;

                    var foobar = factory.CreateClassification("Foobar", source: "buildingSMART", edition: "1.0");
                    project.WithClassification(foobar, factory);

                    // Unclassified wall
                    factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);

                    // Slab with lightweight classification reference "1" -> Foobar
                    var ref1 = factory.CreateClassificationReference("1", foobar);
                    factory.Slab()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithClassification(ref1, factory);

                    // Column with classification reference "11" -> Foobar
                    var ref11 = factory.CreateClassificationReference("11", foobar);
                    factory.Column()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithClassification(ref11, factory);

                    // Beam with nested classification subreference "22" -> "2" -> Foobar (IFC4+)
                    var ref2 = factory.CreateClassificationReference("2", foobar);
                    var ref22 = factory.CreateClassificationReference("22", ref2);
                    factory.Beam()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithClassification(ref22, factory);

                    // Non-rooted IfcMaterial with external classification reference (IFC4+)
                    var material = factory.Material(m => m.Name = "Material");
                    material.WithExternalClassificationReference(ref1, model.Model);
                });
            }
        }

        private sealed class WallClassificationEmptyNameFixture : IIfcFixture
        {
            public string ModelId => "classification/wall_classification_empty_name";
            public IReadOnlyList<string> TargetSchemas => Ifc4PlusSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var cls = factory.CreateClassification("");
                    factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithVariantClassificationSystem(ctx, cls);
                });
            }
        }

        private sealed class ProjectClassificationNullNameFixture : IIfcFixture
        {
            public string ModelId => "classification/project_classification_null_name";
            public IReadOnlyList<string> TargetSchemas => Ifc4PlusSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var project = model.Instances.FirstOrDefault<IIfcProject>()!;

                    // IfcClassification.Name is mandatory in IFC; wall itself has no classification (null)
                    var cls = factory.CreateClassification("ProjectSystem");
                    project.WithClassification(cls, factory);

                    factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                });
            }
        }

        private sealed class ProjectClassificationExpectedValueFixture : IIfcFixture
        {
            public string ModelId => "classification/project_classification_expected_value";
            public IReadOnlyList<string> TargetSchemas => Ifc4PlusSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var project = model.Instances.FirstOrDefault<IIfcProject>()!;

                    var cls = factory.CreateClassification("ExpectedValue");
                    project.WithClassification(cls, factory);

                    factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                });
            }
        }

        private sealed class WallOverridesTypeClassificationFixture : IIfcFixture
        {
            public string ModelId => "classification/wall_overrides_type_classification";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();

                    // Source & Edition are mandatory on IfcClassification in IFC2X3
                    var foobar = factory.CreateClassification("Foobar", source: "buildingSMART", edition: "1.0");

                    var foobaz = factory.CreateClassification("Foobaz", source: "buildingSMART", edition: "1.0");
                    var refX = factory.CreateClassificationReference("X", foobaz);

                    var wallType = factory.WallType(wt =>
                    {
                        wt.Name = "Type";
                        wt.PredefinedType = IfcWallTypeEnum.ELEMENTEDWALL;
                    }).WithClassification(refX, factory);

                    factory.Wall(w => w.Name = "Wall")
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithType(wallType, factory)
                        .WithVariantClassificationReference(ctx, foobar, "11", expandAttachment: false);
                });
            }
        }
    }
}
