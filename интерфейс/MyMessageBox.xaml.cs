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
        /// <param name="firstButtonText">Текст красной кнопки</param>
        /// <param name="secondButtonText">Текст второй кнопки</param>
        /// <param name="firstAction">Действие красной кнопки</param>
        /// <param name="secondAction">Действие второй кнопки</param>
        /// <param name="firstButtonVisible">Отображать ли красную кнопку</param>
        /// <param name="secondButtonVisible">Отображать ли вторую кнопку</param>
        /// <returns>Результат нажатия кнопки</returns>
        public new static bool? Show(
            string text,
            string firstButtonText = "Да",
            string secondButtonText = "Нет",
            Action firstAction = null,
            Action secondAction = null,
            bool firstButtonVisible = true,
            bool secondButtonVisible = true)
        {
            if (!firstButtonVisible && !secondButtonVisible)
                throw new ArgumentException("Хотя бы одна кнопка должна быть видимой.");

            MyMessageBox window = new MyMessageBox();

            window.MessageText.Text = text;

            window.FirstButton.Content = firstButtonText;
            window.SecondButton.Content = secondButtonText;

            window.FirstButton.Visibility = firstButtonVisible ? Visibility.Visible : Visibility.Hidden;
            window.SecondButton.Visibility = secondButtonVisible ? Visibility.Visible : Visibility.Hidden;

            window._firstAction = firstAction;
            window._secondAction = secondAction;

            if (Application.Current.MainWindow != null)
                window.Owner = Application.Current.MainWindow;
            else
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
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