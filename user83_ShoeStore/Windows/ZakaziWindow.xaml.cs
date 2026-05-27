using System;
using System.Linq;
using System.Windows;
using user83_ShoeStore.Models;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
    
    public partial class ZakaziWindow : Window
    {
        ShoeStoreBUEntities context = ShoeStoreBUEntities.GetContext();
        public ZakaziWindow()
        {
            InitializeComponent();
            LoadData();
            try
            {
                FIOLabel.Content = UserSession.FIO;
                if (UserSession.Role_Id == 1)
                {
                    AddButton.Visibility = Visibility.Visible;
                    EditButton.Visibility = Visibility.Visible;
                    DeleteButton.Visibility = Visibility.Visible;
                }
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
                ZakaziDataGrid.ItemsSource = context.Zakaz.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        /// <summary>
        /// Обработчик для перехода на страницу добавления заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addZakazWindow = new AddZakaziWindow();
                addZakazWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        /// <summary>
        /// Обработчик события для перехода на страницу изменеия заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var item = (Zakaz)ZakaziDataGrid.SelectedItem;
                if (item != null)
                {
                    var editZakazWindow = new EditZakaziWindow(item);
                    editZakazWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Выберите заказ для изменения");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        /// <summary>
        /// Обработчик события для перехода на страницу изменеия заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataGrid_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UserSession.Role_Id == 1)
                {
                    var item = (Zakaz)ZakaziDataGrid.SelectedItem;
                    if (item != null)
                    {
                        var editZakazWindow = new EditZakaziWindow(item);
                        editZakazWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Выберите заказ для изменения");
                    }
                }
                else
                {
                    MessageBox.Show("Доступ запрещен");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для удаления заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var item = (Zakaz)ZakaziDataGrid.SelectedItem;
                if (item != null)
                {
                    context.Zakaz.Remove(item);
                    context.SaveChanges();
                    MessageBox.Show($"Заказ с ид {item.Id} удален");
                }
                else
                {
                    MessageBox.Show("Выберите заказ для удаления");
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

                var navWindow = new NavigationWindow();
                navWindow.Show();
                this.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
