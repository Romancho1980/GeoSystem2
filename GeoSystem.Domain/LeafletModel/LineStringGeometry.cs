using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoSystems.Domain.LeafletModel
{
    public class LineStringGeometry
    {
        public string? Type { get; set; } = "LineString";
        public double[][]? Coordinates { get; set; }
        public Properties? Properties { get; set; }
    }
}

