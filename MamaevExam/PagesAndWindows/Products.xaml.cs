using MamaevExam.Baza;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace MamaevExam.PagesAndWindows
{
    public partial class Products : Window
    {
        private Entity _db = new Entity();
        private ObservableCollection<ProductView> _data = new ObservableCollection<ProductView>();
        private ICollectionView _collection;

        private User _currentUser;
        private Edit _editWindow;

        private string _search = "";
        private string _discountMode = "Все";

        private bool _guest;
        private bool _client;
        private bool _admin;
        private bool _manager;

        public Products(User user)
        {
            InitializeComponent();

            _currentUser = user;

            InitRole();
            FillUserPanel();
            ApplyRights();

            _collection = CollectionViewSource.GetDefaultView(_data);
            _collection.Filter = FilterItems;

            dgProducts.ItemsSource = _collection;

            cbDiscount.SelectedIndex = 0;

            LoadProducts();
        }

        private void InitRole()
        {
            _guest = _currentUser == null;

            if (_currentUser != null && _currentUser.Role != null)
            {
                string role = _currentUser.Role.RoleName;

                _client = role == "Авторизированный клиент";
                _admin = role == "Администратор";
                _manager = role == "Менеджер";
            }
        }

        private void FillUserPanel()
        {
            if (_currentUser == null)
            {
                tbUser.Text = "Гость";
                tbRole.Text = "Неавторизован";
                return;
            }

            tbUser.Text = _currentUser.Familia + " " + _currentUser.Imya + " " + _currentUser.Otchestvo;
            tbRole.Text = _currentUser.Role.RoleName;
        }

        private void ApplyRights()
        {
            bool canFilter = _admin || _manager;

            tbSearch.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;
            cbSort.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;
            cbDiscount.Visibility = canFilter ? Visibility.Visible : Visibility.Collapsed;

            btnAdd.Visibility = _admin ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = _admin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadProducts()
        {
            _data.Clear();

            foreach (var p in _db.Tovar.ToList())
            {
                int discount = p.Discount ?? 0;
                int stock = p.KolvoNaSklade ?? 0;
                decimal cost = p.Cost;

                decimal final = cost - (cost * discount / 100);

                Brush brush = Brushes.Transparent;

                if (stock <= 0)
                    brush = Brushes.LightGray;
                else if (discount > 15)
                    brush = (Brush)new BrushConverter().ConvertFrom("#008080");

                _data.Add(new ProductView
                {
                    Id = p.IDTovar,
                    TovarName = p.TovarName,
                    Description = p.Description,
                    CategoryName = p.TovarCategory != null ? p.TovarCategory.TovarCategoryName : "",
                    Manufacturer = p.Proizvoditeli != null ? p.Proizvoditeli.NameProizvoditelia : "",
                    Supplier = p.Postavshik != null ? p.Postavshik.PostavshikName : "",
                    Cost = cost,
                    FinalPrice = final,
                    Discount = discount,
                    Unit = p.EdIzmer != null ? p.EdIzmer.Edzm : "",
                    Stock = stock,
                    RowBrush = brush
                });
            }

            _collection.Refresh();
        }

        private bool FilterItems(object obj)
        {
            ProductView p = obj as ProductView;

            if (p == null)
                return false;

            bool searchOk = string.IsNullOrWhiteSpace(_search) ||
                            (p.TovarName != null && p.TovarName.ToLower().Contains(_search)) ||
                            (p.Description != null && p.Description.ToLower().Contains(_search)) ||
                            (p.Manufacturer != null && p.Manufacturer.ToLower().Contains(_search)) ||
                            (p.Supplier != null && p.Supplier.ToLower().Contains(_search));

            bool discountOk = true;

            if (_discountMode == "0-11.99")
                discountOk = p.Discount < 12;
            else if (_discountMode == "12-18.99")
                discountOk = p.Discount >= 12 && p.Discount < 19;
            else if (_discountMode == "19+")
                discountOk = p.Discount >= 19;

            return searchOk && discountOk;
        }

        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _search = tbSearch.Text.Trim().ToLower();
            _collection.Refresh();
        }

        private void cbDiscount_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem item = cbDiscount.SelectedItem as ComboBoxItem;

            _discountMode = item != null && item.Content != null
                ? item.Content.ToString()
                : "Все";

            _collection.Refresh();
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_collection == null)
                return;

            _collection.SortDescriptions.Clear();

            int index = cbSort.SelectedIndex;

            if (index == 0)
                _collection.SortDescriptions.Add(new SortDescription("Cost", ListSortDirection.Ascending));
            else if (index == 1)
                _collection.SortDescriptions.Add(new SortDescription("Cost", ListSortDirection.Descending));
            else if (index == 2)
                _collection.SortDescriptions.Add(new SortDescription("Stock", ListSortDirection.Ascending));
            else if (index == 3)
                _collection.SortDescriptions.Add(new SortDescription("Stock", ListSortDirection.Descending));
            else if (index == 4)
                _collection.SortDescriptions.Add(new SortDescription("TovarName", ListSortDirection.Ascending));
            else if (index == 5)
                _collection.SortDescriptions.Add(new SortDescription("TovarName", ListSortDirection.Descending));
        }

        private void dgProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ProductView selected = dgProducts.SelectedItem as ProductView;

            if (selected == null)
                return;

            if (!_admin)
            {
                MessageBox.Show("Только администратор может редактировать");
                return;
            }

            var entity = _db.Tovar.FirstOrDefault(x => x.IDTovar == selected.Id);

            if (entity == null)
                return;

            _editWindow = new Edit(entity);

            if (_editWindow.ShowDialog() == true)
            {
                _db.SaveChanges();
                LoadProducts();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Tovar t = new Tovar();
            Edit w = new Edit(t);

            if (w.ShowDialog() == true)
            {
                _db.SaveChanges();
                LoadProducts();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            ProductView selected = dgProducts.SelectedItem as ProductView;

            if (selected == null)
                return;

            var entity = _db.Tovar.FirstOrDefault(x => x.IDTovar == selected.Id);

            if (entity == null)
                return;

            if (_db.Zakaz.Any(x => x.IDTovar == entity.IDTovar))
            {
                MessageBox.Show("Нельзя удалить товар (есть заказы)");
                return;
            }

            if (MessageBox.Show("Удалить товар?", "Удаление", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            _db.Tovar.Remove(entity);
            _db.SaveChanges();

            LoadProducts();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        public class ProductView
        {
            public int Id { get; set; }
            public string CategoryName { get; set; }
            public string TovarName { get; set; }
            public string Description { get; set; }
            public string Manufacturer { get; set; }
            public string Supplier { get; set; }
            public decimal Cost { get; set; }
            public decimal FinalPrice { get; set; }
            public int Discount { get; set; }
            public string Unit { get; set; }
            public int Stock { get; set; }
            public string ImagePath { get; set; }
            public Brush RowBrush { get; set; }
        }
    }
}