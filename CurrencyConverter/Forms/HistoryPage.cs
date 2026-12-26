using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class HistoryPage : BasePage
    {
        private readonly HistoryAnalyzer analyzer = new HistoryAnalyzer();

        public HistoryPage()
        {
            InitializeComponent();
            SetupChart();
        }

        private void SetupChart()
        {
            ChartArea area = chartHistory.ChartAreas[0];

            area.AxisX.Title = "التاريخ";
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(235, 238, 242);

            // ما بنبدأ من صفر عشان التغيير الصغير بالسعر يبين
            area.AxisY.Title = "عدد الوحدات لكل دولار";
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.0000";
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 238, 242);

            Series series = chartHistory.Series[0];
            series.Color = Color.FromArgb(35, 94, 150);
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 9;
            series.ToolTip = "#VALX{yyyy-MM-dd} : #VALY{0.0000}";
        }

        public override void LoadPageData()
        {
            List<DateTime> dates = AppSession.Archive.GetDates();
            if (dates.Count == 0)
            {
                lblStats.Text = "لا توجد أسعار متاحة، استورد ملفات الأسعار أولاً";
                btnShow.Enabled = false;
                return;
            }

            dtpFrom.Value = dates[0];
            dtpTo.Value = dates[dates.Count - 1];

            // الدولار هو الاساس فما الو داعي يكون بالقائمة
            foreach (string code in AppSession.Archive.GetAllCurrencyCodes())
            {
                if (code != "USD")
                {
                    cmbCurrency.Items.Add(code);
                }
            }

            int ilsIndex = cmbCurrency.Items.IndexOf("ILS");
            if (ilsIndex >= 0)
            {
                cmbCurrency.SelectedIndex = ilsIndex;
            }
            else if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedIndex = 0;
            }

            ShowChart();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowChart();
        }

        private void ShowChart()
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                UiHelper.ShowError("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو يساويه");
                return;
            }

            if (cmbCurrency.SelectedItem == null)
            {
                UiHelper.ShowError("اختر عملة أولاً");
                return;
            }

            string code = cmbCurrency.SelectedItem.ToString();
            List<RatePoint> points = analyzer.GetPoints(AppSession.Archive, code, fromDate, toDate);

            Series series = chartHistory.Series[0];
            series.Points.Clear();

            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات للعملة " + code + " في هذه الفترة";
                UiHelper.ShowInfo("لا توجد بيانات للعملة " + code + " في الفترة المختارة");
                return;
            }

            foreach (RatePoint point in points)
            {
                series.Points.AddXY(point.Date, point.Rate);
            }

            HistoryStats stats = analyzer.Calculate(points);
            lblStats.Text = "عدد الأيام: " + stats.DaysCount
                          + "   |   أدنى: " + stats.MinRate.ToString("0.0000")
                          + "   |   أعلى: " + stats.MaxRate.ToString("0.0000")
                          + "   |   المتوسط: " + stats.AverageRate.ToString("0.0000");
        }
    }
}
