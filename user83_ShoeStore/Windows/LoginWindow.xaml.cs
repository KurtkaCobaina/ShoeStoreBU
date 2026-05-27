using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using user83_ShoeStore.Models;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
 
    public partial class LoginWindow : Window
    {
        ShoeStoreBUEntities context = ShoeStoreBUEntities.GetContext();
        public LoginWindow()
        {
            InitializeComponent();
            LoadData();
        }
        /// <summary>
        /// Метод для загрузки данных
        /// </summary>
        private void LoadData()
        {
            try
            {
                RoleCombobox.ItemsSource = context.Roli.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для авторизации в системе
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(LoginTextBox.Text) && !string.IsNullOrEmpty(PasswordPasswordBox.Password))
                {
                    var user = context.Polzovateli.FirstOrDefault(u => u.Login == LoginTextBox.Text && u.Parol == PasswordPasswordBox.Password);
                    if (user != null)
                    {

                        var selectedRole = RoleCombobox.SelectedItem as Roli;
                        if (selectedRole != null)
                        {
                            var user_role = context.Polzovateli.Include(u => u.Roli).FirstOrDefault(u => u.Id == user.Id && u.Roli.Any(r => r.Id == selectedRole.Id));
                            if (user_role != null)
                            {
                                UserSession.Id = user.Id;
                                UserSession.Role_Id = selectedRole.Id;
                                UserSession.FIO = user.FIO;

                                if (UserSession.Role_Id == 3)
                                {
                                    var TovariWindow = new TovariWindow();
                                    TovariWindow.Show();
                                    this.Close();

                                }
                                if (UserSession.Role_Id == 1)
                                {
                                    var navigationWindow = new NavigationWindow();
                                    navigationWindow.Show();
                                    this.Close();

                                }
                                if (UserSession.Role_Id == 2)
                                {
                                    var navigationWindow = new NavigationWindow();
                                    navigationWindow.Show();
                                    this.Close();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Пользователь с такой ролью не найден");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Роль не выбрана");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль");
                    }
                }
                else
                {
                    MessageBox.Show("Введите данные");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для гостевого входа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var TovariWindow = new TovariWindow();
                TovariWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
    }
}
