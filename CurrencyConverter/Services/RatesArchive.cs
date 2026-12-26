using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class RatesArchive
    {
        // استخدمت SortedList عشان الايام تضل مرتبة حسب التاريخ لحالها
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();
        private readonly IRatesReader reader;

        public RatesArchive(IRatesReader reader)
        {
            this.reader = reader;
        }

        public int Count
        {
            get { return days.Count; }
        }

        public List<string> LoadFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                List<string> errors = new List<string>();
                errors.Add("مجلد البيانات غير موجود: " + folderPath);
                return errors;
            }

            return LoadFiles(Directory.GetFiles(folderPath, "*.json"));
        }

        // لو ملف فيه غلط بنسجل الخطأ ونكمل باقي الملفات
        public List<string> LoadFiles(string[] filePaths)
        {
            List<string> errors = new List<string>();

            foreach (string path in filePaths)
            {
                try
                {
                    DailyRates day = reader.ReadFile(path);
                    // لو التاريخ موجود من قبل بنستبدله بالجديد
                    days[day.GetDate()] = day;
                }
                catch (InvalidRatesFileException ex)
                {
                    errors.Add(ex.Message);
                }
            }

            return errors;
        }

        public List<DateTime> GetDates()
        {
            return new List<DateTime>(days.Keys);
        }

        public DailyRates GetDay(DateTime date)
        {
            if (days.ContainsKey(date.Date))
            {
                return days[date.Date];
            }
            return null;
        }

        // اخر عنصر هو الاحدث لانها مرتبة
        public DailyRates GetLatest()
        {
            if (days.Count == 0)
            {
                return null;
            }
            return days.Values[days.Count - 1];
        }

        public List<DailyRates> GetRange(DateTime fromDate, DateTime toDate)
        {
            List<DailyRates> result = new List<DailyRates>();

            foreach (KeyValuePair<DateTime, DailyRates> item in days)
            {
                if (item.Key >= fromDate.Date && item.Key <= toDate.Date)
                {
                    result.Add(item.Value);
                }
            }

            return result;
        }

        public List<string> GetAllCurrencyCodes()
        {
            List<string> codes = new List<string>();

            foreach (DailyRates day in days.Values)
            {
                foreach (string code in day.Rates.Keys)
                {
                    if (!codes.Contains(code))
                    {
                        codes.Add(code);
                    }
                }
            }

            return codes;
        }
    }
}
