using System;

namespace ZooTicketSystem.Models
{
    public class Customer
    {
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

            if (age < 0)
            {
                throw new ArgumentException("Возраст не может быть отрицательным");
            }

            if (age > 120)
            {
                throw new ArgumentException("Возраст не может превышать 120 лет");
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
            // Дети до 12 лет получают детскую льготу.
            if (Age < 12)
                return "Ребенок";
            // Посетители от 12 до 18 лет включительно считаются студентами.
            if (Age <= 18)
                return "Студент";
            return "Взрослый";
        }
    }
}

