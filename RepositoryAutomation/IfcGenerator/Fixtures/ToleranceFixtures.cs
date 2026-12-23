using System.Collections.Generic;
using IfcGenerator.Core;
using IfcGenerator.VariantExtensions;
using IfcGenerator.XbimFluentExtensions;
using Xbim.Ifc.Fluent;

namespace IfcGenerator.Fixtures
{
    /// <summary>
    /// Parameterized fixtures for all 32 floating-point tolerance boundary models,
    /// preserving exact STEP21 decimal literals by default and expanding into
    /// scientific-notation + direct/via_type combinations when --expand-variations is enabled.
    /// </summary>
    public static class ToleranceFixtures
    {
        private static readonly string[] AllSchemas = { "IFC2X3", "IFC4", "IFC4X3_ADD2" };

        private static readonly (string ModelId, string ExactLiteral)[] Cases =
        {
            ("tolerance/real_neg_1e_7", "-0.0000001"),
            ("tolerance/real_neg_high_at_lower", "-1000001.0000010000"),
            ("tolerance/real_neg_high_at_upper", "-999998.999999"),
            ("tolerance/real_neg_high_outside_lower", "-1000001.0000011"),
            ("tolerance/real_neg_high_outside_upper", "-999998.9999989"),
            ("tolerance/real_neg_low_at_lower", "-0.0000011000001"),
            ("tolerance/real_neg_low_at_upper", "0.0000009000001"),
            ("tolerance/real_neg_low_outside_lower", "-0.00000110000011"),
            ("tolerance/real_neg_low_outside_upper", "0.00000090000011"),
            ("tolerance/real_neg_one_at_lower", "-1.0000020000"),
            ("tolerance/real_neg_one_at_upper", "-0.999998"),
            ("tolerance/real_neg_one_outside_lower", "-1.00000200001"),
            ("tolerance/real_neg_one_outside_upper", "-0.9999979"),
            ("tolerance/real_one_at_lower", "0.999998"),
            ("tolerance/real_one_at_upper", "1.000002"),
            ("tolerance/real_one_outside_lower", "0.9999979"),
            ("tolerance/real_one_outside_upper", "1.0000021"),
            ("tolerance/real_pos_1e_7", "0.0000001"),
            ("tolerance/real_pos_1e_8", "0.00000001"),
            ("tolerance/real_pos_high_at_lower", "99999.899999"),
            ("tolerance/real_pos_high_at_upper", "100000.100001"),
            ("tolerance/real_pos_high_outside_lower", "99999.8999989"),
            ("tolerance/real_pos_high_outside_upper", "100000.1000011"),
            ("tolerance/real_pos_low_at_lower", "-0.0000009000001"),
            ("tolerance/real_pos_low_at_upper", "0.0000011000001"),
            ("tolerance/real_pos_low_outside_lower", "-0.00000090000011"),
            ("tolerance/real_pos_low_outside_upper", "0.00000110000011"),
            ("tolerance/real_zero_at_lower", "-0.000001"),
            ("tolerance/real_zero_at_upper", "0.000001"),
            ("tolerance/real_zero_exact", "0.000000"),
            ("tolerance/real_zero_outside_lower", "-0.0000011"),
            ("tolerance/real_zero_outside_upper", "0.0000011"),
        };

        public static IEnumerable<IIfcFixture> GetAll()
        {
            foreach (var (modelId, exactLiteral) in Cases)
                yield return new WallRealPropertyFixture(modelId, exactLiteral);
        }

        private sealed class WallRealPropertyFixture : IIfcFixture
        {
            private readonly string _exactLiteral;

            public WallRealPropertyFixture(string modelId, string exactLiteral)
            {
                ModelId = modelId;
                _exactLiteral = exactLiteral;
            }

            public string ModelId { get; }
            public IReadOnlyList<string> TargetSchemas => AllSchemas;

            public void Build(FixtureBuildContext ctx)
            {
                ctx.Builder.CreateEntities((factory, model) =>
                {
                    var storey = model.CreateMinimalSpatialStructure();
                    factory.Wall(w => w.Name = "Test Wall")
                        .WithDefaultPredefinedType(ctx)
                        .ContainedIn(storey, factory)
                        .WithVariantRealProperty(ctx, "Foo_Bar", "Foo", _exactLiteral);
                });
            }
        }
    }
}
