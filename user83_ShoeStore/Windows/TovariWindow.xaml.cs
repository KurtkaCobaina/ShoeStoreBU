using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using user83_ShoeStore.Models;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
   
    public partial class TovariWindow : Window
    {
        ShoeStoreBUEntities context = ShoeStoreBUEntities.GetContext();
        public TovariWindow()
        {
            InitializeComponent();

            LoadData();
            try
            {
                FIOLabel.Content = UserSession.FIO;
                if (UserSession.Role_Id == 2 || UserSession.Role_Id == 1)
                {
                    TypeLabel.Visibility = Visibility.Visible;
                    TypeCombobox.Visibility = Visibility.Visible;
                    FiltersLabel.Visibility = Visibility.Visible;
                    SearchLabel.Visibility = Visibility.Visible;
                    SearchTextBoxt.Visibility = Visibility.Visible;
                    SupplierCombobox.Visibility = Visibility.Visible;
                    SuppliersLabel.Visibility = Visibility.Visible;
                    ManufacturerCombobox.Visibility = Visibility.Visible;
                    ManufacturerLabel.Visibility = Visibility.Visible;
                    CategoryLabel.Visibility = Visibility.Visible;
                    CathegoryCombobox.Visibility = Visibility.Visible;
                }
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
                TovariDataGrid.ItemsSource = context.Tovar.OrderBy(t => t.Artikul).ToList();
                TypeCombobox.ItemsSource = context.Tip.ToList();
                SupplierCombobox.ItemsSource = context.Postavchiki.ToList();
                ManufacturerCombobox.ItemsSource = context.Proizvoditel.ToList();
                CathegoryCombobox.ItemsSource = context.Kategoriya.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для поиска по тексту
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SearchTextBoxt_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(SearchTextBoxt.Text))
                {
                    var searchText = SearchTextBoxt.Text;
                    var user = context.Tovar.ToList();
                    var filteredTovari = user.Where(t => t.Opisanie_Tovara.ToLower().Contains(searchText.ToLower()));
                    TovariDataGrid.ItemsSource = filteredTovari.ToList();
                }
                else
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для фильтрации по типу
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TypeCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (TypeCombobox.SelectedItem != null)
                {
                    var selectedType = TypeCombobox.SelectedItem as Tip;
                    SupplierCombobox.SelectedItem = null;
                    ManufacturerCombobox.SelectedItem = null;
                    CathegoryCombobox.SelectedItem = null;
                    if (selectedType != null)
                    {
                        TovariDataGrid.ItemsSource = context.Tovar.Where(t => t.Id_Tip == selectedType.Id).ToList();
                    }

                }
                else
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для фильтрации по поставщику
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SupplierCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (SupplierCombobox.SelectedItem != null)
                {

                    var selectedSupplier = SupplierCombobox.SelectedItem as Postavchiki;

                    TypeCombobox.SelectedItem = null;
                    ManufacturerCombobox.SelectedItem = null;
                    CathegoryCombobox.SelectedItem = null;
                    if (selectedSupplier != null)
                    {
                        TovariDataGrid.ItemsSource = context.Tovar.Where(t => t.Id_Postavchika == selectedSupplier.Id).ToList();
                    }

                }
                else
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для фильтрации по производителю
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ManufacturerCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (ManufacturerCombobox.SelectedItem != null)
                {

                    var selectedManufactures = ManufacturerCombobox.SelectedItem as Proizvoditel;
                    TypeCombobox.SelectedItem = null;
                    SupplierCombobox.SelectedItem = null;
                    CathegoryCombobox.SelectedItem = null;

                    if (selectedManufactures != null)
                    {
                        TovariDataGrid.ItemsSource = context.Tovar.Where(t => t.Id_Proizvoditelya == selectedManufactures.Id).ToList();
                    }

                }
                else
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для фильтрации по категориям
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CathegoryCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (CathegoryCombobox.SelectedItem != null)
                {

                    var selectedCathegory = CathegoryCombobox.SelectedItem as Kategoriya;
                    TypeCombobox.SelectedItem = null;
                    SupplierCombobox.SelectedItem = null;
                    ManufacturerCombobox.SelectedItem = null;
                    if (selectedCathegory != null)
                    {
                        TovariDataGrid.ItemsSource = context.Tovar.Where(t => t.Id_Kategorii == selectedCathegory.Id).ToList();
                    }
                }
                else
                {
                    LoadData();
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
                if (UserSession.Role_Id == 1 || UserSession.Role_Id == 2)
                {
                    var navWindow = new NavigationWindow();
                    navWindow.Show();
                    this.Close();
                }
                if (UserSession.Role_Id == 3 || UserSession.Role_Id == null || UserSession.Id == -1)
                {
                    var loginWindow = new LoginWindow();
                    loginWindow.Show();
                    this.Close();
                    UserSession.Id = -1;
                    UserSession.Role_Id = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для перехода на страницу добавление товара
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addTovariWindow = new AddTovariWindow();
                addTovariWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для перехода на страницу изменения товара
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var item = (Tovar)TovariDataGrid.SelectedItem;
                if (item != null)
                {
                    var editTovarWindow = new EditTovariWindow(item);
                    editTovarWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Выберите товар для изменения");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для удаление товара
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var item = (Tovar)TovariDataGrid.SelectedItem;
                if (item != null)
                {
                    context.Tovar.Remove(item);
                    context.SaveChanges();
                    MessageBox.Show($"Товар под артикулом {item.Artikul} удален");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Выберите товар для удаления");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// Обработчик события для перехода на страницу изменения товара
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataGrid_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UserSession.Role_Id == 1)
                {
                    var item = (Tovar)TovariDataGrid.SelectedItem;
                    if (item != null)
                    {
                        var editTovarWindow = new EditTovariWindow(item);
                        editTovarWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Выберите товар для изменения");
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
    }
}
