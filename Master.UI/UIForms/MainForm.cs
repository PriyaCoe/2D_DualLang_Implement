using ExceptionLib;
using Master.AutoSequences;
using Master.Configuration;
using Master.Monitor;
using Master.SequenceHandler;
using Master.Sequences.Sequences;
using Master.SharedUtilities;
using Master.UI.Localization;
using Master.UIForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Master.UI
{
    public partial class MainForm : Form
    {
        public event EventHandler LoginSuccess;
        private System.Windows.Forms.Button currentActiveButton = null;
        public String RoboReceipePath = GlobalClass.g_sAppPath + @"\Data\RoboReceipe_Param.csv";
        private Dictionary<string, string> _languageMap;
        private System.Windows.Forms.ToolTip tooltip = new System.Windows.Forms.ToolTip();
        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            //cmd
            UpdateToolTips();

            // Apply current language
            LanguageManager.SetLanguage(UIGlobalVariable.CurrentLanguage);

            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            //label1.Text = UIGlobalVariable.g_MachineName; n

            label1.Text = ConfigGlobalClass.g_MachineName;
            try
            {
                btn_home_Click(btn_home, EventArgs.Empty);
                ReloadUIBasedOnRole(UIGlobalVariable.currentLoginMode);
                LoadingFunction();

                SeqGlobalClass.GetMachineStatus();

            }
            catch (Exception)
            {

            }

            try
            {
                GlobalAutoSequenceExecutor.OnMachineStatusChanged += () => HandleButtonControl();
            }
            catch (Exception)
            {
                //throw;
            }
        }

        //Dual lang
        #region Dual language 
        /// <summary>
        /// Apply localization when form loads
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Apply current language
                LanguageManager.SetLanguage(UIGlobalVariable.CurrentLanguage);
                // Apply translations to controls
                LocalizationEngine.ApplyControls(this.Controls);
                // Apply localization to main form controls
                LocalizationEngine.Apply(this);

                // Apply localization to context menu items
                ApplyContextMenuLocalization(contextMenuStrip1);
                LoadLanguages();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "MainForm", "MainForm_Load", "Localization Error", ex.ToString());
            }
        }

        /// <summary>
        /// Apply Chinese font to all controls
        /// </summary>
        private void ApplyChineseFont(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.Font = new Font("Microsoft YaHei UI", 10F);

                if (c.HasChildren)
                    ApplyChineseFont(c);
            }
        }
       
        private void LoadLanguages()
        {
            var languages = LanguageManager.GetAvailableLanguages();

            cmbLanguageMain.Items.Clear();

            // Store mapping (IMPORTANT)
            _languageMap = languages;

            foreach (var lang in languages.Keys)
            {
                string display;

                try
                {
                    display = new CultureInfo(lang)
                        .EnglishName.Split('(')[0].Trim();
                }
                catch
                {
                    display = lang;
                }

                cmbLanguageMain.Items.Add(display);
            }

            // Set selected item properly
            try
            {
                cmbLanguageMain.SelectedItem = new CultureInfo(
                    UIGlobalVariable.CurrentLanguage ?? "en-US"
                ).EnglishName.Split('(')[0].Trim();
            }
            catch
            {
                cmbLanguageMain.SelectedItem =
                    UIGlobalVariable.CurrentLanguage;
            }
        }


        /// <summary>
        /// Fix font for tab pages
        /// </summary>
        private void FixTabPages(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TabControl tab)
                {
                    foreach (TabPage page in tab.TabPages)
                    {
                        page.Font = new Font("Microsoft YaHei UI", 10F);
                        ApplyChineseFont(page);
                    }
                }

                if (c.HasChildren)
                    FixTabPages(c);
            }
        }

        /// <summary>
        /// Apply localization to context menu items
        /// </summary>
        private void ApplyContextMenuLocalization(ContextMenuStrip contextMenu)
        {
            if (contextMenu == null) return;

            foreach (ToolStripItem item in contextMenu.Items)
            {
                if (item.Tag != null)
                {
                    string key = item.Tag.ToString();
                    string translatedText = LocalizationProvider.GetString(key);
                    if (!string.IsNullOrEmpty(translatedText) && translatedText != key)
                    {
                        item.Text = translatedText;
                    }
                }
            }
        }
        
        private void cmbLanguageMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbLanguageMain.SelectedItem == null) return;

                string selectedDisplay = cmbLanguageMain.SelectedItem.ToString();

                // Convert display name → actual language key
                string selectedLanguage = _languageMap.Keys.FirstOrDefault(k =>
                {
                    try
                    {
                        return new CultureInfo(k)
                            .EnglishName.Split('(')[0].Trim() == selectedDisplay;
                    }
                    catch
                    {
                        return k == selectedDisplay;
                    }
                });

                if (string.IsNullOrEmpty(selectedLanguage))
                    return;

                UIGlobalVariable.CurrentLanguage = selectedLanguage;

                LanguageManager.SetLanguage(selectedLanguage);

                // Apply to all forms
                foreach (Form form in Application.OpenForms)
                {
                    LocalizationEngine.Apply(form);
                }

                ReloadFormWithNewLanguage();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error switching language: " + ex.Message);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("ErrorSwitchingLanguage") + ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #region footer language change button

        /// <summary>
        /// Reload the form with the new language
        /// </summary>
        private void ReloadFormWithNewLanguage()
        {
            try
            {
                // Reapply localization to the main form
                LocalizationEngine.Apply(this);

                // Reapply context menu localization
                ApplyContextMenuLocalization(contextMenuStrip1);

                // Update tooltips
                UpdateToolTips();

                // Refresh the current view
                if (ActiveMdiChild != null)
                {
                    ActiveMdiChild.Refresh();
                }
                else
                {
                    btn_home_Click(btn_home, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "MainForm", "ReloadFormWithNewLanguage", "Form Reload Error", ex.ToString());
            }
        }
        /// <summary>
        /// Update all tooltips with new language
        /// </summary>
        private void UpdateToolTips()
        {
            try
            {
                if (toolTip1 != null)
                {
                    toolTip1.RemoveAll();
                    toolTip1.Dispose();
                }
                toolTip1.RemoveAll();
                toolTip1 = new System.Windows.Forms.ToolTip();

                // Use ToolTip component to set tooltips for buttons
                System.Windows.Forms.ToolTip toolTip = new System.Windows.Forms.ToolTip();
                toolTip1.SetToolTip(btn_home, RuntimeResourceProvider.GetString("tooltipHome"));
                toolTip1.SetToolTip(btn_alarm, RuntimeResourceProvider.GetString("tooltipAlarmReport"));
                toolTip1.SetToolTip(btn_manual, RuntimeResourceProvider.GetString("tooltipManualScreen"));
                toolTip1.SetToolTip(btn_statistics, RuntimeResourceProvider.GetString("tooltipProductionReport"));
                toolTip1.SetToolTip(btn_settings, RuntimeResourceProvider.GetString("tooltipSettings"));
                toolTip1.SetToolTip(btn_database, RuntimeResourceProvider.GetString("tooltipRecipe"));
                toolTip1.SetToolTip(btn_open_file, RuntimeResourceProvider.GetString("tooltipLogFolder"));
                toolTip1.SetToolTip(btn_reset_alarm, RuntimeResourceProvider.GetString("tooltipResetAlarm"));
                toolTip1.SetToolTip(btn_pause_auto_seq, RuntimeResourceProvider.GetString("tooltipPause"));
                toolTip1.SetToolTip(btn_stop_auto_seq, RuntimeResourceProvider.GetString("tooltipStop"));
                toolTip1.SetToolTip(btn_start_auto_seq, RuntimeResourceProvider.GetString("tooltipStart"));
                toolTip1.SetToolTip(btn_user_login, RuntimeResourceProvider.GetString("tooltipUser"));
                toolTip1.SetToolTip(btn_minimise, RuntimeResourceProvider.GetString("tooltipMinimize"));
                toolTip1.SetToolTip(btnClose, RuntimeResourceProvider.GetString("tooltipClose"));
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "MainForm", "UpdateToolTips", "ToolTip Update Error", ex.ToString());
            }
        }

        #endregion

        #endregion

        public async Task LoadingFunction()
        {
            if (GlobalClass.g_CardInitSucc)
            {
                if (!ConfigGlobalClass.DI[(int)EInput.Front_E_Stop_Fb])
                {
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Door_Open_Command);
                }
                if (!ObjectList.LaserMarker.IsConnected)
                {
                    await ObjectList.LaserMarker.ConnectAsync();
                }
                if (!ObjectList.GradeVerifier.IsConnected)
                {
                    await ObjectList.GradeVerifier.ConnectAsync();
                }

                await Laser_ErrorClear(); //Laser Error Clear Function
                await SeqGlobalClass.Chk_Laser_Marker_ReadyAsync();
                await SeqGlobalClass.Set_Laser_Prg_noAsync();
                //await OnFlyScan.ConnectToScannerAsync("192.168.1.10", 23);
             
            }
        }

        #region reload the UI based on the role 
        public void ReloadUIBasedOnRole(string currentLoginMode)
        {
            if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            {
                switchUserToolStripMenuItem.Enabled = true;
                userManagementToolStripMenuItem.Enabled = true;
                btn_manual.Enabled = true;
                btn_database.Enabled = true;
              
            }
            else if (UIGlobalVariable.currentLoginMode == LoginMode.Engineering.ToString())
            {
                switchUserToolStripMenuItem.Enabled = true;
                userManagementToolStripMenuItem.Enabled = false;
                btn_manual.Enabled = true;
                btn_database.Enabled = false;
               
            }
            else if (UIGlobalVariable.currentLoginMode == LoginMode.Production.ToString())
            {
                switchUserToolStripMenuItem.Enabled = true;
                userManagementToolStripMenuItem.Enabled = false;
                btn_manual.Enabled = false;
                btn_database.Enabled = false;
                SeqGlobalClass.laser_dummy_run = false;
                SeqGlobalClass.laser_bypass = false;
                SeqGlobalClass.smema_Bypass = false;
                SeqGlobalClass.grad_verfy_bypass = false;
                SeqGlobalClass.grad_verfy_trigger_bypass = false;
                
            }
        }
        #endregion
        #region Enabling buttons
        public void Disablebuttons()
        {
            btn_home.Enabled = false;
            btn_alarm.Enabled = false;
            btn_manual.Enabled = false;
            btn_statistics.Enabled = false;
            btn_settings.Enabled = false;
            btn_database.Enabled = false;
        }

        #endregion

        #region enablebuttons
        public void enablebuttons()
        {
            btn_home.Enabled = true;
            btn_alarm.Enabled = true;
            btn_manual.Enabled = true;
            btn_statistics.Enabled = true;
            btn_settings.Enabled = true;
            btn_database.Enabled = true;


        }
        #endregion
        public void OpenChildForm(Form childForm)
        {

            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }

            childForm.MdiParent = this;
            childForm.Location = new Point(1, 100);
            childForm.Show();
        }

        private void HighlightButton(System.Windows.Forms.Button clickedButton)
        {
            // Reset previous
            if (currentActiveButton != null)
            {
                clickedButton.FlatAppearance.BorderSize = 2;
                currentActiveButton.FlatAppearance.BorderColor = SystemColors.Control;

            }

            clickedButton.FlatStyle = FlatStyle.Flat;
            clickedButton.UseVisualStyleBackColor = false;
            clickedButton.FlatAppearance.BorderColor = Color.Red;
            clickedButton.FlatAppearance.BorderSize = 2;
            currentActiveButton = clickedButton;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            // close application 
            try
            {
                //Dual Language
                //  DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close the Application?", "Confirmation Box", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                DialogResult dialogResult = MessageBox.Show(
                    Localization.LocalizationProvider.GetString("ConfirmCloseMessage"),
                    Localization.LocalizationProvider.GetString("ConfirmationBox"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dialogResult == DialogResult.Yes)
                {
                    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Bar_Light_On_Command);
                    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lamp_Yellow);
                    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Frs_Cyc_Rst_Lmp_On);
                    ConfigGlobalClass.ComObj.ServoOFF_All_Axis();
                    var result = ConfigGlobalClass.ComObj.CloseBoard();
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Application Didn't Close Properly : " + ex);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("ApplicationDidNotCloseProperly") + ex,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_minimise_Click(object sender, EventArgs e)
        {
            // minimise application 
            try
            {
                this.WindowState = FormWindowState.Minimized;
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Unable to minimise application : " + ex);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("UnableToMinimiseApplication") + ex,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void btn_home_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<HomeScreen>().Any())
            {
                return;
            }
            HighlightButton(sender as System.Windows.Forms.Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            //btn_home.BackgroundImage = MasterProject.Properties.Resources.HomeIcon_selection;
            //btn_home.BackColor = Color.AliceBlue;
            panelContents.Visible = false;
            Form form_home = new HomeScreen();
            form_home.MdiParent = this;
            form_home.StartPosition = FormStartPosition.Manual;
            form_home.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_home.Show();

            ////panelContents.Controls.Clear();
            //Form form_home = new HomeScreen();
            //form_home.TopLevel = false;
            //form_home.FormBorderStyle = FormBorderStyle.None;
            ////panelContents.Controls.Add(form_home);
            //form_home.Show();
        }

        private void btn_alarm_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<AlarmScreen>().Any())
            {
                return;
            }
            HighlightButton(sender as System.Windows.Forms.Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            Form form_alarm = new AlarmScreen();
            form_alarm.MdiParent = this;
            form_alarm.StartPosition = FormStartPosition.Manual;
            form_alarm.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_alarm.Show();
        }

        private void btn_manual_Click(object sender, EventArgs e)
        {
            if (!CheckIfMenuAccessible("Manual"))
            {
                return;
            }
            if (Application.OpenForms.OfType<ManualScreen>().Any())
            {
                return;
            }
            HighlightButton(sender as System.Windows.Forms.Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            OpenManualScreen();
            //if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            //{
            //    panel1.Enabled = false;
            //    //using (Login login = new Login())
            //    //{
            //    //    login.ShowDialog();
            //    //}
            //    panel1.Enabled = true;
            //    if (UIGlobalVariable.IsAdminLoginSuccess)
            //    {
            //        OpenManualScreen();
            //        UIGlobalVariable.IsAdminLoginSuccess = false;
            //    }

        }



        private void OpenManualScreen()
        {
            Form form_manual = new ManualScreen();
            form_manual.MdiParent = this;
            form_manual.StartPosition = FormStartPosition.Manual;
            form_manual.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_manual.Show();
        }

        private void btn_settings_Click(object sender, EventArgs e)
        {
            if (!CheckIfMenuAccessible("settings"))
            {
                return;
            }
            if (Application.OpenForms.OfType<Settings>().Any())
            {
                return;
            }
            HighlightButton(sender as System.Windows.Forms.Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            UIGlobalVariable.oldAxisData = XDocument.Load(UIGlobalVariable.Axis_Parameter_Setting_Path)
                            .ToString(SaveOptions.DisableFormatting);
            Form form_settings = new Settings();
            form_settings.MdiParent = this;
            form_settings.StartPosition = FormStartPosition.Manual;
            form_settings.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            form_settings.Show();
        }

        private void btn_database_Click(object sender, EventArgs e)
        {
            if (!CheckIfMenuAccessible("recipe"))
            {
                return;
            }
            if (Application.OpenForms.OfType<RecipieForm>().Any())
            {
                return;
            }
            HighlightButton(sender as System.Windows.Forms.Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            
            UIGlobalVariable.oldrobotrecipedata = File.ReadAllText(RoboReceipePath);
            //LoadLightcontrolRecipe();
            panelContents.Visible = false;

            //if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            //{
            //    panel1.Enabled = false;
            //    using (Login login = new Login())
            //    {
            //        login.ShowDialog();
            //    }
            //    panel1.Enabled = true;
            //    if (UIGlobalVariable.IsAdminLoginSuccess)
            //    {
                   OpenRecipeForm();
            //        UIGlobalVariable.IsAdminLoginSuccess = false;
            //    }
            //    else
            //    {
            //        MessageBox.Show("Close the Application and Login again","Timeout Error", MessageBoxButtons.OK,MessageBoxIcon.Information);
            //    }
            //}
        }
        private void OpenRecipeForm()
        {
            Form recipe = new RecipieForm();
            recipe.MdiParent = this;
            recipe.StartPosition = FormStartPosition.Manual;
            recipe.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
            recipe.Show();
        }

        /// <summary>
        /// Button Image Sellection
        /// </summary>
        /// <param name="btnname">Button Name need to given</param>
        /// <param name="Mode">0-Normal , 1- Selection</param>

        private void SetIcon(string btnname, int Mode)
        {
            if (Mode == 0)
            {
                if (btnname == "")
                {

                }
            }
            else
            {

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime dateTime = DateTime.Now;
            TimerLabel.Text = dateTime.ToString();
            //if (ExceptionLib.Logger.RunningLog_lst.Count > 13)
            //{
            //    ExceptionLib.Logger.RunningLog_lst.Clear();
            //    ExceptionLib.Logger.RunningLog_lst.Add("TEST : " + TimerLabel.Text);
            //}
            //else
            //{
            //    ExceptionLib.Logger.RunningLog_lst.Add("TEST : " + TimerLabel.Text);
            //}

            if (GlobalClass.current_MCStatus == MachineStatus.Pause)
            {
                btn_reset_alarm.Enabled = true;
                btn_start_auto_seq.Enabled = true;
                btn_pause_auto_seq.Enabled = false;
                btn_stop_auto_seq.Enabled = true;
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Homing)
            {
                btn_reset_alarm.Enabled = false;
                btn_start_auto_seq.Enabled = false;
                btn_pause_auto_seq.Enabled = false;
                btn_stop_auto_seq.Enabled = true;
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Stop ||
              GlobalClass.current_MCStatus == MachineStatus.Idle)
            {
                btn_reset_alarm.Enabled = true;
                btn_start_auto_seq.Enabled = true;
                btn_pause_auto_seq.Enabled = false;
                btn_stop_auto_seq.Enabled = false;
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Alarm)
            {
                btn_reset_alarm.Enabled = true;
                btn_start_auto_seq.Enabled = false;
                btn_pause_auto_seq.Enabled = false;
                btn_stop_auto_seq.Enabled = false;
            }
            else
            {
                btn_reset_alarm.Enabled = true;
                btn_start_auto_seq.Enabled = false;
                btn_pause_auto_seq.Enabled = true;
                btn_stop_auto_seq.Enabled = true;
            }
        }

        public void btn_pause_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalClass.current_MCStatus == MachineStatus.Running)
                {
                    GlobalAutoSequenceExecutor.Pause();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private async void btn_start_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalAutoSequenceExecutor.Start();
            }
            catch (Exception)
            {
                throw;
            }
        }


        //private async Task btn_stop_auto_seq_Click(object sender, EventArgs e)
        //{
           
        //}
        private  void btn_stop_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                SeqGlobalClass.carrier_Convy2_Servo.Kill_All_Motions();
                //ServoObjects.ServoMotorObj[Servos.Y_Axis_Top_Gantry_Servo]?.Kill_All_Motions();
                // ServoObjects.ServoMotorObj[Servos.Y_Axis_Top_Gantry_Servo]?.Stop();
                GlobalAutoSequenceExecutor.Stop();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btn_statistics_Click(object sender, EventArgs e)
        {
            try
            {
                //if (!CheckIfMenuAccessible("Statistic"))
                //{
                //    return;
                //}
                if (Application.OpenForms.OfType<Report>().Any())
                {
                    return;
                }
                HighlightButton(sender as System.Windows.Forms.Button);
                if (ActiveMdiChild != null)
                {
                    ActiveMdiChild.Close();
                }
                panelContents.Visible = false;
                Form form_Report = new Report();
                form_Report.MdiParent = this;
                form_Report.StartPosition = FormStartPosition.Manual;
                form_Report.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
                form_Report.Show();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btn_open_file_Click(object sender, EventArgs e)
        {
            try
            {
                if (UIGlobalVariable.RunningLogPath != string.Empty)
                {
                    if (!Directory.Exists(UIGlobalVariable.RunningLogPath))
                    {
                        //MessageBox.Show($"Folder not found :\n {UIGlobalVariable.RunningLogPath}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("FolderNotFound") +
                            "\n" + UIGlobalVariable.RunningLogPath,
                            Localization.LocalizationProvider.GetString("Error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    System.Diagnostics.Process.Start("explorer.exe", UIGlobalVariable.RunningLogPath);
                }
                else
                {
                    //MessageBox.Show("Running Log File Path Is Empty", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("RunningLogFilePathIsEmpty"),
                        Localization.LocalizationProvider.GetString("Information"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btn_reset_alarm_Click(object sender, EventArgs e)
        {
            //Task.Run(() => Robot.RbtResetProgram());
            GlobalAutoSequenceExecutor.Reset();
        }

        private void btn_user_login_Click(object sender, EventArgs e)
        {
            //string login_mode = UIGlobalVariable.Login_mode;
            //if (login_mode.ToUpper() != "ADMIN")
            //{
            //    MessageBox.Show("Access denied. Only Admin users can open User Management.", "Permission Denied",
            //                    MessageBoxButtons.OK,
            //                    MessageBoxIcon.Warning);
            //    return;
            //}
            //if (login_mode.ToUpper() == "ADMIN")
            //{
            contextMenuStrip1.Show(btn_user_login, new Point(0, btn_user_login.Height));

            //}
            //if (Application.OpenForms.OfType<Settings>().Any())
            //{
            //    return;
            //}
            //   HighlightScreenButton(sender as Button);
            //if (ActiveMdiChild != null)
            //{
            //    ActiveMdiChild.Close();
            //}
            // panelContents.Visible = false;

        }

        public void HandleButtonControl()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(EnableButtons));
                return;
            }
            else
            {
                EnableButtons();
            }

        }

        private void EnableButtons()
        {
            try
            {
                if (GlobalClass.current_MCStatus == MachineStatus.Pause)
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = true;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = true;
                }
                else if (GlobalClass.current_MCStatus == MachineStatus.Homing)
                {
                    btn_reset_alarm.Enabled = false;
                    btn_start_auto_seq.Enabled = false;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = true;
                }
                else if (GlobalClass.current_MCStatus == MachineStatus.Stop ||
                  GlobalClass.current_MCStatus == MachineStatus.Idle)
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = true;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = false;
                }
                else if (GlobalClass.current_MCStatus == MachineStatus.Alarm)
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = false;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = false;
                }
                else
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = false;
                    btn_pause_auto_seq.Enabled = true;
                    btn_stop_auto_seq.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "MainForm", "HandleButtonControl", "Exception Error", ex.ToString());
            }
        }

        private bool CheckIfMenuAccessible(string menuName)
        {
            if (GlobalClass.current_MCStatus == MachineStatus.Homing)
            {
                //MessageBox.Show($"Unable to open {menuName}, as homing is in progress.");
                MessageBox.Show(
                    string.Format(
                        Localization.LocalizationProvider.GetString("UnableToOpenMenuHomingInProgress"),
                        menuName),
                    Localization.LocalizationProvider.GetString("Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            if (GlobalClass.current_MCStatus == MachineStatus.Running)
            {
                //MessageBox.Show($"Unable to open {menuName}, as auto sequence is in progress.");
                MessageBox.Show(
                    string.Format(
                        Localization.LocalizationProvider.GetString("UnableToOpenMenuAutoSequenceInProgress"),
                        menuName),
                    Localization.LocalizationProvider.GetString("Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
            if (GlobalClass.current_MCStatus == MachineStatus.Pause)
            {
                //MessageBox.Show($"Unable to open {menuName}, as auto sequence is pause Stop the sequence.");
                MessageBox.Show(
                    string.Format(
                        Localization.LocalizationProvider.GetString("UnableToOpenMenuAutoSequencePaused"),
                        menuName),
                    Localization.LocalizationProvider.GetString("Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        public static bool LoadLightcontrolRecipe()

        {
            UIGlobalVariable.lightcontrol_recipe.Clear();

            string filePath = Path.Combine(ConfigGlobalClass.Teach_filepath, "LightControl_Param.csv");

            if (!File.Exists(filePath))

            {

                //MessageBox.Show("Light Control Recipe CSV File Not Found: " + filePath);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("LightControlRecipeCSVFileNotFound") +
                    filePath,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;

            }

            foreach (var line in File.ReadAllLines(filePath).Skip(1))

            {

                var parts = line.Split(',');

                string key = parts[0].Trim();

                int value = int.Parse(parts[2].Trim());

                if (!UIGlobalVariable.lightcontrol_recipe.ContainsKey(key))

                    UIGlobalVariable.lightcontrol_recipe[key] = new List<int>();

                UIGlobalVariable.lightcontrol_recipe[key].Add(value);

            }

            return true;

        }

        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Text == "User Management")
            {
                UserForm userForm = new UserForm();
                userForm.MdiParent = this;
                userForm.StartPosition = FormStartPosition.Manual;
                userForm.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
                userForm.Show();
            }
            else if (e.ClickedItem.Text == "Switch User")
            {
                UIGlobalVariable.IsUserSwitchRequest = true;
                panel1.Enabled = false;
                using (Login login = new Login())
                {
                    login.ShowDialog();
                }
                panel1.Enabled = true;

            }
        }

        public static async Task Laser_ErrorClear()
        {
            string cmd_errorClear = "WX,ErrorClear";
            string response_2 = await ObjectList.LaserMarker.TCPTrigger(cmd_errorClear, 1);
        }

       
    }
}
