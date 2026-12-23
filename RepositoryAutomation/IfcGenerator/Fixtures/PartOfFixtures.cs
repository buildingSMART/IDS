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
    /// Fixtures for all 20 partof theme models.
    /// Uses CreateMinimalProject (no extra Site/Building/Storey containment) so that the ONLY
    /// spatial, aggregation, nesting, and grouping relationships are the exact ones under test.
    /// - 7 IFC4+ models use IfcFurniture, IfcSpace.PredefinedType, or IFC4 optional IfcInventory attributes.
    /// - 13 cross-schema models target IFC2X3, IFC4, and IFC4X3_ADD2.
    /// </summary>
    public static class PartOfFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };
        private static readonly string[] Ifc4PlusSchemas = { "IFC4", "IFC4X3_ADD2" };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            // Nesting (IfcFurniture is IFC4+ only)
            yield return Fixture("partof/accessory_nested_in_furniture", Ifc4PlusSchemas, (ctx, f, m, p) =>
            {
                var furniture = CreateFurniture(ctx, m);
                var accessory = f.DiscreteAccessory().WithDefaultPredefinedType(ctx);
                accessory.NestedIn(furniture, f);
            });
            yield return Fixture("partof/accessory_nested_in_furniture_waterbottle", Ifc4PlusSchemas, (ctx, f, m, p) =>
            {
                var furniture = CreateFurniture(ctx, m, objectType: "WATERBOTTLE", userDefined: true);
                var accessory = f.DiscreteAccessory().WithDefaultPredefinedType(ctx);
                accessory.NestedIn(furniture, f);
            });
            yield return Fixture("partof/fastener_in_accessory_in_furniture", Ifc4PlusSchemas, (ctx, f, m, p) =>
            {
                var furniture = CreateFurniture(ctx, m);
                var accessory = f.DiscreteAccessory().WithDefaultPredefinedType(ctx);
                var fastener = f.MechanicalFastener().WithDefaultPredefinedType(ctx);
                accessory.NestedIn(furniture, f);
                fastener.NestedIn(accessory, f);
            });

            // Unrelated negative tests (must NOT have extra spatial/group/aggregate links)
            yield return Fixture("partof/assembly_and_group_unrelated", AllSchemas, (ctx, f, m, p) =>
            {
                CreateElementAssembly(ctx, f);
                f.Group(g => { g.Name = "Unnamed"; g.Description = ""; });
            });
            yield return Fixture("partof/assembly_and_space_unrelated", AllSchemas, (ctx, f, m, p) =>
            {
                CreateElementAssembly(ctx, f);
                CreateSpace(ctx, f, m);
            });
            yield return Fixture("partof/assembly_and_wall_unrelated", AllSchemas, (ctx, f, m, p) =>
            {
                CreateElementAssembly(ctx, f);
                f.Wall().WithDefaultPredefinedType(ctx);
            });

            // Containment in Space
            yield return Fixture("partof/assembly_contained_in_space", AllSchemas, (ctx, f, m, p) =>
            {
                var assembly = CreateElementAssembly(ctx, f);
                var space = CreateSpace(ctx, f, m);
                assembly.ContainedIn(space, f);
            });
            yield return Fixture("partof/assembly_contained_in_space_burrow", Ifc4PlusSchemas, (ctx, f, m, p) =>
            {
                var assembly = CreateElementAssembly(ctx, f);
                var space = f.Space(s =>
                {
                    s.ObjectType = "BURROW";
                    s.PredefinedType = IfcSpaceTypeEnum.USERDEFINED;
                });
                assembly.ContainedIn(space, f);
            });

            // Grouping
            yield return Fixture("partof/assembly_grouped_in_group", AllSchemas, (ctx, f, m, p) =>
            {
                var assembly = CreateElementAssembly(ctx, f);
                var group = f.Group(g => { g.Name = "Unnamed"; g.Description = ""; });
                assembly.AssignedToGroup(group, f);
            });
            yield return Fixture("partof/assembly_grouped_in_inventory", Ifc4PlusSchemas, (ctx, f, m, p) =>
            {
                var assembly = CreateElementAssembly(ctx, f);
                var inventory = f.Inventory().WithDefaultPredefinedType(ctx);
                assembly.AssignedToGroup(inventory, f);
            });
            yield return Fixture("partof/assembly_grouped_in_inventory_bunny", Ifc4PlusSchemas, (ctx, f, m, p) =>
            {
                var assembly = CreateElementAssembly(ctx, f);
                var inventory = f.Inventory(inv =>
                {
                    inv.ObjectType = "BUNNY";
                    inv.PredefinedType = IfcInventoryTypeEnum.USERDEFINED;
                });
                assembly.AssignedToGroup(inventory, f);
            });

            // Aggregation (including indirect and PredefinedType)
            yield return Fixture("partof/beam_aggregated_in_baseslab", AllSchemas, (ctx, f, m, p) =>
            {
                var slab = f.Slab().WithVariantPredefinedType(ctx, IfcSlabTypeEnum.BASESLAB);
                var beam = f.Beam().WithDefaultPredefinedType(ctx);
                beam.AggregatedIn(slab, f);
            });
            yield return Fixture("partof/beam_aggregated_in_slab", AllSchemas, (ctx, f, m, p) =>
            {
                var slab = f.Slab().WithDefaultPredefinedType(ctx);
                var beam = f.Beam().WithDefaultPredefinedType(ctx);
                beam.AggregatedIn(slab, f);
            });
            yield return Fixture("partof/beam_aggregated_in_space", AllSchemas, (ctx, f, m, p) =>
            {
                p.Name = "TestProject";
                var space = CreateSpace(ctx, f, m);
                var beam = f.Beam().WithDefaultPredefinedType(ctx);
                space.AggregatedIn(p, f);
                beam.AggregatedIn(space, f);
            });
            yield return Fixture("partof/beam_aggregated_in_space_in_building", AllSchemas, (ctx, f, m, p) =>
            {
                p.Name = "TestProject";
                var building = CreateBuilding(f, m);
                var space = CreateSpace(ctx, f, m);
                var beam = f.Beam().WithDefaultPredefinedType(ctx);
                building.AggregatedIn(p, f);
                space.AggregatedIn(building, f);
                beam.AggregatedIn(space, f);
            });
            yield return Fixture("partof/beam_contained_in_space", AllSchemas, (ctx, f, m, p) =>
            {
                p.Name = "TestProject";
                var space = CreateSpace(ctx, f, m);
                var beam = f.Beam().WithDefaultPredefinedType(ctx);
                space.AggregatedIn(p, f);
                beam.ContainedIn(space, f);
            });
            yield return Fixture("partof/beam_contained_in_space_in_building", AllSchemas, (ctx, f, m, p) =>
            {
                p.Name = "TestProject";
                var building = CreateBuilding(f, m);
                var space = CreateSpace(ctx, f, m);
                var beam = f.Beam().WithDefaultPredefinedType(ctx);
                building.AggregatedIn(p, f);
                space.AggregatedIn(building, f);
                beam.ContainedIn(space, f);
            });
            yield return Fixture("partof/beam_in_slab_in_assembly", AllSchemas, (ctx, f, m, p) =>
            {
                var assembly = CreateElementAssembly(ctx, f);
                var slab = f.Slab().WithDefaultPredefinedType(ctx);
                var beam = f.Beam().WithDefaultPredefinedType(ctx);
                slab.AggregatedIn(assembly, f);
                beam.AggregatedIn(slab, f);
            });
            yield return Fixture("partof/wall_aggregated_in_assembly", AllSchemas, (ctx, f, m, p) =>
            {
                var assembly = CreateElementAssembly(ctx, f);
                var wall = f.Wall().WithDefaultPredefinedType(ctx);
                wall.AggregatedIn(assembly, f);
            });
        }

        private static IIfcElementAssembly CreateElementAssembly(FixtureBuildContext ctx, EntityCreator factory) =>
            factory.ElementAssembly().WithDefaultPredefinedType(ctx);

        private static IIfcSpace CreateSpace(FixtureBuildContext ctx, EntityCreator factory, IModel model)
        {
            return factory.Space(s =>
            {
                if (model.SchemaVersion == XbimSchemaVersion.Ifc2X3)
                {
                    s.CompositionType = IfcElementCompositionEnum.ELEMENT;
                    ((Xbim.Ifc2x3.ProductExtension.IfcSpace)s).InteriorOrExteriorSpace =
                        Xbim.Ifc2x3.ProductExtension.IfcInternalOrExternalEnum.NOTDEFINED;
                }
            }).WithDefaultPredefinedType(ctx);
        }

        private static IIfcBuilding CreateBuilding(EntityCreator factory, IModel model)
        {
            return factory.Building(b =>
            {
                if (model.SchemaVersion == XbimSchemaVersion.Ifc2X3)
                    b.CompositionType = IfcElementCompositionEnum.ELEMENT;
            });
        }

        private static IIfcObjectDefinition CreateFurniture(FixtureBuildContext ctx, IModel model, string? objectType = null, bool userDefined = false)
        {
            return model.SchemaVersion switch
            {
                XbimSchemaVersion.Ifc4 => model.Instances.New<Xbim.Ifc4.SharedFacilitiesElements.IfcFurniture>(fu =>
                {
                    if (objectType is not null) fu.ObjectType = objectType;
                    fu.PredefinedType = userDefined
                        ? IfcFurnitureTypeEnum.USERDEFINED
                        : ctx.Choose<IfcFurnitureTypeEnum?>(("unset", null), ("notdefined", IfcFurnitureTypeEnum.NOTDEFINED));
                }),
                XbimSchemaVersion.Ifc4x3 => model.Instances.New<Xbim.Ifc4x3.SharedFacilitiesElements.IfcFurniture>(fu =>
                {
                    if (objectType is not null) fu.ObjectType = objectType;
                    fu.PredefinedType = userDefined
                        ? Xbim.Ifc4x3.SharedFacilitiesElements.IfcFurnitureTypeEnum.USERDEFINED
                        : ctx.Choose<Xbim.Ifc4x3.SharedFacilitiesElements.IfcFurnitureTypeEnum?>(
                            ("unset", null),
                            ("notdefined", Xbim.Ifc4x3.SharedFacilitiesElements.IfcFurnitureTypeEnum.NOTDEFINED));
                }),
                _ => throw new NotSupportedException($"IfcFurniture is not supported in {model.SchemaVersion}.")
            };
        }

        private static IIfcFixture Fixture(
            string modelId,
            IReadOnlyList<string> schemas,
            Action<FixtureBuildContext, EntityCreator, IModel, IIfcProject> configure) =>
            new DelegatePartOfFixture(modelId, schemas, configure);

        private sealed class DelegatePartOfFixture : IIfcFixture
        {
            private readonly Action<FixtureBuildContext, EntityCreator, IModel, IIfcProject> _configure;

            public DelegatePartOfFixture(
                string modelId,
                IReadOnlyList<string> schemas,
                Action<FixtureBuildContext, EntityCreator, IModel, IIfcProject> configure)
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
                    var project = model.CreateMinimalProject();
                    _configure(ctx, factory, model.Model, project);
                });
            }
        }
    }
}
