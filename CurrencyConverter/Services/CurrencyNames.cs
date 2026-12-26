using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    public static class CurrencyNames
    {
        private static readonly Dictionary<string, string> names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        // لو العملة مش موجودة بنرجع الرمز نفسه
        public static string GetName(string code)
        {
            if (names.ContainsKey(code))
            {
                return names[code];
            }
            return code;
        }
    }
}
