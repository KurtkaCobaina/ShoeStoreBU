using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using user83_ShoeStore.Models;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
    public partial class EditZakaziWindow : Window
    {
        ShoeStoreBUEntities context = ShoeStoreBUEntities.GetContext();
        private readonly Zakaz _currentOrder = new Zakaz();
        public EditZakaziWindow(Zakaz selectedOrder)
        {
            InitializeComponent();
            LoadData();
            try
            {
                _currentOrder = selectedOrder;
                DataContext = _currentOrder;
                FIOLabel.Content = UserSession.FIO;
                PunktLabel.Content = $"Пункт выдачи: {_currentOrder.Punkti_Vidachi.Adress}";
                ClientLabel.Content = $"Клиент: {_currentOrder.Polzovateli.FIO}";
                StatusLabel.Content = $"Статус: {_currentOrder.Status_Zakaza.Status}";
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
        /// Обработчик события для изменения заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(OrderDateTexBox.Text)
                    && !string.IsNullOrEmpty(SentDateTextBox.Text)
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


                            _currentOrder.Id_Punkt_Vidachi = selectedPunkt.Id;

                            _currentOrder.Kod_Polucheniya = reciveCode;
                            _currentOrder.Id_Status_Zakaza = selectedStatus.Id;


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
    }
}
