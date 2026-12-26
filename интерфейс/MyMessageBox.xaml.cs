using System;
using System.Windows;

namespace интерфейс
{
    /// <summary>
    /// Логика взаимодействия для MyMessageBox.xaml
    /// </summary>
    public partial class MyMessageBox : Window
    {
        private Action _firstAction;
        private Action _secondAction;

        public MyMessageBox()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Показывает универсальное окно с двумя настраиваемыми кнопками.
        /// </summary>
        /// <param name="text">Текст сообщения</param>
        /// <param name="redButtonText">Текст красной кнопки</param>
        /// <param name="secondButtonText">Текст второй кнопки</param>
        /// <param name="redAction">Действие красной кнопки</param>
        /// <param name="secondAction">Действие второй кнопки</param>
        /// <param name="redButtonVisible">Отображать ли красную кнопку</param>
        /// <param name="secondButtonVisible">Отображать ли вторую кнопку</param>
        /// <returns>Результат нажатия кнопки</returns>
        public new static bool? Show(
            string text,
            string redButtonText = "Да",
            string secondButtonText = "Нет",
            Action redAction = null,
            Action secondAction = null,
            bool redButtonVisible = true,
            bool secondButtonVisible = true)
        {
            if (!redButtonVisible && !secondButtonVisible)
                throw new ArgumentException("Хотя бы одна кнопка должна быть видимой.");

            MyMessageBox window = new MyMessageBox();

            window.MessageText.Text = text;

            window.FirstButton.Content = redButtonText;
            window.SecondButton.Content = secondButtonText;

            window.FirstButton.Visibility = redButtonVisible ? Visibility.Visible : Visibility.Hidden;
            window.SecondButton.Visibility = secondButtonVisible ? Visibility.Visible : Visibility.Hidden;

            window._firstAction = redAction;
            window._secondAction = secondAction;

            if (Application.Current.MainWindow != null &&   Application.Current.MainWindow.IsLoaded && Application.Current.MainWindow.IsVisible)
            {
                window.Owner = Application.Current.MainWindow;
            }
            else
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }
            return window.ShowDialog();
        }

        /// <summary>
        /// Выполняет действие красной кнопки и закрывает окно.
        /// </summary>
        private void FirstButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _firstAction?.Invoke();
            }
            finally
            {
                DialogResult = true;
            }
        }

        /// <summary>
        /// Выполняет действие второй кнопки и закрывает окно.
        /// </summary>
        private void SecondButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _secondAction?.Invoke();
            }
            finally
            {
                DialogResult = false;
            }
        }
    }
}