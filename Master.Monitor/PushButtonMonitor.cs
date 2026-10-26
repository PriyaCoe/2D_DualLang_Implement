using ExceptionLib;
using Master.Configuration;
using Master.SequenceHandler;
using Master.SharedUtilities;
using System.Threading.Tasks;

namespace Master.Monitor
{
    public class PushButtonMonitor : MonitorBase
    {
        private static ErrorManage er1 = new ErrorManage();
        private static bool resetExecuting = false;


        protected override async Task ExecuteStep()
        {
            ConfigGlobalClass.DI = ConfigGlobalClass.ComObj.DI_RefreshValue(ConfigGlobalClass.DI.Length, ConfigGlobalClass.InputPortCfg);

            HandleStartButton();
            HandleResetButton();
            HandleStopButton();
            HandleDoorOpenBtn();
            HandleMachineLamp();

        }

        private void HandleDoorOpenBtn()
        {
            if (ConfigGlobalClass.DI[(int)EInput.Open_Door_Pb_Fb])  
            {
                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Door_Open_Command);
                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Door_Open_Lmp_On);
                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Frs_Cyc_Rst_Lmp_On);
            }
            
        }


        private void HandleStartButton()
        {
            if (ConfigGlobalClass.DI[(int)EInput.Front_Cyc_Start_Fb])  //**devchange: Start Pushbutton enum
            {               
                GlobalAutoSequenceExecutor.Start();
            }
        }

        private void HandleResetButton()
        {
            if (ConfigGlobalClass.DI[(int)EInput.Front_Cyc_Reset_Fb]) //**devchange: Reset Pushbutton enum
            {
                if (resetExecuting)
                {
                    return;
                }
                resetExecuting = true;
                GlobalAutoSequenceExecutor.Reset();
                ConfigGlobalClass.ComObj.ResetAxisError_All_Axis();
                ConfigGlobalClass.ComObj.ServoOn_All_Axis(true);
                ConfigGlobalClass.ComObj.ResetAxisError_All_Axis();

                resetExecuting = false;

                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Door_Open_Command);
                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Door_Open_Lmp_On);

               // await GlobalAutoSequenceExecutor.Homing();
            }
        }

        private void HandleStopButton()
        {
            if (!ConfigGlobalClass.DI[(int)EInput.Front_Cyc_Stop_Fb])  //**devchange: Stop Pushbutton enum
            {
                if (GlobalClass.current_MCStatus != MachineStatus.Pause &&
                    GlobalClass.current_MCStatus == MachineStatus.Running)
                {
                    GlobalAutoSequenceExecutor.Pause();                

                }
                else
                {
                   // Logger.WriteLogasTask(Logger.LogType.RunningLog, "Pause", "", "Auto Sequence already Paused", "");
                }
            }
        }

        private void HandleMachineLamp()
        {
            if (ConfigGlobalClass.DI[(int)EInput.Machine_Lamp_ON])
            {
                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.LMM_Machine_Lamp_ON);
                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.GVS_Machine_Lamp_ON);
                //ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Bar_Light_On_Command);
            }
            else if (!ConfigGlobalClass.DI[(int)EInput.Machine_Lamp_ON])
            {
                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.LMM_Machine_Lamp_ON);
                ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.GVS_Machine_Lamp_ON);
                //ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Bar_Light_On_Command);
            }
        }
    }
}
