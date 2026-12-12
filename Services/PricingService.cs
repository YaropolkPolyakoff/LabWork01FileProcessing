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

        // Дети до 12 лет получают скидку 50% от базовой цены билета.
        // Посетители от 12 до 18 лет включительно получают скидку 30%.
        public decimal CalculateDiscountedPrice(decimal basePrice, Customer customer)
        {
            if (customer.Age < ChildAgeLimit)
            {
                return basePrice * ChildDiscountMultiplier;
            }

            if (customer.Age >= StudentMinAge && customer.Age <= StudentMaxAge)
            {
                return basePrice * StudentDiscountMultiplier;
            }

            return basePrice;
        }

        // При покупке от 5 билетов включительно применяется групповая скидка 20%.
        public decimal CalculateGroupDiscount(decimal totalPrice, int ticketCount)
        {
            if (ticketCount >= GroupDiscountMinTickets)
            {
                return totalPrice * GroupDiscountMultiplier;
            }

            return totalPrice;
        }

        // В субботу и воскресенье к цене применяется наценка 15%.
        public decimal ApplyWeekendSurcharge(decimal price, DateTime date)
        {
            if (date.DayOfWeek == System.DayOfWeek.Saturday ||
                date.DayOfWeek == System.DayOfWeek.Sunday)
            {
                return price * WeekendSurchargeMultiplier;
            }

            return price;
        }

        private decimal CalculateTicketPrice(Ticket ticket, Customer customer)
        {
            // Сначала применяется возрастная скидка, затем поверх неё — наценка выходного дня.
            return ApplyWeekendSurcharge(CalculateDiscountedPrice(ticket.BasePrice, customer), ticket.ValidDate);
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
            return Math.Round(totalPrice, PriceRoundingDecimals);
        }
    }
}

