using System;
using System.Collections.Generic;
using ZooTicketSystem.Models;

namespace ZooTicketSystem.Services
{
    public class ValidationService
    {
        private const int MaxTicketsPerPurchase = 10;

        public void ValidatePurchaseRequest(Customer customer, List<Ticket> tickets, DateTime purchaseDate)
        {
            if (customer == null)
            {
                throw new ArgumentException("Информация о покупателе отсутствует");
            }

            if (tickets == null || tickets.Count == 0)
            {
                throw new ArgumentException("Список билетов пуст");
            }

            // За одну транзакцию разрешено приобрести не более MaxTicketsPerPurchase билетов.
            if (tickets.Count > MaxTicketsPerPurchase)
            {
                throw new ArgumentException($"Превышено максимальное количество билетов ({MaxTicketsPerPurchase}) за одну покупку");
            }

            foreach (Ticket ticket in tickets)
            {
                if (ticket.ValidDate < purchaseDate)
                {
                    throw new ArgumentException("Дата действия билета не может быть раньше даты покупки");
                }

                if (ticket.BasePrice <= 0)
                {
                    throw new ArgumentException("Цена билета должна быть положительной");
                }
            }
        }

        public TicketType ParseTicketType(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Тип билета не указан");
            }

            string normalized = input.Trim().ToLower();

            if (normalized == "adult" || normalized == "взрослый")
            {
                return TicketType.Adult;
            }

            if (normalized == "child" || normalized == "детский")
            {
                return TicketType.Child;
            }

            if (normalized == "student" || normalized == "студенческий")
            {
                return TicketType.Student;
            }

            if (normalized == "family" || normalized == "семейный")
            {
                return TicketType.Family;
            }

            throw new ArgumentException("Неизвестный тип билета: " + input);
        }
    }
}

