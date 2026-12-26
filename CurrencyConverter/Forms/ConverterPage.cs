using System;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class ConverterPage : BasePage
    {
        private readonly RateCalculator calculator = new RateCalculator();
        private DailyRates latestDay;

        // القيم الافتراضية، وبتتغير لو فتحنا الصفحة من المفضلة
        private string startFrom = "USD";
        private string startTo = "ILS";

        public ConverterPage()
        {
            InitializeComponent();
        }

        public void SetPair(string fromCode, string toCode)
        {
            startFrom = fromCode;
            startTo = toCode;
        }

        public override void LoadPageData()
        {
            // التحويل دايما على احدث يوم
            latestDay = AppSession.Archive.GetLatest();

            if (latestDay == null)
            {
                lblLatestDate.Text = "لا توجد أسعار متاحة، استورد ملفات الأسعار أولاً";
                btnConvertNow.Enabled = false;
                btnSwap.Enabled = false;
                btnAddFavorite.Enabled = false;
                return;
            }

            lblLatestDate.Text = "أحدث تاريخ للأسعار: " + latestDay.Date;

            foreach (string code in latestDay.Rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            SelectCurrency(cmbFrom, startFrom);
            SelectCurrency(cmbTo, startTo);
            UpdateResult(false);
        }

        private void SelectCurrency(ComboBox combo, string code)
        {
            int index = combo.Items.IndexOf(code);
            if (index >= 0)
            {
                combo.SelectedIndex = index;
            }
            else
            {
                combo.SelectedIndex = 0;
            }
        }

        // showErrors بتكون true بس لما يضغط زر تحويل، عشان ما تطلع رسائل وهو بكتب
        private void UpdateResult(bool showErrors)
        {
            if (latestDay == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                return;
            }

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            decimal rate = calculator.GetRate(latestDay, fromCode, toCode);
            lblRate.Text = "1 " + fromCode + " = " + rate.ToString("0.000000") + " " + toCode;

            string amountText = txtAmount.Text.Trim();
            decimal amount;

            if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                txtResult.Text = "";
                if (showErrors)
                {
                    UiHelper.ShowError("الرجاء إدخال مبلغ رقمي صحيح، مثل 100 أو 25.5");
                }
                return;
            }

            if (amount < 0)
            {
                txtResult.Text = "";
                if (showErrors)
                {
                    UiHelper.ShowError("المبلغ لا يمكن أن يكون سالباً");
                }
                return;
            }

            try
            {
                decimal result = calculator.Convert(amount, latestDay, fromCode, toCode);
                txtResult.Text = result.ToString("0.0000") + " " + toCode;
            }
            catch (OverflowException)
            {
                txtResult.Text = "";
                if (showErrors)
                {
                    UiHelper.ShowError("المبلغ كبير جداً");
                }
            }
        }

        private void btnConvertNow_Click(object sender, EventArgs e)
        {
            UpdateResult(true);
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            UpdateResult(false);
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateResult(false);
        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateResult(false);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object oldFrom = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = oldFrom;
            UpdateResult(false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                return;
            }

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            if (fromCode == toCode)
            {
                UiHelper.ShowError("اختر عملتين مختلفتين لإضافتهما للمفضلة");
                return;
            }

            if (AppSession.Favorites.Add(fromCode, toCode))
            {
                UiHelper.ShowInfo("تمت إضافة الزوج من " + fromCode + " إلى " + toCode + " للمفضلة");
            }
            else
            {
                UiHelper.ShowInfo("هذا الزوج موجود في المفضلة مسبقاً");
            }
        }
    }
}
