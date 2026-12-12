using System;
using System.Collections.Generic;
using ZooTicketSystem.Models;

namespace ZooTicketSystem.Services
{
    public interface IZooService
    {
        Zoo GetZoo();

        string GetAnimalsInfo();

        Purchase CreatePurchase(Customer customer, List<Ticket> tickets, DateTime purchaseDate);

        Ticket CreateTicket(TicketType type);

        void ConfirmPurchase(Purchase purchase);
    }
}
