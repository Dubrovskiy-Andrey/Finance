using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Services
{
    public class DepositCalculator : IDepositCalculator
    {
        public (double income, double total) Calculate(double sum, int months, double percent, bool capitalization)
        {
            if (sum <= 0) throw new ArgumentException("Сумма должна быть больше нуля.");
            if (months <= 0) throw new ArgumentException("Срок должен быть больше нуля.");
            if (percent <= 0) throw new ArgumentException("Ставка должна быть больше нуля.");

            if (capitalization)
            {
                double total = sum * Math.Pow(1 + percent / 100 / 12, months);
                double income = total - sum;
                return (income, total);
            }
            else
            {
                double income = sum * percent * months / 12 / 100;
                double total = sum + income;
                return (income, total);
            }
        }
    }
}
