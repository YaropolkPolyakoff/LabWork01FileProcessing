using System;
using System.Collections.Generic;
using ZooTicketSystem.Models;
using ZooTicketSystem.Services;

namespace ZooTicketSystem.Utils
{
    /// <summary>
    /// Координирует шаги бизнес-сценария бронирования билетов в зоопарк.
    /// Presentation Layer: управляет последовательностью шагов бронирования,
    /// напрямую использует ConsoleUI и обращается к бизнес-логике через интерфейсы.
    /// </summary>
    public class BookingOrchestrator
    {
        private readonly string _animalListArgument;
        private readonly IZooService _zooService;
        private readonly ConsoleUI _ui;
        private readonly IReportGenerator _reportGenerator;

        public BookingOrchestrator(
            string animalListArgument,
            IZooService zooService,
            ConsoleUI ui,
            IReportGenerator reportGenerator)
        {
            _animalListArgument = animalListArgument;
            _zooService = zooService ?? throw new ArgumentNullException(nameof(zooService));
            _ui = ui ?? throw new ArgumentNullException(nameof(ui));
            _reportGenerator = reportGenerator ?? throw new ArgumentNullException(nameof(reportGenerator));
        }

        /// <summary>
        /// Запускает полный сценарий бронирования билетов.
        /// </summary>
        public void Run()
        {
            SetupZoo(_zooService);
            Customer buyer = GetCustomerFromConsole();
            List<Ticket> orderedTickets = SelectTicketsInteractively(_zooService);

            if (orderedTickets.Count == 0)
            {
                _ui.DisplayNoTicketsSelected();
                return;
            }

            Purchase transaction = ExecuteTransaction(_zooService, buyer, orderedTickets);

            if (!ConfirmPayment(transaction))
            {
                _ui.DisplayPaymentCancelled();
                return;
            }

            _zooService.ConfirmPurchase(transaction);
            _ui.DisplayTransactionSuccess();
            OutputResults(_zooService, transaction);
        }

        private void SetupZoo(IZooService svc)
        {
            _ui.DisplayZooSetupHeader();
            List<Animal> animalList = FileHelper.LoadAnimalsByType(_animalListArgument);

            Zoo facility = svc.GetZoo();
            foreach (Animal animal in animalList)
            {
                facility.AddAnimal(animal);
            }

            _ui.DisplayAnimalsAdded(animalList.Count);

            if (animalList.Count > 0)
            {
                _ui.DisplayAnimalsInfo(svc.GetAnimalsInfo());
            }
        }

        private Customer GetCustomerFromConsole()
        {
            _ui.DisplayCustomerHeader();
            string name = _ui.ReadNonEmptyLine(
                "Введите ваше имя: ",
                "Имя не может быть пустым. Введите ваше имя: ");

            int age = _ui.ReadPositiveInteger(
                "Введите ваш возраст: ",
                "Введите корректный возраст (положительное число): ");

            string email = _ui.ReadEmail(
                "Введите ваш email: ",
                "Введите корректный email: ");

            string phone = _ui.ReadOptionalLine(
                "Введите ваш телефон (или нажмите Enter для пропуска): ");

            Customer person = new Customer(name, age, email, phone);
            string category = _ui.GetCustomerCategory(person);
            _ui.DisplayCustomerCategory(person, category);
            return person;
        }

        private List<Ticket> SelectTicketsInteractively(IZooService zooService)
        {
            _ui.DisplayStepHeader("Шаг 3: Формирование билетов");
            _ui.DisplayTicketOptions();

            List<Ticket> resultTickets = new List<Ticket>();

            while (true)
            {
                string input = _ui.ReadOptionalLine(
                    "\nВыберите тип билета (1-4) или 0 для завершения: ");

                if (input == "0")
                {
                    break;
                }

                if (_ui.TryReadTicketTypeChoice(input, out TicketType selectedType))
                {
                    Ticket ticket = zooService.CreateTicket(selectedType.Value);
                    resultTickets.Add(ticket);
                    _ui.DisplayTicketAdded(ticket.Type, ticket.BasePrice);
                }
                else
                {
                    _ui.DisplayInvalidTicketChoice();
                }
            }

            _ui.DisplayTicketsCount(resultTickets.Count);
            return resultTickets;
        }

        private Purchase ExecuteTransaction(IZooService svc, Customer buyer, List<Ticket> items)
        {
            _ui.DisplayTransactionHeader();
            Purchase order = svc.CreatePurchase(buyer, items, DateTime.Now);
            _ui.DisplayTransactionId(order.ConfirmationNumber);
            return order;
        }

        private bool ConfirmPayment(Purchase order)
        {
            _ui.DisplayOrderSummary(order);
            return _ui.ReadYesNoConfirmation("\nПодтвердите оплату (да/нет): ");
        }

        private void OutputResults(IZooService svc, Purchase order)
        {
            _ui.DisplayOutputHeader();
            string document = _reportGenerator.GeneratePurchaseConfirmation(order);
            _ui.DisplayDocument(document);

            if (_ui.ReadYesNoConfirmation("\nСохранить подтверждение в файл? (да/нет): "))
            {
                string filename = _ui.ReadOptionalLine(
                    "Введите имя файла (или нажмите Enter для 'purchase_confirmation.txt'): ");

                if (string.IsNullOrEmpty(filename))
                {
                    filename = "purchase_confirmation.txt";
                }

                try
                {
                    FileHelper.WriteOutputToFile(filename, document);
                    _ui.DisplayFileSaved(filename);
                }
                catch (Exception ex)
                {
                    _ui.DisplayFileSaveError(ex.Message);
                }
            }
        }
    }
}
