using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Configuration
{
    public class ProductionDataModel
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public string Shift { get; set; }
        public string UnitSerialNumber { get; set; }
        public string MoNumber { get; set; }
        public string Seq_Code { get; set; }
        public string AwaitingUsn { get; set; }
        public string UploadEngravingStatus { get; set; }
        public float CycleTime { get; set; }
       
    }
}
