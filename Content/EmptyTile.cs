using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace minesucker.Content
{
    public class EmptyTile : TileBase
    {
        public override event Action<FieldChangedEventArgs> OnFieldChanged;
        public EmptyTile(Tuple<int, int> coords)
        {
            numberValue = 0;
            this.coords = coords;
            sprite = SpriteLoader.LoadSprite("empty-tile");
        }
        public override void MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                OnFieldChanged?.Invoke(new FieldChangedEventArgs
                {
                    Type = FieldType.Empty,
                    Сoords = coords,
                    NumberValue = numberValue,
                    IsLeftButton = true,
                });
            else if (e.RightButton == MouseButtonState.Pressed)
                OnFieldChanged?.Invoke(new FieldChangedEventArgs
                {
                    Type = FieldType.Empty,
                    Сoords = coords,
                    NumberValue = numberValue,
                    IsLeftButton = false,
                });
        }
    }
}
