using System.Linq;
using System.Windows;
using MamaevExam.Baza;
using MamaevExam.PagesAndWindows;

namespace MamaevExam
{
    public partial class MainWindow : Window
    {
        private Entity _db;

        public MainWindow()
        {
            InitializeComponent();
            _db = new Entity();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password;

            User user = GetUser(login, password);

            if (user == null)
            {
                ShowLoginError();
                return;
            }

            OpenProducts(user);
        }

        private User GetUser(string login, string password)
        {
            return _db.User.FirstOrDefault(x =>
                x.Login == login &&
                x.Password == password);
        }

        private void ShowLoginError()
        {
            MessageBox.Show(
                "Логин или пароль указаны неверно",
                "Ошибка авторизации",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        private void OpenProducts(User user)
        {
            Products window = new Products(user);
            window.Show();
            this.Close();
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            OpenProducts(null);
        }
    }
}