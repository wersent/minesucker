using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Image = System.Drawing.Image;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace minesucker.Content
{
    public abstract class TileBase
    {
        readonly public ImageBrush defaultSprite = SpriteLoader.LoadSprite(nameof(defaultSprite));
        readonly public ImageBrush flagSprite = SpriteLoader.LoadSprite("flag");
        public ImageBrush sprite;
        public int showMode = 3;
        public int numberValue = 9;
        public abstract event Action<FieldChangedEventArgs> OnFieldChanged;
        public Tuple<int, int> coords;

        public class FieldChangedEventArgs : EventArgs
        {
            public FieldType Type { get; set; }
            public Tuple<int, int> Сoords { get; set; }
            public int NumberValue { get; set; }
            public bool? IsLeftButton { get; set; }
        }
        public static void SetTileSide(ref Rectangle rect, TileBase tile,
            [Description("1 - tile sprite, 2 - set flag on tile, 3 - reset to default tile sprite")] int showMode)
        {
            switch (showMode)
            {
                case 1:
                    rect.Fill = tile.sprite;
                    tile.showMode = 1; break;
                case 2:
                    rect.Fill = tile.flagSprite;
                    tile.showMode = 2; break;
                case 3:
                    rect.Fill = tile.defaultSprite;
                    tile.showMode = 3; break;
            }
        }
        public abstract void MouseDown(object sender, MouseButtonEventArgs e);
    }
}
