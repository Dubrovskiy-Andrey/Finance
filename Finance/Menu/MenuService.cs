using Finance.Services;
using Finance.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Menu
{
    public class MenuService
    {
        private readonly ICreditCalculator _creditCalculator;
        private readonly ICurrencyConverter _currencyConverter;
        private readonly IDepositCalculator _depositCalculator;
        private readonly InputReader _input;

        public MenuService(
            ICreditCalculator creditCalculator,
            ICurrencyConverter currencyConverter,
            IDepositCalculator depositCalculator,
            InputReader input)
        {
            _creditCalculator = creditCalculator;
            _currencyConverter = currencyConverter;
            _depositCalculator = depositCalculator;
            _input = input;
        }

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("=== ФИНАНСОВЫЙ КАЛЬКУЛЯТОР ===");
                Console.WriteLine("1. Расчет кредита");
                Console.WriteLine("2. Конвертер валют");
                Console.WriteLine("3. Калькулятор вкладов");
                Console.WriteLine("4. Выход");

                string choice = _input.ReadString("Выберите опцию: ");

                switch (choice)
                {
                    case "1":
                        RunCreditCalculator();
                        break;

                    case "2":
                        RunCurrencyConverter();
                        break;

                    case "3":
                        RunDepositCalculator();
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Некорректный ввод.\n");
                        break;
                }
            }
        }

        private void RunCreditCalculator()
        {
            try
            {
                double sum = _input.ReadPositiveDouble("Введите сумму кредита: ", 1000, 10_000_000);
                int months = _input.ReadPositiveInt("Введите срок кредита (мес): ", 1, 360);
                double percent = _input.ReadPositiveDouble("Введите ставку (%): ", 0.1, 100);

                var result = _creditCalculator.Calculate(sum, months, percent);

                Console.WriteLine($"\nЕжемесячный платеж: {result.payment:F2}");
                Console.WriteLine($"Общая сумма выплат: {result.total:F2}");
                Console.WriteLine($"Переплата: {result.overpay:F2}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка расчёта: {ex.Message}\n");
            }
        }

        private void RunCurrencyConverter()
        {
            string from = "";
            string to = "";

            while (true)
            {
                from = _input.ReadString("Исходная валюта (RUB/USD/EUR): ").ToUpper();
                if (from == "RUB" || from == "USD" || from == "EUR") break;
                Console.WriteLine("Ошибка! Допустимые валюты: RUB, USD, EUR.\n");
            }

            while (true)
            {
                to = _input.ReadString("Целевая валюта (RUB/USD/EUR): ").ToUpper();
                if (to == "RUB" || to == "USD" || to == "EUR") break;
                Console.WriteLine("Ошибка! Допустимые валюты: RUB, USD, EUR.\n");
            }

            double amount = _input.ReadPositiveDouble("Сумма: ", 0.01, 1_000_000_000);

            try
            {
                double result = _currencyConverter.Convert(from, to, amount);
                Console.WriteLine($"\nРезультат: {result:F2} {to}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка конвертации: {ex.Message}\n");
            }
        }

        private void RunDepositCalculator()
        {
            try
            {
                double sum = _input.ReadPositiveDouble("Сумма вклада: ", 1000, 100_000_000);
                int months = _input.ReadPositiveInt("Срок (мес): ", 1, 360);
                double percent = _input.ReadPositiveDouble("Процентная ставка: ", 0.1, 100);

                string type = _input.ReadString("1 — без капитализации, 2 — с капитализацией: ");
                bool cap = type == "2";

                var result = _depositCalculator.Calculate(sum, months, percent, cap);

                Console.WriteLine($"\nДоход: {result.income:F2}");
                Console.WriteLine($"Итоговая сумма: {result.total:F2}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка расчёта вклада: {ex.Message}\n");
            }
        }
    }
}
