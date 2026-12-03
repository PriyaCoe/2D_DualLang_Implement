using ExceptionLib;
using HCCard;
using HelperClassLib;
using Master.AutoSequences;
using Master.Configuration;
using Master.SequenceHandler;
using Master.Sequences.Sequences;
using Master.SharedUtilities;
using Master.UI.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace Master.UI
{
    public partial class HomeScreen : Form
    {
        DateTime currentTime = DateTime.Now;

        public static string ShiftLAble;
        public static string ip;
        public static Dictionary<string, string> ConfigValues = new Dictionary<string, string>();
        public static readonly string ConfigFileName = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "SFCSConfig.txt");

        Image signal_on = Image.FromFile(@"ICO\signal_on.png");
        Image signal_off = Image.FromFile(@"ICO\signal_off.png");
        private static List<string> runninglogs;
        public static BindingList<string> RunningLog_lst = new BindingList<string>();
        private static bool dataBindingInProgress = false;
        public HomeScreen()
        {
            InitializeComponent();
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;

            LanguageManager.SetLanguage(UIGlobalVariable.CurrentLanguage);

            // Apply translations to controls

            LocalizationEngine.ApplyControls(this.Controls);


            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            ShiftLAble = lblShift.Text;
            label2.Left = (pnlMachineHealth.ClientSize.Width - label2.Width) / 2;
            label4.Left = (pnlMachineStatus.ClientSize.Width - label4.Width) / 2;
            label1.Left = (panel1.ClientSize.Width - label1.Width) / 2;
            pnlMachineStatus.Cursor = System.Windows.Forms.Cursors.Arrow;
            //GetMachineHealth();
            this.lstRunningLog.DataSource = RunningLog_lst;

            #region CONNECTION STATUS GRID
            conectionStatusGrid.AutoGenerateColumns = true; // or add manually
            ApplyConnectionGridLocalization();
            conectionStatusGrid.DataSource = RefreshConnectionStatus();
            conectionStatusGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // GRID CUSTOMIZE
            conectionStatusGrid.Columns[0].FillWeight = 30; // 30%
            conectionStatusGrid.Columns[1].FillWeight = 50; // 50%
            conectionStatusGrid.Columns[2].FillWeight = 20; // 20%           

            // Optional: ensure Status column is image column
            if (conectionStatusGrid.Columns["Status"] is DataGridViewImageColumn col)
            {
                col.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            //LoadConfigurationValues();

            conectionStatusGrid.DefaultCellStyle.SelectionBackColor = conectionStatusGrid.DefaultCellStyle.BackColor;
            conectionStatusGrid.DefaultCellStyle.SelectionForeColor = conectionStatusGrid.DefaultCellStyle.ForeColor;
            #endregion



        }


        /// <summary>
        /// Home load function contain the things which needs to show at the time of form loading
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HomeScreen_Load(object sender, EventArgs e)
        {
            //date.MaxDate = DateTime.Now;
            //date.Value = DateTime.Today;
            //comboShift.SelectedIndex = 0;            
            string shift = GetShift(currentTime);
            lblShift.Text = $" {shift}";
            GlobalClass.CurrentShift = shift.Trim();
            lstRunningLog.SelectionMode = SelectionMode.None;
            ApplyCulture();

            LocalizationEngine.Apply(this);

            PushDummyAlarmToGrid(); //dummy alarm for test
        }

        private void ApplyCulture()
        {
            CultureInfo ci = new CultureInfo(
                UIGlobalVariable.CurrentLanguage == "Chinese"
                ? "zh-CN"
                : "en-US");

            CultureInfo.CurrentUICulture = ci;
            CultureInfo.CurrentCulture = ci;
        }

        private void GetMachineHealth()
        {
            TimeSpan totalTime = TimeSpan.FromHours((double)GlobalClass.Health.Totaltime);
            lblTotaltime.Text = $"{totalTime.Hours}h : {totalTime.Minutes}m : {totalTime.Seconds}s";

            TimeSpan MachineRuntime = TimeSpan.FromHours((double)GlobalClass.Health.Runtime);
            lblRunTime.Text = $"{MachineRuntime.Hours}h : {MachineRuntime.Minutes}m : {MachineRuntime.Seconds}s";

            TimeSpan MachineIdletime = TimeSpan.FromHours((double)GlobalClass.Health.Idletime);
            lblIdletime.Text = $"{MachineIdletime.Hours}h : {MachineIdletime.Minutes}m : {MachineIdletime.Seconds}s";

            TimeSpan MachineDowntime = TimeSpan.FromHours((double)GlobalClass.Health.Downtime);
            lblDowntime.Text = $"{MachineDowntime.Hours}h : {MachineDowntime.Minutes}m : {MachineDowntime.Seconds}s";
        }

        /// <summary>
        /// Function to get shift according to the current time
        /// </summary>
        /// <param name="currentTime"></param>
        /// <returns></returns>
        private string GetShift(DateTime currentTime)
        {
            if (currentTime.Hour >= 6 && currentTime.Hour < 14)
            {
                return $"A";
            }
            else if (currentTime.Hour >= 14 && currentTime.Hour < 22)
            {
                return $"B";
            }
            else
            {
                return $"C";
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                //UpdateRunningLog();
                Task.Run(() => ProcessLogInBackgroud());
                UpdateLiveAlarmGrid();
                UpdateMachineStatusLabels();
                HandleHomingEnable();
                HandleClearAllData();
                GetMachineHealth();



                var currentShift = GetShift(DateTime.Now);

                if (GlobalClass.CurrentShift != currentShift)
                {
                    lblShift.Text = currentShift.ToString();
                }


                // to maintain the scroll position
                int scrollIndex = 0;
                if (conectionStatusGrid.FirstDisplayedScrollingRowIndex >= 0)
                    scrollIndex = conectionStatusGrid.FirstDisplayedScrollingRowIndex;

                //if (this.InvokeRequired)
                //{
                //    this.BeginInvoke(new Action(()=>conectionStatusGrid.DataSource = RefreshConnectionStatus()));
                //}
                conectionStatusGrid.DataSource = RefreshConnectionStatus();
                ApplyConnectionGridLocalization(); //cmd
                if (scrollIndex >= 0 && scrollIndex < conectionStatusGrid.Rows.Count)
                    conectionStatusGrid.FirstDisplayedScrollingRowIndex = scrollIndex;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void ProcessLogInBackgroud()
        {
            if (dataBindingInProgress)
            {
                return;
            }

            try
            {
                dataBindingInProgress = true;
                List<string> batch = new List<string>();
                string log;
                while (ExceptionLib.Logger.logQueue.TryDequeue(out log))
                {

                    batch.Add(log);
                    if (batch.Count >= 50)
                    {
                        break;
                    }
                    //while (RunningLog_lst.Count >= 20)
                    //{
                    //    RunningLog_lst.RemoveAt(0);
                    //}

                    //RunningLog_lst.Add(result);
                }
                if (batch.Count > 0)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        UpdateUI(batch);
                    }));
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                dataBindingInProgress = false;
            }
        }
        private void UpdateUI(List<string> logs)
        {


            foreach (var log in logs)
            {
                while (RunningLog_lst.Count >= 20)
                {
                    RunningLog_lst.RemoveAt(RunningLog_lst.Count - 1);
                }
                RunningLog_lst.Insert(0, log);

            }
        }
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

                //GlobalClass.Scanner_Bypass =
                //    Convert.ToBoolean(doc.Root.Element("ScannerBypass").Value);

                //GlobalClass.Buzzer_Bypass =
                //    Convert.ToBoolean(doc.Root.Element("BuzzerBypass").Value);

                //GlobalClass.SFC_PDCA_Bypass =
                //    Convert.ToBoolean(doc.Root.Element("SfcPdcaBypass").Value);

                //SeqGlobalClass.laser_bypass =
                //    Convert.ToBoolean(doc.Root.Element("LaserBypass").Value);

                //SeqGlobalClass.grad_verfy_bypass =
                //    Convert.ToBoolean(doc.Root.Element("GradeVerifyBypass").Value);

                //SeqGlobalClass.grad_verfy_trigger_bypass =
                //    Convert.ToBoolean(doc.Root.Element("GradeVerifyTriggerBypass").Value);

                //SeqGlobalClass.smema_Bypass =
                //    Convert.ToBoolean(doc.Root.Element("SmemaBypass").Value);

                //SeqGlobalClass.laser_dummy_run =
                //    Convert.ToBoolean(doc.Root.Element("LaserDummyRun").Value);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(
                //    "Failed to load settings.\n" + ex.Message);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("FailedToLoadSettings") + "\n" + ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void UpdateMachineStatusLabels()
        {
            LoadSystemSettings();
            try
            {
                txtMachineMode.Text = GlobalClass.g_bMachineMode.ToString();
                txtPasscnt.Text = ConfigGlobalClass.dGlobal_Pass_count.ToString();
                //txtPasscnt.Text = ConfigGlobalClass.dGlobal_Pass_count_dummy.ToString();
                txtFailcnt.Text = ConfigGlobalClass.dGlobal_Reject_count.ToString();


                ConfigGlobalClass.dGlobal_Total_count = ConfigGlobalClass.dGlobal_Pass_count + ConfigGlobalClass.dGlobal_Reject_count;
                txtOverallcnt.Text = ConfigGlobalClass.dGlobal_Total_count.ToString();

                if (ConfigGlobalClass.dGlobal_Pass_count != 0)
                {
                    ConfigGlobalClass.dGlobal_Yield_Count = (ConfigGlobalClass.dGlobal_Pass_count / (ConfigGlobalClass.dGlobal_Pass_count / ConfigGlobalClass.dGlobal_Reject_count)) * 100;
                    //  txtyYeldcnt.Text = Math.Round(ConfigGlobalClass.dGlobal_Yield_Count, 2) + " %";
                }
                //txt_conv_cyctime.Text = SeqGlobalClass.Cycle_Time_Conv.ToString() + " S";
                //txt_conv2_cyctime.Text = SeqGlobalClass.Cycle_Time_Conv_2.ToString() + " S";

                //cnv1ct.Text = SeqGlobalClass.Cycle_Time_Conv.ToString() + " S";
                //cnv2ct.Text = SeqGlobalClass.Cycle_Time_Conv_2.ToString() + " S";

                txt_conv_cyctime.Text = SeqGlobalClass.Cycle_Time_Conv.ToString("0.00") + " S";
                txt_conv2_cyctime.Text = SeqGlobalClass.Cycle_Time_Conv_2.ToString("0.00") + " S";

                cnv1ct.Text = SeqGlobalClass.Cycle_Time_Conv.ToString("0.00") + " S";
                //cnv2ct.Text = SeqGlobalClass.Cycle_Time_Conv_2.ToString("0.00") + " S";

                txtUph.Text = "0";
                double uph = 0;
                if (ConfigGlobalClass.dGlobal_Total_count > 0)
                {
                    uph = (3600.0 / SeqGlobalClass.Cycle_Time_Conv);
                    //uph = (ConfigGlobalClass.dGlobal_Total_count / (200 / 60)); //GlobalVariable.dGlobal_Total_count / (GlobalVariable.dGlobal_Cycle_time / 60);
                    //uph = (ConfigGlobalClass.dGlobal_Total_count / (CalculateTotalCycleTime(WorkingConveyor1.StartCycleTimeCT1(), WorkingConveyor2.StartCycleTimeCT2()) / 60)); //GlobalVariable.dGlobal_Total_count / (GlobalVariable.dGlobal_Cycle_time / 60);
                }
                txtUph.Text = uph.ToString("0");

                stgtxt.Text = ConfigGlobalClass.stageCode;
                linetxt.Text = ConfigGlobalClass.lineNo;
                stationtxt.Text = ConfigGlobalClass.sfcStation;
                txtcurrentuser.Text = UIGlobalVariable.currentLoginMode;


                UpdateUIData();
                UpdateLaserItchingData();
                machStatus.Text = MachineCurrentStatus();

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "timer1_Tick", "Exception Error", ex.ToString());
                //throw;
            }
        }

        public string MachineCurrentStatus()
        {
            string status = "CurrentStatus";
            switch (GlobalClass.current_MCStatus)
            {

                case MachineStatus.Running:
                    //status = "Machine is currently Running";
                    status = Localization.LocalizationProvider.GetString("MsgCurrentRun");
                    machStatus.ForeColor = Color.Green;
                    break;
                case MachineStatus.Homing:
                    // status = "Machine is currently Homing";
                    status = Localization.LocalizationProvider.GetString("MsgCurrentHome");
                    machStatus.ForeColor = Color.Teal;
                    break;
                case MachineStatus.Idle:
                    // status = "Machine is currently in Idle State";
                    status = Localization.LocalizationProvider.GetString("MsgCurrentIdle");
                    machStatus.ForeColor = Color.Blue;
                    break;
                case MachineStatus.Stop:
                    // status = "Machine is currently in Stop State";
                    status = Localization.LocalizationProvider.GetString("MsgCurrentStop");
                    machStatus.ForeColor = Color.Red;
                    break;
                case MachineStatus.Alarm:
                    // status = "Machine is currently in Alarm State";
                    status = Localization.LocalizationProvider.GetString("MsgCurrentAlarm");
                    machStatus.ForeColor = Color.Red;
                    break;
                case MachineStatus.Pause:
                    //  status = "Machine is currently in Pause State";
                    status = Localization.LocalizationProvider.GetString("MsgCurrentPause");
                    machStatus.ForeColor = Color.Teal;
                    break;
                case MachineStatus.Waiting:
                    //status = "Machine is currently in Waiting State";
                    status = Localization.LocalizationProvider.GetString("MsgCurrentWait");
                    machStatus.ForeColor = Color.Red;
                    break;
            }

            return status;
        }



        public void UpdateLaserItchingData()
        {
            Label[] angData = { ang0, ang1, ang2, ang3, ang4, ang5, ang6, ang7 };
            Label[] corData = { cor0, cor1, cor2, cor3, cor4, cor5, cor6, cor7 };
            Label[] execData = { exec0, exec1, exec2, exec3, exec4, exec5, exec6, exec7 };
            Label[] resData = { res0, res1, res2, res3, res4, res5, res6, res7 };
            Label[] lsrdmc = { txtdmc_1, txtdmc_2, txtdmc_3, txtdmc_4, txtdmc_5, txtdmc_6, txtdmc_7, txtdmc_8 };

            Panel[] panels = { pnlSupport, panel2, panel3, panel4, panel5, panel6, panel7, panel8 };


            if (SeqGlobalClass.LaserResults.Count() == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    angData[i].Text = "00";
                    corData[i].Text = "00";
                    execData[i].Text = "00";
                    resData[i].Text = "NA";
                    panels[i].BackColor = Color.White;
                    angData[i].ForeColor = Color.Black;
                    corData[i].ForeColor = Color.Black;
                    execData[i].ForeColor = Color.Black;
                    resData[i].ForeColor = Color.Black;
                    lsrdmc[i].ForeColor = Color.Black;
                }

                return;
            }
            for (int i = 0; i < SeqGlobalClass.LaserResults.Count(); i++)
            {
                string laserResults = SeqGlobalClass.LaserResults[i].TrimEnd('\r');
                string[] arrayparts = laserResults.Split(',');

                double angle = Convert.ToDouble(arrayparts[4]);

                angData[i].Text = angle + " °";
                corData[i].Text = arrayparts[5].TrimStart('0') + " %";
                execData[i].Text = arrayparts[6].TrimStart('0') + " ms";
                resData[i].Text = arrayparts[7] == "1" ? "Itched" : "Failed";
                panels[i].BackColor = arrayparts[7] == "1" ? Color.Green : Color.Red;

                angData[i].ForeColor = Color.White;
                corData[i].ForeColor = Color.White;
                execData[i].ForeColor = Color.White;
                angData[i].ForeColor = Color.White;
                resData[i].ForeColor = Color.White;
                lsrdmc[i].ForeColor = Color.White;
            }
        }


        public void UpdateUIData()
        {
            Label[] scanneddata = { rd_1, rd_2, rd_3, rd_4, rd_5, rd_6, rd_7, rd_8 };
            Label[] serialNo = { grddmc_1, grddmc_2, grddmc_3, grddmc_4, grddmc_5, grddmc_6, grddmc_7, grddmc_8 };
            Label[] lsrdmc = { txtdmc_1, txtdmc_2, txtdmc_3, txtdmc_4, txtdmc_5, txtdmc_6, txtdmc_7, txtdmc_8 };
            Label[] grdres = { grd_res_1, grd_res_2, grd_res_3, grd_res_4, grd_res_5, grd_res_6, grd_res_7, grd_res_8 };

            Panel[] panels = { panel17, panel16, panel15, panel14, panel13, panel12, panel11, panel10 };

            //Machine Details UI data update
            lsr_mo.Text = SeqGlobalClass.UILaser_MONumber.ToString();
            lsr_usn.Text = SeqGlobalClass.UILaser_UnitSerialNumber.ToString();

            grd_mo.Text = SeqGlobalClass.UIGrade_MONumber.ToString();
            grd_usn.Text = SeqGlobalClass.UIGrade_UnitSerialNumber.ToString();


            for (int i = 0; i < SeqGlobalClass.UILaser_SNS.Count; i++)
            {
                lsrdmc[i].Text = SeqGlobalClass.UILaser_SNS[i].ToString();
            }


            if ((SeqGlobalClass.laser_bypass || SeqGlobalClass.laser_dummy_run))
            {
                for (int i = 0; i < SeqGlobalClass.UIExtra_SNS.Count; i++)
                {
                    scanneddata[i].Text = SeqGlobalClass.UIExtra_SNS[i].ToString();
                }

                for (int i = 0; i < SeqGlobalClass.UIExtra_Grade.Count; i++)
                {
                    grdres[i].Text = SeqGlobalClass.UIExtra_Grade[i].ToString();
                    panels[i].BackColor = SeqGlobalClass.UIExtra_Grade[i] == "A" ? Color.Green
                      : SeqGlobalClass.UIExtra_Grade[i] == "B" ? Color.LightGreen
                      : SeqGlobalClass.UIExtra_Grade[i] == "C" ? Color.LightYellow
                      : SeqGlobalClass.UIExtra_Grade[i] == "D" ? Color.Red
                      : SeqGlobalClass.UIExtra_Grade[i] == "F" ? Color.Red :
                      Color.White;
                }

                if (SeqGlobalClass.UIExtra_SNS.Count == 0)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        scanneddata[i].Text = "--";
                    }
                }

                if (SeqGlobalClass.UIExtra_Grade.Count == 0)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        grdres[i].Text = "--";
                        panels[i].BackColor = Color.White;
                    }
                }
            }
            else
            {
                for (int i = 0; i < SeqGlobalClass.UIGrade_SNS.Count; i++)
                {
                    serialNo[i].Text = SeqGlobalClass.UIGrade_SNS[i].ToString();
                }

                for (int i = 0; i < SeqGlobalClass.UIScanned_SNS.Count; i++)
                {
                    scanneddata[i].Text = SeqGlobalClass.UIScanned_SNS[i].ToString();
                }

                for (int i = 0; i < SeqGlobalClass.UIGrade_Results.Count; i++)
                {
                    grdres[i].Text = SeqGlobalClass.UIGrade_Results[i].ToString();

                    panels[i].BackColor = SeqGlobalClass.UIGrade_Results[i] == "A" ? Color.Green
                        : SeqGlobalClass.UIGrade_Results[i] == "B" ? Color.LightGreen
                        : SeqGlobalClass.UIGrade_Results[i] == "C" ? Color.LightYellow
                        : SeqGlobalClass.UIGrade_Results[i] == "D" ? Color.Red
                        : SeqGlobalClass.UIGrade_Results[i] == "F" ? Color.Red :
                        Color.White;
                }
            }
        }

        private static double CalculateTotalCycleTime(double ct1, double ct2)
        {
            double totalcycTime = ct1 + ct2;

            return totalcycTime;
        }

        private void UpdateRunningLog()
        {
            //if (lstRunningLog.InvokeRequired)
            //{

            //    lstRunningLog.BeginInvoke(new Action(UpdateRunningLog));
            //    return;
            //}
            //try
            //{

            //runninglogs = ExceptionLib.Logger.RunningLog_lst.Reverse().ToList();
            //this.lstRunningLog.DataSource = runninglogs;

            //lstRunningLog.DataSource = null;
            //lstRunningLog.DataSource = logs;
            //lstRunningLog.Refresh();
            //if (logs.Count > 0)
            //{
            //    lstRunningLog.TopIndex = 0;
            //    //lstRunningLog.TopIndex = lstRunningLog.Items.Count - 1; // Auto-scroll to last log
            //}

            //Application.DoEvents();
            //}
            //catch (Exception ex)
            //{
            //    Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "", ex.Message, ex.ToString());
            //}
        }
        private void UpdateLiveAlarmGrid()
        {
            try
            {
                DataTable table = new DataTable();

                // Localized column headers (fallback to English if key missing)
                string colDateHeader = Localization.LocalizationProvider.GetString("AlarmDateTime") ?? "Date And Time";
                string colDescHeader = Localization.LocalizationProvider.GetString("AlarmCodeAndDescription") ?? "Code and Description";

                table.Columns.Add(colDateHeader, typeof(string));
                table.Columns.Add(colDescHeader, typeof(string));

                // existing code used alarm.alarmHappen field; keep same check to avoid breaking existing model expectations
                if (GlobalClass.g_lstAlarmInfo.Any(a => a.alarmHappen))
                {
                    foreach (var alarm in GlobalClass.g_lstAlarmInfo)
                    {
                        if (alarm.alarmHappen)
                        {
                            // ensure Alarm tab opened
                            if (tabLog.SelectedIndex != 1)
                                tabLog.SelectedIndex = 1;

                            DataRow data = table.NewRow();

                            // Date/time column
                            var cellValue = alarm.AlarmStartTime;
                            data[0] = cellValue.ToString();

                            // Build localized description: use Chinese column (SN) when current language is Chinese
                            string errorDescription;
                            if (UIGlobalVariable.CurrentLanguage == "zh-CN")
                            {
                                string chinese = null;
                                try
                                {
                                    // CSV SN can contain other fields separated by ';' (per AlarmHelper.LoadAlarmCode)
                                    if (!string.IsNullOrEmpty(alarm.SN))
                                    {
                                        chinese = alarm.SN.Split(';')[0];
                                    }
                                }
                                catch { chinese = null; }

                                // fallback to AlarmMessage when Chinese text missing
                                string text = !string.IsNullOrEmpty(chinese) ? chinese : alarm.AlarmMessage;
                                if (!string.IsNullOrEmpty(alarm.AlarmName))
                                    errorDescription = $"{alarm.AlarmCode} - {alarm.AlarmName} - {text}";
                                else
                                    errorDescription = $"{alarm.AlarmCode} - {text}";
                            }
                            else
                            {
                                // English
                                if (!string.IsNullOrEmpty(alarm.AlarmName))
                                    errorDescription = $"{alarm.AlarmCode} - {alarm.AlarmName} - {alarm.AlarmMessage}";
                                else
                                    errorDescription = $"{alarm.AlarmCode} - {alarm.AlarmMessage}";
                            }

                            data[1] = errorDescription;
                            table.Rows.Add(data);
                        }
                    }
                }

                dgvAlarmlive.DataSource = table;
                dgvAlarmlive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // GRID CUSTOMIZE weights (same as before)
                if (dgvAlarmlive.Columns.Count >= 2)
                {
                    dgvAlarmlive.Columns[0].FillWeight = 30; // 30%
                    dgvAlarmlive.Columns[1].FillWeight = 70; // 70%

                    // Ensure headers show localized text
                    dgvAlarmlive.Columns[0].HeaderText = colDateHeader;
                    dgvAlarmlive.Columns[1].HeaderText = colDescHeader;
                }

            }
            catch (Exception ex)
            {
                // keep existing silent behavior minimal but log error
                Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "UpdateLiveAlarmGrid", "Exception", ex.ToString());
            }
        }

        private void HandleHomingEnable()
        {
            if (GlobalClass.current_MCStatus == MachineStatus.Homing)
            {
                this.Homing.Enabled = false;
            }
            else
            {
                if (GlobalClass.current_MCStatus == MachineStatus.Running)
                {
                    this.Homing.Enabled = false;
                }
                else
                {
                    this.Homing.Enabled = true;
                }
            }
        }
        private DataTable RefreshConnectionStatus()
        {
            var table = new DataTable();
            table.Columns.Add("Type");
            table.Columns.Add("Device");
            table.Columns.Add("Status", typeof(Image));


            // CCDs
            //foreach (var kv in ObjectList.CCDObj)
            //{
            //    table.Rows.Add("CCD", $"{kv.Value.ConnectionStrName}",
            //        kv.Value.IsConnected ? signal_on : signal_off);
            //}

            // Scanners
            foreach (var kv in ObjectList.ScnrObj)
            {
                //table.Rows.Add("Scanner", $"{kv.Value.ConnectionStrName}",
                //    kv.Value.IsConnected ? signal_on : signal_off);
                table.Rows.Add(
                   LocalizationProvider.GetString("DeviceType_Scanner") ?? "Scanner",
                   GetLocalizedDeviceName(kv.Value.ConnectionStrName),
                   kv.Value.IsConnected ? signal_on : signal_off);
            }



            table.Rows.Add("SFC", $"SFC", CheckConnectionStatus() ? signal_on : signal_off);

            // Robos
            //foreach (var kv in ObjectList.RoboObj)
            //{
            //    table.Rows.Add("Robot", $"{kv.Value.ConnectionStrName}",
            //        kv.Value.IsConnected ? signal_on : signal_off);
            //}

            // COMPORT

            /* foreach (var kv in ObjectList.COMObj)
             {
                 table.Rows.Add("COM", $"{kv.Value.OPT_COM}",
                     kv.Value.OPT_Connection_Status ? signal_on : signal_off);
             }*/

            // MOTION CARD
            //**msraj: need to work
            bool motionCardConnectStatus = false;
            //table.Rows.Add("Motion Card", "Advantech",
            //        GlobalClass.g_CardInitSucc ? signal_on : signal_off);
            table.Rows.Add(LocalizationProvider.GetString("DeviceType_MotionCard") ?? "Motion Card",
               GetLocalizedDeviceName("Advantech"),
               GlobalClass.g_CardInitSucc ? signal_on : signal_off);
            //**devchange: Add extra rows as per needed

            return table;
        }

        public static bool CheckConnectionStatus()
        {
            Ping pingsender = new Ping();

            try
            {
                PingReply reply = pingsender.Send(ConfigGlobalClass.ip, 1000);

                if (reply.Status == IPStatus.Success)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }

        public static void LoadConfigurationValues()
        {

            ConfigValues = File.ReadAllLines(ConfigFileName)
                .Where(line => line.Contains(";"))
                .Select(line => line.Split(new[] { ';' }, 2))
                .ToDictionary(parts => parts[0].Trim(), parts => parts[1].Trim());

            ip = ConfigValues.ContainsKey(SeqGlobalClass.SFCSIPADDRESS) ? ConfigValues[SeqGlobalClass.SFCSIPADDRESS] : "";
        }

        private async void Homing_Click(object sender, EventArgs e)
        {
            try
            {
                //DialogResult result = MessageBox.Show("Do you want to start the Homing process", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                DialogResult result = MessageBox.Show(
                    Localization.LocalizationProvider.GetString("DoYouWantToStartTheHomingProcess"),
                    Localization.LocalizationProvider.GetString("Confirmation"),
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Information);
                if (result == DialogResult.OK)
                {
                    HandleHomingEnable();
                    await GlobalAutoSequenceExecutor.Homing();
                    HandleHomingEnable();
                    return;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void lblShift_TextChanged(object sender, EventArgs e)
        {
            ShiftLAble = lblShift.Text;
        }
        public void PushDummyAlarmToGrid()
        {
            try
            {
                if (GlobalClass.g_lstAlarmInfo == null || GlobalClass.g_lstAlarmInfo.Count == 0)
                {
                    //MessageBox.Show(
                    //    "No alarm definitions loaded. Restart app or call AlarmHelper.LoadAlarmCode()",
                    //    "Test Alarm",
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Warning);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("NoAlarmDefinitionsLoaded"),
                        Localization.LocalizationProvider.GetString("TestAlarm"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var alarm = GlobalClass.g_lstAlarmInfo[0];

                string lang = UIGlobalVariable.CurrentLanguage;
                string code = alarm.AlarmCode ?? "TST001";

                //Get multilingual from SN
                string[] multi = (alarm.SN ?? "").Split(';');

                string message = alarm.AlarmContent; // fallback (EN)

                if (multi.Length >= 3)
                {
                    if (lang == "zh-CN")
                        message = multi[0];   // Chinese
                    else if (lang == "ja-JP")
                        message = multi[1];   // Japanese
                    else if (lang == "de-DE")
                        message = multi[2];   // German
                }

                //Activate alarm
                alarm.AlarmHappen = true;
                alarm.AlarmStartTime = DateTime.Now;

                //Set display content
                alarm.AlarmContent = $"{code} - {message}";

                //Refresh UI
                this.BeginInvoke(new Action(() =>
                {
                    UpdateLiveAlarmGrid();

                    var bs = dgvAlarmlive.DataSource as BindingSource;
                    bs?.ResetBindings(false);
                }));
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error,
                    "HomeScreen",
                    "PushDummyAlarmToGrid",
                    "Exception",
                    ex.ToString());
            }
        }

        private void ClearallButton_Click(object sender, EventArgs e)
        {
            //DialogResult result = MessageBox.Show("Do you want clear all data", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            DialogResult result = MessageBox.Show(
                Localization.LocalizationProvider.GetString("DoYouWantToClearAllData"),
                Localization.LocalizationProvider.GetString("Confirmation"),
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                SeqGlobalClass.On_fly_Scanning_data = string.Empty;
                SeqGlobalClass.isns.Clear();
                SeqGlobalClass.UILaser_UnitSerialNumber = string.Empty;
                SeqGlobalClass.isnsString = string.Empty;
                SeqGlobalClass.UILaser_AwaitingUsn = string.Empty;
                SeqGlobalClass.UILaser_MONumber = string.Empty;
                SeqGlobalClass.UILaser_SNS.Clear();
                HandleClearAllData();

            }

        }

        private void HandleClearAllData()
        {
            if (GlobalClass.current_MCStatus == MachineStatus.Running)
            {
                ClearallButton.Enabled = false;
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Pause)
            {
                ClearallButton.Enabled = false;
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Stop)
            {
                ClearallButton.Enabled = true;
            }
        }

        //Dual lang
        private void ApplyConnectionGridLocalization()
        {
            if (conectionStatusGrid.Columns["Type"] != null)
            {
                conectionStatusGrid.Columns["Type"].HeaderText =
                    LocalizationProvider.GetString("Grid_Type") ?? "Type";
            }
            if (conectionStatusGrid.Columns["Device"] != null)
            {
                conectionStatusGrid.Columns["Device"].HeaderText =
                    LocalizationProvider.GetString("Grid_Device") ?? "Device";
            }
            if (conectionStatusGrid.Columns["Status"] != null)
            {
                conectionStatusGrid.Columns["Status"].HeaderText =
                    LocalizationProvider.GetString("Grid_Status") ?? "Status";
            }
        }

        private string GetLocalizedDeviceName(string deviceName)
        {
            string key = $"Device_{deviceName}";
            string value = LocalizationProvider.GetString(key);
            return string.IsNullOrEmpty(value) || value == key
                ? deviceName
                : value;
        }

    }
}
