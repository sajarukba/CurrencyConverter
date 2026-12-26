using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    public class FavoritesManager
    {
        // Item1 = من ، Item2 = الى
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        public int Count
        {
            get { return pairs.Count; }
        }

        // لو الزوج موجود من قبل بترجع false وما بنضيفه
        public bool Add(string fromCode, string toCode)
        {
            Tuple<string, string> pair = Tuple.Create(fromCode, toCode);

            if (pairs.Contains(pair))
            {
                return false;
            }

            pairs.Add(pair);
            return true;
        }

        public void Remove(string fromCode, string toCode)
        {
            pairs.Remove(Tuple.Create(fromCode, toCode));
        }

        // بنرجع نسخة عشان محدش يعدل على القائمة الاصلية من برا
        public List<Tuple<string, string>> GetAll()
        {
            return new List<Tuple<string, string>>(pairs);
        }

        public void Clear()
        {
            pairs.Clear();
        }
    }
}
