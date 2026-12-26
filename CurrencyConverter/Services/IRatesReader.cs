using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    // الواجهة بتحدد شو بدنا (قراءة ملف اسعار) مش كيف
    public interface IRatesReader
    {
        DailyRates ReadFile(string filePath);
    }
}
