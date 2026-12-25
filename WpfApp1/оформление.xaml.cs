using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class оформление : Window
    {
        public оформление()
        {
            InitializeComponent();
            cbТип.ItemsSource = Кредиты.типыКредитов;
            cbСтраховка.ItemsSource = Кредиты.страховки;
            if (Кредиты.типыКредитов.Length > 0)
            {
                cbТип.SelectedIndex = 0;
            }
            if (Кредиты.страховки.Length > 0)
            {
                cbСтраховка.SelectedIndex = 0;
            }
            lblСтавка.Text = "Ставка: " + Кредиты.годовойПроцент + "% годовых";
            ОбновитьТаблицу();
        }

        private void ОбновитьТаблицу()
        {
            dgЗаявки.ItemsSource = null;
            dgЗаявки.ItemsSource = Кредиты.заявки;
        }

        private void cbТип_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string тип = cbТип.SelectedItem as string;
            if (тип == "Автокредит")
            {
                pnlАвто.Visibility = Visibility.Visible;
                pnlОбычнаяСумма.Visibility = Visibility.Collapsed;
            }
            else
            {
                pnlАвто.Visibility = Visibility.Collapsed;
                pnlОбычнаяСумма.Visibility = Visibility.Visible;
            }
        }

        private bool РазобратьЧисло(string текст, out double значение)
        {
            string s = (текст ?? "").Trim().Replace(",", ".");
            return double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out значение);
        }

        private void Оформить_Click(object sender, RoutedEventArgs e)
        {
            string тип = cbТип.SelectedItem as string;
            string фио = txtФио.Text.Trim();
            string паспорт = txtПаспорт.Text.Trim();
            string работа = txtРабота.Text.Trim();
            string срок = txtСрок.Text.Trim();

            if (string.IsNullOrEmpty(тип) || string.IsNullOrEmpty(фио) || string.IsNullOrEmpty(паспорт) ||
                string.IsNullOrEmpty(работа) || string.IsNullOrEmpty(срок))
            {
                MessageBox.Show("Заполните все обязательные поля", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double сумма;
            string авто = "-";
            string страховка = "-";

            if (тип == "Автокредит")
            {
                авто = txtМодель.Text.Trim();
                страховка = cbСтраховка.SelectedItem as string;
                if (string.IsNullOrEmpty(авто) || string.IsNullOrEmpty(страховка))
                {
                    MessageBox.Show("Заполните модель автомобиля и страховку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!РазобратьЧисло(txtСтоимость.Text, out сумма) || сумма <= 0)
                {
                    MessageBox.Show("Укажите корректную стоимость автомобиля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                if (!РазобратьЧисло(txtСумма.Text, out сумма) || сумма <= 0)
                {
                    MessageBox.Show("Укажите корректную сумму кредита", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (сумма > Кредиты.максСумма)
            {
                MessageBox.Show("Сумма превышает лимит " + Кредиты.максСумма + " руб.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Кредиты.заявки.Add(new Заявка
            {
                ТипКредита = тип,
                Фио = фио,
                Паспорт = паспорт,
                Работа = работа,
                Срок = срок,
                Сумма = сумма,
                МодельАвто = авто,
                Страховка = страховка,
                СтавкаПроцент = Кредиты.годовойПроцент
            });

            txtФио.Text = "";
            txtПаспорт.Text = "";
            txtРабота.Text = "";
            txtСрок.Text = "";
            txtСумма.Text = "";
            txtМодель.Text = "";
            txtСтоимость.Text = "";
            ОбновитьТаблицу();
            MessageBox.Show("Заявка оформлена", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
