using Master.Configuration;
using Master.SharedUtilities;
using Master.UI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

//using System.Configuration;

namespace Master.Monitor
{
    public class AppIdleTimeMonitor : MonitorBase
    {
        [StructLayout(LayoutKind.Sequential)]
        struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        protected override async Task ExecuteStep()
        {
            TimeSpan idleTime = GetIdleTime();
            if ((GlobalClass.current_MCStatus == MachineStatus.Idle))
            {
                if (idleTime.TotalMinutes >= int.Parse(ConfigurationManager.AppSettings["IdleThresholdMinutes"]))
                {
                    GlobalClass.b_IsAppIdle = true;
                }
            }
        }

        public static TimeSpan GetIdleTime()
        {
            LASTINPUTINFO lastInput = new LASTINPUTINFO();
            lastInput.cbSize = (uint)Marshal.SizeOf(lastInput);

            GetLastInputInfo(ref lastInput);

            uint idleTicks = ((uint)Environment.TickCount - lastInput.dwTime);
            return TimeSpan.FromMilliseconds(idleTicks);
        }
    }
}
