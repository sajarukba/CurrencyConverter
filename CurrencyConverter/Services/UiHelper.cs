using System.Windows.Forms;

namespace CurrencyConverter.Services
{
    // رسائل بالعربي من اليمين لليسار
    public static class UiHelper
    {
        private const MessageBoxOptions ArabicOptions =
            MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading;

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error,
                            MessageBoxDefaultButton.Button1, ArabicOptions);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1, ArabicOptions);
        }
    }
}
