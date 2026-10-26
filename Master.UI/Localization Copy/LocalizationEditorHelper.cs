using Master.UI.UIForms;
using System;
using System.Windows.Forms;

namespace Master.UI.Localization
{
    /// <summary>
    /// Helper class to manage the Localization Editor Form
    /// Provides access to the localization editor with admin-only permissions
    /// </summary>
    public static class LocalizationEditorHelper
    {
        private static LocalizationEditorForm editorForm = null;

        /// <summary>
        /// Opens or shows the Localization Editor Form
        /// </summary>
        public static void OpenLocalizationEditor()
        {
            try
            {
                if (editorForm == null || editorForm.IsDisposed)
                {
                    editorForm = new LocalizationEditorForm();
                    editorForm.Show();
                }
                else
                {
                    if (editorForm.WindowState == FormWindowState.Minimized)
                    {
                        editorForm.WindowState = FormWindowState.Normal;
                    }
                    editorForm.BringToFront();
                    editorForm.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Localization Editor: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Closes the Localization Editor Form
        /// </summary>
        public static void CloseLocalizationEditor()
        {
            if (editorForm != null && !editorForm.IsDisposed)
            {
                editorForm.Close();
            }
        }

        /// <summary>
        /// Check if editor is currently open
        /// </summary>
        public static bool IsEditorOpen()
        {
            return editorForm != null && !editorForm.IsDisposed;
        }
    }
}