using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Services
{
    public interface ICreditCalculator
    {
        (double payment, double total, double overpay) Calculate(double sum, int months, double percent);
    }
}
