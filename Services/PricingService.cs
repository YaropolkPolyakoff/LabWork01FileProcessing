using System;
using ZooTicketSystem.Models;

namespace ZooTicketSystem.Services
{
    public class PricingService : IPricingService
    {
        // Дети до 12 лет получают скидку 50% от базовой цены билета.
        // Посетители от 12 до 18 лет включительно получают скидку 30%.
        public decimal CalculateDiscountedPrice(decimal basePrice, Customer customer)
        {
            decimal price = basePrice;
            
            if (customer.Age < 12)
            {
                price = price * 0.5m;
            }
            else if (customer.Age >= 12 && customer.Age <= 18)
            {
                price = price * 0.7m;
            }
            
            return price;
        }

        // При покупке от 5 билетов включительно применяется групповая скидка 20%.
        public decimal CalculateGroupDiscount(decimal totalPrice, int ticketCount)
        {
            if (ticketCount >= 5)
            {
                return totalPrice * 0.8m;
            }
            return totalPrice;
        }

        // В субботу и воскресенье к цене применяется наценка 15%.
        public decimal ApplyWeekendSurcharge(decimal price, DateTime date)
        {
            if (date.DayOfWeek == System.DayOfWeek.Saturday || 
                date.DayOfWeek == System.DayOfWeek.Sunday)
            {
                return price * 1.15m;
            }
            return price;
        }

        private decimal CalculateTicketPrice(Ticket ticket, Customer customer)
        {
            decimal ticketPrice = ticket.BasePrice;
            
            // Сначала применяется возрастная скидка, затем поверх неё — наценка выходного дня.
            ticketPrice = CalculateDiscountedPrice(ticketPrice, customer);
            
            ticketPrice = ApplyWeekendSurcharge(ticketPrice, ticket.ValidDate);
            
            return ticketPrice;
        }

        private decimal CalculateSubtotal(Purchase purchase)
        {
            decimal subtotal = 0;
            
            foreach (var ticket in purchase.Tickets)
            {
                subtotal += CalculateTicketPrice(ticket, purchase.Customer);
            }
            
            return subtotal;
        }

        private void ValidateTotalPrice(decimal totalPrice)
        {
            if (totalPrice < 0)
            {
                throw new InvalidOperationException("Итоговая цена не может быть отрицательной");
            }
        }

        public decimal CalculateTotalPrice(Purchase purchase)
        {
            if (purchase == null)
            {
                throw new ArgumentException("Покупка не может быть null");
            }
            
            // Шаг 1: суммируются цены всех билетов с учётом возрастных скидок и наценки выходного дня.
            decimal subtotal = CalculateSubtotal(purchase);
            
            // Шаг 2: к итоговой сумме применяется групповая скидка при наличии условий.
            decimal totalPrice = CalculateGroupDiscount(subtotal, purchase.Tickets.Count);
            
            // Шаг 3: проверяется корректность итоговой суммы перед возвратом.
            ValidateTotalPrice(totalPrice);
            
            // Итоговая сумма округляется до 2 знаков после запятой для точности денежных расчётов.
            return Math.Round(totalPrice, 2);
        }
    }
}

