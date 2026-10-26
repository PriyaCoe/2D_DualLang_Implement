using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Master.AutoSequences;
using Master.Configuration;

namespace Master.Sequences.Sequences
{
    public class SFCSMethod
    {

        #region Global variables
        public static string SFCS_Responce;
        public static bool SFCS_Status;
        public static string SFCS_StatusResult;
        public static bool ManualSFCS_Status;
        public static readonly string GetMOInfo = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "GetMOInfo.xml");
        public static readonly string GetAwaitingEngravingUsnList = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "GetAwaitingEngravingUsnList.xml");
        public static readonly string UploadEngravingStatus = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "UploadEngravingStatus.xml");
        public static string data;
        #endregion

        #region Auto Sequence

        /// <summary>
        /// POST SFCS
        /// </summary>
        /// <param name="request"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task<bool> Post_SFCS(string request, string url, string action, string resultNode)
        {
            try
            {
                SFCS_Responce = "";
                SFCS_Status = false;
                SFCS_StatusResult = "";

                for (int i = 0; i < 3; i++)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        string encodedUrl = Uri.EscapeUriString(url);
                        var xmlData = new StringContent(request, Encoding.UTF8, "text/xml");
                        xmlData.Headers.Add("SOAPAction", action);
                        HttpResponseMessage postResponse = await client.PostAsync(encodedUrl, xmlData);
                        postResponse.EnsureSuccessStatusCode();
                        SFCS_Responce = await postResponse.Content.ReadAsStringAsync();
                        SFCS_Status = postResponse.IsSuccessStatusCode;

                        if (SFCS_Status && IsValidResponse(SFCS_Responce, resultNode))
                        {
                            return true;
                        }
                    }
                }
                return false;

            }
            catch (Exception)
            {
                return false;
            }

        }

        /// <summary>
        /// Get Mo Info
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        public static async Task<bool> GetMoInfoApi(string usn)
        {
            try
            {
                SeqGlobalClass.isnsString = string.Empty;
                SeqGlobalClass.isns.Clear();
                string filepath = GetMOInfo;
                XDocument doc = XDocument.Load(filepath);

                XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

                var getMoInfoEl = doc.Descendants(svns + "UnitSerialNumber").FirstOrDefault();
                if (getMoInfoEl != null)
                {
                    getMoInfoEl.Value = usn;
                }
                string url = string.Format("{0}?op=GetMOInfo", ConfigGlobalClass.sfcBaseUrl);
                string req = doc.ToString();
                SaveResponseXML("GetMoInfo", req, "Request");
                string status = string.Empty;
                if (await Post_SFCS(req, url, "http://localhost/AllieTester.WebService/WebService/GetMOInfo", "GetMOInfoResult"))
                {
                    XDocument resdoc = XDocument.Parse(SFCS_Responce);

                    var statusEl = resdoc.Descendants(svns + "GetMOInfoResult").FirstOrDefault();
                    if (statusEl != null)
                    {
                        status = statusEl.Value.ToString();
                        SFCS_StatusResult = status;
                        SeqGlobalClass.UILaser_MONumber = status;
                    }

                    if (!string.IsNullOrEmpty(status) && status != "NG")
                    {
                        SaveResponseXML("GetMoInfo", SFCS_Responce, "Response");
                        await GetAwaitingEngravingUsnListApi(usn);
                        return true;
                    }
                }

                SaveResponseXML("GetMoInfo", SFCS_Responce, "Response");
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Get Awaiting USNs
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        public static async Task<bool> GetAwaitingEngravingUsnListApi(string usn)
        {
            try
            {


                SeqGlobalClass.isnsString = string.Empty;
                SeqGlobalClass.isns.Clear();
                string filepath = GetAwaitingEngravingUsnList;
                XDocument doc = XDocument.Load(filepath);

                XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

                var usnEl = doc.Descendants(svns + "USN").FirstOrDefault();
                if (usnEl != null)
                {
                    usnEl.Value = usn;
                }

                var StageEl = doc.Descendants(svns + "Stage").FirstOrDefault();
                if (StageEl != null)
                {
                    StageEl.Value = ConfigGlobalClass.stageCode;
                }

                var AwaitingUSNEl = doc.Descendants(svns + "AwaitingUSN").FirstOrDefault();
                if (AwaitingUSNEl != null)
                {
                    AwaitingUSNEl.Value = "";
                }

                var SeqcodeEl = doc.Descendants(svns + "Seqcode").FirstOrDefault();
                if (SeqcodeEl != null)
                {
                    SeqcodeEl.Value = "";
                }

                string url = string.Format("{0}?op=GetAwaitingEngravingUsnList", ConfigGlobalClass.sfcBaseUrl);
                string req = doc.ToString();
                string status = string.Empty;
                SaveResponseXML("GetAwaitingEngravingUsn", req, "Request");

                if (await Post_SFCS(req, url, "http://localhost/AllieTester.WebService/WebService/GetAwaitingEngravingUsnList", "AwaitingUSN"))
                {
                    XDocument resdoc = XDocument.Parse(SFCS_Responce);

                    var statusEl = resdoc.Descendants(svns + "GetAwaitingEngravingUsnListResult").FirstOrDefault();
                    if (statusEl != null)
                    {
                        status = statusEl.Value.ToString();
                        SFCS_StatusResult = status;
                    }

                    if (!string.IsNullOrEmpty(status) && status.ToUpper() == "OK")
                    {
                        string sns = string.Empty;
                        var snsEl = resdoc.Descendants(svns + "AwaitingUSN").FirstOrDefault();
                        if (snsEl != null)
                        {
                            sns = snsEl.Value.ToString();
                        }
                        SeqGlobalClass.mlb1 = sns.Split(',')[0];
                        SeqGlobalClass.mlb2 = sns.Split(',')[1];
                        SeqGlobalClass.mlb3 = sns.Split(',')[2];
                        SeqGlobalClass.mlb4 = sns.Split(',')[3];
                        SeqGlobalClass.mlb5 = sns.Split(',')[4];
                        SeqGlobalClass.mlb6 = sns.Split(',')[5];
                        SeqGlobalClass.mlb7 = sns.Split(',')[6];
                        SeqGlobalClass.mlb8 = sns.Split(',')[7];

                        SeqGlobalClass.isns = sns.Split(',').ToList();
                        SeqGlobalClass.isnsString = string.Join(",", SeqGlobalClass.isns);

                        SaveResponseXML("GetAwaitingEngravingUsn", SFCS_Responce, "Response");

                        return true;
                    }
                }

                SaveResponseXML("GetAwaitingEngravingUsn", SFCS_Responce, "Response");
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="usn"></param>
        /// <param name="machineid"></param>
        /// <param name="line"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static async Task<bool> UploadEngravingStatusApi(string usn, string userId)
        {
            try
            {
                string filepath = UploadEngravingStatus;
                XDocument doc = XDocument.Load(filepath);


                XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

                var usnEl = doc.Descendants(svns + "USN").FirstOrDefault();
                if (usnEl != null)
                {
                    usnEl.Value = usn;
                }

                var StageEl = doc.Descendants(svns + "Stage").FirstOrDefault();
                if (StageEl != null)
                {
                    StageEl.Value = ConfigGlobalClass.stageCode;
                }

                var LineEl = doc.Descendants(svns + "Line").FirstOrDefault();
                if (LineEl != null)
                {
                    LineEl.Value = ConfigGlobalClass.lineNo;
                }

                var stName = doc.Descendants(svns + "StationName").FirstOrDefault();
                if (stName != null)
                {
                    stName.Value = ConfigGlobalClass.sfcStation;
                }

                var UserIDEl = doc.Descendants(svns + "UserID").FirstOrDefault();
                if (UserIDEl != null)
                {
                    UserIDEl.Value = userId;
                }

                string url = string.Format("{0}?op=UploadEngravingStatus", ConfigGlobalClass.sfcBaseUrl);
                string req = doc.ToString();
                string status = string.Empty;
                SaveResponseXML("UploadEngravingStatus", req, "Request");
                if (await Post_SFCS(req, url, "http://localhost/AllieTester.WebService/WebService/UploadEngravingStatus", "UploadEngravingStatusResult"))
                {
                    XDocument resdoc = XDocument.Parse(SFCS_Responce);
                    var statusEl = resdoc.Descendants(svns + "UploadEngravingStatusResult").FirstOrDefault();
                    if (statusEl != null)
                    {
                        status = statusEl.Value.ToString();
                        SFCS_StatusResult = status;
                    }
                    if (!string.IsNullOrEmpty(status) && status.ToUpper() == "OK")
                    {

                        SaveResponseXML("UploadEngravingStatus", SFCS_Responce, "Response");
                        // uploaded code
                        return true;
                    }
                }
                SaveResponseXML("UploadEngravingStatus", SFCS_Responce, "Response");
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        private static bool IsValidResponse(string response, string resultNode)
        {
            try
            {
                XNamespace svns = "http://localhost/AllieTester.WebService/WebService";
                XDocument resdoc = XDocument.Parse(response);

                var statusEl = resdoc.Descendants(svns + resultNode).FirstOrDefault();
                if (statusEl != null)
                {
                    if (resultNode == "GetMOInfoResult")
                    {
                        return !string.IsNullOrEmpty(statusEl.Value.ToString()) && statusEl.Value.ToString() != "NG";
                    }
                    else if (resultNode == "AwaitingUSN")
                    {
                        return !string.IsNullOrEmpty(statusEl.Value.ToString());
                    }
                    else
                    {
                        return !string.IsNullOrEmpty(statusEl.Value.ToString()) && statusEl.Value.ToString().ToUpper() == "OK";
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Save Response XML
        /// </summary>
        /// <param name="apiName"></param>
        /// <param name="response"></param>
        public static void SaveResponseXML(string apiName, string response, string action)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("ddMMyyyy_HHmmss");
                string date = DateTime.Now.Date.ToString("ddMMyyy");
                string data = SeqGlobalClass.On_fly_Scanning_data;
                //string folder = string.Format(@"D:\SFCS_LOG\SFCS_{0}",data); 
                string folder = Path.Combine(@"D:\\SFCS_LOG", date, data);

                Directory.CreateDirectory(folder);
                string fileName = $"SFCS{action}_{apiName}{timestamp}.xml";
                string fullFilePath = Path.Combine(folder, fileName);

                if (response != "Error")
                {
                    XDocument doc = XDocument.Parse(response);
                    doc.Save(fullFilePath);
                }
            }
            catch(Exception ex)
            {
                //log
            }
        }

        /// <summary>
        /// Load configuration Values
        /// </summary>
        public static void LoadMachineValues()
        {
            string filepath = ConfigGlobalClass.machinesettingsPath;
            XDocument doc = XDocument.Load(filepath);

            if (doc != null)
            {
                ConfigGlobalClass.ip = doc.Root.Element("SfcIP").Value.ToString();
                ConfigGlobalClass.sfcBaseUrl = doc.Root.Element("BaseUrl").Value.ToString();
                ConfigGlobalClass.hostName = doc.Root.Element("HostName").Value.ToString();
                ConfigGlobalClass.sfcStation = doc.Root.Element("StationName").Value.ToString();
                ConfigGlobalClass.stageCode = doc.Root.Element("StageCode").Value.ToString();
                ConfigGlobalClass.lineNo = doc.Root.Element("LineNo").Value.ToString();
            }
        }

        public static void LoadDelayValues()
        {
            string filepath = ConfigGlobalClass.delaysettingsPath;
            XDocument doc = XDocument.Load(filepath);

            if (doc != null)
            {
                ConfigGlobalClass.stopLH = Convert.ToInt32(doc.Root.Element("StopLH").Value);
                ConfigGlobalClass.stopRH = Convert.ToInt32(doc.Root.Element("StopRH").Value);
                ConfigGlobalClass.liftLH = Convert.ToInt32(doc.Root.Element("LiftLH").Value);
                ConfigGlobalClass.liftRH = Convert.ToInt32(doc.Root.Element("LiftRH").Value);
                ConfigGlobalClass.homeLH = Convert.ToInt32(doc.Root.Element("HomeLH").Value);
                ConfigGlobalClass.homeRH = Convert.ToInt32(doc.Root.Element("HomeRH").Value);
                ConfigGlobalClass.gradeUP = Convert.ToInt32(doc.Root.Element("GradeUP").Value);
                ConfigGlobalClass.gradeDwn = Convert.ToInt32(doc.Root.Element("GradeDwn").Value);

            }
        }


        #endregion

        #region Manual
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="url"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public static async Task<string> Post_SFCSManuals(string request, string url, string action, string resultNode)
        {
            try
            {
                string response = string.Empty;
                ManualSFCS_Status = false;

                for (int i = 0; i < 3; i++)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        string encodedUrl = Uri.EscapeUriString(url);
                        var xmlData = new StringContent(request, Encoding.UTF8, "text/xml");
                        xmlData.Headers.Add("SOAPAction", action);
                        HttpResponseMessage postResponse = await client.PostAsync(encodedUrl, xmlData);
                        postResponse.EnsureSuccessStatusCode();
                        response = await postResponse.Content.ReadAsStringAsync();
                        ManualSFCS_Status = postResponse.IsSuccessStatusCode;

                        if (ManualSFCS_Status && IsValidResponse(response, resultNode))
                        {
                            return response;
                        }
                    }
                }

                return "Error";
            }
            catch (Exception)
            {
                return "Error";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        public static async Task<string> GetMoInfoApiManual(string usn)
        {
            string filepath = GetMOInfo;
            XDocument doc = XDocument.Load(filepath);

            XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

            var getMoInfoEl = doc.Descendants(svns + "UnitSerialNumber").FirstOrDefault();
            if (getMoInfoEl != null)
            {
                getMoInfoEl.Value = usn;
            }

            var StageEl = doc.Descendants(svns + "StageCode").FirstOrDefault();
            if (StageEl != null)
            {
                StageEl.Value = ConfigGlobalClass.stageCode;
            }

            string url = string.Format("{0}?op=GetMOInfo", ConfigGlobalClass.sfcBaseUrl);
            string req = doc.ToString();
            SaveResponseXML("GetMoInfo", req, "Request");
            string status = string.Empty;
            string response = await Post_SFCSManuals(req, url, "http://localhost/AllieTester.WebService/WebService/GetMOInfo", "GetMOInfoResult");

            if (response != "Error")
            {
                XDocument resdoc = XDocument.Parse(response);
                var statusEl = resdoc.Descendants(svns + "GetMOInfoResult").FirstOrDefault();
                if (statusEl != null)
                {
                    status = statusEl.Value.ToString();
                }
                SaveResponseXML("GetMoInfo", response, "Response");
                return string.Format("MO Info Result: {0}", status);
            }
            SaveResponseXML("GetMoInfo", response, "Response");
            return "Error";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        public static async Task<string> GetAwaitingEngravingUsnListApiManual(string usn)
        {
            string filepath = GetAwaitingEngravingUsnList;
            XDocument doc = XDocument.Load(filepath);
            XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

            var usnEl = doc.Descendants(svns + "USN").FirstOrDefault();
            if (usnEl != null)
            {
                usnEl.Value = usn;
            }

            var StageEl = doc.Descendants(svns + "Stage").FirstOrDefault();
            if (StageEl != null)
            {
                StageEl.Value = ConfigGlobalClass.stageCode;
            }

            var AwaitingUSNEl = doc.Descendants(svns + "AwaitingUSN").FirstOrDefault();
            if (AwaitingUSNEl != null)
            {
                AwaitingUSNEl.Value = "";
            }

            var SeqcodeEl = doc.Descendants(svns + "Seqcode").FirstOrDefault();
            if (SeqcodeEl != null)
            {
                SeqcodeEl.Value = "";
            }

            string url = string.Format("{0}?op=GetAwaitingEngravingUsnList", ConfigGlobalClass.sfcBaseUrl);
            string req = doc.ToString();
            SaveResponseXML("GetAwaitingEngravingUsn", req, "Request");
            string status = string.Empty;
            string sns = string.Empty;
            string response = await Post_SFCSManuals(req, url, "http://localhost/AllieTester.WebService/WebService/GetAwaitingEngravingUsnList", "AwaitingUSN");

            if (response != "Error")
            {
                XDocument resdoc = XDocument.Parse(response);
                var statusEl = resdoc.Descendants(svns + "GetAwaitingEngravingUsnListResult").FirstOrDefault();
                if (statusEl != null)
                {
                    status = statusEl.Value.ToString();
                }

                if (!string.IsNullOrEmpty(status) && status.ToUpper() == "OK")
                {
                    var snsEl = resdoc.Descendants(svns + "AwaitingUSN").FirstOrDefault();
                    if (snsEl != null)
                    {
                        sns = snsEl.Value.ToString();
                    }
                }
                SaveResponseXML("GetAwaitingEngravingUsn", response, "Response");
                return string.Format("Awaiting Usn Result : {0}, Awaiting USNS : {1}", status, sns);
            }
            SaveResponseXML("GetAwaitingEngravingUsn", response, "Response");
            return "Error";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="usn"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static async Task<string> UploadEngravingStatusApiManual(string usn, string userId)
        {
            string filepath = UploadEngravingStatus;
            XDocument doc = XDocument.Load(filepath);

            XNamespace svns = "http://localhost/AllieTester.WebService/WebService";

            var usnEl = doc.Descendants(svns + "USN").FirstOrDefault();
            if (usnEl != null)
            {
                usnEl.Value = usn;
            }

            var StageEl = doc.Descendants(svns + "Stage").FirstOrDefault();
            if (StageEl != null)
            {
                StageEl.Value = ConfigGlobalClass.stageCode;
            }

            var LineEl = doc.Descendants(svns + "Line").FirstOrDefault();
            if (LineEl != null)
            {
                LineEl.Value = ConfigGlobalClass.lineNo;
            }

            var stName = doc.Descendants(svns + "StationName").FirstOrDefault();
            if (stName != null)
            {
                stName.Value = ConfigGlobalClass.sfcStation;
            }

            var UserIDEl = doc.Descendants(svns + "UserID").FirstOrDefault();
            if (UserIDEl != null)
            {
                UserIDEl.Value = userId;
            }

            string url = string.Format("{0}?op=UploadEngravingStatus", ConfigGlobalClass.sfcBaseUrl);
            string req = doc.ToString();
            SaveResponseXML("UploadEngravingStatus", req, "Request");
            string status = string.Empty;
            string response = await Post_SFCSManuals(req, url, "http://localhost/AllieTester.WebService/WebService/UploadEngravingStatus", "UploadEngravingStatusResult");
            if (ManualSFCS_Status)
            {
                XDocument resdoc = XDocument.Parse(response);
                var statusEl = resdoc.Descendants(svns + "UploadEngravingStatusResult").FirstOrDefault();
                if (statusEl != null)
                {
                    status = statusEl.Value.ToString();
                }
                SaveResponseXML("UploadEngravingStatus", response, "Response");
                return string.Format("Upload Engraving Result : {0}", status);
            }
            SaveResponseXML("UploadEngravingStatus", response, "Response");
            return "Error";
        }

        #endregion
    }
}
