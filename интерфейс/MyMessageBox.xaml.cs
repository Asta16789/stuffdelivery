using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace интерфейс
{
    /// <summary>
    /// Логика взаимодействия для MyMessageBox.xaml
    /// </summary>
    public partial class MyMessageBox : Window
    {
        public MyMessageBox()
        {
            InitializeComponent();
        }
        public void Showw(Action<object> actionfirst, Action<object> actionred, string text = "", string firstbuttext = "", string secondbutton = "")
        {

        }
        public void Showw(string text = "", string firstbuttext = "", string secondbutton = "")
        {

        }
        /// <summary>
        /// red - отрицательнаф кнопка, first - положительная кнопка
        /// </summary>
        /// <param name="action"></param>
        /// <param name="isfirst"></param>
        /// <param name="text"></param>
        /// <param name="firstbuttext"></param>
        /// <param name="secondbutton"></param>
        public void Showw(Action<object> action, bool isfirst, string text = "", string firstbuttext = "", string secondbutton = "")
        {

        }

        void FirstButton_Click(object sender, RoutedEventArgs e)
        {

        }
        void SecondButton_Click(object sender, RoutedEventArgs e)
        {

        }



    }
}
