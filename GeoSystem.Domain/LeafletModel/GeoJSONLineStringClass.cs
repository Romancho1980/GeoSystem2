using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoSystems.Domain.LeafletModel
{
    public class GeoJSONLineStringClass
    {
        public string? Type { get; set; }
        public LineStringGeometry? Geometry { get; set; }
    }
}
