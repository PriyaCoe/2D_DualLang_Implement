using ExceptionLib;
using HelperClassLib;
using Master.AlarmHandler;
using Master.AutoSequences;
using Master.Configuration;
using Master.Sequences.Sequences;
using Master.SharedUtilities;
using Master.UI.Library;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Master.UI.Localization;

namespace Master.SequenceHandler
{
    public static class GlobalAutoSequenceExecutor
    {
        private static System.Threading.Timer _timer;
        private static readonly object _lock = new object();
        private static List<Func<Task>> _methodsToRun;
        private static bool _isRunning = false;
        private static CancellationTokenSource _cts;
        private static bool bhomeseq_running = false;
        private static bool bautoseq_running = false;

        public static event Action OnMachineStatusChanged;

        static GlobalAutoSequenceExecutor()
        {
            AlarmHelper.OnAlarmTriggered += AlarmHelper_OnAlarmTriggered;
        }

        public static void SetMethods(params Func<Task>[] methods)
        {
            lock (_lock)
            {
                _methodsToRun = methods.ToList();
            }
        }

        public async static void Start()
        {
            if (GlobalClass.g_lstAlarmInfo.Any(a => a.alarmHappen))
            {

                //MessageBox.Show("Machine in Alarm State. Clear Alarms then Start the Sequence", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(
                    LocalizationProvider.GetString("MachineInAlarmState"),
                    LocalizationProvider.GetString("UnableToStartAutoSequence"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!GlobalClass.b_gHomingDone)
            {
                //MessageBox.Show(" Make sure homing is done properly ", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(
                    LocalizationProvider.GetString("EnsureHomingCompleted"),
                    LocalizationProvider.GetString("UnableToStartAutoSequence"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (GlobalClass.current_MCStatus == MachineStatus.Pause)
            {
                DialogResult resumeResult = DialogResult.No;

                Application.OpenForms[0].Invoke((MethodInvoker)delegate
                {
                    //resumeResult = MessageBox.Show($"Do you want to resume the auto sequence process in {GlobalClass.g_bMachineMode.ToString()} mode.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    resumeResult = MessageBox.Show(
                                    string.Format(
                                        LocalizationProvider.GetString("ResumeAutoSequenceConfirmation"),
                                        GlobalClass.g_bMachineMode.ToString()),
                                    LocalizationProvider.GetString("Confirmation"),
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Information);
                });

                if (resumeResult == DialogResult.No)
                {
                    return;
                }

                Resume();

                return;
            }

            if (bautoseq_running)
            {
                //MessageBox.Show("Sequence is already running", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(
                    LocalizationProvider.GetString("SequenceAlreadyRunning"),
                    LocalizationProvider.GetString("UnableToStartAutoSequence"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            DialogResult startResult = DialogResult.No;

            Application.OpenForms[0].Invoke((MethodInvoker)delegate
            {
                //startResult = MessageBox.Show($"Do you want to start the auto sequence process in {GlobalClass.g_bMachineMode.ToString()} mode.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                startResult = MessageBox.Show( string.Format(LocalizationProvider.GetString("StartAutoSequenceConfirmation"),
                                    GlobalClass.g_bMachineMode.ToString()),
                                    LocalizationProvider.GetString("Confirmation"),
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Information);
            });

            if (startResult == DialogResult.No)
            {
                return;
            }

            if (_cts == null)
            {
                _cts = new CancellationTokenSource();
            }

            bautoseq_running = true;

            GlobalClass.current_MCStatus = MachineStatus.Running;
            RaiseMachineStatusChanged();

            await AutoSequence.RunSequence(_cts);

            Logger.WriteLog(Logger.LogType.Running, "Start", "", "Auto Sequence Started", "");
        }

        public static void Stop()
        {
            GlobalClass.b_gHomingDone = false;

            if (GlobalClass.current_MCStatus != MachineStatus.Alarm)
            {
                GlobalClass.current_MCStatus = MachineStatus.Stop;
                RaiseMachineStatusChanged();
            }

            ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Bar_Light_On_Command);
            SeqGlobalClass.carrier_Convy1_Servo.Stop();
            SeqGlobalClass.carrier_Convy2_Servo.Stop();
           // SeqGlobalClass.yAxis_Top_Gantry_Servo.Stop();
            ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Carr_Conv_Rdy_To_Rece_Ety_Side);
            //  ConfigGlobalClass.ComObj.ServoOFF_All_Axis();

            if (bautoseq_running)
            {
                if (_cts != null)
                {
                    try
                    {
                        _cts?.Cancel();
                        _cts?.Dispose();
                        _cts = null;
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Stop", "", ex.Message.ToString(), "");
                    }
                }
                GlobalClass.PauseEvent.Dispose();  // Dispose the event
                GlobalClass.PauseEvent = new ManualResetEvent(true); // Or reset it for reuse

                bautoseq_running = false;
                Logger.WriteLogasTask(Logger.LogType.RunningLog, "Stop", "", "Auto Sequence Stopped", "");
            }
            if (bhomeseq_running)
            {
                GlobalClass.g_HomingStopped = true;
                bhomeseq_running = false;
                GlobalClass.PauseHomingEvent.Dispose();  // Dispose the event
                GlobalClass.PauseHomingEvent = new ManualResetEvent(true); // Or reset it for reuse
                Logger.WriteLogasTask(Logger.LogType.RunningLog, "Stop", "", "Homing Sequence Stopped", "");
            }
        }

        public static void Pause()
        {
            bautoseq_running = false;
            GlobalClass.current_MCStatus = GlobalClass.current_MCStatus == MachineStatus.Alarm ? MachineStatus.Alarm : MachineStatus.Pause;
            RaiseMachineStatusChanged();
            GlobalClass.PauseEvent.Reset(); // Pause all threads
            SeqGlobalClass.carrier_Convy1_Servo.Stop();
            SeqGlobalClass.carrier_Convy2_Servo.Stop();
            ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Carr_Conv_Rdy_To_Rece_Ety_Side);
            Logger.WriteLogasTask(Logger.LogType.RunningLog, "Pause", "", "Auto Sequence Paused", "");
        }

        public static void Resume()
        {
            GlobalClass.current_MCStatus = MachineStatus.Running;
            RaiseMachineStatusChanged();
            GlobalClass.PauseEvent.Set(); // Resume all threads
            Logger.WriteLogasTask(Logger.LogType.RunningLog, "Resume", "", "Auto Sequence Resumed", "");
        }

        public async static Task Homing()
        {
            bhomeseq_running = true;
            GlobalClass.current_MCStatus = MachineStatus.Homing;
            GlobalClass.g_HomingStopped = false;
            RaiseMachineStatusChanged();
            //**devchange:comment this and uncomment line below this after connecting to machine
            await Task.Delay(5000);
            GlobalClass.b_gHomingDone = false;
            ConfigGlobalClass.ComObj.ServoOn_All_Axis(true);
            SeqGlobalClass.Conveyor_2_Execution_In_Process = false;
            await HomingSequence.StartHomingSequence();
            if (GlobalClass.g_HomingStopped || !HomingSequence.bConveyorDone)
            {
                //MessageBox.Show("Homing Process Stopped", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show(
                    LocalizationProvider.GetString("HomingProcessStopped"),
                    LocalizationProvider.GetString("Info"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            bhomeseq_running = false;
            GlobalClass.b_gHomingDone = true;
            //MessageBox.Show("Homing Process Completed", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MessageBox.Show(
                LocalizationProvider.GetString("HomingProcessCompleted"),
                LocalizationProvider.GetString("Info"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            WorkingConveyor1.iWorkingConStep = 5;
            WorkingConveyor2.iWorkingConStep = 0;
            GlobalClass.current_MCStatus = MachineStatus.Idle;
            #region Running Log
            Logger.WriteLogasTask(Logger.LogType.Running, "Homing", "OverAll Homing", "Homing Process Completed", "");
            #endregion
        

            GlobalClass.PauseEvent.Dispose();  // Dispose the event
            GlobalClass.PauseEvent = new ManualResetEvent(true); // Or reset it for reuse
        }

        public static void Reset()
        {
            GlobalClass.g_bAlarm = false;
            AlarmHelper.ResetAllAlarms();
            SeqGlobalClass.ErrorClearLaser();

            if (GlobalClass.current_MCStatus == MachineStatus.Pause && !GlobalClass.isEStopPressed)
            {
                GlobalClass.current_MCStatus = MachineStatus.Pause;
                RaiseMachineStatusChanged();
            }
            if (GlobalClass.current_MCStatus == MachineStatus.Idle && !GlobalClass.isEStopPressed)
            {
                GlobalClass.current_MCStatus = MachineStatus.Idle;
                RaiseMachineStatusChanged();
            }
            if (GlobalClass.current_MCStatus == MachineStatus.Alarm && !GlobalClass.isEStopPressed)
            {
                GlobalClass.current_MCStatus = MachineStatus.Pause;
                RaiseMachineStatusChanged();
            }
            if (GlobalClass.current_MCStatus == MachineStatus.Stop || GlobalClass.isEStopPressed)
            {
                GlobalClass.isEStopPressed = false;
                GlobalClass.current_MCStatus = MachineStatus.Stop;
                RaiseMachineStatusChanged();
            }
            Logger.WriteLogasTask(Logger.LogType.RunningLog, "Reset", "", "Reset Pressed", "");
        }

        private static void RaiseMachineStatusChanged()
        {
            OnMachineStatusChanged?.Invoke();
        }

        private static void AlarmHelper_OnAlarmTriggered(object sender, AlarmTriggeredEventArgs e)
        {
            if (GlobalClass.current_MCStatus != MachineStatus.Alarm)
            {
                GlobalClass.current_MCStatus = MachineStatus.Alarm;
                RaiseMachineStatusChanged();
            }

            if (e.Ecode == ECode.X3_Emg_Pressed_Error)
            {
                Stop();
            }
            else
            {
                Pause();
            }





        }
    }
}
