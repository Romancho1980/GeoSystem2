using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace GeoSystems.Domain.Model;

public class Geometry
{
    public Guid Id { get; set; }
    /// <summary>
    /// Имя системы координат.
    /// </summary>
    public string CoordinateReferenceSystem { get; set; } = string.Empty;
    /// <summary>
    /// Граница (контур) геосистемы.
    /// Задается с помощью полигона, мультиполигона или геометрии в формате GeoJSON.
    /// </summary>
    public string Border { get; set; } = string.Empty;

    /// <summary>
    /// Дополнительное свойство, переводящее строку с координатами в двумерный массив для Leaflet
    /// </summary>
    /*[NotMapped]
    public double[][] BorderAsDoubleArray
    {
        get
        {
            var coordinates = Border.Replace(" ", "")
                                  .Trim('[', ']')
                                  .Split(new[] { "],[", "]," }, StringSplitOptions.RemoveEmptyEntries);

            var culture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            // Создаем массив массивов double
            double[][] border = coordinates.Select(coord =>
                coord.Split(',')
                    .Select(double.Parse)
                    .ToArray()
            ).ToArray();

            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            return border;
        }
    }*/

    
    /// <summary>
    /// Ограничивающий прямоугольник в формате GeoJSON.
    /// Вычисляется по информации, хранящейся в Border.
    /// </summary>
    public string BoundingBox {  get; set; } = string.Empty;
    /// <summary>
    /// Координаты центра геосистемы в формате GeoJSON.
    /// </summary>
    public string Center { get; set; } = string.Empty;
    /// <summary>
    /// Информация о геосистеме в формате GeoJSON. 
    /// Отображается по умолчанию в виджете визуализации карты на главной странице геосистемы.
    /// </summary>
    public string DefaultContentInGeoJSON { get; set; } = string.Empty;
    /// <summary>
    /// Стиль для объектов GeoJSON.
    /// Изменяет или дополняет стиль по умолчанию.
    /// </summary>
    public string GeoJsonStyle {  get; set; } = string.Empty;
    /// <summary>
    /// Тип стиля, исполььзуемого для визуализации объектов GeoJSON.
    /// </summary>
    public string GooJsonStyleType {  get; set; } = string.Empty;
    /// <summary>
    /// Альтернативные варианты геоконтента в форматах, отличных от GeoJSON.
    /// </summary>
    public List<AltGeoContent> AltGeoContents { get; set; } = [];


}
