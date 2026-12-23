using System;
using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Common;
using Xbim.Common.Step21;
using Xbim.Ifc.Fluent;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.MeasureResource;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Fixtures for all 28 remaining attribute theme models (attribute/wall_name_foobar is in ProofOfPrincipleFixtures).
    /// - 11 IFC4+ models use IfcTaskTime, IfcClassification.EditionDate (IfcDate), IfcPerson.Identification, or IfcStairFlight.NumberOfRisers.
    /// - 17 cross-schema models target IFC2X3, IFC4, and IFC4X3_ADD2.
    /// </summary>
    public static class AttributeFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };
        private static readonly string[] Ifc4PlusSchemas = { "IFC4", "IFC4X3_ADD2" };

        private static readonly string Identifier255 =
            "12345678901234567890123456789012345678901234567890" +
            "12345678901234567890123456789012345678901234567890" +
            "12345678901234567890123456789012345678901234567890" +
            "12345678901234567890123456789012345678901234567890" +
            "1234567890123456789012345678901234567890123456789012345";

        private static readonly string NonAsciiName = "\u266BDon't\u00C4rgerh\u00F4tel\u040A\u0435\u0442";

        public static IEnumerable<IIfcFixture> GetAll()
        {
            // Geometry / Resource / Collection attributes
            yield return ProjectFixture("attribute/cartesian_point_origin", AllSchemas, (ctx, f, m) =>
                f.CartesianPoint(p => { p.Coordinates.Add(0.0); p.Coordinates.Add(0.0); p.Coordinates.Add(0.0); }));

            yield return ProjectFixture("attribute/classification_date_2022_01_01", Ifc4PlusSchemas, (ctx, f, m) =>
                f.CreateClassification("Name", editionDate: "2022-01-01"));

            yield return ProjectFixture("attribute/classification_date_with_tz", Ifc4PlusSchemas, (ctx, f, m) =>
                f.CreateClassification("Name", editionDate: "2022-01-01+00:00"));

            yield return ProjectFixture("attribute/material_layer_set_foo", AllSchemas, (ctx, f, m) =>
                f.MaterialLayerSet(ls =>
                {
                    ls.LayerSetName = "Foo";
                    ls.MaterialLayers.Add(f.MaterialLayer(l => l.LayerThickness = 1.0));
                }));

            yield return ProjectFixture("attribute/person_and_organization", AllSchemas, (ctx, f, m) =>
            {
                var person = f.Person();
                var org = f.Organization(o => o.Name = "Foo");
                f.PersonAndOrganization(po =>
                {
                    po.ThePerson = person;
                    po.TheOrganization = org;
                });
            });

            yield return ProjectFixture("attribute/person_id_255_chars", Ifc4PlusSchemas, (ctx, f, m) =>
                f.Person(p => p.Identification = Identifier255));

            yield return ProjectFixture("attribute/presentation_layer_empty_styles", AllSchemas, (ctx, f, m) =>
                CreatePresentationLayerWithStyle(ctx, f, layerOn: true));

            yield return ProjectFixture("attribute/presentation_layer_unknown_on", AllSchemas, (ctx, f, m) =>
                CreatePresentationLayerWithStyle(ctx, f, layerOn: null));

            yield return ProjectFixture("attribute/quantity_count_zero", AllSchemas, (ctx, f, m) =>
                f.QuantityCount(q =>
                {
                    q.Name = "Foobar";
                    q.CountValue = 0.0;
                }));

            // RefractionIndex with STEP21 real-literal variations
            yield return ProjectFixture("attribute/refraction_index_1234_5", AllSchemas, (ctx, f, m) =>
            {
                var literal = ctx.Choose(("dec", "1234.5"), ("sci", "1.2345E+03"));
                f.SurfaceStyleRefraction(s => s.RefractionIndex = 1234.5);
                if (literal != "1234.5")
                    ctx.AddStep21Transform(step => step.Replace("IFCSURFACESTYLEREFRACTION(1234.5,$);", $"IFCSURFACESTYLEREFRACTION({literal},$);"));
            });

            yield return ProjectFixture("attribute/refraction_index_42_3", AllSchemas, (ctx, f, m) =>
            {
                var literal = ctx.Choose(("dec", "42.3"), ("sci", "4.23E+01"));
                f.SurfaceStyleRefraction(s => s.RefractionIndex = 42.3);
                if (literal != "42.3")
                    ctx.AddStep21Transform(step => step.Replace("IFCSURFACESTYLEREFRACTION(42.3,$);", $"IFCSURFACESTYLEREFRACTION({literal},$);"));
            });

            yield return SpatialFixture("attribute/rel_connects_path_empty_priorities", AllSchemas, (ctx, f, m, s) =>
            {
                var w1 = f.Wall().WithDefaultPredefinedType(ctx).ContainedIn(s, f);
                var w2 = f.Wall().WithDefaultPredefinedType(ctx).ContainedIn(s, f);
                f.RelConnectsPathElements(rel =>
                {
                    rel.RelatingElement = w1;
                    rel.RelatedElement = w2;
                    rel.RelatedConnectionType = IfcConnectionTypeEnum.ATSTART;
                    rel.RelatingConnectionType = IfcConnectionTypeEnum.ATEND;
                });
            });

            yield return SpatialFixture("attribute/stairflight_42_risers", Ifc4PlusSchemas, (ctx, f, m, s) =>
                f.StairFlight(sf => sf.NumberOfRisers = 42).WithDefaultPredefinedType(ctx).ContainedIn(s, f));

            yield return ProjectFixture("attribute/surface_style_diffuse_colour_ratio", AllSchemas, (ctx, f, m) =>
            {
                var white = f.ColourRgb(c => { c.Red = 1.0; c.Green = 1.0; c.Blue = 1.0; });
                f.SurfaceStyleRendering(r =>
                {
                    r.SurfaceColour = white;
                    r.DiffuseColour = new IfcNormalisedRatioMeasure(0.5);
                    r.ReflectanceMethod = IfcReflectanceMethodEnum.FLAT;
                });
            });

            yield return ProjectFixture("attribute/surface_style_diffuse_colour_rgb", AllSchemas, (ctx, f, m) =>
            {
                var c1 = f.ColourRgb(c => { c.Red = 1.0; c.Green = 1.0; c.Blue = 1.0; });
                var c2 = f.ColourRgb(c => { c.Red = 1.0; c.Green = 1.0; c.Blue = 1.0; });
                f.SurfaceStyleRendering(r =>
                {
                    r.SurfaceColour = c1;
                    r.DiffuseColour = c2;
                    r.ReflectanceMethod = IfcReflectanceMethodEnum.FLAT;
                });
            });

            // Task & TaskTime
            yield return ProjectFixture("attribute/task_is_milestone_false", AllSchemas, (ctx, f, m) =>
                f.Task(t =>
                {
                    t.IsMilestone = false;
                    if (m.SchemaVersion == XbimSchemaVersion.Ifc2X3)
                        ((Xbim.Ifc2x3.ProcessExtension.IfcTask)t).TaskId = "T1";
                }).WithDefaultPredefinedType(ctx));

            yield return ProjectFixture("attribute/task_with_tasktime_milestone_false", Ifc4PlusSchemas, (ctx, f, m) =>
                CreateTaskWithTaskTime(ctx, m, isMilestone: false));

            yield return ProjectFixture("attribute/task_with_tasktime_milestone_true", Ifc4PlusSchemas, (ctx, f, m) =>
                CreateTaskWithTaskTime(ctx, m, isMilestone: true));

            yield return ProjectFixture("attribute/tasktime_duration_p0d", Ifc4PlusSchemas, (ctx, f, m) =>
                CreateTaskTime(m, name: null, scheduleDuration: "P0D", isCritical: null));

            yield return ProjectFixture("attribute/tasktime_duration_p2d", Ifc4PlusSchemas, (ctx, f, m) =>
                CreateTaskTime(m, name: "Name", scheduleDuration: "P2D", isCritical: null));

            yield return ProjectFixture("attribute/tasktime_duration_pt16h", Ifc4PlusSchemas, (ctx, f, m) =>
                CreateTaskTime(m, name: "Name", scheduleDuration: "PT16H", isCritical: null));

            yield return ProjectFixture("attribute/tasktime_is_critical_false", Ifc4PlusSchemas, (ctx, f, m) =>
                CreateTaskTime(m, name: null, scheduleDuration: null, isCritical: false));

            yield return ProjectFixture("attribute/tasktime_is_critical_true", Ifc4PlusSchemas, (ctx, f, m) =>
                CreateTaskTime(m, name: null, scheduleDuration: null, isCritical: true));

            // Wall attributes
            yield return SpatialFixture("attribute/wall_description_bar", AllSchemas, (ctx, f, m, s) =>
                f.Wall(w => w.Description = "Bar").WithDefaultPredefinedType(ctx).ContainedIn(s, f));

            yield return SpatialFixture("attribute/wall_name_empty", AllSchemas, (ctx, f, m, s) =>
                f.Wall(w => w.Name = "").WithDefaultPredefinedType(ctx).ContainedIn(s, f));

            yield return SpatialFixture("attribute/wall_name_foobar", AllSchemas, (ctx, f, m, s) =>
                f.Wall(w => w.Name = "Foobar").WithDefaultPredefinedType(ctx).ContainedIn(s, f));

            yield return SpatialFixture("attribute/wall_name_lowercase_foobar", AllSchemas, (ctx, f, m, s) =>
                f.Wall(w => w.Name = "foobar").WithDefaultPredefinedType(ctx).ContainedIn(s, f));

            yield return SpatialFixture("attribute/wall_name_non_ascii", AllSchemas, (ctx, f, m, s) =>
            {
                f.Wall(w => w.Name = NonAsciiName).WithDefaultPredefinedType(ctx).ContainedIn(s, f);
                var useX2Only = ctx.Choose(("x2", true), ("x1", false));
                if (useX2Only)
                {
                    ctx.AddStep21Transform(step => step
                        .Replace(@"\X\C4", @"\X2\00C4\X0\")
                        .Replace(@"\X\F4", @"\X2\00F4\X0\"));
                }
            });

            yield return SpatialFixture("attribute/wall_with_walltype_description_foobar", AllSchemas, (ctx, f, m, s) =>
            {
                var wt = f.WallType(t =>
                {
                    t.Description = "Foobar";
                    t.PredefinedType = IfcWallTypeEnum.ELEMENTEDWALL;
                });
                f.Wall().WithDefaultPredefinedType(ctx).ContainedIn(s, f).WithType(wt, f);
            });
        }

        private static void CreatePresentationLayerWithStyle(FixtureBuildContext ctx, EntityCreator factory, bool? layerOn)
        {
            var pt = factory.CartesianPoint(p => { p.Coordinates.Add(0.0); p.Coordinates.Add(0.0); p.Coordinates.Add(0.0); });
            factory.PresentationLayerWithStyle(pl =>
            {
                pl.Name = "Foo";
                pl.AssignedItems.Add(pt);
                // xBIM maps raw EXPRESS LOGICAL on LayerOn to bool? (null -> $), so write .T. for validation
                // and emit .U. (UNKNOWN) via Step21Transform when layerOn is null.
                pl.LayerOn = layerOn ?? true;
                pl.LayerFrozen = false;
                pl.LayerBlocked = false;
            });

            if (!layerOn.HasValue)
            {
                ctx.AddStep21Transform(step =>
                    step.Replace(",$,.T.,.F.,.F.,());", ",$,.U.,.F.,.F.,());"));
            }
        }

        private static void CreateTaskWithTaskTime(FixtureBuildContext ctx, IModel model, bool isMilestone)
        {
            IIfcTask task;
            if (model.SchemaVersion == XbimSchemaVersion.Ifc4)
            {
                var tt = model.Instances.New<Xbim.Ifc4.DateTimeResource.IfcTaskTime>();
                task = model.Instances.New<Xbim.Ifc4.ProcessExtension.IfcTask>(t =>
                {
                    t.IsMilestone = isMilestone;
                    t.TaskTime = tt;
                });
            }
            else
            {
                var tt = model.Instances.New<Xbim.Ifc4x3.DateTimeResource.IfcTaskTime>();
                task = model.Instances.New<Xbim.Ifc4x3.ProcessExtension.IfcTask>(t =>
                {
                    t.IsMilestone = isMilestone;
                    t.TaskTime = tt;
                });
            }
            task.WithDefaultPredefinedType(ctx);
        }

        private static void CreateTaskTime(IModel model, string? name, string? scheduleDuration, bool? isCritical)
        {
            if (model.SchemaVersion == XbimSchemaVersion.Ifc4)
            {
                model.Instances.New<Xbim.Ifc4.DateTimeResource.IfcTaskTime>(tt =>
                {
                    if (name is not null) tt.Name = name;
                    if (scheduleDuration is not null) tt.ScheduleDuration = scheduleDuration;
                    if (isCritical.HasValue) tt.IsCritical = isCritical.Value;
                });
            }
            else
            {
                model.Instances.New<Xbim.Ifc4x3.DateTimeResource.IfcTaskTime>(tt =>
                {
                    if (name is not null) tt.Name = name;
                    if (scheduleDuration is not null) tt.ScheduleDuration = scheduleDuration;
                    if (isCritical.HasValue) tt.IsCritical = isCritical.Value;
                });
            }
        }

        private static IIfcFixture ProjectFixture(
            string modelId,
            IReadOnlyList<string> schemas,
            Action<FixtureBuildContext, EntityCreator, IModel> configure) =>
            new DelegateAttributeFixture(modelId, schemas, (ctx, f, m) =>
            {
                m.CreateMinimalProject();
                configure(ctx, f, m.Model);
            });

        private static IIfcFixture SpatialFixture(
            string modelId,
            IReadOnlyList<string> schemas,
            Action<FixtureBuildContext, EntityCreator, IModel, IIfcBuildingStorey> configure) =>
            new DelegateAttributeFixture(modelId, schemas, (ctx, f, m) =>
            {
                var storey = m.CreateMinimalSpatialStructure();
                configure(ctx, f, m.Model, storey);
            });

        private sealed class DelegateAttributeFixture : IIfcFixture
        {
            private readonly Action<FixtureBuildContext, EntityCreator, IModelInstanceBuilder> _configure;

            public DelegateAttributeFixture(
                string modelId,
                IReadOnlyList<string> schemas,
                Action<FixtureBuildContext, EntityCreator, IModelInstanceBuilder> configure)
            {
                ModelId = modelId;
                TargetSchemas = schemas;
                _configure = configure;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas { get; }

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) => _configure(ctx, factory, model));
            }
        }
    }
}
