using System;
using ZooTicketSystem.Models;

namespace ZooTicketSystem.Services
{
    public class PricingService : IPricingService
    {
        private const int ChildAgeLimit = 12;
        private const int StudentMinAge = 12;
        private const int StudentMaxAge = 18;
        private const decimal ChildDiscountMultiplier = 0.5m;
        private const decimal StudentDiscountMultiplier = 0.7m;
        private const int GroupDiscountMinTickets = 5;
        private const decimal GroupDiscountMultiplier = 0.8m;
        private const decimal WeekendSurchargeMultiplier = 1.15m;
        private const int PriceRoundingDecimals = 2;

        public decimal CalculateDiscountedPrice(decimal basePrice, Customer customer)
        {
            decimal price = basePrice;

            if (customer.Age < ChildAgeLimit)
            {
                price = price * ChildDiscountMultiplier;
            }
            else if (customer.Age >= StudentMinAge && customer.Age <= StudentMaxAge)
            {
                price = price * StudentDiscountMultiplier;
            }

            return price;
        }

        public decimal CalculateGroupDiscount(decimal totalPrice, int ticketCount)
        {
            // При покупке от GroupDiscountMinTickets билетов включительно применяется групповая скидка.
            if (ticketCount >= GroupDiscountMinTickets)
            {
                return totalPrice * GroupDiscountMultiplier;
            }

            return totalPrice;
        }

        public decimal ApplyWeekendSurcharge(decimal price, DateTime date)
        {
            // В субботу и воскресенье к цене применяется наценка выходного дня.
            if (date.DayOfWeek == System.DayOfWeek.Saturday || 
                date.DayOfWeek == System.DayOfWeek.Sunday)
            {
                return price * WeekendSurchargeMultiplier;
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

            // Итоговая сумма округляется до PriceRoundingDecimals знаков после запятой для точности денежных расчётов.
            return Math.Round(totalPrice, PriceRoundingDecimals);
        }
    }
}

