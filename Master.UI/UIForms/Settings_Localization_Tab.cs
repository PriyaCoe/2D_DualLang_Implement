using Master.UI.Localization;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Master.UI
{
    public partial class Settings
    {
        /// <summary>
        /// Creates the Localization Editor Tab Panel
        /// Add this method to be called from InitializeComponent or Settings_Load
        /// </summary>
        public void CreateLocalizationEditorTab()
        {
            // This creates the localization editor tab in settings
            // The tab will contain a button to open the editor form
            
            // Find the tabControlSettings control
            var tabControl = this.Controls.Find("tabControlSettings", true);
            if (tabControl.Length == 0)
                return;

            TabControl tabCtrl = tabControl[0] as TabControl;
            if (tabCtrl == null)
                return;

            // Create new tab page
            TabPage localizationTabPage = new System.Windows.Forms.TabPage();
            localizationTabPage.Text = "Localization Editor";
            localizationTabPage.Name = "tabLocalizationEditor";

            // Create a panel for the tab
            Panel panelLocalization = new System.Windows.Forms.Panel();
            panelLocalization.Dock = System.Windows.Forms.DockStyle.Fill;
            panelLocalization.Padding = new System.Windows.Forms.Padding(10);

            //// Create info label
            //Label lblLocalizationInfo = new System.Windows.Forms.Label();
            //lblLocalizationInfo.Text = "Localization Editor - Manage Chinese and English Strings\n\n" +
            //                          "This tool allows you to edit all localization strings used in the application.\n" +
            //                          "Click the button below to open the editor.";
            //lblLocalizationInfo.AutoSize = false;
            //lblLocalizationInfo.Size = new System.Drawing.Size(400, 80);
            //lblLocalizationInfo.Location = new System.Drawing.Point(10, 10);
            //lblLocalizationInfo.BorderStyle = BorderStyle.FixedSingle;
            //lblLocalizationInfo.Padding = new System.Windows.Forms.Padding(5);

            //// Create button
            //Button btnOpenLocalizationEditor = new System.Windows.Forms.Button();
            //btnOpenLocalizationEditor.Text = "Open Localization Editor";
            //btnOpenLocalizationEditor.Size = new System.Drawing.Size(150, 40);
            //btnOpenLocalizationEditor.Location = new System.Drawing.Point(10, 100);
            //btnOpenLocalizationEditor.Click += BtnOpenLocalizationEditor_Click;




            // Create info label
            Label lblLocalizationInfo = new Label();
            lblLocalizationInfo.Text =
                "Localization Editor - Manage Language Strings\r\n\r\n" +
                "This allows you to edit all localization strings used in the application.\r\n" +
                "Click the button below to open the editor.";

            lblLocalizationInfo.Size = new Size(500, 120);
            lblLocalizationInfo.Location = new Point(0, 0);
            lblLocalizationInfo.BorderStyle = BorderStyle.FixedSingle;
            lblLocalizationInfo.Padding = new Padding(10);
            lblLocalizationInfo.TextAlign = ContentAlignment.MiddleCenter;
            lblLocalizationInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // Create button
            Button btnOpenLocalizationEditor = new Button();
            btnOpenLocalizationEditor.Text = "Open Localization Editor";
            btnOpenLocalizationEditor.Size = new Size(220, 45);
            btnOpenLocalizationEditor.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnOpenLocalizationEditor.Click += BtnOpenLocalizationEditor_Click;

            // Center controls
            lblLocalizationInfo.Location = new Point(
                (this.ClientSize.Width - lblLocalizationInfo.Width) / 2,
                40
            );

            btnOpenLocalizationEditor.Location = new Point(
                (this.ClientSize.Width - btnOpenLocalizationEditor.Width) / 2,
                lblLocalizationInfo.Bottom + 20
            );

            // Add controls
            this.Controls.Add(lblLocalizationInfo);
            this.Controls.Add(btnOpenLocalizationEditor);

            // Add controls to panel
            panelLocalization.Controls.Add(lblLocalizationInfo);
            panelLocalization.Controls.Add(btnOpenLocalizationEditor);

            // Add panel to tab page
            localizationTabPage.Controls.Add(panelLocalization);

            // Add tab page to tab control
            tabCtrl.TabPages.Add(localizationTabPage);
        }

        private void BtnOpenLocalizationEditor_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if user has admin privileges
                if (UIGlobalVariable.currentLoginMode != LoginMode.Admin.ToString())
                {
                    //MessageBox.Show("Access denied. Only Admin users can access the Localization Editor.",
                    //    "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("AccessDeniedOnlyAdminUsersCanAccessLocalizationEditor"),
                        Localization.LocalizationProvider.GetString("PermissionDenied"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Open the localization editor
                LocalizationEditorHelper.OpenLocalizationEditor();
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Error opening Localization Editor: {ex.Message}",
                //    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("ErrorOpeningLocalizationEditor") + ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}