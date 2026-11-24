using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Логика взаимодействия для указаниекордов.xaml
    /// </summary>
    public partial class NewOrderPage : Page
    {
        bool OrderWasFormed = false;
        bool HistoryVisible = false;
        public ObservableCollection<MenuItemData> CurrentMenu { get; set; }
        public NewOrderPage()
        {
            InitializeComponent();
            CurrentMenu = new ObservableCollection<MenuItemData>();
            DataContext = this;
            
        }
        void BackToMapButton_Click(object sender, RoutedEventArgs e) //от метода требуется чтобы он проерял корректность текущего домашнего адреса а также что заказ был выбран, кроме этого нужно определить переменную в какой нибудь json фальчик чтобы при открытии страницы он становился false и вместо надписи заказать была надпись выйти, затем когда заказ юыд выбран текст кнопки меняется на заказать, затем если все верно то переменнная из файла становится true мы перекидываемся на другую страницу с самой доставкой и уже кнопка начать заказ извлекает последний заказ со статусом 0, также проверка на то что заказ уже доставляется и тп
        {
            if (OrderWasFormed)
            {
                ((MainWindow)Application.Current.MainWindow).ReturnToMap();

            }
            else
            {
                var homie = NewAddressText.Text.Split(";");
                try
                {
                    using (AppDbContext db = new AppDbContext())
                    {


                        Order order = new Order();
                        order.FromAddress_X = Convert.ToInt32(homie[0]); //проблема если текст незаполнен с адресом или адрес в памяти то пизда нам
                        order.FromAddress_Y = Convert.ToInt32(homie[1]);
                        order.ToAddress_X = 1; // нужно научиться сохранять это
                        order.ToAddress_Y = 1;
                        order.Price = 1000; //нужно научитьс формировать это
                        order.Status = 0; //нужно менять это

                        db.Orders.Add(order);
                        db.SaveChanges();

                        int count = db.Orders.Count();

                        MessageBox.Show($"Количество заказов: {count}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"error: {ex.ToString()}", "EError");
                }
                OrderWasFormed = true;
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
                            break;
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
                        $"From: ({order.FromAddress_X};{order.FromAddress_Y}) " +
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
            int id = Convert.ToInt32(button.Tag);
            CurrentMenu.Clear();
            switch (id)
            {
                case 0:
                    CurrentMenu.Add(new MenuItemData("Кокос", 250, "C:\\Users\\user\\source\\repos\\интерфейс\\интерфейс\\Data\\Images\\Food\\coconut.jpg"));
                    break;
                case 1:
                    CurrentMenu.Add(new MenuItemData("Соль феечек", 150, "C:\\Users\\user\\source\\repos\\интерфейс\\интерфейс\\Data\\Images\\Food\\salt.png"));
                    break;
                case 2:
                    CurrentMenu.Add(new MenuItemData("Слезы крокодила", 100, "C:\\Users\\user\\source\\repos\\интерфейс\\интерфейс\\Data\\Images\\Food\\crocodile.png"));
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
                    index = index < 0 ? -1 : index+name.Length+1;//-1 не должно никогда выводиться тк существует проверка на содержание строки
                    
                    for (int i = 0; i < text.Length-1; i++)
                    {
                        if(i < index)
                        {
                            newStr[i] = text[i];
                        }
                        else if (i > index)
                        {
                            newStr[i] = text[i+hasDec];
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
                    BottomTextBoxBasket.Text = (new string(newStr)).Trim();
                }
                else
                {
                    BottomTextBoxBasket.Text += $"{name} {menuItemData.Quantity}   ";
                }
            }
            else
            {
                MessageBox.Show("Name is null");
            }
        }
    }
}
