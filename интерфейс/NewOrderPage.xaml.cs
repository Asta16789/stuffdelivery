using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Xml.Linq;
//using System.Windows.Shapes;
using интерфейс.Data;
using интерфейс.Models;

namespace интерфейс
{
    /// <summary>
    /// Логика взаимодействия для указаниекордов.xaml
    /// </summary>
    public partial class NewOrderPage : Page
    {
        bool OrderWasFormed = false;
        bool HistoryVisible = false;
        private JsonNode json = JsonNode.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json")));
        //MyPoint RestAddr = new MyPoint(0, 0); //хочу сделать как проверку на то тоже лишнее
        /// <summary>
        /// либо текстбокс хранит инфу либо эта переменная
        /// </summary>
        int OrderPrice = 0;
        public ObservableCollection<MenuItemData> CurrentMenu { get; set; }
        public NewOrderPage()
        {
            InitializeComponent();
            CurrentMenu = new ObservableCollection<MenuItemData>();
            DataContext = this;
            using (AppDbContext db = new AppDbContext())
            {
                
                Order order = db.Orders.OrderByDescending(o => o.Id).FirstOrDefault();
                if (order != null)
                {
                    NewAddressText.Text = order.ToAddress_X.ToString() + ";" + order.ToAddress_Y.ToString();
                }
            }
            MyAddressButton.Content = "Address: " + NewAddressText.Text;
            
        }
        void BackToMapButton_Click(object sender, RoutedEventArgs e) //от метода требуется чтобы он проерял корректность текущего домашнего адреса а также что заказ был выбран, кроме этого нужно определить переменную в какой нибудь json фальчик чтобы при открытии страницы он становился false и вместо надписи заказать была надпись выйти, затем когда заказ юыд выбран текст кнопки меняется на заказать, затем если все верно то переменнная из файла становится true мы перекидываемся на другую страницу с самой доставкой и уже кнопка начать заказ извлекает последний заказ со статусом 0, также проверка на то что заказ уже доставляется и тп
        {
            
            if (OrderWasFormed)
            {
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Data.json"), json.ToJsonString());
                ((MainWindow)Application.Current.MainWindow).ReturnToMap();
            }
            else
            {
                
                int tag = (int)json["Map"]["LastTagRest"];
                int x = (int)json["Map"]["RestAddress"][tag][0];
                int y = (int)json["Map"]["RestAddress"][tag][1];
                json["Map"]["LastTagRest"] = tag;
                var homie = NewAddressText.Text.Split(";");
                try
                {
                    if(OrderPrice < 1)
                    {
                        MessageBox.Show("Empty order"); //ненавижу messagebox
                        return;
                    } 
                    if(homie.Length != 2 || !int.TryParse(homie[0] + homie[1], out int tyetyrgn))
                    {
                        MessageBox.Show("Please save address");
                        return;
                    }
                    json["Map"]["HomeAddress"][0] = homie[0];
                    json["Map"]["HomeAddress"][1] = homie[1];
                    using (AppDbContext db = new AppDbContext())
                    {

                        Order order = new Order();
                        order.TagRest = tag;
                        order.ToAddress_X = Convert.ToInt32(homie[0]); //проблема если текст незаполнен с адресом или адрес в памяти то пизда нам
                        order.ToAddress_Y = Convert.ToInt32(homie[1]);
                        order.Price = OrderPrice; //нужно научитьс формировать это
                        order.Status = 0; //робот должен менять его на 1 когда заказ будет принят и на 2 когда заказ будет доставлен

                        db.Orders.Add(order);
                        db.SaveChanges();

                        int count = db.Orders.Count();
                        OrderWasFormed = true;
                        BackToMapButton.Content = "На главную";
                        MessageBox.Show($"Количество заказов: {count}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"error: {ex.ToString()}", "EError");
                }
               
            }
                
        }
        /// <summary>
        /// открывает TextBox для ввода адреса Visible = 0 Hidden = 1. 0 == 0  => return 1. 1 == 0 => return 0
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void MyAddressButton_Click(object sender, RoutedEventArgs e)
        {

            if (NewAddressText.Visibility == Visibility.Visible)   
            {
                NewAddressText.Text = NewAddressText.Text.Replace(" ", "");
                string str = NewAddressText.Text;
                
                if (str.Length > 2 && str.Length < 10 && str.Contains(";")) //метод рассчитан на поле максимум 9999 на 9999 проблема что в случае если что то неправильно текст просто убирается
                {
                    foreach (char c in str)
                    {
                        if ((c >= '0' && c <= '9') || c == ';')
                        {
                            continue;
                        }
                        else
                        {
                            NewAddressText.ToolTip = "разрешенные символы: 0-9, ;";
                            NewAddressText.Background = new SolidColorBrush(Color.FromArgb(128, 219, 79, 79));
                            return;
                        }
                    }
                    NewAddressText.ToolTip = string.Empty;
                    NewAddressText.Background = Brushes.AliceBlue;
                    MyAddressButton.Content = "Address: " + NewAddressText.Text;
                    NewAddressText.Visibility = Visibility.Hidden;
                }
                else
                {
                    if (NewAddressText.Text == "Изменить...")
                    {
                        NewAddressText.Visibility = Visibility.Hidden;
                        return;
                    }
                    NewAddressText.ToolTip = "адрес от 0 до 9999, разделитель ;";
                    NewAddressText.Background = new SolidColorBrush(Color.FromArgb(128, 219, 79, 79));
                }
                
                //NewAddressText.Visibility = (Visibility)Convert.ToInt32(NewAddressText.Visibility == Visibility.Visible);
            }
            else
            {
                MyAddressButton.Content = "Save";
                NewAddressText.Visibility = Visibility.Visible;
            }
            
        }

        private void NewAddressText_KeyDown(object sender, KeyEventArgs e)
        {

        } 

        private void OrdersHistory_Click(object sender, RoutedEventArgs e)
        {
            if (!HistoryVisible)
            {
                using (AppDbContext db = new AppDbContext())
                {
                    var orders = db.Orders.AsNoTracking().ToList();

                    OrdersHistoryText.Clear();
                    foreach (var order in orders)
                    {
                        OrdersHistoryText.Text += $"{order.Id}.     " +
                        $"tag: ({order.TagRest}) " +
                        $"To: ({order.ToAddress_X};{order.ToAddress_Y}) " +
                        $"Price: {order.Price} " +
                        $"State: {order.Status} \n";
                    }
                }
            }
            else
            {
                OrdersHistoryText.Text = string.Empty;
            }
            HistoryVisible = !HistoryVisible;
        }
        private void Restaurant_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            int id = Convert.ToInt32(button.Tag); //получаем тэг кнопки
            CurrentMenu.Clear(); //очищаем карточки
            BottomTextBoxBasket.Text = string.Empty; //очищаем строку корзины
            OrderPrice = 0; //Смена ресторана обнуляет цену, но не корзину 
            TotalPriceText.Text = OrderPrice.ToString(); //избавиться в будущем. смотреть на объявление для подробностей
            
            json["Map"]["LastTagRest"] = id;
            switch (id)
            {
                case 0:
                    CurrentMenu.Add(new MenuItemData("Кокос", 250, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images", "Food", "coconut.jpg"), id));
                    CurrentMenu.Add(new MenuItemData("Америкос", 3000, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images", "Food", "coconut.jpg"), id));//изменить объявление и сохранять только тэг рестика
                    CurrentMenu.Add(new MenuItemData("Пыльца фей", 450, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images", "Food", "bestdust.jpg"), id));
                    break;
                case 1:
                    CurrentMenu.Add(new MenuItemData("Соль феечек", 150, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images", "Food", "salt.png"), id));
                    CurrentMenu.Add(new MenuItemData("Тазик семечек", 99, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images", "Food", "salt.png"), id));
                    break;
                case 2:
                    CurrentMenu.Add(new MenuItemData("Слезы крокодила", 100, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images", "Food", "crocodile.png"), id));
                    CurrentMenu.Add(new MenuItemData("Мыло Валентина", 1000, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images", "Food", "crocodile.png"), id));
                    break;
                default:
                    break;
            }
        }

        private void AddOneStuff_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            var item = (MenuItemData)button.DataContext;
            item.ChangeQuantity(+1);
            if (item.Quantity > 0)
            {
                var parent = VisualTreeHelper.GetParent(button);
                Button minusButton = (Button)VisualTreeHelper.GetChild(parent, 2);
                minusButton.Visibility = Visibility.Visible;
            }
            if (item.Quantity > 98)
            {
                button.Visibility = Visibility.Hidden;
            }
            OrderPrice += item.Price;
            TotalPriceText.Text = OrderPrice.ToString(); //избавиться в будущем
            BasketChanged(item);
        }

        private void DeleteOneStuff_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            var item = (MenuItemData)button.DataContext;
            item.ChangeQuantity(-1);
            if (item.Quantity < 1)
            {
                button.Visibility = Visibility.Hidden;
            }
            else if (item.Quantity < 99)
            {
                var parent = VisualTreeHelper.GetParent(button);
                Button plusButton = (Button)VisualTreeHelper.GetChild(parent, 0);
                plusButton.Visibility = Visibility.Visible;
            }
            if (item.Quantity < 99)
            {

            }
            OrderPrice -= item.Price;
            TotalPriceText.Text = OrderPrice.ToString(); //избавиться в будущем
            BasketChanged(item);
        }


        private void BasketChanged(MenuItemData menuItemData)
        {
            string name = menuItemData.Name;
            if (name != null)
            {
                string text = BottomTextBoxBasket.Text;
                
                if (text.Contains(name))
                {
                    int hasDec = menuItemData.Quantity / 10 > 0 ? 1 : 0;
                    char[] newStr = new char[text.Length + hasDec];
                    var index = text.IndexOf(name);

                    if(menuItemData.Quantity == 0)
                    {
                        int lineStart = text.LastIndexOf("\r", index); //перестало работать
                        if ( lineStart < 0 )
                            lineStart = 0;
                        else
                            lineStart+=2;
                        int lineEnd = text.IndexOf("\n", index);
                        if (lineEnd == -1)
                            lineEnd = text.Length;
                        else
                            lineEnd++;
                        BottomTextBoxBasket.Text = text.Remove(lineStart, lineEnd - lineStart);
                        return;
                    }

                    index = index < 0 ? -1 : index+name.Length+1;//-1 не должно никогда выводиться тк существует проверка на содержание строки
                    
                    for (int i = 0; i < text.Length; i++)
                    {
                        if(i < index)
                        {
                            newStr[i] = text[i];
                        }
                        else if (i > index)
                        {
                            newStr[i + hasDec] = text[i];
                        }
                        else
                        {
                            if (hasDec == 1)
                            {
                                newStr[i] = Convert.ToChar(((menuItemData.Quantity - (menuItemData.Quantity % 10)) / 10) + '0');
                                newStr[i + 1] = Convert.ToChar(menuItemData.Quantity % 10  + '0');
                                i++;
                            }
                            else
                            {
                                newStr[i] = Convert.ToChar((menuItemData.Quantity + '0'));
                            }
                        } 
                    }
                    BottomTextBoxBasket.Text = (new string(newStr))/*.Trim()*/;
                }
                else
                {
                    BottomTextBoxBasket.Text += $"{name} {menuItemData.Quantity}{Environment.NewLine}";
                }
            }
            else
            {
                MessageBox.Show("Name is null");
            }
        }

        public void SaveTodata()
        {

        }
    }
}
