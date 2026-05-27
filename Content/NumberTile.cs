using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace minesucker.Content
{
    public class NumberTile : TileBase
    {
        public override event Action<FieldChangedEventArgs> OnFieldChanged;

        public NumberTile(int number, Tuple<int, int> coords)
        {
            numberValue = number;
            this.coords = coords;
            sprite = SpriteLoader.LoadSprite($"{numberValue}");
        }
        public List<Tuple<int, int>>? IsFlagsSetRight(List<Rectangle> fieldVicility)
        {
            List<Tuple<int, int>> extraFlags = new();
            List<Tuple<int, int>> remainBombs = new();

            foreach (var field in fieldVicility)
            {
                if (field.Tag is BombTile tile && tile.showMode != 2)
                    remainBombs.Add(tile.coords);
                else if (field.Tag is TileBase other && field.Tag is not BombTile && other.showMode == 2)
                    extraFlags.Add(other.coords);
            }

            if (extraFlags.Count == 0 && remainBombs.Count == 0)
                return extraFlags;
            else if (extraFlags.Count != 0 && remainBombs.Count != 0)
                return remainBombs;

            return null;
        }
        public override void MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                OnFieldChanged?.Invoke(new FieldChangedEventArgs
                {
                    Type = FieldType.Number,
                    Сoords = coords,
                    NumberValue = numberValue,
                    IsLeftButton = true,
                });
            else if (e.RightButton == MouseButtonState.Pressed)
                OnFieldChanged?.Invoke(new FieldChangedEventArgs
                {
                    Type = FieldType.Number,
                    Сoords = coords,
                    NumberValue = numberValue,
                    IsLeftButton = false,
                });
        }
    }
}
