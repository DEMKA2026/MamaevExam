using MamaevExam.Baza;
using System;
using System.Linq;
using System.Windows;

namespace MamaevExam.PagesAndWindows
{
    public partial class Edit : Window
    {
        private Entity _db = new Entity();
        private Tovar _item;

        public Edit(Tovar product)
        {
            InitializeComponent();

            _item = product;

            InitCombos();
            FillForm();
        }

        private void InitCombos()
        {
            cbCategory.ItemsSource = _db.TovarCategory.ToList();
            cbCategory.DisplayMemberPath = "TovarCategoryName";
            cbCategory.SelectedValuePath = "IDTovarCategory";

            cbManufacturer.ItemsSource = _db.Proizvoditeli.ToList();
            cbManufacturer.DisplayMemberPath = "NameProizvoditelia";
            cbManufacturer.SelectedValuePath = "IDProizvoditelia";

            cbSupplier.ItemsSource = _db.Postavshik.ToList();
            cbSupplier.DisplayMemberPath = "PostavshikName";
            cbSupplier.SelectedValuePath = "IDPostavshik";

            cbUnit.ItemsSource = _db.EdIzmer.ToList();
            cbUnit.DisplayMemberPath = "Edzm";
            cbUnit.SelectedValuePath = "IDEdIzm";
        }

        private void FillForm()
        {
            tbId.Text = _item.IDTovar.ToString();
            tbName.Text = _item.TovarName;
            tbArticle.Text = _item.Article;
            tbDescription.Text = _item.Description;
            tbCost.Text = _item.Cost.ToString();
            tbStock.Text = _item.KolvoNaSklade.ToString();
            tbDiscount.Text = _item.Discount.ToString();

            cbCategory.SelectedValue = _item.IDTovarCategory;
            cbManufacturer.SelectedValue = _item.IDProizvoditelia;
            cbSupplier.SelectedValue = _item.IDPostavshik;
            cbUnit.SelectedValue = _item.IDEdIzm;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            try
            {
                ApplyData();
                _db.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool IsValid()
        {
            decimal price;
            int stock;
            int discount;

            if (!decimal.TryParse(tbCost.Text, out price) ||
                !int.TryParse(tbStock.Text, out stock) ||
                !int.TryParse(tbDiscount.Text, out discount))
            {
                MessageBox.Show("Некорректные числовые значения");
                return false;
            }

            if (price < 0 || stock < 0 || discount < 0)
            {
                MessageBox.Show("Значения не могут быть отрицательными");
                return false;
            }

            if (cbCategory.SelectedValue == null ||
                cbManufacturer.SelectedValue == null ||
                cbSupplier.SelectedValue == null ||
                cbUnit.SelectedValue == null)
            {
                MessageBox.Show("Заполните все выпадающие списки");
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbArticle.Text) || tbArticle.Text.Length != 6)
            {
                MessageBox.Show("Артикул должен состоять из 6 символов");
                return false;
            }

            return true;
        }

        private void ApplyData()
        {
            if (_item.IDTovar == 0)
            {
                int newId = _db.Tovar.Any()
                    ? _db.Tovar.Max(x => x.IDTovar) + 1
                    : 1;

                _item.IDTovar = newId;
                _db.Tovar.Add(_item);
            }

            _item.TovarName = tbName.Text;
            _item.Description = tbDescription.Text;
            _item.Article = tbArticle.Text;

            _item.Cost = decimal.Parse(tbCost.Text);
            _item.KolvoNaSklade = int.Parse(tbStock.Text);
            _item.Discount = int.Parse(tbDiscount.Text);

            _item.IDTovarCategory = (int)cbCategory.SelectedValue;
            _item.IDProizvoditelia = (int)cbManufacturer.SelectedValue;
            _item.IDPostavshik = (int)cbSupplier.SelectedValue;
            _item.IDEdIzm = (int)cbUnit.SelectedValue;
        }
    }
}