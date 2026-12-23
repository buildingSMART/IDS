using System;
using System.Collections.Generic;
using System.Linq;
using Xbim.Common;
using Xbim.Common.Step21;
using Xbim.Ifc;
using Xbim.Ifc.Fluent;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.XbimFluentExtensions
{
    /// <summary>
    /// General-purpose property fluent extensions complementing Xbim.Ifc.Fluent.IModelExtensions
    /// (table properties and schema-aware material properties).
    /// </summary>
    public static class PropertyExtensions
    {
        /// <summary>
        /// Attaches a single-value property via IfcPropertySet + IfcRelDefinesByProperties directly
        /// to any IIfcObjectDefinition (including IfcProject / IfcContext in IFC4+).
        /// </summary>
        public static T WithDirectPropertySingle<T>(
            this T target,
            string psetName,
            string propName,
            IIfcValue value,
            EntityCreator factory)
            where T : IIfcObjectDefinition
        {
            var prop = factory.PropertySingleValue(p =>
            {
                p.Name = propName;
                p.NominalValue = value;
            });
            var pset = factory.PropertySet(ps =>
            {
                ps.Name = psetName;
                ps.HasProperties.Add(prop);
            });
            factory.RelDefinesByProperties(rel =>
            {
                rel.RelatingPropertyDefinition = pset;
                rel.RelatedObjects.Add(target);
            });
            return target;
        }

        /// <summary>
        /// Adds an IfcPropertySingleValue with a null NominalValue to a PropertySet.
        /// </summary>
        public static T WithNullPropertySingle<T>(
            this T target,
            string psetName,
            string propName,
            EntityCreator factory)
            where T : IIfcObjectDefinition
        {
            var pset = GetOrCreatePropertySet(target, psetName);
            pset.HasProperties.Add(factory.PropertySingleValue(p => p.Name = propName));
            return target;
        }

        /// <summary>
        /// Adds an IfcPropertyReferenceValue to a PropertySet.
        /// Defaults PropertyReference to an IfcMaterial when omitted (PropertyReference is mandatory in IFC2X3).
        /// </summary>
        public static T WithReferenceProperty<T>(
            this T target,
            string psetName,
            string propName,
            EntityCreator factory,
            IIfcObjectReferenceSelect? reference = null)
            where T : IIfcObjectDefinition
        {
            var pset = GetOrCreatePropertySet(target, psetName);
            var propRef = reference ?? factory.Material(m => m.Name = "RefMaterial");
            pset.HasProperties.Add(factory.PropertyReferenceValue(p =>
            {
                p.Name = propName;
                p.PropertyReference = propRef;
            }));
            return target;
        }

        /// <summary>
        /// Adds an IfcPropertyEnumeratedValue backed by an IfcPropertyEnumeration to a PropertySet.
        /// </summary>
        public static T WithEnumeratedProperty<T>(
            this T target,
            string psetName,
            string propName,
            string enumerationName,
            IEnumerable<IIfcValue> enumerationValues,
            IEnumerable<IIfcValue> selectedValues,
            EntityCreator factory)
            where T : IIfcObjectDefinition
        {
            var pset = GetOrCreatePropertySet(target, psetName);
            var propEnum = factory.PropertyEnumeration(e =>
            {
                e.Name = enumerationName;
                foreach (var v in enumerationValues)
                    e.EnumerationValues.Add(v);
            });
            pset.HasProperties.Add(factory.PropertyEnumeratedValue(p =>
            {
                p.Name = propName;
                p.EnumerationReference = propEnum;
                foreach (var v in selectedValues)
                    p.EnumerationValues.Add(v);
            }));
            return target;
        }

        /// <summary>
        /// Adds an IfcElementQuantity containing an IfcPhysicalComplexQuantity with a single IfcQuantityLength.
        /// </summary>
        public static T WithComplexQuantityLength<T>(
            this T target,
            string qsetName,
            string complexName,
            string discrimination,
            string subQuantityName,
            double lengthValue,
            EntityCreator factory)
            where T : IIfcObject
        {
            var subQty = factory.QuantityLength(q =>
            {
                q.Name = subQuantityName;
                q.LengthValue = lengthValue;
            });
            var complexQty = factory.PhysicalComplexQuantity(cq =>
            {
                cq.Name = complexName;
                cq.Discrimination = discrimination;
                cq.HasQuantities.Add(subQty);
            });
            var elemQty = factory.ElementQuantity(eq =>
            {
                eq.Name = qsetName;
                eq.Quantities.Add(complexQty);
            });
            factory.RelDefinesByProperties(rel =>
            {
                rel.RelatingPropertyDefinition = elemQty;
                rel.RelatedObjects.Add(target);
            });
            return target;
        }

        /// <summary>
        /// Attaches an IfcDoorPanelProperties predefined property set to a door via IfcRelDefinesByProperties.
        /// </summary>
        public static T WithDoorPanelProperties<T>(
            this T door,
            string psetName,
            IfcDoorPanelOperationEnum panelOperation,
            IfcDoorPanelPositionEnum panelPosition,
            EntityCreator factory)
            where T : IIfcDoor
        {
            var panelProps = factory.DoorPanelProperties(dp =>
            {
                dp.Name = psetName;
                dp.PanelOperation = panelOperation;
                dp.PanelPosition = panelPosition;
            });
            factory.RelDefinesByProperties(rel =>
            {
                rel.RelatingPropertyDefinition = panelProps;
                rel.RelatedObjects.Add(door);
            });
            return door;
        }

        private static IIfcPropertySet GetOrCreatePropertySet(IIfcObjectDefinition target, string psetName)
        {
            var pset = target.GetPropertySet(psetName);
            if (pset is null)
            {
                target.WithPropertySet(psetName);
                pset = target.GetPropertySet(psetName)
                    ?? throw new InvalidOperationException($"Failed to create PropertySet '{psetName}'.");
            }
            return pset;
        }

        /// <summary>
        /// Adds an IfcPropertyTableValue to a PropertySet on the target object or type.
        /// </summary>
        public static T WithTableProperty<T>(
            this T target,
            string psetName,
            string propName,
            IEnumerable<IIfcValue> definingValues,
            IEnumerable<IIfcValue> definedValues,
            EntityCreator factory)
            where T : IIfcObjectDefinition
        {
            if (target is null) throw new ArgumentNullException(nameof(target));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            var pset = GetOrCreatePropertySet(target, psetName);

            var tableProp = factory.PropertyTableValue(p =>
            {
                p.Name = propName;
                foreach (var v in definingValues)
                    p.DefiningValues.Add(v);
                foreach (var v in definedValues)
                    p.DefinedValues.Add(v);
            });
            pset.HasProperties.Add(tableProp);
            return target;
        }

        /// <summary>
        /// Attaches a single-value property to an IfcMaterial across schemas:
        /// uses IfcExtendedMaterialProperties in IFC2X3 and IfcMaterialProperties in IFC4 / IFC4X3.
        /// </summary>
        public static IIfcMaterial WithMaterialPropertySingle(
            this IIfcMaterial material,
            string psetName,
            string propName,
            IIfcValue value,
            IModelFileBuilder builder)
        {
            if (material is null) throw new ArgumentNullException(nameof(material));
            if (builder is null) throw new ArgumentNullException(nameof(builder));

            var model = builder.Model;
            var prop = builder.Factory.PropertySingleValue(p =>
            {
                p.Name = propName;
                p.NominalValue = value;
            });

            switch (model.SchemaVersion)
            {
                case XbimSchemaVersion.Ifc2X3:
                {
                    var mat = (Xbim.Ifc2x3.MaterialResource.IfcMaterial)material;
                    var p2x3 = (Xbim.Ifc2x3.PropertyResource.IfcProperty)prop;
                    var existing = model.Instances
                        .OfType<Xbim.Ifc2x3.MaterialPropertyResource.IfcExtendedMaterialProperties>()
                        .FirstOrDefault(ep => ep.Material == mat && ep.Name == psetName);

                    if (existing is null)
                    {
                        model.Instances.New<Xbim.Ifc2x3.MaterialPropertyResource.IfcExtendedMaterialProperties>(ep =>
                        {
                            ep.Material = mat;
                            ep.Name = psetName;
                            ep.ExtendedProperties.Add(p2x3);
                        });
                    }
                    else
                    {
                        existing.ExtendedProperties.Add(p2x3);
                    }
                    break;
                }

                case XbimSchemaVersion.Ifc4:
                {
                    var mat = (Xbim.Ifc4.MaterialResource.IfcMaterial)material;
                    var p4 = (Xbim.Ifc4.PropertyResource.IfcProperty)prop;
                    var existing = model.Instances
                        .OfType<Xbim.Ifc4.MaterialResource.IfcMaterialProperties>()
                        .FirstOrDefault(mp => mp.Material == mat && mp.Name == psetName);

                    if (existing is null)
                    {
                        model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterialProperties>(mp =>
                        {
                            mp.Name = psetName;
                            mp.Material = mat;
                            mp.Properties.Add(p4);
                        });
                    }
                    else
                    {
                        existing.Properties.Add(p4);
                    }
                    break;
                }

                case XbimSchemaVersion.Ifc4x3:
                {
                    var mat = (Xbim.Ifc4x3.MaterialResource.IfcMaterial)material;
                    var p4x3 = (Xbim.Ifc4x3.PropertyResource.IfcProperty)prop;
                    var existing = model.Instances
                        .OfType<Xbim.Ifc4x3.MaterialResource.IfcMaterialProperties>()
                        .FirstOrDefault(mp => mp.Material == mat && mp.Name == psetName);

                    if (existing is null)
                    {
                        model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterialProperties>(mp =>
                        {
                            mp.Name = psetName;
                            mp.Material = mat;
                            mp.Properties.Add(p4x3);
                        });
                    }
                    else
                    {
                        existing.Properties.Add(p4x3);
                    }
                    break;
                }

                default:
                    throw new NotSupportedException($"Unsupported schema '{model.SchemaVersion}' for material properties.");
            }

            return material;
        }
    }
}
