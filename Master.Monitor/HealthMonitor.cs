using System;
using System.Configuration;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using HelperClassLib;
using Master.AutoSequences;
using Master.Repository;
using Master.SharedUtilities;

namespace Master.Monitor
{
    public class HealthMonitor : MonitorBase
    {
        private double _lastRuntimeSeconds = 0;
        private double _lastDowntimeSeconds = 0;
        private double _lastIdleTimeSeconds = 0;

        private readonly Stopwatch _runtimeStopwatch = new Stopwatch();
        private readonly Stopwatch _downtimeStopwatch = new Stopwatch();
        private readonly Stopwatch _idleStopwatch = new Stopwatch();

        private DateTime _runtimeStartTime;
        private DateTime _downtimeStartTime;
        private DateTime _idleStartTime;

        protected override async Task ExecuteStep()
        {
            if ((GlobalClass.current_MCStatus == MachineStatus.Running ||
                GlobalClass.current_MCStatus == MachineStatus.Homing)
                 && !_runtimeStopwatch.IsRunning)
            {
                StopAllStatusTimers();
                StartRuntimeTracking();
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Alarm
                && !_downtimeStopwatch.IsRunning)
            {
                StopAllStatusTimers();
                StartDowntimeTracking();
            }
            else if ((GlobalClass.current_MCStatus == MachineStatus.Idle ||
                    GlobalClass.current_MCStatus == MachineStatus.Pause ||
                    GlobalClass.current_MCStatus == MachineStatus.Stop ||
                    GlobalClass.current_MCStatus == MachineStatus.Waiting) && !_idleStopwatch.IsRunning)
            {
                StopAllStatusTimers();
                StartIdleTracking();
            }

            // Runtime
            if (_runtimeStopwatch != null && _runtimeStopwatch.IsRunning)
            {
                double currentSeconds = _runtimeStopwatch.Elapsed.TotalSeconds;
                double deltaSeconds = currentSeconds - _lastRuntimeSeconds;

                if (deltaSeconds > 0)
                    GlobalClass.Health.Runtime += (decimal)(deltaSeconds / 3600); // Convert to hours

                _lastRuntimeSeconds = currentSeconds;
            }

            // Downtime
            if (_downtimeStopwatch != null && _downtimeStopwatch.IsRunning)
            {
                double currentSeconds = _downtimeStopwatch.Elapsed.TotalSeconds;
                double deltaSeconds = currentSeconds - _lastDowntimeSeconds;

                if (deltaSeconds > 0)
                    GlobalClass.Health.Downtime += (decimal)(deltaSeconds / 3600);

                _lastDowntimeSeconds = currentSeconds;
            }

            // Idletime
            if (_idleStopwatch != null && _idleStopwatch.IsRunning)
            {
                double currentSeconds = _idleStopwatch.Elapsed.TotalSeconds;
                double deltaSeconds = currentSeconds - _lastIdleTimeSeconds;

                if (deltaSeconds > 0)
                    GlobalClass.Health.Idletime += (decimal)(deltaSeconds / 3600);

                _lastIdleTimeSeconds = currentSeconds;
            }

            var currentShift = GetShift(DateTime.Now);
            GlobalClass.ProductionDate = GetProdDate(DateTime.Now);

            if (GlobalClass.CurrentShift != currentShift)
            {
                StopAllStatusTimers();
                GlobalClass.CurrentShift = currentShift;
                //SQLDataAccess.GetInstance(connectionString);

                SeqGlobalClass.GetMachineStatus();
                Thread.Sleep(2000);
                SeqGlobalClass.UpdateMachineStatus();

                // Runtime
                if (_runtimeStopwatch != null && _runtimeStopwatch.IsRunning)
                {
                    StartRuntimeTracking();
                }

                // Downtime
                if (_downtimeStopwatch != null && _downtimeStopwatch.IsRunning)
                {
                    StartDowntimeTracking();
                }

                // Idletime
                if (_idleStopwatch != null && _idleStopwatch.IsRunning)
                {
                    StartIdleTracking();
                }
            }


        }

        private DateTime GetProdDate(DateTime current)
        {
            TimeSpan span = current.TimeOfDay;
            if (span >= new TimeSpan(6, 0, 0) && span < new TimeSpan(14, 0, 0))
            {
                return current.Date;
            }
            else if (span >= new TimeSpan(14, 0, 0) && span < new TimeSpan(22, 0, 0))
            {
                return current.Date;
            }
            else if (span < new TimeSpan(6, 0, 0))
            {
                return current.Date.AddDays(-1);
            }
            else
            {
                return current.Date;
            }
        }

        private string GetShift(DateTime currentTime)
        {
            if (currentTime.Hour >= 6 && currentTime.Hour < 14)
            {
                return $"A";
            }
            else if (currentTime.Hour >= 14 && currentTime.Hour < 22)
            {
                return $"B";
            }
            else
            {
                return $"C";
            }
        }

        // Runtime
        private void StartRuntimeTracking()
        {
            try
            {
                if (_runtimeStopwatch.IsRunning) return;

                _runtimeStopwatch.Restart(); // Automatically resets and starts
                _runtimeStartTime = DateTime.Now;
            }
            catch (Exception ex)
            {

            }
        }

        private void StopRuntimeTracking()
        {
            try
            {
                if (!_runtimeStopwatch.IsRunning) return;
                _runtimeStopwatch.Stop();
                DateTime endTime = DateTime.Now;
                double duration = _runtimeStopwatch.Elapsed.TotalHours;

                SqlUtility.InsertMachineHelthData("RunTime", _runtimeStartTime, endTime, duration, GetShift(DateTime.Now));
            }
            catch (Exception ex)
            {

            }
        }

        // Idletime
        private void StartIdleTracking()
        {
            try
            {
                if (_idleStopwatch.IsRunning) return;

                _idleStopwatch.Restart();
                _idleStartTime = DateTime.Now;
            }
            catch (Exception ex)
            {
            }
        }

        private void StopIdleTracking()
        {
            try
            {
                if (!_idleStopwatch.IsRunning) return;
                _idleStopwatch.Stop();
                DateTime endTime = DateTime.Now;
                double duration = _idleStopwatch.Elapsed.TotalHours;

                SqlUtility.InsertMachineHelthData("IdleTime", _idleStartTime, endTime, duration, GetShift(DateTime.Now));
            }
            catch (Exception ex)
            {

            }
        }

        // Downtime
        private void StartDowntimeTracking()
        {
            try
            {
                if (_downtimeStopwatch.IsRunning) return;
                _downtimeStopwatch.Restart();
                _downtimeStartTime = DateTime.Now;
            }
            catch (Exception ex)
            {

            }
        }

        private void StopDowntimeTracking()
        {
            try
            {
                if (!_downtimeStopwatch.IsRunning) return;
                _downtimeStopwatch.Stop();
                DateTime endTime = DateTime.Now;
                double duration = _downtimeStopwatch.Elapsed.TotalHours;

                SqlUtility.InsertMachineHelthData("DownTime", _downtimeStartTime, endTime, duration, GetShift(DateTime.Now));
            }
            catch (Exception ex)
            {

            }
        }

        private void StopAllStatusTimers()
        {
            StopRuntimeTracking();
            StopDowntimeTracking();
            StopIdleTracking();
        }
    }
}
