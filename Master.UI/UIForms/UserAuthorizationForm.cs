using Master.UI.Localization;
using Master.UI.Model;
using System;
using System.Windows.Forms;

namespace Master.UI.UIForms
{
    public partial class UserAuthorizationForm : Form
    {
        public UserInfo LoggedInUser { get; private set; }
        public UserAuthorizationForm()
        {
            InitializeComponent();

            #region Dual Language implementation
            // Apply current language
            LanguageManager.SetLanguage(UIGlobalVariable.CurrentLanguage);
            // Apply translations to controls
            LocalizationEngine.ApplyControls(this.Controls);
            #endregion

            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UserInfo user = UIHelper.Authurorize(txtUser.Text, txtPassword.Text);

            if (user != null)
            {
                LoggedInUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                //MessageBox.Show("Invalid Username or Password.");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("InvalidUsernameOrPassword"),
                    Localization.LocalizationProvider.GetString("Login"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
