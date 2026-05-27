using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace minesucker.Content
{
    public class BombTile : TileBase
    {
        public override event Action<FieldChangedEventArgs> OnFieldChanged;
        public BombTile(Tuple<int, int> coords)
        {
            this.coords = coords;
            sprite = SpriteLoader.LoadSprite("bomb");
        }
        public override void MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                OnFieldChanged?.Invoke(new FieldChangedEventArgs
                {
                    Type = FieldType.Bomb,
                    Сoords = coords,
                    NumberValue = numberValue,
                    IsLeftButton = true,
                });
            else if (e.RightButton == MouseButtonState.Pressed)
                OnFieldChanged?.Invoke(new FieldChangedEventArgs
                {
                    Type = FieldType.Bomb,
                    Сoords = coords,
                    NumberValue = numberValue,
                    IsLeftButton = false,
                });
        }
    }
}
