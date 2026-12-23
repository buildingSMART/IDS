using System;
using Xbim.Common;
using Xbim.Ifc;
using Xbim.Ifc.Fluent;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.XbimFluentExtensions
{
    /// <summary>
    /// General-purpose fluent extensions designed to align with Xbim.Ifc.Fluent
    /// (candidates for upstreaming into Xbim.Essentials once stabilized).
    /// </summary>
    public static class SpatialExtensions
    {
        /// <summary>
        /// Creates only an IfcProject with minimal SI units (no site/building/storey),
        /// useful when tests explicitly control spatial containment and aggregation relationships.
        /// </summary>
        public static IIfcProject CreateMinimalProject(
            this IModelInstanceBuilder builder,
            string projectName = "IDS Test Project")
        {
            var factory = builder.Factory;

            var units = factory.UnitAssignment(ua =>
            {
                ua.Units.Add(factory.SIUnit(u => { u.UnitType = IfcUnitEnum.LENGTHUNIT; u.Prefix = IfcSIPrefix.MILLI; u.Name = IfcSIUnitName.METRE; }));
                ua.Units.Add(factory.SIUnit(u => { u.UnitType = IfcUnitEnum.AREAUNIT; u.Name = IfcSIUnitName.SQUARE_METRE; }));
                ua.Units.Add(factory.SIUnit(u => { u.UnitType = IfcUnitEnum.VOLUMEUNIT; u.Name = IfcSIUnitName.CUBIC_METRE; }));
                ua.Units.Add(factory.SIUnit(u => { u.UnitType = IfcUnitEnum.TIMEUNIT; u.Name = IfcSIUnitName.SECOND; }));
            });

            return factory.Project(p =>
            {
                p.Name = projectName;
                p.UnitsInContext = units;
            });
        }

        /// <summary>
        /// Creates a minimal valid spatial hierarchy (IfcProject -> IfcSite -> IfcBuilding -> IfcBuildingStorey)
        /// with minimal SI units (no geometric representation context) and returns the storey.
        /// </summary>
        public static IIfcBuildingStorey CreateMinimalSpatialStructure(
            this IModelInstanceBuilder builder,
            string projectName = "IDS Test Project",
            string siteName = "Default Site",
            string buildingName = "Default Building",
            string storeyName = "Ground Floor")
        {
            var factory = builder.Factory;
            var project = builder.CreateMinimalProject(projectName);

            var site = factory.Site(s =>
            {
                s.Name = siteName;
                s.CompositionType = IfcElementCompositionEnum.ELEMENT;
            });

            var building = factory.Building(b =>
            {
                b.Name = buildingName;
                b.CompositionType = IfcElementCompositionEnum.ELEMENT;
            });

            var storey = factory.BuildingStorey(st =>
            {
                st.Name = storeyName;
                st.CompositionType = IfcElementCompositionEnum.ELEMENT;
            });

            site.AggregatedIn(project, factory);
            building.AggregatedIn(site, factory);
            storey.AggregatedIn(building, factory);

            return storey;
        }

        /// <summary>
        /// Aggregates a part under a whole via IfcRelAggregates.
        /// </summary>
        public static T AggregatedIn<T>(this T part, IIfcObjectDefinition whole, EntityCreator factory)
            where T : IIfcObjectDefinition
        {
            if (part is null) throw new ArgumentNullException(nameof(part));
            if (whole is null) throw new ArgumentNullException(nameof(whole));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            factory.RelAggregates(rel =>
            {
                rel.RelatingObject = whole;
                rel.RelatedObjects.Add(part);
            });
            return part;
        }

        /// <summary>
        /// Relates a product to a spatial structure element via IfcRelContainedInSpatialStructure.
        /// </summary>
        public static T ContainedIn<T>(this T product, IIfcSpatialStructureElement container, EntityCreator factory)
            where T : IIfcProduct
        {
            if (product is null) throw new ArgumentNullException(nameof(product));
            if (container is null) throw new ArgumentNullException(nameof(container));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            factory.RelContainedInSpatialStructure(rel =>
            {
                rel.RelatingStructure = container;
                rel.RelatedElements.Add(product);
            });
            return product;
        }
    }
}
