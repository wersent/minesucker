using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace minesucker.Content
{
    public class SpriteLoader
    {
        public static ImageBrush LoadSprite(string fileName)
        {
            BitmapImage sprite = new BitmapImage(new Uri($"pack://application:,,,/Content/Sprites/{fileName}.png", UriKind.Absolute));
            ImageBrush brush = new ImageBrush(sprite);
            brush.Stretch = Stretch.Fill;
            RenderOptions.SetBitmapScalingMode(brush, BitmapScalingMode.NearestNeighbor);
            return brush;
        }
    }
}
