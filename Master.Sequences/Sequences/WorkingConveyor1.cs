using ExceptionLib;
using Master.AlarmHandler;
using Master.AutoSequences;
using Master.Configuration;
using Master.SharedUtilities;
using Master.UI.Localization;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.Sequences.Sequences
{
    public class WorkingConveyor1
    {

        #region General Variables
        public static string StationName = "Laser Marking";
        public static Stopwatch Cycle_Time = new Stopwatch();
        public static double CTtime1 = 0.00;
        public static string ModuleName = "Laser Marking AutoSequence";
        public static int iWorkingConStep = 5;
        private static bool IsLaserMarkingDone = false;
        #endregion


        /// <summary>
        /// Start Laser Marking Sequence
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static async Task LaserMarking_Seq(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && GlobalClass.current_MCStatus != MachineStatus.Stop)
                {
                    GlobalClass.PauseEvent.WaitOne();
                    if (GlobalClass.current_MCStatus != MachineStatus.Pause)
                    {
                        {
                            switch (iWorkingConStep)
                            {
                                #region Check And Send Ready To Receive
                                case 5:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            #region Next Step
                                            iWorkingConStep = 10;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Ready to receive signal is sent to ", "");
                                            #endregion
                                            break;
                                        }
                                        else
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Inplace_Pres_Fb]
                                            && !ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Exit_Pres_Fb])
                                            {
                                                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Carr_Conv_Rdy_To_Rece_Ety_Side);

                                                #region Next Step
                                                iWorkingConStep = 10;
                                                #endregion

                                                #region Running Log
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Ready to receive signal is sent to ", "");
                                                #endregion

                                            }
                                        }
                                        break;
                                    }
                                #endregion

                                #region Wait For Ready To Send
                                case 10:
                                    {
                                        SeqGlobalClass.On_fly_Scanning_data = ""; //ATS48251622004340059757
                                        SeqGlobalClass.isnsString = string.Empty;
                                        SeqGlobalClass.isns.Clear(); //  //  clearall 8 SN
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            #region Next Step
                                            iWorkingConStep = 15;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Is Ready Receive From Previous Station...", "");
                                            #endregion
                                            break;
                                        }
                                        else
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Conv_Rdy_To_Sent_Ety_Side])
                                            {
                                                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Carr_Conv_Rdy_To_Rece_Ety_Side);

                                                #region Next Step
                                                iWorkingConStep = 15;
                                                #endregion

                                                #region Running Log
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Is Ready Receive From Previous Station...", "");
                                                #endregion
                                            }
                                        }

                                    }
                                    break;
                                #endregion

                                #region Lifter moves up to Stopping the carrier and sensor Feedback
                                case 15:

                                    bool[] stoppers = await Task.WhenAll(SeqGlobalClass.LHLifterStoppingAsync(pollInterval: ConfigGlobalClass.stopLH)
                                        , SeqGlobalClass.RHLifterStoppingAsync(pollInterval: ConfigGlobalClass.stopRH));

                                    if (stoppers[0] == true && stoppers[1] == true)
                                    {
                                        if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Stoping_Pos_Fb]
                                            && ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Stoping_Pos_Fb])
                                        {
                                            #region Next Step
                                            iWorkingConStep = 20;
                                            #endregion

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Lifter Moved to Stopping Poition.", "");
                                            #endregion
                                        }
                                        else
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Stoping_Pos_Fb])
                                            {
                                                await AlarmHelper.TriggerAlarmAsync(ECode.X15_Lifter_LH_Work1_Stopper_Error, true, 0);
                                                iWorkingConStep = 15;
                                            }
                                            else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Stoping_Pos_Fb])
                                            {
                                                await AlarmHelper.TriggerAlarmAsync(ECode.X12_Lifter_RH_Work1_Stopper_Error, true, 0);
                                                iWorkingConStep = 15;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Stoping_Pos_Fb])
                                        {
                                            await AlarmHelper.TriggerAlarmAsync(ECode.X15_Lifter_LH_Work1_Stopper_Error, true, 0);
                                            iWorkingConStep = 15;
                                        }
                                        else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Stoping_Pos_Fb])
                                        {
                                            await AlarmHelper.TriggerAlarmAsync(ECode.X12_Lifter_RH_Work1_Stopper_Error, true, 0);
                                            iWorkingConStep = 15;
                                        }

                                    }
                                    break;
                                #endregion

                                #region Turn On Conveyor
                                case 20:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Ety_Pres_Fb])
                                            {
                                                Cycle_Time.Restart();
                                                SeqGlobalClass.Cycle_Time_Conv = 0;
                                                SeqGlobalClass.LaserResults.Clear();
                                                SeqGlobalClass.GVS_Response = string.Empty;
                                                SeqGlobalClass.GVS_Response_1 = string.Empty;
                                                SeqGlobalClass.GVS_Response_2 = string.Empty;
                                                SeqGlobalClass.GVS_Response_3 = string.Empty;

                                                SeqGlobalClass.Pass_status = false;

                                                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Entry"];
                                                SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                                                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Carr_Conv_Rdy_To_Rece_Ety_Side);

                                                #region Next Step
                                                iWorkingConStep = 22;
                                                #endregion
                                            }
                                        }
                                        else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            Cycle_Time.Restart();
                                            SeqGlobalClass.GVS_Response = "";
                                            SeqGlobalClass.GVS_Response_1 = "";
                                            SeqGlobalClass.GVS_Response_2 = "";
                                            SeqGlobalClass.GVS_Response_3 = "";

                                            SeqGlobalClass.Pass_status = false;

                                            //var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Entry"];

                                            SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                                            if (await SeqGlobalClass.Conv1DryRun(1400))
                                            //if (SeqGlobalClass.carrier_Convy1_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 5000))
                                            {
                                                #region Next Step
                                                iWorkingConStep = 35;
                                                #endregion
                                            }
                                        }
                                    }
                                    break;
                                #endregion

                                #region Butt Confirm
                                case 22:
                                    {
                                        if (await SeqGlobalClass.Conveyor1EntryPassAsync())
                                        {
                                            #region Next Step
                                            iWorkingConStep = 25;
                                            #endregion
                                        }
                                        else
                                        {
                                            iWorkingConStep = 22;
                                            await AlarmHelper.TriggerAlarmAsync(ECode.X9_Conv1_Stoper_Carr_Butt_Pres_Fb_Error, true, 0);
                                        }
                                    }
                                    break;
                                #endregion

                                #region On fly Scanning
                                case 25:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (!GlobalClass.Scanner_Bypass)
                                            {
                                                if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Butt_Pres_Fb])
                                                {
                                                    if (await SeqGlobalClass.SendReceiveScanner("||>trigger on"))  //ATS48251622004340059757
                                                    {
                                                        if (!string.IsNullOrEmpty(SeqGlobalClass.On_fly_Scanning_data) //"Fail to Send"
                                                            && SeqGlobalClass.On_fly_Scanning_data != "Timeout")
                                                        {
                                                            #region Running logging
                                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, $"Scanner trigger successful. Scan Data: {SeqGlobalClass.On_fly_Scanning_data}", "");
                                                            #endregion


                                                            string data = SeqGlobalClass.On_fly_Scanning_data;
                                                            SeqGlobalClass.UILaser_UnitSerialNumber = data;
                                                            SeqGlobalClass.On_fly_Scanning_data = "";
                                                            bool result = await SFCSMethod.GetMoInfoApi(data);
                                                            if (result)
                                                            {
                                                                SeqGlobalClass.UILaser_SNS = SeqGlobalClass.isns;
                                                                //SeqGlobalClass.On_fly_Scanning_data = string.Empty;
                                                                #region Next Step
                                                                iWorkingConStep = 30;
                                                                #endregion
                                                            }
                                                            else
                                                            {
                                                                #region Next Step
                                                                iWorkingConStep = 25; //30
                                                                #endregion
                                                            }
                                                        }
                                                        else
                                                        {
                                                            DialogResult res = SeqGlobalClass.AlarmPopUp("Unit Serial Number not found", 0, "Error");
                                                            if (res == DialogResult.OK)
                                                            {
                                                                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Green);
                                                                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lamp_Red);
                                                                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lamp_Buzzer);
                                                                iWorkingConStep = 70;
                                                                SeqGlobalClass.SFCNotPass = true;

                                                                bool[] sts = await Task.WhenAll(SeqGlobalClass.LHLifterHomingAsync(),
                                                                                              SeqGlobalClass.RHLifterHomingAsync());

                                                                if (sts[0] == true && sts[1] == true)
                                                                {
                                                                    if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb] &&
                                                                        ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])
                                                                    {
                                                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "LH&RH lifter is moving to Home Position", "");
                                                                    }
                                                                }

                                                                if (await SeqGlobalClass.GradeStopperDownAsyncseq())
                                                                {
                                                                    Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Grade Verifier stopper is moving down position", "");
                                                                }

                                                                await Task.WhenAll(SeqGlobalClass.Conv1(), SeqGlobalClass.Conv2());
                                                                await Task.Delay(200);
                                                                SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                                                                SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        await AlarmHelper.TriggerAlarmAsync(ECode.Fly_Scanner_Data_Error, true, 0);
                                                        iWorkingConStep = 25;
                                                    }
                                                }
                                                else
                                                {
                                                    await AlarmHelper.TriggerAlarmAsync(ECode.X9_Conv1_Stoper_Carr_Butt_Pres_Fb_Error, true, 0);
                                                    iWorkingConStep = 35;
                                                }
                                            }
                                            else
                                            {
                                                #region Next Step
                                                iWorkingConStep = 30;
                                                #endregion
                                            }
                                        }
                                    }

                                    break;
                                #endregion

                                #region Receive DMC Code
                                case 30:
                                    {
                                        if (SeqGlobalClass.isns.Count == 0 && !GlobalClass.Scanner_Bypass)
                                        {
                                            DialogResult result = SeqGlobalClass.AlarmPopUp("No Data returned from SFC", 0, "Error");
                                            if (result == DialogResult.OK)
                                            {
                                                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lamp_Green);
                                                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lamp_Red);
                                                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lamp_Buzzer);
                                                iWorkingConStep = 70;
                                                SeqGlobalClass.SFCNotPass = true;

                                                bool[] sts = await Task.WhenAll(SeqGlobalClass.LHLifterHomingAsync(),
                                                                               SeqGlobalClass.RHLifterHomingAsync());

                                                if (sts[0] == true && sts[1] == true)
                                                {
                                                    if (ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb] &&
                                                        ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])
                                                    {
                                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Lifter moved to home position", "");
                                                    }

                                                }

                                                if (await SeqGlobalClass.GradeStopperDownAsyncseq())
                                                {
                                                    Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "grade stopper is moving down position", "");
                                                }

                                                await Task.WhenAll(SeqGlobalClass.Conv2(), SeqGlobalClass.Conv1());
                                                await Task.Delay(1000);
                                                SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                                                SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();

                                            }
                                        }
                                        else
                                        {
                                            SeqGlobalClass.SFCNotPass = false;
                                            iWorkingConStep = 35;
                                        }
                                    }
                                    break;
                                #endregion

                                #region Lifter LH & RH Motor Move Up Lifting Position
                                case 35:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {

                                            if (SeqGlobalClass.carrier_Convy1_Servo.Stop())
                                            {
                                                bool[] sts = await Task.WhenAll(
                                                      SeqGlobalClass.LHLifterLiftingAsync(pollInterval: ConfigGlobalClass.liftLH),
                                                      SeqGlobalClass.RHLifterLiftingAsync(pollInterval: ConfigGlobalClass.liftRH));

                                                if (sts[0] == true && sts[1] == true)
                                                {
                                                    if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb]
                                                        && ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])
                                                    {
                                                        #region Next Step
                                                        iWorkingConStep = 40;
                                                        #endregion

                                                        #region Running Log
                                                        Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Lifter Moved to Lifting Poition.", "");
                                                        #endregion
                                                    }
                                                    else
                                                    {
                                                        if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])
                                                        {
                                                            await AlarmHelper.TriggerAlarmAsync(ECode.X16_Lifter_LH_Work2_Lifter_Error, true, 0);
                                                            iWorkingConStep = 35;
                                                        }
                                                        else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb])
                                                        {
                                                            await AlarmHelper.TriggerAlarmAsync(ECode.X13_Lifter_RH_Work2_Lifter_Error, true, 0);
                                                            iWorkingConStep = 35;
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])
                                                    {
                                                        await AlarmHelper.TriggerAlarmAsync(ECode.X16_Lifter_LH_Work2_Lifter_Error, true, 0);
                                                        iWorkingConStep = 35;
                                                    }
                                                    else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb])
                                                    {
                                                        await AlarmHelper.TriggerAlarmAsync(ECode.X13_Lifter_RH_Work2_Lifter_Error, true, 0);
                                                        iWorkingConStep = 35;
                                                    }

                                                }
                                            }
                                            else
                                            {
                                                iWorkingConStep = 35;
                                            }
                                        }
                                        else if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Butt_Pres_Fb])
                                            {
                                                if (SeqGlobalClass.carrier_Convy1_Servo.Stop())
                                                {
                                                    bool[] sts = await Task.WhenAll(SeqGlobalClass.LHLifterLiftingAsync(pollInterval: ConfigGlobalClass.liftLH)
                                                    , SeqGlobalClass.RHLifterLiftingAsync(pollInterval: ConfigGlobalClass.liftRH));

                                                    if (sts[0] == true && sts[1] == true)
                                                    {
                                                        if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb]
                                                        && ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])
                                                        {
                                                            #region Next Step
                                                            iWorkingConStep = 40;
                                                            #endregion

                                                            #region Running Log
                                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Lifter Moved to Lifting Poition.", "");
                                                            #endregion
                                                        }
                                                        else
                                                        {
                                                            if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])
                                                            {
                                                                await AlarmHelper.TriggerAlarmAsync(ECode.X16_Lifter_LH_Work2_Lifter_Error, true, 0);
                                                                iWorkingConStep = 35;
                                                            }
                                                            else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb])
                                                            {
                                                                await AlarmHelper.TriggerAlarmAsync(ECode.X13_Lifter_RH_Work2_Lifter_Error, true, 0);
                                                                iWorkingConStep = 35;
                                                            }

                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Lifting_Pos_Fb])
                                                        {
                                                            await AlarmHelper.TriggerAlarmAsync(ECode.X16_Lifter_LH_Work2_Lifter_Error, true, 0);
                                                            iWorkingConStep = 35;
                                                        }
                                                        else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Lifting_Pos_Fb])
                                                        {
                                                            await AlarmHelper.TriggerAlarmAsync(ECode.X13_Lifter_RH_Work2_Lifter_Error, true, 0);
                                                            iWorkingConStep = 35;
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    iWorkingConStep = 35;
                                                }
                                            }
                                            else
                                            {
                                                await AlarmHelper.TriggerAlarmAsync(ECode.X9_Conv1_Stoper_Carr_Butt_Pres_Fb_Error, true, 0);
                                                iWorkingConStep = 35;
                                            }
                                        }
                                    }
                                    break;
                                #endregion

                                #region Carrier inplace pressence sensor
                                case 40:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            #region Next Step
                                            iWorkingConStep = 45;
                                            #endregion
                                            break;
                                        }
                                        else if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Inplace_Pres_Fb])
                                            {
                                                #region Next Step
                                                iWorkingConStep = 45;
                                                #endregion
                                            }
                                            break;
                                        }
                                    }
                                    break;
                                #endregion

                                #region Laser Marking Process
                                case 45:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            #region Next Step
                                            iWorkingConStep = 50;
                                            #endregion

                                            await Task.Delay(1500);

                                            #region Running Log
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Laser Marking Process is done...", "");
                                            #endregion

                                            IsLaserMarkingDone = true;
                                            break;

                                        }
                                        else if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (!SeqGlobalClass.laser_bypass)
                                            {
                                                if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Inplace_Pres_Fb])
                                                {
                                                    if (!ObjectList.LaserMarker.CheckConnectionPing())
                                                    {
                                                        ObjectList.LaserMarker.Connect();
                                                    }
                                                    bool laserSts = await SeqGlobalClass.Laser_Marking_Auto_ProcessAsync();
                                                    if (laserSts)
                                                    {
                                                        if (await SeqGlobalClass.LaserTrigger())
                                                        {
                                                            if (!GlobalClass.SFC_PDCA_Bypass)
                                                            {
                                                                bool result = await SFCSMethod.UploadEngravingStatusApi(SeqGlobalClass.isnsString, ConfigGlobalClass.currentUserName);
                                                                if (result)
                                                                {
                                                                    Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "SFC Add Successfully", "");
                                                                    IsLaserMarkingDone = true;
                                                                    SeqGlobalClass.On_fly_Scanning_data = string.Empty;
                                                                    iWorkingConStep = 50;
                                                                }
                                                                else
                                                                {
                                                                    await AlarmHelper.TriggerAlarmAsync(ECode.Server_Error, true, 1);
                                                                    iWorkingConStep = 45;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Laser Marking is done.", "");
                                                                IsLaserMarkingDone = true;
                                                                SeqGlobalClass.On_fly_Scanning_data = string.Empty;
                                                                iWorkingConStep = 50;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            //DialogResult result = MessageBox.Show("Laser Not Itched Properly:", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                            DialogResult result = MessageBox.Show(
                                                                LocalizationProvider.GetString("LaserNotEtchedProperly"),
                                                                LocalizationProvider.GetString("Warning"),
                                                                MessageBoxButtons.OK,
                                                                MessageBoxIcon.Error);
                                                            if (result == DialogResult.OK)
                                                            {
                                                                SeqGlobalClass.ErrorClearLaser();
                                                                iWorkingConStep = 50;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        await AlarmHelper.TriggerAlarmAsync(ECode.Laser_Marker_Program_No_Error, true, 0);
                                                        iWorkingConStep = 45;
                                                    }

                                                }
                                                else
                                                {
                                                    await AlarmHelper.TriggerAlarmAsync(ECode.X10_Carrier_Conveyor_1_Inplace_Sensor_Errorror, true, 0);
                                                    iWorkingConStep = 45;
                                                }
                                            }
                                            else if (SeqGlobalClass.laser_dummy_run)
                                            {
                                                if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Inplace_Pres_Fb])
                                                {
                                                    if (!ObjectList.LaserMarker.CheckConnectionPing())
                                                    {
                                                        ObjectList.LaserMarker.Connect();
                                                    }
                                                    bool laserSts = await SeqGlobalClass.Laser_Marking_Auto_ProcessBypassonline();
                                                    if (laserSts)
                                                    {

                                                        if (await SeqGlobalClass.LaserTrigger())
                                                        {
                                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Laser Marking is done.", "");
                                                            IsLaserMarkingDone = true;
                                                            iWorkingConStep = 50;
                                                        }
                                                        else
                                                        {
                                                            //DialogResult result = MessageBox.Show("Laser Not Itched Properly:", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                            DialogResult result = MessageBox.Show(
                                                                LocalizationProvider.GetString("LaserNotEtchedProperly"),
                                                                LocalizationProvider.GetString("Warning"),
                                                                MessageBoxButtons.OK,
                                                                MessageBoxIcon.Error);
                                                            if (result == DialogResult.OK)
                                                            {
                                                                SeqGlobalClass.ErrorClearLaser();
                                                                iWorkingConStep = 50;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        await AlarmHelper.TriggerAlarmAsync(ECode.Laser_Marker_Program_No_Error, true, 0);
                                                        iWorkingConStep = 45;
                                                    }
                                                }
                                                else
                                                {
                                                    await AlarmHelper.TriggerAlarmAsync(ECode.Laser_Marker_Program_No_Error, true, 0);
                                                    iWorkingConStep = 45;
                                                }
                                            }
                                            else
                                            {
                                                await Task.Delay(5200);

                                                #region Running Log
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Laser Marking Process is done...", "");
                                                #endregion

                                                IsLaserMarkingDone = true;
                                                iWorkingConStep = 50;

                                            }
                                        }
                                    }
                                    break;
                                #endregion

                                #region Lifter moves Down and sensor Feedback
                                case 50:
                                    {

                                        bool[] sts = await Task.WhenAll(
                                                SeqGlobalClass.LHLifterHomingAsync(pollInterval: ConfigGlobalClass.homeLH),
                                                SeqGlobalClass.RHLifterHomingAsync(pollInterval: ConfigGlobalClass.homeRH));

                                        if (sts[0] == true && sts[1] == true)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb]
                                                && ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb])
                                            {
                                                #region Next Step
                                                iWorkingConStep = 55;
                                                #endregion


                                                #region Running Log
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Lifter Moved to Homing Poition.", "");
                                                #endregion
                                            }
                                            else
                                            {
                                                if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb])
                                                {
                                                    await AlarmHelper.TriggerAlarmAsync(ECode.X14_Lifter_LH_Home_Error, true, 0);
                                                    iWorkingConStep = 50;
                                                }
                                                else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])
                                                {
                                                    await AlarmHelper.TriggerAlarmAsync(ECode.X11_Lifter_RH_Home_Error, true, 0);
                                                    iWorkingConStep = 50;
                                                }

                                            }
                                        }
                                        else
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.Carr_LH_Lift_Motr_Home_Pos_Fb])
                                            {
                                                await AlarmHelper.TriggerAlarmAsync(ECode.X14_Lifter_LH_Home_Error, true, 0);
                                                iWorkingConStep = 50;
                                            }
                                            else if (!ConfigGlobalClass.DI[(int)EInput.Carr_RH_Lift_Motr_Home_Pos_Fb])
                                            {
                                                await AlarmHelper.TriggerAlarmAsync(ECode.X11_Lifter_RH_Home_Error, true, 0);
                                                iWorkingConStep = 50;
                                            }

                                        }
                                    }
                                    break;
                                #endregion

                                #region Send Carrier to Next Station
                                case 55:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            SeqGlobalClass.Laser_Marking_Status.Enqueue(true);

                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Ready to Receive Carrier from Carrier Conveyor 1.", "");

                                            #region Next Step
                                            iWorkingConStep = 60;
                                            #endregion
                                        }
                                        else
                                        {
                                            if (!(ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Ety_Pres_Fb]
                                               || ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb]
                                               || ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Inplace_Pres_Fb]
                                               || ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Conv_Stoping_Sen_Fb])
                                               && !SeqGlobalClass.Conveyor_2_Execution_In_Process)
                                            {
                                                SeqGlobalClass.UIGrade_MONumber = SeqGlobalClass.UILaser_MONumber;
                                                SeqGlobalClass.UIGrade_UnitSerialNumber = SeqGlobalClass.UILaser_UnitSerialNumber;
                                                SeqGlobalClass.UIGrade_SNS = SeqGlobalClass.UILaser_SNS;

                                                #region Next Step
                                                iWorkingConStep = 60;
                                                #endregion

                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Ready to Receive Carrier from Carrier Conveyor 1.", "");
                                            }
                                        }

                                    }
                                    break;
                                #endregion

                                #region  Carrier Conveyor 1 ON
                                case 60:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            //var q = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Exit"];

                                            //SeqGlobalClass.carrier_Convy1_Servo.Move_Abs(q.Position, q.ManualSpeed, q.Acc, q.DeAcc, 5000);
                                            if (await SeqGlobalClass.Conv1DryRun(1400))
                                            //if (SeqGlobalClass.carrier_Convy1_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 5000))
                                            {
                                                #region Next Step
                                                iWorkingConStep = 70;
                                                break;
                                            }




                                            #endregion
                                        }
                                        else
                                        {
                                            var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Exit"];

                                            SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                                            if (await SeqGlobalClass.Conveyor1ExitPassAsync())
                                            {
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");

                                                #region Next Step
                                                iWorkingConStep = 70;
                                                #endregion
                                            }
                                            else
                                            {
                                                await AlarmHelper.TriggerAlarmAsync(ECode.Carrier_Conveyor_1_Error, true, 0);
                                                iWorkingConStep = 55;
                                            }
                                        }
                                    }
                                    break;

                                #endregion

                                #region Carrier moves to the next station
                                case 65:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {

                                            #region Next Step
                                            iWorkingConStep = 70;
                                            #endregion

                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier moves to the GVS", "");
                                            break;
                                        }
                                        if (!SeqGlobalClass.smema_Bypass)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Exit_Pres_Fb])
                                            {
                                                iWorkingConStep = 70;
                                                Cycle_Time.Stop();
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier Reached Conveyor Exit.", "");
                                            }
                                            else
                                            {
                                                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Entry"];
                                                if (SeqGlobalClass.carrier_Convy1_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 5000))
                                                {
                                                    Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Exit_Pres_Fb])
                                            {
                                                iWorkingConStep = 70;
                                                Cycle_Time.Stop();
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier Reached Conveyor Exit.", "");
                                                break;
                                            }
                                            else
                                            {
                                                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Entry"];
                                                SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();

                                                if (SeqGlobalClass.carrier_Convy1_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 5000))
                                                {
                                                    iWorkingConStep = 70;
                                                    Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");
                                                }
                                            }
                                        }
                                    }

                                    break;
                                #endregion

                                #region Check Carrier Passed to Next Station
                                case 70:
                                    {
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            iWorkingConStep = 75;
                                            break;
                                        }
                                        else
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Exit_Pres_Fb])
                                            {
                                                iWorkingConStep = 75;
                                                Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier moved to the next station", "");
                                                break;
                                            }
                                            else
                                            {
                                                var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Carrier_Convy1_Servo]["Entry"];
                                                SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                                                if (SeqGlobalClass.carrier_Convy1_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 5000))
                                                {
                                                    Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Conveyor Started Moving...", "");
                                                }
                                            }
                                        }
                                    }
                                    break;
                                #endregion

                                #region Final Step
                                case 75:
                                    {
                                        if (SeqGlobalClass.carrier_Convy1_Servo.Stop())
                                        {
                                            SeqGlobalClass.On_fly_Scanning_data = string.Empty;
                                            iWorkingConStep = 5;
                                            Cycle_Time.Stop();
                                            SeqGlobalClass.Cycle_Time_Conv = Cycle_Time.Elapsed.TotalSeconds;


                                            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                ConfigGlobalClass.dGlobal_Pass_count += 1;
                                            }
                                            else
                                            {
                                                if (SeqGlobalClass.Pass_status && !SeqGlobalClass.laser_bypass)
                                                {
                                                    ConfigGlobalClass.dGlobal_Pass_count += 1;
                                                }
                                                else if (!SeqGlobalClass.laser_bypass)
                                                {
                                                    ConfigGlobalClass.dGlobal_Reject_count += 1;
                                                }

                                            }

                                            SeqGlobalClass.UploadCycleTime("Conveyor1", ConfigGlobalClass.dGlobal_Pass_count.ToString(), Cycle_Time.Elapsed.TotalSeconds);
                                            Logger.WriteLog(Logger.LogType.Running, ModuleName, StationName, "Carrier Conveyor_1 OFF", "");
                                        }
                                        else
                                        {
                                            iWorkingConStep = 75;
                                        }
                                    }
                                    break;

                                    #endregion
                            }
                        }
                    }
                    else
                    {
                        SeqGlobalClass.carrier_Convy1_Servo.Stop();
                    }
                }
            }

            catch (Exception)
            {

            }

        }
    }
}
