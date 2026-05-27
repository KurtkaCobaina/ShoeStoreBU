using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using user83_ShoeStore.Models;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
    
    public partial class AddZakaziWindow : Window
    {
        ShoeStoreBUEntities context = ShoeStoreBUEntities.GetContext();
        public AddZakaziWindow()
        {
            InitializeComponent();
            LoadData();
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
        /// Метод для загрузки данных
        /// </summary>
        private void LoadData()
        {
            try
            {
                var user = context.Polzovateli.ToList();
                var filteredUsers = context.Polzovateli.Include(u => u.Roli).Where(u => u.Roli.Any(r => r.Id == 3)).ToList();
                PunktCombobox.ItemsSource = context.Punkti_Vidachi.ToList();
                ClientCombobox.ItemsSource = filteredUsers;
                StatusCombobox.ItemsSource = context.Status_Zakaza.ToList();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для перехода назад
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BackButton_Click(object sender, RoutedEventArgs e)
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
        /// Обработчик события для добавления заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(OrderDateDatePicker.Text)
                    && !string.IsNullOrEmpty(SentDateDatePicker.Text)
                    && !string.IsNullOrEmpty(ReciveCodeTextBox.Text))
                {

                    var selectedUser = ClientCombobox.SelectedItem as Polzovateli;
                    var selectedPunkt = PunktCombobox.SelectedItem as Punkti_Vidachi;
                    var selectedStatus = StatusCombobox.SelectedItem as Status_Zakaza;
                    if (selectedUser != null && selectedPunkt != null && selectedStatus != null)
                    {
                        var reciveCode = int.Parse(ReciveCodeTextBox.Text);
                        if (reciveCode < 100)
                        {
                            var newOrder = new Zakaz
                            {
                                Data_Zakaza = OrderDateDatePicker.DisplayDate,
                                Data_Dostavki = SentDateDatePicker.DisplayDate,
                                Id_Punkt_Vidachi = selectedPunkt.Id,
                                Id_Client = selectedUser.Id,
                                Kod_Polucheniya = reciveCode,
                                Id_Status_Zakaza = selectedStatus.Id,
                            };
                            context.Zakaz.Add(newOrder);
                            context.SaveChanges();
                            MessageBox.Show("Новый заказ добавлен");
                            var zakaziWindow = new ZakaziWindow();
                            zakaziWindow.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Код получения должен быть минимум трехзначным");
                        }

                    }
                    else
                    {
                        MessageBox.Show("Выберите пункт выдачи, клиента и статус");
                    }

                }
                else
                {
                    MessageBox.Show("Все поля должны быть заполнены");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
