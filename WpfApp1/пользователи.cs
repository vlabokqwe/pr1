using System;
using System.Collections.Generic;

namespace WpfApp1
{
    public class Аккаунт
    {
        public string Логин { get; set; }
        public string Пароль { get; set; }
        public string Роль { get; set; }
    }

    public static class Пользователи
    {
        public static bool учитыватьРегистр = false;

        public static List<Аккаунт> список = new List<Аккаунт>
        {
            new Аккаунт { Логин = "admin", Пароль = "12345", Роль = "админ" },
            new Аккаунт { Логин = "Buh", Пароль = "123", Роль = "бухгалтер" },
            new Аккаунт { Логин = "cred", Пароль = "123456", Роль = "кредит" }
        };

        public static Аккаунт Войти(string логин, string пароль)
        {
            StringComparison режим = учитыватьРегистр ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            foreach (Аккаунт а in список)
            {
                if (string.Equals(а.Логин, логин, режим) && а.Пароль == пароль)
                {
                    return а;
                }
            }
            return null;
        }
    }
}
