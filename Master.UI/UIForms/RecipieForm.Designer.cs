using System;
using System.Drawing;
using System.Windows.Forms;

namespace Master.UI
{
    partial class RecipieForm: Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RecipieForm));
            this.RecipieTabPanel = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpMoveAbsolute = new System.Windows.Forms.GroupBox();
            this.JogReversebtn = new System.Windows.Forms.Button();
            this.JogForwardbtn = new System.Windows.Forms.Button();
            this.btnMoveAbs = new System.Windows.Forms.Button();
            this.lblServoX_TargetSpeed = new System.Windows.Forms.Label();
            this.txtetSpeedAbs = new System.Windows.Forms.TextBox();
            this.lblMoveAbsSpeed = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbMoveMode = new System.Windows.Forms.ComboBox();
            this.cmbAxisMoveAbs = new System.Windows.Forms.ComboBox();
            this.lblMoveAbsSelectAxis = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblServoX_TargetPosition = new System.Windows.Forms.Label();
            this.txtPositionAbs = new System.Windows.Forms.TextBox();
            this.lblMoveAbsPos = new System.Windows.Forms.Label();
            this.grp_EditSave = new System.Windows.Forms.GroupBox();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblSave = new System.Windows.Forms.Label();
            this.lblEdit = new System.Windows.Forms.Label();
            this.tabRecipe = new System.Windows.Forms.TabControl();
            this.PickGantry = new System.Windows.Forms.TabPage();
            this.cmbSelGantry = new System.Windows.Forms.ComboBox();
            this.lblSelGantry = new System.Windows.Forms.Label();
            this.dgv_PickGantry = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.moveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.teachToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Robot = new System.Windows.Forms.TabPage();
            this.btnSaveRobot = new System.Windows.Forms.Button();
            this.dgv_Robot = new System.Windows.Forms.DataGridView();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmbCOMPort = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.RecipieTabPanel.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.panel2.SuspendLayout();
            this.grpMoveAbsolute.SuspendLayout();
            this.grp_EditSave.SuspendLayout();
            this.tabRecipe.SuspendLayout();
            this.PickGantry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_PickGantry)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.Robot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Robot)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // RecipieTabPanel
            // 
            this.RecipieTabPanel.Controls.Add(this.pnlMain);
            this.RecipieTabPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RecipieTabPanel.Location = new System.Drawing.Point(0, 0);
            this.RecipieTabPanel.Name = "RecipieTabPanel";
            this.RecipieTabPanel.Size = new System.Drawing.Size(975, 620);
            this.RecipieTabPanel.TabIndex = 0;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.panel2);
            this.pnlMain.Controls.Add(this.tabRecipe);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(975, 620);
            this.pnlMain.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.grpMoveAbsolute);
            this.panel2.Controls.Add(this.grp_EditSave);
            this.panel2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(21, 412);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(935, 208);
            this.panel2.TabIndex = 83;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.LightGray;
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(566, 44);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(50, 50);
            this.btnSave.TabIndex = 61;
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpMoveAbsolute
            // 
            this.grpMoveAbsolute.BackColor = System.Drawing.Color.Silver;
            this.grpMoveAbsolute.Controls.Add(this.JogReversebtn);
            this.grpMoveAbsolute.Controls.Add(this.JogForwardbtn);
            this.grpMoveAbsolute.Controls.Add(this.btnMoveAbs);
            this.grpMoveAbsolute.Controls.Add(this.lblServoX_TargetSpeed);
            this.grpMoveAbsolute.Controls.Add(this.txtetSpeedAbs);
            this.grpMoveAbsolute.Controls.Add(this.lblMoveAbsSpeed);
            this.grpMoveAbsolute.Controls.Add(this.label1);
            this.grpMoveAbsolute.Controls.Add(this.cmbMoveMode);
            this.grpMoveAbsolute.Controls.Add(this.cmbAxisMoveAbs);
            this.grpMoveAbsolute.Controls.Add(this.lblMoveAbsSelectAxis);
            this.grpMoveAbsolute.Controls.Add(this.btnStop);
            this.grpMoveAbsolute.Controls.Add(this.lblServoX_TargetPosition);
            this.grpMoveAbsolute.Controls.Add(this.txtPositionAbs);
            this.grpMoveAbsolute.Controls.Add(this.lblMoveAbsPos);
            this.grpMoveAbsolute.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMoveAbsolute.Location = new System.Drawing.Point(3, 6);
            this.grpMoveAbsolute.Name = "grpMoveAbsolute";
            this.grpMoveAbsolute.Size = new System.Drawing.Size(301, 196);
            this.grpMoveAbsolute.TabIndex = 84;
            this.grpMoveAbsolute.TabStop = false;
            // 
            // JogReversebtn
            // 
            this.JogReversebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.JogReversebtn.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.JogReversebtn.ForeColor = System.Drawing.Color.White;
            this.JogReversebtn.Location = new System.Drawing.Point(167, 151);
            this.JogReversebtn.Name = "JogReversebtn";
            this.JogReversebtn.Size = new System.Drawing.Size(83, 41);
            this.JogReversebtn.TabIndex = 90;
            this.JogReversebtn.Tag = "BtnJogNeg";
            this.JogReversebtn.Text = "Jog -";
            this.JogReversebtn.UseVisualStyleBackColor = false;
            this.JogReversebtn.Visible = false;
            this.JogReversebtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.JogReversebtn_MouseDown);
            this.JogReversebtn.MouseUp += new System.Windows.Forms.MouseEventHandler(this.JogReversebtn_MouseUp);
            // 
            // JogForwardbtn
            // 
            this.JogForwardbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.JogForwardbtn.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.JogForwardbtn.ForeColor = System.Drawing.Color.White;
            this.JogForwardbtn.Location = new System.Drawing.Point(40, 151);
            this.JogForwardbtn.Name = "JogForwardbtn";
            this.JogForwardbtn.Size = new System.Drawing.Size(85, 41);
            this.JogForwardbtn.TabIndex = 89;
            this.JogForwardbtn.Tag = "BtnJogPos";
            this.JogForwardbtn.Text = "Jog +";
            this.JogForwardbtn.UseVisualStyleBackColor = false;
            this.JogForwardbtn.Visible = false;
            this.JogForwardbtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.JogForwardbtn_MouseDown);
            this.JogForwardbtn.MouseUp += new System.Windows.Forms.MouseEventHandler(this.JogForwardbtn_MouseUp);
            // 
            // btnMoveAbs
            // 
            this.btnMoveAbs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnMoveAbs.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMoveAbs.ForeColor = System.Drawing.Color.White;
            this.btnMoveAbs.Location = new System.Drawing.Point(212, 112);
            this.btnMoveAbs.Name = "btnMoveAbs";
            this.btnMoveAbs.Size = new System.Drawing.Size(83, 37);
            this.btnMoveAbs.TabIndex = 88;
            this.btnMoveAbs.Tag = "btnMoveRec";
            this.btnMoveAbs.Text = "Move";
            this.btnMoveAbs.UseVisualStyleBackColor = false;
            this.btnMoveAbs.Click += new System.EventHandler(this.btnMoveAbs_Click);
            // 
            // lblServoX_TargetSpeed
            // 
            this.lblServoX_TargetSpeed.AutoSize = true;
            this.lblServoX_TargetSpeed.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServoX_TargetSpeed.Location = new System.Drawing.Point(162, 89);
            this.lblServoX_TargetSpeed.Name = "lblServoX_TargetSpeed";
            this.lblServoX_TargetSpeed.Size = new System.Drawing.Size(47, 14);
            this.lblServoX_TargetSpeed.TabIndex = 87;
            this.lblServoX_TargetSpeed.Text = "(mm/s)";
            // 
            // txtetSpeedAbs
            // 
            this.txtetSpeedAbs.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtetSpeedAbs.Location = new System.Drawing.Point(85, 80);
            this.txtetSpeedAbs.Name = "txtetSpeedAbs";
            this.txtetSpeedAbs.Size = new System.Drawing.Size(73, 26);
            this.txtetSpeedAbs.TabIndex = 86;
            this.txtetSpeedAbs.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtetSpeedAbs_KeyDown);
            this.txtetSpeedAbs.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtetSpeedAbs_KeyPress);
            // 
            // lblMoveAbsSpeed
            // 
            this.lblMoveAbsSpeed.AutoSize = true;
            this.lblMoveAbsSpeed.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoveAbsSpeed.Location = new System.Drawing.Point(6, 84);
            this.lblMoveAbsSpeed.Name = "lblMoveAbsSpeed";
            this.lblMoveAbsSpeed.Size = new System.Drawing.Size(45, 14);
            this.lblMoveAbsSpeed.TabIndex = 85;
            this.lblMoveAbsSpeed.Tag = "lblSpeedRec";
            this.lblMoveAbsSpeed.Text = "Speed";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 14);
            this.label1.TabIndex = 84;
            this.label1.Tag = "lblMovemodeRec";
            this.label1.Text = "Move Mode";
            // 
            // cmbMoveMode
            // 
            this.cmbMoveMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMoveMode.FormattingEnabled = true;
            this.cmbMoveMode.Items.AddRange(new object[] {
            "Absolute",
            "Jog"});
            this.cmbMoveMode.Location = new System.Drawing.Point(85, 46);
            this.cmbMoveMode.Name = "cmbMoveMode";
            this.cmbMoveMode.Size = new System.Drawing.Size(211, 24);
            this.cmbMoveMode.TabIndex = 83;
            this.cmbMoveMode.SelectedIndexChanged += new System.EventHandler(this.cmbMoveMode_SelectedIndexChanged);
            // 
            // cmbAxisMoveAbs
            // 
            this.cmbAxisMoveAbs.FormattingEnabled = true;
            this.cmbAxisMoveAbs.Items.AddRange(new object[] {
            "X",
            "Y",
            "Z"});
            this.cmbAxisMoveAbs.Location = new System.Drawing.Point(85, 18);
            this.cmbAxisMoveAbs.Name = "cmbAxisMoveAbs";
            this.cmbAxisMoveAbs.Size = new System.Drawing.Size(211, 24);
            this.cmbAxisMoveAbs.TabIndex = 82;
            this.cmbAxisMoveAbs.SelectedIndexChanged += new System.EventHandler(this.cmbAxisMoveAbs_SelectedIndexChanged);
            this.cmbAxisMoveAbs.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbAxisMoveAbs_KeyPress);
            // 
            // lblMoveAbsSelectAxis
            // 
            this.lblMoveAbsSelectAxis.AutoSize = true;
            this.lblMoveAbsSelectAxis.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoveAbsSelectAxis.Location = new System.Drawing.Point(6, 20);
            this.lblMoveAbsSelectAxis.Name = "lblMoveAbsSelectAxis";
            this.lblMoveAbsSelectAxis.Size = new System.Drawing.Size(73, 14);
            this.lblMoveAbsSelectAxis.TabIndex = 81;
            this.lblMoveAbsSelectAxis.Tag = "lblSelectaxis";
            this.lblMoveAbsSelectAxis.Text = "Select Axis";
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnStop.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(212, 76);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(83, 37);
            this.btnStop.TabIndex = 80;
            this.btnStop.Tag = "btnStopRec";
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // lblServoX_TargetPosition
            // 
            this.lblServoX_TargetPosition.AutoSize = true;
            this.lblServoX_TargetPosition.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServoX_TargetPosition.Location = new System.Drawing.Point(164, 125);
            this.lblServoX_TargetPosition.Name = "lblServoX_TargetPosition";
            this.lblServoX_TargetPosition.Size = new System.Drawing.Size(37, 14);
            this.lblServoX_TargetPosition.TabIndex = 77;
            this.lblServoX_TargetPosition.Text = "(mm)";
            // 
            // txtPositionAbs
            // 
            this.txtPositionAbs.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPositionAbs.Location = new System.Drawing.Point(85, 120);
            this.txtPositionAbs.Name = "txtPositionAbs";
            this.txtPositionAbs.Size = new System.Drawing.Size(73, 26);
            this.txtPositionAbs.TabIndex = 74;
            this.txtPositionAbs.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtetSpeedAbs_KeyDown);
            this.txtPositionAbs.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPositionAbs_KeyPress);
            // 
            // lblMoveAbsPos
            // 
            this.lblMoveAbsPos.AutoSize = true;
            this.lblMoveAbsPos.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoveAbsPos.Location = new System.Drawing.Point(6, 121);
            this.lblMoveAbsPos.Name = "lblMoveAbsPos";
            this.lblMoveAbsPos.Size = new System.Drawing.Size(57, 14);
            this.lblMoveAbsPos.TabIndex = 73;
            this.lblMoveAbsPos.Tag = "lblPositionRec";
            this.lblMoveAbsPos.Text = "Position";
            // 
            // grp_EditSave
            // 
            this.grp_EditSave.BackColor = System.Drawing.SystemColors.Control;
            this.grp_EditSave.Controls.Add(this.btnEdit);
            this.grp_EditSave.Controls.Add(this.lblSave);
            this.grp_EditSave.Controls.Add(this.lblEdit);
            this.grp_EditSave.Location = new System.Drawing.Point(434, 24);
            this.grp_EditSave.Name = "grp_EditSave";
            this.grp_EditSave.Size = new System.Drawing.Size(220, 103);
            this.grp_EditSave.TabIndex = 85;
            this.grp_EditSave.TabStop = false;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.LightGray;
            this.btnEdit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnEdit.BackgroundImage")));
            this.btnEdit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnEdit.Enabled = false;
            this.btnEdit.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEdit.Location = new System.Drawing.Point(13, 19);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(57, 50);
            this.btnEdit.TabIndex = 60;
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblSave
            // 
            this.lblSave.AutoSize = true;
            this.lblSave.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSave.Location = new System.Drawing.Point(134, 79);
            this.lblSave.Name = "lblSave";
            this.lblSave.Size = new System.Drawing.Size(43, 16);
            this.lblSave.TabIndex = 2;
            this.lblSave.Tag = "lblSaveRec";
            this.lblSave.Text = "Save";
            // 
            // lblEdit
            // 
            this.lblEdit.AutoSize = true;
            this.lblEdit.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEdit.Location = new System.Drawing.Point(19, 80);
            this.lblEdit.Name = "lblEdit";
            this.lblEdit.Size = new System.Drawing.Size(35, 16);
            this.lblEdit.TabIndex = 2;
            this.lblEdit.Tag = "lblEditRec";
            this.lblEdit.Text = "Edit";
            // 
            // tabRecipe
            // 
            this.tabRecipe.Controls.Add(this.PickGantry);
            this.tabRecipe.Controls.Add(this.Robot);
            this.tabRecipe.Controls.Add(this.tabPage1);
            this.tabRecipe.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabRecipe.Location = new System.Drawing.Point(3, 3);
            this.tabRecipe.Name = "tabRecipe";
            this.tabRecipe.SelectedIndex = 0;
            this.tabRecipe.Size = new System.Drawing.Size(960, 407);
            this.tabRecipe.TabIndex = 84;
            this.tabRecipe.SelectedIndexChanged += new System.EventHandler(this.tabRecipe_SelectedIndexChanged);
            // 
            // PickGantry
            // 
            this.PickGantry.Controls.Add(this.cmbSelGantry);
            this.PickGantry.Controls.Add(this.lblSelGantry);
            this.PickGantry.Controls.Add(this.dgv_PickGantry);
            this.PickGantry.Location = new System.Drawing.Point(4, 27);
            this.PickGantry.Name = "PickGantry";
            this.PickGantry.Size = new System.Drawing.Size(952, 376);
            this.PickGantry.TabIndex = 5;
            this.PickGantry.Tag = "tabGantryRec";
            this.PickGantry.Text = "GANTRY";
            this.PickGantry.UseVisualStyleBackColor = true;
            // 
            // cmbSelGantry
            // 
            this.cmbSelGantry.FormattingEnabled = true;
            this.cmbSelGantry.Location = new System.Drawing.Point(174, 16);
            this.cmbSelGantry.Name = "cmbSelGantry";
            this.cmbSelGantry.Size = new System.Drawing.Size(176, 26);
            this.cmbSelGantry.TabIndex = 2;
            this.cmbSelGantry.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cmbSelGantry_DrawItem);
            this.cmbSelGantry.SelectedIndexChanged += new System.EventHandler(this.cmbSelGantry_SelectedIndexChanged);
            // 
            // lblSelGantry
            // 
            this.lblSelGantry.AutoSize = true;
            this.lblSelGantry.Location = new System.Drawing.Point(22, 19);
            this.lblSelGantry.Name = "lblSelGantry";
            this.lblSelGantry.Size = new System.Drawing.Size(126, 18);
            this.lblSelGantry.TabIndex = 1;
            this.lblSelGantry.Tag = "lblGantryRec";
            this.lblSelGantry.Text = "Select Gantry";
            // 
            // dgv_PickGantry
            // 
            this.dgv_PickGantry.AllowUserToAddRows = false;
            this.dgv_PickGantry.AllowUserToDeleteRows = false;
            this.dgv_PickGantry.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_PickGantry.BackgroundColor = System.Drawing.Color.White;
            this.dgv_PickGantry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_PickGantry.ContextMenuStrip = this.contextMenuStrip1;
            this.dgv_PickGantry.Location = new System.Drawing.Point(5, 56);
            this.dgv_PickGantry.Name = "dgv_PickGantry";
            this.dgv_PickGantry.RowHeadersWidth = 51;
            this.dgv_PickGantry.Size = new System.Drawing.Size(944, 320);
            this.dgv_PickGantry.TabIndex = 0;
            this.dgv_PickGantry.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_PickGantry_EditingControlShowing);
            this.dgv_PickGantry.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_PickGantry_KeyDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.moveToolStripMenuItem,
            this.teachToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(105, 48);
            // 
            // moveToolStripMenuItem
            // 
            this.moveToolStripMenuItem.Name = "moveToolStripMenuItem";
            this.moveToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            this.moveToolStripMenuItem.Text = "Move";
            this.moveToolStripMenuItem.Click += new System.EventHandler(this.moveToolStripMenuItem_Click);
            // 
            // teachToolStripMenuItem
            // 
            this.teachToolStripMenuItem.Name = "teachToolStripMenuItem";
            this.teachToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            this.teachToolStripMenuItem.Text = "Teach";
            // 
            // Robot
            // 
            this.Robot.Controls.Add(this.btnSaveRobot);
            this.Robot.Controls.Add(this.dgv_Robot);
            this.Robot.Location = new System.Drawing.Point(4, 27);
            this.Robot.Name = "Robot";
            this.Robot.Size = new System.Drawing.Size(952, 376);
            this.Robot.TabIndex = 7;
            this.Robot.Text = "ROBOT";
            this.Robot.UseVisualStyleBackColor = true;
            // 
            // btnSaveRobot
            // 
            this.btnSaveRobot.AutoSize = true;
            this.btnSaveRobot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnSaveRobot.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveRobot.ForeColor = System.Drawing.Color.White;
            this.btnSaveRobot.Location = new System.Drawing.Point(569, 26);
            this.btnSaveRobot.Name = "btnSaveRobot";
            this.btnSaveRobot.Size = new System.Drawing.Size(137, 37);
            this.btnSaveRobot.TabIndex = 33;
            this.btnSaveRobot.Text = "Save Robot";
            this.btnSaveRobot.UseVisualStyleBackColor = false;
            // 
            // dgv_Robot
            // 
            this.dgv_Robot.AllowUserToAddRows = false;
            this.dgv_Robot.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Robot.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Robot.Location = new System.Drawing.Point(3, 2);
            this.dgv_Robot.Name = "dgv_Robot";
            this.dgv_Robot.RowHeadersWidth = 51;
            this.dgv_Robot.Size = new System.Drawing.Size(560, 433);
            this.dgv_Robot.TabIndex = 4;
            this.dgv_Robot.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_Robot_EditingControlShowing);
            this.dgv_Robot.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_Robot_KeyDown);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Controls.Add(this.cmbCOMPort);
            this.tabPage1.Controls.Add(this.label11);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(952, 376);
            this.tabPage1.TabIndex = 8;
            this.tabPage1.Text = "LIGHT CONTROL";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.Location = new System.Drawing.Point(2, 64);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(914, 315);
            this.dataGridView1.TabIndex = 183;
            this.dataGridView1.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dataGridView1_EditingControlShowing);
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            // 
            // cmbCOMPort
            // 
            this.cmbCOMPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCOMPort.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCOMPort.FormattingEnabled = true;
            this.cmbCOMPort.Location = new System.Drawing.Point(121, 27);
            this.cmbCOMPort.Name = "cmbCOMPort";
            this.cmbCOMPort.Size = new System.Drawing.Size(132, 22);
            this.cmbCOMPort.TabIndex = 182;
            this.cmbCOMPort.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label11.Location = new System.Drawing.Point(24, 32);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(83, 16);
            this.label11.TabIndex = 181;
            this.label11.Text = "COM Port :";
            this.label11.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 18);
            this.label2.TabIndex = 2;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // RecipieForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 620);
            this.Controls.Add(this.RecipieTabPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RecipieForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "RecipieForm";
            this.Load += new System.EventHandler(this.RecipieForm_Load);
            this.RecipieTabPanel.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.grpMoveAbsolute.ResumeLayout(false);
            this.grpMoveAbsolute.PerformLayout();
            this.grp_EditSave.ResumeLayout(false);
            this.grp_EditSave.PerformLayout();
            this.tabRecipe.ResumeLayout(false);
            this.PickGantry.ResumeLayout(false);
            this.PickGantry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_PickGantry)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.Robot.ResumeLayout(false);
            this.Robot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Robot)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        private void cmbAxisMoveAbs_DropDownClosed(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbAxisMoveAbs.Text) || !cmbAxisMoveAbs.Items.Contains(cmbAxisMoveAbs.Text))
            {
                cmbAxisMoveAbs.Text = "SELECT";
                cmbAxisMoveAbs.ForeColor = Color.Gray;
            }
        }

        private void cmbAxisMoveAbs_DropDown(object sender, EventArgs e)
        {
            if (cmbAxisMoveAbs.Text == "SELECT" && cmbAxisMoveAbs.ForeColor == Color.Gray)
            {
                cmbAxisMoveAbs.Text = "";
                cmbAxisMoveAbs.ForeColor = Color.Black;
            }
        }

        private void cmbAxisMoveRel_DropDownClosed(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbAxisMoveAbs.Text) || !cmbAxisMoveAbs.Items.Contains(cmbAxisMoveAbs.Text))
            {
                cmbAxisMoveAbs.Text = "SELECT";
                cmbAxisMoveAbs.ForeColor = Color.Gray;
            }
        }

        private void cmbAxisMoveRel_DropDown(object sender, EventArgs e)
        {
            if (cmbAxisMoveAbs.Text == "SELECT" && cmbAxisMoveAbs.ForeColor == Color.Gray)
            {
                cmbAxisMoveAbs.Text = "";
                cmbAxisMoveAbs.ForeColor = Color.Black;
            }
        }






        #endregion

        private Panel RecipieTabPanel;
        private Panel pnlMain;
        private Panel panel2;
        private TabControl tabRecipe;
        private TabPage PickGantry;
        private DataGridView dgv_PickGantry;
        private TabPage Robot;
        private Button btnSaveRobot;
        private DataGridView dgv_Robot;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem moveToolStripMenuItem;
        private ToolStripMenuItem teachToolStripMenuItem;
        private Label lblSelGantry;
        private ComboBox cmbSelGantry;
        private Timer timer1;
        private GroupBox grpMoveAbsolute;
        private ComboBox cmbAxisMoveAbs;
        private Label lblMoveAbsSelectAxis;
        private Button btnStop;
        private Label lblServoX_TargetPosition;
        private TextBox txtPositionAbs;
        private Label lblMoveAbsPos;
        private ComboBox cmbMoveMode;
        private Label label1;
        private Label lblServoX_TargetSpeed;
        private TextBox txtetSpeedAbs;
        private Label lblMoveAbsSpeed;
        private Button btnMoveAbs;
        private Button JogReversebtn;
        private Button JogForwardbtn;
        private TabPage tabPage1;
        private Label label2;
        private Label label11;
        private ComboBox cmbCOMPort;
        private DataGridView dataGridView1;
        private GroupBox grp_EditSave;
        private Button btnSave;
        private Button btnEdit;
        private Label lblSave;
        private Label lblEdit;
        // private Button Btn_SavePos;
    }
}