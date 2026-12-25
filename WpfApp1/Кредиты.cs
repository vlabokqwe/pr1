using System.Collections.Generic;

namespace WpfApp1
{
    public class Заявка
    {
        public string ТипКредита { get; set; }
        public string Фио { get; set; }
        public string Паспорт { get; set; }
        public string Работа { get; set; }
        public string Срок { get; set; }
        public double Сумма { get; set; }
        public string МодельАвто { get; set; }
        public string Страховка { get; set; }
        public double СтавкаПроцент { get; set; }
    }

    public static class Кредиты
    {
        public static string[] типыКредитов = new string[] { "Потребкредит", "Кредитная карта", "Автокредит" };
        public static string[] страховки = new string[] { "КАСКО", "ОСАГО" };
        public static double годовойПроцент = 18.0;
        public static double максСумма = 15000000;

        public static List<Заявка> заявки = new List<Заявка>
        {
            new Заявка { ТипКредита = "Потребкредит", Фио = "Васильев Андрей Петрович", Паспорт = "4510 123456", Работа = "ООО Вектор, инженер", Срок = "24", Сумма = 350000, МодельАвто = "-", Страховка = "-", СтавкаПроцент = 18.0 },
            new Заявка { ТипКредита = "Автокредит", Фио = "Новикова Мария Денисовна", Паспорт = "4512 654321", Работа = "АО Горизонт, аналитик", Срок = "48", Сумма = 1800000, МодельАвто = "Lada Vesta", Страховка = "КАСКО", СтавкаПроцент = 18.0 }
        };
    }
}
