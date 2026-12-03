using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Master.UI.Localization;

namespace Master.Monitor
{
    public abstract class MonitorBase : IMonitor
    {
        private CancellationTokenSource _cts;
        protected int Step = 0;
        protected bool HasError = false;
        protected virtual int IntervalMs => 1;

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
                try
                {
                    await ExecuteStep();
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.Message);
                    MessageBox.Show(
                        LocalizationProvider.GetString("UnexpectedError") + "\n\n" + ex.Message,
                        LocalizationProvider.GetString("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                await Task.Delay(IntervalMs, token);
            }
        }

        protected abstract Task ExecuteStep();
    }
}

