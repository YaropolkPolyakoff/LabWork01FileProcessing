
using System;
using ZooTicketSystem.Services;
using ZooTicketSystem.Utils;

namespace ZooTicketSystem
{
    class Program
    {

        static void Main(string[] inputArguments)
        {
            // UTF-8 принудительно устанавливается для корректного отображения кириллицы в консоли.
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string animalListArgument = (inputArguments != null && inputArguments.Length > 0) ? inputArguments[0] : "";

            ConsoleUI consoleUI = new ConsoleUI();

            consoleUI.DisplayArgumentHint(animalListArgument);
            consoleUI.DisplayWelcomeBanner();

            IPricingService pricingService = new PricingService();
            ValidationService validationService = new ValidationService();
            IZooService zooService = new ZooService(pricingService, validationService);
            IReportGenerator reportGenerator = new ReportGenerator();

            BookingOrchestrator orchestrator = new BookingOrchestrator(animalListArgument, zooService, consoleUI, reportGenerator);

            try
            {
                orchestrator.Run();
                consoleUI.DisplayWorkCompleted();
            }
            catch (FileNotFoundException errorInfo)
            {
                consoleUI.DisplayFileError(errorInfo.Message);
            }
            catch (ArgumentException errorInfo)
            {
                consoleUI.DisplayValidationError(errorInfo.Message);
            }
            catch (InvalidOperationException errorInfo)
            {
                consoleUI.DisplayBusinessError(errorInfo.Message);
            }
            catch (Exception errorInfo)
            {
                consoleUI.DisplayCriticalError(errorInfo.GetType().Name, errorInfo.Message);
            }
            consoleUI.PauseBeforeExit();
        }
    }
}
