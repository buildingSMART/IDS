using System.Collections.Generic;

namespace IfcGenerator.Core
{
    public interface IIfcFixture
    {
        /// <summary>
        /// Canonical model ID matching test-suite.json (e.g. "attribute/wall_name_foobar").
        /// </summary>
        string ModelId { get; }

        /// <summary>
        /// Target IFC schema identifiers (e.g. "IFC2X3", "IFC4", "IFC4X3_ADD2").
        /// </summary>
        IReadOnlyList<string> TargetSchemas { get; }

        /// <summary>
        /// Populates the model using Xbim.Ifc.Fluent. Any choice points registered on
        /// <paramref name="ctx"/> are automatically expanded into separate variation files.
        /// </summary>
        void Build(FixtureBuildContext ctx);
    }
}
