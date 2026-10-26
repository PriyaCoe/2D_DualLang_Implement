using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ExceptionLib;
using Master.AlarmHandler;
using Master.AutoSequences;
using Master.Configuration;
using Master.SharedUtilities;
using static Master.Configuration.Model.ProdModel;

namespace Master.Sequences.Sequences
{
    public class WorkingConveyor2
    {
        #region General Variables

        public static string StationName = "Grade Verifying";
        public static Stopwatch Cycle_Time = new Stopwatch();
        public static double CTtime2 = 0.00;
        public static string ModuleName = "Grade Verfier Sequence";
        public static int iWorkingConStep = 0;
        private static readonly string Y_Axis_Param = GlobalClass.g_sAppPath + @"\Data\YAxisGantryParamReceipe_Param.csv";
        public static Dictionary<string, double> Y_Pos = new Dictionary<string, double>();
        private static bool _laserMarkingStatus;

        #endregion

        #region Position Variables

        public static double Y_Gantry_Home_Pos = 0;
        public static double Y_Gantry_First_Pos = 0;
        public static double Y_Gantry_Second_Pos = 0;
        public static double Y_Gantry_Therid_Pos = 0;
        public static double Y_Gantry_Fourth_Pos = 0;
        private static double gradeDownPosition = -1;
        private static double gradeUpPosition = 29.58;

        #endregion


        public static double StartCycleTimeCT2()
        {
            CTtime2 = Convert.ToDouble(Cycle_Time.ElapsedMilliseconds / 1000);
            SeqGlobalClass.Cycle_Time_Conv_2 = CTtime2;
            return CTtime2;
        }

        /// <summary>
        /// Start GVS Sequence
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static async Task GradeVerify_Seq(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && GlobalClass.current_MCStatus != MachineStatus.Stop)
                {
                    GlobalClass.PauseEvent.WaitOne();

                    if (GlobalClass.current_MCStatus != MachineStatus.Pause)
                    {

                        switch (iWorkingConStep)
                        {
                            #region Stopper Up

                            case 0:
                                {
                                    if (await SeqGlobalClass.GradeStopperUpAsync(pollInterval: ConfigGlobalClass.gradeUP))
                                    {

                                        #region Next Step
                                        iWorkingConStep = 10;
                                        #endregion

                                        #region Running Log
                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Stoper Moves Up", "");
                                        #endregion
                                    }
                                    else
                                    {
                                        #region Alarm
                                        AlarmHelper.TriggerAlarmAsync(ECode.X29_Grade_Verifier_Stopper_Up_Error, true, 0);
                                        iWorkingConStep = 0;
                                        #endregion
                                    }
                                    break;
                                }

                            #endregion

                            #region Waiting For Recieve Signal From Previous Station

                            case 10:
                                if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                {
                                    #region Next Step
                                    iWorkingConStep = 15;
                                    #endregion

                                    break;
                                }

                                if (!SeqGlobalClass.smema_Bypass)
                                {
                                    if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Inplace_Pres_Fb])
                                    {
                                        #region Next Step
                                        iWorkingConStep = 20;
                                        #endregion

                                        #region Running Log
                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Is Ready Recieve From Previous Station...", "");
                                        #endregion
                                    }
                                }
                                else
                                {
                                    #region Next Step
                                    iWorkingConStep = 15;
                                    #endregion
                                }
                                break;
                            #endregion

                            #region Carrier passed Entry Side
                            case 15:
                                {
                                    if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        #region Next Step
                                        iWorkingConStep = 20;
                                        #endregion
                                        break;
                                    }
                                    else
                                    {
                                        if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Exit_Pres_Fb])
                                        {
                                            #region Next Step
                                            iWorkingConStep = 20;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier passed Entry...", "");
                                            #endregion
                                        }

                                    }
                                }
                                break;
                            #endregion

                            #region Carrier Conveyor 2 ON
                            case 20:
                                {
                                    if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        if (!SeqGlobalClass.SFCNotPass)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Exit_Pres_Fb] || ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Ety_Pres_Fb])
                                            {
                                                Cycle_Time.Restart();
                                                SeqGlobalClass.Cycle_Time_Conv_2 = 0;

                                                #region Next Step
                                                iWorkingConStep = 25;
                                                #endregion

                                                #region Running Log
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");
                                                #endregion
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //await Task.Delay(500);
                                        Cycle_Time.Restart();
                                        //SeqGlobalClass.Cycle_Time_Conv_2 = 0;

                                        //var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy2_Servo]["Entry"];
                                        //SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();

                                        if (await SeqGlobalClass.Conv2DryRun(1400))
                                        {
                                            SeqGlobalClass.Conveyor_2_Execution_In_Process = true;

                                            #region Next Step
                                            iWorkingConStep = 25;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");
                                            #endregion
                                        }
                                    }
                                }
                                break;
                            #endregion

                            #region  Carrier is Butt Confirmed and Inplace Position Presence
                            case 25:
                                if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                {
                                    #region Next Step
                                    iWorkingConStep = 30;
                                    #endregion

                                    #region Running Log
                                    Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier is Butt Confirmed and Inplace Position Presence.", "");
                                    #endregion

                                    break;
                                }
                                else
                                {
                                    if (await SeqGlobalClass.Conveyor2ButtEntryAsync())
                                    {
                                        SeqGlobalClass.UIGrade_Results.Clear();
                                        SeqGlobalClass.UIScanned_SNS.Clear();
                                        SeqGlobalClass.UIExtra_SNS.Clear();
                                        SeqGlobalClass.UIExtra_Grade.Clear();

                                        for (int i = 0; i < 8; i++)
                                        {
                                            SeqGlobalClass.UIScanned_SNS.Add("--");
                                            SeqGlobalClass.UIGrade_Results.Add("--");
                                        }

                                        SeqGlobalClass.Conveyor_2_Execution_In_Process = true;

                                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Conv_Stoping_Sen_Fb])
                                        {
                                            #region Next Step
                                            iWorkingConStep = 30;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier is Butt Confirmed and Inplace Position Presence.", "");
                                            #endregion
                                        }
                                    }
                                    else
                                    {
                                        iWorkingConStep = 25;
                                        AlarmHelper.TriggerAlarmAsync(ECode.Grade_Verifier_Stopper_Error, true, 0);
                                    }


                                }

                                break;
                            #endregion

                            #region Conveyor 2 OFF
                            case 30:
                                {
                                    if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        bool prc1 = SeqGlobalClass.carrier_Convy2_Servo.Stop();
                                        if (prc1)
                                        {
                                            #region Next Step
                                            iWorkingConStep = 35;
                                            #endregion

                                            #region Running Log
                                            await Logger.WriteLogasTask(Logger.LogType.Running, ModuleName, StationName, "Stopped Moving.", "");
                                            #endregion
                                        }
                                        break;
                                    }
                                    else if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        if (ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Butt_Pres_Fb]
                                            || ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Conv_Stoping_Sen_Fb])
                                        {
                                            bool prc1 = SeqGlobalClass.carrier_Convy2_Servo.Stop();
                                            if (prc1)
                                            {
                                                #region Next Step
                                                iWorkingConStep = 35;
                                                #endregion

                                                #region Running Log
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Stopped Moving.", "");
                                                #endregion
                                            }
                                        }

                                    }
                                }
                                break;
                            #endregion

                            #region Stopper motor Down to Home position
                            case 35:
                                {
                                    if (await SeqGlobalClass.GradeStopperDownAsyncseq(pollInterval: ConfigGlobalClass.gradeDwn))
                                    {
                                        #region Next Step
                                        iWorkingConStep = 40;
                                        #endregion

                                        #region Running Log
                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Stoper Moves down", "");
                                        #endregion
                                    }
                                    else
                                    {
                                        iWorkingConStep = 35;
                                        AlarmHelper.TriggerAlarmAsync(ECode.X28_Grade_Verifier_Stopper_Down_Error, true, 0);
                                    }
                                }
                                break;
                            #endregion

                            #region Y axis motor slide moves forward to scanning position 1 and 3 (28mm)
                            case 40:
                                {
                                    if (SeqGlobalClass.allblk || SeqGlobalClass.blk1 || SeqGlobalClass.blk3)
                                    {
                                        YAxisMovement("Position1", ModuleName, StationName, 45);
                                    }
                                    else
                                    {
                                        iWorkingConStep = 45;
                                    }
                                }
                                break;
                            #endregion

                            #region Scanning DMC code of MLB 1 and 3 in Carrier by Grade verifier
                            case 45:
                                {
                                    if ((!SeqGlobalClass.grad_verfy_trigger_bypass) && (SeqGlobalClass.allblk || SeqGlobalClass.blk1 || SeqGlobalClass.blk3))
                                    {
                                        await ScanDMCCode(SeqGlobalClass.GVS_Response, 50, 45, "1");
                                    }
                                    else
                                    {
                                        iWorkingConStep = 50;
                                    }
                                }
                                break;
                            #endregion

                            #region X axis motor slide moves forward to scanning position 5 and 7 (28mm)
                            case 50:
                                {

                                    if (SeqGlobalClass.allblk || SeqGlobalClass.blk5 || SeqGlobalClass.blk7)
                                    {
                                        await XConveyorMovement("TriggerPosition", ModuleName, StationName, 55);
                                    }
                                    else
                                    {
                                        iWorkingConStep = 55;
                                    }

                                }
                                break;
                            #endregion

                            #region Scanning DMC code of MLB 5 and 7 in Carrier by Grade verifier
                            case 55:
                                {
                                    if ((!SeqGlobalClass.grad_verfy_trigger_bypass) && (SeqGlobalClass.allblk || SeqGlobalClass.blk5 || SeqGlobalClass.blk7))
                                    {
                                        await Task.Delay(1000);
                                        await ScanDMCCode(SeqGlobalClass.GVS_Response_1, 76, 55, "3");
                                    }
                                    else
                                    {
                                        iWorkingConStep = 76;
                                    }
                                }
                                break;
                            #endregion

                            #region Y axis motor slide moves forward to scanning position second Tray (28mm)
                            case 76:
                                {
                                    YAxisMovement("Position2", ModuleName, StationName, 77);
                                }
                                break;
                            #endregion

                            #region X axis motor slide moves Reverse to Reverse position  (35mm)
                            case 77:
                                {
                                    await XConveyorMovement("ReversePosition", ModuleName, StationName, 78);
                                }
                                break;
                            #endregion

                            #region  Scanning DMC code of MLB 2 and 4 in Carrier by Grade verifier
                            case 78:
                                {
                                    if ((!SeqGlobalClass.grad_verfy_trigger_bypass) && (SeqGlobalClass.allblk || SeqGlobalClass.blk2 || SeqGlobalClass.blk4))
                                    {
                                        await Task.Delay(500);
                                        await ScanDMCCode(SeqGlobalClass.GVS_Response_2, 79, 78, "2");
                                    }
                                    else
                                    {
                                        iWorkingConStep = 79;
                                    }
                                }
                                break;

                            #endregion

                            #region X axis motor slide moves forward to scanning position 6 and 8 (28mm)
                            case 79:
                                {
                                    if (SeqGlobalClass.allblk || SeqGlobalClass.blk6 || SeqGlobalClass.blk8)
                                    {
                                        await XConveyorMovement("TriggerPosition", ModuleName, StationName, 80);
                                    }
                                    else
                                    {
                                        iWorkingConStep = 80;
                                    }
                                }
                                break;
                            #endregion

                            #region Scanning DMC code of MLB 6 and 8 in Carrier by Grade verifier
                            case 80:
                                {
                                    if ((!SeqGlobalClass.grad_verfy_trigger_bypass) && (SeqGlobalClass.allblk || SeqGlobalClass.blk6 || SeqGlobalClass.blk8))
                                    {
                                        await Task.Delay(800);
                                        await ScanDMCCode(SeqGlobalClass.GVS_Response_3, 800, 80, "4");
                                    }
                                    else
                                    {
                                        iWorkingConStep = 800;
                                    }
                                }
                                break;
                            #endregion

                            #region  Y axis motor slide moves backward to Safe position
                            case 800:
                                {
                                    YAxisMovement("Position1", ModuleName, StationName, 85);
                                }
                                break;
                            #endregion

                            #region  Ready to send the carrier signal transferrred to next station
                            case 85:
                                {
                                    if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        iWorkingConStep = 90;
                                        break;
                                    }
                                    else if (!SeqGlobalClass.smema_Bypass)
                                    {
                                        if (ConfigGlobalClass.DI[(int)EInput.Conv_Rdy_To_Rec_Exit_Side])
                                        {
                                            ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Carr_Conv_Rdy_To_Send_Exit_Side);
                                            iWorkingConStep = 95;

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Recieved Signal For Send Carrier to Next Station.", "");
                                            #endregion
                                        }
                                        else
                                        {
                                            iWorkingConStep = 85;
                                        }
                                    }
                                }
                                break;
                            #endregion

                            #region  Waiting for ready to receive signal from next machine
                            case 90:
                                {
                                    if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        iWorkingConStep = 95;
                                    }
                                    else
                                    {
                                        if (!_laserMarkingStatus)
                                        {
                                            iWorkingConStep = 95;
                                        }
                                        else
                                        {
                                            iWorkingConStep = 95;
                                        }
                                    }
                                }
                                break;
                            #endregion

                            #region  Carrier moves to next station for 300mm @200 mm/sec
                            case 95:
                                {
                                    if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        if (await SeqGlobalClass.Conv2DryRun(1400))
                                        {
                                            #region Next Step
                                            iWorkingConStep = 100;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Moved Carrier", "");
                                            #endregion
                                        }
                                    }
                                    else
                                    {
                                        if (await SeqGlobalClass.Conveyor2EntryReachAsync())
                                        {

                                            #region Next Step
                                            iWorkingConStep = 96;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");
                                            #endregion
                                        }
                                    }
                                }
                                break;
                            #endregion

                            #region  Carrier moves to next station for 300mm @200 mm/sec
                            case 96:
                                {
                                    if (await SeqGlobalClass.Conveyor2ExitAsync())
                                    {

                                        #region Next Step
                                        iWorkingConStep = 105;
                                        #endregion

                                        #region Running Log
                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");
                                        #endregion
                                    }
                                }
                                break;
                            #endregion

                            #region  Stopper Motor moves Up
                            case 100:
                                {
                                    if (await SeqGlobalClass.GradeStopperUpAsync(pollInterval: ConfigGlobalClass.gradeUP))
                                    {
                                        #region Next Step
                                        iWorkingConStep = 105;
                                        #endregion

                                        #region Running Log
                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Stoper Moves Up", "");
                                        #endregion
                                    }
                                    else
                                    {
                                        AlarmHelper.TriggerAlarmAsync(ECode.X29_Grade_Verifier_Stopper_Up_Error, true, 0);
                                        iWorkingConStep = 100;
                                    }
                                }
                                break;
                            #endregion

                            #region Carrier conveyor Exit sensor OFF feed back 
                            case 105:
                                {
                                    if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        SeqGlobalClass.carrier_Convy2_Servo.Stop();
                                        #region Next Step
                                        iWorkingConStep = 110;
                                        #endregion

                                        #region Running Log
                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier moved to the next station", "");
                                        #endregion

                                        break;
                                    }
                                    else
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb])
                                        {
                                            SeqGlobalClass.carrier_Convy2_Servo.Stop();
                                            Cycle_Time.Stop();
                                            #region Next Step
                                            iWorkingConStep = 110;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier moved to the next station", "");
                                            #endregion

                                            break;
                                        }
                                        break;
                                    }
                                }
                            #endregion

                            #region Final Step
                            case 110:
                                {

                                    if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        SeqGlobalClass.Conveyor_2_Execution_In_Process = true;
                                        iWorkingConStep = 20;
                                        Cycle_Time.Stop();
                                        SeqGlobalClass.Cycle_Time_Conv_2 = Cycle_Time.Elapsed.TotalSeconds;
                                        SeqGlobalClass.UploadCycleTime("Conveyor2", ConfigGlobalClass.dGlobal_Pass_count.ToString(), Cycle_Time.Elapsed.TotalSeconds);

                                        #region Running Log
                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier moved to the next station", "");
                                        #endregion
                                    }
                                    else
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb])
                                        {
                                            SeqGlobalClass.Conveyor_2_Execution_In_Process = false;
                                            iWorkingConStep = 0;
                                            Cycle_Time.Stop();
                                            SeqGlobalClass.Cycle_Time_Conv_2 = Cycle_Time.Elapsed.TotalSeconds+2;
                                            SeqGlobalClass.UploadCycleTime("Conveyor2", ConfigGlobalClass.dGlobal_Pass_count.ToString(), Cycle_Time.Elapsed.TotalSeconds);

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier moved to the next station", "");
                                            #endregion

                                            UploadGradeDataQuene(SeqGlobalClass.UIGrade_UnitSerialNumber,
                                               SeqGlobalClass.UIGrade_MONumber,
                                               SeqGlobalClass.UIGrade_SNS,
                                               SeqGlobalClass.UIGrade_Results,
                                               SeqGlobalClass.UIScanned_SNS,
                                               SeqGlobalClass.UIExtra_SNS,
                                               SeqGlobalClass.UIExtra_Grade);

                                            break;
                                        }
                                    }

                                }
                                break;
                                #endregion
                        }
                    }
                    else
                    {
                        SeqGlobalClass.carrier_Convy2_Servo.Stop();
                    }
                }
            }
            catch (Exception e)
            {

            }

        }

        private static void UploadGradeDataQuene(string usn, string mo, List<string> serialNos, List<string> grades,
            List<string> scannedSns, List<string> extrasns, List<string> extragrade)
        {
            try
            {

                for (int i = 0; i < serialNos.Count; i++)
                {
                    var data = new GradeVerifyModel
                    {
                        CurrDateTime = DateTime.Now,
                        UnitSerialNumber = usn,
                        MoNumber = mo,
                        Shift = GlobalClass.CurrentShift,
                        ExpectedSerialNumber = serialNos[i],
                        ScannedSerialNumber = scannedSns[i],
                        GradeData = grades[i]
                    };

                    ProductionBackgroundService.EnqueGrade(data);
                }

                for (int i = 0; i < extrasns.Count; i++)
                {
                    var data = new GradeVerifyModel
                    {
                        CurrDateTime = DateTime.Now,
                        UnitSerialNumber = usn,
                        MoNumber = mo,
                        Shift = GlobalClass.CurrentShift,
                        ExpectedSerialNumber = "NA",
                        ScannedSerialNumber = extrasns[i],
                        GradeData = extragrade[i]
                    };

                    ProductionBackgroundService.EnqueGrade(data);
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// Trigger GVS
        /// </summary>
        /// <param name="gvsresponse"></param>
        /// <param name="triggerCount"></param>
        /// <param name="timeoutMs"></param>
        /// <returns></returns>
        public static async Task<bool> TriggerGradeVerifierAsync(string gvsresponse, string position, int triggerCount = 2, int timeoutMs = 2000)
        {
            try
            {
                if (!ObjectList.GradeVerifier.IsConnected)
                {
                    await ObjectList.GradeVerifier.ConnectAsync();
                }

                for (int i = 0; i < triggerCount; i++)
                {
                    bool ok = await SeqGlobalClass.GradeSendAndReceive("||>trigger on", pollIntervals: timeoutMs);
                    if (GlobalClass.g_bMachineMode == OperationMode.Production)
                    {
                        if (!ok)
                        {
                            continue;
                        }

                        string response = ObjectList.V_ReceiveGrdData2;
                        if (!string.IsNullOrEmpty(response) && response != "Timeout")
                        {
                            response = response.TrimEnd(',');
                            string[] arrayresp = response.Split(',');

                            for (int j = 0; j < arrayresp.Length; j++)
                            {
                                int s = arrayresp[j].LastIndexOf('(');
                                int e = arrayresp[j].LastIndexOf(')');

                                if (s < 0 || e < 0)
                                    continue;

                                Logger.WriteLog(Logger.LogType.Running, "TEST", "Grade1", string.Join(",", SeqGlobalClass.UIExtra_SNS), "");

                                string serial = arrayresp[j].Substring(0, s).Trim();
                                string grade = arrayresp[j].Substring(s + 1, e - s - 1);

                                int index = SeqGlobalClass.UIGrade_SNS.IndexOf(serial);

                                if (index >= 0)
                                {
                                    Logger.WriteLog(Logger.LogType.Running, "TEST", "Grade3", serial + grade, "");
                                    if (SeqGlobalClass.UIGrade_Results[index] == "--")
                                    {
                                        Logger.WriteLog(Logger.LogType.Running, "TEST", "Grade4", serial + grade, "");
                                        SeqGlobalClass.UIScanned_SNS[index] = serial;
                                        SeqGlobalClass.UIGrade_Results[index] = grade;
                                    }
                                }
                                else
                                {
                                    Logger.WriteLog(Logger.LogType.Running, "TEST", "Grade2", serial + grade, "");
                                    SeqGlobalClass.UIExtra_SNS.Add(serial);
                                    SeqGlobalClass.UIExtra_Grade.Add(grade);
                                }

                                if (!(grade == "A" || grade == "B" || grade == "C"))
                                {
                                    //SeqGlobalClass.Pass_status = false;
                                }
                            }
                        }
                        else
                        {
                            //SeqGlobalClass.Pass_status = false;
                        }

                        if (response != "+")
                            return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                return true;
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        /// Scan DMC
        /// </summary>
        /// <param name="step"></param>
        /// <returns></returns>
        private static async Task ScanDMCCode(string response, int successStep, int failStep, string position)
        {
            bool success = await TriggerGradeVerifierAsync(response, position);
            if (success)
            {
                iWorkingConStep = successStep;
            }
            else
            {
                await ObjectList.GradeVerifier.ConnectAsync();
                iWorkingConStep = failStep;
            }
        }

        public static void YAxisMovement(string position, string moduleName, string stationName, int successStep)
        {

            #region Running Log
            Logger.WriteLog(Logger.LogType.Running, moduleName, stationName, "Gantry Y axis Moving to Scanning " + position, "");
            #endregion

            var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Y_Axis_Top_Gantry_Servo][position];

            if (SeqGlobalClass.yAxis_Top_Gantry_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 4000))
            {
                #region Running Log
                Logger.WriteLog(Logger.LogType.Running, moduleName, stationName, "Gantry Y axis Moved to Scanning " + position, "");
                #endregion

                #region Next Step
                iWorkingConStep = successStep;
                #endregion
            }

        }

        public static async Task XConveyorMovement(string position, string moduleName, string stationName, int successStep)
        {

            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
            {
                ushort direction = (ushort)(position == "ReversePosition" ? 1 : 0);

                if (await SeqGlobalClass.Conv2DryRun(500, direction: direction))
                {
                    #region Next Step
                    iWorkingConStep = successStep;
                    #endregion
                }
            }
            else
            {
                SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();

                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy2_Servo][position];

                if (SeqGlobalClass.carrier_Convy2_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 4000))
                {
                    #region Next Step
                    iWorkingConStep = successStep;
                    #endregion
                }
            }
        }
    }
}
