using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using интерфейс.Data;
using интерфейс.Models;

namespace интерфейс
{
    
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MapPage : Page
    {
        Navigator navigator;
       
        Order CurrentOrder = new Order();
        private MyPoint _homeAddr; 
        private MyPoint _restAddr;
        private MyPoint _robotPos;
        JsonNode json = JsonNode.Parse(File.ReadAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json")));
        /// <summary>
        /// переменная отображает как сработал в последний раз навигатор
        /// </summary>
        private int _navigStSuccess = 2;
        /// <summary>
        /// отображает статус доставки
        /// </summary>
        private int _delivState = 0;
        public MapPage()
        {
            InitializeComponent();
            OrderReading();
            if (FieldCell.ReadField() == 1)
            {
                FieldCell.CreateField();
            }
            NavigatorInit();
            DrawField();
        }
        private void OrderReading()
        {
            using (var db = new Data.AppDbContext())
            {
                var order = db.Orders.OrderByDescending(o => o.Id).FirstOrDefault();
                if (order != null)
                {
                    CurrentOrder = order;
                    _homeAddr = new MyPoint(order.ToAddress_X, order.ToAddress_Y);
                    _restAddr = new MyPoint(order.FromAddress_X, order.FromAddress_Y);
                    _delivState = order.Status;
                    StartAddressKostilText.Text = $"{order.FromAddress_X};{order.FromAddress_Y}"; //избавиться и переписать метод снизу при 1 возможности
                    ExitAddressKostilText.Text = $"{order.ToAddress_X};{order.ToAddress_Y}";
                }
                else
                {
                    MessageBox.Show("No active orders found.");
                }
            }
        }
        private int NavigatorWork()
        {
            _robotPos = Robot.CurrentPos;
            navigator.MakeStart(new MyPoint(_robotPos.X, _robotPos.Y));
            if (_delivState == 0)
            {
                navigator.MakeExit(new MyPoint(_restAddr.X, _restAddr.Y));
                _delivState++;
            }
            else if (_delivState == 1)
            {
                navigator.MakeExit(new MyPoint(_homeAddr.X, _homeAddr.Y));
                _delivState++;
            }
            else
            {
                SaveTodata();
                return 1;
            }
            _navigStSuccess = navigator.StartFindingWay();
            return _navigStSuccess == 0 ? 0 : _navigStSuccess;
        }
        private int NavigatorInit() //в будущем хочу сначала выбирается координата для дома и робота и при корректном выборе цвета меняются затем показывается путь и начинается доставка то есть разбор на 2 действия а сейчас 1
        {
            navigator = new Navigator();
            if (_homeAddr.X < FieldCell.cells.GetLength(0) && _restAddr.X < FieldCell.cells.GetLength(0) && _homeAddr.Y < FieldCell.cells.GetLength(1) && _restAddr.Y < FieldCell.cells.GetLength(1))
            {
                if ((_restAddr.X == _homeAddr.X) && (_restAddr.Y == _homeAddr.Y))
                {
                    return 3;
                }
            }
            else
            {
                return 2;
            }
            return 0;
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
            Border borderr = (Border)MapGrid.Children[_homeAddr.Y * MapGrid.Columns + _homeAddr.X];
            borderr.Child = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(255, 255, 0, 0)) 
            };
            borderr = (Border)MapGrid.Children[_restAddr.Y * MapGrid.Columns + _restAddr.X];
            borderr.Child = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(255, 255, 0, 0)) 
            };
            borderr = (Border)MapGrid.Children[_robotPos.Y * MapGrid.Columns + _robotPos.X];
            borderr.Child = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(255, 7, 30, 79)) //костыль тк у меня есть свойство находится ли клетка в пути а я ее не юзаю
            };
        }
        private void DrawWay()
        {
            MyPoint start = navigator.TakeStart();
            MyPoint point = navigator.TakeExit();
            int index = point.Y* MapGrid.Columns + point.X; 
            Border border = (Border)MapGrid.Children[index];
            border.Child = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(55, 255, 0, 0)) //костыль тк у меня есть свойство находится ли клетка в пути а я ее не юзаю
            };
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
        void MyRobotButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(json["Map"]["LastTagRest"].ToString());

        }
        void NewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            SaveTodata();
            ((MainWindow)Application.Current.MainWindow).MakeNewOrder();
            NewOrderStuffButton.Background = Brushes.LightBlue;
        }
        void StartDeliveryButton_Click(object sender, RoutedEventArgs e) //нет логики Робот-рестик робот-дом
        {
            
            int c = NavigatorWork();
            if (c == 0)
            {
                DrawWay();
                foreach (var item in Robot.GetWay()) //инструмент для дебага пути
                {
                    UbratSrazuPosle.Text += $"X: {item.X} Y: {item.Y} {Environment.NewLine}";
                }
            }
            KostilText.Text += "   " + c.ToString();
            KostilText.Text = "Статус симуляции:";
            switch (_navigStSuccess) //инструмент для дебага статуса навигатора
            { 
                case 0: KostilText.Text += "путь найден успешно";              break;
                case 1: KostilText.Text += "путь не был найден";               break;
                case 2: KostilText.Text += "некорректные данные";              break;
                case 3: KostilText.Text += "начало = концу"; break;
                default: break;
            }
            Robot.RunningRob(UpdateRobPos);
        }
        private void UpdateRobPos(MyPoint point)
        {
            Border border = (Border)MapGrid.Children[_robotPos.Y * MapGrid.Columns + _robotPos.X];
            border.Child = null;
            _robotPos = point;
            border = (Border)MapGrid.Children[_robotPos.Y * MapGrid.Columns + _robotPos.X];
            border.Child = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(255, 7, 30, 79))
            };
        }
        private void SaveTodata()
        {
            using (AppDbContext db = new AppDbContext())
            {
                Order cur = db.Orders.FirstOrDefault(o => o.Id == CurrentOrder.Id);
                if(cur != null)
                {
                    cur.Status = _delivState;
                    db.SaveChanges();
                }
            }
            json["Delivery"]["Rob_Pos"][0] = _robotPos.X;
            json["Delivery"]["Rob_Pos"][1] = _robotPos.Y;
            json["Delivery"]["Id"] = CurrentOrder.Id;
            File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json"), json.ToJsonString());
        }

        private void LRobSpeed_Click(object sender, RoutedEventArgs e)
        {
            Robot.ChanMultSpeed(true);
            if (Robot.SpeedMultiple > 0.26)
            {
                HigherSpeedButton.Visibility = Visibility.Visible;
            }
            else
            {
                LowerSpeedButton.Visibility = Visibility.Hidden;
            }
            SpeedText.Text = $"{Robot.SpeedMultiple:F2}";
        }
        //{x:F2}
        private void HRobSpeed_Click(object sender, RoutedEventArgs e)
        {
            Robot.ChanMultSpeed(false);
            if (Robot.SpeedMultiple > 3)
            {
                HigherSpeedButton.Visibility = Visibility.Hidden;
            }
            else
            {
                LowerSpeedButton.Visibility = Visibility.Visible;
            }
            SpeedText.Text = $"{Robot.SpeedMultiple:F2}";
        }
    }
}
