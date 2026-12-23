using System.Linq;
using IfcGenerator.Core;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Common.Step21;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.VariantExtensions
{
    public enum MaterialStructureMode
    {
        Single,
        List,
        LayerSet,
        LayerSetUsage,
        ConstituentSet,
        ProfileSet,
        ProfileSetUsage
    }

    /// <summary>
    /// Schema- and variation-aware material helpers expanding direct (occurrence) vs inherited (via type)
    /// attachment, schema-dependent material structures (including *Usage wrappers on occurrences),
    /// and single-item vs multi-item sets through FixtureBuildContext.
    /// </summary>
    public static class VariantMaterialExtensions
    {
        public static T WithVariantMaterial<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            IIfcMaterialSelect material)
            where T : IIfcObject
        {
            var target = ChooseAttachmentTarget(occurrence, ctx, out _);
            target.WithMaterial(material, ctx.Builder.Factory);
            return occurrence;
        }

        public static T WithVariantMaterial<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            string name,
            string? category = null)
            where T : IIfcObject
        {
            var target = ChooseAttachmentTarget(occurrence, ctx, out _);
            target.WithMaterial(name, ctx.Builder.Factory, category);
            return occurrence;
        }

        /// <summary>
        /// Attaches a material using schema-appropriate material-structure variations:
        /// - IFC2X3: single, list, layer_set (+ layer_set_usage on direct occurrence)
        /// - IFC4 / IFC4X3_ADD2: single, list, layer_set, constituent_set, profile_set
        ///   (+ layer_set_usage, profile_set_usage on direct occurrence)
        /// Optionally expands occurrence (direct) vs type (via_type) attachment and
        /// single_item vs multi_item (prepends non-matching "Other" item) in sets/lists.
        /// </summary>
        public static T WithVariantMaterialStructure<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            string materialName,
            string? materialCategory = null,
            bool expandAttachment = true,
            bool expandMultiItem = false)
            where T : IIfcObject
        {
            IIfcDefinitionSelect target = occurrence;
            var isDirect = true;
            if (expandAttachment)
                target = ChooseAttachmentTarget(occurrence, ctx, out isDirect);

            AttachVariantMaterialStructure(target, ctx, materialName, materialCategory, allowUsage: isDirect, expandMultiItem: expandMultiItem);
            return occurrence;
        }

        /// <summary>
        /// Attaches a material to any IIfcDefinitionSelect (e.g. an explicit IfcTypeObject)
        /// using schema-appropriate material-structure variations.
        /// </summary>
        public static T AttachVariantMaterialStructure<T>(
            this T target,
            FixtureBuildContext ctx,
            string materialName,
            string? materialCategory = null,
            bool allowUsage = false,
            bool expandMultiItem = false)
            where T : IIfcDefinitionSelect
        {
            var isIfc2x3 = ctx.Builder.Model.SchemaVersion == XbimSchemaVersion.Ifc2X3;
            MaterialStructureMode structure;
            if (isIfc2x3)
            {
                structure = allowUsage
                    ? ctx.Choose(
                        ("single", MaterialStructureMode.Single),
                        ("list", MaterialStructureMode.List),
                        ("layer_set", MaterialStructureMode.LayerSet),
                        ("layer_set_usage", MaterialStructureMode.LayerSetUsage))
                    : ctx.Choose(
                        ("single", MaterialStructureMode.Single),
                        ("list", MaterialStructureMode.List),
                        ("layer_set", MaterialStructureMode.LayerSet));
            }
            else
            {
                structure = allowUsage
                    ? ctx.Choose(
                        ("single", MaterialStructureMode.Single),
                        ("list", MaterialStructureMode.List),
                        ("layer_set", MaterialStructureMode.LayerSet),
                        ("layer_set_usage", MaterialStructureMode.LayerSetUsage),
                        ("constituent_set", MaterialStructureMode.ConstituentSet),
                        ("profile_set", MaterialStructureMode.ProfileSet),
                        ("profile_set_usage", MaterialStructureMode.ProfileSetUsage))
                    : ctx.Choose(
                        ("single", MaterialStructureMode.Single),
                        ("list", MaterialStructureMode.List),
                        ("layer_set", MaterialStructureMode.LayerSet),
                        ("constituent_set", MaterialStructureMode.ConstituentSet),
                        ("profile_set", MaterialStructureMode.ProfileSet));
            }

            var multiItem = expandMultiItem && structure != MaterialStructureMode.Single && ChooseMultiItem(ctx);
            var factory = ctx.Builder.Factory;
            var model = ctx.Builder.Model;

            switch (structure)
            {
                case MaterialStructureMode.Single:
                    target.WithMaterial(materialName, factory, materialCategory);
                    break;

                case MaterialStructureMode.List:
                    var listItems = multiItem
                        ? new[] { ("Other", (string?)null), (materialName, materialCategory) }
                        : new[] { (materialName, materialCategory) };
                    target.WithMaterialList(factory, listItems);
                    break;

                case MaterialStructureMode.LayerSet:
                case MaterialStructureMode.LayerSetUsage:
                    var layers = multiItem
                        ? new[] { ("Other", (string?)null, 1.0, (string?)null, (string?)null), (materialName, materialCategory, 1.0, (string?)null, (string?)null) }
                        : new[] { (materialName, materialCategory, 1.0, (string?)null, (string?)null) };
                    if (structure == MaterialStructureMode.LayerSetUsage)
                        target.WithMaterialLayerSetUsage("Unnamed", factory, layers);
                    else
                        target.WithMaterialLayerSet("Unnamed", factory, layers);
                    break;

                case MaterialStructureMode.ConstituentSet:
                    var constituents = multiItem
                        ? new[] { ("Other", (string?)null, "Other", (string?)null), ("Unnamed", (string?)null, materialName, materialCategory) }
                        : new[] { ("Unnamed", (string?)null, materialName, materialCategory) };
                    target.WithMaterialConstituentSet("Unnamed", model, factory, constituents);
                    break;

                case MaterialStructureMode.ProfileSet:
                case MaterialStructureMode.ProfileSetUsage:
                    var profiles = multiItem
                        ? new[] { ("Other", (string?)null, "Other", (string?)null, 1.0), ("Unnamed", (string?)null, materialName, materialCategory, 1.0) }
                        : new[] { ("Unnamed", (string?)null, materialName, materialCategory, 1.0) };
                    if (structure == MaterialStructureMode.ProfileSetUsage)
                        target.WithMaterialProfileSetUsage("Unnamed", model, factory, profiles);
                    else
                        target.WithMaterialProfileSet("Unnamed", model, factory, profiles);
                    break;
            }

            return target;
        }

        public static T WithVariantMaterialList<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            bool expandMultiItem,
            params (string Name, string? Category)[] materials)
            where T : IIfcObject
        {
            var target = ChooseAttachmentTarget(occurrence, ctx, out _);
            var items = expandMultiItem && materials.Length > 0 && ChooseMultiItem(ctx)
                ? new[] { ("Other", (string?)null) }.Concat(materials).ToArray()
                : materials;

            target.WithMaterialList(ctx.Builder.Factory, items);
            return occurrence;
        }

        public static T WithVariantMaterialLayerSet<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            string? layerSetName,
            bool expandMultiItem,
            params (string MaterialName, string? MaterialCategory, double Thickness, string? LayerName, string? LayerCategory)[] layers)
            where T : IIfcObject
        {
            var target = ChooseAttachmentTarget(occurrence, ctx, out var isDirect);
            var useUsage = isDirect && ctx.Choose(("set", false), ("usage", true));
            var items = expandMultiItem && layers.Length > 0 && ChooseMultiItem(ctx)
                ? new[] { ("Other", (string?)null, 1.0, (string?)"Other", (string?)"Other") }.Concat(layers).ToArray()
                : layers;

            if (useUsage)
                target.WithMaterialLayerSetUsage(layerSetName, ctx.Builder.Factory, items);
            else
                target.WithMaterialLayerSet(layerSetName, ctx.Builder.Factory, items);
            return occurrence;
        }

        public static T WithVariantMaterialConstituentSet<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            string? setName,
            bool expandMultiItem,
            params (string ConstituentName, string? ConstituentCategory, string MaterialName, string? MaterialCategory)[] constituents)
            where T : IIfcObject
        {
            var target = ChooseAttachmentTarget(occurrence, ctx, out _);
            var items = expandMultiItem && constituents.Length > 0 && ChooseMultiItem(ctx)
                ? new[] { ("Other", (string?)"Other", "Other", (string?)"Other") }.Concat(constituents).ToArray()
                : constituents;

            target.WithMaterialConstituentSet(setName, ctx.Builder.Model, ctx.Builder.Factory, items);
            return occurrence;
        }

        public static T WithVariantMaterialProfileSet<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            string? setName,
            bool expandMultiItem,
            params (string ProfileName, string? ProfileCategory, string MaterialName, string? MaterialCategory, double CircleRadius)[] profiles)
            where T : IIfcObject
        {
            var target = ChooseAttachmentTarget(occurrence, ctx, out var isDirect);
            var useUsage = isDirect && ctx.Choose(("set", false), ("usage", true));
            var items = expandMultiItem && profiles.Length > 0 && ChooseMultiItem(ctx)
                ? new[] { ("Other", (string?)"Other", "Other", (string?)"Other", 1.0) }.Concat(profiles).ToArray()
                : profiles;

            if (useUsage)
                target.WithMaterialProfileSetUsage(setName, ctx.Builder.Model, ctx.Builder.Factory, items);
            else
                target.WithMaterialProfileSet(setName, ctx.Builder.Model, ctx.Builder.Factory, items);
            return occurrence;
        }

        private static IIfcDefinitionSelect ChooseAttachmentTarget<T>(T occurrence, FixtureBuildContext ctx, out bool isDirect)
            where T : IIfcObject
        {
            var attachment = ctx.Choose(
                ("direct", AttachmentMode.Direct),
                ("via_type", AttachmentMode.ViaType));
            isDirect = attachment == AttachmentMode.Direct;
            return isDirect ? occurrence : occurrence.GetOrCreateType(ctx.Builder.Factory);
        }

        private static bool ChooseMultiItem(FixtureBuildContext ctx) =>
            ctx.Choose(("single_item", false), ("multi_item", true));
    }
}
