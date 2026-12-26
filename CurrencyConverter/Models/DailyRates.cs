using System;
using System.Collections.Generic;
using System.Globalization;

namespace CurrencyConverter.Models
{
    public class DailyRates
    {
        public string Date { get; set; }
        public string Base { get; set; }

        // رمز العملة وسعرها مقابل الدولار
        public Dictionary<string, decimal> Rates { get; set; }

        public DateTime GetDate()
        {
            return DateTime.ParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // بترجع رسالة الخطأ، ولو الملف سليم بترجع نص فاضي
        public string Validate()
        {
            DateTime parsedDate;
            if (!DateTime.TryParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out parsedDate))
            {
                return "التاريخ غير موجود أو صيغته ليست yyyy-MM-dd";
            }

            if (Base != "USD")
            {
                return "العملة المرجعية يجب أن تكون USD";
            }

            if (Rates == null || Rates.Count == 0)
            {
                return "لا توجد أسعار في الملف";
            }

            if (!Rates.ContainsKey("USD") || Rates["USD"] != 1)
            {
                return "سعر الدولار USD يجب أن يكون موجوداً ويساوي 1";
            }

            foreach (KeyValuePair<string, decimal> item in Rates)
            {
                if (item.Value <= 0)
                {
                    return "سعر العملة " + item.Key + " يجب أن يكون أكبر من صفر";
                }
            }

            return "";
        }
    }
}
