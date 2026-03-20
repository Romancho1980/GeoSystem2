using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoSystems.Domain.LeafletModel
{
    public class Tooltip
    {
        public string? Content { get; set; }//js string template
        public int[]? Offset { get; set; }
        public bool Permanent { get; set; }
        public double Opacity { get; set; }
        public bool CoordinateInversion { get; set; }
        public VisibilityZoomLevel? VisibilityZoomLevels { get; set; }
    }
}
