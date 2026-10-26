using Advantech.Motion;
using ExceptionLib;
using Master.AlarmHandler;
using Master.Configuration;
using Master.SharedUtilities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Master.AutoSequences
{
    public class HomingSequence
    {
        public static int _step { get; set; }
        private static double stepperLH_HomePosition = 0.44;
        private static double stepperRH_HomePosition = 0.34;
        private static double gradeDownPosition = 0;
        public  static bool bConveyorDone = false;

        public static async Task StartHomingSequence()
        {
            _step = 10;
            try
            {
                bConveyorDone = false;
                //bool isNotDone = false;
                while (!GlobalClass.g_HomingStopped && !GlobalClass.b_gHomingDone && !bConveyorDone && !GlobalClass.g_bAlarm)
                {
                    if (!GlobalClass.g_HomingStopped && !GlobalClass.b_gHomingDone && !bConveyorDone)
                    {
                        GlobalClass.PauseHomingEvent.WaitOne();

                        switch (_step)
                        {
                            #region Step 1
                            case 10:
                                {

                                   await Task.Run(() => !SeqGlobalClass.yAxis_Top_Gantry_Servo.Homing(HomeDir.NegDir));
                                    //SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();
                                    if (!SeqGlobalClass.yAxis_Top_Gantry_Servo.CheckHome())
                                    {
                                        var yAxisMove = Task.Run(() => ServoObjects.ServoMotorObj[Servos.Y_Axis_Top_Gantry_Servo].Set_Home_Vel(
                                              ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Y_Axis_Top_Gantry_Servo].HomingSpeed,
                                              ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Y_Axis_Top_Gantry_Servo].Acc,
                                              ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Y_Axis_Top_Gantry_Servo].DeAcc));

                                        bool[] homing = await Task.WhenAll(
                                            SeqGlobalClass.LifterHomingLH(),
                                            SeqGlobalClass.LifterHomingRH(),
                                            yAxisMove,
                                            SeqGlobalClass.GradeStopperDownAsync());

                                        if (homing[0] == true && homing[1] == true && homing[2] == true)// && homing[3] == true)
                                        {
                                            await Task.Delay(1000);
                                            SeqGlobalClass.stopper_Lifter_LH_Stepper.SetZeroPos();
                                            SeqGlobalClass.stopper_Lifter_RH_Stepper.SetZeroPos();
                                            SeqGlobalClass.grade_Stopper_Stepper.SetZeroPos();

                                            Logger.WriteLog(Logger.LogType.Running, "Homing Sequence", _step.ToString(), "Homing process Completed", "");
                                            _step = 20;
                                        }

                                    }
                                    else
                                    {
                                        bool[] homing = await Task.WhenAll(
                                               SeqGlobalClass.LifterHomingLH(),
                                               SeqGlobalClass.LifterHomingRH(),
                                               SeqGlobalClass.GradeStopperDownAsync());

                                        if (homing[0] == true && homing[1] == true && homing[2] == true)
                                        {
                                            await Task.Delay(1000);
                                            SeqGlobalClass.stopper_Lifter_LH_Stepper.SetZeroPos();
                                            SeqGlobalClass.stopper_Lifter_RH_Stepper.SetZeroPos();
                                            SeqGlobalClass.grade_Stopper_Stepper.SetZeroPos();

                                            Logger.WriteLog(Logger.LogType.Running, "Homing Sequence", _step.ToString(), "Homing process Completed", "");
                                            _step = 20;
                                        }

                                    }

                                }
                                break;
                            #endregion

                            #region Step 2
                            case 20:
                                {

                                    SeqGlobalClass.carrier_Convy2_Servo.Jog(0,
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Carrier_Convy2_Servo].HomingSpeed,
                                              ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Carrier_Convy2_Servo].Acc,
                                              ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Carrier_Convy2_Servo].DeAcc);
                                    Thread.Sleep(5000);


                                    if (!ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Inplace_Pres_Fb] &&
                                        !ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb] &&
                                        !ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Ety_Pres_Fb])
                                    {

                                        SeqGlobalClass.carrier_Convy1_Servo.Jog(0,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Carrier_Convy1_Servo].HomingSpeed,
                                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Carrier_Convy1_Servo].Acc,
                                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Carrier_Convy1_Servo].DeAcc);

                                        Thread.Sleep(5000);
                                    }
                                    else
                                    {
                                        _step = 20;
                                        break;
                                    }

                                    if (!ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Ety_Pres_Fb] &&
                                        !ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Exit_Pres_Fb] &&
                                        !ConfigGlobalClass.DI[(int)EInput.Conv_Carr_Inplace_Pres_Fb] &&
                                        !ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Inplace_Pres_Fb] &&
                                        !ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Exit_Pres_Fb] &&
                                        !ConfigGlobalClass.DI[(int)EInput.Gvs_Carr_Ety_Pres_Fb])
                                    {

                                        SeqGlobalClass.carrier_Convy1_Servo.StopJog();
                                        SeqGlobalClass.carrier_Convy1_Servo.Stop();
                                        SeqGlobalClass.carrier_Convy2_Servo.StopJog();
                                        SeqGlobalClass.carrier_Convy2_Servo.Stop();
                                    }
                                    else
                                    {
                                        _step = 20;
                                        break;
                                    }


                                    SeqGlobalClass.carrier_Convy1_Servo.Set_Zero_Pos();
                                    await Task.Delay(700);
                                    SeqGlobalClass.carrier_Convy2_Servo.Set_Zero_Pos();

                                    var p = ConfigGlobalClass.g_dicRecepieConfig[EAxis.Y_Axis_Top_Gantry_Servo]["Home"]; //Position1
                                    if (SeqGlobalClass.yAxis_Top_Gantry_Servo.Move_Abs(p.Position, p.ManualSpeed, p.Acc, p.DeAcc, 5000))
                                    {
                                        Logger.WriteLog(Logger.LogType.Running, "Homing Sequence", _step.ToString(), "All the Conveyor Stop Completed.", "");
                                        bConveyorDone = true;

                                        GlobalClass.b_gHomingDone = true;

                                    }
                                }
                                break;
                            #endregion
                            default:
                                // No Action
                                break;
                        }

                    }
                    else
                    {

                    }
                }
                
            }
             

            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "HomingSequence", "TimerMethod", "Exception Error", ex.ToString());
            }
        }
    }
}
