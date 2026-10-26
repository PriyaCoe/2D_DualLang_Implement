using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Configuration.Model
{
    public class ProdModel
    {
        public class GradeVerifyModel
        {
            public DateTime CurrDateTime { get; set; }
            public string Shift { get; set; }
            public string UnitSerialNumber { get; set; }
            public string MoNumber { get; set; }
            public string ExpectedSerialNumber { get; set; }
            public string ScannedSerialNumber { get; set; }
            public string GradeData { get; set; }

        }

    }
}
