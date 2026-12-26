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
    }
}