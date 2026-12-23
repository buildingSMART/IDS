using System;
using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Common;
using Xbim.Common.Step21;
using Xbim.Ifc.Fluent;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Fixtures for all 23 entity theme models.
    /// - 8 IFC2X3-only models test the IFC2X3 occurrence-type mapping table (IfcFlowTerminal + IfcAirTerminalType).
    /// - wallstandardcase_minimal targets IFC2X3 and IFC4 (removed in IFC4X3_ADD2).
    /// - tasktype_userdefined_tasky and wall_overrides_type_predefined_x target IFC4 and IFC4X3_ADD2.
    /// - Remaining 12 models target IFC2X3, IFC4, and IFC4X3_ADD2 (with schema-aware PredefinedType via type in IFC2X3).
    /// </summary>
    public static class EntityFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };
        private static readonly string[] Ifc2x3Only = { "IFC2X3" };
        private static readonly string[] Ifc2x3AndIfc4 = { "IFC2X3", "IFC4" };
        private static readonly string[] Ifc4PlusSchemas = { "IFC4", "IFC4X3_ADD2" };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            // IFC2X3 occurrence-type mapping table tests
            yield return new Ifc2x3AirTerminalFixture("entity/ifc2x3_flowterminal_air_01", "AIR-01", Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum.NOTDEFINED);
            yield return new Ifc2x3AirTerminalFixture("entity/ifc2x3_flowterminal_airterminaltype_diffuser", null, Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum.DIFFUSER);
            yield return new Ifc2x3AirTerminalFixture("entity/ifc2x3_flowterminal_airterminaltype_grille", null, Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum.GRILLE);
            yield return new Ifc2x3AirTerminalFixture("entity/ifc2x3_flowterminal_airterminaltype_unset", null, Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum.NOTDEFINED);
            yield return new Ifc2x3AirTerminalFixture("entity/ifc2x3_flowterminal_airterminaltype_userdefined", null, Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum.USERDEFINED, elementType: "CUSTOM-VENT");
            yield return new Ifc2x3AirTerminalFixture("entity/ifc2x3_flowterminal_term_01", "TERM-01", Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum.NOTDEFINED);
            yield return SimpleFixture("entity/ifc2x3_wall_minimal", Ifc2x3Only, (ctx, f, m, s) =>
                f.Wall().WithDefaultPredefinedType(ctx).ContainedIn(s, f));

            // Minimal entity checks
            yield return SimpleFixture("entity/beam_minimal", AllSchemas, (ctx, f, m, s) =>
                f.Beam().WithDefaultPredefinedType(ctx).ContainedIn(s, f));
            yield return SimpleFixture("entity/slab_minimal", AllSchemas, (ctx, f, m, s) =>
                f.Slab().WithDefaultPredefinedType(ctx).ContainedIn(s, f));
            yield return SimpleFixture("entity/wallstandardcase_minimal", Ifc2x3AndIfc4, (ctx, f, m, s) =>
            {
                IIfcWallStandardCase wsc = m.SchemaVersion == XbimSchemaVersion.Ifc2X3
                    ? m.Instances.New<Xbim.Ifc2x3.SharedBldgElements.IfcWallStandardCase>()
                    : m.Instances.New<Xbim.Ifc4.SharedBldgElements.IfcWallStandardCase>();
                wsc.WithDefaultPredefinedType(ctx).ContainedIn(s, f);
            });

            // Type entities
            yield return SimpleFixture("entity/tasktype_userdefined_tasky", Ifc4PlusSchemas, (ctx, f, m, s) =>
            {
                if (m.SchemaVersion == XbimSchemaVersion.Ifc4)
                {
                    m.Instances.New<Xbim.Ifc4.ProcessExtension.IfcTaskType>(t =>
                    {
                        t.ProcessType = "TASKY";
                        t.PredefinedType = IfcTaskTypeEnum.USERDEFINED;
                    });
                }
                else
                {
                    m.Instances.New<Xbim.Ifc4x3.ProcessExtension.IfcTaskType>(t =>
                    {
                        t.ProcessType = "TASKY";
                        t.PredefinedType = Xbim.Ifc4x3.ProcessExtension.IfcTaskTypeEnum.USERDEFINED;
                    });
                }
            });
            yield return SimpleFixture("entity/walltype_elementedwall", AllSchemas, (ctx, f, m, s) =>
                f.WallType(t => t.PredefinedType = IfcWallTypeEnum.ELEMENTEDWALL));
            yield return SimpleFixture("entity/walltype_userdefined_waldo", AllSchemas, (ctx, f, m, s) =>
                f.WallType(t =>
                {
                    t.ElementType = "WALDO";
                    t.PredefinedType = IfcWallTypeEnum.USERDEFINED;
                }));

            // Wall PredefinedType & USERDEFINED (schema-aware: direct default / via_type variation on IFC4+, via_type on IFC2X3)
            yield return SimpleFixture("entity/wall_partitioning", AllSchemas, (ctx, f, m, s) =>
                f.Wall().WithVariantPredefinedType(ctx, IfcWallTypeEnum.PARTITIONING).ContainedIn(s, f));
            yield return SimpleFixture("entity/wall_solidwall", AllSchemas, (ctx, f, m, s) =>
                f.Wall().WithVariantPredefinedType(ctx, IfcWallTypeEnum.SOLIDWALL).ContainedIn(s, f));
            yield return SimpleFixture("entity/wall_userdefined_bazfoo", AllSchemas, (ctx, f, m, s) =>
                f.Wall().WithVariantUserDefinedType(ctx, "BAZFOO").ContainedIn(s, f));
            yield return SimpleFixture("entity/wall_userdefined_foobar", AllSchemas, (ctx, f, m, s) =>
                f.Wall().WithVariantUserDefinedType(ctx, "FOOBAR").ContainedIn(s, f));
            yield return SimpleFixture("entity/wall_userdefined_foobaz", AllSchemas, (ctx, f, m, s) =>
                f.Wall().WithVariantUserDefinedType(ctx, "FOOBAZ").ContainedIn(s, f));
            yield return SimpleFixture("entity/wall_userdefined_lowercase_waldo", AllSchemas, (ctx, f, m, s) =>
                f.Wall().WithVariantUserDefinedType(ctx, "waldo").ContainedIn(s, f));
            yield return SimpleFixture("entity/wall_userdefined_waldo", AllSchemas, (ctx, f, m, s) =>
                f.Wall().WithVariantUserDefinedType(ctx, "WALDO").ContainedIn(s, f));

            // Explicit PredefinedType inheritance & occurrence override
            yield return SimpleFixture("entity/wall_inherits_type_predefined_x", AllSchemas, (ctx, f, m, s) =>
            {
                var wt = f.WallType(t =>
                {
                    t.ElementType = "X";
                    t.PredefinedType = IfcWallTypeEnum.USERDEFINED;
                });
                f.Wall()
                    .WithDefaultPredefinedType(ctx)
                    .ContainedIn(s, f)
                    .WithType(wt, f);
            });
            yield return SimpleFixture("entity/wall_overrides_type_predefined_x", Ifc4PlusSchemas, (ctx, f, m, s) =>
            {
                var wt = f.WallType(t => t.PredefinedType = IfcWallTypeEnum.NOTDEFINED);
                f.Wall(w =>
                {
                    w.ObjectType = "X";
                    w.PredefinedType = IfcWallTypeEnum.USERDEFINED;
                })
                .ContainedIn(s, f)
                .WithType(wt, f);
            });
        }

        private static IIfcFixture SimpleFixture(
            string modelId,
            IReadOnlyList<string> schemas,
            Action<FixtureBuildContext, EntityCreator, IModel, IIfcBuildingStorey> configure) =>
            new DelegateEntityFixture(modelId, schemas, configure);

        private sealed class DelegateEntityFixture : IIfcFixture
        {
            private readonly Action<FixtureBuildContext, EntityCreator, IModel, IIfcBuildingStorey> _configure;

            public DelegateEntityFixture(
                string modelId,
                IReadOnlyList<string> schemas,
                Action<FixtureBuildContext, EntityCreator, IModel, IIfcBuildingStorey> configure)
            {
                ModelId = modelId;
                TargetSchemas = schemas;
                _configure = configure;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas { get; }

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    _configure(ctx, factory, model.Model, storey);
                });
            }
        }

        private sealed class Ifc2x3AirTerminalFixture : IIfcFixture
        {
            private readonly string? _name;
            private readonly Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum _predefinedType;
            private readonly string? _elementType;

            public Ifc2x3AirTerminalFixture(
                string modelId,
                string? name,
                Xbim.Ifc2x3.HVACDomain.IfcAirTerminalTypeEnum predefinedType,
                string? elementType = null)
            {
                ModelId = modelId;
                _name = name;
                _predefinedType = predefinedType;
                _elementType = elementType;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas => Ifc2x3Only;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    var type = model.Model.Instances.New<Xbim.Ifc2x3.HVACDomain.IfcAirTerminalType>(t =>
                    {
                        t.PredefinedType = _predefinedType;
                        if (_elementType is not null)
                            t.ElementType = _elementType;
                    });
                    var terminal = model.Model.Instances.New<Xbim.Ifc2x3.SharedBldgServiceElements.IfcFlowTerminal>(ft =>
                    {
                        if (_name is not null)
                            ft.Name = _name;
                    });
                    ((IIfcProduct)terminal).ContainedIn(storey, factory);
                    ((IIfcObject)terminal).WithType(type, factory);
                });
            }
        }
    }
}
