using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoSystems.Domain.LeafletModel
{
    public class GeoJSONPolygonAppearanceClass
    {
        public object[] Data { get; set; } = new object[0];
        public string Name { get; set; } = "";
        public PolygonSymbol? Symbology { get; set; }
        public Tooltip? Tooltip { get; set; }
    }
}
