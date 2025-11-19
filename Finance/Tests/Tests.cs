using Finance.Menu;
using Finance.Services;
using Finance.Utils;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Finance
{
    public class Tests
    {
        public class CreditCalculatorTests
        {
            [Fact]
            public void Credit_ShouldReturnCorrectValues()
            {
                var calc = new CreditCalculator();

                var result = calc.Calculate(100000, 10, 10);

                Assert.Equal(110000, result.total, 2);
                Assert.Equal(10000, result.overpay, 2);
                Assert.Equal(11000, result.payment, 2);
            }

            [Theory]
            [InlineData(0, 10, 10)]
            [InlineData(100000, 0, 10)]
            [InlineData(100000, 10, 0)]
            public void Credit_ShouldThrow_WhenInvalid(double sum, int months, double percent)
            {
                var calc = new CreditCalculator();

                Assert.Throws<ArgumentException>(() =>
                    calc.Calculate(sum, months, percent));
            }
        }

        public class CurrencyConverterTests
        {
            private readonly CurrencyConverter converter = new CurrencyConverter();

            [Theory]
            [InlineData("USD", "RUB", 2, 180)]
            [InlineData("EUR", "RUB", 1, 98.5)]
            [InlineData("RUB", "USD", 270, 3)]
            [InlineData("RUB", "EUR", 98.5, 1)]
            public void Convert_ShouldReturnCorrectValues(string from, string to, double amount, double expected)
            {
                double result = converter.Convert(from, to, amount);

                Assert.Equal(expected, result, 2);
            }

            [Fact]
            public void Convert_ShouldThrow_WhenInvalidCurrency()
            {
                Assert.Throws<InvalidOperationException>(() =>
                    converter.Convert("JPY", "RUB", 10));
            }
        }

        public class DepositCalculatorTests
        {
            [Fact]
            public void Deposit_WithCapitalization_ShouldCalculateCorrectly()
            {
                var calc = new DepositCalculator();

                var result = calc.Calculate(100000, 12, 12, true);

                Assert.True(result.total > 111990);
                Assert.True(result.income > 11990);
            }
        }

        public class FinanceFacade
        {
            private readonly ICreditCalculator _credit;

            public FinanceFacade(ICreditCalculator credit)
            {
                _credit = credit;
            }

            public void RunCredit()
            {
                _credit.Calculate(100000, 12, 10);
            }
        }

        public class FinanceFacadeTests
        {
            [Fact]
            public void RunCredit_ShouldCall_CreditCalculator()
            {
                var mock = new Mock<ICreditCalculator>();

                var service = new FinanceFacade(mock.Object);

                service.RunCredit();

                mock.Verify(c => c.Calculate(100000, 12, 10), Times.Once);
            }
        }
    }
}
