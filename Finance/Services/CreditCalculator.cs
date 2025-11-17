using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Services
{
    public class CreditCalculator : ICreditCalculator
    {
        public (double payment, double total, double overpay) Calculate(double sum, int months, double percent)
        {
            if (sum <= 0) throw new ArgumentException("Сумма должна быть больше нуля.");
            if (months <= 0) throw new ArgumentException("Срок должен быть больше нуля.");
            if (percent <= 0) throw new ArgumentException("Ставка должна быть больше нуля.");

            double overpay = sum * (percent / 100);
            double total = sum + overpay;
            double payment = total / months;

            return (payment, total, overpay);
        }
    }
}
