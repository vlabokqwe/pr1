using Microsoft.Win32;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class Бухгалтер : Window
    {
        public Бухгалтер()
        {
            InitializeComponent();
            cbРаботник.ItemsSource = Персонал.работники;
            if (Персонал.работники.Count > 0)
            {
                cbРаботник.SelectedIndex = 0;
            }
            ОбновитьТаблицу();
        }

        private void cbРаботник_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Работник р = cbРаботник.SelectedItem as Работник;
            if (р != null)
            {
                txtСтавка.Text = р.СтавкаЧас.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                txtСтавка.Text = Персонал.ставкаПоУмолчанию.ToString(CultureInfo.InvariantCulture);
            }
        }

        private void ОбновитьТаблицу()
        {
            dgНачисления.ItemsSource = null;
            dgНачисления.ItemsSource = Персонал.начисления;
            double итог = Персонал.начисления.Sum(x => x.Сумма);
            lblИтого.Text = "Итого за месяц: " + Math.Round(итог, 2) + " руб.";
        }

        private bool РазобратьЧисло(string текст, out double значение)
        {
            string s = (текст ?? "").Trim().Replace(",", ".");
            return double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out значение);
        }

        private void Начислить_Click(object sender, RoutedEventArgs e)
        {
            Работник р = cbРаботник.SelectedItem as Работник;
            if (р == null)
            {
                MessageBox.Show("Выберите работника", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double ставка;
            double часы;
            if (!РазобратьЧисло(txtСтавка.Text, out ставка) || ставка <= 0)
            {
                MessageBox.Show("Укажите корректную ставку", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!РазобратьЧисло(txtЧасы.Text, out часы) || часы <= 0)
            {
                MessageBox.Show("Укажите корректное количество часов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double сумма = Персонал.РассчитатьЗп(ставка, часы);
            Персонал.начисления.Add(new Начисление
            {
                Фио = р.Фио,
                Ставка = ставка,
                Часы = часы,
                Сумма = сумма,
                Дата = DateTime.Today.ToString("dd.MM.yyyy")
            });

            txtЧасы.Text = "";
            ОбновитьТаблицу();
        }

        private void Экспорт_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Текстовые файлы (*.txt)|*.txt";
            dlg.FileName = Персонал.файлЭкспорта;
            if (dlg.ShowDialog() == true)
            {
                var строки = Персонал.начисления.Select(x =>
                    x.Дата + " | " + x.Фио + " | ставка: " + x.Ставка + " | часов: " + x.Часы + " | сумма: " + x.Сумма + " руб."
                ).ToList();
                double итог = Math.Round(Персонал.начисления.Sum(x => x.Сумма), 2);
                строки.Add("Итого за месяц: " + итог + " руб.");
                File.WriteAllLines(dlg.FileName, строки);
                MessageBox.Show("Файл сохранён", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
