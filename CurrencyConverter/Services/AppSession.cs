namespace CurrencyConverter.Services
{
    // بيانات مشتركة بين كل الشاشات
    public static class AppSession
    {
        private const string UserName = "Admin";
        private const string Password = "123";

        public static readonly RatesArchive Archive = new RatesArchive(new JsonRatesReader());
        public static readonly FavoritesManager Favorites = new FavoritesManager();

        public static bool CheckLogin(string userName, string password)
        {
            return userName == UserName && password == Password;
        }
    }
}
