using ExceptionLib;
using HelperClassLib;
using Master.AlarmHandler;
using Master.Configuration;
using Master.Configuration.Model;
using Master.SharedUtilities;
using Master.UI.Localization;
using Program;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Master.Configuration.Model.ProdModel;
using static Program.Advantech_PCIE;

namespace Master.AutoSequences
{
    public static class SeqGlobalClass
    {
        internal static int icount = 0;

        internal static int LoadingConveyorDir = 0;
        internal static double LoadingConveyorVelocity = 1000;
        internal static double LoadingConveyorAcc = 1000;
        internal static double LoadingConveyorDeAcc = 1000;
        internal static int WorkingConveyorDir = 0;
        internal static double WorkingConveyorVelocity = 1000;
        internal static double WorkingConveyorAcc = 1000;
        internal static double WorkingConveyorDeAcc = 1000;
        internal static int UnLoadingConveyorDir = 0;
        internal static double UnLoadingConveyorVelocity = 1000;
        internal static double UnLoadingConveyorAcc = 1000;
        internal static double UnLoadingConveyorDeAcc = 1000;

        internal static bool IsBTHLoadingFeeder_Run = false;
        internal static bool IsBTHInspection_Run = false;


        internal static bool LoadingConvWrk = false;
        internal static bool WorkingConvWrk = false;
        internal static bool UnLoadingConvWrk = false;

        internal static StepperWrapper stopper_Lifter_LH_Stepper = StepperObjects.StepperMotorObj[Steppers.Stopper_Lifter_LH_Stepper];
        internal static StepperWrapper stopper_Lifter_RH_Stepper = StepperObjects.StepperMotorObj[Steppers.Stopper_Lifter_RH_Stepper];
        internal static StepperWrapper grade_Stopper_Stepper = StepperObjects.StepperMotorObj[Steppers.Grade_Stopper_Stepper];

        public static Advantech_PCIE carrier_Convy1_Servo = ServoObjects.ServoMotorObj[Servos.Carrier_Convy1_Servo];
        public static Advantech_PCIE carrier_Convy2_Servo = ServoObjects.ServoMotorObj[Servos.Carrier_Convy2_Servo];
        public static Advantech_PCIE yAxis_Top_Gantry_Servo = ServoObjects.ServoMotorObj[Servos.Y_Axis_Top_Gantry_Servo];


        public static string GVS_Response = string.Empty;
        public static string GVS_Response_1 = string.Empty;
        public static string GVS_Response_2 = string.Empty;
        public static string GVS_Response_3 = string.Empty;
        public static string GVS_Response_4 = string.Empty;
        public static string GVS_Response_5 = string.Empty;
        public static string GVS_Response_6 = string.Empty;
        public static string GVS_Response_7 = string.Empty;

        public static string SFC_Response = string.Empty;

        public static bool uopprocess = false;

        public static bool SFCNotPass = false;
        public static List<bool> uopresult = new List<bool>();


        public static bool Fly_Scanner_Status = false;
        public static bool Grade_Verfy_Status = false;
        public static bool Laser_Marker_Status = false;

        public static string Scanner_IP_Address = string.Empty;
        public static int Scanner_Port = 0;

        public static string Laser_Mar_IP_Address = string.Empty;
        public static int Laser_Mar_Port = 0;

        public static string Grd_Verfy_IP_Address = string.Empty;
        public static int Grd_Verfy_Port = 0;


        public static string On_fly_Scanning_data = string.Empty;

        public static string DMC_Scanning_data = string.Empty;
        public static string DMC_Scan_type = "0016";

        public static List<string> isns = new List<string>();
        public static List<char> grds = new List<char>();
        public static List<string> grdssnQua = new List<string>();

        public static string isnsString = string.Empty;

        public static string mlb1 = string.Empty;
        public static string mlb2 = string.Empty;
        public static string mlb3 = string.Empty;
        public static string mlb4 = string.Empty;
        public static string mlb5 = string.Empty;
        public static string mlb6 = string.Empty;
        public static string mlb7 = string.Empty;
        public static string mlb8 = string.Empty;

        public static string SFCResponse;

        public static bool g_Laser_Barcode_1_Bypass = true;
        public static bool g_Laser_Barcode_2_Bypass = true;
        public static bool g_Laser_Barcode_3_Bypass = true;
        public static bool g_Laser_Barcode_4_Bypass = true;

        public static int g_xy_tracking_1_Enable;
        public static int g_xy_tracking_2_Enable;
        public static int g_xy_tracking_3_Enable;
        public static int g_xy_tracking_4_Enable;

        public static string Get_Random_Data = string.Empty;

        public static string Laser_Ready_res = string.Empty;
        public static string Laser_Marking_type = string.Empty;
        public static string Laser_Marking_data = string.Empty;
        public static bool Laser_Marking_status = false;

        public static string ActiveUserName = string.Empty;
        public static string ActiveUserType = string.Empty;

        public static ConcurrentQueue<bool> Laser_Marking_Status = new ConcurrentQueue<bool>();
        public static bool Conveyor_2_Execution_In_Process = false;


        public static double Cycle_Time_Conv = 0;
        public static double uphsave = 0;
        public static double Cycle_Time_Conv_2 = 0;
        public static bool Pass_status = false;


        public static bool Convy_2_move_sts = false;

        #region Bypass Variables
        public static bool grad_verfy_bypass = true;
        public static bool grad_verfy_trigger_bypass = true;
        public static bool laser_bypass = true;
        public static bool laser_dummy_run = false;
        public static bool smema_Bypass = false;
        public static bool laserManualMode = false;
        public static bool manualPassStation = false;
        #endregion


        public static bool allblk = true;
        public static bool blk1 = false;
        public static bool blk2 = false;
        public static bool blk3 = false;
        public static bool blk4 = false;
        public static bool blk5 = false;
        public static bool blk6 = false;
        public static bool blk7 = false;
        public static bool blk8 = false;





        //ManulScreen SFCS
        public const string SFCSIPADDRESS = "sfcsipaddress";

        //Disposition SFCS
        public const string PCB = "pcb";
        public const string CARRIER = "carrier";
        public const string STATIONID = "stationid";
        public const string TESTSTATIONNAME = "teststationname";
        public const string BASEURL = "baseUrl";
        public const string STEP1UR1 = "Step1Ur1";
        public const string STEP1UR2 = "Step1Ur2";
        public const string STEP1UR3 = "Step1Ur3";

        //Url keys
        public const string SN = "sn";
        public const string STATION_ID = "station_id";
        public const string TSID = "tsid";
        public const string TEST_STATION_NAME = "test_station_name";
        public const string START_TIME = "start_time";
        public const string STOP_TIME = "stop_time";
        public const string MAC_ADDRESS = "mac_address";
        public const string RESULT = "result";
        public const string P = "p";

        public static string UILaser_UnitSerialNumber = string.Empty;
        public static string UILaser_MONumber = string.Empty;
        public static string UILaser_SeqCode = string.Empty;
        public static string UILaser_AwaitingUsn = string.Empty;
        public static List<string> UILaser_SNS = new List<string>();

        public static string UIGrade_UnitSerialNumber = string.Empty;
        public static string UIGrade_MONumber = string.Empty;
        public static List<string> UIGrade_SNS = new List<string>();
        public static List<string> UIGrade_Results = new List<string>();

        public static List<string> UIExtra_SNS = new List<string>();
        public static List<string> UIScanned_SNS = new List<string>();
        public static List<string> UIExtra_Grade = new List<string>();


        public static Dictionary<int, string> LaserResults = new Dictionary<int, string>();

        public static async void CheckMarking()
        {
            for (int i = 0; i < 8; i++)
            {
                string cmd = "RX,XYTracking=" + i;
                string resp = await LaserSendAndReceiveWithResponse(cmd, "RX,OK", pollTime: 100, pollIntervals: 10000);
                if (!string.IsNullOrEmpty(resp))
                {
                    SaveTxtFile(resp, 2, count: i);
                    LaserResults.Add(i, resp);
                }
            }
        }

        public static async Task<string> LaserSendAndReceiveWithResponse(string command, string toCheck, int retry = 1, int pollIntervals = 15000, int pollTime = 10)
        {
            ObjectList.LaserMarker.ClearRcvdDta();
            if (!ObjectList.LaserMarker.Send(command))
            {
                return string.Empty;
            }

            Stopwatch sw = new Stopwatch();
            sw.Start();

            while (sw.ElapsedMilliseconds < pollIntervals)
            {
                string response = ObjectList.LaserMarker.Receive(600001);
                await Task.Delay(pollTime);
                if (!string.IsNullOrEmpty(response) && response.Contains(toCheck))
                {
                    return response;
                }
            }

            return string.Empty;
        }

        public static async Task<bool> GradeSendAndReceive(string cmd, int pollIntervals = 3000)
        {
            ObjectList.GradeVerifier.ClearRcvdDta();

            if (!ObjectList.GradeVerifier.Send(cmd))
            {
                return false;
            }

            Stopwatch sw = new Stopwatch();
            sw.Start();

            ObjectList.V_ReceiveGrdData2 = string.Empty;

            while (sw.ElapsedMilliseconds < pollIntervals)
            {
                string response = ObjectList.GradeVerifier.Receive(600001);
                if (!string.IsNullOrEmpty(response) && response != "No Data Recieved")
                {
                    await Task.Delay(200);
                    ObjectList.V_ReceiveGrdData2 = response.TrimEnd('\r', '\n');
                    return true;
                }
            }

            return false;
        }

        public static bool LaserSendAndReceive(string command, string toCheck, int retry = 1, int pollIntervals = 15000)
        {
            ObjectList.LaserMarker.ClearRcvdDta();
            if (!ObjectList.LaserMarker.Send(command))
            {
                return false;
            }

            Stopwatch sw = new Stopwatch();
            sw.Start();

            while (sw.ElapsedMilliseconds < pollIntervals)
            {
                string response = ObjectList.LaserMarker.Receive(600001);
                if (!string.IsNullOrEmpty(response) && response.Contains(toCheck + "\r"))
                {
                    return true;
                }
            }

            return false;
        }

        public static void ErrorClearLaser()
        {
            LaserSendAndReceive("WX,ErrorClear", "WX,OK");
        }


        #region Laser Marking Process

        /// <summary>
        /// Checking laser status
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> Chk_Laser_Marker_ReadyAsync()
        {
            string cmd_1 = "RX,READY";
            string response_1 = await ObjectList.LaserMarker.TCPTrigger(cmd_1, 3);

            if (!response_1.Contains("OK"))
            {
                string res_1 = await ObjectList.LaserMarker.TCPTrigger("RX,Error", 3);
                string[] split_res_1 = res_1.Split(',');
                for (int line = 0; line < split_res_1.Length; line++)
                {
                    if (line > 2)
                    {
                        Laser_AlarmTrigger(split_res_1[line], true);
                    }
                }

                return false;
            }
            else
            {
                return true;
            }
        }

        public static async Task<bool> chk_Laser()
        {
            bool isReady = false;
            ObjectList.LaserMarker.ClearRcvdDtaWithoutAppending();
            await Task.Delay(500);

            string cmd_4 = "RX,Error";
            string respo = await ObjectList.LaserMarker.TCPTrigger(cmd_4, 1);

            if (respo.Contains("RX,OK,0"))
            {
                isReady = true;
            }
            return isReady;
        }

        /// <summary>
        /// Laser alram trigger
        /// </summary>
        /// <param name="Ecode"></param>
        /// <param name="_bMotion"></param>
        public static void Laser_AlarmTrigger(string Ecode, bool _bMotion)
        {
            if (Enum.TryParse<ECode>(Ecode, out var result))
            {
                AlarmHelper.TriggerAlarmAsync(result, true, 0);
            }
        }

        /// <summary>
        /// Laser Job Number Changing
        /// </summary>
        /// <returns></returns>
        public static async Task Set_Laser_Prg_noAsync()
        {
            string cmd_2 = "GA," + DMC_Scan_type;
            string response_2 = await ObjectList.LaserMarker.TCPTrigger(cmd_2, 3);
            _ = Logger.WriteLogasTask(Logger.LogType.Running, "Laser Marking", "Laser MArking", "Laser Marking second step is done Result :" + response_2, "");
        }

        /// <summary>
        /// Random value Generate for Laser Dot Printing
        /// </summary>
        public static async Task Random_Value_Generate()
        {
            SeqGlobalClass.Get_Random_Data = string.Empty;

            int Horizontal_Count = 14;
            int Vertical_Count = 14;

            Random rand = new Random();

            int[] Horizontal = new int[Horizontal_Count];
            HashSet<int> hPositions = new HashSet<int>();

            while (hPositions.Count < 2)
            {
                hPositions.Add(rand.Next(0, Horizontal_Count));
            }

            foreach (var pos in hPositions)
            {
                Horizontal[pos] = 1;
            }

            int[] Vertical = new int[Vertical_Count];
            HashSet<int> vPositions = new HashSet<int>();

            while (vPositions.Count < 2)
            {
                vPositions.Add(rand.Next(0, Vertical_Count));
            }

            foreach (var pos in vPositions)
            {
                Vertical[pos] = 1;
            }

            int[] Total = Horizontal.Concat(Vertical).ToArray();
            SeqGlobalClass.Get_Random_Data = string.Join("", Total);

            await Task.Delay(30);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task WriteLaserCommand()
        {
            string jobNo = DMC_Scan_type;
            string bits = "";

            if (allblk || blk1)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }
            if (allblk || blk2)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }
            if (allblk || blk3)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }
            if (allblk || blk4)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }
            if (allblk || blk5)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }
            if (allblk || blk6)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }
            if (allblk || blk7)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }
            if (allblk || blk8)
            {
                await Random_Value_Generate();
                bits += "111" + Get_Random_Data;
            }
            else
            {
                bits += "000" + Zeros28();
            }

            string command = $"WX,JOB={jobNo},BLK=000,MarkingEnable=2,{bits}";

            LaserSendAndReceive(command, "WX,OK");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static string Zeros28() => "0000000000000000000000000000";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> Laser_Marking_Auto_ProcessAsync()
        {
            bool isWritten = false;
            await WriteLaserCommand();

            Laser_Marking_data = "BLK=000,CharacterString=" + isns[0] + ",BLK=031,CharacterString=" + isns[1]
                + ",BLK=062,CharacterString=" + isns[2] + ",BLK=093,CharacterString=" + isns[3] + ",BLK=124,CharacterString=" + isns[4]
                + ",BLK=155,CharacterString=" + isns[5] + ",BLK=186,CharacterString=" + isns[6] + ",BLK=217,CharacterString=" + isns[7]
                + "";

            string cmd_3 = "WX,JOB=" + DMC_Scan_type + "," + Laser_Marking_data;
            bool isWrittenMarkingData = LaserSendAndReceive(cmd_3, "WX,OK");

            if (isWrittenMarkingData)
            {
                string cmd_RX = "RX,Error";
                isWritten = LaserSendAndReceive(cmd_RX, "RX,OK,0");
            }

            SaveTxtFile(Laser_Marking_data, 1);

            return isWritten;
        }

        /// <summary>
        /// Dont Call this method without Prejith Permisssion!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> Laser_Marking_Auto_ProcessBypassonline()
        {
            bool isWritten = false;
            string data0 = "GO30QPrejithChagS0";
            string data1 = "GO30QBalaSXxjFYgS1";
            string data2 = "GO30QEmekSXxjFYgS2";
            string data3 = "GO30QKrisSXxjFYgS3";
            string data4 = "GO30QLokiSXxjFYgS4";
            string data5 = "GO30QTataSXxjFYgS5";
            string data6 = "GO30QTealSXxjFYgS6";
            string data7 = "GO30QLaseRFibERgS7";

            await WriteLaserCommand();


            Laser_Marking_data = "BLK=000,CharacterString=" + data0 + ",BLK=031,CharacterString=" + data1
            + ",BLK=062,CharacterString=" + data2 + ",BLK=093,CharacterString=" + data3 + ",BLK=124,CharacterString=" + data4
            + ",BLK=155,CharacterString=" + data5 + ",BLK=186,CharacterString=" + data6 + ",BLK=217,CharacterString=" + data7
            + "";

            string cmd_3 = "WX,JOB=" + DMC_Scan_type + "," + Laser_Marking_data;
            bool isWrittenMarkingData = LaserSendAndReceive(cmd_3, "WX,OK");

            if (isWrittenMarkingData)
            {
                string cmd_RX = "RX,Error";
                isWritten = LaserSendAndReceive(cmd_RX, "RX,OK,0");
            }
            SaveTxtFile(Laser_Marking_data, 1);
            return isWritten;
        }

        public static bool SaveTxtFile(string message, int type, int count = 0)
        {
            string timestamp = DateTime.Now.ToString("ddMMyyyy_HH");
            string date = DateTime.Now.Date.ToString("ddMMyyy");
            string folder = string.Format(@"D:\TEAL_Log_Data\LaserData\LaserData{0}", date);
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

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> LaserTrigger(int pollIntervals = 15000)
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
                    await Task.Delay(400);
                    CheckMarking();
                    Pass_status = true;
                    return true;
                }
                await Task.Delay(30);
            }

            Pass_status = false;
            CheckMarking();
            return false;
        }

        public static DialogResult AlarmPopUp(string message, int type, string info)
        {
            ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lamp_Green);
             message = LocalizationProvider.GetString("SomeErrorMessage");
             info = LocalizationProvider.GetString("Error");

            switch (type)
            {
                case 0:
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Red);
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Buzzer);
                    //return MessageBox.Show(message, info, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return MessageBox.Show( message,info,MessageBoxButtons.OK,MessageBoxIcon.Error
                    );
                case 1:
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Red);
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Buzzer);
                    return MessageBox.Show(message, info, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                case 2:
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Red);
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Buzzer);
                    return MessageBox.Show(message, info, MessageBoxButtons.OK, MessageBoxIcon.Information);
                default:
                    return DialogResult.OK;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cycletime"></param>
        /// <param name="status"></param>
        public static void GradeSeqSaveToCsv(List<GradeVerifyModel> grdMdl)
        {
            string timestamp = DateTime.Now.ToString("ddMMyyyy_HH");
            string date = DateTime.Now.Date.ToString("ddMMyyy");
            string folder = string.Format(@"D:\TEAL_Log_Data\ProductionData\GradeDataSeq{0}", date);
            Directory.CreateDirectory(folder);

            string fileName = string.Format("GradeVerifySeq_{0}.csv", DateTime.Now.ToString("ddMMyyyy"));
            string fullFilePath = Path.Combine(folder, fileName);

            string timestampData = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            bool fileExists = File.Exists(fullFilePath);
            using (StreamWriter sw = new StreamWriter(fullFilePath, true, Encoding.UTF8))
            {
                if (!fileExists)
                {
                    sw.WriteLine("TimeStamp,Shift,UnitSerialNumber,MoNumber,SerialNumber,ScannedSerialNumber,Grade");
                }

                foreach (var item in grdMdl)
                {
                    sw.WriteLine($"{timestampData},{GlobalClass.CurrentShift},{item.UnitSerialNumber},{item.MoNumber},{item.ExpectedSerialNumber},{item.ScannedSerialNumber},{item.GradeData}");
                }
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cycletime"></param>
        /// <param name="status"></param>
        public static void UploadCycleTime(string sequenceType, string passcount, double cycleTime)
        {
            string timestamp = DateTime.Now.ToString("ddMMyyyy_HH");
            string date = DateTime.Now.Date.ToString("ddMMyyy");
            string folder = string.Format(@"D:\TEAL_Log_Data\CycleTimeLogs\CycleTime_{0}", date);
            Directory.CreateDirectory(folder);

            string fileName = string.Format("CycleTime_{0}.csv", DateTime.Now.ToString("ddMMyyyy"));
            string fullFilePath = Path.Combine(folder, fileName);

            string timestampData = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            bool fileExists = File.Exists(fullFilePath);
            using (StreamWriter sw = new StreamWriter(fullFilePath, true, Encoding.UTF8))
            {
                if (!fileExists)
                {
                    sw.WriteLine("TimeStamp,Conveyour,Shift,Passcount,CycleTime");
                }
                sw.WriteLine($"{timestampData},{sequenceType},{GlobalClass.CurrentShift},{passcount},{cycleTime}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cycletime"></param>
        /// <param name="usn"></param>
        /// <param name="awaitingUsn"></param>
        /// <param name="MoNumber"></param>
        /// <param name="seqCode"></param>
        public static void LaserSeqSave(string cycletime, string usn, string awaitingUsn, string MoNumber, string seqCode)
        {
            string timestamp = DateTime.Now.ToString("ddMMyyyy_HH");
            string date = DateTime.Now.Date.ToString("ddMMyyy");
            string folder = string.Format(@"D:\TEAL_Log_Data\ProductionData\LaserDataSeq{0}", date);
            Directory.CreateDirectory(folder);

            string fileName = string.Format("LaserDataSeq{0}_{1}.csv", DateTime.Now.ToString("ddMMyyyy_HH"), GlobalClass.CurrentShift);

            string fullFilePath = Path.Combine(folder, fileName);

            string timestampData = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            bool fileExists = File.Exists(fullFilePath);
            using (StreamWriter sw = new StreamWriter(fullFilePath, true, Encoding.UTF8))
            {
                if (!fileExists)
                {
                    sw.WriteLine("TimeStamp,USN,CycleTime,AwaitingUSNs,MONumber,SeqCode");
                }
                sw.WriteLine($"{timestamp},{usn},{cycletime.ToString()},{awaitingUsn},{MoNumber},{seqCode}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grd"></param>
        /// <returns></returns>
        public static bool InsertGrade(List<GradeVerifyModel> grd)
        {
            try
            {
                string connString = ConfigGlobalClass.SQL_ConnStr;
                DataTable dt = new DataTable();

                dt.Columns.Add("CURRDATE", typeof(DateTime));
                dt.Columns.Add("Shift", typeof(string));
                dt.Columns.Add("UNITSERIALNUMBER", typeof(string));
                dt.Columns.Add("MO_NUMBER", typeof(string));
                dt.Columns.Add("SerialNumber", typeof(string));
                dt.Columns.Add("Grade", typeof(string));
                dt.Columns.Add("ScannedSerialNumber", typeof(string));

                foreach (var item in grd)
                {
                    dt.Rows.Add(item.CurrDateTime, item.Shift, item.UnitSerialNumber, item.MoNumber, item.ExpectedSerialNumber, item.GradeData, item.ScannedSerialNumber);
                }
                using (SqlConnection sqlConnection = new SqlConnection(connString))
                {
                    sqlConnection.Open();
                    using (SqlBulkCopy blk = new SqlBulkCopy(sqlConnection))
                    {
                        blk.DestinationTableName = "GRADEPRODDATA";

                        blk.ColumnMappings.Add("CURRDATE", "CURRDATE");
                        blk.ColumnMappings.Add("Shift", "Shift");
                        blk.ColumnMappings.Add("UNITSERIALNUMBER", "UNITSERIALNUMBER");
                        blk.ColumnMappings.Add("MO_NUMBER", "MO_NUMBER");
                        blk.ColumnMappings.Add("SerialNumber", "SerialNumber");
                        blk.ColumnMappings.Add("Grade", "Grade");
                        blk.ColumnMappings.Add("ScannedSerialNumber", "ScannedSerialNumber");

                        blk.WriteToServer(dt);
                    }
                }
                return true;
            }
            catch (Exception ex2)
            {

                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static bool UpdateMachineStatus()
        {
            try
            {
                string shift = GlobalClass.CurrentShift;
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Date", GlobalClass.ProductionDate),
                    new SqlParameter("@Shift", shift),
                    new SqlParameter("@PassCount", ConfigGlobalClass.dGlobal_Pass_count),
                    new SqlParameter("@FailCount",ConfigGlobalClass.dGlobal_Reject_count ),
                    new SqlParameter("@Yield",ConfigGlobalClass.dGlobal_Yield_Count),
                    new SqlParameter("@OverallCount",ConfigGlobalClass.dGlobal_Total_count ),
                    new SqlParameter("@CycleTime",Cycle_Time_Conv),
                    new SqlParameter("@CycleTime2",Cycle_Time_Conv_2),
                    new SqlParameter("@dateTime",DateTime.Now)
                };
                var result = SqlUtility.ExecuteNonQueryAsyncNew("SP_UpsertMachineStatus", parameters);

                return true;

            }
            catch (Exception ex2)
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static async void GetMachineStatus()
        {
            try
            {
                //ConfigGlobalClass.dGlobal_Pass_count = 0;
                //ConfigGlobalClass.dGlobal_Reject_count = 0;
                //ConfigGlobalClass.dGlobal_Yield_Count = 0;
                //ConfigGlobalClass.dGlobal_Total_count = 0;

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Shift", GlobalClass.CurrentShift),
                };

                DataTable dt = await SqlUtility.ExecuteQueryAsync("SP_GetMachineCurrentStatus", parameters);

                if (dt.Rows.Count == 0)
                    return;

                ConfigGlobalClass.dGlobal_Pass_count = dt.Rows[0].Field<int>("TotalPassCount");
                ConfigGlobalClass.dGlobal_Reject_count = dt.Rows[0].Field<int>("TotalFailCount");
                ConfigGlobalClass.dGlobal_Yield_Count = dt.Rows[0].Field<int>("Yield");
                ConfigGlobalClass.dGlobal_Total_count = dt.Rows[0].Field<int>("TotalOverallCount");
            }
            catch (Exception ex2)
            {
                //Log error
            }
        }

        #region Laser Marking Stopping

        /// <summary>
        ///  LMM Lifter LH Move Stopping Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> LHLifterStoppingAsync(int pollInterval = 2000)
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Stopper_Lifter_RH_Stepper]["Stop"]; //Stopper_Lifter_LH_Stepper
                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Stoping_Pos_Fb]) //Carr_LH_Lift_Motr_Stoping_Pos_Fb...
                {
                    stopper_Lifter_RH_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (stopper_Lifter_RH_Stepper.MoveForward(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Stoping_Pos_Fb])  //Carr_LH_Lift_Motr_Stoping_Pos_Fb...
                        {
                            stopper_Lifter_RH_Stepper.Stop();
                            return true;
                        }
                    }
                }
                stopper_Lifter_RH_Stepper.Stop();
                return false;
            });
        }

        /// <summary>
        /// LMM Lifter RH Move Stopping Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> RHLifterStoppingAsync(int pollInterval = 2000)
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Stopper_Lifter_LH_Stepper]["Stop"]; //Stopper_Lifter_RH_Stepper

                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Stoping_Pos_Fb])  //Carr_RH_Lift_Motr_Stoping_Pos_Fb...
                {
                    stopper_Lifter_LH_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (stopper_Lifter_LH_Stepper.MoveForward(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Stoping_Pos_Fb])  //Carr_RH_Lift_Motr_Stoping_Pos_Fb...
                        {
                            stopper_Lifter_LH_Stepper.Stop();
                            return true;
                        }
                    }
                }
                stopper_Lifter_LH_Stepper.Stop();
                return false;
            });
        }


        #endregion


        #region Laser Marking Lifting

        /// <summary>
        /// LMM Lifter LH Move Lifting Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> LHLifterLiftingAsync(int pollInterval = 2000)
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Stopper_Lifter_RH_Stepper]["Lift"]; //Stopper_Lifter_LH_Stepper
                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb]) //Carr_LH_Lift_Motr_Lifting_Pos_Fb...
                {
                    stopper_Lifter_RH_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (stopper_Lifter_RH_Stepper.MoveForward(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb]) //Carr_LH_Lift_Motr_Lifting_Pos_Fb...
                        {
                            stopper_Lifter_RH_Stepper.Stop();
                            return true;
                        }
                    }
                }
                stopper_Lifter_RH_Stepper.Stop();
                return false;
            });
        }

        /// <summary>
        /// LMM Lifter RH Move Lifting Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> RHLifterLiftingAsync(int pollInterval = 2000)
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Stopper_Lifter_LH_Stepper]["Lift"]; //Stopper_Lifter_RH_Stepper

                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])  //Carr_RH_Lift_Motr_Lifting_Pos_Fb...
                {
                    stopper_Lifter_LH_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (stopper_Lifter_LH_Stepper.MoveForward(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])  //Carr_RH_Lift_Motr_Lifting_Pos_Fb...
                        {
                            stopper_Lifter_LH_Stepper.Stop();
                            return true;
                        }
                    }
                }
                stopper_Lifter_LH_Stepper.Stop();
                return false;

            });
        }

        #endregion


        #region Laser Marking Homing
        /// <summary>
        /// LMM Lifter LH Move Home Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> LHLifterHomingAsync(int pollInterval = 2500) //2000
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Stopper_Lifter_RH_Stepper]["Home"]; //Stopper_Lifter_LH_Stepper

                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb]) //Carr_LH_Lift_Motr_Home_Pos_Fb
                {
                    stopper_Lifter_RH_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (stopper_Lifter_RH_Stepper.MoveReverse(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])
                        {
                            stopper_Lifter_RH_Stepper.Stop();
                            return true;
                        }
                    }
                }
                stopper_Lifter_RH_Stepper.Stop();
                return false;

            });
        }

        /// <summary>
        /// LMM Lifter LH Move Home Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> RHLifterHomingAsync(int pollInterval = 2500)  //2000
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Stopper_Lifter_LH_Stepper]["Home"]; //Stopper_Lifter_RH_Stepper

                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb])  //Carr_RH_Lift_Motr_Home_Pos_Fb...
                {
                    stopper_Lifter_LH_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (stopper_Lifter_LH_Stepper.MoveReverse(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb])  //Carr_LH_Lift_Motr_Home_Pos_Fb...
                        {
                            stopper_Lifter_LH_Stepper.Stop();
                            return true;
                        }
                    }
                }
                stopper_Lifter_LH_Stepper.Stop();
                return false;
            });
        }



        public static Task<bool> LifterHomingLH()
        {
            return Task.Run(() =>
            {
                if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])  //Carr_LH_Lift_Motr_Home_Pos_Fb  ....
                {
                    stopper_Lifter_RH_Stepper.Stop();
                }
                while (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])  // stopper_Lifter_LH_Stepper    // Carr_LH_Lift_Motr_Home_Pos_Fb ... 
                {
                    if (stopper_Lifter_RH_Stepper.MoveReverse(
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Stopper_Lifter_RH_Stepper].HomingSpeed,
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Stopper_Lifter_RH_Stepper].Acc,
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Stopper_Lifter_RH_Stepper].DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])  //Carr_LH_Lift_Motr_Home_Pos_Fb  ....
                        {
                            stopper_Lifter_RH_Stepper.Stop();
                        }
                    }
                }
                stopper_Lifter_RH_Stepper.Stop();
                return true;
            });
        }

        public static Task<bool> LifterHomingRH()
        {
            return Task.Run(() =>
            {
                if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb])   //Carr_RH_Lift_Motr_Home_Pos_Fb
                {
                    stopper_Lifter_LH_Stepper.Stop();
                }
                while (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb]) //stopper_Lifter_RH_Stepper  //Carr_RH_Lift_Motr_Home_Pos_Fb
                {
                    if (stopper_Lifter_LH_Stepper.MoveReverse(
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Stopper_Lifter_LH_Stepper].HomingSpeed,
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Stopper_Lifter_LH_Stepper].Acc,
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Stopper_Lifter_LH_Stepper].DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb])   //Carr_RH_Lift_Motr_Home_Pos_Fb
                        {
                            stopper_Lifter_LH_Stepper.Stop();
                        }
                    }
                }
                stopper_Lifter_LH_Stepper.Stop();
                return true;
            });
        }

        #endregion


        #region GVS Stopper

        /// <summary>
        /// GVS Stopper Move Up Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> GradeStopperUpAsync(int pollInterval = 2000)
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Grade_Stopper_Stepper]["Up"];

                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Stoper_Up_Fb])
                {
                    grade_Stopper_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (grade_Stopper_Stepper.MoveForward(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Stoper_Up_Fb])
                        {
                            grade_Stopper_Stepper.Stop();
                            return true;
                        }
                    }
                }
                grade_Stopper_Stepper.Stop();
                return false;
            });
        }

        /// <summary>
        /// GVS Stopper Move Down Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Task<bool> GradeStopperDownAsyncseq(int pollInterval = 2000)
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Grade_Stopper_Stepper]["Down"];

                Stopwatch sw = new Stopwatch();
                sw.Start();

                if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Stoper_Dwn_Fb])
                {
                    grade_Stopper_Stepper.Stop();
                    return true;
                }

                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (grade_Stopper_Stepper.MoveReverse(p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Stoper_Dwn_Fb])
                        {
                            grade_Stopper_Stepper.Stop();
                            return true;
                        }
                    }
                }
                grade_Stopper_Stepper.Stop();
                return false;
            });
        }

        public static Task<bool> GradeStopperDownAsync()
        {
            return Task.Run(() =>
            {
                if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Stoper_Dwn_Fb])
                {
                    grade_Stopper_Stepper.Stop();
                }
                while (!ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Stoper_Dwn_Fb])
                {
                    if (grade_Stopper_Stepper.MoveReverse(
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Grade_Stopper_Stepper].HomingSpeed,
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Grade_Stopper_Stepper].Acc,
                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Grade_Stopper_Stepper].DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Stoper_Dwn_Fb])
                        {
                            grade_Stopper_Stepper.Stop();
                        }
                    }
                }
                grade_Stopper_Stepper.Stop();
                return true;
            });


        }

        #endregion

        public static async Task<bool> SendReceiveScanner(string val)
        {
            try
            {
                var scanner = ObjectList.Scanner1;

                if (!scanner.IsConnected)
                {
                    scanner.Connect();
                    return false;
                }

                string sendCmd = val + "\r\n";

                string result = await scanner.SendAndReceiveAsync(sendCmd);
                string res = result.TrimEnd('\r', '\n');

                On_fly_Scanning_data = res; // please dont comment

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// Conveyor1 butt feedback stop
        /// based on butt feedback, conveyor 1 will stop on that position
        /// </summary>
        /// <returns></returns>

        public static Task<bool> Conveyor1EntryPassAsync(int pollInterval = 10000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Entry"];

            return Task.Run(() =>
            {
                if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Butt_Pres_Fb])
                {
                    carrier_Convy1_Servo.StopJog();
                    carrier_Convy1_Servo.Stop();
                    return true;
                }
                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (carrier_Convy1_Servo.Jog(0, p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Butt_Pres_Fb])
                        {
                            carrier_Convy1_Servo.StopJog();
                            carrier_Convy1_Servo.Stop();
                            return true;
                        }
                    }
                }
                carrier_Convy1_Servo.Stop();
                return false;
            });

        }

        /// <summary>
        /// Conveyor1 to conveyor 2 Entry feedback stop
        /// </summary>
        /// <returns></returns>

        public static Task<bool> Conveyor1ExitPassAsync(int pollInterval = 10000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Entry"];

            return Task.Run(async () =>
            {
                if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Ety_Pres_Fb])
                {
                    await Task.Delay(300);
                    carrier_Convy1_Servo.StopJog();
                    carrier_Convy1_Servo.Stop();
                    return true;
                }
                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (carrier_Convy1_Servo.Jog(0, p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Ety_Pres_Fb])
                        {
                            await Task.Delay(300);
                            carrier_Convy1_Servo.StopJog();
                            carrier_Convy1_Servo.Stop();
                            return true;
                        }
                    }
                }
                carrier_Convy1_Servo.Stop();
                return false;
            });

        }


        /// <summary>
        /// Conveyor2 butt reach feedback stop
        /// </summary>
        /// <returns></returns>
        public static Task<bool> Conveyor2ButtEntryAsync(int pollInterval = 10000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy2_Servo]["Entry"];

            return Task.Run(() =>
            {
                if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Butt_Pres_Fb])
                {
                    carrier_Convy2_Servo.StopJog();
                    carrier_Convy2_Servo.Stop();
                    return true;
                }
                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (carrier_Convy2_Servo.Jog(0, p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Butt_Pres_Fb])
                        {
                            carrier_Convy2_Servo.StopJog();
                            carrier_Convy2_Servo.Stop();
                            return true;
                        }
                    }
                }
                carrier_Convy2_Servo.Stop();
                return false;
            });

        }

        /// <summary>
        /// Conveyor2 entry reach feedback stop
        /// </summary>
        /// <returns></returns>
        public static Task<bool> Conveyor2EntryReachAsync(int pollInterval = 10000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy2_Servo]["Entry"];

            return Task.Run(() =>
            {
                if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb])
                {
                    carrier_Convy2_Servo.StopJog();
                    carrier_Convy2_Servo.Stop();
                    return true;
                }
                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (carrier_Convy2_Servo.Jog(0, p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb])
                        {
                            carrier_Convy2_Servo.StopJog();
                            carrier_Convy2_Servo.Stop();
                            return true;
                        }
                    }
                }
                carrier_Convy2_Servo.Stop();
                return false;
            });

        }
        /// <summary>
        /// Conveyor2 exit out feedback stop
        /// </summary>
        /// <returns></returns>
        public static Task<bool> Conveyor2ExitAsync(int pollInterval = 10000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy2_Servo]["Entry"];

            return Task.Run(() =>
            {
                if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb])
                {
                    carrier_Convy2_Servo.StopJog();
                    carrier_Convy2_Servo.Stop();
                    return true;
                }
                while (sw.ElapsedMilliseconds < pollInterval)
                {
                    if (carrier_Convy2_Servo.Jog(0, p.ManualSpeed, p.Acc, p.DeAcc))
                    {
                        if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb])
                        {
                            carrier_Convy2_Servo.StopJog();
                            carrier_Convy2_Servo.Stop();
                            return true;
                        }
                    }
                }
                carrier_Convy2_Servo.Stop();
                return false;
            });

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Task<bool> Conv1()
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Home"];
                carrier_Convy1_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 10000);

                return true;
            });
        }




        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Task<bool> Conv2()
        {
            return Task.Run(() =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy2_Servo]["Home"];
                carrier_Convy2_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 10000);


                return true;
            });
        }
        public static Task<bool> Conv2DryRun(int delayTime, ushort direction = 0)
        {
            return Task.Run(async () =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy2_Servo]["Home"];
                carrier_Convy2_Servo.Jog(direction, p.ManualSpeed, p.Acc, p.DeAcc);

                await Task.Delay(delayTime);
                carrier_Convy2_Servo.StopJog();
                carrier_Convy2_Servo.Stop();
                return true;
            });
        }
        public static Task<bool> Conv1DryRun(int delayTime, ushort direction = 0)
        {
            return Task.Run(async () =>
            {
                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Home"];
                carrier_Convy1_Servo.Jog(direction, p.ManualSpeed, p.Acc, p.DeAcc);

                await Task.Delay(delayTime);
                carrier_Convy1_Servo.StopJog();
                carrier_Convy1_Servo.Stop();
                return true;
            });
        }

    }

}
