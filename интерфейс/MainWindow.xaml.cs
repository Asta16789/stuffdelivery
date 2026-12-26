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
using интерфейс.Data;
using Microsoft.EntityFrameworkCore;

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
            using (var db = new AppDbContext())
            {
                db.Database.Migrate();
            }

            try
            {
                MainFrame.Navigate(new MapPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Ошибка запуска",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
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
    }
}