using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Configuration
{
    /// <summary>
    /// Enum Variable for the machine Input's
    /// </summary>
    public enum EInput
    {
        Start = -1,
        Front_Cyc_Start_Fb,
        Front_Cyc_Stop_Fb,
        Front_Cyc_Reset_Fb,
        Front_E_Stop_Fb,
        Open_Door_Pb_Fb,
        Front_Door_Switch_Open_Fb,
        Back_Door_Switch_Open_Fb,
        Spare_X7,
        Conv_Carr_Ety_Pres_Fb,
        Conv_Carr_Butt_Pres_Fb,
        Conv_Carr_Inplace_Pres_Fb,
        Carr_RH_Lift_Motr_Home_Pos_Fb,
        Carr_RH_Lift_Motr_Stoping_Pos_Fb,
        Carr_RH_Lift_Motr_Lifting_Pos_Fb,
        Carr_LH_Lift_Motr_Home_Pos_Fb,
        Carr_LH_Lift_Motr_Stoping_Pos_Fb,
        Carr_LH_Lift_Motr_Lifting_Pos_Fb,
        Conv_Carr_Exit_Pres_Fb,
        Conv_Rdy_To_Sent_Ety_Side,
        Conv_Rdy_To_Rec_Exit_Side,
        Spare_X20,
        Gvs_Front_Dor_Switch_Opn_Fb,
        Gvs_Back_Dor_Swth_Opn_Fb,
        Gvs_Carr_Ety_Pres_Fb,
        Gvs_Carr_Butt_Pres_Fb,
        Gvs_Carr_Inplace_Pres_Fb,
        Gvs_Carr_Conv_Stoping_Sen_Fb,
        Gvs_Carr_Exit_Pres_Fb,
        Gvs_Carr_Stoper_Dwn_Fb,
        Gvs_Carr_Stoper_Up_Fb,
        Spare_X30,
        Spare_X31,
        Spare_X32,
        Laser_Head_Error,
        Laser_Head_Warning,
        Laser_Head_Marking_Completed,
        Machine_Lamp_ON,
        Spare_X37,
        Spare_X38,
        Spare_X39,
        Spare_X40,
        Spare_X41,
        Back_E_Stop_Fb,
        Surge_Ars_Fb,
        Spare_X44,
        Spare_X45,
        Spare_X46,
        Spare_X47,
        Spare_X48,
        End
    }
}
