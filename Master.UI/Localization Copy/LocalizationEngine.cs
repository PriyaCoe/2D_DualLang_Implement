using System.Windows.Forms;

namespace Master.UI.Localization
{
    public static class LocalizationEngine
    {
        // Apply localization to entire form
        public static void Apply(Form form)
        {
            ApplyControls(form.Controls);
        }

        // Recursive control localization
        public static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                // NORMAL CONTROLS
  
                if (c.Tag != null)
                {
                    string key = c.Tag.ToString();

                    string translatedText =
                        //LocalizationProvider.GetString(key); Orignal Version
                        RuntimeResourceProvider.GetString(key);

                    // Always overwrite text
                    if (!string.IsNullOrEmpty(translatedText))
                    {
                        c.Text = translatedText;
                    }
                }

               
                // TAB CONTROL 
              
                if (c is TabControl tab)
                {
                    foreach (TabPage page in tab.TabPages)
                    {
                        // Localize tab page text
                        if (page.Tag != null)
                        {
                            string key = page.Tag.ToString();

                            string translatedPage =
                                LocalizationProvider.GetString(key);

                            if (!string.IsNullOrEmpty(translatedPage))
                            {
                                page.Text = translatedPage;
                            }
                        }

                        // Recurse inside tab page controls
                        if (page.HasChildren)
                        {
                            ApplyControls(page.Controls);
                        }
                    }
                }

                
                // RECURSE CHILD CONTROLS
                // (Panels, GroupBoxes, etc)
                if (c.HasChildren)
                {
                    ApplyControls(c.Controls);
                }
            }
        }
    }
}