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
    /// Interaction logic for MainWindow.xaml добавить проверку корд робота если не корректные то менять на рандомные координаты с ценой клетки меньше 20
    /// </summary>
    public partial class MapPage : Page
    {
        Navigator navigator;
       
        Order CurrentOrder = new Order();
        private int _delPrice = 0;
        private int _prodPrice = 0;
        private bool delRun = false;
        private int _navigatorinitState = 0;
        private int _curId;
        private MyPoint _homeAddr; 
        private MyPoint _restAddr;
        private MyPoint _robotPos;
        JsonNode json = JsonNode.Parse(File.ReadAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json")))!;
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
            int cm = FieldCell.ReadField();
            if (cm == 1)
            {
                MessageBox.Show("Файл карты поврежден, будет создан новый");
                FieldCell.CreateField();
            }
            
            OrderReading();

            RobotReading();
            if(Robot.CurrentPos.X < 0 || Robot.CurrentPos.Y < 0 || Robot.CurrentPos.X >= FieldCell.cells.GetLength(0) || Robot.CurrentPos.Y >= FieldCell.cells.GetLength(1) || FieldCell.cells[Robot.CurrentPos.X, Robot.CurrentPos.Y].MyCost > 100)
            {
                MyMessageBox.Show("Invalid data json robot", redButtonVisible: false, secondButtonText: "ужас");
                Robot.ScanData(new MyPoint(0, 0));
            }

            _navigatorinitState = NavigatorInit();
            switch (_navigatorinitState)
            {
                case 0:
                    break;
                case 2:
                    MessageBox.Show("некорректные данные");
                    _delivState = 2;
                    break;
                case 3:
                    
                    MessageBox.Show("Сам спустись с квартирки своей и закажи, я че должен тратить бенз чтобы ты в итоге сам спустился");
                    _delivState = 2;
                    break;
                default:
                    break;
            }

            DrawField();
        }
        private void RobotReading()
        {
            _robotPos.X = (int)json["Delivery"]!["Rob_Pos"]![0]!;
            _robotPos.Y = (int)json["Delivery"]!["Rob_Pos"]![1]!;
            if (_robotPos.X < 0 || _robotPos.Y < 0 || _robotPos.X >= FieldCell.cells.GetLength(0) || _robotPos.Y >= FieldCell.cells.GetLength(1))
            {
                MyMessageBox.Show("Invalid data json", redButtonVisible: false, secondButtonText: "ужас");
                _robotPos.X = 0;
                _robotPos.Y = 0;
            }
            Robot.ScanData(_robotPos);
        }
        private void OrderReading()
        {
            try
            {
                using (var db = new Data.AppDbContext())
                {
                    var order = db.Orders.OrderByDescending(o => o.Id).FirstOrDefault();
                    if (order != null)
                    {
                        int tag = order.TagRest;
                        
                        _restAddr.X = (int)json["Map"]["RestAddress"][tag][0];
                        _restAddr.Y = (int)json["Map"]["RestAddress"][tag][1];
                        if (_restAddr.X < 0 ||_restAddr.Y < 0 || _restAddr.X >= FieldCell.cells.GetLength(0) || _restAddr.Y >= FieldCell.cells.GetLength(1) || FieldCell.cells[_restAddr.X, _restAddr.Y].MyCost >= 20)
                        {
                            FieldCell.ChangeRestAddr(tag);
                        }
                        CurrentOrder = order;
                        _curId = (int)json["Delivery"]!["Id"]!;
                        if (_curId == CurrentOrder.Id)
                        {
                            _delPrice = (int)json["Delivery"]!["PriceDelivery"]!;
                            
                        }
                        else
                        {
                            _delPrice = 0;
                            _curId = CurrentOrder.Id;

                            json["Delivery"]!["StatDeliv"] = CurrentOrder.Status;
                            json["Delivery"]!["Id"] = _curId;
                            json["Delivery"]!["PriceDelivery"] = 0;
                            File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json"), json.ToJsonString());
                        }
                        _prodPrice = order.Price;
                        _homeAddr = new MyPoint(order.ToAddress_X, order.ToAddress_Y);
                        if (_restAddr.X < 0 || _restAddr.Y < 0 || _restAddr.X >= FieldCell.cells.GetLength(0) || _restAddr.Y >= FieldCell.cells.GetLength(1))
                        {
                            FieldCell.ChangeRestAddr(tag);
                            _restAddr.X = (int)json["Map"]!["RestAddress"]![tag]![0]!;
                            _restAddr.Y = (int)json["Map"]!["RestAddress"]![tag]![1]!;
                        }
                        if (_homeAddr.X < 0 || _homeAddr.Y < 0 || _homeAddr.X >= FieldCell.cells.GetLength(0) || _homeAddr.Y >= FieldCell.cells.GetLength(1))
                        {
                            MyMessageBox.Show("Invalid data home json", redButtonVisible: false, secondButtonText: "ужас");
                            _homeAddr.X = 0;
                            _homeAddr.Y = 0;
                        }
                        _delivState = order.Status;
                        StartAddressKostilText.Text = $"{_restAddr.X};{_restAddr.Y}"; //избавиться и переписать метод снизу при 1 возможности
                        ExitAddressKostilText.Text = $"{order.ToAddress_X};{order.ToAddress_Y}";
                    }
                    else
                        MyMessageBox.Show(text: "No active orders found.", redButtonVisible:false, secondButtonText:"ужас");
                }
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        /// <summary>
        /// 0 - успешное выполнение
        /// 2 - некорректные координаты
        /// 3 - Rest = home
        /// </summary>
        /// <returns></returns>
        private int NavigatorInit() //в будущем хочу сначала выбирается координата для дома и робота и при корректном выборе цвета меняются затем показывается путь и начинается доставка то есть разбор на 2 действия а сейчас 1
        {
            navigator = new Navigator();
            if (_homeAddr.X < FieldCell.cells.GetLength(0) && _restAddr.X < FieldCell.cells.GetLength(0) && _homeAddr.Y < FieldCell.cells.GetLength(1) && _restAddr.Y < FieldCell.cells.GetLength(1) && _homeAddr.X >= 0 && _homeAddr.Y >= 0 && _restAddr.X >= 0 && _restAddr.Y >= 0 && FieldCell.cells[_restAddr.X, _restAddr.Y].MyCost < 100 && FieldCell.cells[_homeAddr.X, _homeAddr.Y].MyCost < 100)
            {
                if ((_restAddr.X == _homeAddr.X) && (_restAddr.Y == _homeAddr.Y))
                    return 3;
            }
            else
                return 2;
            return 0;
        }

        private void DrawField()
        {
            MapGrid.Children.Clear();

            int width = FieldCell.cells.GetLength(0);
            int height = FieldCell.cells.GetLength(1);

            MapGrid.Rows = height;
            MapGrid.Columns = width;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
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
            borderr.Child = new Border{
                Background = new SolidColorBrush(Color.FromArgb(255, 255, 0, 0))
            };
            borderr = (Border)MapGrid.Children[_restAddr.Y * MapGrid.Columns + _restAddr.X];
            borderr.Child = new Border{
                Background = new SolidColorBrush(Color.FromArgb(255, 255, 0, 0))
            };
            borderr = (Border)MapGrid.Children[_robotPos.Y * MapGrid.Columns + _robotPos.X];
            borderr.Child = new Border {
                Background = new SolidColorBrush(Color.FromArgb(255, 7, 30, 79)) //мне уже лень делать borderbrush для робота, пусть будет такой цвет
            };
        }

        /// <summary>
        /// запуск навигатора, проверка на способность запуска, возможно int лишнее можно сделать void и хранить в переменной _navigStSuccess
        /// 0 - успешное выполнение
        /// 1 - путь не найден
        /// 2 - некорректные координаты 
        /// 3 - Start = Finish
        /// 4 - доставка завершена
        /// </summary>
        private int NavigatorWork()
        {
            _robotPos = Robot.CurrentPos;
            navigator.MakeStart(new MyPoint(_robotPos.X, _robotPos.Y));
            if (_delivState == 0)
                navigator.MakeExit(new MyPoint(_restAddr.X, _restAddr.Y));
            else if (_delivState == 1)
            {
                navigator.MakeExit(new MyPoint(_homeAddr.X, _homeAddr.Y));
            }
            else if (_delivState == 2)
                return 4; 

            _navigStSuccess = navigator.StartFindingWay();
            return _navigStSuccess;
        }
        
        private void DrawWay()
        {
            MyPoint start = navigator.TakeStart();
            MyPoint point = navigator.TakeExit();
            int index = point.Y* MapGrid.Columns + point.X; 
            Border border = (Border)MapGrid.Children[index];
            border.Child = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(55, 255, 0, 0)) 
            };
            while (FieldCell.cells[point.X, point.Y].Previous.X != start.X || FieldCell.cells[point.X, point.Y].Previous.Y != start.Y)
            {
                point = FieldCell.cells[point.X, point.Y].Previous;
                if (FieldCell.cells[point.X, point.Y].MyCost >= 100)
                {
                    MyMessageBox.Show(text: $"Путь проходит через стену: {point.X}, {point.Y}", redButtonVisible: false, secondButtonText: "Печалька");
                }
                index = point.Y * MapGrid.Columns + point.X; 
                border = (Border)MapGrid.Children[index];
                border.Child = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(55, 255, 0, 0))
                };
            }
            
        }
        
        void NewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            SaveTodata();
            switch (_delivState) //выглядит ужасно
            {
                case 0:
                    if(NewOrderStuffButton.Content != "еще раз чтобы отменить заказ")
                    {
                        NewOrderStuffButton.Content = "еще раз чтобы отменить заказ";
                        return;
                    }
                    break;
                case 1:
                    return;
                default:
                    break;
            }
            ((MainWindow)Application.Current.MainWindow).MakeNewOrder();
        }
        void StartDeliveryButton_Click(object sender, RoutedEventArgs e)
        {
            if (_navigatorinitState == 3)
            {
                MyMessageBox.Show(text: "Нормальный заказ сделай", redButtonVisible: false, secondButtonText: "Ок");
                return;
            }
            else if(_delivState == 2)
            {
                MyMessageBox.Show("Доставка завершена, сделайте новый заказ", redButtonVisible: false, secondButtonText: "Ок");
                return;
            }
            else if (delRun)
            {
                MyMessageBox.Show("Доставка уже идет, жди", redButtonVisible: false, secondButtonText: "Ок");
                return;
            }
            StartDeliveryStage();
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
        private void StartDeliveryStage()
        {
            _navigStSuccess = NavigatorWork();
            if (_navigStSuccess == 4)
            {
                delRun = false;
                RobotFinished(_robotPos);
                //MyMessageBox.Show("Доставка завершена", redAction: CallPayment, secondButtonText: "оплата", redButtonText: "семье будет плохо"); 
                return;
            }
            else if (_navigStSuccess == 0)
            {
                if (_delivState != (int)json["Delivery"]!["StatDeliv"]! || _delPrice == 0)
                    _delPrice += navigator.cost;
                DrawWay();
                delRun = true;
                Robot.RunningRob(UpdateRobPos, RobotFinished);
            }
            else if (_navigStSuccess == 3)
            {
                delRun = true;
                RobotFinished(_robotPos);
            }
            MyMessageBox.Show(text: $"Стоимость доставки: {_delPrice}", redButtonVisible: false, secondButtonText: "Ок");
            SimulText.Text = "Статус симуляции:";
            switch (_delivState) //статус доставки 0 - едет до ресторана, 1 - едет к дому, 2 - доставлено
            {
                case 0: SimulText.Text += "едет до ресторана"; break;
                case 1: SimulText.Text += "едет к дому"; break;
                case 2: SimulText.Text += "доставлено"; break;
                default: break;
            }
        }
        private void CallPayment()
        {
            MessageBox.Show("Метод оплаты был вызван");
            //вызов метода оплаты, принимает navigatorStSuccess и _delPrice. если перв = 3 то посчитать как самовывоз и вывести, выводить в Total delprice + , если 0 то оплата прошла успешно, если 1 то не прошла
        }
        private void RobotFinished(MyPoint point)
        {
            if (_delivState < 2)
            {
                _delivState++;
                StartDeliveryStage();
                return;
            }
            _delivState = 2;
            delRun = false;
            SaveTodata();
            MyMessageBox.Show("Доставка завершена", secondAction: CallPayment, secondButtonText: "оплата", redButtonText: "семье будет плохо"); //не работает вызов
        }
        public void SaveTodata()
        {
            if ((_navigStSuccess != 0 && _navigStSuccess != 4) || _navigatorinitState != 0 )
                return;
            using (AppDbContext db = new AppDbContext())
            {
                Order cur = db.Orders.FirstOrDefault(o => o.Id == CurrentOrder.Id);
                if(cur != null)
                {
                    cur.Status = _delivState;
                    db.SaveChanges();
                }
            }
            json["Delivery"]["PriceDelivery"] = _delPrice;
            json["Delivery"]["Rob_Pos"][0] = _robotPos.X;
            json["Delivery"]["Rob_Pos"][1] = _robotPos.Y;
            json["Delivery"]["Id"] = CurrentOrder.Id;
            json["Delivery"]["StatDeliv"] = _delivState;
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
        void MyRobotButton_Click(object sender, RoutedEventArgs e)
        {
            MyMessageBox.Show($"Координаты робота: {_robotPos.X};{_robotPos.Y} доставка в состоянии: {_delivState}" +
                $" статус последней итерации навигатора: {_navigStSuccess}", redButtonVisible: false, secondButtonText: "Ок");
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
    }
}
