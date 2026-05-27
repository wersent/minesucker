using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Windows;

namespace minesucker.Content
{
    public class DefaultTile : TileBase
    {
        public override event Action<FieldChangedEventArgs> OnFieldChanged;
        public DefaultTile(Tuple<int, int> coords)
        {
            this.coords = coords;
        }
        public override void MouseDown(object sender, MouseButtonEventArgs e)
        {
            OnFieldChanged?.Invoke(new FieldChangedEventArgs
            {
                Type = FieldType.Default,
                Сoords = coords,
                NumberValue = numberValue
            });
        }
    }
}
