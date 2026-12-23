using System;
using System.Linq;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.XbimFluentExtensions
{
    /// <summary>
    /// General-purpose relationship fluent extensions aligned with Xbim.Ifc.Fluent.
    /// </summary>
    public static class RelationshipExtensions
    {
        /// <summary>
        /// Assigns a type object to an occurrence via IfcRelDefinesByType.
        /// </summary>
        public static T WithType<T>(this T occurrence, IIfcTypeObject typeObject, EntityCreator factory)
            where T : IIfcObject
        {
            if (occurrence is null) throw new ArgumentNullException(nameof(occurrence));
            if (typeObject is null) throw new ArgumentNullException(nameof(typeObject));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            factory.RelDefinesByType(rel =>
            {
                rel.RelatingType = typeObject;
                rel.RelatedObjects.Add(occurrence);
            });
            return occurrence;
        }

        /// <summary>
        /// Nests a part under a whole via IfcRelNests.
        /// </summary>
        public static T NestedIn<T>(this T part, IIfcObjectDefinition whole, EntityCreator factory)
            where T : IIfcObjectDefinition
        {
            if (part is null) throw new ArgumentNullException(nameof(part));
            if (whole is null) throw new ArgumentNullException(nameof(whole));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            factory.RelNests(rel =>
            {
                rel.RelatingObject = whole;
                rel.RelatedObjects.Add(part);
            });
            return part;
        }

        /// <summary>
        /// Assigns an object definition to an IfcGroup (or subtype such as IfcInventory) via IfcRelAssignsToGroup.
        /// </summary>
        public static T AssignedToGroup<T>(this T member, IIfcGroup group, EntityCreator factory)
            where T : IIfcObjectDefinition
        {
            if (member is null) throw new ArgumentNullException(nameof(member));
            if (group is null) throw new ArgumentNullException(nameof(group));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            factory.RelAssignsToGroup(rel =>
            {
                rel.RelatingGroup = group;
                rel.RelatedObjects.Add(member);
            });
            return member;
        }

        /// <summary>
        /// Returns the existing defining type object for an occurrence, or creates and links
        /// a matching schema-valid type object (e.g. IfcWall -> IfcWallType).
        /// </summary>
        public static IIfcTypeObject GetOrCreateType(this IIfcObject occurrence, EntityCreator factory)
        {
            if (occurrence is null) throw new ArgumentNullException(nameof(occurrence));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            var existing = occurrence.IsTypedBy.FirstOrDefault()?.RelatingType;
            if (existing is not null)
                return existing;

            var typeName = string.IsNullOrWhiteSpace(occurrence.Name) ? "Default Type" : $"{occurrence.Name} Type";
            IIfcTypeObject created = occurrence switch
            {
                IIfcWall => factory.WallType(t => { t.Name = typeName; t.PredefinedType = IfcWallTypeEnum.STANDARD; }),
                IIfcSlab => factory.SlabType(t => { t.Name = typeName; t.PredefinedType = IfcSlabTypeEnum.FLOOR; }),
                IIfcBeam => factory.BeamType(t => { t.Name = typeName; t.PredefinedType = IfcBeamTypeEnum.BEAM; }),
                IIfcColumn => factory.ColumnType(t => { t.Name = typeName; t.PredefinedType = IfcColumnTypeEnum.COLUMN; }),
                _ => throw new NotSupportedException($"Automatic type creation is not yet mapped for {occurrence.GetType().Name}.")
            };

            occurrence.WithType(created, factory);
            return created;
        }
    }
}
