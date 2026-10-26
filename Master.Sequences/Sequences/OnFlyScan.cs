using Master.AutoSequences;
using Master.Configuration;
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Master.Sequences.Sequences
{
    public class OnFlyScan
    {
        private static TcpClient client1;
        private static NetworkStream stream;
        private static CancellationTokenSource scannerCts;
        private static byte[] buffer = new byte[1024];

        public static async Task ConnectToScannerAsync(string ip, int port)
        {
            try
            {
                scannerCts?.Cancel();
                scannerCts = new CancellationTokenSource();

                client1 = new TcpClient();
                await client1.ConnectAsync(ip, port);
                stream = client1.GetStream();

                _ = Task.Run(() => ReadDataAsync(scannerCts.Token));

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        public static async Task ReadDataAsync(CancellationToken token)
        {
            byte[] buffer = new byte[1024];

            while (!token.IsCancellationRequested && client1.Connected)
            {
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, token);

                if (bytesRead <= 0)
                    continue;

                string data = Encoding.ASCII.GetString(buffer, 0, bytesRead).Replace("\0", "");
                if (!string.IsNullOrWhiteSpace(data))
                {
                    SeqGlobalClass.On_fly_Scanning_data = data;
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        public static void ConnectToScanner(string ip, int port)
        {
            try
            {
                if (!ObjectList.Scanner1.IsConnected)
                {
                    ObjectList.Scanner1.ConnectAsync();
                }

                client1 = new TcpClient();
                client1.Connect(ip, port);
                stream = client1.GetStream();

                stream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(onDataReceived), null);

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="ar"></param>
        public static void onDataReceived(IAsyncResult ar)
        {
            try
            {
                SeqGlobalClass.On_fly_Scanning_data = "";

                int bytesRead = stream.EndRead(ar);
                if (bytesRead > 0)
                {
                    //string data = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    //Globalclass.On_fly_Scanning_data = data;
                    stream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(onDataReceived), null);
                    string data = Encoding.ASCII.GetString(buffer).Replace("\0", "").Trim();
                    //string tst = data.Trim().Replace("\r", "");
                    //string tst1 = tst.Trim().Replace("\n", "");
                    //string tst2 = tst1.Trim().Replace("\0", "");
                    //data = tst2.Trim();
                    SeqGlobalClass.On_fly_Scanning_data = data;
                    stream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(onDataReceived), null);

                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }
    }
}
