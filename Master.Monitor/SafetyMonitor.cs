using ExceptionLib;
using Master.AlarmHandler;
using Master.Configuration;
using Master.SequenceHandler;
using Master.SharedUtilities;
using Program;
using System.Threading.Tasks;

namespace Master.Monitor
{
    public class SafetyMonitor : MonitorBase
    {
        protected override async Task ExecuteStep()
        {
            if (!GlobalClass.g_CardInitSucc)
                return;
            if (ConfigGlobalClass.DI[(int)EInput.Front_E_Stop_Fb]) //emergency button fb
            {
                GlobalClass.b_gHomingDone = false;
                AlarmHelper.TriggerAlarmAsync(ECode.X3_Emg_Pressed_Error, true, 0);
                GlobalAutoSequenceExecutor.Stop();
                GlobalClass.isEStopPressed = true;

            }
            if(ConfigGlobalClass.DI[(int)EInput.Front_E_Stop_Fb] && GlobalClass.b_gHomingDone)
            {
                GlobalClass.b_gHomingDone = false;
                AlarmHelper.TriggerAlarmAsync(ECode.X3_Emg_Pressed_Error, true, 0);
                GlobalAutoSequenceExecutor.Stop();
                GlobalClass.isEStopPressed = true;
            }
            //else if (!GlobalClass.Safety_door_Bypass || !ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_GVS]||
            //    !ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_LLM])
            else if (ConfigGlobalClass.DI[(int)EInput.Open_Door_Pb_Fb] || !ConfigGlobalClass.DI[(int)EInput.Gvs_Front_Dor_Switch_Opn_Fb] || !ConfigGlobalClass.DI[(int)EInput.Gvs_Back_Dor_Swth_Opn_Fb])
            {
                if (ConfigGlobalClass.DI[(int)EInput.Open_Door_Pb_Fb] || !ConfigGlobalClass.DI[(int)EInput.Gvs_Front_Dor_Switch_Opn_Fb] || !ConfigGlobalClass.DI[(int)EInput.Gvs_Back_Dor_Swth_Opn_Fb]) //Door switch safety fnt1
                {
                  
                    AlarmHelper.TriggerAlarmAsync(ECode.SafetyDoor_open_Error, true, 0);
                    AlarmHelper.TriggerAlarmAsync(ECode.X5_LMM_Front_Door_Switch_Open_Fb_Error, true, 0);
                    AlarmHelper.TriggerAlarmAsync(ECode.X6_LMM_Back_Door_Switch_Open_Fb_Error, true, 0);
                    AlarmHelper.TriggerAlarmAsync(ECode.X21_Gvs_Front_Dor_Switch_Opn_Fb_Error, true, 0);
                    AlarmHelper.TriggerAlarmAsync(ECode.X22_Gvs_Back_Dor_Swth_Opn_Fb_Error, true, 0);
                }

                //if (!ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_LLM])
                //{
                    if (ConfigGlobalClass.DI[(int)EInput.Front_Door_Switch_Open_Fb]) //Door switch safety fnt1
                    {
                        GlobalAutoSequenceExecutor.Stop();
                        AlarmHelper.TriggerAlarmAsync(ECode.X5_LMM_Front_Door_Switch_Open_Fb_Error, true, 0);
                    }
                    if (ConfigGlobalClass.DI[(int)EInput.Back_Door_Switch_Open_Fb]) //Door switch safety fnt2
                    {
                        GlobalAutoSequenceExecutor.Stop();
                        AlarmHelper.TriggerAlarmAsync(ECode.X6_LMM_Back_Door_Switch_Open_Fb_Error, true, 0);
                    }
                //}
                //if (!ConfigGlobalClass.DO[(int)EOutput.Safety_Bypas_Sig_GVS])
                //{
                    //if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Front_Dor_Switch_Opn_Fb]) // Gvs Front DoorSwitch
                    //{
                    //    AlarmHelper.TriggerAlarmAsync(ECode.X21_Gvs_Front_Dor_Switch_Opn_Fb_Error, true, 0);
                    //    ConfigGlobalClass.DO[(int)EOutput.Tower_Lamp_Buzzer] = true;
                    //}

                    //if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Back_Dor_Swth_Opn_Fb]) // Gvs Front DoorSwitch
                    //{
                    //    AlarmHelper.TriggerAlarmAsync(ECode.X22_Gvs_Back_Dor_Swth_Opn_Fb_Error, true, 0);
                    //    ConfigGlobalClass.DO[(int)EOutput.Tower_Lamp_Buzzer] = true;
                    //}
                //}
            }

            //if (GlobalClass.Safety_door_Bypass == true)
            //{
            //    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Safety_Bypas_Sig_LLM);
            //    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Safety_Bypas_Sig_GVS); //FALSE
            //}

            //else
            //{
            //    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Safety_Bypas_Sig_LLM);
            //    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Safety_Bypas_Sig_GVS); //TRUE
            //}

            //if (ToGetStatus().Contains("ERROR_STOP"))
            //{
            //    CommonAlarmHandler.HandleError(this.motor_Params.Driver_error, this.motor_Params.name);
            //    return false;
            //}
            //foreach (var currentAxis in ServoObjects.ServoMotorObj.Values)
            //{
            //    if(currentAxis.ToGetStatus().Contains("ERROR_STOP"))
            //    {
            //        AlarmHelper.TriggerAlarmAsync(ECode.DriveError_Error, true, 0);


            //    }
            //}

           
        }

    }
}
