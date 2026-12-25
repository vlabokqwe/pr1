using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class админ : Window
    {
        public админ()
        {
            InitializeComponent();
            ОбновитьТаблицы("");
        }

        private void ОбновитьТаблицы(string поиск)
        {
            string q = поиск.Trim().ToLower();

            if (string.IsNullOrEmpty(q))
            {
                dgРаботники.ItemsSource = null;
                dgРаботники.ItemsSource = Персонал.работники;
                dgФилиалы.ItemsSource = null;
                dgФилиалы.ItemsSource = Персонал.филиалы;
                return;
            }

            dgРаботники.ItemsSource = Персонал.работники
                .Where(r => r.Фио.ToLower().Contains(q))
                .ToList();

            dgФилиалы.ItemsSource = Персонал.филиалы
                .Where(f => f.Город.ToLower().Contains(q) || f.Директор.ToLower().Contains(q))
                .ToList();
        }

        private void txtПоиск_TextChanged(object sender, TextChangedEventArgs e)
        {
            ОбновитьТаблицы(txtПоиск.Text);
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
