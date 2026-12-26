using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesPage : BasePage
    {
        // الشاشة الرئيسية بتسمع للحدث هاد وبتفتح شاشة التحويل
        public event Action<string, string> PairChosen;

        public FavoritesPage()
        {
            InitializeComponent();
            SetupGrid(dgvFavorites);
        }

        public override void LoadPageData()
        {
            ShowFavorites();
        }

        private void ShowFavorites()
        {
            List<Tuple<string, string>> pairs = AppSession.Favorites.GetAll();
            dgvFavorites.DataSource = pairs;

            if (pairs.Count == 0)
            {
                lblHint.Text = "لا توجد أزواج مفضلة بعد، أضفها من شاشة تحويل العملات";
            }
            else
            {
                lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            }
        }

        private Tuple<string, string> GetSelectedPair()
        {
            if (dgvFavorites.CurrentRow == null)
            {
                return null;
            }
            return (Tuple<string, string>)dgvFavorites.CurrentRow.DataBoundItem;
        }

        private void UsePair(Tuple<string, string> pair)
        {
            if (PairChosen != null)
            {
                PairChosen(pair.Item1, pair.Item2);
            }
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair == null)
            {
                UiHelper.ShowError("اختر زوجاً من الجدول أولاً");
                return;
            }
            UsePair(pair);
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex = -1 يعني ضغط على عنوان العمود
            if (e.RowIndex < 0)
            {
                return;
            }

            Tuple<string, string> pair = (Tuple<string, string>)dgvFavorites.Rows[e.RowIndex].DataBoundItem;
            UsePair(pair);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair == null)
            {
                UiHelper.ShowError("اختر زوجاً من الجدول أولاً");
                return;
            }

            AppSession.Favorites.Remove(pair.Item1, pair.Item2);
            ShowFavorites();
        }
    }
}
