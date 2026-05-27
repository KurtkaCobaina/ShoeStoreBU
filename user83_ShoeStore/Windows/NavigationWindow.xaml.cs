using System;
using System.Windows;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
    public partial class NavigationWindow : Window
    {
        public NavigationWindow()
        {
            InitializeComponent();
            try
            {
                FIOLabel.Content = UserSession.FIO;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        /// <summary>
        /// Обработчик события для перехода на страницу с заказами
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ZakaiButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var zakaziWindow = new ZakaziWindow();
                zakaziWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        /// <summary>
        /// Обработчик события для перехода на страницу с товарами
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TovariButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tovariWindow = new TovariWindow();
                tovariWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }
        /// <summary>
        /// Обработчик события для выхода из системы
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
                UserSession.Id = -1;
                UserSession.Role_Id = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
    }
}
