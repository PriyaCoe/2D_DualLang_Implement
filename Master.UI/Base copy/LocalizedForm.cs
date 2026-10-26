using Master.UI.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.UI.Base
{
    public class LocalizedForm : Form
    {
        protected override void OnLoad(System.EventArgs e)
        {
            base.OnLoad(e);

            LocalizationEngine.ApplyControls(this.Controls); 
        }
    }
}
