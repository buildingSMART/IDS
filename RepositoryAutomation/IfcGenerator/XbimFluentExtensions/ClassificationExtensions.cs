using System;
using Xbim.Common;
using Xbim.Common.Step21;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.XbimFluentExtensions
{
    /// <summary>
    /// General-purpose classification fluent extensions aligned with Xbim.Ifc.Fluent.
    /// </summary>
    public static class ClassificationExtensions
    {
        public static IIfcClassification CreateClassification(
            this EntityCreator factory,
            string name,
            string? source = null,
            string? edition = null,
            string? editionDate = null)
        {
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            return factory.Classification(c =>
            {
                c.Name = name;
                if (source is not null) c.Source = source;
                if (edition is not null) c.Edition = edition;
                if (editionDate is not null) c.EditionDate = editionDate;
            });
        }

        public static IIfcClassificationReference CreateClassificationReference(
            this EntityCreator factory,
            string identification,
            IIfcClassificationReferenceSelect referencedSource,
            string? name = null)
        {
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            return factory.ClassificationReference(cr =>
            {
                cr.Identification = identification;
                cr.ReferencedSource = referencedSource;
                if (name is not null) cr.Name = name;
            });
        }

        /// <summary>
        /// Associates an IfcClassification or IfcClassificationReference with a rooted object or type
        /// via IfcRelAssociatesClassification.
        /// </summary>
        public static T WithClassification<T>(this T target, IIfcClassificationSelect classification, EntityCreator factory)
            where T : IIfcDefinitionSelect
        {
            if (target is null) throw new ArgumentNullException(nameof(target));
            if (classification is null) throw new ArgumentNullException(nameof(classification));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            factory.RelAssociatesClassification(rel =>
            {
                rel.RelatingClassification = classification;
                rel.RelatedObjects.Add(target);
            });
            return target;
        }

        /// <summary>
        /// Associates an external classification reference with a non-rooted resource (e.g. IfcMaterial)
        /// via IfcExternalReferenceRelationship (IFC4 / IFC4X3).
        /// </summary>
        public static T WithExternalClassificationReference<T>(
            this T resource,
            IIfcExternalReference reference,
            IModel model)
            where T : IIfcResourceObjectSelect
        {
            if (resource is null) throw new ArgumentNullException(nameof(resource));
            if (reference is null) throw new ArgumentNullException(nameof(reference));
            if (model is null) throw new ArgumentNullException(nameof(model));

            switch (model.SchemaVersion)
            {
                case XbimSchemaVersion.Ifc4:
                    model.Instances.New<Xbim.Ifc4.ExternalReferenceResource.IfcExternalReferenceRelationship>(rel =>
                    {
                        rel.RelatingReference = (Xbim.Ifc4.ExternalReferenceResource.IfcExternalReference)reference;
                        rel.RelatedResourceObjects.Add((Xbim.Ifc4.ExternalReferenceResource.IfcResourceObjectSelect)resource);
                    });
                    break;

                case XbimSchemaVersion.Ifc4x3:
                    model.Instances.New<Xbim.Ifc4x3.ExternalReferenceResource.IfcExternalReferenceRelationship>(rel =>
                    {
                        rel.RelatingReference = (Xbim.Ifc4x3.ExternalReferenceResource.IfcExternalReference)reference;
                        rel.RelatedResourceObjects.Add((Xbim.Ifc4x3.ExternalReferenceResource.IfcResourceObjectSelect)resource);
                    });
                    break;

                default:
                    throw new NotSupportedException($"IfcExternalReferenceRelationship is not supported in {model.SchemaVersion}.");
            }

            return resource;
        }

        /// <summary>
        /// Associates a classification using IFC2X3's IfcClassificationNotation / IfcClassificationNotationFacet /
        /// IfcClassificationItem pattern via IfcRelAssociatesClassification.
        /// </summary>
        public static T WithClassificationNotation<T>(
            this T target,
            string notationValue,
            IIfcClassification classification,
            IModel model,
            string? title = null)
            where T : IIfcDefinitionSelect
        {
            if (target is null) throw new ArgumentNullException(nameof(target));
            if (notationValue is null) throw new ArgumentNullException(nameof(notationValue));
            if (classification is null) throw new ArgumentNullException(nameof(classification));
            if (model is null) throw new ArgumentNullException(nameof(model));

            if (model.SchemaVersion != XbimSchemaVersion.Ifc2X3)
                throw new NotSupportedException($"IfcClassificationNotation is only supported in IFC2X3 (got {model.SchemaVersion}).");

            var ifc2x3Classification = (Xbim.Ifc2x3.ExternalReferenceResource.IfcClassification)classification;
            var ifc2x3Target = (Xbim.Ifc2x3.Kernel.IfcRoot)(object)target;

            var facet = model.Instances.New<Xbim.Ifc2x3.ExternalReferenceResource.IfcClassificationNotationFacet>(f =>
            {
                f.NotationValue = notationValue;
            });

            var notation = model.Instances.New<Xbim.Ifc2x3.ExternalReferenceResource.IfcClassificationNotation>(n =>
            {
                n.NotationFacets.Add(facet);
            });

            model.Instances.New<Xbim.Ifc2x3.ExternalReferenceResource.IfcClassificationItem>(item =>
            {
                item.Notation = facet;
                item.ItemOf = ifc2x3Classification;
                item.Title = title ?? notationValue;
            });

            model.Instances.New<Xbim.Ifc2x3.Kernel.IfcRelAssociatesClassification>(rel =>
            {
                rel.RelatingClassification = notation;
                rel.RelatedObjects.Add(ifc2x3Target);
            });

            return target;
        }
    }
}
