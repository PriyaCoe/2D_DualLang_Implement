using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Configuration
{
    /// <summary>
    /// Enum Variable for Axis parameters
    /// </summary>
    public enum EAxis
    {
        Start = -1,
        Carrier_Convy1_Servo,
        Y_Axis_Top_Gantry_Servo,
        Carrier_Convy2_Servo,
        Stopper_Lifter_LH_Stepper,
        Stopper_Lifter_RH_Stepper,
        Grade_Stopper_Stepper,
        Spare_X1,
        TotalAxis
    }
}
