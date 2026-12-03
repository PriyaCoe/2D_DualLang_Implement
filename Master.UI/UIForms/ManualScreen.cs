using ExceptionLib;
using HelperClassLib;
using Master.AutoSequences;
using Master.AutoSequences;
using Master.Configuration;
using Master.Sequences.Sequences;
using Master.SharedUtilities;
using Master.UI.Library;
using Master.UI.Localization;
using Master.UI.Model;
using Master.UI.UIForms;
using Program;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static Master.Configuration.Model.ProdModel;
using static Program.Advantech_PCIE;

namespace Master.UI
{
    public partial class ManualScreen : Form
    {
        public Advantech_PCIE ServoAxis;
        public string Stepper { get; set; }
        public string Servo { get; set; }
        int axisindex = 0;
        int stepperIndex = 0;
        public int PosLimit_Error = 0;
        #region TCP Connections

        //public string filePath = Environment.CurrentDirectory + @"\Data\AvailableDevices.Csv";
        //public EnumerableRowCollection<DataRow> AvblVision;
        //public EnumerableRowCollection<DataRow> AvblScanner;
        //public EnumerableRowCollection<DataRow> AvblOPT;
        public SocketClient TCPObj;
        public Serial_Communication COMPortObj;

        public string RoboResult = string.Empty;

        #endregion

        //public string[] 
        public ManualScreen()
        {
            InitializeComponent();
           
            #region Dual Language implementation
            // Apply current language
            LanguageManager.SetLanguage(UIGlobalVariable.CurrentLanguage);
            // Apply translations to controls
            LocalizationEngine.ApplyControls(this.Controls);
            #endregion

            HookLanguageEvents();
            UIGlobalVariable.MotorObj.Clear();
            //UIHelper.AddServos();
            //UIHelper.AddSteppers();
            UIHelper.AddMotors();
            ServoAxis = UIGlobalVariable.MotorObj[0];
            LoadMotorAxes();
            //rbtInputState1.InitRoboInputs();
            //rbtOutputState1.InitRoboOutputs();
            loadAvblDevices();
            //LoadConveyorMotor();
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            ErrorHandler.OnErrorRaised += HandleGlobalError;
            grpCCDConn.Left = (tabPageCamera.ClientSize.Width - grpCCDConn.Width) / 2;

            cmbRBTmodeselect.Left = (lblCmd.Right) + 10;
            lblConnStatus.Left = (lblrobotconnstatus.Left) - 90;
            cmbCCD.Left = (lblSelectCCD.Right) + 10;
            lblCCDConn.Left = (lblCCDConnStatus.Left) - 90;
            cmbCOMPort.Left = (label11.Right) + 10;
            label17.Left = (lblOPTConStatus.Left) - 90;
            cmbScanner.Left = (lblScannerSel.Right) + 10;
            lblScannerConn.Left = (lblScanrConStatus.Left) - 90;
            cmbCOMPort.Left = cmbOPTSend.Left;
            //cmbOPTSend.Left = (groupBox14.Location.X) + 5;

            ManDMC_Scan_type = SeqGlobalClass.DMC_Scan_type;
            jobNo.Text = ManDMC_Scan_type;
            laserConnectStatus.BackColor = !ObjectList.LaserMarker.IsConnected ? Color.Maroon : Color.LimeGreen;
            lblSFCConStatus.BackColor = !CheckConnectionStatus() ? Color.Maroon : Color.LimeGreen;

            if (GlobalClass.current_MCStatus == MachineStatus.Homing || GlobalClass.current_MCStatus == MachineStatus.Running)
            {
                EnableManualPageTabs(false);
            }
            else
            {
                EnableManualPageTabs(true);
            }

            txt_sn1.Enabled = false;
            txt_sn2.Enabled = false;
            txt_sn3.Enabled = false;
            txt_sn4.Enabled = false;
            txt_sn5.Enabled = false;
            txt_sn6.Enabled = false;
            txt_sn7.Enabled = false;
            txt_sn8.Enabled = false;

            EnableDisableControl(false);
        }

        private void EnableManualPageTabs(bool enable)
        {
            if (enable)
            {
                //Axis
                groupBox3.Enabled = true;
                //Stepper
                groupBox40.Enabled = true;
                //robot
                panel2.Enabled = true;
                //camera
                tabPageCamera.Enabled = true;
                //Light Control
                tabPageLightControl.Enabled = true;
                //Scanner
                tabPageScanner.Enabled = true;
                //SFC
                tabPageSfcPdca.Enabled = true;
            }
            else
            {
                //Axis
                groupBox3.Enabled = false;
                //Stepper
                groupBox40.Enabled = false;
                //robot
                panel2.Enabled = false;
                //camera
                tabPageCamera.Enabled = false;
                //Light Control
                tabPageLightControl.Enabled = false;
                //Scanner
                tabPageScanner.Enabled = false;
                //SFC
                tabPageSfcPdca.Enabled = false;
            }
        }

        public bool isstoped = false;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ErrorHandler.OnErrorRaised -= HandleGlobalError;
            base.OnFormClosing(e);
        }

        private void LoadMotorAxes()
        {
            try
            {
                // Loading the Motor Object from UIGlobalVariable.MotorObj Dictionary
                var motorList = UIGlobalVariable.MotorObj
    .Select(kv => new
    {
        Key = kv.Key,
        Motor = kv.Value,
        // Name = kv.Value.motor_Params.name,
        Name = Name = Localization.DeviceLocalizationService.GetServoName(kv.Value.motor_Params.name),
        Type = kv.Value.Type.ToString()
    })
    .ToList();

                //AxisSelectCombo.DataSource = GlobalVariable.ServoRows.CopyToDataTable();
                //AxisSelectCombo.DisplayMember = "Servo";
                //AxisSelectCombo.ValueMember = "Servo";                

                AxisSelectCombo.DataSource = motorList;
                AxisSelectCombo.DisplayMember = "Name";
                AxisSelectCombo.ValueMember = "Key";

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Manual Screen", "LoadMotorAxes", "Exception Error", ex.ToString());

            }
        }

        private void loadAvblDevices()
        {
            try
            {
                cmbCCD.DataSource = null;
                cmbScanner.DataSource = null;
                cmbCOMPort.DataSource = null;

                // DataTable dt = new DataTable();
                // dt = HelperClassLib.GetDataFromHelper.GetDataFromCSV(filePath);
                // AvblVision = dt.AsEnumerable()
                // .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("Vision")));
                // AvblScanner = dt.AsEnumerable()
                //.Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("Scanner")));
                // AvblOPT = dt.AsEnumerable()
                //     .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("OPT")));

                // cmbCCD.DataSource = AvblVision.CopyToDataTable();
                // cmbCCD.DisplayMember = "Vision";
                // cmbCCD.ValueMember = "Vision";

                // cmbScanner.DataSource = AvblScanner.CopyToDataTable();
                // cmbScanner.DisplayMember = "Scanner";
                // cmbScanner.ValueMember = "Scanner";

                // cmbCOMPort.DataSource = AvblOPT.CopyToDataTable();
                // cmbCOMPort.DisplayMember = "OPT";
                // cmbCOMPort.ValueMember = "OPT";

                // cmbScanner.SelectedIndex = 0;
                // cmbCCD.SelectedIndex = 0;
                // cmbCOMPort.SelectedIndex = 0;
                // cmbOPTSend.SelectedIndex = 0;

                // if (AvblScanner.Count() > 0)
                // {
                //     lblScannerSel.Visible = true;
                //     cmbScanner.Visible = true;

                // }
                // else
                // {
                //     lblScannerSel.Visible = false;
                //     cmbScanner.Visible = false;
                // }

                // cmbCCD.SelectedIndex = 0;
                // cmbScanner.SelectedIndex = 0;
                // cmbRBTmodeselect.SelectedIndex = 0;



                /* var ccdList = ObjectList.CCDObj
     .Select(kv => new
     {
         Key = kv.Key,
         CCD = kv.Value,
         Name = kv.Value.ConnectionStrName
     })
     .ToList();

                 cmbCCD.DataSource = ccdList;
                 cmbCCD.DisplayMember = "Name";
                 cmbCCD.ValueMember = "Key";*/


                var scannerList = ObjectList.ScnrObj
    .Select(kv => new
    {
        Key = kv.Key,
        Scanner = kv.Value,
        // Name = kv.Value.ConnectionStrName
        Name = Localization.DeviceLocalizationService.GetScannerName(kv.Value.ConnectionStrName)
    })
    .ToList();

                cmbScanner.DataSource = scannerList;
                cmbScanner.DisplayMember = "Name";
                cmbScanner.ValueMember = "Key";

                /*                var optList = ObjectList.COMObj
                    .Select(kv => new
                    {
                        Key = kv.Key,
                        Scanner = kv.Value,
                        Name = kv.Value.OPT_COM
                    })
                    .ToList();

                                cmbCOMPort.DataSource = optList;
                                cmbCOMPort.DisplayMember = "Name";*/
                cmbCOMPort.ValueMember = "Key";


                cmbScanner.SelectedIndex = 0;
                //cmbCCD.SelectedIndex = 0;
                //cmbCOMPort.SelectedIndex = 0;
                //cmbOPTSend.SelectedIndex = 0;

                cmbRBTmodeselect.SelectedIndex = 0;


            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Settings", "", ex.Message, ex.ToString());
            }
        }

        private void AxisSelectCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

            Advantech_PCIE selectedMotor = ((dynamic)AxisSelectCombo.SelectedItem).Motor;
            ServoAxis = UIGlobalVariable.MotorObj[(int)((dynamic)AxisSelectCombo.SelectedItem).Key];

            axisindex = AxisSelectCombo.SelectedIndex;
            //ServoAxis = UIGlobalVariable.MotorObj[axisindex];
            //EnableControls();

            if (selectedMotor.Type == MotorType.Servo)
            {
                EnableServoControls();
            }
            else if (selectedMotor.Type == MotorType.Stepper)
            {
                EnableStepperControls();
            }
            //**devchange:for refreshing the UI
            txtHome_Velocity.Text = "";
            txtServoX_Targetposition.Text = "";
            txtServoX_Targetspeed.Text = "";
            txtJogSpeed.Text = "";
            txtPTP_Start.Text = "";
            txtPTP_End.Text = "";
            txtPTP_Speed.Text = "";
            txtIteration.Text = "";
            txtWait.Text = "";
        }


        public void EnableServoControls()
        {
            if (GlobalClass.b_gHomingDone || ServoAxis.Home_Done == true)
            {
                grbPTP.Enabled = true;
                groupBox8.Enabled = true;
                groupBox11.Enabled = true;
                groupBox10.Enabled = true;

            }
            else
            {
                grbPTP.Enabled = false;
                groupBox8.Enabled = false;
                groupBox11.Enabled = false;
                groupBox10.Enabled = true;

            }

        }

        public void EnableStepperControls()
        {
            grbPTP.Enabled = false;
            groupBox8.Enabled = true;
            groupBox11.Enabled = false;
            groupBox10.Enabled = false;

        }



        private void button45_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtJogSpeed.Text.Trim() == "")
                {
                    //MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterSpeed"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                //ServoAxis.Jog(0);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void button44_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtJogSpeed.Text.Trim() == "")
                {
                    //MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterSpeed"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                //ServoAxis.Jog(1);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void button51_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtServoX_Targetposition.Text.Trim() == "")
                {
                    //MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterPosition"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                if (txtServoX_Targetspeed.Text.Trim() == "")
                {
                    //MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterSpeed"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                if (ServoAxis != null)
                {
                    double dTargetPos = 0;
                    if (!string.IsNullOrEmpty(txtServoX_Targetposition.Text))
                    {
                        dTargetPos = Convert.ToDouble(txtServoX_Targetposition.Text);
                        if (double.TryParse(txtServoX_Targetspeed.Text, out double speedValue))
                        {
                            if (speedValue > 0 && speedValue <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                            {
                                btnMove.Enabled = true;
                                if (!ServoAxis.Move_Abs(dTargetPos, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc,
                                    ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 15000, false))
                                {
                                    //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
                                }
                                //lbl_Servo_TargetPosition.Text = dTargetPos.ToString(); //** replaced by servo actual speed
                                btnMove.Enabled = true;
                            }
                            else
                            {
                                //MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                MessageBox.Show(
                                    Localization.LocalizationProvider.GetString("PleaseEnterValidSpeedRange"),
                                    Localization.LocalizationProvider.GetString("ManualScreen"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                                return;
                            }
                            //btnMove.Enabled = false;
                            //if (!ServoAxis.Move_Abs(dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc,
                            //    GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 15000, false))
                            //{
                            //    //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
                            //}
                            ////lbl_Servo_TargetPosition.Text = dTargetPos.ToString(); //** replaced by servo actual speed
                            //btnMove.Enabled = true;
                        }
                    }
                    else
                    {
                        //MessageBox.Show("Kindly Enter the TargetPosition ", "Movement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("KindlyEnterTheTargetPosition"),
                            Localization.LocalizationProvider.GetString("Movement"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnServoEnable_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    Task.Run(() => ServoAxis.ServoOn(true));
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnServoDisable_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    Task.Run(() => ServoAxis.ServoOFF());
                    ServoAxis.Home_Done = false;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnServoClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    Task.Run(() => ServoAxis.ResetAxis());
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnMoveStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnHomeStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtHome_Velocity.Text.Length == 0)
                {
                    //MessageBox.Show("Please Enter the Velocity for Homing ", "Homing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterTheVelocityForHoming"),
                        Localization.LocalizationProvider.GetString("Homing"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
                if (ServoAxis != null)
                {
                    double speed = Convert.ToDouble(txtHome_Velocity.Text);
                    if (speed > 0 && speed <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Set_Home_Vel(speed,
                        ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                        //ServoAxis.Set_Home_Vel(speed * GlobalVariable.g_lstAxisConfig[axisindex].pulse_mm, 
                        //   GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                        Task.Run(() => ServoAxis.ManulHoming(Advantech.Motion.HomeDir.NegDir));
                        // GlobalVariable.AxisHomingStatus[axisindex] = true;
                        //EnableControls();
                    }
                    else
                    {
                        //MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                             Localization.LocalizationProvider.GetString("PleaseEnterSpeedGreaterThanZeroAndLessThanAxisParameterSpeed"),
                             Localization.LocalizationProvider.GetString("ManualScreen"),
                             MessageBoxButtons.OK,
                             MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnptpMove_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    double dTargetPos = 0;
                    if (!string.IsNullOrEmpty(txtServoX_Targetposition.Text))
                    {
                        dTargetPos = Convert.ToDouble(txtServoX_Targetposition.Text);
                        if (double.TryParse(txtServoX_Targetspeed.Text, out double speedValue))
                        {
                            btnMove.Enabled = false;
                            if (!ServoAxis.Move_Abs(dTargetPos, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 5000, false))
                            {
                                //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
                            }

                            //lbl_Servo_TargetPosition.Text = dTargetPos.ToString();
                            btnMove.Enabled = true;
                        }
                    }
                    else
                    {
                        //MessageBox.Show("Kindly Enter the TargetPosition ", "Movement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("KindlyEnterTheTargetPosition"),
                            Localization.LocalizationProvider.GetString("Movement"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    double ActPos = 0;
                    double ActPvel = 0;
                    string actstatus = "";
                    ServoAxis.GetCurrentPos(out ActPos, out actstatus, out ActPvel);
                    bool[] ioStatusArray = ServoAxis.ToGetMotionIOStatus();

                    lbl_Servo_Actual_Position.Text = ActPos.ToString("F2") + " (mm)";
                    lbl_Servo_Actual_Speed.Text = ActPvel.ToString("F2") + " (mm/s)";// consider this as live speed

                    //if (ServoAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.RDY))
                    //{
                    //    lblServoEnableColor.BackColor = Color.Green;
                    //    lblServoReadyColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoEnableColor.BackColor = Color.Maroon;
                    //    lblServoReadyColor.BackColor = Color.Green;
                    //}
                    if (tabControl2.SelectedIndex == 0)
                    {
                        lblServoEnableColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON] ? Color.Green : Color.Maroon;
                        //lblServoReadyColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON] ? Color.Green : Color.Maroon;
                        lblServoHomedColor.BackColor = ServoAxis.Home_Done ? Color.Green : Color.Maroon;
                        lblServoErrorColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.ALM] ? Color.Green : Color.Maroon;
                        lblNegLimitColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.LMT_N] ? Color.Green : Color.Maroon;
                        lblPosLimColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.LMT_P] ? Color.Green : Color.Maroon;
                        lblServoHomeColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.ORG] ? Color.Green : Color.Maroon;
                    }

                    string str = ServoAxis.ToGetStatus();
                    if (str.Contains("ERROR_STOP"))
                    {
                        lblServoErrorColor.BackColor = Color.Green;
                    }
                    else
                    {
                        lblServoErrorColor.BackColor = Color.Maroon;
                    }
                    //double dActSpeed = 0;

                    //ServoAxis.GetActualVelocity(out dActSpeed);
                    //lbl_Servo_TargetPosition.Text = dActSpeed.ToString();
                    //if (actstatus.ToUpper().Contains("DISABLE"))
                    //{
                    //    lblServoDisableColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoDisableColor.BackColor = Color.Maroon;
                    //}

                    //if (actstatus.ToUpper().Contains("HOMING"))
                    //{
                    //    lblServoHomeColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoHomeColor.BackColor = Color.Maroon;
                    //}

                    //if (actstatus.ToUpper().Contains("ERROR"))
                    //{
                    //    lblServoErrorColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoErrorColor.BackColor = Color.Maroon;
                    //}

                    if (actstatus.ToUpper().Contains("STA_AX_PTP_MOT") || actstatus.ToUpper().Contains("STA_AX_HOMING") || actstatus.ToUpper().Contains("STA_AX_EXT_JOG"))
                    {
                        lblServoRunningColor.BackColor = Color.Green;
                    }
                    else
                    {
                        lblServoRunningColor.BackColor = Color.Maroon;
                    }
                    if (ServoAxis.Type == MotorType.Servo)
                    {
                        if (!ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON])
                        {
                            groupBox10.Enabled = false;
                        }
                        else
                        {
                            groupBox10.Enabled = true;
                        }
                        EnableServoControls();
                    }
                    else
                    {
                        if (!ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON])
                        {
                            grbPTP.Enabled = false;
                            groupBox8.Enabled = false;
                            groupBox11.Enabled = false;
                            groupBox10.Enabled = false;
                        }
                        else
                        {
                            grbPTP.Enabled = false;
                            groupBox8.Enabled = true;
                            groupBox11.Enabled = true;
                            groupBox10.Enabled = true;
                        }
                    }
                    #region CONVEYOR STEPPER
                    if (tabControl2.SelectedIndex == 2) // FOR STEPPER CONVEYOR TAB
                    {
                        UpdateConvStepperStatus();
                    }

                    #endregion

                    #region OPT lightcontrol
                    /*COMPortObj = ObjectList.COMObj[(int)((dynamic)cmbCOMPort.SelectedItem).Key];
                    if (COMPortObj != null && COMPortObj.OPT_Connection_Status)
                    {
                        lblOPTConStatus.BackColor = Color.Green;
                        btnOPTConnect.Enabled = false;
                        btnOPTTrigger.Enabled = true;
                    }
                    else
                    {
                        lblOPTConStatus.BackColor = Color.Maroon;
                        btnOPTConnect.Enabled = true;
                        btnOPTTrigger.Enabled = false;
                    }*/
                    #endregion

                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnptpStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }



        private void btnWorkConStart_Click(object sender, EventArgs e)
        {

        }
        DynamicVacuum VacForm = new DynamicVacuum();
        DynamicCylinder CylForm = new DynamicCylinder();

        private void ManualScreen_Load(object sender, EventArgs e)
        {
            try
            {
                // GlobalVariable.g_lstAlarmInfo[(int)DIDO.ECode.Button_Picking_Timeout_Error].AlarmHappen = true;
                if (ServoAxis != null)
                {
                    ServoAxis = UIGlobalVariable.MotorObj[0];
                }
                //txtServoX_Targetposition.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtServoX_Targetspeed.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtHome_Velocity.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtptppositionx.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtptpspeedx.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;

                CylForm.TopLevel = false;
                CylForm.FormBorderStyle = FormBorderStyle.None;
                CylForm.Dock = DockStyle.Fill;
                PnlCylinderMain.Controls.Add(CylForm);
                CylForm.Show();

                VacForm.TopLevel = false;
                VacForm.FormBorderStyle = FormBorderStyle.None;
                VacForm.Dock = DockStyle.Fill;
                PnlVacuumMain.Controls.Add(VacForm);
                VacForm.Show();

                tabControl2.TabPages.Remove(this.tabPageCylinder);
                tabControl2.TabPages.Remove(this.tabPageVacuum);
                tabControl2.TabPages.Remove(this.tabPageRobot);
                tabControl2.TabPages.Remove(this.tabPageCamera);
                tabControl2.TabPages.Remove(this.tabPageLightControl);
                tabControl2.TabPages.Remove(this.tabPageStepper);
                tabControl2.TabPages.Remove(this.tabPageScanner);

                if (!SeqGlobalClass.laserManualMode)
                {
                    tabControl2.TabPages.Remove(this.tabmanLaser);
                }

                passStationBOX.Visible = SeqGlobalClass.manualPassStation;

                GlobalClass.b_gHomingDone = false;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnConDryrun_Click(object sender, EventArgs e)
        {

        }

        private void label57_Click(object sender, EventArgs e)
        {

        }

        private void label55_Click(object sender, EventArgs e)
        {

        }

        private void btnConStop_Click(object sender, EventArgs e)
        {

        }

        private void btnWorkConStop_Click(object sender, EventArgs e)
        {

        }

        //private void btnptpplusx_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        double dTargetPos = 0;
        //        if (txtptppositionx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }
        //        if (txtptpspeedx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        if (ServoAxis != null)
        //        {
        //            if (!string.IsNullOrEmpty(txtptppositionx.Text))
        //            {
        //                dTargetPos = Convert.ToDouble(txtptppositionx.Text);
        //                if (double.TryParse(txtptpspeedx.Text, out double speedValue))
        //                {
        //                    btnptpplusx.Enabled = false;
        //                    if (!ServoAxis.Move_Rel(dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc, 
        //                        GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 5000, false))
        //                    {
        //                        //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
        //                    }
        //                    lbl_Servo_TargetPosition.Text = dTargetPos.ToString();
        //                    btnptpplusx.Enabled = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
        //    }
        //}

        //private void btnptpminx_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        double dTargetPos = 0;
        //        if (txtptppositionx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }
        //        if (txtptpspeedx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        if (ServoAxis != null)
        //        {
        //            if (!string.IsNullOrEmpty(txtptppositionx.Text))
        //            {
        //                dTargetPos = Convert.ToDouble(txtptppositionx.Text);
        //                if (double.TryParse(txtptpspeedx.Text, out double speedValue))
        //                {
        //                    btnptpplusx.Enabled = false;
        //                    if (!ServoAxis.Move_Rel(- dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc, 
        //                        GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 5000, false))
        //                    {
        //                        //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
        //                    }
        //                    lbl_Servo_TargetPosition.Text = dTargetPos.ToString();
        //                    btnptpplusx.Enabled = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
        //    }
        //}


        private void btnJogForward_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    if (txtJogSpeed.Text.Trim() == "")
                    {
                        //MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("PleaseEnterSpeed"),
                            Localization.LocalizationProvider.GetString("ManualScreen"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToDouble(txtJogSpeed.Text) > 0 && Convert.ToDouble(txtJogSpeed.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Jog(0, Convert.ToDouble(txtJogSpeed.Text), ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                    }
                    else
                    {
                        //MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterSpeedGreaterThanZeroAndLessThanAxisParameterSpeed"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                        return;
                    }
                    //ServoAxis.Jog(0, Convert.ToDouble(txtJogSpeed.Text), GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnJogForward_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.StopJog();
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnJogReverse_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    if (txtJogSpeed.Text.Trim() == "")
                    {
                        //MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("PleaseEnterSpeed"),
                            Localization.LocalizationProvider.GetString("ManualScreen"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToDouble(txtJogSpeed.Text) > 0 && Convert.ToDouble(txtJogSpeed.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Jog(1, Convert.ToDouble(txtJogSpeed.Text), ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                    }
                    else
                    {
                        //MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("PleaseEnterSpeedGreaterThanZeroAndLessThanAxisParameterSpeed"),
                            Localization.LocalizationProvider.GetString("ManualScreen"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                    //ServoAxis.Jog(1, Convert.ToDouble(txtJogSpeed.Text), GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnJogReverse_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.StopJog();
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void PnlVacuumMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void HandleGlobalError(ErrorInfo info)
        {
            richTextBoxStatus.Clear();
            richTextBoxStatus.ReadOnly = true;
            richTextBoxStatus.BorderStyle = BorderStyle.None;



            if (info.Exception != null)
            {
                AppendText("Function Name: ", info.FunctionName);
                AppendText("\nI/O Name: ", info.IOName);
                AppendText("\nException: ", info.Message);
            }
            else if (info.ErrorCode != "0")
            {
                AppendText("Function Name: ", info.FunctionName);
                AppendText("\nI/O Name: ", info.IOName);
                AppendText("\nMessage: ", info.Message);
                AppendText("\nError Code: ", info.ErrorCode);
            }
        }

        void AppendText(string stsHeader, string stsMessage)
        {
            richTextBoxStatus.SelectionColor = Color.Blue;
            richTextBoxStatus.SelectionFont = new Font(richTextBoxStatus.Font, FontStyle.Bold);
            richTextBoxStatus.AppendText(stsHeader);
            //richTextBoxStatus.SelectionColor = (info.ErrorCode == "0") ? Color.Black : Color.Red;
            richTextBoxStatus.SelectionFont = new Font(richTextBoxStatus.Font, FontStyle.Regular);
            richTextBoxStatus.AppendText(stsMessage);
        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabControl2.SelectedIndex == 1)
                {
                    //ServoAxis = UIGlobalVariable.MotorObj[stepperIndex + GlobalVariable.ServoRows.Count()];
                }


                if (tabControl2.SelectedTab != tabPageVacuum)
                {
                    VacForm.btnCloseAll_Click(null, null);
                }

                if (tabControl2.SelectedTab != tabPageCylinder)
                {
                    CylForm.btnCloseAll_Click(null, null);
                }
                /* if (tabControl2.SelectedIndex == 4)
                 {
                     *//*if (!ObjectList.Robot.IsConnected)
                     {
                         btnRBTtrigger.Enabled = true;
                         lblrobotconnstatus.BackColor = Color.Lime;
                     }
                     else
                     {
                         btnRBTtrigger.Enabled = false;
                         lblrobotconnstatus.BackColor = Color.Maroon;
                     }*//* //Preji
                 }*/
                /* if (tabControl2.SelectedIndex == 5)
                 {
                     *//*TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbCCD.SelectedItem).Key];
                     if (TCPObj != null && TCPObj.IsConnected)
                     {
                         lblCCDConnStatus.BackColor = Color.Lime;
                         btnCCDTrigger.Enabled = true;
                     }
                     else
                     {
                         lblCCDConnStatus.BackColor = Color.Maroon;
                         btnCCDTrigger.Enabled = false;
                     }*//* //Preji
                 }*/
                /* if (tabControl2.SelectedIndex == 6)
                 {
                     if (cmbCOMPort.SelectedItem == null)
                         return;


                     if (UIGlobalVariable.lightcontrol_recipe.Count > 0)
                     {
                         AddColourCodesToCombo();
                         cmbOPTSend.SelectedIndex = 0;
                     }
                     else
                     {
                         cmbOPTSend.Items.Clear();
                         MessageBox.Show("Recipe is not configured for selected light control ");
                         return;
                     }
                 }*/
                if (tabControl2.TabPages.Equals(this.tabPageScanner))
                {
                    TCPObj = ObjectList.ScnrObj[(int)((dynamic)cmbScanner.SelectedItem).Key];
                    if (TCPObj != null && TCPObj.IsConnected)
                    {
                        lblScanrConStatus.BackColor = Color.Lime;
                        btnScannerTrigger.Enabled = true;

                    }
                    else
                    {
                        lblScanrConStatus.BackColor = Color.Maroon;
                        btnScannerTrigger.Enabled = false;
                    } //Preji
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnPTP_Move_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPTP_Start.Text.Trim() == "")
                {
                    //MessageBox.Show("Please enter start position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterStartPosition"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                if (txtPTP_End.Text.Trim() == "")
                {
                    //MessageBox.Show("Please enter end position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterEndPosition"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                if (txtPTP_Speed.Text.Trim() == "")
                {
                    //MessageBox.Show("Please enter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterSpeed"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                if (Convert.ToDouble(txtPTP_Speed.Text) > 0 && Convert.ToDouble(txtPTP_Speed.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                {
                    if (ServoAxis != null)
                    {
                        Task.Run(() => MovePTP());
                    }
                }
                else
                {
                    //MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseEnterSpeedGreaterThanZeroAndLessThanAxisParameterSpeed"),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                //if (ServoAxis != null)
                //{
                //    Task.Run(() => MovePTP());
                //}

            }
            catch (Exception)
            {

                //throw;
            }
        }

        public async Task MovePTP()
        {
            try
            {
                double dTargetstart = 0;
                double dTargetend = 0;
                double speedValue = 0;
                int iteration = Convert.ToInt32(txtIteration.Text.Trim());
                int waittime = Convert.ToInt32(txtWait.Text.Trim());
                int Maxptpwaitingtime = int.Parse(ConfigurationManager.AppSettings["PtpWaitingTime"]);
                int Maxptpiterationcount = int.Parse(ConfigurationManager.AppSettings["PtpIterationCount"]);
                if (0 < waittime && waittime > Maxptpwaitingtime)
                {
                    //MessageBox.Show($"Please enter Waiting time greater than 0 Less than {Maxptpwaitingtime}", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show(
                         string.Format(
                             Localization.LocalizationProvider.GetString("PleaseEnterWaitingTimeGreaterThanZeroLessThan"),
                             Maxptpwaitingtime),
                         Localization.LocalizationProvider.GetString("ManualScreen"),
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Information);
                    return;
                }
                if (0 < iteration && iteration > Maxptpiterationcount)
                {
                    //MessageBox.Show($"Please enter Iteration count greater than 0 Less than {Maxptpiterationcount}", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show(
                        string.Format(
                            Localization.LocalizationProvider.GetString("PleaseEnterIterationCountGreaterThanZeroLessThan"),
                            Maxptpiterationcount),
                        Localization.LocalizationProvider.GetString("ManualScreen"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                for (int i = 0; i < iteration; i++)
                {
                    if (isstoped)
                    {
                        isstoped = false;
                    }
                    dTargetstart = Convert.ToDouble(txtPTP_Start.Text);
                    speedValue = Convert.ToDouble(txtPTP_Speed.Text);
                    if (ServoAxis.Move_Abs(dTargetstart, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 15000, true))
                    {
                        //lbl_Servo_TargetPosition.Text = dTargetstart.ToString();
                    }
                    else
                    {
                        return;
                    }


                    await Task.Delay(waittime * 1000);


                    dTargetend = Convert.ToDouble(txtPTP_End.Text);
                    speedValue = Convert.ToDouble(txtPTP_Speed.Text);

                    if (ServoAxis.Move_Abs(dTargetend, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 15000, true))
                    {
                        //lbl_Servo_TargetPosition.Text = dTargetstart.ToString();
                    }
                    else
                    {
                        return;
                    }

                    await Task.Delay(waittime * 1000);

                }

                //MessageBox.Show("Point To Point Process Completed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PointToPointProcessCompleted"),
                    Localization.LocalizationProvider.GetString("ManualScreen"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);



            }
            catch (Exception)
            {

                //throw;
            }
        }

        private void btnPTP_Stop_Click(object sender, EventArgs e)
        {
            try
            {
                isstoped = true;
                ServoAxis.Stop();
            }
            catch (Exception)
            {

                //throw;
            }
        }

        #region Robot Functions

        private void cmbRBTmodeselect_SelectedIndexChanged(object sender, EventArgs e)
        {
            int RoboSelectionMode;
            try
            {
                if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                {
                    RoboSelectionMode = 1;
                }
                else
                {
                    RoboSelectionMode = 0;
                }
                if (cmbRBTmodeselect.SelectedIndex == 0)
                {
                    txtsendrobotcommand.Text = $"AUTO_MODE,1,0,Auto_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 1)
                {
                    txtsendrobotcommand.Text = $"MANUAL_MODE,1,0,Manual_mode_Selected,999.999,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 2)
                {
                    txtsendrobotcommand.Text = $"INITIALIZATION_MODE,1,0,Initialization_mode_Selected,1,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 3)
                {
                    txtsendrobotcommand.Text = $"CALIBRATION_MODE,1,0,Calibration_mode_Selected,999.999,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 4)
                {
                    txtsendrobotcommand.Text = $"RECIPE_MODE,1,0,Recipe_mode_Selected,999.999,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        /*private void btnconnect_Click(object sender, EventArgs e)
        {
            try
            {
                Robot.RbtResetProgram();

                if (!ObjectList.Robot.IsConnected)
                {
                    if (ObjectList.Robot.Connect() && ObjectList.RobotSts.Connect() && ObjectList.RobotErr.Connect())
                    {
                        btnRBTtrigger.Enabled = true;
                        lblrobotconnstatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        btnRBTtrigger.Enabled = false;
                        lblrobotconnstatus.BackColor = Color.Maroon;
                    }
                }
                else
                {
                    btnRBTtrigger.Enabled = true;
                    lblrobotconnstatus.BackColor = Color.Lime;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }*/

        /*private void btnRBTtrigger_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbRBTmodeselect.SelectedIndex == 2)
                {
                    RoboResult = ObjectList.Robot.RobotSendandReceivesync(txtsendrobotcommand.Text, UIGlobalVariable.g_RobotretryCount);
                }
                else
                {
                    RoboResult = ObjectList.Robot.RobotSendandReceivesync(txtsendrobotcommand.Text, UIGlobalVariable.g_RobotretryCount, false, true);

                }

                if (!string.IsNullOrEmpty(RoboResult))
                {
                    if (RoboResult.ToLower() == "timeout")
                    {
                        AlarmHelper.TriggerAlarmAsync(ECode.Robot_Receive_TimeOut_Error, true, 1);
                        return;
                    }
                    else if (RoboResult.ToLower() == "alarm")
                    {
                        AlarmHelper.TriggerAlarmAsync(ECode.Robot_Alarm_Error, true, 1);
                        return;
                    }
                    //if (RoboResult.Split(',')[0].ToUpper() == cmbRBTmodeselect.SelectedValue.ToString().ToUpper())
                    {
                        txtreceivecommnd.Text = RoboResult;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }*/

        /*private void btnDisConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (ObjectList.Robot.IsConnected)
                {
                    ObjectList.Robot.Disconnect();
                    ObjectList.RobotSts.Disconnect();
                    ObjectList.RobotErr.Disconnect();
                    lblrobotconnstatus.BackColor = Color.Maroon;
                    btnRBTtrigger.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Robot is already disconnected", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }*/
        #endregion

        #region Vision Functions

        /// <summary>
        /// Connect CCD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
       /* private void btnCCDConnect_Click(object sender, EventArgs e)
        {
            try
            {
                //TCPObj = ObjectList.CCDObj[cmbCCD.SelectedIndex];
                if (cmbCCD.SelectedItem != null)
                {
                    TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbCCD.SelectedItem).Key];
                }
                else
                {
                    MessageBox.Show("can't connect !. selected item is empty");
                    return;
                }

                if (!TCPObj.IsConnected)
                {
                    if (TCPObj.Connect())
                    {
                        btnCCDTrigger.Enabled = true;
                        lblCCDConnStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        btnCCDTrigger.Enabled = false;
                        lblCCDConnStatus.BackColor = Color.Maroon;
                        MessageBox.Show("Connection failed", "TCP Connect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    lblCCDConnStatus.BackColor = Color.Lime;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }*/

        /// <summary>
        /// Trigger CCD Commands
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCCDTrigger_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TCPObj.IsConnected)
                {
                    //MessageBox.Show("Connection failed", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("ConnectionFailed"),
                        Localization.LocalizationProvider.GetString("TCPTrigger"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                if (!string.IsNullOrEmpty(txtSendCmd.Text))
                {
                    txtRecivdCmd.Text = "";

                    if (TCPObj.Send(txtSendCmd.Text.Trim()))
                    {
                        Thread.Sleep(100);
                        string ScnrResult = TCPObj.Receive(600001);
                        txtRecivdCmd.Text = ScnrResult;
                    }
                }
                else
                {
                    //MessageBox.Show("Send is empty", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("SendIsEmpty"),
                        Localization.LocalizationProvider.GetString("TCPTrigger"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnCamDisConnect_Click(object sender, EventArgs e)
        {
            TCPObj.Disconnect();
            btnCCDTrigger.Enabled = false;
            lblCCDConnStatus.BackColor = Color.Maroon;
        }
        #endregion

        #region Scanner Functions

        /// <summary>
        /// Connect Scanner
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnScannerConnect_Click(object sender, EventArgs e)
        {
            try
            {
                //TCPObj = ObjectList.ScnrObj[cmbScanner.SelectedIndex];

                if (cmbScanner.SelectedItem != null)
                {
                    TCPObj = ObjectList.ScnrObj[(int)((dynamic)cmbScanner.SelectedItem).Key];
                }
                else
                {
                    //MessageBox.Show("can't connect !. selected item is empty");
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("CannotConnectSelectedItemIsEmpty"),
                        Localization.LocalizationProvider.GetString("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!TCPObj.IsConnected)
                {
                    if (TCPObj.Connect())
                    {
                        lblScanrConStatus.BackColor = Color.Lime;
                        btnScannerTrigger.Enabled = true;
                    }
                    else
                    {
                        lblScanrConStatus.BackColor = Color.Maroon;
                        btnScannerTrigger.Enabled = false;
                    }
                }
                else
                {
                    lblScanrConStatus.BackColor = Color.Lime;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Trigger Scanner
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnScannerTrigger_Click(object sender, EventArgs e)
        {
            try
            {

                //ObjectList.Senddata_Grad_Verfy(txtScannerSend.Text);
                if (!TCPObj.IsConnected)
                {
                    //MessageBox.Show("Connection failed", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("ConnectionFailed"),
                        Localization.LocalizationProvider.GetString("TCPTrigger"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                //Task.Run(() => Laser_Marking_Auto_Process());

                //SFCSMethod.GetMoInfoApi("AVA49250071704340056002");
                //SFCSMethod.UploadEngravingStatusApi("J8NHR20000000015UU,J8NHR20000100015UU,J8NHR20000200015UU,J8NHR20000300015UU,J8NHR20000400015UU,J8NHR20000500015UU,J8NHR20000600015UU,J8NHR20000700015UU", "admin");

                //if (!string.IsNullOrEmpty(txtScannerSend.Text))
                //{
                //    txtScannerRecieve.Text = "";

                //    if (TCPObj.Send(txtScannerSend.Text.Trim()))
                //    {
                //        Thread.Sleep(100);
                //        string ScnrResult = TCPObj.Receive(600001);

                //        if (!string.IsNullOrEmpty(ScnrResult))
                //        {
                //            ScnrResult = ScnrResult.Replace("\r\n", "");
                //            char lastChar = ScnrResult[ScnrResult.Length - 1];
                //            txtScannerRecieve.Text = lastChar.ToString();
                //        }


                //    }
                //}
                //else
                //{
                //    MessageBox.Show("Send is empty", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
            // Task.Run(() => Laser_Marking_Auto_Process());
        }

        //public static async Task Laser_Marking_Auto_Process()
        //{
        //    await SeqGlobalClass.LaserDotPrint();

        //    string data = "go30QEmekSXxjFYgS6";
        //    string data1 = "go30QEmekSXxjFYgS7";
        //    string data2 = "go30QEmekSXxjFYgS8";
        //    string data3 = "go30QEmekSXxjFYgS9";
        //    string data4 = "go30QEmekSXxjFYgS0";
        //    string data5 = "go30QEmekSXxjFYgS1";
        //    string data6 = "go30QEmekSXxjFYgS2";
        //    string data7 = "go30QEmekSXxjFYgS3";

        //    SeqGlobalClass.Laser_Marking_data = "BLK=000,CharacterString=" + data + ",BLK=003,CharacterString=" + data1
        //   + ",BLK=006,CharacterString=" + data2 + ",BLK=009,CharacterString=" + data3 + ",BLK=012,CharacterString=" + data4
        //   + ",BLK=015,CharacterString=" + data5 + ",BLK=018,CharacterString=" + data6 + ",BLK=021,CharacterString=" + data7
        //   + "";

        //    string cmd_3 = "WX,JOB=" + SeqGlobalClass.DMC_Scan_type + "," + SeqGlobalClass.Laser_Marking_data;
        //    string resp = await ObjectList.LaserMarker.TCPTrigger(cmd_3, 1);
        //    Thread.Sleep(100);
        //    string cmd_4 = "NT";
        //    string response_4 = await ObjectList.LaserMarker.TCPTrigger(cmd_4, 1);
        //    SeqGlobalClass.Laser_Marking_status = false;

        //}

        private void btnScnrDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                TCPObj.Disconnect();
                btnScannerTrigger.Enabled = false;
                lblScanrConStatus.BackColor = Color.Maroon;

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }
        #endregion

        #region OPT Related Functions

        /*  private void btnOPTConnect_Click(object sender, EventArgs e)
          {
              try
              {
                  //COMPortObj = ObjectList.COMObj[cmbCOMPort.SelectedIndex];

                  if (cmbCOMPort.SelectedItem != null)
                  {
                      COMPortObj = ObjectList.COMObj[(int)((dynamic)cmbCOMPort.SelectedItem).Key];
                      //btnOPTTrigger.Enabled = true;
                  }
                  else
                  {
                      //btnOPTTrigger.Enabled = false;
                      MessageBox.Show("can't connect !. selected item is empty");
                      return;
                  }

                  if (COMPortObj != null && !COMPortObj.Connect_OPT())
                  {
                      //btnOPTTrigger.Enabled = false; 
                      MessageBox.Show("OPT Controller Connection Failed !", "OPT Connection", MessageBoxButtons.OK,
                          MessageBoxIcon.Warning);
                  }
              }
              catch (Exception ex)
              {
                  Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
              }
          }

          private void btnOPTTrigger_Click(object sender, EventArgs e)
          {
              try
              {
                  COMPortObj = ObjectList.COMObj[cmbCOMPort.SelectedIndex];
                  string selectedColour = cmbOPTSend.SelectedItem.ToString();

                  List<int> values = UIGlobalVariable.lightcontrol_recipe[selectedColour];
                  if (values.Count < 4)
                  {
                      MessageBox.Show("Not enough values for selected colour!");
                      return;
                  }

                  if (COMPortObj != null &&
                      !COMPortObj.Write_OPT(values[0], values[1], values[2], values[3]))
                  {
                      MessageBox.Show("OPT Controller Send Failed !", "OPT Connection",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                  }

              }
              catch (Exception ex)
              {
                  Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
              }
          }

          private void btnOPTDisconnect_Click(object sender, EventArgs e)
          {
              try
              {
                  COMPortObj = ObjectList.COMObj[cmbCOMPort.SelectedIndex];

                  if (COMPortObj != null && !COMPortObj.Disconnect_OPT())
                  {
                      MessageBox.Show("OPT Controller Connection Failed !", "OPT Connection", MessageBoxButtons.OK,
                          MessageBoxIcon.Warning);
                  }
                  //else
                  //{
                  //    btnOPTTrigger.Enabled = false;
                  //}
              }
              catch (Exception ex)
              {
                  Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
              }
          }*/

        private void cmbOPTSend_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion


        #region CONVEYOR STEPPER 


        public void LoadConveyorMotor()
        {
            cmbConveyorStepperCombo.SelectedIndexChanged -= cmbConveyorStepperCombo_SelectedIndexChanged;

            if (StepperObjects.StepperMotorObj != null &&
                StepperObjects.StepperMotorObj.Count > 0 &&
                cmbConveyorStepperCombo != null)
            {
                var motorList = StepperObjects.StepperMotorObj
                    .Where(x => x.Value.AxisEnabled == false)
                    .Select(kv => new
                    {
                        Key = kv.Key,
                        Motor = (IO_Stepper.IO_Stepper)kv.Value.StepperInstance,
                        Name = (IO_Stepper.IO_Stepper)kv.Value.StepperInstance != null ?
            kv.Value.MotorName : "Unnamed Motor"
                    }).ToList();
                cmbConveyorStepperCombo.DataSource = motorList;
                cmbConveyorStepperCombo.DisplayMember = "Name";
                cmbConveyorStepperCombo.ValueMember = "Key";
                if (motorList.Count > 0)
                {
                    cmbConveyorStepperCombo.SelectedIndex = 0;
                    cmbConveyorStepperCombo_SelectedIndexChanged(cmbConveyorStepperCombo,
                    EventArgs.Empty);
                }
                else
                {
                    tabControl2.TabPages.RemoveByKey("tabPageStepper");
                }
            }
            groupBox40.Enabled = false;
            cmbConveyorStepperCombo.SelectedIndexChanged += cmbConveyorStepperCombo_SelectedIndexChanged;
        }

        private void cmbConveyorStepperCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConvStepperStatus();
        }

        private void Conv_Forward_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                if (!stepper.AlarmHappen)
                {
                    //MessageBox.Show("Clear Alarm!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("ClearAlarm"),
                        Localization.LocalizationProvider.GetString("Information"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                    return;
                }
                bool success = stepper.Forward();
            }
        }

        private void Conv_Reverse_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                if (!stepper.AlarmHappen)
                {
                    //MessageBox.Show("Clear Alarm!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("ClearAlarm"),
                        Localization.LocalizationProvider.GetString("Information"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                    return;
                }

                bool success = stepper.Reverse();
            }
        }

        private void Conv_Stop_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                bool success = stepper.Stop();
            }
        }

        private void Conv_Reset_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                bool success = stepper.AlarmReset();
            }
        }

        private IO_Stepper.IO_Stepper GetSelectedStepper()
        {
            var selectedItem = cmbConveyorStepperCombo.SelectedItem;
            if (selectedItem != null)
            {
                // Your DataSource is an anonymous type: { Key, MotorName, Stepper }
                dynamic item = selectedItem;
                return item.Motor;
            }
            return null;
        }
        private void UpdateConvStepperStatus()
        {
            if (cmbConveyorStepperCombo.SelectedItem is object selected)
            {
                var stepper = ((dynamic)selected).Motor;

                bool alarm = !stepper.AlarmHappen;

                Conv_Status.BackColor = alarm ? Color.Maroon : Color.Lime;
                Conv_Status.ForeColor = Color.Black;
                Conv_Status.Text = alarm ? "Alarm !" : "Ready";
            }
        }

        #endregion

        private void txtServoX_Targetposition_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "MCpositionLen", e, allowDecimal: true, allowMinus: true);
        }

        private void txtServoX_Targetspeed_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "MCSpeedLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtHome_Velocity_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "HCVelocityLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtJogSpeed_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "JCSpeedLenLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtPTP_Start_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCStartPositionLen", e, allowDecimal: true, allowMinus: true);
        }

        private void txtPTP_End_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCEndPositionLen", e, allowDecimal: true, allowMinus: true);
        }

        private void txtPTP_Speed_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCSpeedLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtWait_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCWaitLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtIteration_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCIterationLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtSpeed_CrrCny1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "CrrCynSpeedLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtHome_Velocity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            }
        }

        private void cmbScanner_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TCPObj = ObjectList.ScnrObj[(int)((dynamic)cmbScanner.SelectedItem).Key];
                if (TCPObj.IsConnected)
                {
                    lblScanrConStatus.BackColor = Color.Lime;
                    btnScannerTrigger.Enabled = true;

                }
                else
                {
                    lblScanrConStatus.BackColor = Color.Maroon;
                    btnScannerTrigger.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void cmbCOMPort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AddColourCodesToCombo()
        {
            foreach (var kv in UIGlobalVariable.lightcontrol_recipe)
            {
                cmbOPTSend.Items.Add(kv.Key);
            }
        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }


        private void lblServoEnableColor_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }




        #region Manual Laser Marking interface

        private static string sn1 = string.Empty;
        private static string sn2 = string.Empty;
        private static string sn3 = string.Empty;
        private static string sn4 = string.Empty;
        private static string sn5 = string.Empty;
        private static string sn6 = string.Empty;
        private static string sn7 = string.Empty;
        private static string sn8 = string.Empty;
        private static string ManLaser_Marking_data = string.Empty;
        private static string MGet_Random_Data = string.Empty;
        private static string ManDMC_Scan_type = "0015";

        private static bool Mblk1 = false;
        private static bool Mblk2 = false;
        private static bool Mblk3 = false;
        private static bool Mblk4 = false;
        private static bool Mblk5 = false;
        private static bool Mblk6 = false;
        private static bool Mblk7 = false;
        private static bool Mblk8 = false;

        private void blk1_CheckedChanged(object sender, EventArgs e)
        {
            if (blk1.Checked == false)
            {
                //txt_sn1.Clear();
            }
        }

        private void blk2_CheckedChanged(object sender, EventArgs e)
        {
            if (blk2.Checked == false)
            {
                //txt_sn2.Clear();
            }
        }

        private void blk3_CheckedChanged(object sender, EventArgs e)
        {
            if (blk3.Checked == false)
            {
                //txt_sn3.Clear();
            }
        }

        private void blk4_CheckedChanged(object sender, EventArgs e)
        {
            if (blk4.Checked == false)
            {
                //txt_sn4.Clear();
            }
        }

        private void blk5_CheckedChanged(object sender, EventArgs e)
        {
            if (blk5.Checked == false)
            {
                //txt_sn5.Clear();
            }
        }

        private void blk6_CheckedChanged(object sender, EventArgs e)
        {
            if (blk6.Checked == false)
            {
                //txt_sn6.Clear();
            }
        }

        private void blk7_CheckedChanged(object sender, EventArgs e)
        {
            if (blk7.Checked == false)
            {
                //txt_sn7.Clear();
            }
        }

        private void blk8_CheckedChanged(object sender, EventArgs e)
        {
            if (blk8.Checked == false)
            {
                //txt_sn8.Clear();
            }
        }

        #region Step 1 Move to Stopping Position
        /// <summary>
        /// Step 1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void button38_Click(object sender, EventArgs e)
        {
            try
            {
                if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Inplace_Pres_Fb])
                {
                    //MessageBox.Show("Another Pallet is Inside Please Reset and Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("AnotherPalletIsInsidePleaseResetAndTryAgain"),
                        Localization.LocalizationProvider.GetString("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-1 Stopping Position", "Another Pallet is Inside Please Reset and Try Again", "");
                    return;
                }

                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Bar_Light_On_Command);
                bool[] stoppers = await Task.WhenAll(SeqGlobalClass.LHLifterStoppingAsync(), SeqGlobalClass.RHLifterStoppingAsync());

                if (stoppers[0] == true && stoppers[1] == true)
                {
                    if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Stoping_Pos_Fb]
                        && ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Stoping_Pos_Fb])
                    {
                        Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-1 Stopping Position", "Lifter Moved to Stopping Poition.", "");
                        ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Carr_Conv_Rdy_To_Rece_Ety_Side);

                        if (await SeqGlobalClass.Conveyor1EntryPassAsync())
                        {
                            ScannerTrigger.Enabled = true;
                            step2box.Enabled = true;
                            step1box.Enabled = false;
                            Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-1 Stopping Position", "Carrier Moved to Scanning Position", "");
                        }
                        else
                        {
                            ScannerTrigger.Enabled = false;
                            step2box.Enabled = false;
                            step1box.Enabled = true;
                            //MessageBox.Show("Butting Sensor Not Sensed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            MessageBox.Show(
                                Localization.LocalizationProvider.GetString("ButtingSensorNotSensed"),
                                Localization.LocalizationProvider.GetString("Error"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        ScannerTrigger.Enabled = false;
                        step2box.Enabled = false;
                        step1box.Enabled = true;
                        //MessageBox.Show("Lifte LH/RH Stopping Position Not Sensed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("LifterLHRHStoppingPositionNotSensed"),
                            Localization.LocalizationProvider.GetString("Error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                else
                {
                    ScannerTrigger.Enabled = false;
                    step2box.Enabled = false;
                    step1box.Enabled = true;
                    //MessageBox.Show("Lifter LH/RH Stopping Position Not Sensed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("LifterLHRHStoppingPositionNotSensed"),
                        Localization.LocalizationProvider.GetString("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "button38_Click()", ex.Message, ex.ToString());
            }
        }

        #endregion

        #region Step 2 Check Panel Status

        /// <summary>
        /// Step 2
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ScannerTrigger_Click(object sender, EventArgs e)
        {
            try
            {
                string response = await Scanner1SendReceive("||>trigger on");

                if (!string.IsNullOrEmpty(response) && response != "Error" && response != "Timeout")
                {
                    unitSerialNumberStep2txt.Text = response;
                    step_4_usn_txt.Text = response;
                    step2Result.Text = "Unit Serial Number Scanned. Please Validate with SFCS!!";

                    Step_2_Validate.Enabled = true;
                    ScannerTrigger.Enabled = false;

                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-2 Check Panel Status", "Unit Serial Number Scan Success USN : " + response, "");
                    #endregion
                }
                else
                {
                    Step_2_Validate.Enabled = false;
                    ScannerTrigger.Enabled = true;
                    unitSerialNumberStep2txt.Text = string.Empty;
                    step_4_usn_txt.Text = string.Empty;
                    step2Result.Text = "Unit Serial Number Scan Failed. Please Clean and try again";

                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-2 Check Panel Status", "Unit Serial Number Scan Failed Result : " + response, "");
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "ScannerTrigger_Click()", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Step 2 Scanner
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public static async Task<string> Scanner1SendReceive(string val)
        {
            try
            {
                var scanner = ObjectList.Scanner1;
                if (!scanner.IsConnected)
                {
                    scanner.Connect();
                    return "Error";
                }
                string sendCmd = val + "\r\n";
                string result = await scanner.SendAndReceiveAsync(sendCmd);
                string res = result.TrimEnd('\r', '\n');
                return res;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "Scanner1SendReceive()", ex.Message, ex.ToString());
                return "Error";
            }
        }

        /// <summary>
        /// Step 2 Validate Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Step_2_Validate_Click(object sender, EventArgs e)
        {
            try
            {
                step2Result.Text = "Getting Details...";
                string moNumber = await GetMoInfoApiManual(unitSerialNumberStep2txt.Text);

                if (!string.IsNullOrEmpty(moNumber) && moNumber != "NG" && moNumber != "Error")
                {
                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-2 Check Panel Status", "MoNumber Check Success MONumber : " + moNumber, "");
                    #endregion

                    string statusOfPanel = await GetAwaitingEngravingUsnListApiManual(unitSerialNumberStep2txt.Text);

                    if (!string.IsNullOrEmpty(statusOfPanel) && statusOfPanel.Split('/')[0] != "NA" && statusOfPanel.Split('/')[0] != "Error")
                    {
                        if (statusOfPanel.Split('/')[0] != "OK")
                        {
                            step2Result.Text = "Panel already passed... Proceed with Manual Marking!!..." + "\n" + "Status :" + statusOfPanel;
                            #region Running Log
                            Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-2 Check Panel Status", "Panel already passed... Proceed with Manual Marking!!", "");
                            #endregion

                            ScannerTrigger.Enabled = true;
                            Step_2_Validate.Enabled = false;

                            step2box.Enabled = false;
                            step3box.Enabled = true;
                        }
                        else
                        {
                            step2Result.Text = "Panel is not SFC Passed. Kindly Proceed with the Auto Run!!";
                            ScannerTrigger.Enabled = true;
                            Step_2_Validate.Enabled = false;
                            step2box.Enabled = false;
                            step7box.Enabled = true;

                            #region Running Log
                            Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-2 Check Panel Status", "Panel is not SFC Passed. Kindly Proceed with the Auto Run!!", "");
                            #endregion
                        }
                    }
                    else
                    {
                        ScannerTrigger.Enabled = true;
                        Step_2_Validate.Enabled = false;
                        step2Result.Text = "Failed to Get Data. Please try again";
                        #region Running Log
                        Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-2 Check Panel Status", "Failed to Get Data. Please try again", "");
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "Step_2_Validate_Click()", ex.Message, ex.ToString());
            }
        }


        #endregion

        #region Step 3 Lifting Position

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Lifiting_Click_Click(object sender, EventArgs e)
        {
            try
            {
                bool[] sts = await Task.WhenAll(SeqGlobalClass.LHLifterLiftingAsync(pollInterval: ConfigGlobalClass.liftLH)
                    , SeqGlobalClass.RHLifterLiftingAsync(pollInterval: ConfigGlobalClass.liftRH));

                if (sts[0] == true && sts[1] == true)
                {
                    if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb]
                    && ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])
                    {
                        step3box.Enabled = false;
                        step4box.Enabled = true;
                        #region Running Log
                        Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-3 Lifting Position", "Lifter Moved to Lifting Poition.", "");
                        #endregion
                    }
                    else
                    {
                        step3box.Enabled = true;
                        step4box.Enabled = false;
                        //MessageBox.Show("Lifter LH/RH Lifting Position Not Sensed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("LifterLHRHLiftingPositionNotSensed"),
                            Localization.LocalizationProvider.GetString("Error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                else
                {
                    step3box.Enabled = true;
                    step4box.Enabled = false;
                    //MessageBox.Show("Lifter LH/RH Lifting Position Not Sensed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("LifterLHRHLiftingPositionNotSensed"),
                        Localization.LocalizationProvider.GetString("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "Lifiting_Click_Click()", ex.Message, ex.ToString());
            }
        }

        #endregion

        #region Step 4 Job Assign

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void SetJobNo_Click_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(jobNo.Text))
                {
                    ManDMC_Scan_type = jobNo.Text;

                    string cmd_2 = "GA," + ManDMC_Scan_type;
                    string response_2 = await ObjectList.LaserMarker.TCPTrigger(cmd_2, 3);

                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-4 Job Assign", response_2, "");
                    #endregion

                    Step_4_generate.Enabled = true;
                    step4box.Enabled = false;
                    step5box.Enabled = true;
                }
                else
                {
                    Step_4_generate.Enabled = false;
                    step4box.Enabled = true;
                    step5box.Enabled = false;
                    //MessageBox.Show("Please Provide Job Number to Proceed!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseProvideJobNumberToProceed"),
                        Localization.LocalizationProvider.GetString("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "SetJobNo_Click_Click()", ex.Message, ex.ToString());
            }
        }

        #endregion

        #region Step 5 Data Assign

        /// <summary>
        /// Manual Entry Confirm
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void manualEntryConfirm_Click(object sender, EventArgs e)
        {
            if (manualEntryConfirm.Checked)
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
                    }
                    else
                    {
                        manualEntryConfirm.Checked = false;
                    }
                }
            }

            if (manualEntryConfirm.Checked)
            {
                TextBox[] txtboxes = { txt_sn1, txt_sn2, txt_sn3, txt_sn4, txt_sn5, txt_sn6, txt_sn7, txt_sn8 };
                for (int i = 0; i < txtboxes.Length; i++)
                {
                    txtboxes[i].Enabled = manualEntryConfirm.Checked;
                    txtboxes[i].Clear();
                }

                Step_4_generate.Enabled = !manualEntryConfirm.Checked;
            }
            else
            {
                TextBox[] txtboxes = { txt_sn1, txt_sn2, txt_sn3, txt_sn4, txt_sn5, txt_sn6, txt_sn7, txt_sn8 };
                for (int i = 0; i < txtboxes.Length; i++)
                {
                    txtboxes[i].Enabled = manualEntryConfirm.Checked;
                    txtboxes[i].Clear();
                }

                Step_4_generate.Enabled = !manualEntryConfirm.Checked;
            }
        }

        /// <summary>
        /// Generate Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Step_4_generate_Click(object sender, EventArgs e)
        {
            try
            {
                string usn = step_4_usn_txt.Text;
                DataTable dt = await GetSfcData(usn);

                if (dt.Rows.Count == 0)
                {
                    Step_4_generate.Enabled = true;
                    step_4_save.Enabled = false;
                    //MessageBox.Show("No Data Found from DB.. Kindly proceed with Manual Writting", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("NoDataFoundFromDBKindlyProceedWithManualWriting"),
                        Localization.LocalizationProvider.GetString("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                string[] serialNumbers = dt.Rows[0].Field<string>("SerialNumbers").Split(',');

                txt_sn1.Text = serialNumbers[0];
                txt_sn2.Text = serialNumbers[1];
                txt_sn3.Text = serialNumbers[2];
                txt_sn4.Text = serialNumbers[3];
                txt_sn5.Text = serialNumbers[4];
                txt_sn6.Text = serialNumbers[5];
                txt_sn7.Text = serialNumbers[6];
                txt_sn8.Text = serialNumbers[7];

                Step_4_generate.Enabled = false;
                step_4_save.Enabled = true;

                #region Running Log
                Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "Data Retrieved from DB SNS : " + string.Join(",", serialNumbers), "");
                #endregion
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "Step_4_generate_Click()", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Save Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void step_4_save_Click(object sender, EventArgs e)
        {
            try
            {
                //DialogResult popup = MessageBox.Show("Do you Want to save the Details for Marking?..", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                DialogResult popup = MessageBox.Show(
                    Localization.LocalizationProvider.GetString("DoYouWantToSaveTheDetailsForMarking"),
                    Localization.LocalizationProvider.GetString("Warning"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (popup == DialogResult.Yes)
                {
                    Mblk1 = blk1.Checked;
                    Mblk2 = blk2.Checked;
                    Mblk3 = blk3.Checked;
                    Mblk4 = blk4.Checked;
                    Mblk5 = blk5.Checked;
                    Mblk6 = blk6.Checked;
                    Mblk7 = blk7.Checked;
                    Mblk8 = blk8.Checked;

                    sn1 = txt_sn1.Text;
                    sn2 = txt_sn2.Text;
                    sn3 = txt_sn3.Text;
                    sn4 = txt_sn4.Text;
                    sn5 = txt_sn5.Text;
                    sn6 = txt_sn6.Text;
                    sn7 = txt_sn7.Text;
                    sn8 = txt_sn8.Text;

                    if (await LaserMarkingManualMode())
                    {
                        #region Running Log
                        Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "Cavities Selected for marking", "");
                        #endregion

                        if (Mblk1 || Mblk2 || Mblk3 || Mblk4 || Mblk5 || Mblk6 || Mblk7 || Mblk8)
                        {
                            step5box.Enabled = false;
                            step6box.Enabled = true;
                            laserTrigger.Enabled = true;

                            #region Running Log
                            Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "Cavities Selected for marking", "");
                            #endregion
                        }
                        else
                        {
                            step5box.Enabled = true;
                            step6box.Enabled = false;
                            laserTrigger.Enabled = false;
                            #region Running Log
                            Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "No Cavity has been selected", "");
                            #endregion
                            //MessageBox.Show("Select At lease One Cavity", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            MessageBox.Show(
                                Localization.LocalizationProvider.GetString("SelectAtLeastOneCavity"),
                                Localization.LocalizationProvider.GetString("Warning"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    step5box.Enabled = true;
                    step6box.Enabled = false;
                    laserTrigger.Enabled = false;
                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "Action Overturned", "");
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "step_4_save_Click()", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Get SFC Data
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        private async Task<DataTable> GetSfcData(string usn)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@USN", usn),
            };

            DataTable dt = await SqlUtility.ExecuteQueryAsync("SP_GetSFCData", parameters);
            return dt;
        }

        #endregion

        #region Step 6 Laser Marking

        private async void laserTrigger_Click_1(object sender, EventArgs e)
        {
            try
            {
                //DialogResult popup = MessageBox.Show("Do You want to procced with Manual Marking", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                DialogResult popup = MessageBox.Show(
                    Localization.LocalizationProvider.GetString("DoYouWantToProceedWithManualMarking"),
                    Localization.LocalizationProvider.GetString("Warning"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                #region Running Log
                Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-6 Manual Marking", "Confirmation Popup popped", "");
                #endregion

                if (popup == DialogResult.Yes)
                {
                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-6 Manual Marking", "Confirmed Yes to Manual Marking", "");
                    #endregion

                    step_5_resulttxt.Text = "Laser Marking Starts..... Kindly Wait to complete";

                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-6 Manual Marking", step_5_resulttxt.Text, "");
                    #endregion

                    if (await ManualLasserTrigger())
                    {
                        step7box.Enabled = true;
                        step6box.Enabled = false;
                        step_5_resulttxt.Text = "Laser Marking Completed... Please proceed with next action";

                        if (await MarkedString())
                        {
                            #region Running Log
                            Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-6 Manual Marking", "Laser Data Saved", "");
                            #endregion
                        }
                        else
                        {
                            #region Running Log
                            Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-6 Manual Marking", "Laser Data Save Failed", "");
                            #endregion
                        }
                    }
                    else
                    {
                        step7box.Enabled = false;
                        step6box.Enabled = true;
                    }

                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-6 Manual Marking", step_5_resulttxt.Text, "");
                    #endregion
                }
                else
                {
                    step7box.Enabled = false;
                    step6box.Enabled = true;
                    step_5_resulttxt.Text = "Action Overturned";
                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-6 Manual Marking", step_5_resulttxt.Text, "");
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "laserTrigger_Click_1()", ex.Message, ex.ToString());
            }
        }

        private async Task<bool> MarkedString()
        {
            StringBuilder sw = new StringBuilder();

            if (Mblk1)
            {
                sw.Append("000,");
            }
            else if (Mblk2)
            {
                sw.Append("031,");
            }
            else if (Mblk3)
            {
                sw.Append("062,");
            }
            else if (Mblk4)
            {
                sw.Append("093,");
            }
            else if (Mblk5)
            {
                sw.Append("124,");
            }
            else if (Mblk6)
            {
                sw.Append("155,");
            }
            else if (Mblk7)
            {
                sw.Append("186,");
            }
            else if (Mblk8)
            {
                sw.Append("217,");
            }

            string cmd = $"RX,MarkedCharacter={ManDMC_Scan_type},{sw.ToString()}";

            string response = await SeqGlobalClass.LaserSendAndReceiveWithResponse(cmd, "RX,OK");

            if (string.IsNullOrEmpty(response))
            {
                return false;
            }
            string[] arrays = response.Split(',');

            List<string> results = new List<string>();

            for (int i = 2; i < arrays.Length; i++)
            {
                results.Add(arrays[i]);
            }
            string markedcharacters = string.Join(":", results);
            return markedManualSave(step_4_usn_txt.Text, markedcharacters);
        }

        public static bool markedManualSave(string usn, string markedCharacters)
        {
            try
            {
                string date = DateTime.Now.Date.ToString("yyy");
                string folder = string.Format(@"D:\TEAL_Log_Data\ManualLaserMarkingData\ManualData{0}", date);
                Directory.CreateDirectory(folder);

                string fileName = string.Format("ManualData_{0}.csv", DateTime.Now.ToString("MMyyyy"));
                string fullFilePath = Path.Combine(folder, fileName);

                string timestampData = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                bool fileExists = File.Exists(fullFilePath);
                using (StreamWriter sw = new StreamWriter(fullFilePath, true, Encoding.UTF8))
                {
                    if (!fileExists)
                    {
                        sw.WriteLine("TimeStamp,Shift,UnitSerialNumber,MarkedNumbers");
                    }

                    sw.WriteLine($"{timestampData},{GlobalClass.CurrentShift},{usn},{markedCharacters}");
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "markedManualSave()", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Manual Laser trigger
        /// </summary>
        /// <param name="pollIntervals"></param>
        /// <returns></returns>
        private static async Task<bool> ManualLasserTrigger(int pollIntervals = 60000)
        {

            ObjectList.LaserMarker.ClearRcvdDta();
            string cmd_ax = "WX,StartMarking=1";

            if (!ObjectList.LaserMarker.Send(cmd_ax))
            {
                return false;
            }

            Stopwatch sw = new Stopwatch();
            sw.Start();

            while (sw.ElapsedMilliseconds < pollIntervals)
            {
                string response = ObjectList.LaserMarker.Receive(600001);
                if (!string.IsNullOrEmpty(response) && response.Contains("WX,OK"))
                {
                    //await ManCheckMarking();
                    return true;
                }
                await Task.Delay(30);
            }
            //await ManCheckMarking();
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        private static async Task<bool> ManCheckMarking()
        {
            try
            {
                bool[] chck = { Mblk1, Mblk2, Mblk3, Mblk4, Mblk5, Mblk6, Mblk7, Mblk8 };


                int length = chck.Select(x => x == true).Count();

                for (int i = 0; i < length; i++)
                {
                    string cmd = "RX,XYTracking=" + i;
                    string resp = await SeqGlobalClass.LaserSendAndReceiveWithResponse(cmd, "RX,OK", pollTime: 100, pollIntervals: 30000);
                    if (!string.IsNullOrEmpty(resp))
                    {
                        ManSaveTxtFile(resp, 2, count: i);
                        return true;
                    }
                    await Task.Delay(100);
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "SeqGlobalClass", "ManCheckMarking()", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="type"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static bool ManSaveTxtFile(string message, int type, int count = 0)
        {
            string timestamp = DateTime.Now.ToString("ddMMyyyy_HH");
            string date = DateTime.Now.Date.ToString("ddMMyyy");
            string folder = string.Format(@"D:\TEAL_Log_Data\ManLaserData\LaserData{0}", date);
            Directory.CreateDirectory(folder);

            string fileName = string.Format("LaserDataDetails_{0}.txt", DateTime.Now.ToString("ddMMyyyy"));
            string fullFilePath = Path.Combine(folder, fileName);

            string empty = string.Empty;
            try
            {
                if (type == 1)
                {
                    empty = Environment.NewLine + "TimeStamp: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ffff") + Environment.NewLine + "USN: " + SeqGlobalClass.On_fly_Scanning_data + Environment.NewLine + "Command: " + message + Environment.NewLine;
                    if (!Logger.CheckFile(fullFilePath))
                    {
                        File.WriteAllText(fullFilePath, empty);
                    }
                    else
                    {
                        File.AppendAllText(fullFilePath, empty);
                    }
                }
                else
                {
                    if (count == 7)
                    {
                        empty = Environment.NewLine + "TimeStamp: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ffff") + Environment.NewLine + "USN: " + SeqGlobalClass.On_fly_Scanning_data + Environment.NewLine + "Response: " + message + Environment.NewLine + "x-------------------------------------------------------------------------------x";
                    }
                    else
                    {
                        empty = Environment.NewLine + "TimeStamp: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ffff") + Environment.NewLine + "USN: " + SeqGlobalClass.On_fly_Scanning_data + Environment.NewLine + "Response: " + message;
                    }
                    if (!Logger.CheckFile(fullFilePath))
                    {
                        File.WriteAllText(fullFilePath, empty);
                    }
                    else
                    {
                        File.AppendAllText(fullFilePath, empty);
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        #endregion

        #region Step 7 Exit Click
        private async void ExitCarrier_Click(object sender, EventArgs e)
        {
            try
            {
                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Bar_Light_On_Command);

                bool[] sts = await Task.WhenAll(SeqGlobalClass.LHLifterHomingAsync(),
                                               SeqGlobalClass.RHLifterHomingAsync());

                if (sts[0] == true && sts[1] == true)
                {
                    if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb] &&
                        ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])
                    {
                        Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step 7 Exit", "LH&RH lifter is moving to Home Position", "");
                        ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Carr_Conv_Rdy_To_Rece_Ety_Side);
                    }
                }
                await Task.Delay(500);

                if (await SeqGlobalClass.GradeStopperDownAsyncseq())
                {
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step 7 Exit", "Grade Verifier stopper is moving down position", "");
                }

                await Task.Delay(500);
                SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();

                await Task.WhenAll(SeqGlobalClass.Conv1(), SeqGlobalClass.Conv2());
                await Task.Delay(3000);
                SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();

                step1box.Enabled = true;
                step7box.Enabled = false;

                //MessageBox.Show("Pallet Exited Successfully");
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PalletExitedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Information"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Reset_Process_Click(Reset_Process, EventArgs.Empty);

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "ExitCarrier_Click()", ex.Message, ex.ToString());
            }
        }

        #endregion

        #region Reset Process

        /// <summary>
        /// Reset Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Reset_Process_Click(object sender, EventArgs e)
        {
            unitSerialNumberStep2txt.Text = "";
            step_4_usn_txt.Text = "";
            txt_sn1.Text = "";
            txt_sn2.Text = "";
            txt_sn3.Text = "";
            txt_sn4.Text = "";
            txt_sn5.Text = "";
            txt_sn6.Text = "";
            txt_sn7.Text = "";
            txt_sn8.Text = "";
            step2Result.Text = "NA";
            step_5_resulttxt.Text = "NA";
            label57.Text = "NA";
            EnableDisableControl(false);
            ObjectList.LaserMarker.ClearRcvdDta();

            if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Inplace_Pres_Fb])
            {
                ExitCarrier_Click(ExitCarrier, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Enable / Disable Controls
        /// </summary>
        /// <param name="action"></param>
        private void EnableDisableControl(bool action)
        {
            step1box.Enabled = !action;
            step2box.Enabled = action;
            step3box.Enabled = action;
            step4box.Enabled = action;
            step5box.Enabled = action;
            step6box.Enabled = action;
            step7box.Enabled = action;

            ScannerTrigger.Enabled = action;
            Step_2_Validate.Enabled = action;
            Step_4_generate.Enabled = action;
            step_4_save.Enabled = action;
        }

        #endregion

        /// <summary>
        ///  Laser Connect Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button35_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (!ObjectList.LaserMarker.IsConnected)
                {
                    if (ObjectList.LaserMarker.Connect())
                    {
                        laserConnectStatus.BackColor = Color.LimeGreen;
                    }
                    else
                    {
                        laserConnectStatus.BackColor = Color.Maroon;
                    }
                }
                else
                {
                    laserConnectStatus.BackColor = Color.LimeGreen;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }

        }

        /// <summary>
        /// Check Error
        /// </summary>
        /// <returns></returns>
        private static async Task<bool> chkManualLaser()
        {
            try
            {
                bool ismanualwritten = false;
                ObjectList.LaserMarker.ClearRcvdDtaWithoutAppending();
                await Task.Delay(500);

                string cmd_4 = "RX,Error";
                string respon = await ObjectList.LaserMarker.TCPTrigger(cmd_4, 3);

                if (respon.Trim().Contains("RX,OK,0"))
                {
                    ismanualwritten = true;
                }
                return ismanualwritten;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "chkManualLaser()", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Laser Marking Manual Mode
        /// </summary>
        /// <returns></returns>
        private static async Task<bool> LaserMarkingManualMode()
        {
            try
            {
                StringBuilder sw = new StringBuilder();

                string jobNo = ManDMC_Scan_type;
                string bits = "";
                bool iswritten = false;
                if (Mblk1)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=000,CharacterString=" + sn1 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }
                if (Mblk2)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=031,CharacterString=" + sn2 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }
                if (Mblk3)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=062,CharacterString=" + sn3 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }
                if (Mblk4)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=093,CharacterString=" + sn4 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }
                if (Mblk5)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=124,CharacterString=" + sn5 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }
                if (Mblk6)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=155,CharacterString=" + sn6 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }
                if (Mblk7)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=186,CharacterString=" + sn7 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }
                if (Mblk8)
                {
                    await Random_Value_Generate();
                    bits += "111" + MGet_Random_Data;

                    sw.Append("BLK=217,CharacterString=" + sn8 + ",");
                }
                else
                {
                    bits += "000" + SeqGlobalClass.Zeros28();
                }

                string command = $"WX,JOB={jobNo},BLK=000,MarkingEnable=2,{bits}";
                string response = await ObjectList.LaserMarker.TCPTrigger(command.Trim(), 3);

                #region Running Log
                Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "Dots Write Result : " + response, "");
                #endregion

                ManLaser_Marking_data = sw.ToString();

                ManSaveTxtFile(ManLaser_Marking_data, 1);

                #region Running Log
                Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "Marking Write Text : " + ManLaser_Marking_data, "");
                #endregion

                if (await chkManualLaser())
                {
                    ObjectList.LaserMarker.ClearRcvdDtaWithoutAppending();
                    await Task.Delay(500);

                    string cmd_3 = "WX,JOB=" + ManDMC_Scan_type + "," + ManLaser_Marking_data;
                    string resp = await ObjectList.LaserMarker.TCPTrigger(cmd_3, 3);

                    #region Running Log
                    Logger.WriteLog(Logger.LogType.Running, "Manual Laser Marking", "Step-5 Data Assign", "Marking Write Result : " + resp, "");
                    #endregion

                    iswritten = resp.Trim().Contains("WX,OK");
                }

                return iswritten;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "LaserMarkingManualMode()", ex.Message.ToString(), ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Random value Generate
        /// </summary>
        private static async Task Random_Value_Generate()
        {
            // Random Value Generate 
            MGet_Random_Data = string.Empty;

            int Horizontal_Count = 14;
            int Vertical_Count = 14;

            Random rand = new Random();

            int[] Horizontal = new int[Horizontal_Count];
            HashSet<int> hPositions = new HashSet<int>();

            while (hPositions.Count < 3)
            {
                hPositions.Add(rand.Next(0, Horizontal_Count));
            }

            foreach (var pos in hPositions)
            {
                Horizontal[pos] = 1;
            }

            int[] Vertical = new int[Vertical_Count];
            HashSet<int> vPositions = new HashSet<int>();

            while (vPositions.Count < 3)
            {
                vPositions.Add(rand.Next(0, Vertical_Count));
            }

            foreach (var pos in vPositions)
            {
                Vertical[pos] = 1;
            }

            int[] Total = Horizontal.Concat(Vertical).ToArray();
            MGet_Random_Data = string.Join("", Total);

            await Task.Delay(50);
        }

        #endregion

        #region Manual SFCS Interface

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static bool CheckConnectionStatus()
        {
            Ping pingsender = new Ping();

            try
            {
                PingReply reply = pingsender.Send("10.74.112.211", 1000);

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSFCConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckConnectionStatus())
                {
                    lblSFCConStatus.BackColor = Color.Lime;
                }
                else
                {
                    lblSFCConStatus.BackColor = Color.Maroon;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnGetMo_Click(object sender, EventArgs e)
        {
            try
            {
                motext.Text = "Getting Details....";
                string usn = sfcGetMo.Text;
                if (!string.IsNullOrEmpty(usn))
                {
                    string response = await GetMoInfoApiManual(usn);
                    motext.Text = response;
                }
                else
                {
                    //MessageBox.Show("Please Provide Unit Serial Number", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseProvideUnitSerialNumber"),
                        Localization.LocalizationProvider.GetString("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    motext.Text = "NA";
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnGetAwait_Click(object sender, EventArgs e)
        {
            try
            {
                isnTxt.Text = "Getting Details...";
                string usn = sfcGetAwait.Text;
                if (!string.IsNullOrEmpty(usn))
                {
                    string response = await GetAwaitingEngravingUsnListApiManual(usn);
                    isnTxt.Text = !string.IsNullOrEmpty(response)
                        ? string.Format("Response : {0}, ISNS : {1}", response.Split('/')[0], response.Split('/')[1]) : "Error in Getting Data";
                }
                else
                {
                    //MessageBox.Show("Please Provide Unit Serial Number", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseProvideUnitSerialNumber"),
                        Localization.LocalizationProvider.GetString("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    isnTxt.Text = "NA";
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                uploadtxt.Text = "Getting Details...";
                string usns = isnsTextUpload.Text;
                Logger.WriteLog(Logger.LogType.Running, "ManualStationPass", "2DLaser", $"Manual Pass has been Initated for ISNs : {usns}", "");
                if (!string.IsNullOrEmpty(usns) && usns != "Error" && usns != "NA")
                {
                    string response = await UploadEngravingStatusApiManual(usns, ConfigGlobalClass.currentUserName);
                    uploadtxt.Text = response + " Station Passed...";
                    Logger.WriteLog(Logger.LogType.Running, "ManualStationPass", "2DLaser", $"Manual Pass has been Completed for ISNs : {usns}", "");
                }
                else
                {
                    // MessageBox.Show("Please provide ISerialNumbers..", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                         Localization.LocalizationProvider.GetString("PleaseProvideISerialNumbers"),
                         Localization.LocalizationProvider.GetString("Warning"),
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Error);
                    uploadtxt.Text = "NA";
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "btnUpload_Click()", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Text Update for ISNS Station Pass
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void button20_Click_1(object sender, EventArgs e)
        {
            try
            {
                isnsTextUpload.Text = "Getting Details...";
                string usn = sfcUploadtxt.Text;
                if (!string.IsNullOrEmpty(usn))
                {
                    string response = await GetAwaitingEngravingUsnListApiManual(usn);
                    isnsTextUpload.Text = !string.IsNullOrEmpty(response) ? response.Split('/')[1] : "Error";

                    if (string.IsNullOrEmpty(isnsTextUpload.Text))
                    {
                        isnsTextUpload.Text = response.Split('/')[0];
                        btnUpload.Enabled = false;
                    }
                    else
                    {
                        btnUpload.Enabled = true;
                    }
                }
                else
                {
                    //MessageBox.Show("Please provide Unit Serial Number..", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("PleaseProvideUnitSerialNumber"),
                        Localization.LocalizationProvider.GetString("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    btnUpload.Enabled = false;
                    isnsTextUpload.Text = "NA";
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "button20_Click_1()", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Manual Post SFCS
        /// </summary>
        /// <param name="request"></param>
        /// <param name="url"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public static async Task<string> ManualPost(string request, string url, string action)
        {
            try
            {
                string response = string.Empty;

                for (int i = 0; i < 3; i++)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        string encodedUrl = Uri.EscapeUriString(url);
                        var xmlData = new StringContent(request, Encoding.UTF8, "text/xml");
                        xmlData.Headers.Add("SOAPAction", action);
                        HttpResponseMessage postResponse = await client.PostAsync(encodedUrl, xmlData);
                        postResponse.EnsureSuccessStatusCode();
                        response = await postResponse.Content.ReadAsStringAsync();
                        if (postResponse.IsSuccessStatusCode)
                        {
                            return response;
                        }
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "ManualPost()", ex.Message, ex.ToString());
                return ex.Message.ToString();
            }
        }

        /// <summary>
        /// Getting MO
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        private static async Task<string> GetMoInfoApiManual(string usn)
        {
            try
            {
                string filepath = SFCSMethod.GetMOInfo;
                XDocument doc = XDocument.Load(filepath);

                XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

                var getMoInfoEl = doc.Descendants(svns + "UnitSerialNumber").FirstOrDefault();
                if (getMoInfoEl != null)
                {
                    getMoInfoEl.Value = usn;
                }

                var StageEl = doc.Descendants(svns + "StageCode").FirstOrDefault();
                if (StageEl != null)
                {
                    StageEl.Value = ConfigGlobalClass.stageCode;
                }

                string url = string.Format("{0}?op=GetMOInfo", ConfigGlobalClass.sfcBaseUrl);
                string req = doc.ToString();
                string status = string.Empty;
                string response = await ManualPost(req, url, "http://localhost/AllieTester.WebService/WebService/GetMOInfo");

                if (!string.IsNullOrEmpty(response))
                {
                    XDocument resdoc = XDocument.Parse(response);
                    var statusEl = resdoc.Descendants(svns + "GetMOInfoResult").FirstOrDefault();
                    if (statusEl != null)
                    {
                        status = statusEl.Value.ToString();
                    }
                    return string.Format(status);
                }
                return "Error";
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "GetMoInfoApiManual()", ex.Message, ex.ToString());
                return "Error";
            }
        }

        /// <summary>
        /// Getting ISNS
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        private static async Task<string> GetAwaitingEngravingUsnListApiManual(string usn)
        {
            try
            {
                string filepath = SFCSMethod.GetAwaitingEngravingUsnList;
                XDocument doc = XDocument.Load(filepath);
                XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

                var usnEl = doc.Descendants(svns + "USN").FirstOrDefault();
                if (usnEl != null)
                {
                    usnEl.Value = usn;
                }

                var StageEl = doc.Descendants(svns + "Stage").FirstOrDefault();
                if (StageEl != null)
                {
                    StageEl.Value = ConfigGlobalClass.stageCode;
                }

                var AwaitingUSNEl = doc.Descendants(svns + "AwaitingUSN").FirstOrDefault();
                if (AwaitingUSNEl != null)
                {
                    AwaitingUSNEl.Value = "";
                }

                var SeqcodeEl = doc.Descendants(svns + "Seqcode").FirstOrDefault();
                if (SeqcodeEl != null)
                {
                    SeqcodeEl.Value = "";
                }

                string url = string.Format("{0}?op=GetAwaitingEngravingUsnList", ConfigGlobalClass.sfcBaseUrl);
                string req = doc.ToString();
                string status = "NA";
                string sns = "NA";
                string response = await ManualPost(req, url, "http://localhost/AllieTester.WebService/WebService/GetAwaitingEngravingUsnList");

                if (!string.IsNullOrEmpty(response) && response != "Error")
                {
                    XDocument resdoc = XDocument.Parse(response);
                    var statusEl = resdoc.Descendants(svns + "GetAwaitingEngravingUsnListResult").FirstOrDefault();
                    if (statusEl != null)
                    {
                        status = statusEl.Value.ToString();
                    }

                    if (!string.IsNullOrEmpty(status))
                    {
                        var snsEl = resdoc.Descendants(svns + "AwaitingUSN").FirstOrDefault();
                        if (snsEl != null)
                        {
                            sns = snsEl.Value.ToString();
                        }
                    }

                    return string.Format("{0}/{1}", status, sns);
                }
                return string.Format("{0}/{1}", status, sns);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "UploadEngravingStatusApiManual()", ex.Message, ex.ToString());
                return "NA";
            }
        }

        /// <summary>
        /// Station Pass
        /// </summary>
        /// <param name="usn"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private static async Task<string> UploadEngravingStatusApiManual(string usn, string userId)
        {
            try
            {
                string filepath = SFCSMethod.UploadEngravingStatus;
                XDocument doc = XDocument.Load(filepath);

                XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

                var usnEl = doc.Descendants(svns + "USN").FirstOrDefault();
                if (usnEl != null)
                {
                    usnEl.Value = usn;
                }

                var StageEl = doc.Descendants(svns + "Stage").FirstOrDefault();
                if (StageEl != null)
                {
                    StageEl.Value = ConfigGlobalClass.stageCode;
                }

                var LineEl = doc.Descendants(svns + "Line").FirstOrDefault();
                if (LineEl != null)
                {
                    LineEl.Value = ConfigGlobalClass.lineNo;
                }

                var stName = doc.Descendants(svns + "StationName").FirstOrDefault();
                if (stName != null)
                {
                    stName.Value = ConfigGlobalClass.sfcStation;
                }

                var UserIDEl = doc.Descendants(svns + "UserID").FirstOrDefault();
                if (UserIDEl != null)
                {
                    UserIDEl.Value = userId;
                }

                string url = string.Format("{0}?op=UploadEngravingStatus", ConfigGlobalClass.sfcBaseUrl);
                string req = doc.ToString();
                SaveResponseXML("UploadEngravingStatus", req, "Request", usn);
                string status = "Error in Getting Data!!";
                string response = await ManualPost(req, url, "http://localhost/AllieTester.WebService/WebService/UploadEngravingStatus");
                if (string.IsNullOrEmpty(response) && response != "Error")
                {
                    XDocument resdoc = XDocument.Parse(response);
                    var statusEl = resdoc.Descendants(svns + "UploadEngravingStatusResult").FirstOrDefault();
                    if (statusEl != null)
                    {
                        status = statusEl.Value.ToString();
                    }
                }
                SaveResponseXML("UploadEngravingStatus", response, "Response", usn);
                return string.Format("Upload Engraving Result : {0}", status);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "UploadEngravingStatusApiManual()", ex.Message, ex.ToString());
                return "Error in Getting Data!!";
            }
        }

        /// <summary>
        /// Save Response XML
        /// </summary>
        /// <param name="apiName"></param>
        /// <param name="response"></param>
        private static void SaveResponseXML(string apiName, string response, string action, string usn)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("ddMMyyyy_HHmmss");
                string date = DateTime.Now.Date.ToString("ddMMyyy");
                string data = usn;
                string folder = Path.Combine(@"D:\\ManualPass", date, data);

                Directory.CreateDirectory(folder);
                string fileName = $"SFCManual_{action}_{apiName}{timestamp}.xml";
                string fullFilePath = Path.Combine(folder, fileName);

                if (!string.IsNullOrEmpty(response) && response != "Error")
                {
                    XDocument doc = XDocument.Parse(response);
                    doc.Save(fullFilePath);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "SaveResponseXML()", ex.Message, ex.ToString());
            }
        }

        #endregion

        //Dual lang
        #region Dual Language - runtime refresh of the device drop downs
        // add line-loha
        private bool languageEventsHooked;
        // add method-loha
        private void HookLanguageEvents()
        {
            if (languageEventsHooked)
                return;

            languageEventsHooked = true;
            LanguageManager.LanguageChanged += Language_Changed;
        }

        //private void UnhookLanguageEvents()
        //{
        //    if (!languageEventsHooked)
        //        return;

        //    LanguageManager.LanguageChanged -= Language_Changed;
        //    languageEventsHooked = false;
        //}
        //protected override void OnFormClosing(FormClosingEventArgs e)
        //{
        //    ErrorHandler.OnErrorRaised -= HandleGlobalError;
        //    UnhookLanguageEvents();
        //    base.OnFormClosing(e);
        //}

        private void Language_Changed(object sender, EventArgs e)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
                return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(RefreshLocalizedDeviceLists));
                return;
            }

            RefreshLocalizedDeviceLists();
        }
        private static object GetSelectedKey(ComboBox combo)
        {
            try
            {
                return (combo == null || combo.DataSource == null) ? null : combo.SelectedValue;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static void RestoreSelectedKey(ComboBox combo, object key)
        {
            if (combo == null || key == null || combo.DataSource == null)
                return;

            try
            {
                combo.SelectedValue = key;
            }
            catch (Exception)
            {

            }
        }


        public void RefreshLocalizedDeviceLists()
        {
            try
            {
                // Captions, group boxes and tab pages that do carry a Tag
                LocalizationEngine.ApplyControls(this.Controls);

                object axisKey = GetSelectedKey(AxisSelectCombo);
                object stepperKey = GetSelectedKey(cmbConveyorStepperCombo);
                object ccdKey = GetSelectedKey(cmbCCD);
                object scannerKey = GetSelectedKey(cmbScanner);
                object optKey = GetSelectedKey(cmbCOMPort);

                LoadMotorAxes();
                loadAvblDevices();
                LoadConveyorMotor();


                RestoreSelectedKey(AxisSelectCombo, axisKey);
                RestoreSelectedKey(cmbConveyorStepperCombo, stepperKey);
                RestoreSelectedKey(cmbCCD, ccdKey);
                RestoreSelectedKey(cmbScanner, scannerKey);
                RestoreSelectedKey(cmbCOMPort, optKey);

            }
            catch (Exception ex)
            {
                // Logger.WriteLogger(Logger.LogType.Error, "ManualScreen", "RefreshLocalizedDeviceLists",
                // "Device list language refresh failed", ex.ToString(), UIGlobalVariable.CurrentLanguage);

                // Modify the above line with the below line-loha 
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        #endregion

    }
}


