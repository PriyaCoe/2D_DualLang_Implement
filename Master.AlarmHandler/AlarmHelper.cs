
using ExceptionLib;
using HelperClassLib;
using Master.SharedUtilities;
using Master.UI.Library;
using Master.UI.Localization;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using Application = System.Windows.Forms.Application;

namespace Master.AlarmHandler
{
    public static class AlarmHelper
    {
        public static event EventHandler<AlarmTriggeredEventArgs> OnAlarmTriggered;

        public static readonly string AlarmFileExtension = "csv";
        public static string xmlAlarmNode = "//Alarm//AlarmDetails";

        public static bool LoadAlarmCode()
        {
            try
            {
                GlobalClass.g_lstAlarmInfo.Clear();
               
                #region  Import alarm file contents
                List<ErrorManage> AlarmInfoTempList = new List<ErrorManage>();
              
                if (AlarmFileExtension == "csv")
                {

                    //Dual Lang
                    string filePath = Path.Combine(Application.StartupPath, @"Data\AlarmInfo.csv");

                    if (!File.Exists(filePath))
                    {
                        //MessageBox.Show($"Alarm file not found:\n{filePath}");
                        MessageBox.Show(LocalizationProvider.GetString("AlarmFileNotFound") + "\n" + filePath);

                        return false;
                    }

                    List<string[]> ls = new List<string[]>();

                    using (StreamReader fileReader = new StreamReader(filePath, Encoding.UTF8))
                    {
                        string strLine;

                        while ((strLine = fileReader.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(strLine))
                            {
                                ls.Add(strLine.Split(','));
                            }
                        }
                    }
                    
                    //Dual Lang
                    // Skip Header Row
                    for (int i = 1; i < ls.Count; i++)
                    {
                        try
                        {
                            // Skip empty rows
                            if (ls[i].Length < 8)
                                continue;

                            ErrorManage TempInfo = new ErrorManage();

                            // ============================================
                            // Correct CSV Mapping
                            // ============================================

                            TempInfo.AlarmCode = ls[i][1].Trim();          // AlarmCode
                            TempInfo.AlarmGroup = ls[i][0].Trim();         // ErrorDescription (you can treat as group)

                            // Keep this as unique enum identifier
                            TempInfo.AlarmMessage = ls[i][7].Trim();       // AlarmEnum

                            //  Default English (always used)
                            TempInfo.AlarmContent = ls[i][2].Trim();       // English

                            // Multilanguage storage (for dropdown usage later)
                            TempInfo.SN =
                                ls[i][3].Trim() + ";" +   // Chinese
                                ls[i][4].Trim() + ";" +   // Japanese
                                ls[i][5].Trim() + ";" +   // German
                                "" + ";" +                // Repair action (not present now)
                                ls[i][6].Trim();          // Local Alarm Code

                            AlarmInfoTempList.Add(TempInfo);

                           
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteLog(Logger.LogType.Error,"AlarmHelper","LoadAlarmCode",$"CSV Row Error Row={i + 1}",ex.ToString());
                        }
                    }
                }
             
                #endregion

                //Dual Lang
                // ============================================
                // Validation
                // ============================================

                if (AlarmInfoTempList.Count < ((int)ECode.TotalAlarm))
                {
                    //MessageBox.Show(
                    //    $"Alarm definitions insufficient.\n\n" +
                    //    $"Loaded : {AlarmInfoTempList.Count}\n" +
                    //    $"Expected : {(int)ECode.TotalAlarm}",
                    //    "Hint",
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Information);
                    MessageBox.Show(
                        LocalizationProvider.GetString("AlarmDefinitionsInsufficient") + "\n\n" +
                        LocalizationProvider.GetString("Loaded") + " : " + AlarmInfoTempList.Count + "\n" +
                        LocalizationProvider.GetString("Expected") + " : " + ((int)ECode.TotalAlarm),
                        LocalizationProvider.GetString("Hint"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return false;
                }
                // ============================================
                // Reorder by Enum
                // ============================================
                bool bFind = false;
                    string sLackMsg = "";

                    for (int i = 0; i < ((int)ECode.TotalAlarm); i++)
                    {
                        bFind = false;
                    string targetEnum = (ECode.Start + i + 1).ToString();

                    for (int j = 0; j < AlarmInfoTempList.Count; j++)
                        {
                        //if (AlarmInfoTempList[j].AlarmMessage.Trim() == (ECode.Start + i + 1).ToString())
                        if (AlarmInfoTempList[j].AlarmMessage.Trim() == targetEnum)

                        {
                            GlobalClass.g_lstAlarmInfo.Add(AlarmInfoTempList[j]);
                                bFind = true;
                                break;
                            }
                        }

                        if (!bFind)
                        {
                        //  sLackMsg += (ECode.Start + i + 1).ToString() + "\n";
                        sLackMsg += targetEnum + Environment.NewLine;

                    }

                }
            
                if (GlobalClass.g_lstAlarmInfo.Count < ((int)ECode.TotalAlarm))
                {
                    //MessageBox.Show(
                    //    "Missing alarm definitions:\n\n" + sLackMsg,
                    //    "Hint",
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Information);
                    MessageBox.Show(
                        LocalizationProvider.GetString("MissingAlarmDefinitions") + "\n\n" + sLackMsg,
                        LocalizationProvider.GetString("Hint"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return false;
                }

                Logger.WriteLog(
                    Logger.LogType.Info,
                    "AlarmHelper",
                    "LoadAlarmCode",
                    $"Loaded {GlobalClass.g_lstAlarmInfo.Count} alarms",
                    "");

                return true;

            }
            catch (Exception ex)
            {
                //MessageBox.Show(
                //    "LoadAlarmCode Error:\n\n" + ex.Message,
                //    "Hint",
                //    MessageBoxButtons.OK,
                //    MessageBoxIcon.Error);
                MessageBox.Show(
                    LocalizationProvider.GetString("LoadAlarmCodeError") + "\n\n" + ex.Message,
                    LocalizationProvider.GetString("Hint"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Logger.WriteLog(
                    Logger.LogType.Error,
                    "AlarmHelper",
                    "LoadAlarmCode",
                    ex.Message,
                    ex.ToString()); return false;
            }
            //finally
            //{

            //}
            return true;
        }

        public static void HandleGlobalError(CommonAlarmInfo info)
        {
            int errorcode = Convert.ToInt16(info.ErrorCode);
            TriggerAlarmAsync((ECode)errorcode, true, info.PopupRequired, info.IOName);
        }

        public static async Task TriggerAlarmAsync(ECode eCode, bool _bMotion, int type, string name = "")
        {
            try
            {            
                GlobalClass.g_bAlarm = true;

                OnAlarmTriggered(null, new AlarmTriggeredEventArgs { Ecode = eCode });

                // Prevent duplicate popup
                if (GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmHappen)
                    return;  // Already triggered, skip re-popup


                string ErrorDes = "";
                if (name != "")
                {
                    ErrorDes = name + " - ";
                }
                ErrorDes = GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmCode + " - " + ErrorDes + GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmMessage;
                
                //Dual lang
                GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmContent = ErrorDes;
                GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmName = name;
                GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmHappen = _bMotion;


                #region Running Log
                await Task.Run(() => Logger.WriteLogasTask(Logger.LogType.Running, "TriggerAlarmAsync", "Alarm Occured", ErrorDes, ""));
                #endregion

                //Task.Run(() => InsertAlarmInfo(GlobalClass.CurrentShift, ErrorDes, GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmCode, true));
                Task.Run(() => InsertAlarmInfo(GlobalClass.CurrentShift, ErrorDes, GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmCode, true));

                if (type == 1)
                {
                    var popup = new AlarmPopup((int)(ECode)eCode, ErrorDes);
                    popup.ShowDialog();
                    popup.Focus(); //commented for user cannot to access other screen

                  
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "AlarmTrigger", ex.Message, ex.ToString());
            }
        }

        private static async Task<bool> InsertAlarmInfo(string _shift, string _smsg, string _command, bool _bhappen = true)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@shift", _shift),
                    new SqlParameter("@AlarmType", "Critical"),
                    new SqlParameter("@ErrorCode", _command),
                    new SqlParameter("@ErrorDescription", _smsg)
            };

                await SqlUtility.ExecuteNonQueryAsyncNew("sp_InsertAlarmLogs", parameters);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "InsertAlarmInfo", "", ex.Message, ex.ToString());
                return false;
            }

        }

        public static void ResetAllAlarms()
        {
            try
            {
                foreach (var alarm in GlobalClass.g_lstAlarmInfo)
                {
                    alarm.ResetAlarm();
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}