using Microsoft.VisualBasic.FileIO;
using minesucker.Content;
using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static minesucker.Content.TileBase;
using Color = System.Windows.Media.Color;
using Image = System.Drawing.Image;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace minesucker
{
    public partial class MainWindow : Window
    {
        private Rectangle[,] field = new Rectangle[64, 64];
        private Rectangle? currentTile = new();
        public MainWindow()
        {
            InitializeComponent();
            CreateField();
            MainField.Background = new SolidColorBrush(Color.FromRgb(23, 23, 22));        
        }

        public void CreateField()
        {
            int rows = field.GetLength(0);
            int cols = field.GetLength(1);

            for (int r = 0; r < rows; r++)
                Field.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            for (int c = 0; c < cols; c++)
                Field.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            for (int i = 0; i < rows; i++)
            {
                for (int  j = 0; j < cols; j++)
                {
                    DefaultTile defaultTile = new DefaultTile((i, j).ToTuple());

                    Rectangle rect = new Rectangle()
                    {
                        Tag = defaultTile,
                    };

                    Grid.SetRow(rect, i);
                    Grid.SetColumn(rect, j);
                    rect.Fill = defaultTile.defaultSprite;

                    defaultTile.OnFieldChanged += OnFieldAction;
                    rect.MouseDown += defaultTile.MouseDown;

                    field[i, j] = rect;
                    Field.Children.Add(rect);    
                }
            }
        }

        public void OnFieldAction(FieldChangedEventArgs e)
        {
            FieldType fieldType = e.Type;
            Tuple<int, int> fieldCoords = e.Сoords;
            int numValue = e.NumberValue;

            Check.Text = fieldType.ToString();

            if (fieldType == FieldType.Default)
            {
                char[,] fieldModel = CreateGame.GameMaker(field.GetLength(0), field.GetLength(1), 800, fieldCoords);

                for (int i = 0; i < 64; i++)
                    for (int j = 0; j < 64; j++)
                    {
                        if (field[i, j].Tag is DefaultTile defTile)
                            field[i, j].MouseDown -= defTile.MouseDown;
                        switch (fieldModel[i, j])
                        {
                            case 'b':
                                BombTile bombTile = new BombTile((i, j).ToTuple());
                                bombTile.OnFieldChanged += OnFieldAction;
                                field[i, j].MouseDown += bombTile.MouseDown;
                                field[i, j].Tag = bombTile; break;
                            case ' ':
                                EmptyTile emptyTile = new EmptyTile((i, j).ToTuple());
                                emptyTile.OnFieldChanged += OnFieldAction;
                                field[i, j].MouseDown += emptyTile.MouseDown;
                                field[i, j].Tag = emptyTile; break;
                            case '1' or '2' or '3' or '4' or '5' or '6' or '7' or '8':
                                NumberTile numTile = new NumberTile(Convert.ToInt32(fieldModel[i, j].ToString()), (i, j).ToTuple());
                                numTile.OnFieldChanged += OnFieldAction;
                                field[i, j].MouseDown += numTile.MouseDown;
                                field[i, j].Tag = numTile; break;
                        }
                    }
                OnFieldAction(new FieldChangedEventArgs { Type = FieldType.Empty, Сoords = fieldCoords, NumberValue = 0, IsLeftButton = true});
            }

            else if (fieldType == FieldType.Empty)
            {
                if (e.IsLeftButton == true)
                {
                    for (int i = -1; i <= 1; i++)
                        for (int j = -1; j <= 1; j++)
                        {
                            bool heightCheck = fieldCoords.Item1 + i >= 0 && fieldCoords.Item1 + i < 64 ? true : false;
                            bool widthCheck = fieldCoords.Item2 + j >= 0 && fieldCoords.Item2 + j < 64 ? true : false;

                            if (heightCheck && widthCheck && field[fieldCoords.Item1 + i, fieldCoords.Item2 + j].Tag is NumberTile numTile)
                                TileBase.SetTileSide(ref field[fieldCoords.Item1 + i, fieldCoords.Item2 + j], numTile, 1);
                            else if (heightCheck && widthCheck && field[fieldCoords.Item1 + i, fieldCoords.Item2 + j].Tag is EmptyTile emptyTile && emptyTile.showMode != 1)
                            {
                                if (i == 0 && j == 0)
                                    TileBase.SetTileSide(ref field[fieldCoords.Item1 + i, fieldCoords.Item2 + j], emptyTile, 1);
                                else
                                    OnFieldAction(new FieldChangedEventArgs { Type = FieldType.Empty, Сoords = (fieldCoords.Item1 + i, fieldCoords.Item2 + j).ToTuple(), NumberValue = 0, IsLeftButton = true});
                            }
                        }
                }
                else if (e.IsLeftButton == false && field[fieldCoords.Item1, fieldCoords.Item2].Tag is EmptyTile tile)
                {
                    TileBase.SetTileSide(ref field[fieldCoords.Item1, fieldCoords.Item2], tile, 3);
                    currentTile = field[fieldCoords.Item1, fieldCoords.Item2];
                }
            }

            else if (fieldType == FieldType.Bomb)
            {
                if (field[fieldCoords.Item1, fieldCoords.Item2].Tag is BombTile bombTile)
                {
                    if (e.IsLeftButton == true)
                    {
                        TileBase.SetTileSide(ref field[fieldCoords.Item1, fieldCoords.Item2], bombTile, 1);
                        currentTile = field[fieldCoords.Item1, fieldCoords.Item2];
                        Check.Text = "BOMB!";
                        Restart.Visibility = Visibility.Visible;
                        Field.IsHitTestVisible = false;
                    }
                    else if (e.IsLeftButton == false)
                    {
                        if (bombTile.showMode == 3)
                        {
                            TileBase.SetTileSide(ref field[fieldCoords.Item1, fieldCoords.Item2], bombTile, 2);
                            currentTile = field[fieldCoords.Item1, fieldCoords.Item2];
                        }
                        else
                        {
                            TileBase.SetTileSide(ref field[fieldCoords.Item1, fieldCoords.Item2], bombTile, 3);
                            currentTile = field[fieldCoords.Item1, fieldCoords.Item2];
                        }
                    }
                }
            }

            else if (fieldType == FieldType.Number)
            {
                if (field[fieldCoords.Item1, fieldCoords.Item2].Tag is NumberTile numTile)
                {
                    if (e.IsLeftButton == true)
                    {
                        if (numTile.showMode == 3)
                        {
                            TileBase.SetTileSide(ref field[fieldCoords.Item1, fieldCoords.Item2], numTile, 1);
                        }
                        else if (numTile.showMode == 1)
                        {
                            List<Rectangle> fieldVicility = new List<Rectangle>(9);
                            for (int i = -1; i <= 1; i++)
                                for (int j = -1; j <= 1; j++)
                                {
                                    bool heightCheck = fieldCoords.Item1 + i >= 0 && fieldCoords.Item1 + i < 64 ? true : false;
                                    bool widthCheck = fieldCoords.Item2 + j >= 0 && fieldCoords.Item2 + j < 64 ? true : false;

                                    if (heightCheck && widthCheck && field[fieldCoords.Item1 + i, fieldCoords.Item2 + j].Tag is TileBase tile && tile.showMode != 1)
                                        fieldVicility.Add(field[fieldCoords.Item1 + i, fieldCoords.Item2 + j]);
                                }
                            
                            if (numTile.IsFlagsSetRight(fieldVicility) != null)
                            {
                                if (numTile.IsFlagsSetRight(fieldVicility)?.Count == 0)
                                {
                                    foreach (var checkedField in fieldVicility)
                                    {
                                        if (checkedField.Tag is TileBase tile && tile is not EmptyTile && tile.showMode == 3)
                                            TileBase.SetTileSide(ref field[tile.coords.Item1, tile.coords.Item2], tile, 1);
                                        else if (checkedField.Tag is EmptyTile emptyTile)
                                            OnFieldAction(new FieldChangedEventArgs { Type = FieldType.Empty, Сoords = (emptyTile.coords.Item1, emptyTile.coords.Item2).ToTuple(), NumberValue = 0, IsLeftButton = true });
                                    }
                                }
                                else if (numTile.IsFlagsSetRight(fieldVicility)?.Count != 0)
                                    OnFieldAction(new FieldChangedEventArgs { Type = FieldType.Bomb, Сoords = numTile.IsFlagsSetRight(fieldVicility).First(), IsLeftButton = true});
                            }
                        }
                    }
                    else if (e.IsLeftButton == false)
                    {
                        if (numTile.showMode == 3)
                            TileBase.SetTileSide(ref field[fieldCoords.Item1, fieldCoords.Item2], numTile, 2);
                        else if (numTile.showMode == 2)
                            TileBase.SetTileSide(ref field[fieldCoords.Item1, fieldCoords.Item2], numTile, 3);
                        currentTile = field[fieldCoords.Item1, fieldCoords.Item2];
                    }
                }
            }
        }
        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            Field.IsHitTestVisible = true;
            if (currentTile != null && currentTile.Tag is TileBase tile)
                TileBase.SetTileSide(ref currentTile, tile, 3);
            currentTile = null;
            Restart.Visibility = Visibility.Hidden;
        }
        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Process.Start(Environment.ProcessPath);
            System.Windows.Application.Current.Shutdown();
        }
    }

    public enum FieldType
    {
        Number,
        Bomb,
        Empty,
        Default
    }
}