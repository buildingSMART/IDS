using System;
using Xbim.Common;
using Xbim.Common.Step21;
using Xbim.Ifc4.Interfaces;

namespace IfcGenerator.XbimFluentExtensions
{
    /// <summary>
    /// General-purpose material fluent extensions aligned with Xbim.Ifc.Fluent.
    /// </summary>
    public static class MaterialExtensions
    {
        /// <summary>
        /// Associates any IIfcMaterialSelect (IfcMaterial, IfcMaterialList, LayerSet, ConstituentSet, ProfileSet)
        /// with an object or type via IfcRelAssociatesMaterial.
        /// </summary>
        public static T WithMaterial<T>(this T target, IIfcMaterialSelect material, EntityCreator factory)
            where T : IIfcDefinitionSelect
        {
            if (target is null) throw new ArgumentNullException(nameof(target));
            if (material is null) throw new ArgumentNullException(nameof(material));
            if (factory is null) throw new ArgumentNullException(nameof(factory));

            factory.RelAssociatesMaterial(rel =>
            {
                rel.RelatingMaterial = material;
                rel.RelatedObjects.Add(target);
            });
            return target;
        }

        /// <summary>
        /// Creates a single IfcMaterial and associates it with the target.
        /// </summary>
        public static T WithMaterial<T>(this T target, string name, EntityCreator factory, string? category = null)
            where T : IIfcDefinitionSelect
        {
            var material = factory.Material(m =>
            {
                m.Name = name;
                if (category is not null && m.Model.SchemaVersion != XbimSchemaVersion.Ifc2X3)
                    m.Category = category;
            });
            return target.WithMaterial(material, factory);
        }

        /// <summary>
        /// Creates an IfcMaterialList and associates it with the target.
        /// </summary>
        public static T WithMaterialList<T>(
            this T target,
            EntityCreator factory,
            params (string Name, string? Category)[] materials)
            where T : IIfcDefinitionSelect
        {
            var list = factory.MaterialList(ml =>
            {
                foreach (var (name, category) in materials)
                {
                    ml.Materials.Add(factory.Material(m =>
                    {
                        m.Name = name;
                        if (category is not null && m.Model.SchemaVersion != XbimSchemaVersion.Ifc2X3)
                            m.Category = category;
                    }));
                }
            });
            return target.WithMaterial(list, factory);
        }

        /// <summary>
        /// Creates an IfcMaterialLayerSet and associates it with the target.
        /// </summary>
        public static T WithMaterialLayerSet<T>(
            this T target,
            string? layerSetName,
            EntityCreator factory,
            params (string MaterialName, string? MaterialCategory, double Thickness, string? LayerName, string? LayerCategory)[] layers)
            where T : IIfcDefinitionSelect
        {
            var layerSet = CreateMaterialLayerSet(layerSetName, factory, layers);
            return target.WithMaterial(layerSet, factory);
        }

        /// <summary>
        /// Creates an IfcMaterialLayerSet wrapped in an IfcMaterialLayerSetUsage and associates it with an occurrence.
        /// </summary>
        public static T WithMaterialLayerSetUsage<T>(
            this T target,
            string? layerSetName,
            EntityCreator factory,
            params (string MaterialName, string? MaterialCategory, double Thickness, string? LayerName, string? LayerCategory)[] layers)
            where T : IIfcDefinitionSelect
        {
            var layerSet = CreateMaterialLayerSet(layerSetName, factory, layers);
            var usage = factory.MaterialLayerSetUsage(u =>
            {
                u.ForLayerSet = layerSet;
                u.LayerSetDirection = IfcLayerSetDirectionEnum.AXIS2;
                u.DirectionSense = IfcDirectionSenseEnum.POSITIVE;
                u.OffsetFromReferenceLine = 0.0;
            });
            return target.WithMaterial(usage, factory);
        }

        private static IIfcMaterialLayerSet CreateMaterialLayerSet(
            string? layerSetName,
            EntityCreator factory,
            (string MaterialName, string? MaterialCategory, double Thickness, string? LayerName, string? LayerCategory)[] layers)
        {
            return factory.MaterialLayerSet(ls =>
            {
                if (layerSetName is not null)
                    ls.LayerSetName = layerSetName;

                foreach (var (matName, matCat, thickness, layerName, layerCat) in layers)
                {
                    var mat = factory.Material(m =>
                    {
                        m.Name = matName;
                        if (matCat is not null && m.Model.SchemaVersion != XbimSchemaVersion.Ifc2X3)
                            m.Category = matCat;
                    });
                    ls.MaterialLayers.Add(factory.MaterialLayer(l =>
                    {
                        l.Material = mat;
                        l.LayerThickness = thickness;
                        if (l.Model.SchemaVersion != XbimSchemaVersion.Ifc2X3)
                        {
                            if (layerName is not null)
                                l.Name = layerName;
                            if (layerCat is not null)
                                l.Category = layerCat;
                        }
                    }));
                }
            });
        }

        /// <summary>
        /// Creates an IfcMaterialConstituentSet (IFC4 / IFC4X3) and associates it with the target.
        /// </summary>
        public static T WithMaterialConstituentSet<T>(
            this T target,
            string? setName,
            IModel model,
            EntityCreator factory,
            params (string ConstituentName, string? ConstituentCategory, string MaterialName, string? MaterialCategory)[] constituents)
            where T : IIfcDefinitionSelect
        {
            IIfcMaterialSelect set = model.SchemaVersion switch
            {
                XbimSchemaVersion.Ifc4 => model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterialConstituentSet>(cs =>
                {
                    if (setName is not null) cs.Name = setName;
                    foreach (var (cName, cCat, matName, matCat) in constituents)
                    {
                        var mat = model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterial>(m =>
                        {
                            m.Name = matName;
                            if (matCat is not null) m.Category = matCat;
                        });
                        cs.MaterialConstituents.Add(model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterialConstituent>(c =>
                        {
                            c.Name = cName;
                            c.Material = mat;
                            if (cCat is not null) c.Category = cCat;
                        }));
                    }
                }),
                XbimSchemaVersion.Ifc4x3 => model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterialConstituentSet>(cs =>
                {
                    if (setName is not null) cs.Name = setName;
                    foreach (var (cName, cCat, matName, matCat) in constituents)
                    {
                        var mat = model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterial>(m =>
                        {
                            m.Name = matName;
                            if (matCat is not null) m.Category = matCat;
                        });
                        cs.MaterialConstituents.Add(model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterialConstituent>(c =>
                        {
                            c.Name = cName;
                            c.Material = mat;
                            if (cCat is not null) c.Category = cCat;
                        }));
                    }
                }),
                _ => throw new NotSupportedException($"IfcMaterialConstituentSet is not supported in {model.SchemaVersion}.")
            };

            return target.WithMaterial(set, factory);
        }

        /// <summary>
        /// Creates an IfcMaterialProfileSet (IFC4 / IFC4X3) using circular profiles and associates it with the target.
        /// </summary>
        public static T WithMaterialProfileSet<T>(
            this T target,
            string? setName,
            IModel model,
            EntityCreator factory,
            params (string ProfileName, string? ProfileCategory, string MaterialName, string? MaterialCategory, double CircleRadius)[] profiles)
            where T : IIfcDefinitionSelect
        {
            var set = CreateMaterialProfileSet(setName, model, profiles);
            return target.WithMaterial(set, factory);
        }

        /// <summary>
        /// Creates an IfcMaterialProfileSet wrapped in an IfcMaterialProfileSetUsage (IFC4 / IFC4X3)
        /// and associates it with an occurrence.
        /// </summary>
        public static T WithMaterialProfileSetUsage<T>(
            this T target,
            string? setName,
            IModel model,
            EntityCreator factory,
            params (string ProfileName, string? ProfileCategory, string MaterialName, string? MaterialCategory, double CircleRadius)[] profiles)
            where T : IIfcDefinitionSelect
        {
            var set = CreateMaterialProfileSet(setName, model, profiles);
            IIfcMaterialSelect usage = model.SchemaVersion switch
            {
                XbimSchemaVersion.Ifc4 => model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterialProfileSetUsage>(u =>
                {
                    u.ForProfileSet = (Xbim.Ifc4.MaterialResource.IfcMaterialProfileSet)set;
                }),
                XbimSchemaVersion.Ifc4x3 => model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterialProfileSetUsage>(u =>
                {
                    u.ForProfileSet = (Xbim.Ifc4x3.MaterialResource.IfcMaterialProfileSet)set;
                }),
                _ => throw new NotSupportedException($"IfcMaterialProfileSetUsage is not supported in {model.SchemaVersion}.")
            };

            return target.WithMaterial(usage, factory);
        }

        private static IIfcMaterialSelect CreateMaterialProfileSet(
            string? setName,
            IModel model,
            (string ProfileName, string? ProfileCategory, string MaterialName, string? MaterialCategory, double CircleRadius)[] profiles)
        {
            return model.SchemaVersion switch
            {
                XbimSchemaVersion.Ifc4 => model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterialProfileSet>(ps =>
                {
                    if (setName is not null) ps.Name = setName;
                    foreach (var (pName, pCat, matName, matCat, radius) in profiles)
                    {
                        var mat = model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterial>(m =>
                        {
                            m.Name = matName;
                            if (matCat is not null) m.Category = matCat;
                        });
                        var prof = model.Instances.New<Xbim.Ifc4.ProfileResource.IfcCircleProfileDef>(cp =>
                        {
                            cp.ProfileType = IfcProfileTypeEnum.AREA;
                            cp.Radius = radius;
                        });
                        ps.MaterialProfiles.Add(model.Instances.New<Xbim.Ifc4.MaterialResource.IfcMaterialProfile>(mp =>
                        {
                            mp.Name = pName;
                            mp.Material = mat;
                            mp.Profile = prof;
                            if (pCat is not null) mp.Category = pCat;
                        }));
                    }
                }),
                XbimSchemaVersion.Ifc4x3 => model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterialProfileSet>(ps =>
                {
                    if (setName is not null) ps.Name = setName;
                    foreach (var (pName, pCat, matName, matCat, radius) in profiles)
                    {
                        var mat = model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterial>(m =>
                        {
                            m.Name = matName;
                            if (matCat is not null) m.Category = matCat;
                        });
                        var prof = model.Instances.New<Xbim.Ifc4x3.ProfileResource.IfcCircleProfileDef>(cp =>
                        {
                            cp.ProfileType = Xbim.Ifc4x3.ProfileResource.IfcProfileTypeEnum.AREA;
                            cp.Radius = radius;
                        });
                        ps.MaterialProfiles.Add(model.Instances.New<Xbim.Ifc4x3.MaterialResource.IfcMaterialProfile>(mp =>
                        {
                            mp.Name = pName;
                            mp.Material = mat;
                            mp.Profile = prof;
                            if (pCat is not null) mp.Category = pCat;
                        }));
                    }
                }),
                _ => throw new NotSupportedException($"IfcMaterialProfileSet is not supported in {model.SchemaVersion}.")
            };
        }
    }
}
