using System.Collections.Generic;

namespace GraphEditor.Business.Models
{
    public class PictureModel
    {
        public IList<RectangleModel> Rectangles { get; set; } = new List<RectangleModel>();

        public RectangleModel SelectedRectangle { get; set; }

        public IList<RectangleModel> SelectedRectangles { get; set; } = new List<RectangleModel>();

        /// <summary>Рамка выделения, пока пользователь тянет мышью по пустому месту; иначе null.</summary>
        public RectangleModel SelectionFrame { get; set; }
    }
}