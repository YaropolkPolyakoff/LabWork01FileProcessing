using System;

namespace ZooTicketSystem.Models
{
    public class Customer
    {
        private const int MinAge = 0;
        private const int MaxAge = 120;
        private const int ChildMaxAge = 12;
        private const int StudentMaxAge = 18;

        public string Name { get; private set; }
        public int Age { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }

        public Customer(string name, int age, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя покупателя не может быть пустым");
            }

            if (age < MinAge)
            {
                throw new ArgumentException("Возраст не может быть отрицательным");
            }

            if (age > MaxAge)
            {
                throw new ArgumentException($"Возраст не может превышать {MaxAge} лет");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email не может быть пустым");
            }

            Name = name;
            Age = age;
            Email = email;
            // При отсутствии телефона подставляется текст-заглушка вместо null.
            Phone = phone ?? "Не указан";
        }

        public string GetAgeCategory()
        {
            // Дети до ChildMaxAge лет получают детскую льготу.
            if (Age < ChildMaxAge)
            {
                return "Ребенок";
            }

            // Посетители от ChildMaxAge до StudentMaxAge лет включительно считаются студентами.
            if (Age <= StudentMaxAge)
            {
                return "Студент";
            }

            return "Взрослый";
        }
    }
}

