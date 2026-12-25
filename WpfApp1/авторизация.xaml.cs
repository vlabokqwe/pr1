using System.Windows;

namespace WpfApp1
{
    public partial class авторизация : Window
    {
        public авторизация()
        {
            InitializeComponent();
        }

        private void Войти_Click(object sender, RoutedEventArgs e)
        {
            string логин = txtЛогин.Text.Trim();
            string пароль = txtПароль.Password;

            Аккаунт а = Пользователи.Войти(логин, пароль);
            if (а == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Window окно = null;
            if (а.Роль == "админ")
            {
                окно = new админ();
            }
            else if (а.Роль == "бухгалтер")
            {
                окно = new Бухгалтер();
            }
            else if (а.Роль == "кредит")
            {
                окно = new оформление();
            }

            if (окно != null)
            {
                окно.Show();
                Close();
            }
        }
    }
}
