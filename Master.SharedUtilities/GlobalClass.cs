using ExceptionLib;
using Master.Repository;
using Program;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Master.SharedUtilities
{
    public static class GlobalClass
    {
        #region SequenceHandler Variables
        public static ManualResetEvent PauseEvent = new ManualResetEvent(true); // start unpaused
        public static ManualResetEvent PauseHomingEvent = new ManualResetEvent(true); // start unpaused
        #endregion

        //MACHINE STATE

        public static bool b_gHomingDone = false;
        public static bool g_HomingStopped = false;
        public static bool b_IsAppIdle = false;
        public static bool g_bAlarm = false;

        public static bool g_CardInitSucc = false;

        public static MachineStatus current_MCStatus = MachineStatus.Idle;
        public static OperationMode g_bMachineMode = OperationMode.Production;

        #region BYPASS VARIABLES
        public static bool Safety_door_Bypass = true;
        public static bool Scanner_Bypass = false;
        public static bool Buzzer_Bypass = false;
        public static bool SFC_PDCA_Bypass = false;

        public static bool isEStopPressed = false;
        #endregion

        public static List<ErrorManage> g_lstAlarmInfo = new List<ErrorManage>();

         public static string CurrentShift = String.Empty;
       // public static Shift CurrentShift;
       // public static Master.Repository.Shift CurrentShift;
        public static DateTime ProductionDate;

        public static string g_sAppPath = Application.StartupPath;

        public static string AckTime = string.Empty;
        public static string Ack_errcode = string.Empty;

        public static Advantech_PCIE.Motor_Properties axisErrorCodes = new Advantech_PCIE.Motor_Properties
        {
            Positive_limit_error = (int)ECode.Y_axis_Positive_Limit_Error,
            Negative_limit_error = (int)ECode.Y_axis_Negative_Limit_Error,
            Disable_error = (int)ECode.Disable_Error,
            TimeOut_error = (int)ECode.Y_axis_Top_Gantry_Servo_Y_axis_MoveTimeout_Error,
            Driver_error = (int)ECode.DriveError_Error,
        };

        public static MachineHealth Health = new MachineHealth();

        public static IDataAccess DataAccess;

        public static string Axis_Parameter_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Axis_Parameters.xml");
    }
}
