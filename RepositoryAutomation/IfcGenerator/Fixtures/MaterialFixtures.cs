using System;
using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Common;
using Xbim.Ifc.Fluent;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Fixtures for all 24 material theme models.
    /// Models exercising IFC4+ features (IfcMaterialConstituentSet, IfcMaterialProfileSet,
    /// IfcMaterial.Category, IfcMaterialLayer.Name/Category) target IFC4 and IFC4X3_ADD2;
    /// models exercising cross-schema material features target IFC2X3, IFC4, and IFC4X3_ADD2.
    /// </summary>
    public static class MaterialFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };
        private static readonly string[] Ifc4PlusSchemas = { "IFC4", "IFC4X3_ADD2" };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            // ConstituentSet (IFC4+)
            yield return WallFixture("material/wall_constituent_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialConstituentSet(ctx, "Unnamed", expandMultiItem: true, ("Bar", "Foo", "Unnamed", null)));
            yield return WallFixture("material/wall_constituent_name_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialConstituentSet(ctx, "Unnamed", expandMultiItem: true, ("Foo", null, "Unnamed", null)));
            yield return WallFixture("material/wall_constituent_set_empty", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialConstituentSet(ctx, "Unnamed", expandMultiItem: false));
            yield return WallFixture("material/wall_constituent_set_mat_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialConstituentSet(ctx, "Unnamed", expandMultiItem: true, ("Bar", "Bar", "Bar", "Foo")));
            yield return WallFixture("material/wall_constituent_set_mat_name_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialConstituentSet(ctx, "Unnamed", expandMultiItem: true, ("Bar", "Bar", "Foo", null)));

            // ProfileSet (IFC4+)
            yield return WallFixture("material/wall_profile_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialProfileSet(ctx, "Unnamed", expandMultiItem: true, ("Bar", "Foo", "Unnamed", null, 1.0)));
            yield return WallFixture("material/wall_profile_name_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialProfileSet(ctx, "Unnamed", expandMultiItem: true, ("Foo", null, "Unnamed", null, 1.0)));
            yield return WallFixture("material/wall_profile_set_mat_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialProfileSet(ctx, "Unnamed", expandMultiItem: true, ("Bar", "Bar", "Bar", "Foo", 1.0)));
            yield return WallFixture("material/wall_profile_set_mat_name_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialProfileSet(ctx, "Unnamed", expandMultiItem: true, ("Bar", "Bar", "Foo", null, 1.0)));

            // LayerSet
            yield return WallFixture("material/wall_layer_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialLayerSet(ctx, "Unnamed", expandMultiItem: true, ("Unnamed", null, 1.0, "Bar", "Foo")));
            yield return WallFixture("material/wall_layer_name_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialLayerSet(ctx, "Unnamed", expandMultiItem: true, ("Unnamed", null, 1.0, "Foo", null)));
            yield return WallFixture("material/wall_layer_set_bar_layer_foo", AllSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialLayerSet(ctx, "Bar", expandMultiItem: true, ("Unnamed", null, 1.0, "Foo", null)));
            yield return WallFixture("material/wall_layer_set_mat_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialLayerSet(ctx, "Unnamed", expandMultiItem: true, ("Bar", "Foo", 1.0, "Bar", "Bar")));
            yield return WallFixture("material/wall_layer_set_mat_name_foo", AllSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialLayerSet(ctx, "Unnamed", expandMultiItem: true, ("Foo", null, 1.0, "Bar", "Bar")));

            // MaterialList
            yield return WallFixture("material/wall_material_list_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialList(ctx, expandMultiItem: true, ("Bar", "Foo")));
            yield return WallFixture("material/wall_material_list_concrete", AllSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialList(ctx, expandMultiItem: false, ("Concrete", "CONCRETE")));
            yield return WallFixture("material/wall_material_list_name_foo", AllSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialList(ctx, expandMultiItem: true, ("Foo", null)));

            // Single material (with schema-aware structure, *Usage, attachment, and multi-item variations)
            yield return WallFixture("material/wall_material_bar_cat_foo", Ifc4PlusSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialStructure(ctx, "Bar", materialCategory: "Foo", expandMultiItem: true));
            yield return WallFixture("material/wall_material_foo", AllSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialStructure(ctx, "Foo", expandMultiItem: true));
            yield return WallFixture("material/wall_material_no_match", AllSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialStructure(ctx, "No match"));
            yield return WallFixture("material/wall_material_unnamed", AllSchemas,
                (w, ctx, f, m) => w.WithVariantMaterialStructure(ctx, "Unnamed"));

            // Type inheritance and override
            yield return new WallInheritsTypeMaterialFooFixture();
            yield return new WallOverridesTypeMaterialFooFixture();
        }

        private static IIfcFixture WallFixture(
            string modelId,
            IReadOnlyList<string> schemas,
            Action<IIfcWall, FixtureBuildContext, EntityCreator, IModel> configureWall) =>
            new DelegateWallMaterialFixture(modelId, schemas, configureWall);

        private sealed class DelegateWallMaterialFixture : IIfcFixture
        {
            private readonly Action<IIfcWall, FixtureBuildContext, EntityCreator, IModel> _configureWall;

            public DelegateWallMaterialFixture(
                string modelId,
                IReadOnlyList<string> schemas,
                Action<IIfcWall, FixtureBuildContext, EntityCreator, IModel> configureWall)
            {
                ModelId = modelId;
                TargetSchemas = schemas;
                _configureWall = configureWall;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas { get; }

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var wall = factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory);
                    _configureWall(wall, ctx, factory, model.Model);
                });
            }
        }

        private sealed class WallInheritsTypeMaterialFooFixture : IIfcFixture
        {
            public string ModelId => "material/wall_inherits_type_material_foo";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var wallType = factory.WallType(wt => wt.PredefinedType = IfcWallTypeEnum.ELEMENTEDWALL)
                        .AttachVariantMaterialStructure(ctx, "Foo", allowUsage: false, expandMultiItem: true);

                    factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithType(wallType, factory);
                });
            }
        }

        private sealed class WallOverridesTypeMaterialFooFixture : IIfcFixture
        {
            public string ModelId => "material/wall_overrides_type_material_foo";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var wallType = factory.WallType(wt => wt.PredefinedType = IfcWallTypeEnum.ELEMENTEDWALL)
                        .WithMaterial("Bar", factory);

                    factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithType(wallType, factory)
                        .WithVariantMaterialStructure(ctx, "Foo", expandAttachment: false, expandMultiItem: true);
                });
            }
        }
    }
}
