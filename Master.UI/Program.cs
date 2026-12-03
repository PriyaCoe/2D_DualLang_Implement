using ExceptionLib;
using Master.AlarmHandler;
using Master.AutoSequences;
using Master.Configuration;
using Master.Sequences.Sequences;
using Master.UI.Localization;
using System;
using System.Threading;
using System.Windows.Forms;
namespace Master.UI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool isNewInstance; //cmd
           
            using (Mutex mutex = new Mutex(true, "MyUniqueAppMutexName1", out isNewInstance))
            {
                ErrorManage errorManage = new ErrorManage();
                
                if (isNewInstance)
                {                    
                    Application.EnableVisualStyles();

                    //ALARM ERROR HANDLER
                    CommonAlarmHandler.OnErrorRaised += AlarmHelper.HandleGlobalError;

                    //LOADING INITIAL CONFIGS
                    //**devchange: change machine details: \Data\Config.txt
                    ConfigGlobalClass.LoadMachineDetails();
                    AlarmHelper.LoadAlarmCode();

                    ConfigGlobalClass.DIDO.LoadConfig();
                    ConfigGlobalClass.DIDO.Card_Init();
                    ConfigGlobalClass.DIDO.AxisLoad();

                    //WorkingConveyor2.load_y_axis_para();

                    //**devchange: decide to connect all objects 
                    ObjectList.ConnectAllObj();
                    UIGlobalVariable.Update_Settings();
                    ConfigGlobalClass.DIDO.RecepieParamLoad(ConfigGlobalClass.Y_Axis_Param);
                   

                    ServoObjects.LoadServos();
                    StepperObjects.LoadSteppersFromXml();

                    SFCSMethod.LoadMachineValues();
                    SFCSMethod.LoadDelayValues();

                    //OnFlyScan.ConnectToScannerAsync("192.168.1.10", 23);

                    //Task.Run(ScheduleJobs.Schedule);    //schedule a file deletion job

                    Application.SetCompatibleTextRenderingDefault(false);

                    

                    Application.Run(new Login());
                }
                else
                {
                    //MessageBox.Show("Application is already running.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show(
                    LocalizationProvider.GetString("ApplicationAlreadyRunning"),
                    LocalizationProvider.GetString("Info"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }
        }

    }
}
