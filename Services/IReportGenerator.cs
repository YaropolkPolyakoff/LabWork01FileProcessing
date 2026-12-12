using ZooTicketSystem.Models;

namespace ZooTicketSystem.Services
{
    public interface IReportGenerator
    {
        string GeneratePurchaseConfirmation(Purchase purchase);
    }
}
