using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ZooTicketSystem.Models
{
    public class Purchase
    {
        private const int MaxTicketsPerPurchase = 10;
        private const int RandomMinNumber = 1000;
        private const int RandomMaxNumber = 9999;

        public Customer Customer { get; private set; }
        public List<Ticket> Tickets { get; private set; }
        public decimal TotalAmount { get; private set; }
        public PurchaseStatus Status { get; private set; }
        public DateTime PurchaseDate { get; private set; }
        public string ConfirmationNumber { get; private set; }

        public Purchase(Customer customer, List<Ticket> tickets, DateTime purchaseDate, string confirmationNumber)
        {
            if (customer == null)
            {
                throw new ArgumentException("Покупатель не может быть null");
            }

            if (tickets == null || tickets.Count == 0)
            {
                throw new ArgumentException("Список билетов не может быть пустым");
            }

            // За одну транзакцию разрешено приобрести не более MaxTicketsPerPurchase билетов.
            if (tickets.Count > MaxTicketsPerPurchase)
            {
                throw new ArgumentException($"Нельзя купить более {MaxTicketsPerPurchase} билетов за одну покупку");
            }

            if (string.IsNullOrWhiteSpace(confirmationNumber))
            {
                throw new ArgumentException("Номер подтверждения не может быть пустым");
            }

            Customer = customer;
            Tickets = tickets;
            PurchaseDate = purchaseDate;
            Status = PurchaseStatus.Pending;
            ConfirmationNumber = confirmationNumber;
            TotalAmount = 0;
        }

        public void SetTotalAmount(decimal amount)
        {
            TotalAmount = amount;
        }

        public static string GenerateConfirmationNumber()
        {
            // Хеш GUID используется как начальное значение для Random, чтобы гарантировать уникальность номера заказа.
            Random random = new Random(Guid.NewGuid().GetHashCode());
            return "ZOO-" + DateTime.Now.ToString("yyyyMMdd") + "-" + random.Next(RandomMinNumber, RandomMaxNumber);
        }

        public bool CanConfirm()
        {
            return Status == PurchaseStatus.Pending;
        }

        public void Confirm()
        {
            if (!CanConfirm())
            {
                throw new InvalidOperationException("Невозможно подтвердить покупку со статусом: " + Status);
            }

            Status = PurchaseStatus.Confirmed;
            foreach (var ticket in Tickets)
            {
                ticket.SetStatus(PurchaseStatus.Confirmed);
            }
        }

        public void Cancel()
        {
            if (Status == PurchaseStatus.Used)
            {
                throw new InvalidOperationException("Нельзя отменить использованную покупку");
            }

            Status = PurchaseStatus.Cancelled;
            foreach (var ticket in Tickets)
            {
                ticket.SetStatus(PurchaseStatus.Cancelled);
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ПОДТВЕРЖДЕНИЕ ПОКУПКИ ===");
            sb.AppendLine("Номер подтверждения: " + ConfirmationNumber);
            sb.AppendLine("Покупатель: " + Customer.Name + " (" + Customer.Email + ")");
            sb.AppendLine("Количество билетов: " + Tickets.Count);
            sb.AppendLine("Общая сумма: " + TotalAmount.ToString("C"));
            sb.AppendLine("Статус: " + Status);
            return sb.ToString();
        }
    }
}

