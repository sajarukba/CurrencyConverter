using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : Form
    {
        private const int ExpandedMenuWidth = 210;
        private const int CollapsedMenuWidth = 60;

        private readonly Color menuColor = Color.FromArgb(30, 58, 95);
        private readonly Color activeColor = Color.FromArgb(46, 109, 164);

        private BasePage currentPage;
        private bool menuExpanded = true;

        // Program بيستخدمها عشان يعرف اذا يرجع لشاشة الدخول
        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            OpenPage(new HomePage(), btnHome);
        }

        // بنعرض الصفحة جوا panelContent بدل ما نفتح نافذة جديدة
        private void OpenPage(BasePage page, Button menuButton)
        {
            if (currentPage != null)
            {
                panelContent.Controls.Remove(currentPage);
                currentPage.Dispose();
            }

            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            panelContent.Controls.Add(page);
            currentPage = page;
            page.Show();

            HighlightButton(menuButton);
        }

        private void HighlightButton(Button selected)
        {
            foreach (Control control in panelMenu.Controls)
            {
                control.BackColor = menuColor;
            }
            selected.BackColor = activeColor;
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            menuExpanded = !menuExpanded;

            if (menuExpanded)
            {
                panelMenu.Width = ExpandedMenuWidth;
            }
            else
            {
                panelMenu.Width = CollapsedMenuWidth;
            }

            // النص الكامل محفوظ في Tag، ولما نصغر القائمة بنعرض اول حرف بس
            foreach (Control control in panelMenu.Controls)
            {
                Button button = (Button)control;
                string fullText = button.Tag.ToString();

                if (menuExpanded)
                {
                    button.Text = fullText;
                    button.TextAlign = ContentAlignment.MiddleLeft;
                }
                else
                {
                    button.Text = fullText.Substring(0, 1);
                    button.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenPage(new HomePage(), btnHome);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            OpenPage(new RatesPage(), btnRates);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            OpenPage(new ConverterPage(), btnConvert);
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesPage page = new FavoritesPage();
            page.PairChosen += FavoritesPage_PairChosen;
            OpenPage(page, btnFavorites);
        }

        private void FavoritesPage_PairChosen(string fromCode, string toCode)
        {
            // BeginInvoke عشان نستنى حدث الجدول يخلص قبل ما نسكر صفحة المفضلة
            BeginInvoke(new Action<string, string>(OpenConverterWithPair), fromCode, toCode);
        }

        private void OpenConverterWithPair(string fromCode, string toCode)
        {
            ConverterPage page = new ConverterPage();
            page.SetPair(fromCode, toCode);
            OpenPage(page, btnConvert);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenPage(new HistoryPage(), btnHistory);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // المفضلة بتنمسح مع تسجيل الخروج
            AppSession.Favorites.Clear();
            LoggedOut = true;
            Close();
        }
    }
}
