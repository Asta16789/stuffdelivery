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
using интерфейс.Models;

namespace интерфейс
{
    
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MapPage : Page
    {
        Navigator navigator;
        private int FindingWayState = 2;
        public MapPage()
        {
            InitializeComponent();
            
            int c = FieldCell.ReadField();
            if (c == 0)
            {
                //NavigatorInitial();
                DrawField();
            }
            else if (c == 1)
            {
                FieldCell.CreateField();
                //NavigatorInitial();
                DrawField();
            }



            
        }
        
        private int NavigatorInitial() //в будущем хочу сначала выбирается координата для дома и робота и при корректном выборе цвета меняются затем показывается путь и начинается доставка то есть разбор на 2 действия а сейчас 1
        {
            navigator = new Navigator();
            string[] strPo = (StartAddressKostilText.Text.Trim() + ";"+ ExitAddressKostilText.Text.Trim()).Split(";");
            int[] CoordinateStEx = { 0, 0 , 0, 0};
            if (strPo.Length == 4)
            {
                for (int i = 0; i < strPo.Length; i++)
                {
                    if (!(int.TryParse(strPo[i], out CoordinateStEx[i]) && (CoordinateStEx[i] < FieldCell.cells.GetLength(i % 2)) && (CoordinateStEx[i] >= 0)))
                    {
                        MessageBox.Show("Incorrect data"); //нашел ошибку что после 4го 5го запуска приложение крашится
                        return 2;
                    }
                    StartAddressKostilText.Text += strPo[i]; //для дебага, затем убрать
                }   
            }
            else
            {
                return 2;
            }
            if (CoordinateStEx[0] == CoordinateStEx[2] && CoordinateStEx[1] == CoordinateStEx[3])
            {
                MessageBox.Show("Start and finish cant in one place");
                return 3;
            }
            navigator.MakeStart(new MyPoint(CoordinateStEx[0], CoordinateStEx[1]));
            navigator.MakeExit(new MyPoint(CoordinateStEx[2], CoordinateStEx[3]));
            
            FindingWayState = navigator.StartFindingWay();

            Order order = new Order();


            return FindingWayState == 0? 0:FindingWayState;

        }
        private void DrawField()
        {
            MapGrid.Children.Clear();

            int width = FieldCell.cells.GetLength(0);
            int height = FieldCell.cells.GetLength(1);

            MapGrid.Rows = height;
            MapGrid.Columns = width;

            for (int y = 0; y < width; y++)
            {
                for (int x = 0; x < height; x++)
                {
                    Cell cell = FieldCell.cells[x, y];

                    Border border = new Border
                    {
                        Background = GetColor(cell),
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(0.3)
                    };

                    MapGrid.Children.Add(border);
                }
            }
        }
        private void DrawWay()
        {
            /*почему то у нас рисуется 0 0 клетка и не отображается с*/
            MyPoint start = navigator.TakeStart();
            MyPoint point = navigator.TakeExit();
            int index = point.Y* MapGrid.Columns + point.X; 
            Border border = (Border)MapGrid.Children[index];
            border.Child = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(120, 255, 0, 0)) //костыль тк у меня есть свойство находится ли клетка в пути а я ее не юзаю
            };
            index = 0;
            border = (Border)MapGrid.Children[0];
            border.Background = Brushes.Yellow;
            while (FieldCell.cells[point.X, point.Y].Previous.X != start.X || FieldCell.cells[point.X, point.Y].Previous.Y != start.Y)
            {
                point = FieldCell.cells[point.X, point.Y].Previous;
                if (FieldCell.cells[point.X, point.Y].MyCost >= 100)
                {
                    MessageBox.Show($"Путь проходит через стену: {point.X}, {point.Y}");
                }
                index = point.Y * MapGrid.Columns + point.X; 
                border = (Border)MapGrid.Children[index];
                border.Child = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(55, 255, 0, 0))
                };
            }

            index = start.Y * MapGrid.Columns + start.X;
            border = (Border)MapGrid.Children[index];
            border.Background = Brushes.Yellow;
        }
        private Brush GetColor(Cell cell)
        {
            switch (cell.TypeOfCell)
            {
                case CellState.Road:
                    return (Brush)Application.Current.Resources["MapRoadBrush"];
                case CellState.Water:
                    return (Brush)Application.Current.Resources["MapWaterBrush"];
                case CellState.Building:
                    return (Brush)Application.Current.Resources["MapBuildingBrush"];
                case CellState.Bridge:
                    return (Brush)Application.Current.Resources["MapBridgeBrush"];
                case CellState.Sand:
                    return (Brush)Application.Current.Resources["MapSandBrush"];
                case CellState.Green:
                    return (Brush)Application.Current.Resources["MapGreenBrush"];
                default:
                    return Brushes.Black;
            }
        }

        void NewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).MakeNewOrder();
            NewOrderStuffButton.Background = Brushes.LightBlue;
        }
        void StartDeliveryButton_Click(object sender, RoutedEventArgs e)
        {
            int c = NavigatorInitial();
            KostilText.Text += "   " + c.ToString(); 
            if (c == 0) //тут мне что то не нравится 0 == true
            {
                DrawWay();
            }
            
            KostilText.Text = "Статус симуляции:";
            switch (FindingWayState) // это тоже в отдельный метод
            {

                case 0:
                    KostilText.Text += "путь найден успешно";
                    break;
                case 1:
                    KostilText.Text += "путь не был найден";
                    break;
                case 2:
                    KostilText.Text += "некорректные данные";
                    break;
                case 3:
                    KostilText.Text += "дурень зачем доставлять от тебя к тебе же";
                    break;
                default:
                    break;
            }
           
        }
    }
}
