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

namespace интерфейс
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
            
            MainFrame.Navigate(new MapPage());
        }
       
        public void MakeNewOrder()
        {
            MainFrame.Navigate(new NewOrderPage());
        }
        public void ReturnToMap()
        {
            MainFrame.Navigate(new MapPage());
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(MainFrame.Content is Page CurrentPage)
            {
                if (CurrentPage is MapPage mapPage)
                    {
                    mapPage.SaveTodata();
                }
                if (CurrentPage is NewOrderPage newOrderPage)
                {
                    newOrderPage.SaveTodata();
                }
            }
        }


        //private void FieldInitial()
        //{
        //    FieldCell.SettingRandomField();
        //    navigator = new Navigator();
        //    navigator.MakeExit(new MyPoint(0, 0));
        //    navigator.MakeStart(new MyPoint(0, 0));
        //    navigator.StartFindingWAy();
        //}
        //private void DrawField()
        //{
        //    MapGrid.Children.Clear();

        //    int width = FieldCell.cells.GetLength(0);
        //    int height = FieldCell.cells.GetLength(1);

        //    MapGrid.Rows = height;
        //    MapGrid.Columns = width;

        //    for (int y = 0; y < height; y++)
        //    {
        //        for (int x = 0; x < width; x++)
        //        {
        //            Cell cell = FieldCell.cells[x, y];

        //            Border border = new Border
        //            {
        //                Background = GetColor(cell),
        //                BorderBrush = Brushes.Black,
        //                BorderThickness = new Thickness(0.3)
        //            };

        //            MapGrid.Children.Add(border);
        //        }
        //    }
        //}
        //private void DrawWay()
        //{

        //    MyPoint start = navigator.TakeStart();
        //    MyPoint point = navigator.TakeExit();
        //    int index = point.Y * MapGrid.Columns + point.X;
        //    Border border = (Border)MapGrid.Children[index];
        //    border.Child = new Border
        //    {
        //        Background = new SolidColorBrush(Color.FromArgb(120, 255, 0, 0))
        //    };
        //    index = 0;
        //    border = (Border)MapGrid.Children[0];
        //    border.Background = Brushes.Yellow;
        //    while (FieldCell.cells[point.X, point.Y].Previous.X != start.X || FieldCell.cells[point.X, point.Y].Previous.Y != start.Y)
        //    {
        //        point = FieldCell.cells[point.X, point.Y].Previous;
        //        index = point.Y * MapGrid.Columns + point.X;
        //        border = (Border)MapGrid.Children[index];
        //        border.Child = new Border
        //        {
        //            Background = new SolidColorBrush(Color.FromArgb(55, 255, 0, 0))
        //        };
        //    }

        //    index = start.Y*MapGrid.Columns + start.X;
        //    border = (Border)MapGrid.Children[index];
        //    border.Background = Brushes.Yellow;
        //}
        //private Brush GetColor(Cell cell)
        //{
        //    switch (cell.TypeOfCell)
        //    {
        //        case CellState.Road:
        //            return (Brush)Application.Current.Resources["MapRoadBrush"];
        //        case CellState.Water:
        //            return (Brush)Application.Current.Resources["MapWaterBrush"];
        //        case CellState.Building:
        //            return (Brush)Application.Current.Resources["MapBuildingBrush"];
        //        case CellState.Bridge:
        //            return (Brush)Application.Current.Resources["MapBridgeBrush"];
        //        case CellState.Sand:
        //            return (Brush)Application.Current.Resources["MapSandBrush"];
        //        case CellState.Green:
        //            return (Brush)Application.Current.Resources["MapGreenBrush"];
        //        default:
        //            return Brushes.Black;
        //    }
        //}

        //void MakeNewOrder(object sender, RoutedEventArgs e)
        //{
        //    NewOrderStuffButton.Background = Brushes.LightBlue;
        //}
    }
}