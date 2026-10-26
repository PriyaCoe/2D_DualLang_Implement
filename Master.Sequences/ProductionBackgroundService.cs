using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Master.AutoSequences;
using Master.Configuration;
using static Master.Configuration.Model.ProdModel;

namespace Master.Sequences
{
    public class ProductionBackgroundService
    {

        public static ConcurrentQueue<GradeVerifyModel> GradeVerifyQuene = new ConcurrentQueue<GradeVerifyModel>();
        private CancellationTokenSource _cts;


        public void Start()
        {
            _cts = new CancellationTokenSource();

            Task.Run(() => MonitorLoop(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        private async Task MonitorLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(10000, token);

                //InsertLaserData();
                InsertGradeData();

                //status
                //SeqGlobalClass.UpdateMachineStatus();
                //SeqGlobalClass.GetMachineStatus();
            }
        }

        public static void EnqueGrade(GradeVerifyModel data)
        {
            GradeVerifyQuene.Enqueue(data);
        }

        public static void InsertGradeData()
        {
            List<GradeVerifyModel> data = new List<GradeVerifyModel>();

            if (GradeVerifyQuene.IsEmpty)
                return;

            while (GradeVerifyQuene.TryDequeue(out var item))
            {
                data.Add(item);
            }

            if (data.Count == 0)
                return;

            SeqGlobalClass.InsertGrade(data);

            SeqGlobalClass.GradeSeqSaveToCsv(data);

            //Sqlinsert

        }

    }
}
