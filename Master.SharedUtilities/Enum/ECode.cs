using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.SharedUtilities
{
    /// <summary>
    /// Enum Variable for the machine ErrorCode
    /// </summary>
    public enum  ECode
    {
        Start = -1,
        Invalid_ECode,
        PosLimit_Error,
        NegLimit_Error,
        Disable_Error,
        Y_axis_Top_Gantry_Servo_Y_axis_MoveTimeout_Error,
        DriveError_Error,
        X3_Emg_Pressed_Error,
        SafetyDoor_open_Error,
        Homing_TimeOut_Error,
        Motion_Time_out_Error,
        Motion_Card_not_open,
        Lifter_LH_Positive_Limit_Reached,
        Lifter_LH_Homing_Timeout,
        Lifter_LH_Error,
        Lifter_LH_Negative_Limit_Reached,
        X14_Lifter_LH_Home_Error,
        X15_Lifter_LH_Work1_Stopper_Error,
        X16_Lifter_LH_Work2_Lifter_Error,
        Lifter_RH_Positive_Limit_Reached,
        Lifter_RH_Homing_Timeout,
        Lifter_RH_Error,
        Lifter_RH_Negative_Limit_Reached,
        X11_Lifter_RH_Home_Error,
        X12_Lifter_RH_Work1_Stopper_Error,
        X13_Lifter_RH_Work2_Lifter_Error,
        X8_Carrier_Conveyor_1_Entry_Presence_Error,
        X10_Carrier_Conveyor_1_Inplace_Sensor_Errorror,
        Carrier_Conveyor_1_Error,
        Carrier_Conveyor_1_Lifter_Error,
        X23_Carrier_Conveyor_2_Entry_Presence_Error,
        X25_Carrier_Conveyor_2_Inplace_Sensor_Error,
        Carrier_Conveyor_2_Error,
        Grade_Verfy_Position_1_Error,
        Grade_Verifier_Stopper_Error,
        X29_Grade_Verifier_Stopper_Up_Error,
        X28_Grade_Verifier_Stopper_Down_Error,
        Grade_Verfy_Position_2_Error,
        Grade_Verfy_Position_3_Error,
        Grade_Verfy_Position_4_Error,
        Y_axis_Positive_Limit_Error,
        Y_axis_Negative_Limit_Error,
        Y_axis_Gantry_Error,
        Y_axis_Gantry_Home_Error,
        PMR,
        Fly_Scanner_Data_Error,
        Laser_Marker_Program_No_Error,
        SFCS_Recived_SN_Failed,
        X9_Conv1_Stoper_Carr_Butt_Pres_Fb_Error,
        X24_Conv2_Stoper_Carr_Butt_Pres_Fb_Error,
        X5_LMM_Front_Door_Switch_Open_Fb_Error,
        X6_LMM_Back_Door_Switch_Open_Fb_Error,
        X21_Gvs_Front_Dor_Switch_Opn_Fb_Error,
        X22_Gvs_Back_Dor_Swth_Opn_Fb_Error,
        Server_Error,

        TotalAlarm,
    }
}
