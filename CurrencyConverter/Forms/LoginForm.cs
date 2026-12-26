using System;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            if (userName == "" || password == "")
            {
                UiHelper.ShowError("الرجاء إدخال اسم المستخدم وكلمة المرور");
                return;
            }

            if (AppSession.CheckLogin(userName, password))
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                UiHelper.ShowError("اسم المستخدم أو كلمة المرور غير صحيحة");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
