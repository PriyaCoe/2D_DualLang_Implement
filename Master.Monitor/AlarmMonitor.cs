using Master.AlarmHandler;
using Master.AutoSequences;
using Master.Configuration;
using Master.SequenceHandler;
using Master.SharedUtilities;
using Program;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Master.Monitor
{

    public class AlarmMonitor : MonitorBase
    {
        private
            void Trigger(ECode code, string axisName)
        {
            AlarmHelper.TriggerAlarmAsync(code, true, 0, axisName);
        }
        protected override Task ExecuteStep()
        {
            if (!GlobalClass.g_CardInitSucc)
                return Task.CompletedTask;
            //**devchange: Rewrite MotorObj in ObjectList code for machine specific servo/stepper; need not write here
            foreach (var currentAxis in ServoObjects.ServoMotorObj.Values)
            {
                if (currentAxis.ToGetStatus() != "ERROR")
                {
                    if (GlobalClass.current_MCStatus != MachineStatus.Homing)
                    {
                        if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                        {
                            Trigger(ECode.Y_axis_Negative_Limit_Error, currentAxis.motor_Params.name);
                            break;
                        }
                        if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                        {
                            Trigger(ECode.Y_axis_Positive_Limit_Error, currentAxis.motor_Params.name);
                            break;
                        }
                    }
                    if (currentAxis.ToGetStatus().Contains("ERROR_STOP"))
                    {
                        Trigger(ECode.DriveError_Error, currentAxis.motor_Params.name);
                    }
                    if (!currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) && currentAxis.ToGetStatus().Contains("READY"))
                    {
                        Trigger(ECode.Disable_Error, currentAxis.motor_Params.name);
                    }
                }
            }

            if(GlobalClass.g_bAlarm)
            {
                SeqGlobalClass.carrier_Convy1_Servo.Stop();
                SeqGlobalClass.carrier_Convy2_Servo.Stop();
                SeqGlobalClass.yAxis_Top_Gantry_Servo.Stop();
            }

            foreach (var item in StepperObjects.StepperMotorObj.Values.Where(x => x.AxisEnabled == true))
            {
                var currentAxis = (Advantech_PCIE)item.StepperInstance;

                if (currentAxis.ToGetStatus() != "ERROR")
                {
                    if (GlobalClass.current_MCStatus != MachineStatus.Homing)
                    {
                        if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                        {
                            Trigger(ECode.Y_axis_Negative_Limit_Error, currentAxis.motor_Params.name);
                            break;
                        }
                        if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                        {
                            Trigger(ECode.Y_axis_Positive_Limit_Error, currentAxis.motor_Params.name);
                            break;
                        }
                    }
                }
               
                if (currentAxis.ToGetStatus().Contains("ERROR_STOP"))
                {
                    Trigger(ECode.DriveError_Error, currentAxis.motor_Params.name);
                    //Trigger(ECode.Disable_Error, currentAxis.motor_Params.name);

                }
                if (currentAxis.ToGetStatus().Contains("ERROR_STOP"))
                {
                    Trigger(ECode.Disable_Error, currentAxis.motor_Params.name);
                    //Trigger(ECode.Disable_Error, currentAxis.motor_Params.name);

                }

                //if (!currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.SVON) && currentAxis.ToGetStatus().Contains("READY"))
                //{
                //    Trigger(ECode.Disable_Error, currentAxis.motor_Params.name);
                //    //AlarmHelper.TriggerAlarmAsync(ECode.Disable_Error, true, 0, currentAxis.motor_Params.name);
                //}


            }


            return Task.CompletedTask;
        }

    }
}
