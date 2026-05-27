using System;
using System.Linq;
using System.Windows;
using user83_ShoeStore.Models;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
   
    public partial class EditTovariWindow : Window
    {
        ShoeStoreBUEntities context = ShoeStoreBUEntities.GetContext();
        private readonly Tovar _currentTovar = new Tovar();
        public EditTovariWindow(Tovar selectedTovar)
        {
            InitializeComponent();
            LoadData();
            try
            {
                FIOLabel.Content = UserSession.FIO;
                _currentTovar = selectedTovar;
                DataContext = _currentTovar;

                TypeLabel.Content = $"Тип: {_currentTovar.Tip.Nazvanie_Tipa}";
                SuppliersLabel.Content = $"Поставщик: {_currentTovar.Postavchiki.Nazvanie_Postavchika}";
                ManufacturerLabel.Content = $"Производителя: {_currentTovar.Proizvoditel.Nazvanie_Proizvoditelya}";
                CategoryLabel.Content = $"Категория: {_currentTovar.Kategoriya.Kategoriya1}";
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
        /// Обработчик события для перехода назад
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BackButton_Click(object sender, RoutedEventArgs e)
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
        /// Обработчик события для изменения товара
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(UOMTextBox.Text) && !string.IsNullOrEmpty(PriceTextBox.Text)
                    && !string.IsNullOrEmpty(SkidkaTextBox.Text) && !string.IsNullOrEmpty(QuantityTextBox.Text) && !string.IsNullOrEmpty(DescriptionTextBox.Text)
                    && !string.IsNullOrEmpty(FotoTextBox.Text))
                {
                    var selectedType = TypeCombobox.SelectedItem as Tip;
                    var selectedSupplier = SupplierCombobox.SelectedItem as Postavchiki;
                    var selectedManufactures = ManufacturerCombobox.SelectedItem as Proizvoditel;
                    var selectedCathegory = CathegoryCombobox.SelectedItem as Kategoriya;
                    if (selectedType != null && selectedSupplier != null && selectedManufactures != null && selectedCathegory != null)
                    {
                        int cena = int.Parse(PriceTextBox.Text);
                        int skidka = int.Parse(SkidkaTextBox.Text);
                        int quantity = int.Parse(QuantityTextBox.Text);
                        _currentTovar.Id_Tip = selectedType.Id;
                        _currentTovar.Edenica_Izmereniya = UOMTextBox.Text;
                        _currentTovar.Cena = cena;
                        _currentTovar.Id_Postavchika = selectedSupplier.Id;
                        _currentTovar.Id_Proizvoditelya = selectedManufactures.Id;
                        _currentTovar.Id_Kategorii = selectedCathegory.Id;
                        _currentTovar.Deistvuyuchaya_Skidka = skidka;
                        _currentTovar.Kolichestvo_na_Skalde = quantity;
                        _currentTovar.Opisanie_Tovara = DescriptionTextBox.Text;
                        _currentTovar.Foto = FotoTextBox.Text;
                        context.SaveChanges();
                        MessageBox.Show("Товар успешно добавился");
                        var tovariWindow = new TovariWindow();
                        tovariWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Нужно выбрать тип, категорию, поставщика и производителя");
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
                context = ShoeStoreBUEntities.GetContext();

            }
        }
    }
}
