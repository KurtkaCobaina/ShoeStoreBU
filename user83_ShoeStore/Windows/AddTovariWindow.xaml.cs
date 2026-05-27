using System;
using System.Linq;
using System.Windows;
using user83_ShoeStore.Models;
using user83_ShoeStore.Units;

namespace user83_ShoeStore.Windows
{
   
    public partial class AddTovariWindow : Window
    {
        ShoeStoreBUEntities context = ShoeStoreBUEntities.GetContext();
        public AddTovariWindow()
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
            var tovariWindow = new TovariWindow();
            tovariWindow.Show();
            this.Close();
        }
        /// <summary>
        /// Обработчик события для добавления товара
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(ArticleTextBox.Text) && !string.IsNullOrEmpty(UOMTextBox.Text) && !string.IsNullOrEmpty(PriceTextBox.Text)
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
                        var newTovar = new Tovar
                        {
                            Artikul = ArticleTextBox.Text,
                            Id_Tip = selectedType.Id,
                            Edenica_Izmereniya = UOMTextBox.Text,
                            Cena = cena,
                            Id_Postavchika = selectedSupplier.Id,
                            Id_Proizvoditelya = selectedManufactures.Id,
                            Id_Kategorii = selectedCathegory.Id,
                            Deistvuyuchaya_Skidka = skidka,
                            Kolichestvo_na_Skalde = quantity,
                            Opisanie_Tovara = DescriptionTextBox.Text,
                            Foto = FotoTextBox.Text,
                        };
                        context.Tovar.Add(newTovar);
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
