using Finance.Menu;
using Finance.Services;
using Finance.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var menu = new MenuService(
                new CreditCalculator(),
                new CurrencyConverter(),
                new DepositCalculator(),
                new InputReader()
            );

            menu.Start();
        }
    }
}
