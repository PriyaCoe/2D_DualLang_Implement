using ExceptionLib;
using HelperClassLib;
using Master.Configuration.Model;
using Master.SharedUtilities;
using Program;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using Master.UI.Localization;

namespace Master.Configuration
{
    public static class ConfigGlobalClass
    {
        public static DIDO DIDO = new DIDO();

        public static Advantech_PCIE ComObj = new Advantech_PCIE(0, "ComObj");

        public static int InputPortCfg = 0;
        public static int OutputPortCfg = 0;

        public static List<IOParam> lstInputConfig = new List<IOParam>();
        public static List<IOParam> lstOutputConfig = new List<IOParam>();
        public static List<IOParam> lstAnalogIntputConfig = new List<IOParam>();

        public static List<AxisParam> g_lstAxisConfig = new List<AxisParam>();

        public static Dictionary<EAxis, Dictionary<string, RecepieParam>> g_dicRecepieConfig = new Dictionary<EAxis, Dictionary<string, RecepieParam>>();
        public static readonly string Y_Axis_Param = GlobalClass.g_sAppPath + @"\Data\YAxisGantryParamReceipe_Param.csv";

        public static List<RobotInputs> lst_RobotInput = new List<RobotInputs>();
        public static List<RobotOutputs> lst_RobotOutput = new List<RobotOutputs>();

        // Here Array Count  need to pass based on the Input Count for Both DI and DO
        public static bool[] DI;
        public static bool[] DO;
        public static double[] AI;

        public static string currentLoginMode = "";
        public static string currentUserName = "";
        public static string currentPassword = "";

        //**devchange: Use g_DOChanNum and g_DIChanNum to calculate OutputPortCfg and InputPortCfg:
        public static uint g_DOChanNum = 0;
        public static uint g_DIChanNum = 0;

        public static SqlHelper sqlHelperConn;
        public static string SQL_ConnStr;

        public static XmlDocument g_xmlDoc = new XmlDocument();

        public static string g_MachineName;

        public static string g_sAppPath = Application.StartupPath;
        public static string[] Analog_Input_Names;
        public static string Teach_filepath = Environment.CurrentDirectory + @"\Data\";
        public static string Axis_Parameter_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Axis_Parameters.xml");

        public static readonly string AlarmFileExtension = "csv";
        public static string xmlAlarmNode = "//Alarm//AlarmDetails";


        public static readonly string ConfigFileName = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "SFCSConfig.txt");
        public static Dictionary<string, string> ConfigValues = new Dictionary<string, string>();
        public static string ip;
        public static string stageCode;
        public static string lineNo;
        public static string hostName;
        public static string sfcStation;
        public static string sfcBaseUrl;
        public static string machinesettingsPath = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "MachineSettings.xml");
        public static string delaysettingsPath = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "DelaySettings.xml");


        public static int stopLH = 0;
        public static int stopRH = 0;
        public static int liftLH = 0;
        public static int liftRH = 0;
        public static int homeLH = 0;
        public static int homeRH = 0;
        public static int gradeUP = 0;
        public static int gradeDwn = 0;
        public static int Fume_Barlight = 0; //Added 2307

        #region MACHINE HOME SCREEN COUNT VARIABLES

        internal static double dGlobal_Cycle_time = 0;
        public static double dGlobal_Pass_count = 0;
        public static double dGlobal_Reject_count = 0;
        public static double dGlobal_Total_count = 0;
        public static double dGlobal_Yield_Count = 0;
        public static double dGlobal_Pass_count_dummy = 0;
        #endregion

        public static bool LoadAlarmCode()
        {
            try
            {
                GlobalClass.g_lstAlarmInfo.Clear();
                #region  Import alarm file contents
                List<ErrorManage> AlarmInfoTempList = new List<ErrorManage>();
                XmlDocument xmlConfig = new XmlDocument();
                XmlElement xmlElement;
                XmlNodeList xmlNodes;
                if (AlarmFileExtension == "csv")
                {
                    List<String[]> ls = new List<String[]>();
                    StreamReader fileReader = new StreamReader(Application.StartupPath + @"\Data\AlarmInfo.csv", Encoding.Default);
                    string strLine = "";
                    while (strLine != null)
                    {
                        strLine = fileReader.ReadLine();
                        if (strLine != null && strLine.Length > 0)
                        {
                            ls.Add(strLine.Split(','));
                        }
                    }

                    fileReader.Close();
                    for (int i = 1; i < ls.Count; i++)
                    {
                        //if (ls[i].Length >= 5)
                        //{
                        //    ErrorManage TempInfo = new ErrorManage();
                        //    TempInfo.AlarmCode = ls[i][1];
                        //    TempInfo.AlarmGroup = ls[i][2];
                        //    TempInfo.AlarmMessage = ls[i][3];
                        //    TempInfo.AlarmContent = ls[i][4];
                        //    AlarmInfoTempList.Add(TempInfo);
                        //}
                        ErrorManage TempInfo = new ErrorManage();
                        TempInfo.AlarmCode = ls[i][0];
                        //TempInfo.AlarmGroup = ls[i][2];
                        TempInfo.AlarmMessage = ls[i][2];
                        TempInfo.AlarmContent = ls[i][1];
                        AlarmInfoTempList.Add(TempInfo);

                    }
                }
                else
                {
                    if (File.Exists(Environment.CurrentDirectory + @"\Data\Config.xml"))
                    {
                        xmlConfig.Load(Environment.CurrentDirectory + @"\Data\Config.xml");

                        if (xmlConfig != null)
                        {
                            xmlElement = xmlConfig.DocumentElement;
                            xmlNodes = xmlElement.SelectNodes(xmlAlarmNode);
                            if (xmlNodes != null)
                            {
                                foreach (XmlNode node in xmlNodes)
                                {
                                    if (node.Attributes != null)
                                    {
                                        ErrorManage tempInfo = new ErrorManage();
                                        tempInfo.AlarmCode = node.Attributes["AlarmCode"].Value;
                                        tempInfo.AlarmGroup = node.Attributes["AlarmGroup"].Value;
                                        tempInfo.AlarmMessage = node.Attributes["AlarmMessage"].Value;
                                        tempInfo.AlarmContent = node.Attributes["AlarmComment"].Value;
                                        AlarmInfoTempList.Add(tempInfo);
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region Reorder by project enumeration definition

                if (AlarmInfoTempList.Count < ((int)ECode.TotalAlarm))
                {
                    //MessageBox.Show("AlarmInfo The number of file alarm message definitions is insufficient.", "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    MessageBox.Show(
                         LocalizationProvider.GetString("AlarmDefinitionInsufficient"),
                         LocalizationProvider.GetString("Hint"),
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Information,
                         MessageBoxDefaultButton.Button1,
                         MessageBoxOptions.ServiceNotification);

                    return false;
                }
                else
                {
                    bool bFind = false;
                    string sLackMsg = "";

                    for (int i = 0; i < ((int)ECode.TotalAlarm); i++)
                    {
                        bFind = false;
                        for (int j = 0; j < AlarmInfoTempList.Count; j++)
                        {
                            if (AlarmInfoTempList[j].AlarmMessage.Trim() == (ECode.Start + i + 1).ToString())
                            {
                                GlobalClass.g_lstAlarmInfo.Add(AlarmInfoTempList[j]);
                                bFind = true;
                                break;
                            }
                        }

                        if (!bFind)
                        {
                            sLackMsg += (ECode.Start + i + 1).ToString() + "\n";
                        }

                    }
                    //foreach (var alarm in g_lstAlarmInfo)
                    //{
                    //    // initialize the Alarm show popup funcion    
                    //    alarm.AlarmShowPopUp += ErrorManage_AlarmShowPopUp;

                    //}
                    if (GlobalClass.g_lstAlarmInfo.Count < ((int)ECode.TotalAlarm))
                    {
                        //MessageBox.Show("AlarmInfoThe number of valid definitions of file alarm information is insufficient and missing：\n" + sLackMsg, "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        MessageBox.Show(
                            LocalizationProvider.GetString("AlarmDefinitionMissing") + "\n" + sLackMsg,
                            LocalizationProvider.GetString("Hint"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1,
                            MessageBoxOptions.ServiceNotification);
                        return false;
                    }
                }
                #endregion

            }
            catch (Exception e)
            {
                //MessageBox.Show("LoadAlarmCode()\r\nReport an error:" + e.Message + "\n\r\nPlease reopen the software", "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                MessageBox.Show(
                     LocalizationProvider.GetString("LoadAlarmCodeError") + "\n" + e.Message,
                     LocalizationProvider.GetString("Hint"),
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information,
                     MessageBoxDefaultButton.Button1,
                     MessageBoxOptions.ServiceNotification);
                return false;
            }
            finally
            {

            }
            return true;
        }

        public static void LoadMachineDetails()
        {
            try
            {
                g_xmlDoc.Load(g_sAppPath + @"\Data\Config.txt");
                SQL_ConnStr = g_xmlDoc.DocumentElement.ChildNodes[8].InnerText;
                g_MachineName = g_xmlDoc.DocumentElement.ChildNodes[5].InnerText;
                if (!string.IsNullOrEmpty(SQL_ConnStr))
                {
                    sqlHelperConn = new SqlHelper(SQL_ConnStr);
                    SqlUtility.Initialize(SQL_ConnStr);
                }
                InputPortCfg = Convert.ToInt32(g_xmlDoc.DocumentElement.ChildNodes[6].InnerText);
                OutputPortCfg = Convert.ToInt32(g_xmlDoc.DocumentElement.ChildNodes[7].InnerText);

                if (InputPortCfg == 0 || OutputPortCfg == 0)
                {
                    //MessageBox.Show("Input or Output Port not Configured!!!");
                    MessageBox.Show(
                         LocalizationProvider.GetString("InputOutputPortNotConfigured"));
                }
                //GlobalVariable.LoadAxes();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
                //MessageBox.Show("Error: GlobalVariable_LoadMachineDetails()");
                MessageBox.Show(
                     LocalizationProvider.GetString("GlobalVariableLoadMachineDetailsError"));
            }
        }


    }
}
