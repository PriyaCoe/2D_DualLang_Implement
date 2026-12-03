using Master.UI.Base;
using Master.UI.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace Master.UI.UIForms
{
    public partial class LocalizationEditorForm : LocalizedForm
    {
        private List<LocalizationItem> localizationItems = new List<LocalizationItem>();
        private bool isModified = false;
        private string resxFilePath;
        private string resxChineseFilePath;
        private Dictionary<string, string> languageFiles = new Dictionary<string, string>();
        private string selectedLanguage = "Chinese";

        public LocalizationEditorForm()
        {
            InitializeComponent();
            this.Text = "Localization Editor - Strings Management";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeResxPaths();
            InitializeUI();
        }



        private void LoadAvailableLanguages()
        {
            string baseDir = Path.Combine(Application.StartupPath, "..", "..", "Localization");

            var files = Directory.GetFiles(baseDir, "Strings*.resx");

            languageFiles.Clear();

            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);

                if (fileName == "Strings")
                {
                    languageFiles["English"] = file;
                }
                else
                {
                    // Extract language code
                    string langCode = fileName.Replace("Strings.", "");

                    languageFiles[langCode] = file;
                }
            }
        }

        private void InitializeResxPaths()
        {
            string baseDir = Path.Combine(Application.StartupPath,"..","..","Localization");
            resxFilePath = Path.GetFullPath(Path.Combine(baseDir, "Strings.resx"));
            resxChineseFilePath = Path.GetFullPath(Path.Combine(baseDir, "Strings.zh-CN.resx"));
        }

        //private void InitializeUI()
        //{
        //    // Create main panel
        //    Panel mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

        //    // Top toolbar
        //    Panel toolbarPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(5) };

        //    // Language selection combo box
        //    ComboBox cmbLanguage = new ComboBox
        //    {
        //        Location = new Point(870, 10),
        //        Width = 150,
        //        DropDownStyle = ComboBoxStyle.DropDownList
        //    };

        //    cmbLanguage.SelectedIndexChanged += CmbLanguage_SelectedIndexChanged;


        //    toolbarPanel.Controls.Add(cmbLanguage);


        //    Button btnLoadStrings = new Button 
        //    { 
        //        Text = "Load Strings", 
        //        Location = new Point(10, 10), 
        //        Width = 100,
        //        Height = 30
        //    };
        //    btnLoadStrings.Click += BtnLoadStrings_Click;

        //    Button btnSaveChanges = new Button 
        //    { 
        //        Text = "Save Changes", 
        //        Location = new Point(120, 10), 
        //        Width = 100,
        //        Height = 30
        //    };
        //    btnSaveChanges.Click += BtnSaveChanges_Click;

        //    Button btnAddNew = new Button 
        //    { 
        //        Text = "Add New", 
        //        Location = new Point(230, 10), 
        //        Width = 100,
        //        Height = 30
        //    };
        //    btnAddNew.Visible = false; //Hidden until discussion happens
        //    btnAddNew.Click += BtnAddNew_Click;

        //    Button btnDeleteSelected = new Button 
        //    { 
        //        Text = "Delete Selected", 
        //        Location = new Point(340, 10), 
        //        Width = 120,
        //        Height = 30
        //    };
        //    btnDeleteSelected.Visible = false; //Hidden until discussion happens
        //    btnDeleteSelected.Click += BtnDeleteSelected_Click;


        //    Button btnResetChanges = new Button 
        //    { 
        //        Text = "Reset Changes", 
        //        Location = new Point(470, 10), 
        //        Width = 120,
        //        Height = 30
        //    };
        //    btnResetChanges.Visible = false; //Hidden until discussion happens
        //    btnResetChanges.Click += BtnResetChanges_Click;

        //    Label lblSearch = new Label 
        //    { 
        //        Text = "Search:", 
        //        Location = new Point(600, 14), 
        //        Width = 50,
        //        Height = 30,
        //        TextAlign = ContentAlignment.MiddleLeft
        //    };

        //    TextBox txtSearch = new TextBox 
        //    { 
        //        Location = new Point(655, 10), 
        //        Width = 200,
        //        Height = 30
        //    };
        //    txtSearch.TextChanged += TxtSearch_TextChanged;

        //    toolbarPanel.Controls.Add(btnLoadStrings);
        //    toolbarPanel.Controls.Add(btnSaveChanges);
        //    toolbarPanel.Controls.Add(btnAddNew);
        //    toolbarPanel.Controls.Add(btnDeleteSelected);
        //    toolbarPanel.Controls.Add(btnResetChanges);
        //    toolbarPanel.Controls.Add(lblSearch);
        //    toolbarPanel.Controls.Add(txtSearch);

        //    // Data grid view
        //    DataGridView dgvStrings = new DataGridView
        //    {
        //        Dock = DockStyle.Fill,
        //        AllowUserToAddRows = false,
        //        AllowUserToDeleteRows = false,
        //        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
        //        EditMode = DataGridViewEditMode.EditOnKeystroke
        //    };

        //    dgvStrings.Columns.Add("StringKey", "String Key");
        //    dgvStrings.Columns.Add("English", "English Text");
        //    dgvStrings.Columns.Add("Chinese", "Language selected");
        //    dgvStrings.Columns.Add("Status", "Status");

        //    dgvStrings.Columns[0].Width = 320; //200;
        //    dgvStrings.Columns[1].Width = 400; //350;
        //    dgvStrings.Columns[2].Width = 300; //350;
        //    dgvStrings.Columns[3].Width = 70; //80;

        //    dgvStrings.CellEndEdit += DgvStrings_CellEndEdit;
        //    dgvStrings.SelectionChanged += DgvStrings_SelectionChanged;

        //    mainPanel.Controls.Add(dgvStrings);
        //    mainPanel.Controls.Add(toolbarPanel);

        //    this.Controls.Add(mainPanel);

        //    // Store references
        //    this.Tag = new { dgvStrings, txtSearch };


        //    LoadAvailableLanguages();
        //    var cmb = toolbarPanel.Controls.OfType<ComboBox>().First();
        //    cmb.Items.AddRange(languageFiles.Keys.ToArray());
        //    cmb.SelectedItem = "Chinese"; // default selection
        //}


        private void InitializeUI()
        {
            this.BackColor = Color.White;

            // ===== MAIN PANEL =====
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                BackColor = Color.White
            };

            // ===== TOOLBAR PANEL =====
            Panel toolbarPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding = new Padding(10)
            };

            // ===== FONT =====
            Font uiFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // ===== BUTTON STYLE METHOD =====
            Action<Button> styleButton = (btn) =>
            {
                btn.BackColor = Color.FromArgb(0, 120, 215);
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = uiFont;
                btn.Height = 30;
                btn.Cursor = Cursors.Hand;
            };

            // ===== BUTTONS =====
            Button btnLoadStrings = new Button { Text = "Load", Width = 90, Visible = false };
            Button btnSaveChanges = new Button { Text = "Save", Width = 90 };
            Button btnAddNew = new Button { Text = "Add", Width = 80, Visible = false };
            Button btnDeleteSelected = new Button { Text = "Delete", Width = 80, Visible = false };
            Button btnResetChanges = new Button { Text = "Reset", Width = 80, Visible = false };

            styleButton(btnLoadStrings);
            styleButton(btnSaveChanges);
            styleButton(btnAddNew);
            styleButton(btnDeleteSelected);
            styleButton(btnResetChanges);

            btnLoadStrings.Click += BtnLoadStrings_Click;
            btnSaveChanges.Click += BtnSaveChanges_Click;
            btnAddNew.Click += BtnAddNew_Click;
            btnDeleteSelected.Click += BtnDeleteSelected_Click;
            btnResetChanges.Click += BtnResetChanges_Click;

            // ===== SEARCH =====
            Label lblSearch = new Label
            {
                Text = "Search",
                AutoSize = true,
                Font = uiFont,
                TextAlign = ContentAlignment.MiddleLeft
            };

            TextBox txtSearch = new TextBox
            {
                Width = 200,
                Font = uiFont,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // ===== LANGUAGE DROPDOWN =====
            ComboBox cmbLanguage = new ComboBox
            {
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = uiFont
            };
            cmbLanguage.SelectedIndexChanged += CmbLanguage_SelectedIndexChanged;

            // ===== FLOW LAYOUT FOR CLEAN ALIGNMENT =====
            FlowLayoutPanel toolbarFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = false
            };

            toolbarFlow.Controls.Add(btnLoadStrings);
            toolbarFlow.Controls.Add(btnSaveChanges);
            toolbarFlow.Controls.Add(btnAddNew);
            toolbarFlow.Controls.Add(btnDeleteSelected);
            toolbarFlow.Controls.Add(btnResetChanges);

            toolbarFlow.Controls.Add(new Label { Width = 20 }); // spacing

            toolbarFlow.Controls.Add(lblSearch);
            toolbarFlow.Controls.Add(txtSearch);

            toolbarFlow.Controls.Add(new Label { Width = 30 });

            toolbarFlow.Controls.Add(new Label
            {
                Text = "Language",
                AutoSize = true,
                Font = uiFont,
                TextAlign = ContentAlignment.MiddleCenter
            });

            toolbarFlow.Controls.Add(cmbLanguage);

            toolbarPanel.Controls.Add(toolbarFlow);

            // ===== DATA GRID =====
            DataGridView dgvStrings = new DataGridView
            {
                Dock = DockStyle.Fill,
                Font = uiFont,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false
            };

            // ===== HEADER STYLE =====
            dgvStrings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgvStrings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStrings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvStrings.ColumnHeadersHeight = 35;

            // ===== GRID STYLE =====
            dgvStrings.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 240);
            dgvStrings.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvStrings.DefaultCellStyle.Font = uiFont;

            // ===== COLUMNS =====
            dgvStrings.Columns.Add("StringKey", "Key");
            dgvStrings.Columns.Add("English", "English Text");
            dgvStrings.Columns.Add("Other", "Selected Language");
            dgvStrings.Columns.Add("Status", "Status");

            dgvStrings.Columns[0].Width = 300;
            dgvStrings.Columns[1].Width = 400;
            dgvStrings.Columns[2].Width = 300;
            dgvStrings.Columns[3].Width = 80;

            dgvStrings.CellEndEdit += DgvStrings_CellEndEdit;
            dgvStrings.SelectionChanged += DgvStrings_SelectionChanged;

            // ===== ADD TO MAIN PANEL =====
            mainPanel.Controls.Add(dgvStrings);
            mainPanel.Controls.Add(toolbarPanel);

            this.Controls.Add(mainPanel);

            // ===== STORE REFERENCES =====
            this.Tag = new { dgvStrings, txtSearch };

            // ===== LOAD LANGUAGES =====
            LoadAvailableLanguages();
            cmbLanguage.Items.AddRange(languageFiles.Keys.ToArray());
            cmbLanguage.SelectedItem = selectedLanguage;
        }

        private void CmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            selectedLanguage = cmb.SelectedItem.ToString();

            BtnLoadStrings_Click(null, null); // reload grid
        }


        private void BtnLoadStrings_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(resxFilePath) || !File.Exists(resxChineseFilePath))
                {
                    //MessageBox.Show("Resx files not found at:\n" + resxFilePath + "\n" + resxChineseFilePath,
                    //    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("ResxFilesNotFoundAt") +
                        "\n" + resxFilePath +
                        "\n" + resxChineseFilePath,
                        Localization.LocalizationProvider.GetString("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                localizationItems.Clear();
                LoadStringsFromResx();
                RefreshDataGrid();

                //MessageBox.Show("Strings loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("StringsLoadedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error loading strings: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("ErrorLoadingStrings") + ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //private void LoadStringsFromResx()
        //{
        //    XDocument docEnglish = XDocument.Load(resxFilePath);
        //    XDocument docChinese = XDocument.Load(resxChineseFilePath);

        //    var englishData = docEnglish.Descendants("data")
        //        .ToDictionary(x => x.Attribute("name")?.Value, x => x.Element("value")?.Value ?? "");

        //    var chineseData = docChinese.Descendants("data")
        //        .ToDictionary(x => x.Attribute("name")?.Value, x => x.Element("value")?.Value ?? "");

        //    foreach (var key in englishData.Keys)
        //    {
        //        localizationItems.Add(new LocalizationItem
        //        {
        //            StringKey = key,
        //            EnglishText = englishData[key] ?? "",
        //            ChineseText = chineseData.ContainsKey(key) ? chineseData[key] ?? "" : "",
        //            IsModified = false
        //        });
        //    }

        //    // Add Chinese-only entries
        //    foreach (var key in chineseData.Keys.Where(k => !englishData.ContainsKey(k)))
        //    {
        //        localizationItems.Add(new LocalizationItem
        //        {
        //            StringKey = key,
        //            EnglishText = "",
        //            ChineseText = chineseData[key] ?? "",
        //            IsModified = false
        //        });
        //    }

        //    localizationItems = localizationItems.OrderBy(x => x.StringKey).ToList();
        //}



        private void LoadStringsFromResx()
        {
            //  Get paths
            string englishPath = languageFiles["English"];
            string selectedPath = languageFiles[selectedLanguage];
                       
            //  Load documents
            XDocument docEnglish = XDocument.Load(englishPath);
            XDocument docOther = XDocument.Load(selectedPath);

            //  Convert to dictionary
            var englishData = docEnglish.Descendants("data")
                .ToDictionary(
                    x => x.Attribute("name")?.Value,
                    x => x.Element("value")?.Value ?? ""
                );

            var otherData = docOther.Descendants("data")
                .ToDictionary(
                    x => x.Attribute("name")?.Value,
                    x => x.Element("value")?.Value ?? ""
                );

            localizationItems.Clear();
            

            //  Merge: English + Selected Language
            foreach (var key in englishData.Keys)
            {
                localizationItems.Add(new LocalizationItem
                {
                    StringKey = key,
                    EnglishText = englishData[key] ?? "",
                    OtherLanguageText = otherData.ContainsKey(key)
                        ? otherData[key] ?? ""
                        : "",
                    IsModified = false
                });
            }

            // Add entries that exist only in selected language
            foreach (var key in otherData.Keys.Where(k => !englishData.ContainsKey(k)))
            {
                localizationItems.Add(new LocalizationItem
                {
                    StringKey = key,
                    EnglishText = "",
                    OtherLanguageText = otherData[key] ?? "",
                    IsModified = false
                });
            }

            //  Sort
            localizationItems = localizationItems
                .OrderBy(x => x.StringKey)
                .ToList();
        }


        private void RefreshDataGrid()
        {
            var dgvStrings = GetDataGridView();
            dgvStrings.Rows.Clear();

            foreach (var item in localizationItems)
            {
                int rowIndex = dgvStrings.Rows.Add(
                    item.StringKey,
                    item.EnglishText,
                    item.OtherLanguageText,
                    //item.ChineseText,
                    item.IsModified ? "Modified" : "OK"
                );

                if (item.IsModified)
                {
                    dgvStrings.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }

        //private void BtnSaveChanges_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (DialogResult.Yes != MessageBox.Show(
        //            "Are you sure you want to save all changes to the Resx files?",
        //            "Confirm Save",
        //            MessageBoxButtons.YesNo,
        //            MessageBoxIcon.Question))
        //        {
        //            return;
        //        }

        //        SaveToResx(resxFilePath, "English");
        //        SaveToResx(resxChineseFilePath, "Chinese");

        //        isModified = false;
        //        RefreshDataGrid();

        //        //Updating changes in Runtime
        //        LanguageManager.SetLanguage(LanguageManager.CurrentLanguage);

        //        // Reapply updated text
        //        LocalizationEngine.Apply(this);

        //        // Refresh UI
        //        this.Refresh();

        //        MessageBox.Show("Changes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error saving changes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void BtnSaveChanges_Click(object sender, EventArgs e)
        {
            try
            {
                //if (DialogResult.Yes != MessageBox.Show(
                //    "Are you sure you want to save all changes to the Resx files?",
                //    "Confirm Save",
                //    MessageBoxButtons.YesNo,
                //    MessageBoxIcon.Question))
                if (DialogResult.Yes != MessageBox.Show(
                        Localization.LocalizationProvider.GetString("AreYouSureYouWantToSaveAllChangesToTheResxFiles"),
                        Localization.LocalizationProvider.GetString("ConfirmSave"),
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question))
                {
                    return;
                }


                // Always save English
                SaveToResx(languageFiles["English"], "English");

                // Save only selected language
                SaveToResx(languageFiles[selectedLanguage], selectedLanguage);


                isModified = false;
                RefreshDataGrid();

                // Reload latest RESX into memory
                LanguageManager.SetLanguage(
                    LanguageManager.CurrentLanguage ?? "English"
                );

                // Apply localization to ALL open forms
                foreach (Form form in Application.OpenForms)
                {
                    LocalizationEngine.Apply(form);
                }

                // Force full UI redraw
                this.Invalidate();
                this.Update();

                //MessageBox.Show("Changes saved successfully!",
                //    "Success",
                //    MessageBoxButtons.OK,
                //    MessageBoxIcon.Information);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("ChangesSavedSuccessfully"),
                    Localization.LocalizationProvider.GetString("Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error saving changes: " + ex.Message,
                //    "Error",
                //    MessageBoxButtons.OK,
                //    MessageBoxIcon.Error);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("ErrorSavingChanges") + ex.Message,
                    Localization.LocalizationProvider.GetString("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //private void SaveToResx(string filePath, string language)
        //{
        //    XDocument doc = XDocument.Load(filePath);
        //    var dataElements = doc.Descendants("data").ToList();

        //    // Remove existing entries
        //    foreach (var element in dataElements)
        //    {
        //        element.Remove();
        //    }

        //    // Re-add all entries with updated values
        //    var root = doc.Root;
        //    var resheader = root.Element("resheader");

        //    foreach (var item in localizationItems)
        //    {
        //        if (language == "English" && !string.IsNullOrEmpty(item.EnglishText))
        //        {
        //            AddDataElement(root, item.StringKey, item.EnglishText);
        //        }
        //        //else if (language == "Chinese" && !string.IsNullOrEmpty(item.ChineseText))
        //        //{
        //        //    AddDataElement(root, item.StringKey, item.ChineseText);
        //        //}
        //        else if (language == "Chinese" && !string.IsNullOrEmpty(item.OtherLanguageText))
        //        {
        //            AddDataElement(root, item.StringKey, item.OtherLanguageText);
        //        }
        //    }

        //    doc.Save(filePath);
        //}

        private void SaveToResx(string filePath, string language)
        {
            XDocument doc = XDocument.Load(filePath);

            // Remove existing values (keep headers)
            doc.Descendants("data").Remove();

            var root = doc.Root;

            foreach (var item in localizationItems)
            {
                if (language == "English" && !string.IsNullOrEmpty(item.EnglishText))
                {
                    AddDataElement(root, item.StringKey, item.EnglishText);
                }
                else if (language != "English" && !string.IsNullOrEmpty(item.OtherLanguageText))
                {
                    AddDataElement(root, item.StringKey, item.OtherLanguageText);
                }
            }

            doc.Save(filePath);
        }

        private void AddDataElement(XElement root, string name, string value)
        {
            var dataElement = new XElement("data",
                new XAttribute("name", name),
                new XAttribute(XNamespace.Xml + "space", "preserve"),
                new XElement("value", value),
                new XElement("comment", "")
            );

            root.Add(dataElement);
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            using (AddStringDialog dialog = new AddStringDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var newItem = new LocalizationItem
                    {
                        StringKey = dialog.StringKey,
                        EnglishText = dialog.EnglishText,
                        //ChineseText = dialog.ChineseText,
                        OtherLanguageText = dialog.OtherLanguageText,
                        IsModified = true
                    };

                    if (localizationItems.Any(x => x.StringKey == newItem.StringKey))
                    {
                        //MessageBox.Show("A string with this key already exists!", "Duplicate Key", 
                        //    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        MessageBox.Show(
                            Localization.LocalizationProvider.GetString("StringWithThisKeyAlreadyExists"),
                            Localization.LocalizationProvider.GetString("DuplicateKey"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    localizationItems.Add(newItem);
                    localizationItems = localizationItems.OrderBy(x => x.StringKey).ToList();
                    isModified = true;
                    RefreshDataGrid();
                }
            }
        }

        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            var dgvStrings = GetDataGridView();
            if (dgvStrings.SelectedRows.Count == 0)
            {
                //MessageBox.Show("Please select a row to delete.", "No Selection", 
                //    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MessageBox.Show(
                    Localization.LocalizationProvider.GetString("PleaseSelectARowToDelete"),
                    Localization.LocalizationProvider.GetString("NoSelection"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            //if (DialogResult.Yes != MessageBox.Show(
            //    "Are you sure you want to delete the selected string(s)?",
            //    "Confirm Delete",
            //    MessageBoxButtons.YesNo,
            //    MessageBoxIcon.Question))
            if (DialogResult.Yes != MessageBox.Show(
                    Localization.LocalizationProvider.GetString("AreYouSureYouWantToDeleteTheSelectedStrings"),
                    Localization.LocalizationProvider.GetString("ConfirmDelete"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question))
            {
                return;
            }

            foreach (DataGridViewRow row in dgvStrings.SelectedRows)
            {
                string key = row.Cells[0].Value?.ToString();
                localizationItems.RemoveAll(x => x.StringKey == key);
            }

            isModified = true;
            RefreshDataGrid();
        }

        private void BtnResetChanges_Click(object sender, EventArgs e)
        {
            //if (DialogResult.Yes != MessageBox.Show(
            //    "Are you sure you want to discard all unsaved changes?",
            //    "Confirm Reset",
            //    MessageBoxButtons.YesNo,
            //    MessageBoxIcon.Question))
            if (DialogResult.Yes != MessageBox.Show(
                    Localization.LocalizationProvider.GetString("AreYouSureYouWantToDiscardAllUnsavedChanges"),
                    Localization.LocalizationProvider.GetString("ConfirmReset"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question))
            {
                return;
            }

            localizationItems.Clear();
            isModified = false;
            LoadStringsFromResx();
            RefreshDataGrid();

            //MessageBox.Show("Changes discarded. Reloaded from file.", "Reset Complete", 
            //    MessageBoxButtons.OK, MessageBoxIcon.Information);
            MessageBox.Show(
                Localization.LocalizationProvider.GetString("ChangesDiscardedReloadedFromFile"),
                Localization.LocalizationProvider.GetString("ResetComplete"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DgvStrings_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var dgvStrings = sender as DataGridView;
            string key = dgvStrings.Rows[e.RowIndex].Cells[0].Value?.ToString();

            var item = localizationItems.FirstOrDefault(x => x.StringKey == key);
            if (item != null)
            {
                switch (e.ColumnIndex)
                {
                    case 1: // English
                        item.EnglishText = dgvStrings.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
                        break;
                    case 2: // Chinese
                            //item.ChineseText = dgvStrings.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
                            //break;
                            item.OtherLanguageText = dgvStrings.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "";
                            break;
                }

                item.IsModified = true;
                isModified = true;
                dgvStrings.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                dgvStrings.Rows[e.RowIndex].Cells[3].Value = "Modified";
            }
        }

        private void DgvStrings_SelectionChanged(object sender, EventArgs e)
        {
            var dgvStrings = sender as DataGridView;
            if (dgvStrings.SelectedRows.Count > 0)
            {
                // Can be used for additional UI updates
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            TextBox txtSearch = sender as TextBox;
            FilterDataGrid(txtSearch.Text);
        }

        private void FilterDataGrid(string searchText)
        {
            var dgvStrings = GetDataGridView();
            dgvStrings.Rows.Clear();

            var filteredItems = localizationItems.Where(x =>
                x.StringKey.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                x.EnglishText.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                //x.ChineseText.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                x.OtherLanguageText.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            foreach (var item in filteredItems)
            {
                int rowIndex = dgvStrings.Rows.Add(
                    item.StringKey,
                    item.EnglishText,
                    //item.ChineseText,
                    item.OtherLanguageText,
                    item.IsModified ? "Modified" : "OK"
                );

                if (item.IsModified)
                {
                    dgvStrings.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }

        private DataGridView GetDataGridView()
        {
            return this.Controls.OfType<Panel>().First()
                .Controls.OfType<DataGridView>().First();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (isModified)
            {
                //var result = MessageBox.Show(
                //    "You have unsaved changes. Do you want to save before closing?",
                //    "Unsaved Changes",
                //    MessageBoxButtons.YesNoCancel,
                //    MessageBoxIcon.Question);
                var result = MessageBox.Show(
                    Localization.LocalizationProvider.GetString("YouHaveUnsavedChangesDoYouWantToSaveBeforeClosing"),
                    Localization.LocalizationProvider.GetString("UnsavedChanges"),
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    BtnSaveChanges_Click(null, null);
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }
    }

    public class LocalizationItem
    {
        public string StringKey { get; set; }
        public string EnglishText { get; set; }
        //public string ChineseText { get; set; }
        public string OtherLanguageText { get; set; }
        public bool IsModified { get; set; }
    }

    public class AddStringDialog : Form
    {
        public string StringKey { get; set; }
        public string EnglishText { get; set; }
        //public string ChineseText { get; set; }
        public string OtherLanguageText { get; set; }

        private TextBox txtKey;
        private TextBox txtEnglish;
        //private TextBox txtChinese;
        private TextBox txtOtherlanguage;

        public AddStringDialog()
        {
            this.Text = "Add New Localization String";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            InitializeDialog();
        }

        private void InitializeDialog()
        {
            Panel mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // String Key
            Label lblKey = new Label { Text = "String Key:", Location = new Point(10, 10), Width = 100, Height = 20 };
            txtKey = new TextBox { Location = new Point(120, 10), Width = 350, Height = 25 };

            // English Text
            Label lblEnglish = new Label { Text = "English Text:", Location = new Point(10, 50), Width = 100, Height = 20 };
            txtEnglish = new TextBox 
            { 
                Location = new Point(120, 50), 
                Width = 350, 
                Height = 60,
                Multiline = true,
                AcceptsReturn = true
            };

            // Chinese Text
            Label lblChinese = new Label { Text = "Language selected Text:", Location = new Point(10, 130), Width = 100, Height = 20 };
            //txtChinese = new TextBox 
            //{ 
            //    Location = new Point(120, 130), 
            //    Width = 350, 
            //    Height = 60,
            //    Multiline = true,
            //    AcceptsReturn = true
            //};
            txtOtherlanguage = new TextBox
            {
                Location = new Point(120, 130),
                Width = 350,
                Height = 60,
                Multiline = true,
                AcceptsReturn = true
            };

            // Buttons
            Button btnOK = new Button 
            { 
                Text = "OK", 
                Location = new Point(280, 210), 
                Width = 90, 
                Height = 30,
                DialogResult = DialogResult.OK
            };
            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtKey.Text))
                {
                    //MessageBox.Show("String Key is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MessageBox.Show(
                        Localization.LocalizationProvider.GetString("StringKeyIsRequired"),
                        Localization.LocalizationProvider.GetString("Validation"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None; // Prevent dialog from closing
                    return;
                }

                StringKey = txtKey.Text;
                EnglishText = txtEnglish.Text;
                //ChineseText = txtChinese.Text;
                OtherLanguageText = txtOtherlanguage.Text;
            };

            Button btnCancel = new Button 
            { 
                Text = "Cancel", 
                Location = new Point(380, 210), 
                Width = 90, 
                Height = 30,
                DialogResult = DialogResult.Cancel
            };

            mainPanel.Controls.Add(lblKey);
            mainPanel.Controls.Add(txtKey);
            mainPanel.Controls.Add(lblEnglish);
            mainPanel.Controls.Add(txtEnglish);
            mainPanel.Controls.Add(lblChinese);
            //mainPanel.Controls.Add(txtChinese);
            mainPanel.Controls.Add(txtOtherlanguage);
            mainPanel.Controls.Add(btnOK);
            mainPanel.Controls.Add(btnCancel);

            this.Controls.Add(mainPanel);
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}