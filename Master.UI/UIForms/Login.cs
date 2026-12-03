using Master.AutoSequences;
using Master.Configuration;
using Master.Monitor;
using Master.Repository;
using Master.SequenceHandler;
using Master.Sequences;
using Master.SharedUtilities;
using Master.UI.Localization;
using Master.UI.Model;
using Program;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.UI
{
    public partial class Login : Form
    {
        private class PlaceholderItem
        {
            public override string ToString() => "-- SELECT MODE --";
        }

        //Dual Language
        private void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                
                if (cmbLanguage.SelectedItem == null) return;
                string selectedLang = cmbLanguage.SelectedItem.ToString();
                UIGlobalVariable.CurrentLanguage = selectedLang;
                LanguageManager.SetLanguage(selectedLang);
                // IMPORTANT
                LocalizationEngine.Apply(this);
                ApplyFontForLanguage(selectedLang);


            }
            catch
            {
                // ignore
            }
        }

        private void ApplyFontForLanguage(string language)
        {
            try
            {
                string fontFamily = "Microsoft Sans Serif";
                if (language == "Chinese")
                {
                    // Microsoft YaHei is a common Chinese-capable font
                    fontFamily = "Segoe UI";
                }

                // Update fonts for controls that display localized text
                var controlsToAdjust = new Control[] { btnlogin, loginmessage, label1, cmbmodes, cmbLanguage };
                foreach (var ctl in controlsToAdjust)
                {
                    if (ctl == null) continue;
                    var oldFont = ctl.Font ?? new Font("Microsoft Sans Serif", 12f);
                    try
                    {
                        ctl.Font = new Font(fontFamily, oldFont.Size, oldFont.Style);
                    }
                    catch
                    {
                        // fallback to default if font not available
                        ctl.Font = oldFont;
                    }

                }
            }
            catch
            {
                // ignore
            }
        }

        private void ApplyLocalizationToLoginForm()
        {
            try
            {
                // Update visible texts from resource strings
                btnlogin.Text = Localization.LocalizationProvider.GetString("Login");
                //btnlogin.Text = Strings.Login;
                //Localization.LocalizationProvider.GetString("Login");
                if (UIGlobalVariable.IsAppCloseRequest == true)
                {
                    btnlogin.Text = Localization.LocalizationProvider.GetString("Logout");
                }
                loginmessage.Text = Localization.LocalizationProvider.GetString("LoginMessage");
                // update any placeholders
                cmbmodes.Text = Localization.LocalizationProvider.GetString("SelectModePlaceholder") ?? cmbmodes.Text;
            }
            catch
            {
                // ignore
            }
        }

        private readonly PlaceholderItem placeholder = new PlaceholderItem();
        private String txtUsername;
        private string txtPassword;
        public bool isDeveloperMode = true;
        private int tower_lamp_flickering_time = 1000; //in milli sec
        private TowerLampController towerLamp;
        User login = null;
        private static MainForm form;


        public Login(string loginmessage = "User Login")
        {
            //loginmessage
            InitializeComponent();
            ApplyChineseFont();
            this.CenterToScreen();
            cmbmodes.DataSource = Enum.GetValues(typeof(LoginMode));
            //txtusername.Text = "Admin";
            //txtpass.Text = "Admin";
            //cmbmodes.SelectedIndex = 1;
             cmbmodes.SelectedIndex = -1;
            cmbmodes.Focus();

            //Dynamic Language
            var languages = LanguageManager.GetAvailableLanguages();

            cmbLanguage.Items.Clear();
            cmbLanguage.Items.AddRange(languages.Keys.ToArray());

            cmbLanguage.SelectedItem =
                UIGlobalVariable.CurrentLanguage ?? "English";


            // apply initial language visuals
            ApplyFontForLanguage(UIGlobalVariable.CurrentLanguage);
            ApplyLocalizationToLoginForm();

        }
        private void ApplyChineseFont()
        {
            Font f = new Font("Microsoft YaHei", 10);

            foreach (Control c in this.Controls)
            {
                c.Font = f;
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cmbmodes_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            if (cb == null) return;
            Color bgColor = cb.BackColor;
            using (Brush bgBrush = new SolidBrush(bgColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }
            string text;
            if (e.Index >= 0)
                text = cb.Items[e.Index].ToString();
            else
                text = "-- SELECT MODE --";
            TextRenderer.DrawText(
                e.Graphics,
                text,
                cb.Font,
                e.Bounds,
                cb.ForeColor,
                bgColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        //    ComboBox cb = sender as ComboBox;
        //    e.DrawBackground();

        //    string text = string.Empty;
        //    Brush brush = SystemBrushes.WindowText; // Default system text color

        //    if (e.Index >= 0)
        //    {
        //        text = cb.Items[e.Index].ToString();
        //        brush = new SolidBrush(cb.ForeColor); // Keep default color
        //    }
        //    else if (cb.SelectedIndex == -1 && !cb.DroppedDown)
        //    {
        //        text = "-- SELECT MODE --";
        //        brush = Brushes.White; // Placeholder in white
        //    }

        //    StringFormat sf = new StringFormat
        //    {
        //        Alignment = StringAlignment.Center,
        //        LineAlignment = StringAlignment.Center
        //    };

        //    e.Graphics.DrawString(text, cb.Font, brush, e.Bounds, sf);
        //    e.DrawFocusRectangle();
        //}


        private void btnlogin_Click_1(object sender, EventArgs e)
        {
            //txtusername.Text = "Admin";
            //txtpass.Text = "Admin";
            cmbmodes.SelectedIndex = 0;

            towerLamp = TowerLampController.GetTowerLampController(tower_lamp_flickering_time, GlobalClass.Buzzer_Bypass);
            //user relogin for admin mode permitted screen
            if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString() && UIGlobalVariable.IsAdminLoginConfirmation && !UIGlobalVariable.IsUserSwitchRequest && !GlobalClass.b_IsAppIdle)
            {
                if (UIGlobalVariable.currentUserName == txtusername.Text && UIGlobalVariable.currentPassword == txtpass.Text)
                {
                    UIGlobalVariable.Login_mode = UIGlobalVariable.currentLoginMode;
                    UIGlobalVariable.IsAdminLoginSuccess = true;
                    this.Close();
                }
                else
                {
                    //MessageBox.Show("Please Enter valid Password", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterValidPassword"),
                        Localization.LocalizationProvider.GetString("Login"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtpass.Focus();
                    return;
                }
            }
            else
            {
                UIGlobalVariable.currentLoginMode = cmbmodes.Text;
                UIGlobalVariable.currentUserName = txtusername.Text.ToLower();
                UIGlobalVariable.currentPassword = txtpass.Text.ToLower();

                ConfigGlobalClass.currentLoginMode = cmbmodes.Text;
                ConfigGlobalClass.currentUserName = txtusername.Text.ToLower();
                ConfigGlobalClass.currentPassword = txtpass.Text.ToLower();
                UIGlobalVariable.IsAdminLoginSuccess = true;

                if (UIGlobalVariable.currentLoginMode == string.Empty)
                {
                    //MessageBox.Show("Please Select Mode", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseSelectMode"),
                        Localization.LocalizationProvider.GetString("Login"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    cmbmodes.Focus();
                    return;
                }
                else if (UIGlobalVariable.currentLoginMode == LoginMode.Engineering.ToString() || UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString()
                    || UIGlobalVariable.currentLoginMode == LoginMode.Production.ToString())
                {
                    if (UIGlobalVariable.currentUserName == string.Empty)
                    {
                        //MessageBox.Show("Please Enter User Name", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("PleaseEnterUserName"),
                            Localization.LocalizationProvider.GetString("Login"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        txtusername.Focus();
                        return;
                    }
                    else if (UIGlobalVariable.currentPassword == string.Empty)
                    {
                        //MessageBox.Show("Please Enter Password", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("PleaseEnterPassword"),
                            Localization.LocalizationProvider.GetString("Login"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        txtpass.Focus();
                        return;
                    }

                    if (UIGlobalVariable.IsCSVSource)
                    {
                        List<User> loginList = UIHelper.LoadUsersFromCSV();
                        login = loginList.FirstOrDefault(l => l.Department.Trim().Equals(UIGlobalVariable.currentLoginMode.Trim(), StringComparison.OrdinalIgnoreCase));
                    }
                    else
                    {
                        List<User> loginList = UIHelper.LoadUserFromDB();
                        login = loginList.FirstOrDefault(l => l.Department.Trim().Equals(UIGlobalVariable.currentLoginMode.Trim(), StringComparison.OrdinalIgnoreCase));
                    }

                    if (login != null)
                    {
                        if (UIGlobalVariable.currentUserName == login.Username && UIGlobalVariable.currentPassword == login.Password)
                        {
                            UIGlobalVariable.Login_mode = UIGlobalVariable.currentLoginMode;



                            if (!(UIGlobalVariable.IsUserSwitchRequest || GlobalClass.b_IsAppIdle))
                            {

                                GlobalClass.g_CardInitSucc = false;
                                var CH = ConfigGlobalClass.ComObj.Init_BoardFunc();
                                if ((!CH.isSuccess) && (CH.MethodCode == 1))
                                {
                                    //MessageBox.Show("Driver Version Mismatch.....!");
                                    MessageBox.Show(
                                        Localization.LocalizationProvider.GetString("DriverVersionMismatch"),
                                        Localization.LocalizationProvider.GetString("Warning"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                                    //Declare your Global Variable true or false based on your Requirment
                                }
                                else if ((!CH.isSuccess) && (CH.MethodCode == 2))
                                {
                                    // MessageBox.Show("FAiled to Read Available Device .....!");
                                    MessageBox.Show(
                                         Localization.LocalizationProvider.GetString("FailedToReadAvailableDevice"),
                                         Localization.LocalizationProvider.GetString("Warning"),
                                         MessageBoxButtons.OK,
                                         MessageBoxIcon.Warning);
                                }
                                else if ((!CH.isSuccess) && (CH.MethodCode == 3))
                                {
                                    //MessageBox.Show("Error!Failed To Open Control Board.....!");
                                    MessageBox.Show(
                                        Localization.LocalizationProvider.GetString("FailedToOpenControlBoard"),
                                        Localization.LocalizationProvider.GetString("Error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                                }
                                else
                                {
                                    //MessageBox.Show("Control Board Connected Successfully......!");
                                    MessageBox.Show(
                                        Localization.LocalizationProvider.GetString("ControlBoardConnectedSuccessfully"),
                                        Localization.LocalizationProvider.GetString("Information"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                                    GlobalClass.g_CardInitSucc = true;
                                }

                                UIGlobalVariable.AxisHomingStatus = new bool[(int)EAxis.TotalAxis];
                                for (int i = 0; i < UIGlobalVariable.AxisHomingStatus.Length; i++)
                                {
                                    UIGlobalVariable.AxisHomingStatus[i] = false;
                                }
                                ConfigGlobalClass.g_DOChanNum = Advantech_PCIE.DOChanNum;
                                ConfigGlobalClass.g_DIChanNum = Advantech_PCIE.DIChanNum;
                                //UIGlobalVariable.LoadReceipe();
                                GlobalAutoSequenceExecutor.OnMachineStatusChanged += () => UpdatePushButtonLight();
                                GlobalAutoSequenceExecutor.OnMachineStatusChanged += () => UpdateTowerLamp(towerLamp);

                                //Task.Run(() => GlobalAutoSequenceExecutor.OnMachineStatusChanged += () => UpdateTowerLamp(towerLamp));


                                SeqGlobalClass.GetMachineStatus();

                                UpdatePushButtonLight();
                                UpdateTowerLamp(towerLamp);

                                new SystemMonitor().Start();
                                new AlarmMonitor().Start();
                                new SafetyMonitor().Start();
                                new PushButtonMonitor().Start();
                                new HealthMonitor().Start();
                                new AppIdleTimeMonitor().Start();

                                new ProductionBackgroundService().Start();

                                if (form == null || form.IsDisposed)
                                {
                                    form = new MainForm();
                                }
                                //CsvDataAccess.AuditLog(UIGlobalVariable.currentLoginMode, UIGlobalVariable.currentUserName, "User Login", DateTime.Now, ConfigurationManager.AppSettings["LogFilePath"] + @"\AuditLog.csv");
                                this.Hide();
                                form.Show();

                            }
                            else
                            {
                                UIGlobalVariable.IsUserSwitchRequest = false;
                                if (form == null || form.IsDisposed)
                                {
                                    form = new MainForm();
                                }
                                form.ReloadUIBasedOnRole(UIGlobalVariable.currentLoginMode);
                                //CsvDataAccess.AuditLog(UIGlobalVariable.currentLoginMode, UIGlobalVariable.currentUserName, "Switch Request Login", DateTime.Now, ConfigurationManager.AppSettings["LogFilePath"] + @"\AuditLog.csv");
                                this.Hide();
                                form.Show();
                                form.btn_home_Click(sender, e);

                            }

                        }
                        else
                        {
                            //MessageBox.Show("Invalid Login credentials", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            MessageBox.Show(
                                Localization.LocalizationProvider.GetString("InvalidLoginCredentials"),
                                Localization.LocalizationProvider.GetString("Login"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            //if (!cmbmodes.Items.Contains(placeholder))
                            //    cmbmodes.Items.Insert(0, placeholder);
                            cmbmodes.SelectedItem = placeholder;
                            txtusername.Clear();
                            txtpass.Clear();
                            cmbmodes.Focus();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid login mode selected");
                    }
                }
                else
                {
                    //MessageBox.Show("select the mode", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("SelectTheMode"),
                        Localization.LocalizationProvider.GetString("Login"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }


        private void btncancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbmodes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                SendKeys.Send("{Tab}");
            }
            cmbmodes.Text = "-- SELECT MODE --";
        }

        private void txtusername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                SendKeys.Send("{Tab}");
            }
        }

        private void txtpass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                SendKeys.Send("{Tab}");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            cmbmodes.SelectedIndex = 1; 
            txtpass.Text = "Admin";
            txtusername.Text = "Admin";
            if ((UIGlobalVariable.currentLoginMode != "" || UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString()) && !UIGlobalVariable.IsUserSwitchRequest && !GlobalClass.b_IsAppIdle)
            {
                cmbmodes.Text = UIGlobalVariable.currentLoginMode;
                txtusername.Text = UIGlobalVariable.currentUserName;
                UIGlobalVariable.IsAdminLoginConfirmation = true;
                cmbmodes.Enabled = false;
                txtusername.Enabled = false;
            }
            else
            {
                UIGlobalVariable.IsAdminLoginConfirmation = false;
                cmbmodes.Enabled = true;
                txtusername.Enabled = true;
            }
            if (GlobalClass.b_IsAppIdle)
                CancelButton.Enabled = false;

        }

        private static void UpdatePushButtonLight()
        {
            if (GlobalClass.current_MCStatus == MachineStatus.Pause ||
            GlobalClass.current_MCStatus == MachineStatus.Stop ||
            GlobalClass.current_MCStatus == MachineStatus.Idle)
            {
                UpdatePushButton(false, false, true);
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Running)
            {
                UpdatePushButton(true, false, false);
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Homing)
            {
                UpdatePushButton(false, false, false);
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Alarm)
            {
                UpdatePushButton(false, false, true);
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Alarm)
            {
                UpdatePushButton(false, true, true);
            }
            else
            {
                UpdatePushButton(false, false, false);
            }
        }

        private static void UpdatePushButton(bool strButton, bool StpButton, bool RstButton)
        {
            //dev change, uncomment below lines and update the Output enum accordingly
            ConfigGlobalClass.DIDO.WriteOPS(strButton, (int)EOutput.Frs_Cyc_Strt_Lmp_On); //Start
            ConfigGlobalClass.DIDO.WriteOPS(StpButton, (int)EOutput.Frs_Cyc_STOP_Lmp_On); //stop
            ConfigGlobalClass.DIDO.WriteOPS(RstButton, (int)EOutput.Frs_Cyc_Rst_Lmp_On); //reset  
        }

        public static void UpdateTowerLamp(TowerLampController towerLamp)
        {
            switch (GlobalClass.current_MCStatus)
            {
                case MachineStatus.Alarm:
                    {
                        towerLamp.SetLamp(TowerLamp.Red, true);

                        break;
                    }

                case MachineStatus.Stop:
                    {
                        //towerLamp.SetLamp(TowerLamp.Red);
                       ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Red);
                       ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lamp_Green);
                        
                        break;
                    }

                case MachineStatus.Pause:
                    {
                        towerLamp.SetLamp(TowerLamp.Yellow);
                        break;
                    }

                case MachineStatus.Idle:
                    {
                        towerLamp.SetLamp(TowerLamp.Yellow);
                        break;
                    }

                case MachineStatus.Homing:
                    {
                        towerLamp.SetLamp(TowerLamp.Yellow, true);
                        break;
                    }

                case MachineStatus.Running:
                    {
                        towerLamp.SetLamp(TowerLamp.Green);
                        break;
                    }
      
                default:
                    break;
            }
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            panel1.Enabled = true;
        }
    }
}
