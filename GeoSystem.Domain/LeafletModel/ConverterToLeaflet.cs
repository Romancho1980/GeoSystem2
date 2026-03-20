using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using GeoSystems.Domain.Model;

namespace GeoSystems.Domain.LeafletModel
{
    public static class ConverterToLeaflet
    {
        public static GeoJSONPolygonAppearanceClass Convert(BaseGeoSystem geoSystem)
        {
            GeoJSONPolygonAppearanceClass geoJSON = new GeoJSONPolygonAppearanceClass();
            
            List<GeoJSONLineStringClass> inputList = new List<GeoJSONLineStringClass>();
            inputList.Add(new GeoJSONLineStringClass()
            {
                Type = "Feature",
                Geometry = new LineStringGeometry()
                {
                    Type = "Polygon",
                    //Coordinates = geoSystem.Geometry.BorderAsDoubleArray,
                    Properties = new Properties()
                    {
                        Name = geoSystem.Name,
                        Id = geoSystem.Id
                    }
                }

            });
            geoJSON.Data = inputList.ToArray();
            geoJSON.Name = "Polygon";
            geoJSON.Symbology = new PolygonSymbol
            {
                Color = "",
                Opacity = 1,
                Weight = 1
            };
            geoJSON.Tooltip = new Tooltip
            {
                Content = geoSystem.Name,
                Offset = new int[] { 0, 0 },
                Permanent = true,
                Opacity = 0,
                VisibilityZoomLevels = new VisibilityZoomLevel()
                {
                    MaxZoomLevel = 1,
                    MinZoomLevel = 1
                }
            };

            return geoJSON;
        }

        
    }
}
