using System;
using System.IO;
using CurrencyConverter.Models;
using Newtonsoft.Json;

namespace CurrencyConverter.Services
{
    public class JsonRatesReader : IRatesReader
    {
        public DailyRates ReadFile(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            DailyRates day;

            try
            {
                string json = File.ReadAllText(filePath);
                day = JsonConvert.DeserializeObject<DailyRates>(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidRatesFileException(fileName + ": محتوى JSON غير صحيح", ex);
            }
            catch (Exception ex)
            {
                // اي مشكلة ثانية بالقراءة زي ملف مقفول او ما في صلاحية
                throw new InvalidRatesFileException(fileName + ": تعذرت قراءة الملف", ex);
            }

            if (day == null)
            {
                throw new InvalidRatesFileException(fileName + ": الملف فارغ");
            }

            string error = day.Validate();
            if (error != "")
            {
                throw new InvalidRatesFileException(fileName + ": " + error);
            }

            return day;
        }
    }
}
