using IfcGenerator.Core;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Common.Step21;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.VariantExtensions
{
    public enum ClassificationStructureMode
    {
        DirectClassification,
        FlatReference,
        NestedReference,
        Ifc2x3Notation
    }

    /// <summary>
    /// Schema- and variation-aware classification helpers expanding direct (occurrence) vs inherited (via type)
    /// attachment and schema-dependent classification structures through FixtureBuildContext.
    /// </summary>
    public static class VariantClassificationExtensions
    {
        public static T WithVariantClassification<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            IIfcClassificationSelect classification)
            where T : IIfcObject
        {
            var mode = ctx.Choose(
                ("direct", AttachmentMode.Direct),
                ("via_type", AttachmentMode.ViaType));

            IIfcDefinitionSelect target = mode == AttachmentMode.ViaType
                ? occurrence.GetOrCreateType(ctx.Builder.Factory)
                : occurrence;

            target.WithClassification(classification, ctx.Builder.Factory);
            return occurrence;
        }

        /// <summary>
        /// Attaches a classification system + value (identification) to an occurrence using schema-appropriate variations:
        /// - IFC2X3: flat IfcClassificationReference (default) vs IfcClassificationNotation/IfcClassificationItem
        /// - IFC4 / IFC4X3_ADD2: flat IfcClassificationReference (default) vs nested IfcClassificationReference chain
        /// Optionally also expands occurrence (direct) vs type (via_type) attachment.
        /// </summary>
        public static T WithVariantClassificationReference<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            IIfcClassification classification,
            string identification,
            string? parentIdentification = null,
            bool expandAttachment = true)
            where T : IIfcObject
        {
            EnsureIfc2x3ClassificationMetadata(ctx, classification);

            IIfcDefinitionSelect target = occurrence;
            if (expandAttachment)
            {
                var attachment = ctx.Choose(
                    ("direct", AttachmentMode.Direct),
                    ("via_type", AttachmentMode.ViaType));
                if (attachment == AttachmentMode.ViaType)
                    target = occurrence.GetOrCreateType(ctx.Builder.Factory);
            }

            var structure = ctx.Builder.Model.SchemaVersion == XbimSchemaVersion.Ifc2X3
                ? ctx.Choose(
                    ("flat_ref", ClassificationStructureMode.FlatReference),
                    ("notation", ClassificationStructureMode.Ifc2x3Notation))
                : ctx.Choose(
                    ("flat_ref", ClassificationStructureMode.FlatReference),
                    ("nested_ref", ClassificationStructureMode.NestedReference));

            AttachByStructure(target, ctx, classification, identification, parentIdentification, structure);
            return occurrence;
        }

        /// <summary>
        /// Attaches a classification system (no specific value required) using schema-appropriate variations:
        /// - IFC2X3: flat IfcClassificationReference (default) vs IfcClassificationNotation/IfcClassificationItem
        /// - IFC4 / IFC4X3_ADD2: direct IfcClassification (default) vs flat IfcClassificationReference vs nested chain
        /// </summary>
        public static T WithVariantClassificationSystem<T>(
            this T occurrence,
            FixtureBuildContext ctx,
            IIfcClassification classification,
            string fallbackReferenceId = "1",
            string? parentIdentification = null,
            bool expandAttachment = true)
            where T : IIfcObject
        {
            EnsureIfc2x3ClassificationMetadata(ctx, classification);

            IIfcDefinitionSelect target = occurrence;
            if (expandAttachment)
            {
                var attachment = ctx.Choose(
                    ("direct", AttachmentMode.Direct),
                    ("via_type", AttachmentMode.ViaType));
                if (attachment == AttachmentMode.ViaType)
                    target = occurrence.GetOrCreateType(ctx.Builder.Factory);
            }

            var structure = ctx.Builder.Model.SchemaVersion == XbimSchemaVersion.Ifc2X3
                ? ctx.Choose(
                    ("flat_ref", ClassificationStructureMode.FlatReference),
                    ("notation", ClassificationStructureMode.Ifc2x3Notation))
                : ctx.Choose(
                    ("direct_cls", ClassificationStructureMode.DirectClassification),
                    ("flat_ref", ClassificationStructureMode.FlatReference),
                    ("nested_ref", ClassificationStructureMode.NestedReference));

            AttachByStructure(target, ctx, classification, fallbackReferenceId, parentIdentification, structure);
            return occurrence;
        }

        private static void EnsureIfc2x3ClassificationMetadata(FixtureBuildContext ctx, IIfcClassification classification)
        {
            if (ctx.Builder.Model.SchemaVersion != XbimSchemaVersion.Ifc2X3)
                return;

            if (string.IsNullOrEmpty(classification.Source))
                classification.Source = "buildingSMART";
            if (string.IsNullOrEmpty(classification.Edition))
                classification.Edition = "1.0";
        }

        private static void AttachByStructure(
            IIfcDefinitionSelect target,
            FixtureBuildContext ctx,
            IIfcClassification classification,
            string identification,
            string? parentIdentification,
            ClassificationStructureMode structure)
        {
            var factory = ctx.Builder.Factory;
            switch (structure)
            {
                case ClassificationStructureMode.DirectClassification:
                    target.WithClassification(classification, factory);
                    break;

                case ClassificationStructureMode.FlatReference:
                    var flatRef = factory.CreateClassificationReference(identification, classification);
                    target.WithClassification(flatRef, factory);
                    break;

                case ClassificationStructureMode.NestedReference:
                    var parentId = parentIdentification ?? (identification.Length > 1 ? identification.Substring(0, 1) : "0");
                    var parentRef = factory.CreateClassificationReference(parentId, classification);
                    var childRef = factory.CreateClassificationReference(identification, parentRef);
                    target.WithClassification(childRef, factory);
                    break;

                case ClassificationStructureMode.Ifc2x3Notation:
                    target.WithClassificationNotation(identification, classification, ctx.Builder.Model);
                    break;
            }
        }
    }
}
