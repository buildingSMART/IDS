using System;
using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Common;
using Xbim.Ifc;
using Xbim.Ifc.Fluent;
using Xbim.Ifc4.DateTimeResource;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.MeasureResource;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Fixtures for all 53 remaining property theme models (property/wall_label_foo_bar is in ProofOfPrincipleFixtures).
    /// Models using IFC4+ types (IfcDate, IfcDuration, IfcPropertyBoundedValue.SetPointValue, IfcMaterialProperties)
    /// target IFC4 and IFC4X3_ADD2; IFC2X3-specific tests target IFC2X3; all others target IFC2X3, IFC4, and IFC4X3_ADD2.
    /// </summary>
    public static class PropertyFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };
        private static readonly string[] Ifc2x3Only = { "IFC2X3" };
        private static readonly string[] Ifc4PlusSchemas = { "IFC4", "IFC4X3_ADD2" };

        private static readonly string Identifier255 =
            "12345678901234567890123456789012345678901234567890" +
            "12345678901234567890123456789012345678901234567890" +
            "12345678901234567890123456789012345678901234567890" +
            "12345678901234567890123456789012345678901234567890" +
            "1234567890123456789012345678901234567890123456789012345";

        private static readonly string NonAsciiLabel = "\u266BDon't\u00C4rgerh\u00F4tel\u040A\u0435\u0442";

        public static IEnumerable<IIfcFixture> GetAll()
        {
            // Predefined property set (IfcDoorPanelProperties)
            yield return new DoorPanelOperationSwingingFixture();

            // Multiple WallTypes with FireRating
            yield return new FourWallTypesFireRatingFixture();

            // Schema-specific material and project properties (IFC2X3 vs IFC4+)
            yield return new MaterialCustomPsetFixture("property/ifc2x3_material_with_custom_pset", Ifc2x3Only, withPset: true);
            yield return new MaterialCustomPsetFixture("property/ifc2x3_material_without_pset", Ifc2x3Only, withPset: false);
            yield return new ProjectCustomPsetFixture("property/ifc2x3_project_with_custom_pset", Ifc2x3Only, withPset: true);
            yield return new ProjectCustomPsetFixture("property/ifc2x3_project_without_pset", Ifc2x3Only, withPset: false);
            yield return new MaterialCustomPsetFixture("property/ifc4_material_with_custom_pset", Ifc4PlusSchemas, withPset: true);
            yield return new MaterialCustomPsetFixture("property/ifc4_material_without_pset", Ifc4PlusSchemas, withPset: false);
            yield return new ProjectCustomPsetFixture("property/ifc4_project_with_custom_pset", Ifc4PlusSchemas, withPset: true);
            yield return new ProjectCustomPsetFixture("property/ifc4_project_without_pset", Ifc4PlusSchemas, withPset: false);

            // Boolean & Logical
            yield return WallFixture("property/wall_boolean_foo_false", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcBoolean(false)));
            yield return WallFixture("property/wall_boolean_foo_true", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcBoolean(true)));
            yield return WallFixture("property/wall_logical_foo_unknown", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLogical((bool?)null)));

            // Bounded (SetPointValue is IFC4+ only), Enumerated, List, Table, Reference
            yield return WallFixture("property/wall_bounded_length_1000_3000_5000", Ifc4PlusSchemas,
                (w, ctx, f) => w.WithVariantBoundedProperty(ctx, "Foo_Bar", "Foo",
                    new IfcLengthMeasure(1000.0), new IfcLengthMeasure(5000.0), new IfcLengthMeasure(3000.0)));
            yield return WallFixture("property/wall_common_status_existing_demolish", AllSchemas,
                (w, ctx, f) => w.WithVariantEnumeratedProperty(ctx, "Pset_WallCommon", "Status", "Status",
                    new IIfcValue[]
                    {
                        new IfcLabel("NEW"), new IfcLabel("EXISTING"), new IfcLabel("DEMOLISH"),
                        new IfcLabel("TEMPORARY"), new IfcLabel("OTHER"), new IfcLabel("NOTKNOWN"), new IfcLabel("UNSET")
                    },
                    new IIfcValue[] { new IfcLabel("EXISTING"), new IfcLabel("DEMOLISH") }));
            yield return WallFixture("property/wall_list_label_x_y", AllSchemas,
                (w, ctx, f) => w.WithVariantListValueProperty(ctx, "Foo_Bar", "Foo", new IfcLabel("X"), new IfcLabel("Y")));
            yield return WallFixture("property/wall_table_x_1000", AllSchemas,
                (w, ctx, f) => w.WithVariantTableProperty(ctx, "Foo_Bar", "Foo",
                    new IIfcValue[] { new IfcLabel("X") },
                    new IIfcValue[] { new IfcLengthMeasure(1000.0) }));
            yield return WallFixture("property/wall_reference_prop_foo", AllSchemas,
                (w, ctx, f) => w.WithVariantReferenceProperty(ctx, "Foo_Bar", "Foo"));

            // Quantities (simple and complex)
            yield return WallFixture("property/wall_quantity_length_foo_42", AllSchemas,
                (w, ctx, f) => w.WithVariantQuantity(ctx, "Foo_Bar", "Foo", 42.0, XbimQuantityTypeEnum.Length));
            yield return WallFixture("property/wall_complex_quantity_mylength_42", AllSchemas,
                (w, ctx, f) => w.WithComplexQuantityLength("Foo_Bar", "Foo", "FurThickness", "MyLength", 42.0, f));

            // Date & Duration (IFC4+ only)
            yield return WallFixture("property/wall_date_foo_2022_01_01", Ifc4PlusSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcDate("2022-01-01")));
            yield return WallFixture("property/wall_date_foo_with_tz", Ifc4PlusSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcDate("2022-01-01+00:00")));
            yield return WallFixture("property/wall_duration_foo_p0d", Ifc4PlusSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcDuration("P0D")));
            yield return WallFixture("property/wall_duration_foo_p2d", Ifc4PlusSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcDuration("P2D")));
            yield return WallFixture("property/wall_duration_foo_pt16h", Ifc4PlusSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcDuration("PT16H")));

            // Identifier, Integer, Label, Real, Measures
            yield return WallFixture("property/wall_identifier_255_chars", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcIdentifier(Identifier255)));
            yield return WallFixture("property/wall_integer_foo_42", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcInteger(42)));
            yield return WallFixture("property/wall_label_foo_1", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLabel("1")));
            yield return WallFixture("property/wall_label_foo_bar", AllSchemas,
                (w, ctx, f) =>
                {
                    w.Name = "Test Wall";
                    w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLabel("Bar"));
                });
            yield return WallFixture("property/wall_label_foo_bar_and_null_prop", AllSchemas,
                (w, ctx, f) => w.WithVariantProperties(ctx, t =>
                {
                    t.WithNullPropertySingle("Foo_Bar", "AnotherProperty", f);
                    t.WithPropertySingle("Foo_Bar", "Foo", new IfcLabel("Bar"));
                }));
            yield return WallFixture("property/wall_label_foo_baz", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLabel("Baz")));
            yield return WallFixture("property/wall_label_foo_empty", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLabel("")));
            yield return WallFixture("property/wall_label_foo_lowercase_bar", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLabel("bar")));
            yield return WallFixture("property/wall_label_foo_non_ascii", AllSchemas,
                (w, ctx, f) =>
                {
                    w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLabel(NonAsciiLabel));
                    var useX2Only = ctx.Choose(("x2", true), ("x1", false));
                    if (useX2Only)
                    {
                        ctx.AddStep21Transform(step => step
                            .Replace(@"\X\C4", @"\X2\00C4\X0\")
                            .Replace(@"\X\F4", @"\X2\00F4\X0\"));
                    }
                });
            yield return WallFixture("property/wall_length_foo_2000mm", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLengthMeasure(2000.0)));
            yield return WallFixture("property/wall_length_foo_2mm", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcLengthMeasure(2.0)));
            yield return WallFixture("property/wall_mass_measure_foo_2", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcMassMeasure(2.0)));
            yield return WallFixture("property/wall_time_measure_foo_2", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foo", new IfcTimeMeasure(2.0)));
            yield return WallFixture("property/wall_real_foo_1234_5", AllSchemas,
                (w, ctx, f) => w.WithVariantRealLiterals(ctx, "Foo_Bar", "Foo", 1234.5,
                    ("dec", "1234.5"), ("sci", "1.2345E+03")));
            yield return WallFixture("property/wall_real_foo_42", AllSchemas,
                (w, ctx, f) => w.WithVariantRealLiterals(ctx, "Foo_Bar", "Foo", 42.0,
                    ("dec_dot", "42."), ("dec_zero", "42.0"), ("sci", "4.2E+01")));
            yield return WallFixture("property/wall_real_foo_42_3", AllSchemas,
                (w, ctx, f) => w.WithVariantRealLiterals(ctx, "Foo_Bar", "Foo", 42.3,
                    ("dec", "42.3"), ("sci", "4.23E+01")));

            // Missing / Null / Multi-property / Multi-pset
            yield return WallFixture("property/wall_no_properties", AllSchemas,
                (w, ctx, f) => { });
            yield return WallFixture("property/wall_pset_null_prop", AllSchemas,
                (w, ctx, f) => w.WithVariantNullPropertySingle(ctx, "Foo_Bar", "AnotherProperty"));
            yield return WallFixture("property/wall_pset_without_foo", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "AnotherProperty", new IfcLabel("AnotherValue")));
            yield return WallFixture("property/wall_prop_foobar_x", AllSchemas,
                (w, ctx, f) => w.WithVariantPropertySingle(ctx, "Foo_Bar", "Foobar", new IfcLabel("x")));
            yield return WallFixture("property/wall_props_foobar_x_foobaz_x", AllSchemas,
                (w, ctx, f) => w.WithVariantProperties(ctx, t =>
                {
                    t.WithPropertySingle("Foo_Bar", "Foobar", new IfcLabel("x"));
                    t.WithPropertySingle("Foo_Bar", "Foobaz", new IfcLabel("x"));
                }));
            yield return WallFixture("property/wall_props_foobar_x_foobaz_y", AllSchemas,
                (w, ctx, f) => w.WithVariantProperties(ctx, t =>
                {
                    t.WithPropertySingle("Foo_Bar", "Foobar", new IfcLabel("x"));
                    t.WithPropertySingle("Foo_Bar", "Foobaz", new IfcLabel("y"));
                }));
            yield return WallFixture("property/wall_props_foobar_x_foobaz_z", AllSchemas,
                (w, ctx, f) => w.WithVariantProperties(ctx, t =>
                {
                    t.WithPropertySingle("Foo_Bar", "Foobar", new IfcLabel("x"));
                    t.WithPropertySingle("Foo_Bar", "Foobaz", new IfcLabel("z"));
                }));
            yield return WallFixture("property/wall_two_psets_both_have_foo", AllSchemas,
                (w, ctx, f) => w.WithVariantProperties(ctx, t =>
                {
                    t.WithPropertySingle("Foo_Bar", "Foo", new IfcLabel("Bar"));
                    t.WithPropertySingle("Foo_Baz", "AnotherProperty", new IfcLabel("AnotherValue"));
                    t.WithPropertySingle("Foo_Baz", "Foo", new IfcLabel("Bar"));
                }));
            yield return WallFixture("property/wall_two_psets_one_missing_foo", AllSchemas,
                (w, ctx, f) => w.WithVariantProperties(ctx, t =>
                {
                    t.WithPropertySingle("Foo_Bar", "Foo", new IfcLabel("Bar"));
                    t.WithPropertySingle("Foo_Baz", "AnotherProperty", new IfcLabel("AnotherValue"));
                }));

            // Type inheritance and occurrence override
            yield return new WallInheritsTypePropFooBarFixture();
            yield return new WallOverridesTypePropFooBarFixture();
        }

        private static IIfcFixture WallFixture(
            string modelId,
            IReadOnlyList<string> schemas,
            Action<IIfcWall, FixtureBuildContext, EntityCreator> configureWall) =>
            new DelegateWallPropertyFixture(modelId, schemas, configureWall);

        private sealed class DelegateWallPropertyFixture : IIfcFixture
        {
            private readonly Action<IIfcWall, FixtureBuildContext, EntityCreator> _configureWall;

            public DelegateWallPropertyFixture(
                string modelId,
                IReadOnlyList<string> schemas,
                Action<IIfcWall, FixtureBuildContext, EntityCreator> configureWall)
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
                    _configureWall(wall, ctx, factory);
                });
            }
        }

        private sealed class DoorPanelOperationSwingingFixture : IIfcFixture
        {
            public string ModelId => "property/door_panel_operation_swinging";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Door()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithDoorPanelProperties("Foo_Bar", IfcDoorPanelOperationEnum.SWINGING, IfcDoorPanelPositionEnum.LEFT, factory);
                });
            }
        }

        private sealed class FourWallTypesFireRatingFixture : IIfcFixture
        {
            public string ModelId => "property/four_walltypes_fire_rating";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();

                    var specs = new (string TypeName, string WallName, string? FireRating)[]
                    {
                        ("DEMO1", "WALL 1", null),
                        ("DEMO2", "WALL 2", "-/-/-"),
                        ("DEMO3", "WALL 3", "120/120/120"),
                        ("DEMO4", "WALL 4", "FOOBAR")
                    };

                    foreach (var (typeName, wallName, fireRating) in specs)
                    {
                        var wt = factory.WallType(t =>
                        {
                            t.Name = typeName;
                            t.PredefinedType = IfcWallTypeEnum.NOTDEFINED;
                        });
                        if (fireRating is not null)
                            wt.WithPropertySingle("Pset_WallCommon", "FireRating", new IfcLabel(fireRating));

                        factory.Wall(w => w.Name = wallName)
                            .WithDefaultPredefinedType(ctx)
                            .ContainedIn(storey, factory)
                            .WithType(wt, factory);
                    }
                });
            }
        }

        private sealed class MaterialCustomPsetFixture : IIfcFixture
        {
            private readonly bool _withPset;

            public MaterialCustomPsetFixture(string modelId, IReadOnlyList<string> schemas, bool withPset)
            {
                ModelId = modelId;
                TargetSchemas = schemas;
                _withPset = withPset;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas { get; }

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    model.CreateMinimalSpatialStructure(projectName: "P");
                    var mat = factory.Material(m => m.Name = "Concrete");
                    if (_withPset)
                        mat.WithMaterialPropertySingle("Custom_Pset", "Foo", new IfcLabel("Bar"), ctx.Builder);
                });
            }
        }

        private sealed class ProjectCustomPsetFixture : IIfcFixture
        {
            private readonly bool _withPset;

            public ProjectCustomPsetFixture(string modelId, IReadOnlyList<string> schemas, bool withPset)
            {
                ModelId = modelId;
                TargetSchemas = schemas;
                _withPset = withPset;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas { get; }

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    model.CreateMinimalSpatialStructure(projectName: "P");
                    if (_withPset)
                    {
                        var project = model.Instances.FirstOrDefault<IIfcProject>()!;
                        project.WithDirectPropertySingle("Custom_Pset", "Foo", new IfcLabel("Bar"), factory);
                    }
                });
            }
        }

        private sealed class WallInheritsTypePropFooBarFixture : IIfcFixture
        {
            public string ModelId => "property/wall_inherits_type_prop_foo_bar";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var wt = factory.WallType(t => t.PredefinedType = IfcWallTypeEnum.ELEMENTEDWALL);
                    wt.WithPropertySingle("Foo_Bar", "Foo", new IfcLabel("Bar"));

                    factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithType(wt, factory);
                });
            }
        }

        private sealed class WallOverridesTypePropFooBarFixture : IIfcFixture
        {
            public string ModelId => "property/wall_overrides_type_prop_foo_bar";
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var wt = factory.WallType(t => t.PredefinedType = IfcWallTypeEnum.ELEMENTEDWALL);
                    wt.WithPropertySingle("Foo_Bar", "Foo", new IfcLabel("Baz"));

                    var wall = factory.Wall()
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithType(wt, factory);
                    wall.WithPropertySingle("Foo_Bar", "Foo", new IfcLabel("Bar"));
                });
            }
        }
    }
}
