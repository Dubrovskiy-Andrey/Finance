using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Services
{
    public class CurrencyConverter : ICurrencyConverter
    {
        private const double UsdToRub = 90.0;
        private const double EurToRub = 98.5;

        private static readonly HashSet<string> SupportedCurrencies = new HashSet<string>
        {
            "RUB", "USD", "EUR"
        };

        public double Convert(string from, string to, double amount)
        {
            if (string.IsNullOrWhiteSpace(from))
                throw new InvalidOperationException("Не указана исходная валюта.");
            if (string.IsNullOrWhiteSpace(to))
                throw new InvalidOperationException("Не указана целевая валюта.");

            from = from.Trim().ToUpper();
            to = to.Trim().ToUpper();

            ValidateCurrency(from, "исходной");
            ValidateCurrency(to, "целевой");

            double inRub = 0;

            switch (from)
            {
                case "RUB":
                    inRub = amount;
                    break;
                case "USD":
                    inRub = amount * UsdToRub;
                    break;
                case "EUR":
                    inRub = amount * EurToRub;
                    break;
                default:
                    throw new InvalidOperationException("Неизвестная валюта при переводе в рубли.");
            }

            double result = 0;
            switch (to)
            {
                case "RUB":
                    result = inRub;
                    break;
                case "USD":
                    result = inRub / UsdToRub;
                    break;
                case "EUR":
                    result = inRub / EurToRub;
                    break;
                default:
                    throw new InvalidOperationException("Неизвестная валюта при переводе из рублей.");
            }

            return result;
        }

        private void ValidateCurrency(string currency, string role)
        {
            if (!SupportedCurrencies.Contains(currency))
            {
                throw new InvalidOperationException(
                    $"Ошибка: введено некорректное обозначение {role} валюты: {currency}. Допустимые валюты: RUB, USD, EUR."
                );
            }
        }
    }
}
