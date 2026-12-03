using ExceptionLib;
using HelperClassLib;
using Master;
using Master.AutoSequences;
using Master.Configuration;
using Master.Repository;
using Master.SequenceHandler;
using Master.Sequences.Sequences;
using Master.SharedUtilities;
using Master.UI.Localization;
using Master.UI.Model;
using Master.UI.UIForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using LANG = Test_EN.Transform_Language_Tool;

namespace Master.UI
{
    public partial class Settings : Form
    {

        Image signal_on, signal_off;
        List<System.Threading.Timer> ThreadTimer = new List<System.Threading.Timer>();
        public static bool Di_Input_read_lock = false;
        public static DataTable AxisData;
        public static DataTable newAxisDatadt;
        // Alarm tab runtime controls & data
        private TabPage tabAlarmInfo;
        private ComboBox cmbAlarmLanguage;
        private DataGridView dgvAlarmInfo;
        private Button btnAlarmAdd;
        private Button btnAlarmEdit;
        private Button btnAlarmDelete;
        private Button btnAlarmSave;

        private readonly string alarmFilePath = Path.Combine(Application.StartupPath, "Data", "AlarmInfo.csv");

        public Settings()
        {
            InitializeComponent();
            IP_Details_table.EditingControlShowing += IP_Details_table_EditingControlShowing;
            //cmd
            IP_Details_table.CellFormatting += IP_Details_table_CellFormatting;
            Serial_Comm_table.CellFormatting += Serial_Comm_table_CellFormatting;
            Axis_Settings.CellFormatting += Axis_Settings_CellFormatting;

            #region Dual Language implementation
            // Apply current language
            LanguageManager.SetLanguage(UIGlobalVariable.CurrentLanguage);
            // Apply translations to controls
            LocalizationEngine.ApplyControls(this.Controls);


            // Apply Chinese font if needed
            if (UIGlobalVariable.CurrentLanguage == "Chinese")
            {
                //ApplyChineseFont(this);
                FixTabPages(this);
            }

            // Apply localization engine
            LocalizationEngine.Apply(this);

            LanguageManager.LanguageChanged += Language_Changed;
            // Add this to Settings_Load method after existing initialization
            CreateLocalizationEditorTab();

            // Create the Alarm Info tab dynamically
            CreateAlarmInfoTab();
            #endregion

            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);

            builddate.Text = ("15 JUN 2026");
            //builddate.Text = GetBuildDate().ToString("dd MMM yyyy HH:mm");
            swrev.Text = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            GridView.Names_Text_Columns(ConfigGlobalClass.Analog_Input_Names, UIGlobalVariable.Analog_Input_Units, dgvAI);
            if (dgvAI.Rows.Count == 0)
            {
                dgvAI.DataSource = null;
                dgvAI.AllowUserToAddRows = false;
                dgvAI.Columns.Clear();
                dgvAI.Rows.Clear();

                dgvAI.ColumnCount = 1;
                dgvAI.Columns[0].HeaderText = "";
                dgvAI.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvAI.Rows.Add("No data available");
                dgvAI.Rows[0].DefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);
                dgvAI.Rows[0].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
            //radioButtonProd.Checked = GlobalVariable.Operation_Mode == "Production";
            //radioButtondry.Checked = GlobalVariable.Operation_Mode == "Dry";
            //radioButtoncpk.Checked = GlobalVariable.Operation_Mode == "CPK";
            //radioButtongrr.Checked = GlobalVariable.Operation_Mode == "GRR";
            //radioButtonStatic.Checked = GlobalVariable.Operation_Mode == "Static";
            //radioButtonDynamic.Checked = GlobalVariable.Operation_Mode == "Dynamic";

            LoadSystemSettings();

            radioButtonProd.Checked = GlobalClass.g_bMachineMode == OperationMode.Production;
            radioButtondry.Checked = GlobalClass.g_bMachineMode == OperationMode.DryRun;

            //radioButtoncpk.Checked = GlobalClass.g_bMachineMode == OperationMode.CPK;
            //radioButtongrr.Checked = GlobalClass.g_bMachineMode == OperationMode.GRR;
            //radioButtonStatic.Checked = GlobalClass.g_bMachineMode == OperationMode.Static;
            //radioButtonDynamic.Checked = GlobalClass.g_bMachineMode == OperationMode.Dynamic;

            grpSystemSettings.Enabled = false;
            IP_Details_table.Enabled = false;
            Serial_Comm_table.Enabled = false;
            groupBox1.Enabled = false;
            Table_Vision_Settings.Enabled = false;

            if (GlobalClass.g_CardInitSucc)
            {
                //**devchange : uncomment after connect to machine
                ThreadTimer.Add(new System.Threading.Timer(new TimerCallback(Di_Input_read), null, 10, 20)); // reading input connection, 100,10

            }

            if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            {
                btnEditSettings.Enabled = true;
            }
            else if (UIGlobalVariable.currentLoginMode == LoginMode.Engineering.ToString())
            {
                btnEditSettings.Enabled = true;
            }
            else if (UIGlobalVariable.currentLoginMode == LoginMode.Production.ToString())
            {
                btnEditSettings.Enabled = false;
                SeqGlobalClass.laser_bypass = false;
                SeqGlobalClass.grad_verfy_trigger_bypass = false;
                SeqGlobalClass.laser_bypass = false;
                SeqGlobalClass.laser_dummy_run = false;
                SeqGlobalClass.smema_Bypass = false;
                GlobalClass.Scanner_Bypass = false;
                GlobalClass.SFC_PDCA_Bypass = false;
                GlobalClass.Buzzer_Bypass = false;
                GlobalClass.Safety_door_Bypass = false;



            }


            Buzzer_Bypass.Checked = GlobalClass.Buzzer_Bypass;
            Barcode_scanner_bypass.Checked = GlobalClass.Scanner_Bypass;
            SFC_PDCA_Bypass.Checked = GlobalClass.SFC_PDCA_Bypass;
            Safety_door_bypass.Checked = GlobalClass.Safety_door_Bypass;
            //|| (ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_GVS] && ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_LLM]);

            Laser_Bypass.Checked = SeqGlobalClass.laser_bypass;
            Grade_Verify_Bypass.Checked = SeqGlobalClass.grad_verfy_bypass;
            Grade_Verify_trigger_Bypass.Checked = SeqGlobalClass.grad_verfy_trigger_bypass;
            Smema_Bypass.Checked = SeqGlobalClass.smema_Bypass;
            Laser_dummy_run.Checked = SeqGlobalClass.laser_dummy_run;
            //Added 2307
            laserManual.Checked = SeqGlobalClass.laserManualMode;
            manualPass.Checked = SeqGlobalClass.manualPassStation;

            txtIp.Text = ConfigGlobalClass.ip;
            txtLine.Text = ConfigGlobalClass.lineNo;
            txtHost.Text = ConfigGlobalClass.hostName;
            txtStage.Text = ConfigGlobalClass.stageCode;
            txtUrl.Text = ConfigGlobalClass.sfcBaseUrl;
            txtstation.Text = ConfigGlobalClass.sfcStation;

            stopLH.Text = ConfigGlobalClass.stopLH.ToString();
            stopRH.Text = ConfigGlobalClass.stopRH.ToString();
            liftLH.Text = ConfigGlobalClass.liftLH.ToString();
            liftRH.Text = ConfigGlobalClass.liftRH.ToString();
            homeLH.Text = ConfigGlobalClass.homeLH.ToString();
            homeRH.Text = ConfigGlobalClass.homeRH.ToString();
            gradeUP.Text = ConfigGlobalClass.gradeUP.ToString();
            gradeDwn.Text = ConfigGlobalClass.gradeDwn.ToString();
            BarLight_Fume.Text = ConfigGlobalClass.Fume_Barlight.ToString();


            #region Laser Controls

            lasercontrol.Enabled = false;
            btnSaveLaser.Enabled = false;

            chkAllBlk.Checked = SeqGlobalClass.allblk;
            chkblk01.Checked = SeqGlobalClass.blk1;
            chkblk02.Checked = SeqGlobalClass.blk2;
            chkblk03.Checked = SeqGlobalClass.blk3;
            chkblk04.Checked = SeqGlobalClass.blk4;
            chkblk05.Checked = SeqGlobalClass.blk5;
            chkblk06.Checked = SeqGlobalClass.blk6;
            chkblk07.Checked = SeqGlobalClass.blk7;
            chkblk08.Checked = SeqGlobalClass.blk8;

            jobNo.Text = SeqGlobalClass.DMC_Scan_type;


            groupBox3.Enabled = false;
            button6.Enabled = false;
            #endregion



        }
        public static DateTime GetBuildDate()
        {
            string file = Assembly.GetExecutingAssembly().Location;
            return File.GetLastWriteTime(file);
        }

        private void Di_Input_read(object sender)
        {

            try
            {
                if (Di_Input_read_lock == false)
                {
                    Di_Input_read_lock = true;
                    ConfigGlobalClass.DI = ConfigGlobalClass.ComObj.DI_RefreshValue(ConfigGlobalClass.DI.Length, ConfigGlobalClass.InputPortCfg);
                    ConfigGlobalClass.DO = ConfigGlobalClass.ComObj.DO_RefreshValue(ConfigGlobalClass.DO.Length, ConfigGlobalClass.OutputPortCfg);
                    Di_Input_read_lock = false;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Input_read", "Di_Input_read()", "Input_read_Error", ex.ToString());
                Di_Input_read_lock = false;
            }

        }




        public static string[][] Vision_settings = new string[20][];
        public static int Colour = 0;
        public static int OPT_ID = 1;
        public static int CCD_ID = 2;

        public static string[][] Axis_Parameter_settings = new string[20][];
        public static int Card_No = 0;
        public static int Axis_ID = 1;
        public static int Axis_Name = 2;
        public static int Pitch = 3;
        public static int Pulse = 4;
        public static int PPR = 5;
        public static int Acc = 6;
        public static int Deacc = 7;
        public static int Manual_Speed = 8;
        public static int Homing_Speed = 9;

        public void Create_Table_grid_data()
        {
            IP_Details_table.DataSource = GetDataFromHelper.GetDataFromXML(UIGlobalVariable.TCP_IP_Setting_Path);
            Serial_Comm_table.DataSource = GetDataFromHelper.GetDataFromXML(UIGlobalVariable.Serial_Comm_Setting_Path);
            Table_Vision_Settings.DataSource = GetDataFromHelper.GetDataFromXML(UIGlobalVariable.Vision_Setting_Path);
            Axis_Settings.DataSource = GetDataFromHelper.GetDataFromXML(UIGlobalVariable.Axis_Parameter_Setting_Path);
            AE_LIMITS.DataSource = GetDataFromHelper.GetDataFromXML(UIGlobalVariable.AE_Limits_Path_Production);
            CPK_dataGridView2.DataSource = GetDataFromHelper.GetDataFromXML(UIGlobalVariable.AE_Limits_Path_CPK);
            GRR_dataGridView3.DataSource = GetDataFromHelper.GetDataFromXML(UIGlobalVariable.AE_Limits_Path_GRR);
            //Dual lang LocalizeTcpIpGrid();
            IP_Details_table.Refresh();
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            try
            {
                Axis_Settings.Enabled = false;


                Create_Table_grid_data();
                LocalizeTcpHeaders(); // Dual lang 
                LocalizeSerialHeaders();
                LocalizeAxisHeaders();

                //**devchange : uncomment after connect to machine
                InitSourceForInput();
                InitSourceForOutput();
                ReloadUIsettings(UIGlobalVariable.currentLoginMode);


                tabIO.TabPages.Remove(tabPage10);
                tabControlSettings.TabPages.Remove(tabPage3);
                tabControlSettings.TabPages.Remove(Calibration);
                tabControlSettings.TabPages.Remove(tabPage1);

                panel1.Enabled = false;
                button4.Enabled = false;

                //Added 2307
                #region user authrozie
                cmbUserType.SelectedIndex = 0;

                // dataGridView1.DataSource = UIHelper.LoadUsers();
                #endregion

                GlobalClass.b_gHomingDone = false;

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            try
            {
                Axis_Settings.Enabled = true;
                btnSave.Enabled = true;
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            string AxisxmlData = GetGridAsXmlString(Axis_Settings);
            string newAxisData = NormalizeXml(AxisxmlData);
            if (UIGlobalVariable.oldAxisData == newAxisData)
            {
                //MessageBox.Show("No data modified !");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("NoDataModified"),
                    Localization.LocalizationProvider.GetString("Information"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
            //DialogResult result = MessageBox.Show("Do you want to save the Data", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            DialogResult result = MessageBox.Show(
                Localization.LocalizationProvider.GetString("DoYouWantToSaveTheData"),
                Localization.LocalizationProvider.GetString("Confirmation"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                XML.SaveGridToXml(Axis_Settings, UIGlobalVariable.Axis_Parameter_Setting_Path, "Axis_Parameters");
                Axis_Parameter_settings = XML.XML_Data_to_Varaiables_Column_String(UIGlobalVariable.Axis_Parameter_Setting_Path);
                //GlobClass.Write_Parameter_to_Axis();
                ConfigGlobalClass.DIDO.AxisLoad();
                Axis_Settings.Enabled = false;
                AxisData = UIHelper.XmlStringToDataTable(UIGlobalVariable.oldAxisData);
                newAxisDatadt = UIHelper.XmlStringToDataTable(newAxisData);
                UIHelper.LogCsvChanges(AxisData, newAxisDatadt, UIGlobalVariable.Current_Login_User, UIGlobalVariable.Current_Login_Mode, Path.GetFileName(UIGlobalVariable.Axis_Parameter_Setting_Path), UIGlobalVariable.Teach_filepath + "Recipe_Edit_Log.csv");
                AxisData = newAxisDatadt;
                //MessageBox.Show("Axis Parameters  Saved Successfully !");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("AxisParametersSavedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }

        }
        public string GetGridAsXmlString(DataGridView grid)
        {
            StringWriter sw = new StringWriter();
            DataTable dt = (DataTable)grid.DataSource;
            dt.WriteXml(sw);
            return sw.ToString();
        }

        public string NormalizeXml(string xml)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);

            using (StringWriter sw = new StringWriter())
            using (XmlTextWriter xw = new XmlTextWriter(sw))
            {
                xw.Formatting = Formatting.None;
                doc.WriteTo(xw);
                return sw.ToString();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void richTextBox3_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnLoadCell_Start_Click(object sender, EventArgs e)
        {

        }

        private void ChkdCCD1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ChkdCCD5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnEditGeneral_Click(object sender, EventArgs e)
        {

            if (cmbShift.SelectedIndex == -1 || !dtpStartTime.Checked || !dtpEndTime.Checked)
            {
                //MessageBox.Show("please fill the data");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PleaseFillTheData"),
                    Localization.LocalizationProvider.GetString("Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

            }
            cmbShift.Enabled = true;
            dtpEndTime.Enabled = true;
            dtpStartTime.Enabled = true;
        }

        private void btnSaveGeneral_Click(object sender, EventArgs e)
        {
            if (cmbShift.SelectedIndex == -1 || !dtpStartTime.Checked || !dtpEndTime.Checked)
            {
                //MessageBox.Show("please fill the data");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PleaseFillTheData"),
                    Localization.LocalizationProvider.GetString("Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            var shift = cmbShift.SelectedItem.ToString();

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Shift", shift),
                    new SqlParameter("@StartTime", dtpStartTime.Value),
                    new SqlParameter("@EndTime", dtpEndTime.Value)
            };
            var result = SqlUtility.ExecuteNonQueryAsyncNew("SP_UpdateShiftTiming", parameters);
            cmbShift.Enabled = false;
            dtpEndTime.Enabled = false;
            dtpStartTime.Enabled = false;
        }

        private void cmbShift_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            e.DrawBackground();

            string text = string.Empty;
            Brush brush = SystemBrushes.WindowText; // Default system text color

            if (e.Index >= 0)
            {
                text = cb.Items[e.Index].ToString();
                brush = new SolidBrush(cb.ForeColor); // Keep default color
            }
            else if (cb.SelectedIndex == -1)
            {
                text = "-- SELECT MODE --";
                brush = Brushes.White; // Placeholder in white
            }

            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            e.Graphics.DrawString(text, cb.Font, brush, e.Bounds, sf);
            e.DrawFocusRectangle();
        }

        private void btnEditSettings_Click(object sender, EventArgs e)
        {
            try
            {
                grpSystemSettings.Enabled = true;
                grpLaser.Enabled = true;
                IP_Details_table.Enabled = true;
                Serial_Comm_table.Enabled = true;
                groupBox1.Enabled = true;
                btnSaveSettings.Enabled = true;


            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            try
            {


                //GlobalVariable.Operation_Mode = radioButtonProd.Checked ? "Production" :
                //    radioButtondry.Checked ? "Dry" :
                //    radioButtoncpk.Checked ? "CPK" :
                //    radioButtongrr.Checked ? "GRR" :
                //    radioButtonStatic.Checked ? "Static" :
                //    radioButtonDynamic.Checked ? "Dynamic" :
                //    GlobalVariable.Operation_Mode;

                // Assigning based on radio button selection
                //GlobalVariable.g_bMachineMode =
                //      radioButtonProd.Checked ? OperationMode.Production :
                //      radioButtondry.Checked ? OperationMode.DryRun :
                //      radioButtoncpk.Checked ? OperationMode.CPK :
                //      radioButtongrr.Checked ? OperationMode.GRR :
                //      radioButtonStatic.Checked ? OperationMode.Static :
                //      radioButtonDynamic.Checked ? OperationMode.Dynamic :
                //      GlobalVariable.g_bMachineMode;

                var selectedMode =
    radioButtonProd.Checked ? OperationMode.Production :
    radioButtondry.Checked ? OperationMode.DryRun :

    //radioButtoncpk.Checked ? OperationMode.CPK :
    //radioButtongrr.Checked ? OperationMode.GRR :
    //radioButtonStatic.Checked ? OperationMode.Static :
    //radioButtonDynamic.Checked ? OperationMode.Dynamic :
    GlobalClass.g_bMachineMode;

                // check if the selected mode is different
                if (selectedMode != GlobalClass.g_bMachineMode)
                {
                    // Stop the Sequence
                    GlobalAutoSequenceExecutor.Stop();

                    //var result = MessageBox.Show(
                    //    $"Sequence stopped.\nYou need to start again for selected mode: {selectedMode}.\n\nDo you want to continue?",
                    //    "Confirm Mode Change", MessageBoxButtons.YesNo, MessageBoxIcon.Warning
                    var result = MessageBox.Show(
                        string.Format(
                            Localization.LocalizationProvider.GetString("SequenceStoppedNeedToStartAgainForSelectedMode"),
                            selectedMode),
                        Localization.LocalizationProvider.GetString("ConfirmModeChange"),
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        GlobalClass.g_bMachineMode = selectedMode;
                        //MessageBox.Show($"Mode changed to {selectedMode}. Please start the sequence again.",
                        //                "Mode Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MessageBox.Show(
                            string.Format(
                                Localization.LocalizationProvider.GetString("ModeChangedPleaseStartTheSequenceAgain"),
                                selectedMode),
                            Localization.LocalizationProvider.GetString("ModeChanged"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        // revert selection if user cancels
                        RevertModeSelection(GlobalClass.g_bMachineMode);
                    }
                }


                GlobalClass.Safety_door_Bypass = Safety_door_bypass.Checked ? true : false;
                GlobalClass.Scanner_Bypass = Barcode_scanner_bypass.Checked ? true : false;
                GlobalClass.Buzzer_Bypass = Buzzer_Bypass.Checked ? true : false;
                GlobalClass.SFC_PDCA_Bypass = SFC_PDCA_Bypass.Checked ? true : false;

                SeqGlobalClass.laser_bypass = Laser_Bypass.Checked ? true : false;
                SeqGlobalClass.grad_verfy_bypass = Grade_Verify_Bypass.Checked ? true : false;
                SeqGlobalClass.grad_verfy_trigger_bypass = Grade_Verify_trigger_Bypass.Checked ? true : false;
                SeqGlobalClass.smema_Bypass = Smema_Bypass.Checked ? true : false;
                SeqGlobalClass.laser_dummy_run = Laser_dummy_run.Checked ? true : false;
                //Added 2307
                SeqGlobalClass.laserManualMode = laserManual.Checked ? true : false;
                SeqGlobalClass.manualPassStation = manualPass.Checked ? true : false;


                grpSystemSettings.Enabled = false;
                IP_Details_table.Enabled = false;
                Serial_Comm_table.Enabled = false;
                groupBox1.Enabled = false;
                btnSaveSettings.Enabled = false;

                XML.SaveGridToXml1(IP_Details_table, UIGlobalVariable.TCP_IP_Setting_Path, "TCP_IP_Details", "Server");

                XML.SaveGridToXml1(Serial_Comm_table, UIGlobalVariable.Serial_Comm_Setting_Path, "OPT", "COM");
                CsvDataAccess.AuditLog(UIGlobalVariable.currentLoginMode, UIGlobalVariable.currentUserName, $"Setting Page Mode Changed: {selectedMode}", DateTime.Now, ConfigurationManager.AppSettings["LogFilePath"] + @"\AuditLog.csv");
                SaveSystemSettings();

                //if (GlobalClass.Safety_door_Bypass == true)
                //{
                //    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Safety_Bypas_Sig_LLM);
                //    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Safety_Bypas_Sig_GVS); 
                //}

                //else
                //{
                //    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Safety_Bypas_Sig_LLM);
                //    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Safety_Bypas_Sig_GVS); 
                //}

                //MessageBox.Show("Device Settings Saved Successfully !");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("DeviceSettingsSavedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                //Added 2307

                Logger.WriteLog(Logger.LogType.Info, "Settings",
                  "Change Of Settings", $"ManualLaserMode:{SeqGlobalClass.laserManualMode} ManualPassStation:{SeqGlobalClass.manualPassStation} LaserBypass:{SeqGlobalClass.laser_bypass} Grade verifyBypass:{SeqGlobalClass.grad_verfy_trigger_bypass} DummyMode:{SeqGlobalClass.laser_dummy_run} StationPassBypass:{GlobalClass.SFC_PDCA_Bypass}", "");

            }
            catch (Exception)
            {

                throw;
            }
        }

        // NEWLY ADDED BELOW 2 METHODS
        private void LoadSystemSettings()
        {
            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "SystemSettings.xml");

                if (!File.Exists(filePath))
                    return;

                XDocument doc = XDocument.Load(filePath);

                GlobalClass.g_bMachineMode =
                    (OperationMode)Enum.Parse(
                        typeof(OperationMode),
                        doc.Root.Element("MachineMode").Value);

                //GlobalClass.Safety_door_Bypass =
                //    Convert.ToBoolean(doc.Root.Element("SafetyDoorBypass").Value);

                GlobalClass.Scanner_Bypass =
                    Convert.ToBoolean(doc.Root.Element("ScannerBypass").Value);

                GlobalClass.Buzzer_Bypass =
                    Convert.ToBoolean(doc.Root.Element("BuzzerBypass").Value);

                GlobalClass.SFC_PDCA_Bypass =
                    Convert.ToBoolean(doc.Root.Element("SfcPdcaBypass").Value);

                SeqGlobalClass.laser_bypass =
                    Convert.ToBoolean(doc.Root.Element("LaserBypass").Value);

                SeqGlobalClass.grad_verfy_bypass =
                    Convert.ToBoolean(doc.Root.Element("GradeVerifyBypass").Value);

                SeqGlobalClass.grad_verfy_trigger_bypass =
                    Convert.ToBoolean(doc.Root.Element("GradeVerifyTriggerBypass").Value);

                SeqGlobalClass.smema_Bypass =
                    Convert.ToBoolean(doc.Root.Element("SmemaBypass").Value);

                SeqGlobalClass.laser_dummy_run =
                    Convert.ToBoolean(doc.Root.Element("LaserDummyRun").Value);
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Failed to load settings.\n" + ex.Message);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("FailedToLoadSettings") + "\n" + ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SaveSystemSettings()
        {
            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "SystemSettings.xml");

            XDocument doc = new XDocument(
                new XElement("SystemSettings",

                    new XElement("MachineMode",
                        GlobalClass.g_bMachineMode.ToString()),

                    new XElement("SafetyDoorBypass",
                        GlobalClass.Safety_door_Bypass),

                    new XElement("ScannerBypass",
                        GlobalClass.Scanner_Bypass),

                    new XElement("BuzzerBypass",
                        GlobalClass.Buzzer_Bypass),

                    new XElement("SfcPdcaBypass",
                        GlobalClass.SFC_PDCA_Bypass),

                    new XElement("LaserBypass",
                        SeqGlobalClass.laser_bypass),

                    new XElement("GradeVerifyBypass",
                        SeqGlobalClass.grad_verfy_bypass),

                    new XElement("GradeVerifyTriggerBypass",
                        SeqGlobalClass.grad_verfy_trigger_bypass),

                    new XElement("SmemaBypass",
                        SeqGlobalClass.smema_Bypass),

                    new XElement("LaserDummyRun",
                        SeqGlobalClass.laser_dummy_run)
                ));

            doc.Save(filePath);
        }

        private void RevertModeSelection(OperationMode currentMode)
        {
            radioButtonProd.Checked = currentMode == OperationMode.Production;
            radioButtondry.Checked = currentMode == OperationMode.DryRun;
            //radioButtoncpk.Checked = currentMode == OperationMode.CPK;
            //radioButtongrr.Checked = currentMode == OperationMode.GRR;
            //radioButtonStatic.Checked = currentMode == OperationMode.Static;
            //radioButtonDynamic.Checked = currentMode == OperationMode.Dynamic;
        }

        private void btnccd1Browse_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void cmbTestMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnCCD_start_Click(object sender, EventArgs e)
        {
            try
            {


            }
            catch (Exception)
            {

                throw;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void dryrun_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button23_Click(object sender, EventArgs e)
        {
            if (XML.SaveGridToXml(AE_LIMITS, UIGlobalVariable.AE_Limits_Path_Production, "AE_Limits_Production"))
            {
                SFC_PDCA.PDCA_Data_Prodution = XML.PDCA_DATA_TO_VARAIBLES(UIGlobalVariable.AE_Limits_Path_Production); //**msraj
                //MessageBox.Show("PDCA Parameters fro Production Saved Successfully !");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PDCAParametersForProductionSavedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void CPK_Save_Click(object sender, EventArgs e)
        {
            if (XML.SaveGridToXml(CPK_dataGridView2, UIGlobalVariable.AE_Limits_Path_CPK, "AE_Limits_CPK"))
            {
                SFC_PDCA.PDCA_Data_CPK = XML.PDCA_DATA_TO_VARAIBLES(UIGlobalVariable.AE_Limits_Path_CPK); //**msraj
                //MessageBox.Show("PDCA Parameters for CPK Saved Successfully !");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PDCAParametersForCPKSavedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void button31_Click(object sender, EventArgs e)
        {
            if (XML.SaveGridToXml(GRR_dataGridView3, UIGlobalVariable.AE_Limits_Path_GRR, "AE_Limits_GRR"))
            {
                SFC_PDCA.PDCA_DATA_GRR = XML.PDCA_DATA_TO_VARAIBLES(UIGlobalVariable.AE_Limits_Path_GRR); //**msraj
                //MessageBox.Show("PDCA Parameters for GRR Saved Successfully !");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PDCAParametersForGRRSavedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (XML.SaveGridToXml(Table_Vision_Settings, UIGlobalVariable.Vision_Setting_Path, "Vision_Settings"))
            {
                Vision_settings = XML.XML_Data_to_Varaiables_Row(UIGlobalVariable.Vision_Setting_Path);
                //MessageBox.Show("Vision Settings Saved Successfully !");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("VisionSettingsSavedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            button1.Enabled = false;
            Table_Vision_Settings.Enabled = false;
        }

        private void Add_Click(object sender, EventArgs e)
        {

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            //**devchange: uncomment below methods after connected to machine
            UpdateInputGridStatus();
            UpdateOutputGridStatus();
            //ReadAIValue();
            //GridView.Analog_Input_Status(GlobalClass.Analog_Input_Names, dgvAI, GlobalClass.AI);

        }
        public static void ReadAIValue()
        {
            try
            {
                ConfigGlobalClass.ComObj.RefreshAISetup(true);
                ConfigGlobalClass.AI = ConfigGlobalClass.ComObj.RefreshAIvalues();
            }
            catch (Exception ex)
            {

            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void IP_Details_table_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Right)
            //{
            //    IP_Details_table.Rows[e.RowIndex].Selected = true;
            //    contextMenuStrip1.Show(IP_Details_table, IP_Details_table.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true).Location);

            //}
        }
        private void Serial_Comm_table_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Right)
            //{
            //    Serial_Comm_table.Rows[e.RowIndex].Selected = true;
            //    contextMenuStrip1.Show(Serial_Comm_table, Serial_Comm_table.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true).Location);

            //}
        }

        private void Axis_Settings_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Right)
            //{
            //    Axis_Settings.Rows[e.RowIndex].Selected = true;
            //    contextMenuStrip1.Show(Axis_Settings, Axis_Settings.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true).Location);

            //}
        }

        private void Table_Vision_Settings_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Right)
            //{
            //    Table_Vision_Settings.Rows[e.RowIndex].Selected = true;
            //    contextMenuStrip1.Show(Table_Vision_Settings, Table_Vision_Settings.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true).Location);

            //}
        }

        private void contextMenuStrip2_Opening(object sender, CancelEventArgs e)
        {

        }

        private void Add_Click_1(object sender, EventArgs e)
        {
            if (tabControlSettings.SelectedIndex == 1)
            {
                if (tabConnectionDetails.SelectedIndex == 0)
                {
                    IP_Details_table.Rows.Add();
                }
                else if (tabConnectionDetails.SelectedIndex == 1)
                {
                    Serial_Comm_table.Rows.Add();
                }

            }
            else if (tabControlSettings.SelectedIndex == 3)
            {
                Axis_Settings.Rows.Add();
            }
            else if (tabControlSettings.SelectedIndex == 4)
            {
                Table_Vision_Settings.Rows.Add();
            }
            else if (tabControlSettings.SelectedIndex == 5)
            {
                if (tabControl5.SelectedIndex == 0)
                {
                    AE_LIMITS.Rows.Add();
                }
                else if (tabControl5.SelectedIndex == 1)
                {
                    CPK_dataGridView2.Rows.Add();
                }
                else if (tabControl5.SelectedIndex == 2)
                {
                    GRR_dataGridView3.Rows.Add();
                }
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {

            if (tabControlSettings.SelectedIndex == 1)
            {

                if (tabConnectionDetails.SelectedIndex == 0)
                {
                    IP_Details_table.Rows.RemoveAt(IP_Details_table.CurrentRow.Index);
                }
                else if (tabConnectionDetails.SelectedIndex == 1)
                {
                    Serial_Comm_table.Rows.RemoveAt(Serial_Comm_table.CurrentRow.Index);
                }

            }
            else if (tabControlSettings.SelectedIndex == 3)
            {
                Axis_Settings.Rows.RemoveAt(Axis_Settings.CurrentRow.Index);

            }
            else if (tabControlSettings.SelectedIndex == 4)
            {
                Table_Vision_Settings.Rows.RemoveAt(Table_Vision_Settings.CurrentRow.Index);

            }
            else if (tabControlSettings.SelectedIndex == 5)
            {
                if (tabControl5.SelectedIndex == 0)
                {
                    AE_LIMITS.Rows.RemoveAt(AE_LIMITS.CurrentRow.Index);
                }
                else if (tabControl5.SelectedIndex == 1)
                {
                    CPK_dataGridView2.Rows.RemoveAt(CPK_dataGridView2.CurrentRow.Index);
                }
                else if (tabControl5.SelectedIndex == 2)
                {
                    GRR_dataGridView3.Rows.RemoveAt(GRR_dataGridView3.CurrentRow.Index);
                }
            }

        }

        private void grpSystemSettings_Enter(object sender, EventArgs e)
        {

        }

        private void Axis_Config_MouseClick(object sender, MouseEventArgs e)
        {

        }




        private void txtSearchForOutput_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter(txtSearchForOutput.Text, DGV_Output1);

        }

        private void txtSearchForInput_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter(txtSearchForInput.Text, DGV_Input1);

        }


        private void ApplySearchFilter(string term, DataGridView data)
        {
            foreach (DataGridViewRow row in data.Rows)
            {
                bool visible = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null &&
                        cell.Value.ToString().IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        visible = true;
                        break;
                    }
                }
                row.Visible = visible;
            }
        }
        #region custom properties
        private string input_start = "start";
        [Browsable(true)]
        [Description("The first io name displayed, the default is 'Start'"), Category("Custom control properties"), DisplayName("The first input enumeration name displayed in the current table")]
        public string Input_start
        {
            set
            {
                input_start = value;
                if (input_start == "End")
                {
                    input_start = "Start";
                }
            }
            get { return input_start; }
        }
        private string input_stop = "End";
        [Browsable(true)]
        [Description("The last io name displayed, the default is 'end'"), Category("Custom control properties"), DisplayName("The last input enumeration name displayed in the current table")]
        public string Input_stop
        {

            set
            {
                input_stop = value;
                if (input_stop == "start")
                {
                    input_stop = "End";
                }
            }
            get { return input_stop; }
        }
        #endregion
        public void InitSourceForInput()
        {
            UIGlobalVariable.lst_Input.Clear();
            signal_on = Image.FromFile(@"ICO\signal_on.png");
            signal_off = Image.FromFile(@"ICO\signal_off.png");

            if (DIDO.g_lstInput.Count > 0)
            {
                #region Press in the point that needs to be displayed
                int index_start = 0, index_stop = 0, lenth = 0;
                EInput eInput_start, eInput_stop;
                if (input_start != "start")
                {
                    Enum.TryParse<EInput>(input_start, out eInput_start);
                    index_start = (int)eInput_start;
                }
                Enum.TryParse<EInput>(input_stop, out eInput_stop);
                index_stop = (int)eInput_stop;
                if (input_stop == "End")
                {
                    index_stop = index_stop - 1;
                }
                lenth = index_stop - index_start + 1;
                for (int i = 0; i < lenth; i++)
                {
                    UIGlobalVariable.lst_Input.Add(DIDO.g_lstInput[index_start + i]);
                }
                #endregion

                #region adding input to gridview
                for (int i = 0; i < (UIGlobalVariable.lst_Input.Count); i++)
                {
                    int firstIndex = i;
                    int rowIndex = DGV_Input1.Rows.Add();
                    DataGridViewRow row = DGV_Input1.Rows[rowIndex];
                    row.Cells["InOnOff"].Value = (firstIndex < ConfigGlobalClass.DI.Length && ConfigGlobalClass.DI[firstIndex])
                        ? signal_on
                        : signal_off;
                   // row.Cells["InputName"].Value = LANG.TL_MessageBox(UIGlobalVariable.lst_Input[firstIndex].BitName);
                    //cmd
                     row.Cells["InputName"].Value = Localization.LocalizationProvider.GetString(UIGlobalVariable.lst_Input[firstIndex].BitName);

                }
                #endregion
                timer1.Start();
            }
        }
        List<CardDLL.IOutput> lst_Output = new List<CardDLL.IOutput>();
        public void InitSourceForOutput()
        {
            if (DIDO.g_lstOutput.Count > 0)
            {
                #region Press in the point that needs to be displayed
                int index_start = 0, index_stop = 0, lenth = 0;
                EOutput eInput_start, eInput_stop;
                if (input_start != "Start")
                {
                    Enum.TryParse<EOutput>(input_start, out eInput_start);
                    index_start = (int)eInput_start;
                }
                Enum.TryParse<EOutput>(input_stop, out eInput_stop);
                index_stop = (int)eInput_stop;
                if (input_stop == "End")
                {
                    index_stop = index_stop - 1;
                }
                lenth = index_stop - index_start + 1;
                for (int i = 0; i < lenth; i++)
                {
                    lst_Output.Add(DIDO.g_lstOutput[index_start + i]);
                }
                for (int i = 0; i < lst_Output.Count(); i++)
                {
                    DataGridViewRow dataGridViewRow = new DataGridViewRow();

                    int index = DGV_Output1.Rows.Add(dataGridViewRow);

                    DGV_Output1.Rows[index].Cells[0].Tag = i + index_start;
                    //cmd
                    DGV_Output1.Rows[index].Cells[1].Value = Localization.LocalizationProvider.GetString(lst_Output[i].BitName);
                   
                    //DGV_Output1.Rows[index].Cells[1].Value = "abc" + LANG.TL_MessageBox(lst_Output[i].BitName);
                    ////DGV_Output1.Rows[index].Cells[0].ReadOnly = !lstOutputConfig[i].enable;

                    if (ConfigGlobalClass.lstOutputConfig[i].enable)
                    {
                        DGV_Output1.Rows[index].DefaultCellStyle.BackColor = Color.White;
                        DGV_Output1.Rows[index].DefaultCellStyle.ForeColor = Color.Black;
                    }
                    else
                    {
                        DGV_Output1.Rows[index].DefaultCellStyle.BackColor = Color.LightGray;
                        DGV_Output1.Rows[index].DefaultCellStyle.ForeColor = Color.DarkGray;
                    }

                }
                for (int i = 0; i < lenth; i++)
                {

                }

                timer2.Start();
                #endregion
            }
        }



        private void UpdateInputGridStatus()
        {

            for (int i = 0; i < ConfigGlobalClass.DI.Length; i++)
            {
                DGV_Input1.Rows[i].Cells[0].Value = ConfigGlobalClass.DI[i] ? signal_on : signal_off;
                //DGV_Input1.Rows[i].Cells[1].Value = LANG.TL_MessageBox(UIGlobalVariable.lst_Input[i].BitName);
                //cmd
                 DGV_Input1.Rows[i].Cells[1].Value = Localization.LocalizationProvider.GetString(UIGlobalVariable.lst_Input[i].BitName);

            }
        }


        private void UpdateOutputGridStatus()
        {

            //GlobalVariable.DO = dc.DO_RefreshValue();
            for (int i = 0; i < ConfigGlobalClass.DO.Length; i++)
            {
                DGV_Output1.Rows[i].Cells[0].Style.BackColor = ConfigGlobalClass.DO[i] ? Color.Lime : Color.LightGray;
                // DGV_Output1.Rows[i].Cells[1].Value = LANG.TL_MessageBox(lst_Output[i].BitName);
                //cmd
                 DGV_Output1.Rows[i].Cells[1].Value = Localization.LocalizationProvider.GetString(lst_Output[i].BitName);

            }
        }


        private void DGV_Output1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 0)
                {
                    if (DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag != null)
                    {
                        var index = (int)DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag;
                        if (!ConfigGlobalClass.lstOutputConfig[index].enable)
                        {
                            DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = false;
                            return;
                        }
                        if ((DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor == Color.Lime)) // || (DGV_Output.Rows[e.RowIndex].Cells[2].Style.BackColor == Color.Lime))
                        {
                            bool Rtn_OutPutOn = ConfigGlobalClass.DIDO.WriteOPS(false, index);
                            if (Rtn_OutPutOn)
                            {
                                DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.LightGray;
                            }
                            else
                                DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.Lime;
                        }
                        else
                        {
                            bool Rtn_OutPutOn = ConfigGlobalClass.DIDO.WriteOPS(true, index);
                            Rtn_OutPutOn = true; // make it true for showing click
                            if (Rtn_OutPutOn)
                            {
                                DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.Lime;
                            }
                            else
                                DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.LightGray;
                        }
                        DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = false;

                        //  DGV_Output1.CurrentCell = DGV_Output1.Rows[e.RowIndex].Cells[e.ColumnIndex + 1];
                    }
                }
                //DGV_Output1.ClearSelection();

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void IP_Details_table_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (IP_Details_table.CurrentCell.ColumnIndex == 0)
            {
                IP_Details_table.Columns[0].ReadOnly = true;
                return;
            }

            if (IP_Details_table.CurrentCell.ColumnIndex == 1 || IP_Details_table.CurrentCell.ColumnIndex == 2)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= TextBox_KeyPress_AllowOnlyNumbersAndDot;
                    tb.KeyPress += TextBox_KeyPress_AllowOnlyNumbersAndDot;
                }
            }
        }

        //private void TextBox_KeyPress_AllowOnlyNumbersAndDot(object sender, KeyPressEventArgs e)
        //{
        //    if (Serial_Comm_table.CurrentCell.ColumnIndex == 1 || Serial_Comm_table.CurrentCell.ColumnIndex == 2 ||
        //        IP_Details_table.CurrentCell.ColumnIndex == 1 || IP_Details_table.CurrentCell.ColumnIndex == 2)

        //    {
        //        if (!char.IsControl(e.KeyChar) &&
        //            !char.IsDigit(e.KeyChar) &&
        //            e.KeyChar != '.')
        //        {
        //            e.Handled = true;
        //        }
        //    }
        //    else if (Axis_Settings.CurrentCell.ColumnIndex != 2 || Table_Vision_Settings.CurrentCell.ColumnIndex == 1)
        //    {
        //        if (!char.IsControl(e.KeyChar) &&
        //            !char.IsDigit(e.KeyChar))
        //        {
        //            e.Handled = true;
        //        }
        //    }
        //}
        private void TextBox_KeyPress_AllowOnlyNumbersAndDot(object sender, KeyPressEventArgs e)
        {
            // Check Serial_Comm_table
            if (Serial_Comm_table.CurrentCell != null &&
                (Serial_Comm_table.CurrentCell.ColumnIndex == 1 ||
                 Serial_Comm_table.CurrentCell.ColumnIndex == 2))
            {
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsDigit(e.KeyChar) &&
                    e.KeyChar != '.')
                {
                    e.Handled = true;
                }
                return;
            }

            // Check IP_Details_table
            if (IP_Details_table.CurrentCell != null &&
                (IP_Details_table.CurrentCell.ColumnIndex == 1 ||
                 IP_Details_table.CurrentCell.ColumnIndex == 2))
            {
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsDigit(e.KeyChar) &&
                    e.KeyChar != '.')
                {
                    e.Handled = true;
                }
                return;
            }

            // Check Axis_Settings
            if (Axis_Settings.CurrentCell != null &&
                Axis_Settings.CurrentCell.ColumnIndex != 2)
            {
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsDigit(e.KeyChar))
                {
                    //  e.Handled = true;
                }
                return;
            }

            // Check Table_Vision_Settings
            if (Table_Vision_Settings.CurrentCell != null &&
                Table_Vision_Settings.CurrentCell.ColumnIndex == 1)
            {
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                return;
            }
            if (Table_Vision_Settings.CurrentCell != null &&
                Table_Vision_Settings.CurrentCell.ColumnIndex == 0)
            {
                if (!char.IsControl(e.KeyChar) &&
                    !char.IsLetter(e.KeyChar))
                {
                    e.Handled = true;
                }
                return;
            }
        }

        private void Serial_Comm_table_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {

            int ColumnIndex = Serial_Comm_table.CurrentCell.ColumnIndex;
            if (ColumnIndex == 0)
            {
                Serial_Comm_table.Columns[0].ReadOnly = true;
                return;
            }
            if (ColumnIndex == 1 || ColumnIndex == 2)
            {
                TextBox tb = e.Control as TextBox;

                if (tb != null)
                {
                    tb.KeyPress -= TextBox_KeyPress_AllowOnlyNumbersAndDot;
                    tb.KeyPress += TextBox_KeyPress_AllowOnlyNumbersAndDot;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            Table_Vision_Settings.Enabled = true;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            button23.Enabled = true;
        }

        private void Axis_Settings_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            int ColumnIndex = Axis_Settings.CurrentCell.ColumnIndex;

            if (ColumnIndex == 2)
            {
                Axis_Settings.Columns[2].ReadOnly = true;
                return;
            }
            //if (ColumnIndex == 1 || ColumnIndex == 2)
            {
                TextBox tb = e.Control as TextBox;

                if (tb != null)
                {
                    tb.ContextMenu = new ContextMenu();
                    tb.KeyPress -= TextBox_KeyPress_AllowOnlyNumbersAndDot;
                    tb.KeyPress += TextBox_KeyPress_AllowOnlyNumbersAndDot;
                    tb.KeyDown -= Axis_Settings_KeyDown;
                    tb.KeyDown += Axis_Settings_KeyDown;

                }
            }
        }

        private void Axis_Settings_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            }
        }

        private void radioButtonProd_CheckedChanged(object sender, EventArgs e)
        {
            //if (radioButtonProd.Checked)
            //{
            //    SFC_PDCA_Bypass.Checked = false;
            //    SFC_PDCA_Bypass.Enabled = false;
            //}
            //else
            //{
            //    SFC_PDCA_Bypass.Enabled = true;
            //}
        }


        public void UpdateMachineValues()
        {
            string filepath = ConfigGlobalClass.machinesettingsPath;
            XDocument doc = XDocument.Load(filepath);

            if (doc != null)
            {
                doc.Root.Element("SfcIP").Value = txtIp.Text;
                doc.Root.Element("BaseUrl").Value = txtUrl.Text;
                doc.Root.Element("HostName").Value = txtHost.Text;
                doc.Root.Element("StationName").Value = txtstation.Text;
                doc.Root.Element("StageCode").Value = txtStage.Text;
                doc.Root.Element("LineNo").Value = txtLine.Text;
            }
            doc.Save(filepath);
        }

        public void UpdateDelayValues()
        {
            string filepath = ConfigGlobalClass.delaysettingsPath;
            XDocument doc = XDocument.Load(filepath);

            if (doc != null)
            {
                doc.Root.Element("StopLH").Value = stopLH.Text;
                doc.Root.Element("StopRH").Value = stopRH.Text;
                doc.Root.Element("LiftLH").Value = liftLH.Text;
                doc.Root.Element("LiftRH").Value = liftRH.Text;
                doc.Root.Element("HomeLH").Value = homeLH.Text;
                doc.Root.Element("HomeRH").Value = homeRH.Text;
                doc.Root.Element("GradeUP").Value = gradeUP.Text;
                doc.Root.Element("GradeDwn").Value = gradeDwn.Text;
                doc.Root.Element("BarLight").Value = BarLight_Fume.Text; //Added 2307
            }
            doc.Save(filepath);
        }

        public void UpdateMachineSettings()
        {
            txtIp.Text = ConfigGlobalClass.ip;
            txtLine.Text = ConfigGlobalClass.lineNo;
            txtHost.Text = ConfigGlobalClass.hostName;
            txtStage.Text = ConfigGlobalClass.stageCode;
            txtUrl.Text = ConfigGlobalClass.sfcBaseUrl;
        }


        private void Table_Vision_Settings_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            int ColumnIndex = Table_Vision_Settings.CurrentCell.ColumnIndex;
            if (ColumnIndex == 1 || ColumnIndex == 2)
            {
                TextBox tb = e.Control as TextBox;

                if (tb != null)
                {
                    tb.KeyPress -= TextBox_KeyPress_AllowOnlyNumbersAndDot;
                    tb.KeyPress += TextBox_KeyPress_AllowOnlyNumbersAndDot;
                }
            }
            if (ColumnIndex == 0)
            {
                TextBox tb = e.Control as TextBox;

                if (tb != null)
                {
                    tb.KeyPress -= TextBox_KeyPress_AllowOnlyNumbersAndDot;
                    tb.KeyPress += TextBox_KeyPress_AllowOnlyNumbersAndDot;
                }
            }
        }

        private void Laser_dummy_run_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Laser_Bypass_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            panel1.Enabled = true;
            button4.Enabled = true;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            panel1.Enabled = false;
            button4.Enabled = false;
            UpdateMachineValues();
            SFCSMethod.LoadMachineValues();
            txtIp.Text = ConfigGlobalClass.ip;
            txtLine.Text = ConfigGlobalClass.lineNo;
            txtHost.Text = ConfigGlobalClass.hostName;
            txtStage.Text = ConfigGlobalClass.stageCode;
            txtUrl.Text = ConfigGlobalClass.sfcBaseUrl;
            txtstation.Text = ConfigGlobalClass.sfcStation;

            //MessageBox.Show("Details Updated Successfully");
            MessageBox.Show(
                Localization.LocalizationProvider.GetString("DetailsUpdatedSuccessfully"),
                Localization.LocalizationProvider.GetString("Success"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnEditLaser_Click(object sender, EventArgs e)
        {
            lasercontrol.Enabled = true;
            btnSaveLaser.Enabled = true;
        }

        private async void btnSaveLaser_Click(object sender, EventArgs e)
        {
            SeqGlobalClass.allblk = chkAllBlk.Checked;
            SeqGlobalClass.blk1 = chkblk01.Checked;
            SeqGlobalClass.blk2 = chkblk02.Checked;
            SeqGlobalClass.blk3 = chkblk03.Checked;
            SeqGlobalClass.blk4 = chkblk04.Checked;
            SeqGlobalClass.blk5 = chkblk05.Checked;
            SeqGlobalClass.blk6 = chkblk06.Checked;
            SeqGlobalClass.blk7 = chkblk07.Checked;
            SeqGlobalClass.blk8 = chkblk08.Checked;

            SeqGlobalClass.DMC_Scan_type = jobNo.Text;

            lasercontrol.Enabled = false;
            btnSaveLaser.Enabled = false;

            await SeqGlobalClass.Set_Laser_Prg_noAsync();
        }

        private void chkAllBlk_CheckedChanged(object sender, EventArgs e)
        {
            bool isAllChecked = chkAllBlk.Checked;

            chkblk01.Enabled = !isAllChecked;
            chkblk02.Enabled = !isAllChecked;
            chkblk03.Enabled = !isAllChecked;
            chkblk04.Enabled = !isAllChecked;
            chkblk05.Enabled = !isAllChecked;
            chkblk06.Enabled = !isAllChecked;
            chkblk07.Enabled = !isAllChecked;
            chkblk08.Enabled = !isAllChecked;

            if (isAllChecked)
            {
                chkblk01.Checked = false;
                chkblk02.Checked = false;
                chkblk03.Checked = false;
                chkblk04.Checked = false;
                chkblk05.Checked = false;
                chkblk06.Checked = false;
                chkblk07.Checked = false;
                chkblk08.Checked = false;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            groupBox3.Enabled = true;
            button6.Enabled = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            groupBox3.Enabled = false;
            button6.Enabled = false;

            UpdateDelayValues();
            SFCSMethod.LoadDelayValues();
            stopLH.Text = ConfigGlobalClass.stopLH.ToString();
            stopRH.Text = ConfigGlobalClass.stopRH.ToString();
            liftLH.Text = ConfigGlobalClass.liftLH.ToString();
            liftRH.Text = ConfigGlobalClass.liftRH.ToString();
            homeLH.Text = ConfigGlobalClass.homeLH.ToString();
            homeRH.Text = ConfigGlobalClass.homeRH.ToString();
            gradeUP.Text = ConfigGlobalClass.gradeUP.ToString();
            gradeDwn.Text = ConfigGlobalClass.gradeDwn.ToString();

            //MessageBox.Show("Details Updated Successfully");
            MessageBox.Show(
                Localization.LocalizationProvider.GetString("DetailsUpdatedSuccessfully"),
                Localization.LocalizationProvider.GetString("Success"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //Added 2307
        private void button7_Click(object sender, EventArgs e)
        {
            bool result = UIHelper.AddUser(txtUserName.Text, txtPassword.Text, cmbUserType.Text);

            if (result)
            {
                //MessageBox.Show("User Added Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("UserAddedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Information"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                //  dataGridView1.DataSource = UIHelper.LoadUsers();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (UIHelper.UpdateUser(Convert.ToInt32(userIdtxt.Text), txtPassword.Text, cmbUserType.Text))
            {
                //MessageBox.Show("User Updated Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("UserUpdatedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Information"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                //   dataGridView1.DataSource = UIHelper.LoadUsers();
                txtUserName.Text = "";
                cmbUserType.SelectedIndex = 0;
                txtPassword.Text = "";
                txtRePassword.Text = "";
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            userIdtxt.Text = dataGridView1.Rows[e.RowIndex].Cells["Id"].Value.ToString();

            txtUserName.Text = dataGridView1.Rows[e.RowIndex].Cells["UserName"].Value.ToString();
            cmbUserType.Text = dataGridView1.Rows[e.RowIndex].Cells["UserType"].Value.ToString();
            txtPassword.Text = "";
            txtRePassword.Text = "";

            txtUserName.Enabled = false;
            txtPassword.Enabled = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            bool result = UIHelper.DeleteUser(Convert.ToInt32(userIdtxt.Text));

            if (result)
            {
                //MessageBox.Show("User Deleted Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("UserDeletedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Information"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                // dataGridView1.DataSource = UIHelper.LoadUsers();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            userIdtxt.Text = "";
            txtUserName.Text = "";
            cmbUserType.SelectedIndex = 0;
            txtPassword.Text = "";
            txtRePassword.Text = "";
            txtUserName.Enabled = true;
            txtPassword.Enabled = true;

            //MessageBox.Show("Data Cleared", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MessageBox.Show(
                Localization.LocalizationProvider.GetString("DataCleared"),
                Localization.LocalizationProvider.GetString("Information"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            // dataGridView1.DataSource = UIHelper.LoadUsers();
        }

        private void laserManual_Click(object sender, EventArgs e)
        {
            if (laserManual.Checked)
            {
                using (UserAuthorizationForm auth = new UserAuthorizationForm())
                {
                    if (auth.ShowDialog(this) == DialogResult.OK)
                    {
                        UserInfo currentUser = auth.LoggedInUser;
                        //MessageBox.Show($"Authorized by: {currentUser.UserName}");
                        MessageBox.Show(
                            string.Format(
                                Localization.LocalizationProvider.GetString("AuthorizedBy"),
                                currentUser.UserName),
                            Localization.LocalizationProvider.GetString("Information"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        Logger.WriteLog(Logger.LogType.Info, "Settings", "Change Of Settings", $"Manual Laser Trigger Enabled by {currentUser.UserName}", "");
                    }
                    else
                    {
                        laserManual.Checked = false;
                    }
                }
            }


        }

        private void manualPass_Click(object sender, EventArgs e)
        {
            if (manualPass.Checked)
            {
                using (UserAuthorizationForm auth = new UserAuthorizationForm())
                {
                    if (auth.ShowDialog(this) == DialogResult.OK)
                    {
                        UserInfo currentUser = auth.LoggedInUser;
                        //MessageBox.Show($"Authorized by: {currentUser.UserName}");
                        MessageBox.Show(
                            string.Format(
                                Localization.LocalizationProvider.GetString("AuthorizedBy"),
                                currentUser.UserName),
                            Localization.LocalizationProvider.GetString("Information"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        Logger.WriteLog(Logger.LogType.Info, "Settings", "Change Of Settings", $"Manual Passing Enabled by {currentUser.UserName}", "");
                    }
                    else
                    {
                        manualPass.Checked = false;
                    }
                }
            }
        }

        private void tabControlSettings_SelectedIndexChanged(object sender, EventArgs e)
        {

            //Safety_door_bypass.Checked = GlobalClass.Safety_door_Bypass || (ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_GVS] &&
            //    ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_LLM]);
            if (tabControlSettings.SelectedIndex == 6)
            {
                //using (UserAuthorizationForm auth = new UserAuthorizationForm())
                //{
                //    if (auth.ShowDialog(this) == DialogResult.OK)
                //    {
                //        UserInfo currentUser = auth.LoggedInUser;

                //        if (currentUser.UserType == "Admin")
                //        {
                //            MessageBox.Show($"Authorized User: {currentUser.UserName}");
                panelBorder.Visible = true;
                panelGrid.Visible = true;

                //        }
                //        else
                //        {
                //            MessageBox.Show($"Not Authorized User: {currentUser.UserName}");
                //            panelBorder.Visible = false;
                //            panelGrid.Visible = false;
                //        }
                //    }
                //    else
                //    {
                //        panelBorder.Visible = false;
                //        panelGrid.Visible = false;
                //    }
                //}
            }

        }
        //
        public void ReloadUIsettings(string currentLoginMode)
        {
            if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            {
                btnEditSettings.Enabled = true;
            }
            else if (UIGlobalVariable.currentLoginMode == LoginMode.Engineering.ToString())
            {
                btnEditSettings.Enabled = true;
                SeqGlobalClass.laser_dummy_run = false;
                Laser_dummy_run.Visible = false;

            }
            else if (UIGlobalVariable.currentLoginMode == LoginMode.Production.ToString())
            {
                btnEditSettings.Enabled = false;

            }
        }

        //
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
                        //ApplyChineseFont(page);
                    }
                }
                if (c.HasChildren)
                    FixTabPages(c);
            }
        }

        //
        // ✅ Alarm tab implementation (FINAL FIXED VERSION)
        //

        private readonly Dictionary<string, string> languageColumnMap =
            new Dictionary<string, string>()
        {
    { "English", "AlarmDescription_EN" },
    { "Chinese", "AlarmDescription_ZH" },
    { "Japanese", "AlarmDescription_JA" },
    { "German", "AlarmDescription_DE" }
        };

        private void CreateAlarmInfoTab()
        {
            try
            {
                tabAlarmInfo = new TabPage("Alarm Info");
                tabAlarmInfo.BackColor = Color.White;

                Panel toolbarPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 50,
                    BackColor = Color.FromArgb(245, 245, 245),
                    Padding = new Padding(10, 8, 10, 8)
                };

                FlowLayoutPanel toolbarFlow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    AutoSize = false
                };

                // Language dropdown
                cmbAlarmLanguage = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(12, 12),
                    Size = new Size(160, 24)
                };
                cmbAlarmLanguage.Items.AddRange(new object[] { "English", "Chinese", "Japanese", "German" });
                cmbAlarmLanguage.SelectedIndex = 0; // ✅ default English
                cmbAlarmLanguage.SelectedIndexChanged += cmbAlarmLanguage_SelectedIndexChanged;
                toolbarFlow.Controls.Add(cmbAlarmLanguage);

                // Buttons
                btnAlarmAdd = new Button { Text = "Add", Location = new Point(190, 8), Size = new Size(80, 28) };
                btnAlarmEdit = new Button { Text = "Edit", Location = new Point(280, 8), Size = new Size(80, 28) };
                btnAlarmDelete = new Button { Text = "Delete", Location = new Point(370, 8), Size = new Size(80, 28) };
                btnAlarmSave = new Button { Text = "Save", Location = new Point(460, 8), Size = new Size(80, 28), Enabled = false };

                btnAlarmAdd.Click += BtnAlarmAdd_Click;
                btnAlarmEdit.Click += BtnAlarmEdit_Click;
                btnAlarmDelete.Click += BtnAlarmDelete_Click;
                btnAlarmSave.Click += BtnAlarmSave_Click;

                toolbarFlow.Controls.AddRange(new Control[] { btnAlarmAdd, btnAlarmEdit, btnAlarmDelete, btnAlarmSave });

                toolbarPanel.Controls.Add(toolbarFlow);

                // Grid
                dgvAlarmInfo = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                    RowHeadersVisible = false,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = true,
                    ScrollBars = ScrollBars.Both,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false
                };
                tabAlarmInfo.Controls.Add(dgvAlarmInfo);
                tabAlarmInfo.Controls.Add(toolbarPanel);

                tabControlSettings.TabPages.Add(tabAlarmInfo);
                tabControlSettings.Dock = DockStyle.Fill;
                LoadAlarmCsv("English");
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show(
                    ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbAlarmLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyLanguageColumnFilter(cmbAlarmLanguage.SelectedItem.ToString());
        }

        //
        // ADD ROW
        //
        private void BtnAlarmAdd_Click(object sender, EventArgs e)
        {
            if (dgvAlarmInfo.DataSource is DataTable dt)
            {
                dgvAlarmInfo.ReadOnly = false;

                var row = dt.NewRow();

                row["ErrorDescription"] = "";
                row["AlarmCode"] = "";
                row["Error Description (English)"] = "";
                row["Error Description (Chinese)"] = "";
                row["Error Description (Japanese)"] = "";
                row["Error Description (German)"] = "";
                row["LocalAlarmCode"] = "";
                row["AlarmEnum"] = "";

                dt.Rows.Add(row);

                dgvAlarmInfo.CurrentCell = dgvAlarmInfo.Rows[dgvAlarmInfo.Rows.Count - 1].Cells[0];
                dgvAlarmInfo.BeginEdit(true);

                btnAlarmSave.Enabled = true;
            }
        }
        //
        //  EDIT
        //
        private void BtnAlarmEdit_Click(object sender, EventArgs e)
        {
            dgvAlarmInfo.ReadOnly = false;
            btnAlarmSave.Enabled = true;
        }

        //
        //  DELETE
        //
        private void BtnAlarmDelete_Click(object sender, EventArgs e)
        {
            if (dgvAlarmInfo.CurrentRow != null && !dgvAlarmInfo.CurrentRow.IsNewRow)
            {
                dgvAlarmInfo.ReadOnly = false;

                dgvAlarmInfo.Rows.RemoveAt(dgvAlarmInfo.CurrentRow.Index);

                btnAlarmSave.Enabled = true;
            }
        }

        //
        // SAVE CSV (FULL DATA SAFE)
        //
        private void BtnAlarmSave_Click(object sender, EventArgs e)
        {
            SaveAlarmCsv();

            dgvAlarmInfo.ReadOnly = true;
            btnAlarmSave.Enabled = false;

            //MessageBox.Show("Saved successfully");
            MessageBox.Show(
                Localization.LocalizationProvider.GetString("SavedSuccessfully"),
                Localization.LocalizationProvider.GetString("Success"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void SaveAlarmCsv()
        {
            if (!(dgvAlarmInfo.DataSource is DataTable dt)) return;

            List<string> lines = new List<string>();

            // header
            var headers = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName);
            lines.Add(string.Join(",", headers));

            // rows
            foreach (DataRow row in dt.Rows)
            {
                var fields = row.ItemArray.Select(v => EscapeCsv(v?.ToString()));
                lines.Add(string.Join(",", fields));
            }

            File.WriteAllLines(alarmFilePath, lines, Encoding.UTF8);
        }

        //
        // ✅ CSV Helper
        //
        private static string EscapeCsv(string value)
        {
            if (value == null) return "";

            if (value.Contains(",") || value.Contains("\""))
                return "\"" + value.Replace("\"", "\"\"") + "\"";

            return value;
        }

        //
        // ✅ LOAD CSV
        //
        private void LoadAlarmCsv(string language)
        {
            try
            {
                if (!File.Exists(alarmFilePath))
                {
                    //MessageBox.Show("Alarm file not found");
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("AlarmFileNotFound"),
                        Localization.LocalizationProvider.GetString("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                var lines = File.ReadAllLines(alarmFilePath);

                DataTable dt = new DataTable();

                // Header
                string[] headers = lines[0].Split(',');
                foreach (var h in headers)
                    dt.Columns.Add(h);

                // Rows
                for (int i = 1; i < lines.Length; i++)
                {
                    var row = lines[i].Split(',');

                    if (row.Length < headers.Length)
                        Array.Resize(ref row, headers.Length);

                    dt.Rows.Add(row);
                }

                dgvAlarmInfo.DataSource = dt;

                ApplyLanguageColumnFilter(language);

                dgvAlarmInfo.ReadOnly = true;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show(
                    ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // ✅ FILTER LANGUAGE COLUMNS
        //
        private void ApplyLanguageColumnFilter(string language)
        {
            if (dgvAlarmInfo.Columns.Count == 0) return;

            string[] allLangCols =
            {
        "Error Description (English)",
        "Error Description (Chinese)",
        "Error Description (Japanese)",
        "Error Description (German)"
    };

            // hide all languages
            foreach (var col in allLangCols)
            {
                if (dgvAlarmInfo.Columns.Contains(col))
                    dgvAlarmInfo.Columns[col].Visible = false;
            }

            //  Always show English
            dgvAlarmInfo.Columns["Error Description (English)"].Visible = true;

            //  Show selected language
            if (languageColumnMap.ContainsKey(language))
            {
                var selectedCol = languageColumnMap[language];

                if (dgvAlarmInfo.Columns.Contains(selectedCol))
                    dgvAlarmInfo.Columns[selectedCol].Visible = true;
            }
        }

        //Dual lang Device settings
        private void Language_Changed(object sender, EventArgs e)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
                return;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => Language_Changed(sender, e)));
                return;
            }
            //RefreshCalibrationList();

            InOnOff.HeaderText = LocalizationProvider.GetString("lblInOnOff");
            InputName.HeaderText = LocalizationProvider.GetString("lblInputName");
            dataGridViewImageColumn1.HeaderText = LocalizationProvider.GetString("lblOnOff");
            dataGridViewTextBoxColumn1.HeaderText = LocalizationProvider.GetString("lblOutputName");

            LocalizeTcpHeaders();
            LocalizeSerialHeaders();
            LocalizeAxisHeaders();

            IP_Details_table.Refresh();
            Serial_Comm_table.Refresh();
            Axis_Settings.Refresh();

            //IP_Details_table.Invalidate();
            //Serial_Comm_table.Invalidate();
            //Axis_Settings.Invalidate();
        }

        private void LocalizeTcpHeaders()
        {
            foreach (DataGridViewColumn column in IP_Details_table.Columns)
            {
                string key = "TcpHeader_" + column.Name;

                string translated = RuntimeResourceProvider.GetString(key);

                if (!string.IsNullOrEmpty(translated) && !translated.StartsWith("["))
                {
                    column.HeaderText = translated;
                }
            }
        }


        private void IP_Details_table_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridView dgv = sender as DataGridView;

            if (dgv == null)
                return;

            if (dgv == IP_Details_table)
            {
                if (e.Value == null)
                    return;

                string deviceName = e.Value.ToString().Trim();

                string key = "Device_" + deviceName;

                string translated =
                    RuntimeResourceProvider.GetString(key);

                if (!string.IsNullOrEmpty(translated) &&
                    !translated.StartsWith("["))
                {
                    e.Value = translated;
                    e.FormattingApplied = true;
                }
            }
        }

        private void LocalizeSerialHeaders()
        {
            foreach (DataGridViewColumn column in Serial_Comm_table.Columns)
            {
                string key = "SerialHeader_" + column.Name;

                string translated = RuntimeResourceProvider.GetString(key);

                if (!string.IsNullOrEmpty(translated) && !translated.StartsWith("["))
                {
                    column.HeaderText = translated;
                }
            }
        }

        private void Serial_Comm_table_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridView dgv = sender as DataGridView;

            if (dgv == null)
                return;

            if (dgv == Serial_Comm_table)
            {
                if (e.Value == null)
                    return;

                string parityValue = e.Value.ToString().Trim();

                string key = "Parity_" + parityValue;

                string translated =
                    RuntimeResourceProvider.GetString(key);

                if (!string.IsNullOrEmpty(translated) &&
                    !translated.StartsWith("["))
                {
                    e.Value = translated;
                    e.FormattingApplied = true;
                }
            }
        }

        //
        //Dual lang Axis prameter
        //
        private void LocalizeAxisHeaders()
        {
            foreach (DataGridViewColumn column in Axis_Settings.Columns)
            {
                string key = "AxisHeader_" + column.Name;
                string translated = RuntimeResourceProvider.GetString(key);
                if (!string.IsNullOrEmpty(translated) && !translated.StartsWith("["))
                {
                    column.HeaderText = translated;
                }
            }
        }

        private void Axis_Settings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridView dgv = sender as DataGridView;

            if (dgv == null)
                return;

            if (dgv == Axis_Settings &&
                dgv.Columns[e.ColumnIndex].Name == "Axis_Name")
            {
                if (e.Value == null)
                    return;

                string axisName = e.Value.ToString();

                string key = "Device_Stepper_" + axisName; //internal cmd

                string translated =
                    RuntimeResourceProvider.GetString(key);

                if (!string.IsNullOrEmpty(translated) &&
                    !translated.StartsWith("["))
                {
                    e.Value = translated;
                    e.FormattingApplied = true;
                }
            }
        }

    }

}
