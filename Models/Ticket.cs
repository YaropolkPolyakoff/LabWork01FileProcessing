using System;

namespace ZooTicketSystem.Models
{
    public class Ticket
    {
        public const decimal AdultBasePrice = 500m;
        public const decimal ChildBasePrice = 250m;
        public const decimal TeenagerBasePrice = 350m;
        public const decimal FamilyBasePrice = 1500m;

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
            // Базовые тарифы: взрослый — 500 руб., детский — 250 руб., студенческий — 350 руб., семейный — 1500 руб.
            switch (type)
            {
                case TicketType.Adult:
                    return AdultBasePrice;
                case TicketType.Child:
                    return ChildBasePrice;
                case TicketType.Student:
                    return TeenagerBasePrice;
                case TicketType.Family:
                    return FamilyBasePrice;
                default:
                    throw new ArgumentException("Неизвестный тип билета");
            }
        }

        public string GetStatusText()
        {
            switch (Status)
            {
                case PurchaseStatus.Pending:
                    return "Ожидает подтверждения";
                case PurchaseStatus.Confirmed:
                    return "Подтверждена";
                case PurchaseStatus.Cancelled:
                    return "Отменена";
                case PurchaseStatus.Used:
                    return "Использована";
                default:
                    return "Неизвестно";
            }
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

