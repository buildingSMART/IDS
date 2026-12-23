using System;
using IfcGenerator.Core;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Common.Step21;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.VariantExtensions
{
    /// <summary>
    /// Variation-aware entity defaults and schema-aware PredefinedType / USERDEFINED helpers.
    /// </summary>
    public static class VariantEntityExtensions
    {
        /// <summary>
        /// Sets a wall's PredefinedType using schema-appropriate attachment:
        /// - IFC2X3: IfcWall has no PredefinedType, so attaches an IfcWallType with the PredefinedType.
        /// - IFC4 / IFC4X3_ADD2: sets directly on IfcWall (default), or via IfcWallType when --expand-variations is enabled.
        /// </summary>
        public static IIfcWall WithVariantPredefinedType(this IIfcWall wall, FixtureBuildContext ctx, IfcWallTypeEnum predefinedType)
        {
            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
            {
                var wt = ctx.Builder.Factory.WallType(t => t.PredefinedType = predefinedType);
                return wall.WithType(wt, ctx.Builder.Factory);
            }

            var mode = ctx.Choose(("direct", AttachmentMode.Direct), ("via_type", AttachmentMode.ViaType));
            if (mode == AttachmentMode.Direct)
            {
                wall.PredefinedType = predefinedType;
            }
            else
            {
                wall.PredefinedType = null;
                var wt = ctx.Builder.Factory.WallType(t => t.PredefinedType = predefinedType);
                wall.WithType(wt, ctx.Builder.Factory);
            }
            return wall;
        }

        /// <summary>
        /// Sets a wall's USERDEFINED PredefinedType + ObjectType/ElementType using schema-appropriate attachment:
        /// - IFC2X3: attaches an IfcWallType(PredefinedType=USERDEFINED, ElementType=userDefinedType).
        /// - IFC4 / IFC4X3_ADD2: sets directly on IfcWall (default), or via IfcWallType when --expand-variations is enabled.
        /// </summary>
        public static IIfcWall WithVariantUserDefinedType(this IIfcWall wall, FixtureBuildContext ctx, string userDefinedType)
        {
            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
            {
                var wt = ctx.Builder.Factory.WallType(t =>
                {
                    t.PredefinedType = IfcWallTypeEnum.USERDEFINED;
                    t.ElementType = userDefinedType;
                });
                return wall.WithType(wt, ctx.Builder.Factory);
            }

            var mode = ctx.Choose(("direct", AttachmentMode.Direct), ("via_type", AttachmentMode.ViaType));
            if (mode == AttachmentMode.Direct)
            {
                wall.PredefinedType = IfcWallTypeEnum.USERDEFINED;
                wall.ObjectType = userDefinedType;
            }
            else
            {
                wall.PredefinedType = null;
                var wt = ctx.Builder.Factory.WallType(t =>
                {
                    t.PredefinedType = IfcWallTypeEnum.USERDEFINED;
                    t.ElementType = userDefinedType;
                });
                wall.WithType(wt, ctx.Builder.Factory);
            }
            return wall;
        }

        /// <summary>
        /// Sets a slab's PredefinedType directly (default) or via IfcSlabType when --expand-variations is enabled.
        /// </summary>
        public static IIfcSlab WithVariantPredefinedType(this IIfcSlab slab, FixtureBuildContext ctx, IfcSlabTypeEnum predefinedType)
        {
            var mode = ctx.Choose(("direct", AttachmentMode.Direct), ("via_type", AttachmentMode.ViaType));
            if (mode == AttachmentMode.Direct)
            {
                slab.PredefinedType = predefinedType;
            }
            else
            {
                slab.PredefinedType = null;
                var st = ctx.Builder.Factory.SlabType(t => t.PredefinedType = predefinedType);
                slab.WithType(st, ctx.Builder.Factory);
            }
            return slab;
        }

        public static IIfcWall WithDefaultPredefinedType(this IIfcWall wall, FixtureBuildContext ctx)
        {
            if (wall is null) throw new ArgumentNullException(nameof(wall));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            // IfcWall has no PredefinedType attribute in IFC2X3
            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return wall;

            wall.PredefinedType = ctx.Choose<IfcWallTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcWallTypeEnum.NOTDEFINED));
            return wall;
        }

        public static IIfcSlab WithDefaultPredefinedType(this IIfcSlab slab, FixtureBuildContext ctx)
        {
            if (slab is null) throw new ArgumentNullException(nameof(slab));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            slab.PredefinedType = ctx.Choose<IfcSlabTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcSlabTypeEnum.NOTDEFINED));
            return slab;
        }

        public static IIfcBeam WithDefaultPredefinedType(this IIfcBeam beam, FixtureBuildContext ctx)
        {
            if (beam is null) throw new ArgumentNullException(nameof(beam));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return beam;

            beam.PredefinedType = ctx.Choose<IfcBeamTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcBeamTypeEnum.NOTDEFINED));
            return beam;
        }

        public static IIfcColumn WithDefaultPredefinedType(this IIfcColumn column, FixtureBuildContext ctx)
        {
            if (column is null) throw new ArgumentNullException(nameof(column));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return column;

            column.PredefinedType = ctx.Choose<IfcColumnTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcColumnTypeEnum.NOTDEFINED));
            return column;
        }

        public static IIfcDoor WithDefaultPredefinedType(this IIfcDoor door, FixtureBuildContext ctx)
        {
            if (door is null) throw new ArgumentNullException(nameof(door));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return door;

            door.PredefinedType = ctx.Choose<IfcDoorTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcDoorTypeEnum.NOTDEFINED));
            return door;
        }

        public static IIfcStairFlight WithDefaultPredefinedType(this IIfcStairFlight stairFlight, FixtureBuildContext ctx)
        {
            if (stairFlight is null) throw new ArgumentNullException(nameof(stairFlight));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return stairFlight;

            stairFlight.PredefinedType = ctx.Choose<IfcStairFlightTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcStairFlightTypeEnum.NOTDEFINED));
            return stairFlight;
        }

        public static IIfcTask WithDefaultPredefinedType(this IIfcTask task, FixtureBuildContext ctx)
        {
            if (task is null) throw new ArgumentNullException(nameof(task));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return task;

            task.PredefinedType = ctx.Choose<IfcTaskTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcTaskTypeEnum.NOTDEFINED));
            return task;
        }

        public static IIfcDiscreteAccessory WithDefaultPredefinedType(this IIfcDiscreteAccessory accessory, FixtureBuildContext ctx)
        {
            if (accessory is null) throw new ArgumentNullException(nameof(accessory));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return accessory;

            accessory.PredefinedType = ctx.Choose<IfcDiscreteAccessoryTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcDiscreteAccessoryTypeEnum.NOTDEFINED));
            return accessory;
        }

        public static IIfcMechanicalFastener WithDefaultPredefinedType(this IIfcMechanicalFastener fastener, FixtureBuildContext ctx)
        {
            if (fastener is null) throw new ArgumentNullException(nameof(fastener));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return fastener;

            fastener.PredefinedType = ctx.Choose<IfcMechanicalFastenerTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcMechanicalFastenerTypeEnum.NOTDEFINED));
            return fastener;
        }

        public static IIfcElementAssembly WithDefaultPredefinedType(this IIfcElementAssembly assembly, FixtureBuildContext ctx)
        {
            if (assembly is null) throw new ArgumentNullException(nameof(assembly));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            // PredefinedType is mandatory on IfcElementAssembly in IFC2X3
            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
            {
                assembly.PredefinedType = IfcElementAssemblyTypeEnum.NOTDEFINED;
                return assembly;
            }

            assembly.PredefinedType = ctx.Choose<IfcElementAssemblyTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcElementAssemblyTypeEnum.NOTDEFINED));
            return assembly;
        }

        public static IIfcSpace WithDefaultPredefinedType(this IIfcSpace space, FixtureBuildContext ctx)
        {
            if (space is null) throw new ArgumentNullException(nameof(space));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return space;

            space.PredefinedType = ctx.Choose<IfcSpaceTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcSpaceTypeEnum.NOTDEFINED));
            return space;
        }

        public static IIfcInventory WithDefaultPredefinedType(this IIfcInventory inventory, FixtureBuildContext ctx)
        {
            if (inventory is null) throw new ArgumentNullException(nameof(inventory));
            if (ctx is null) throw new ArgumentNullException(nameof(ctx));

            if (ctx.Schema == XbimSchemaVersion.Ifc2X3)
                return inventory;

            inventory.PredefinedType = ctx.Choose<IfcInventoryTypeEnum?>(
                ("unset", null),
                ("notdefined", IfcInventoryTypeEnum.NOTDEFINED));
            return inventory;
        }
    }
}
