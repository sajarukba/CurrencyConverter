using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class RatesPage : BasePage
    {
        public RatesPage()
        {
            InitializeComponent();
            SetupGrid(dgvRates);
        }

        public override void LoadPageData()
        {
            FillDates();
        }

        private void FillDates()
        {
            cmbDates.Items.Clear();

            foreach (DateTime date in AppSession.Archive.GetDates())
            {
                cmbDates.Items.Add(date);
            }

            if (cmbDates.Items.Count == 0)
            {
                dgvRates.DataSource = null;
                lblCount.Text = "لا توجد أسعار متاحة، استخدم زر استيراد JSON لإضافة ملفات";
                lblDataDate.Text = "";
                return;
            }

            // هاد السطر بيشغل SelectedIndexChanged فبيتحدث الجدول
            cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null)
            {
                return;
            }

            ShowRates((DateTime)cmbDates.SelectedItem);
        }

        private void ShowRates(DateTime date)
        {
            DailyRates day = AppSession.Archive.GetDay(date);
            if (day == null)
            {
                UiHelper.ShowError("لا توجد أسعار لهذا التاريخ");
                return;
            }

            List<RateRow> rows = new List<RateRow>();
            foreach (KeyValuePair<string, decimal> item in day.Rates)
            {
                rows.Add(new RateRow(item.Key, CurrencyNames.GetName(item.Key), item.Value));
            }

            dgvRates.DataSource = rows;
            lblCount.Text = "عدد العملات: " + rows.Count;
            lblDataDate.Text = "تاريخ البيانات: " + day.Date;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات الأسعار";
                dialog.Filter = "ملفات JSON (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                List<string> errors = AppSession.Archive.LoadFiles(dialog.FileNames);
                int successCount = dialog.FileNames.Length - errors.Count;

                FillDates();

                string message = "تم استيراد " + successCount + " من " + dialog.FileNames.Length + " ملف بنجاح";
                if (errors.Count > 0)
                {
                    message = message + "\n\nالملفات التي فشلت:\n" + string.Join("\n", errors);
                    UiHelper.ShowError(message);
                }
                else
                {
                    UiHelper.ShowInfo(message);
                }
            }
        }
    }
}
