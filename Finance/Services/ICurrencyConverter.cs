using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Services
{
    public interface ICurrencyConverter
    {
        double Convert(string from, string to, double amount);
    }
}
