using System;

namespace ZooTicketSystem.Models
{
    public class Ticket
    {
        public TicketType Type { get; private set; }
        public decimal BasePrice { get; private set; }
        public DateTime PurchaseDate { get; private set; }
        public DateTime ValidDate { get; private set; }
        public PurchaseStatus Status { get; private set; }

        public Ticket(TicketType type, decimal basePrice, DateTime purchaseDate, DateTime validDate)
        {
            if (basePrice <= 0)
            {
                throw new ArgumentException("Цена билета должна быть положительной");
            }

            if (validDate < purchaseDate)
            {
                throw new ArgumentException("Дата действия билета не может быть раньше даты покупки");
            }

            Type = type;
            BasePrice = basePrice;
            PurchaseDate = purchaseDate;
            ValidDate = validDate;
            Status = PurchaseStatus.Pending;
        }

        // Статус изменяется только через Purchase.Confirm() или Purchase.Cancel().
        internal void SetStatus(PurchaseStatus status)
        {
            Status = status;
        }

        public static decimal GetBasePriceByType(TicketType type)
        {
            decimal price;

            // Базовые тарифы: взрослый — 500 руб., детский — 250 руб., студенческий — 350 руб., семейный — 1500 руб.
            if (type == TicketType.Adult)
            {
                price = 500m;
            }
            else if (type == TicketType.Child)
            {
                price = 250m;
            }
            else if (type == TicketType.Student)
            {
                price = 350m;
            }
            else if (type == TicketType.Family)
            {
                price = 1500m;
            }
            else
            {
                throw new ArgumentException("Неизвестный тип билета");
            }

            return price;
        }

        public string GetStatusText()
        {
            if (Status == PurchaseStatus.Pending)
            {
                return "Ожидает подтверждения";
            }
            else if (Status == PurchaseStatus.Confirmed)
            {
                return "Подтверждена";
            }
            else if (Status == PurchaseStatus.Cancelled)
            {
                return "Отменена";
            }
            else if (Status == PurchaseStatus.Used)
            {
                return "Использована";
            }

            return "Неизвестно";
        }

        public override string ToString()
        {
            return "Билет: " + Type + "\n" +
                   "  Базовая цена: " + BasePrice.ToString("C") + "\n" +
                   "  Дата покупки: " + PurchaseDate.ToString("dd.MM.yyyy") + "\n" +
                   "  Действителен: " + ValidDate.ToString("dd.MM.yyyy") + "\n" +
                   "  Статус: " + GetStatusText();
        }
    }
}

