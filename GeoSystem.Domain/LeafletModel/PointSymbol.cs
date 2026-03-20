using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoSystems.Domain.LeafletModel
{
    public class PointSymbol
    {
        public int Radius { get; set; } = 4;
        public string? FillColor { get; set; }
        public string? Color { get; set; }
        public int Weight { get; set; }
        public double Opacity { get; set; }
        public double FillOpacity { get; set; } = 1;
    }
}
