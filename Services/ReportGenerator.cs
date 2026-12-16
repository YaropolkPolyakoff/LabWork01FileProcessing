using System;
using System.Text;
using ZooTicketSystem.Models;

namespace ZooTicketSystem.Services
{
    public class ReportGenerator : IReportGenerator
    {
        public string GeneratePurchaseConfirmation(Purchase purchase)
        {
            if (purchase == null)
            {
                throw new ArgumentException("Покупка не может быть null");
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("╔════════════════════════════════════════════════════════════╗");
            sb.AppendLine("║          ПОДТВЕРЖДЕНИЕ ПОКУПКИ БИЛЕТОВ В ЗООПАРК          ║");
            sb.AppendLine("╚════════════════════════════════════════════════════════════╝");
            sb.AppendLine("");
            sb.AppendLine("Номер подтверждения: " + purchase.ConfirmationNumber);
            sb.AppendLine("Дата покупки: " + purchase.PurchaseDate.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine("Покупатель: " + purchase.Customer.Name);
            sb.AppendLine("Email: " + purchase.Customer.Email);
            sb.AppendLine("Количество билетов: " + purchase.Tickets.Count);
            sb.AppendLine("ОБЩАЯ СУММА: " + purchase.TotalAmount.ToString("C") + " руб.");
            sb.AppendLine("Статус: " + purchase.Status);
            return sb.ToString();
        }
    }
}
