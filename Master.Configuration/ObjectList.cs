
using HelperClassLib;
using Master.SharedUtilities;
using Program;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Program.Advantech_PCIE;

namespace Master.Configuration
{
    public static class ObjectList
    {
        public static bool globalblock = false;

        public static string V_ReceiveSCData_bf = string.Empty;
        public static string V_ReceiveScData = string.Empty;
        public static string V_ReceiveGrdData = string.Empty;
        public static string V_ReceiveSCData2 = string.Empty;
        public static string V_ReceiveGrdData2 = string.Empty;

        public static string V_ReceiveSFCData_bf = string.Empty;
        public static string V_ReceiveSFcData = string.Empty;
        public static string V_ReceiveSFCData2 = string.Empty;

        public static string V_ReceiveRobot1Data_bf = string.Empty;
        public static string V_ReceiveRobot1Data = string.Empty;
        public static string V_ReceiveRobot1Data2 = string.Empty;

        public static string V_ReceiveRobot2Data_bf = string.Empty;
        public static string V_ReceiveRobot2Data = string.Empty;
        public static string V_ReceiveRobot2Data2 = string.Empty;

        public static string V_ReceiveRobot1DataErr_bf = string.Empty;
        public static string V_ReceiveRobot1DataErr = string.Empty;
        public static string V_ReceiveRobot1Data2Err = string.Empty;

        static bool Scanner_Disconnect = false;
        static bool Grade_Disconnect = false;

        public static string send_data = string.Empty;

        public static bool Scanner_Triggered = false;

        #region TCPIP OBJECT LIST
        /// <summary>
        /// Way to create a TCPIP Object.       
        /// </summary>
        public static SocketClient SFC = new SocketClient("SFC");

        public static SocketClient Scanner1 = new SocketClient("Scanner1");
        public static SocketClient GradeVerifier = new SocketClient("GradeVerifier");
        public static SocketClient LaserMarker = new SocketClient("LaserMarker");

        //**devchange: MUST ADD THE DICTIONARIY AFTER CREATING AN OBJECT (for needed only)

        #region INIT OBJECT DICTIONARIES
        public static Dictionary<int, SocketClient> ScnrObj = new Dictionary<int, SocketClient>()
        {
             { 0, Scanner1 },
             { 1,GradeVerifier },
             { 2, LaserMarker}
        };




        #endregion

        public static void ConnectAllObj()
        {
            // Connect all Scanner objects
            foreach (var kvp in ScnrObj)
            {
                try
                {
                    kvp.Value.ConnectAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to connect Scanner {kvp.Key}: {ex.Message}");
                }
            }
        }

        public static bool Senddata_Grad_Verfy(string val)
        {
            try
            {
                var gradeVerifier = ObjectList.GradeVerifier;

                if (!gradeVerifier.IsConnected)
                {
                    gradeVerifier.ConnectAsync();
                    return false;
                }

                V_ReceiveGrdData = string.Empty;
                V_ReceiveGrdData2 = string.Empty;

                string sendCmd = val + "\r\n";

                var result = gradeVerifier.SendAndReceiveAsync(sendCmd);
                string res = result.Result.Replace("\r\n", "");

                V_ReceiveGrdData2 = res;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static async Task<bool> SendAndWait_Grad_Verfy(string cmd, int timeoutMs = 5000)
        {
            V_ReceiveGrdData2 = string.Empty;

            if (!Senddata_Grad_Verfy(cmd))
                return false;

            var sw = System.Diagnostics.Stopwatch.StartNew();

            while (string.IsNullOrEmpty(V_ReceiveGrdData2))
            {
                if (sw.ElapsedMilliseconds > timeoutMs)
                    return false;

                await Task.Delay(10);
            }

            return true;
        }

        public static bool Check_Grd_Verfy_Sts()
        {
            try
            {
                var gv = ObjectList.GradeVerifier;

                // If already connected, we're good
                if (gv.IsConnected)
                {
                    Grade_Disconnect = false;
                    return true;
                }

                // Try reconnect once
                gv.ConnectAsync();

                // Optional: small non-blocking wait for connection
                int wait = 0;
                while (!gv.IsConnected && wait < 20)
                {
                    Thread.Sleep(50); // total max 1 second
                    wait++;
                }

                Grade_Disconnect = !gv.IsConnected;
                return gv.IsConnected;
            }
            catch
            {
                Grade_Disconnect = true;
                return false;
            }
        }


        public static bool Senddata_Scanner(string val)
        {
            try
            {
                var scanner = ObjectList.Scanner1;   // New Scanner object

                if (!scanner.IsConnected)
                {
                    scanner.ConnectAsync();
                    return false;
                }

                // Clear legacy buffers (if still referenced elsewhere)
                V_ReceiveScData = string.Empty;
                V_ReceiveSCData2 = string.Empty;

                // IMPORTANT: real CRLF
                string sendCmd = val + "\r\n";

                scanner.SendAsync(sendCmd);

                send_data = sendCmd;
                return true;
            }
            catch (Exception ex)
            {
                // optional logging
                return false;
            }
        }

        /* public static void Get_Connection_Details()
         {
             try
             {
                 XmlDocument doc = new XmlDocument();
                 doc.Load(GetDataFromXML.EditorDeviceConnectionDetailsPath);

                 int scann_port = Convert.ToInt32(doc.SelectSingleNode("Connection/Scanner/PortNumber")?.InnerText);
                 int grd_port = Convert.ToInt32(doc.SelectSingleNode("Connection/GradeVerifier/PortNumber")?.InnerText);
                 int las_port = Convert.ToInt32(doc.SelectSingleNode("Connection/LaserMarker/PortNumber")?.InnerText);

                 Globalclass.Scanner_IP_Address = doc.SelectSingleNode("Connection/Scanner/ServerIPAddress")?.InnerText ?? "";
                 Globalclass.Scanner_Port = scann_port;

                 Globalclass.Grd_Verfy_IP_Address = doc.SelectSingleNode("Connection/GradeVerifier/ServerIPAddress")?.InnerText ?? "";
                 Globalclass.Grd_Verfy_Port = grd_port;

                 Globalclass.Laser_Mar_IP_Address = doc.SelectSingleNode("Connection/LaserMarker/ServerIPAddress")?.InnerText ?? "";
                 Globalclass.Laser_Mar_Port = las_port;

             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }
         }*/

        #endregion
    }
}
