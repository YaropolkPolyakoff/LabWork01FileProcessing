using System;
using ZooTicketSystem.Models;

namespace ZooTicketSystem.Services
{
    public interface IPricingService
    {
        decimal CalculateTotalPrice(Purchase purchase);
    }
}
