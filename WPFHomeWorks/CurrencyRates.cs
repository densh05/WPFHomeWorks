using System;
using System.Collections.Generic;
using System.Text;

namespace WPFHomeWorks
{
    static class CurrencyRates
    {
        private static decimal usdRate;
        private static decimal eurRate;
        private static decimal dkkRate;
        private static DateTime date;

        public static event EventHandler RatesUpdated;

        public static List<Currency> GetCurrentRates()
        {
            return new List<Currency>()
            {
                new Currency {Code = "USD", Name = "US Dollar", Rate = usdRate, Date = date},
                new Currency {Code = "EUR", Name = "Euro", Rate = eurRate, Date = date},
                new Currency {Code = "DKK", Name = "Pound", Rate = dkkRate, Date = date}
            };
        }

        public static void SetRates(decimal usdRate, decimal eurRate, decimal dkkRate)
        {
            CurrencyRates.usdRate = usdRate;
            CurrencyRates.eurRate = eurRate;
            CurrencyRates.dkkRate = dkkRate;
            date = DateTime.Now;

            var args = new EventRateArgs
            {
                UsdRate = usdRate,
                EurRate = eurRate,
                DkkRate = dkkRate,
            };

            RatesUpdated?.Invoke(null, args);
        }
    }
}
