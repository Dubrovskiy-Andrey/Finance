using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Services
{
    public interface IDepositCalculator
    {
        (double income, double total) Calculate(double sum, int months, double percent, bool capitalization);
    }
}
