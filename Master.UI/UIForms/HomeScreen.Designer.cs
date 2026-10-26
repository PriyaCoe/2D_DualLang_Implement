using System.Drawing;
using System.Windows.Forms;
using System.Web.UI.DataVisualization.Charting;

namespace Master.UI
{
    partial class HomeScreen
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
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.ClearallButton = new System.Windows.Forms.Button();
            this.panel19 = new System.Windows.Forms.Panel();
            this.machStatus = new System.Windows.Forms.Label();
            this.pnlMachineStatus = new System.Windows.Forms.Panel();
            this.txtcurrentuser = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.stationtxt = new System.Windows.Forms.TextBox();
            this.stgtxt = new System.Windows.Forms.TextBox();
            this.label72 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.linetxt = new System.Windows.Forms.TextBox();
            this.label76 = new System.Windows.Forms.Label();
            this.stagetxt = new System.Windows.Forms.Label();
            this.label75 = new System.Windows.Forms.Label();
            this.label74 = new System.Windows.Forms.Label();
            this.label73 = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.conv1_cycleTime = new System.Windows.Forms.Label();
            this.conv2_cycleTime = new System.Windows.Forms.Label();
            this.txt_conv2_cyctime = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMachineMode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtUph = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtOverallcnt = new System.Windows.Forms.TextBox();
            this.txtFailcnt = new System.Windows.Forms.TextBox();
            this.txtPasscnt = new System.Windows.Forms.TextBox();
            this.txt_conv_cyctime = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.conectionStatusGrid = new System.Windows.Forms.DataGridView();
            this.pnlMachineHealth = new System.Windows.Forms.Panel();
            this.label40 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.lblShift = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.lblTotaltime = new System.Windows.Forms.Label();
            this.lblIdletime = new System.Windows.Forms.Label();
            this.lblDowntime = new System.Windows.Forms.Label();
            this.lblRunTime = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.Homing = new System.Windows.Forms.Button();
            this.tabLog = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lstRunningLog = new System.Windows.Forms.ListBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvAlarmlive = new System.Windows.Forms.DataGridView();
            this.sfcsTab = new System.Windows.Forms.TabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.label14 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.cnv2ct = new System.Windows.Forms.Label();
            this.grd_mo = new System.Windows.Forms.Label();
            this.label111 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.grd_usn = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.panel10 = new System.Windows.Forms.Panel();
            this.label104 = new System.Windows.Forms.Label();
            this.label89 = new System.Windows.Forms.Label();
            this.rd_8 = new System.Windows.Forms.Label();
            this.label70 = new System.Windows.Forms.Label();
            this.label62 = new System.Windows.Forms.Label();
            this.grd_res_8 = new System.Windows.Forms.Label();
            this.grddmc_8 = new System.Windows.Forms.Label();
            this.panel11 = new System.Windows.Forms.Panel();
            this.label103 = new System.Windows.Forms.Label();
            this.label87 = new System.Windows.Forms.Label();
            this.rd_7 = new System.Windows.Forms.Label();
            this.label66 = new System.Windows.Forms.Label();
            this.label58 = new System.Windows.Forms.Label();
            this.grd_res_7 = new System.Windows.Forms.Label();
            this.grddmc_7 = new System.Windows.Forms.Label();
            this.panel12 = new System.Windows.Forms.Panel();
            this.label96 = new System.Windows.Forms.Label();
            this.label85 = new System.Windows.Forms.Label();
            this.rd_6 = new System.Windows.Forms.Label();
            this.label69 = new System.Windows.Forms.Label();
            this.label61 = new System.Windows.Forms.Label();
            this.grd_res_6 = new System.Windows.Forms.Label();
            this.grddmc_6 = new System.Windows.Forms.Label();
            this.panel13 = new System.Windows.Forms.Panel();
            this.label95 = new System.Windows.Forms.Label();
            this.label83 = new System.Windows.Forms.Label();
            this.rd_5 = new System.Windows.Forms.Label();
            this.label65 = new System.Windows.Forms.Label();
            this.label57 = new System.Windows.Forms.Label();
            this.grd_res_5 = new System.Windows.Forms.Label();
            this.grddmc_5 = new System.Windows.Forms.Label();
            this.panel14 = new System.Windows.Forms.Panel();
            this.label94 = new System.Windows.Forms.Label();
            this.label79 = new System.Windows.Forms.Label();
            this.rd_4 = new System.Windows.Forms.Label();
            this.label68 = new System.Windows.Forms.Label();
            this.label60 = new System.Windows.Forms.Label();
            this.grd_res_4 = new System.Windows.Forms.Label();
            this.grddmc_4 = new System.Windows.Forms.Label();
            this.panel15 = new System.Windows.Forms.Panel();
            this.label93 = new System.Windows.Forms.Label();
            this.label81 = new System.Windows.Forms.Label();
            this.rd_3 = new System.Windows.Forms.Label();
            this.label64 = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.grd_res_3 = new System.Windows.Forms.Label();
            this.grddmc_3 = new System.Windows.Forms.Label();
            this.panel16 = new System.Windows.Forms.Panel();
            this.label45 = new System.Windows.Forms.Label();
            this.label91 = new System.Windows.Forms.Label();
            this.rd_2 = new System.Windows.Forms.Label();
            this.label67 = new System.Windows.Forms.Label();
            this.label59 = new System.Windows.Forms.Label();
            this.grd_res_2 = new System.Windows.Forms.Label();
            this.grddmc_2 = new System.Windows.Forms.Label();
            this.panel17 = new System.Windows.Forms.Panel();
            this.label44 = new System.Windows.Forms.Label();
            this.label77 = new System.Windows.Forms.Label();
            this.rd_1 = new System.Windows.Forms.Label();
            this.label63 = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.grd_res_1 = new System.Windows.Forms.Label();
            this.grddmc_1 = new System.Windows.Forms.Label();
            this.pnlGeneral = new System.Windows.Forms.Panel();
            this.cnv1ct = new System.Windows.Forms.Label();
            this.label106 = new System.Windows.Forms.Label();
            this.lsr_mo = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.lsr_usn = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.label42 = new System.Windows.Forms.Label();
            this.res7 = new System.Windows.Forms.Label();
            this.exec7 = new System.Windows.Forms.Label();
            this.cor7 = new System.Windows.Forms.Label();
            this.ang7 = new System.Windows.Forms.Label();
            this.label131 = new System.Windows.Forms.Label();
            this.label132 = new System.Windows.Forms.Label();
            this.label133 = new System.Windows.Forms.Label();
            this.label134 = new System.Windows.Forms.Label();
            this.label54 = new System.Windows.Forms.Label();
            this.txtdmc_8 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.label36 = new System.Windows.Forms.Label();
            this.res6 = new System.Windows.Forms.Label();
            this.exec6 = new System.Windows.Forms.Label();
            this.cor6 = new System.Windows.Forms.Label();
            this.ang6 = new System.Windows.Forms.Label();
            this.label123 = new System.Windows.Forms.Label();
            this.label124 = new System.Windows.Forms.Label();
            this.label125 = new System.Windows.Forms.Label();
            this.label126 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.txtdmc_7 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label35 = new System.Windows.Forms.Label();
            this.res5 = new System.Windows.Forms.Label();
            this.exec5 = new System.Windows.Forms.Label();
            this.cor5 = new System.Windows.Forms.Label();
            this.ang5 = new System.Windows.Forms.Label();
            this.label115 = new System.Windows.Forms.Label();
            this.label116 = new System.Windows.Forms.Label();
            this.label117 = new System.Windows.Forms.Label();
            this.label118 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.txtdmc_6 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label30 = new System.Windows.Forms.Label();
            this.res4 = new System.Windows.Forms.Label();
            this.exec4 = new System.Windows.Forms.Label();
            this.cor4 = new System.Windows.Forms.Label();
            this.ang4 = new System.Windows.Forms.Label();
            this.label107 = new System.Windows.Forms.Label();
            this.label108 = new System.Windows.Forms.Label();
            this.label109 = new System.Windows.Forms.Label();
            this.label110 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.txtdmc_5 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label24 = new System.Windows.Forms.Label();
            this.res3 = new System.Windows.Forms.Label();
            this.exec3 = new System.Windows.Forms.Label();
            this.cor3 = new System.Windows.Forms.Label();
            this.ang3 = new System.Windows.Forms.Label();
            this.label99 = new System.Windows.Forms.Label();
            this.label100 = new System.Windows.Forms.Label();
            this.label101 = new System.Windows.Forms.Label();
            this.label102 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.txtdmc_4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label23 = new System.Windows.Forms.Label();
            this.res2 = new System.Windows.Forms.Label();
            this.exec2 = new System.Windows.Forms.Label();
            this.cor2 = new System.Windows.Forms.Label();
            this.ang2 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txtdmc_3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.res1 = new System.Windows.Forms.Label();
            this.exec1 = new System.Windows.Forms.Label();
            this.cor1 = new System.Windows.Forms.Label();
            this.ang1 = new System.Windows.Forms.Label();
            this.label90 = new System.Windows.Forms.Label();
            this.label92 = new System.Windows.Forms.Label();
            this.label97 = new System.Windows.Forms.Label();
            this.label98 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.txtdmc_2 = new System.Windows.Forms.Label();
            this.pnlSupport = new System.Windows.Forms.Panel();
            this.label17 = new System.Windows.Forms.Label();
            this.res0 = new System.Windows.Forms.Label();
            this.exec0 = new System.Windows.Forms.Label();
            this.cor0 = new System.Windows.Forms.Label();
            this.ang0 = new System.Windows.Forms.Label();
            this.label88 = new System.Windows.Forms.Label();
            this.label86 = new System.Windows.Forms.Label();
            this.label84 = new System.Windows.Forms.Label();
            this.label82 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtdmc_1 = new System.Windows.Forms.Label();
            this.tabPage3.SuspendLayout();
            this.panel19.SuspendLayout();
            this.pnlMachineStatus.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.conectionStatusGrid)).BeginInit();
            this.pnlMachineHealth.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmlive)).BeginInit();
            this.sfcsTab.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel11.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel13.SuspendLayout();
            this.panel14.SuspendLayout();
            this.panel15.SuspendLayout();
            this.panel16.SuspendLayout();
            this.panel17.SuspendLayout();
            this.pnlGeneral.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlSupport.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.ClearallButton);
            this.tabPage3.Controls.Add(this.panel19);
            this.tabPage3.Controls.Add(this.pnlMachineStatus);
            this.tabPage3.Controls.Add(this.panel1);
            this.tabPage3.Controls.Add(this.pnlMachineHealth);
            this.tabPage3.Controls.Add(this.Homing);
            this.tabPage3.Controls.Add(this.tabLog);
            this.tabPage3.Location = new System.Drawing.Point(4, 23);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage3.Size = new System.Drawing.Size(1016, 593);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Tag = "tabHome";
            this.tabPage3.Text = "HOME SCREEN";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // ClearallButton
            // 
            this.ClearallButton.BackColor = System.Drawing.Color.Yellow;
            this.ClearallButton.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.ClearallButton.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearallButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ClearallButton.Location = new System.Drawing.Point(732, 513);
            this.ClearallButton.Name = "ClearallButton";
            this.ClearallButton.Size = new System.Drawing.Size(165, 43);
            this.ClearallButton.TabIndex = 103;
            this.ClearallButton.Tag = "btnClearalldata";
            this.ClearallButton.Text = "Clear All Data(SFCS)";
            this.ClearallButton.UseVisualStyleBackColor = false;
            this.ClearallButton.Click += new System.EventHandler(this.ClearallButton_Click);
            // 
            // panel19
            // 
            this.panel19.BackColor = System.Drawing.Color.White;
            this.panel19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel19.Controls.Add(this.machStatus);
            this.panel19.Location = new System.Drawing.Point(664, 191);
            this.panel19.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel19.Name = "panel19";
            this.panel19.Size = new System.Drawing.Size(342, 85);
            this.panel19.TabIndex = 101;
            // 
            // machStatus
            // 
            this.machStatus.AutoSize = true;
            this.machStatus.Font = new System.Drawing.Font("Trebuchet MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.machStatus.Location = new System.Drawing.Point(54, 28);
            this.machStatus.Name = "machStatus";
            this.machStatus.Size = new System.Drawing.Size(161, 24);
            this.machStatus.TabIndex = 100;
            this.machStatus.Tag = "";
            this.machStatus.Text = "MACHINE STATUS";
            this.machStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMachineStatus
            // 
            this.pnlMachineStatus.BackColor = System.Drawing.Color.White;
            this.pnlMachineStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMachineStatus.Controls.Add(this.txtcurrentuser);
            this.pnlMachineStatus.Controls.Add(this.label41);
            this.pnlMachineStatus.Controls.Add(this.stationtxt);
            this.pnlMachineStatus.Controls.Add(this.stgtxt);
            this.pnlMachineStatus.Controls.Add(this.label72);
            this.pnlMachineStatus.Controls.Add(this.label13);
            this.pnlMachineStatus.Controls.Add(this.linetxt);
            this.pnlMachineStatus.Controls.Add(this.label76);
            this.pnlMachineStatus.Controls.Add(this.stagetxt);
            this.pnlMachineStatus.Controls.Add(this.label75);
            this.pnlMachineStatus.Controls.Add(this.label74);
            this.pnlMachineStatus.Controls.Add(this.label73);
            this.pnlMachineStatus.Controls.Add(this.label71);
            this.pnlMachineStatus.Controls.Add(this.label6);
            this.pnlMachineStatus.Controls.Add(this.label20);
            this.pnlMachineStatus.Controls.Add(this.conv1_cycleTime);
            this.pnlMachineStatus.Controls.Add(this.conv2_cycleTime);
            this.pnlMachineStatus.Controls.Add(this.txt_conv2_cyctime);
            this.pnlMachineStatus.Controls.Add(this.label19);
            this.pnlMachineStatus.Controls.Add(this.label22);
            this.pnlMachineStatus.Controls.Add(this.label18);
            this.pnlMachineStatus.Controls.Add(this.label15);
            this.pnlMachineStatus.Controls.Add(this.label12);
            this.pnlMachineStatus.Controls.Add(this.label11);
            this.pnlMachineStatus.Controls.Add(this.label10);
            this.pnlMachineStatus.Controls.Add(this.label5);
            this.pnlMachineStatus.Controls.Add(this.txtMachineMode);
            this.pnlMachineStatus.Controls.Add(this.label4);
            this.pnlMachineStatus.Controls.Add(this.label7);
            this.pnlMachineStatus.Controls.Add(this.txtUph);
            this.pnlMachineStatus.Controls.Add(this.label8);
            this.pnlMachineStatus.Controls.Add(this.txtOverallcnt);
            this.pnlMachineStatus.Controls.Add(this.txtFailcnt);
            this.pnlMachineStatus.Controls.Add(this.txtPasscnt);
            this.pnlMachineStatus.Controls.Add(this.txt_conv_cyctime);
            this.pnlMachineStatus.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.pnlMachineStatus.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMachineStatus.Location = new System.Drawing.Point(256, 15);
            this.pnlMachineStatus.Name = "pnlMachineStatus";
            this.pnlMachineStatus.Size = new System.Drawing.Size(403, 261);
            this.pnlMachineStatus.TabIndex = 99;
            // 
            // txtcurrentuser
            // 
            this.txtcurrentuser.AutoSize = true;
            this.txtcurrentuser.BackColor = System.Drawing.Color.Transparent;
            this.txtcurrentuser.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcurrentuser.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txtcurrentuser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtcurrentuser.Location = new System.Drawing.Point(135, 233);
            this.txtcurrentuser.Name = "txtcurrentuser";
            this.txtcurrentuser.Size = new System.Drawing.Size(26, 14);
            this.txtcurrentuser.TabIndex = 166;
            this.txtcurrentuser.Text = "NA";
            // 
            // label41
            // 
            this.label41.BackColor = System.Drawing.Color.Transparent;
            this.label41.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label41.Location = new System.Drawing.Point(114, 227);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(14, 20);
            this.label41.TabIndex = 165;
            this.label41.Text = ":";
            this.label41.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stationtxt
            // 
            this.stationtxt.BackColor = System.Drawing.Color.White;
            this.stationtxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stationtxt.Cursor = System.Windows.Forms.Cursors.Default;
            this.stationtxt.Enabled = false;
            this.stationtxt.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stationtxt.Location = new System.Drawing.Point(138, 202);
            this.stationtxt.Name = "stationtxt";
            this.stationtxt.ReadOnly = true;
            this.stationtxt.Size = new System.Drawing.Size(123, 14);
            this.stationtxt.TabIndex = 163;
            this.stationtxt.Text = "NA";
            // 
            // stgtxt
            // 
            this.stgtxt.BackColor = System.Drawing.Color.White;
            this.stgtxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stgtxt.Cursor = System.Windows.Forms.Cursors.Default;
            this.stgtxt.Enabled = false;
            this.stgtxt.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stgtxt.Location = new System.Drawing.Point(315, 172);
            this.stgtxt.Name = "stgtxt";
            this.stgtxt.ReadOnly = true;
            this.stgtxt.Size = new System.Drawing.Size(123, 14);
            this.stgtxt.TabIndex = 162;
            this.stgtxt.Text = "NA";
            // 
            // label72
            // 
            this.label72.BackColor = System.Drawing.Color.Transparent;
            this.label72.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label72.Location = new System.Drawing.Point(223, 167);
            this.label72.Name = "label72";
            this.label72.Size = new System.Drawing.Size(56, 20);
            this.label72.TabIndex = 155;
            this.label72.Tag = "lblStage";
            this.label72.Text = "Stage";
            this.label72.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(8, 228);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(111, 24);
            this.label13.TabIndex = 164;
            this.label13.Tag = "lblCurrentUser";
            this.label13.Text = "Current User";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // linetxt
            // 
            this.linetxt.BackColor = System.Drawing.Color.White;
            this.linetxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.linetxt.Cursor = System.Windows.Forms.Cursors.Default;
            this.linetxt.Enabled = false;
            this.linetxt.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linetxt.Location = new System.Drawing.Point(138, 172);
            this.linetxt.Name = "linetxt";
            this.linetxt.ReadOnly = true;
            this.linetxt.Size = new System.Drawing.Size(123, 14);
            this.linetxt.TabIndex = 161;
            this.linetxt.Text = "NA";
            // 
            // label76
            // 
            this.label76.BackColor = System.Drawing.Color.Transparent;
            this.label76.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label76.Location = new System.Drawing.Point(295, 167);
            this.label76.Name = "label76";
            this.label76.Size = new System.Drawing.Size(14, 20);
            this.label76.TabIndex = 159;
            this.label76.Text = ":";
            this.label76.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stagetxt
            // 
            this.stagetxt.BackColor = System.Drawing.Color.Transparent;
            this.stagetxt.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stagetxt.Location = new System.Drawing.Point(312, 167);
            this.stagetxt.Name = "stagetxt";
            this.stagetxt.Size = new System.Drawing.Size(83, 20);
            this.stagetxt.TabIndex = 160;
            this.stagetxt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label75
            // 
            this.label75.BackColor = System.Drawing.Color.Transparent;
            this.label75.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label75.Location = new System.Drawing.Point(114, 197);
            this.label75.Name = "label75";
            this.label75.Size = new System.Drawing.Size(14, 20);
            this.label75.TabIndex = 158;
            this.label75.Text = ":";
            this.label75.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label74
            // 
            this.label74.BackColor = System.Drawing.Color.Transparent;
            this.label74.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label74.Location = new System.Drawing.Point(114, 167);
            this.label74.Name = "label74";
            this.label74.Size = new System.Drawing.Size(14, 20);
            this.label74.TabIndex = 157;
            this.label74.Text = ":";
            this.label74.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label73
            // 
            this.label73.BackColor = System.Drawing.Color.Transparent;
            this.label73.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label73.Location = new System.Drawing.Point(8, 197);
            this.label73.Name = "label73";
            this.label73.Size = new System.Drawing.Size(111, 20);
            this.label73.TabIndex = 156;
            this.label73.Tag = "lblStationName";
            this.label73.Text = "Station Name";
            this.label73.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label71
            // 
            this.label71.BackColor = System.Drawing.Color.Transparent;
            this.label71.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label71.Location = new System.Drawing.Point(8, 167);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(100, 20);
            this.label71.TabIndex = 154;
            this.label71.Tag = "lbllineno";
            this.label71.Text = "Line No.";
            this.label71.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(297, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(14, 20);
            this.label6.TabIndex = 141;
            this.label6.Text = ":";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(297, 108);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(14, 20);
            this.label20.TabIndex = 138;
            this.label20.Text = ":";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // conv1_cycleTime
            // 
            this.conv1_cycleTime.BackColor = System.Drawing.Color.Transparent;
            this.conv1_cycleTime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.conv1_cycleTime.Location = new System.Drawing.Point(214, 105);
            this.conv1_cycleTime.Name = "conv1_cycleTime";
            this.conv1_cycleTime.Size = new System.Drawing.Size(92, 23);
            this.conv1_cycleTime.TabIndex = 137;
            this.conv1_cycleTime.Tag = "lblConv1CT";
            this.conv1_cycleTime.Text = "Conv1 CT";
            this.conv1_cycleTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // conv2_cycleTime
            // 
            this.conv2_cycleTime.BackColor = System.Drawing.Color.Transparent;
            this.conv2_cycleTime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.conv2_cycleTime.Location = new System.Drawing.Point(214, 75);
            this.conv2_cycleTime.Name = "conv2_cycleTime";
            this.conv2_cycleTime.Size = new System.Drawing.Size(86, 23);
            this.conv2_cycleTime.TabIndex = 140;
            this.conv2_cycleTime.Tag = "lblConv2CT";
            this.conv2_cycleTime.Text = "Conv2 CT";
            this.conv2_cycleTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_conv2_cyctime
            // 
            this.txt_conv2_cyctime.BackColor = System.Drawing.Color.White;
            this.txt_conv2_cyctime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_conv2_cyctime.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_conv2_cyctime.Enabled = false;
            this.txt_conv2_cyctime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_conv2_cyctime.Location = new System.Drawing.Point(348, 83);
            this.txt_conv2_cyctime.Name = "txt_conv2_cyctime";
            this.txt_conv2_cyctime.ReadOnly = true;
            this.txt_conv2_cyctime.Size = new System.Drawing.Size(123, 15);
            this.txt_conv2_cyctime.TabIndex = 139;
            this.txt_conv2_cyctime.Text = "0";
            this.txt_conv2_cyctime.WordWrap = false;
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(114, 44);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(14, 20);
            this.label19.TabIndex = 117;
            this.label19.Text = ":";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.Transparent;
            this.label22.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(8, 44);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(111, 20);
            this.label22.TabIndex = 116;
            this.label22.Tag = "lblMachineMode";
            this.label22.Text = "Machine Mode";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(297, 47);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(14, 20);
            this.label18.TabIndex = 115;
            this.label18.Text = ":";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(114, 137);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(14, 20);
            this.label15.TabIndex = 113;
            this.label15.Text = ":";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(114, 104);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(14, 20);
            this.label12.TabIndex = 111;
            this.label12.Text = ":";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(114, 74);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(14, 20);
            this.label11.TabIndex = 110;
            this.label11.Text = ":";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(214, 47);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 20);
            this.label10.TabIndex = 109;
            this.label10.Tag = "lblUPH";
            this.label10.Text = "UPH";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(8, 137);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 20);
            this.label5.TabIndex = 97;
            this.label5.Tag = "lblOverallCount";
            this.label5.Text = "Overall Count";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMachineMode
            // 
            this.txtMachineMode.BackColor = System.Drawing.Color.White;
            this.txtMachineMode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMachineMode.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtMachineMode.Enabled = false;
            this.txtMachineMode.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMachineMode.Location = new System.Drawing.Point(138, 49);
            this.txtMachineMode.Name = "txtMachineMode";
            this.txtMachineMode.ReadOnly = true;
            this.txtMachineMode.Size = new System.Drawing.Size(123, 15);
            this.txtMachineMode.TabIndex = 107;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(83, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 18);
            this.label4.TabIndex = 99;
            this.label4.Tag = "lblMachineStatus";
            this.label4.Text = "MACHINE STATUS";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(8, 106);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 18);
            this.label7.TabIndex = 95;
            this.label7.Tag = "lblFailCount";
            this.label7.Text = "Fail Count";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUph
            // 
            this.txtUph.BackColor = System.Drawing.Color.White;
            this.txtUph.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUph.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtUph.Enabled = false;
            this.txtUph.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUph.Location = new System.Drawing.Point(348, 52);
            this.txtUph.Name = "txtUph";
            this.txtUph.ReadOnly = true;
            this.txtUph.Size = new System.Drawing.Size(123, 15);
            this.txtUph.TabIndex = 98;
            this.txtUph.Text = "0";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(8, 74);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 20);
            this.label8.TabIndex = 94;
            this.label8.Tag = "lblPassCount";
            this.label8.Text = "Pass Count";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtOverallcnt
            // 
            this.txtOverallcnt.BackColor = System.Drawing.Color.White;
            this.txtOverallcnt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOverallcnt.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtOverallcnt.Enabled = false;
            this.txtOverallcnt.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOverallcnt.Location = new System.Drawing.Point(138, 142);
            this.txtOverallcnt.Name = "txtOverallcnt";
            this.txtOverallcnt.ReadOnly = true;
            this.txtOverallcnt.Size = new System.Drawing.Size(123, 15);
            this.txtOverallcnt.TabIndex = 95;
            this.txtOverallcnt.Text = "0";
            // 
            // txtFailcnt
            // 
            this.txtFailcnt.BackColor = System.Drawing.Color.White;
            this.txtFailcnt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFailcnt.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtFailcnt.Enabled = false;
            this.txtFailcnt.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFailcnt.Location = new System.Drawing.Point(138, 109);
            this.txtFailcnt.Name = "txtFailcnt";
            this.txtFailcnt.ReadOnly = true;
            this.txtFailcnt.Size = new System.Drawing.Size(123, 15);
            this.txtFailcnt.TabIndex = 94;
            this.txtFailcnt.Text = "0";
            // 
            // txtPasscnt
            // 
            this.txtPasscnt.BackColor = System.Drawing.Color.White;
            this.txtPasscnt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPasscnt.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtPasscnt.Enabled = false;
            this.txtPasscnt.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPasscnt.Location = new System.Drawing.Point(138, 79);
            this.txtPasscnt.Name = "txtPasscnt";
            this.txtPasscnt.ReadOnly = true;
            this.txtPasscnt.Size = new System.Drawing.Size(45, 15);
            this.txtPasscnt.TabIndex = 36;
            this.txtPasscnt.Text = "0";
            // 
            // txt_conv_cyctime
            // 
            this.txt_conv_cyctime.BackColor = System.Drawing.Color.White;
            this.txt_conv_cyctime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_conv_cyctime.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_conv_cyctime.Enabled = false;
            this.txt_conv_cyctime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_conv_cyctime.Location = new System.Drawing.Point(348, 113);
            this.txt_conv_cyctime.Name = "txt_conv_cyctime";
            this.txt_conv_cyctime.ReadOnly = true;
            this.txt_conv_cyctime.Size = new System.Drawing.Size(123, 15);
            this.txt_conv_cyctime.TabIndex = 136;
            this.txt_conv_cyctime.Text = "0";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.conectionStatusGrid);
            this.panel1.Location = new System.Drawing.Point(664, 16);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(352, 173);
            this.panel1.TabIndex = 98;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(64, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 18);
            this.label1.TabIndex = 100;
            this.label1.Tag = "lblConnectionStatus";
            this.label1.Text = "CONNECTION STATUS";
            // 
            // conectionStatusGrid
            // 
            this.conectionStatusGrid.AllowUserToAddRows = false;
            this.conectionStatusGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.conectionStatusGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.conectionStatusGrid.Location = new System.Drawing.Point(3, 37);
            this.conectionStatusGrid.Name = "conectionStatusGrid";
            this.conectionStatusGrid.ReadOnly = true;
            this.conectionStatusGrid.RowHeadersWidth = 51;
            this.conectionStatusGrid.Size = new System.Drawing.Size(338, 131);
            this.conectionStatusGrid.TabIndex = 98;
            // 
            // pnlMachineHealth
            // 
            this.pnlMachineHealth.BackColor = System.Drawing.Color.White;
            this.pnlMachineHealth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMachineHealth.Controls.Add(this.label40);
            this.pnlMachineHealth.Controls.Add(this.label39);
            this.pnlMachineHealth.Controls.Add(this.label38);
            this.pnlMachineHealth.Controls.Add(this.label37);
            this.pnlMachineHealth.Controls.Add(this.button3);
            this.pnlMachineHealth.Controls.Add(this.label2);
            this.pnlMachineHealth.Controls.Add(this.linkLabel2);
            this.pnlMachineHealth.Controls.Add(this.lblShift);
            this.pnlMachineHealth.Controls.Add(this.label3);
            this.pnlMachineHealth.Controls.Add(this.button12);
            this.pnlMachineHealth.Controls.Add(this.button13);
            this.pnlMachineHealth.Controls.Add(this.button14);
            this.pnlMachineHealth.Controls.Add(this.lblTotaltime);
            this.pnlMachineHealth.Controls.Add(this.lblIdletime);
            this.pnlMachineHealth.Controls.Add(this.lblDowntime);
            this.pnlMachineHealth.Controls.Add(this.lblRunTime);
            this.pnlMachineHealth.Controls.Add(this.label26);
            this.pnlMachineHealth.Controls.Add(this.label27);
            this.pnlMachineHealth.Controls.Add(this.label28);
            this.pnlMachineHealth.Controls.Add(this.label29);
            this.pnlMachineHealth.Location = new System.Drawing.Point(7, 13);
            this.pnlMachineHealth.Name = "pnlMachineHealth";
            this.pnlMachineHealth.Size = new System.Drawing.Size(243, 263);
            this.pnlMachineHealth.TabIndex = 95;
            // 
            // label40
            // 
            this.label40.BackColor = System.Drawing.Color.Transparent;
            this.label40.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label40.Location = new System.Drawing.Point(129, 234);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(11, 20);
            this.label40.TabIndex = 97;
            this.label40.Text = ":";
            this.label40.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label39
            // 
            this.label39.BackColor = System.Drawing.Color.Transparent;
            this.label39.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.Location = new System.Drawing.Point(129, 184);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(11, 20);
            this.label39.TabIndex = 96;
            this.label39.Text = ":";
            this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.Color.Transparent;
            this.label38.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label38.Location = new System.Drawing.Point(129, 89);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(11, 20);
            this.label38.TabIndex = 95;
            this.label38.Text = ":";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label37
            // 
            this.label37.BackColor = System.Drawing.Color.Transparent;
            this.label37.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.Location = new System.Drawing.Point(129, 137);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(11, 20);
            this.label37.TabIndex = 94;
            this.label37.Text = ":";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Blue;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(12, 232);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(21, 23);
            this.button3.TabIndex = 89;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(32, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 18);
            this.label2.TabIndex = 93;
            this.label2.Tag = "lblMachineHealth";
            this.label2.Text = "MACHINE HEALTH";
            // 
            // linkLabel2
            // 
            this.linkLabel2.Location = new System.Drawing.Point(0, 0);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(99, 23);
            this.linkLabel2.TabIndex = 0;
            // 
            // lblShift
            // 
            this.lblShift.AutoSize = true;
            this.lblShift.BackColor = System.Drawing.Color.Transparent;
            this.lblShift.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShift.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShift.Location = new System.Drawing.Point(105, 51);
            this.lblShift.Name = "lblShift";
            this.lblShift.Size = new System.Drawing.Size(16, 14);
            this.lblShift.TabIndex = 90;
            this.lblShift.Text = "A";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Location = new System.Drawing.Point(10, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 89;
            this.label3.Tag = "lblCurrentShift";
            this.label3.Text = "Current Shift";
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.Color.Yellow;
            this.button12.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button12.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button12.Location = new System.Drawing.Point(12, 185);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(21, 23);
            this.button12.TabIndex = 88;
            this.button12.UseVisualStyleBackColor = false;
            // 
            // button13
            // 
            this.button13.BackColor = System.Drawing.Color.Red;
            this.button13.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button13.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button13.Location = new System.Drawing.Point(12, 136);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(21, 23);
            this.button13.TabIndex = 86;
            this.button13.UseVisualStyleBackColor = false;
            // 
            // button14
            // 
            this.button14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button14.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button14.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button14.Location = new System.Drawing.Point(12, 88);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(21, 23);
            this.button14.TabIndex = 85;
            this.button14.UseVisualStyleBackColor = false;
            // 
            // lblTotaltime
            // 
            this.lblTotaltime.BackColor = System.Drawing.Color.Transparent;
            this.lblTotaltime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotaltime.Location = new System.Drawing.Point(144, 238);
            this.lblTotaltime.Name = "lblTotaltime";
            this.lblTotaltime.Size = new System.Drawing.Size(93, 18);
            this.lblTotaltime.TabIndex = 37;
            this.lblTotaltime.Text = "0";
            // 
            // lblIdletime
            // 
            this.lblIdletime.BackColor = System.Drawing.Color.Transparent;
            this.lblIdletime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdletime.Location = new System.Drawing.Point(144, 188);
            this.lblIdletime.Name = "lblIdletime";
            this.lblIdletime.Size = new System.Drawing.Size(93, 18);
            this.lblIdletime.TabIndex = 36;
            this.lblIdletime.Text = "0";
            // 
            // lblDowntime
            // 
            this.lblDowntime.BackColor = System.Drawing.Color.Transparent;
            this.lblDowntime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDowntime.Location = new System.Drawing.Point(145, 141);
            this.lblDowntime.Name = "lblDowntime";
            this.lblDowntime.Size = new System.Drawing.Size(93, 18);
            this.lblDowntime.TabIndex = 34;
            this.lblDowntime.Text = "0";
            // 
            // lblRunTime
            // 
            this.lblRunTime.BackColor = System.Drawing.Color.Transparent;
            this.lblRunTime.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRunTime.Location = new System.Drawing.Point(145, 93);
            this.lblRunTime.Name = "lblRunTime";
            this.lblRunTime.Size = new System.Drawing.Size(93, 18);
            this.lblRunTime.TabIndex = 33;
            this.lblRunTime.Text = "0";
            // 
            // label26
            // 
            this.label26.BackColor = System.Drawing.Color.Transparent;
            this.label26.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(38, 234);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(111, 20);
            this.label26.TabIndex = 32;
            this.label26.Tag = "lblTotalTime";
            this.label26.Text = "Total Time   ";
            this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label27
            // 
            this.label27.BackColor = System.Drawing.Color.Transparent;
            this.label27.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(38, 188);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(104, 16);
            this.label27.TabIndex = 31;
            this.label27.Tag = "lblIdleTime";
            this.label27.Text = "Idle Time    ";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label28
            // 
            this.label28.BackColor = System.Drawing.Color.Transparent;
            this.label28.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(38, 139);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(105, 18);
            this.label28.TabIndex = 29;
            this.label28.Tag = "lblDownTime";
            this.label28.Text = "Down Time  ";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label29
            // 
            this.label29.BackColor = System.Drawing.Color.Transparent;
            this.label29.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(38, 89);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(103, 20);
            this.label29.TabIndex = 28;
            this.label29.Tag = "lblRunTime";
            this.label29.Text = "Run Time    ";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Homing
            // 
            this.Homing.BackColor = System.Drawing.Color.Yellow;
            this.Homing.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Homing.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Homing.Location = new System.Drawing.Point(732, 440);
            this.Homing.Name = "Homing";
            this.Homing.Size = new System.Drawing.Size(165, 43);
            this.Homing.TabIndex = 94;
            this.Homing.Tag = "btnSystemReset";
            this.Homing.Text = "System Reset / Homing";
            this.Homing.UseVisualStyleBackColor = false;
            this.Homing.Click += new System.EventHandler(this.Homing_Click);
            // 
            // tabLog
            // 
            this.tabLog.Controls.Add(this.tabPage1);
            this.tabLog.Controls.Add(this.tabPage2);
            this.tabLog.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabLog.Location = new System.Drawing.Point(7, 282);
            this.tabLog.Name = "tabLog";
            this.tabLog.SelectedIndex = 0;
            this.tabLog.Size = new System.Drawing.Size(652, 303);
            this.tabLog.TabIndex = 46;
            this.tabLog.Tag = "tabRunninglog";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lstRunningLog);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(644, 274);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Tag = "tabRunninglog";
            this.tabPage1.Text = "Running Log";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lstRunningLog
            // 
            this.lstRunningLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstRunningLog.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRunningLog.FormattingEnabled = true;
            this.lstRunningLog.ItemHeight = 16;
            this.lstRunningLog.Location = new System.Drawing.Point(3, 3);
            this.lstRunningLog.Name = "lstRunningLog";
            this.lstRunningLog.Size = new System.Drawing.Size(638, 268);
            this.lstRunningLog.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvAlarmlive);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(644, 274);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Tag = "tabAlarm";
            this.tabPage2.Text = "Alarm";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvAlarmlive
            // 
            this.dgvAlarmlive.AllowUserToAddRows = false;
            this.dgvAlarmlive.BackgroundColor = System.Drawing.Color.Red;
            this.dgvAlarmlive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlarmlive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAlarmlive.Location = new System.Drawing.Point(3, 3);
            this.dgvAlarmlive.Name = "dgvAlarmlive";
            this.dgvAlarmlive.ReadOnly = true;
            this.dgvAlarmlive.RowHeadersWidth = 51;
            this.dgvAlarmlive.Size = new System.Drawing.Size(638, 268);
            this.dgvAlarmlive.TabIndex = 51;
            // 
            // sfcsTab
            // 
            this.sfcsTab.Controls.Add(this.tabPage3);
            this.sfcsTab.Controls.Add(this.tabPage4);
            this.sfcsTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sfcsTab.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sfcsTab.Location = new System.Drawing.Point(0, 0);
            this.sfcsTab.Margin = new System.Windows.Forms.Padding(2);
            this.sfcsTab.Name = "sfcsTab";
            this.sfcsTab.SelectedIndex = 0;
            this.sfcsTab.Size = new System.Drawing.Size(1024, 620);
            this.sfcsTab.TabIndex = 60;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.label14);
            this.tabPage4.Controls.Add(this.label9);
            this.tabPage4.Controls.Add(this.panel9);
            this.tabPage4.Controls.Add(this.pnlGeneral);
            this.tabPage4.Location = new System.Drawing.Point(4, 23);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage4.Size = new System.Drawing.Size(1016, 593);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Tag = "tabMachineDetails";
            this.tabPage4.Text = "MACHINE DETAILS";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(647, 23);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(241, 23);
            this.label14.TabIndex = 72;
            this.label14.Tag = "lblGVS";
            this.label14.Text = "GRADE VERYFYING STATUS";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(161, 23);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(223, 23);
            this.label9.TabIndex = 70;
            this.label9.Tag = "lblLMS";
            this.label9.Text = "LASER MARKING STATUS";
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.Gainsboro;
            this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel9.Controls.Add(this.cnv2ct);
            this.panel9.Controls.Add(this.grd_mo);
            this.panel9.Controls.Add(this.label111);
            this.panel9.Controls.Add(this.label48);
            this.panel9.Controls.Add(this.grd_usn);
            this.panel9.Controls.Add(this.label50);
            this.panel9.Controls.Add(this.panel10);
            this.panel9.Controls.Add(this.panel11);
            this.panel9.Controls.Add(this.panel12);
            this.panel9.Controls.Add(this.panel13);
            this.panel9.Controls.Add(this.panel14);
            this.panel9.Controls.Add(this.panel15);
            this.panel9.Controls.Add(this.panel16);
            this.panel9.Controls.Add(this.panel17);
            this.panel9.Location = new System.Drawing.Point(524, 49);
            this.panel9.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(476, 521);
            this.panel9.TabIndex = 71;
            // 
            // cnv2ct
            // 
            this.cnv2ct.AutoSize = true;
            this.cnv2ct.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cnv2ct.Location = new System.Drawing.Point(420, 41);
            this.cnv2ct.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cnv2ct.Name = "cnv2ct";
            this.cnv2ct.Size = new System.Drawing.Size(28, 16);
            this.cnv2ct.TabIndex = 70;
            this.cnv2ct.Text = "0 s";
            // 
            // grd_mo
            // 
            this.grd_mo.AutoSize = true;
            this.grd_mo.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_mo.Location = new System.Drawing.Point(267, 33);
            this.grd_mo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_mo.Name = "grd_mo";
            this.grd_mo.Size = new System.Drawing.Size(20, 12);
            this.grd_mo.TabIndex = 66;
            this.grd_mo.Text = "NA";
            // 
            // label111
            // 
            this.label111.AutoSize = true;
            this.label111.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label111.Location = new System.Drawing.Point(314, 41);
            this.label111.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label111.Name = "label111";
            this.label111.Size = new System.Drawing.Size(91, 16);
            this.label111.TabIndex = 69;
            this.label111.Tag = "lblCycletimeHm";
            this.label111.Text = "CycleTime :";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label48.Location = new System.Drawing.Point(146, 33);
            this.label48.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(108, 12);
            this.label48.TabIndex = 65;
            this.label48.Tag = "lblMoNumber";
            this.label48.Text = "MO Number              :";
            // 
            // grd_usn
            // 
            this.grd_usn.AutoSize = true;
            this.grd_usn.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_usn.Location = new System.Drawing.Point(267, 12);
            this.grd_usn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_usn.Name = "grd_usn";
            this.grd_usn.Size = new System.Drawing.Size(20, 12);
            this.grd_usn.TabIndex = 64;
            this.grd_usn.Text = "NA";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label50.Location = new System.Drawing.Point(146, 12);
            this.label50.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(108, 12);
            this.label50.TabIndex = 43;
            this.label50.Tag = "lblUnitSerNo";
            this.label50.Text = "Unit Serial Number  :";
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.White;
            this.panel10.Controls.Add(this.label104);
            this.panel10.Controls.Add(this.label89);
            this.panel10.Controls.Add(this.rd_8);
            this.panel10.Controls.Add(this.label70);
            this.panel10.Controls.Add(this.label62);
            this.panel10.Controls.Add(this.grd_res_8);
            this.panel10.Controls.Add(this.grddmc_8);
            this.panel10.Location = new System.Drawing.Point(243, 404);
            this.panel10.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(209, 103);
            this.panel10.TabIndex = 63;
            // 
            // label104
            // 
            this.label104.AutoSize = true;
            this.label104.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label104.Location = new System.Drawing.Point(158, 86);
            this.label104.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label104.Name = "label104";
            this.label104.Size = new System.Drawing.Size(46, 12);
            this.label104.TabIndex = 63;
            this.label104.Tag = "lblCavity8";
            this.label104.Text = "Cavity 8";
            // 
            // label89
            // 
            this.label89.AutoSize = true;
            this.label89.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label89.Location = new System.Drawing.Point(11, 29);
            this.label89.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label89.Name = "label89";
            this.label89.Size = new System.Drawing.Size(36, 12);
            this.label89.TabIndex = 63;
            this.label89.Tag = "lblData";
            this.label89.Text = "Data :";
            // 
            // rd_8
            // 
            this.rd_8.AutoSize = true;
            this.rd_8.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_8.Location = new System.Drawing.Point(61, 29);
            this.rd_8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_8.Name = "rd_8";
            this.rd_8.Size = new System.Drawing.Size(20, 12);
            this.rd_8.TabIndex = 62;
            this.rd_8.Text = "NA";
            // 
            // label70
            // 
            this.label70.AutoSize = true;
            this.label70.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label70.Location = new System.Drawing.Point(11, 45);
            this.label70.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label70.Name = "label70";
            this.label70.Size = new System.Drawing.Size(44, 12);
            this.label70.TabIndex = 57;
            this.label70.Tag = "lblGrade";
            this.label70.Text = "Grade  :";
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label62.Location = new System.Drawing.Point(11, 9);
            this.label62.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(34, 12);
            this.label62.TabIndex = 57;
            this.label62.Text = "S/N  :";
            // 
            // grd_res_8
            // 
            this.grd_res_8.AutoSize = true;
            this.grd_res_8.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_8.Location = new System.Drawing.Point(62, 45);
            this.grd_res_8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_8.Name = "grd_res_8";
            this.grd_res_8.Size = new System.Drawing.Size(13, 12);
            this.grd_res_8.TabIndex = 42;
            this.grd_res_8.Text = "--";
            // 
            // grddmc_8
            // 
            this.grddmc_8.AutoSize = true;
            this.grddmc_8.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_8.Location = new System.Drawing.Point(62, 9);
            this.grddmc_8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_8.Name = "grddmc_8";
            this.grddmc_8.Size = new System.Drawing.Size(20, 12);
            this.grddmc_8.TabIndex = 40;
            this.grddmc_8.Text = "NA";
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.White;
            this.panel11.Controls.Add(this.label103);
            this.panel11.Controls.Add(this.label87);
            this.panel11.Controls.Add(this.rd_7);
            this.panel11.Controls.Add(this.label66);
            this.panel11.Controls.Add(this.label58);
            this.panel11.Controls.Add(this.grd_res_7);
            this.panel11.Controls.Add(this.grddmc_7);
            this.panel11.Location = new System.Drawing.Point(5, 404);
            this.panel11.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(209, 103);
            this.panel11.TabIndex = 62;
            // 
            // label103
            // 
            this.label103.AutoSize = true;
            this.label103.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label103.Location = new System.Drawing.Point(158, 86);
            this.label103.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label103.Name = "label103";
            this.label103.Size = new System.Drawing.Size(46, 12);
            this.label103.TabIndex = 62;
            this.label103.Tag = "lblCavity7";
            this.label103.Text = "Cavity 7";
            // 
            // label87
            // 
            this.label87.AutoSize = true;
            this.label87.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label87.Location = new System.Drawing.Point(11, 29);
            this.label87.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label87.Name = "label87";
            this.label87.Size = new System.Drawing.Size(36, 12);
            this.label87.TabIndex = 61;
            this.label87.Tag = "lblData";
            this.label87.Text = "Data :";
            // 
            // rd_7
            // 
            this.rd_7.AutoSize = true;
            this.rd_7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_7.Location = new System.Drawing.Point(61, 29);
            this.rd_7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_7.Name = "rd_7";
            this.rd_7.Size = new System.Drawing.Size(20, 12);
            this.rd_7.TabIndex = 60;
            this.rd_7.Text = "NA";
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label66.Location = new System.Drawing.Point(11, 45);
            this.label66.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(44, 12);
            this.label66.TabIndex = 53;
            this.label66.Tag = "lblGrade";
            this.label66.Text = "Grade  :";
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label58.Location = new System.Drawing.Point(11, 9);
            this.label58.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(34, 12);
            this.label58.TabIndex = 53;
            this.label58.Text = "S/N  :";
            // 
            // grd_res_7
            // 
            this.grd_res_7.AutoSize = true;
            this.grd_res_7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_7.Location = new System.Drawing.Point(61, 45);
            this.grd_res_7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_7.Name = "grd_res_7";
            this.grd_res_7.Size = new System.Drawing.Size(13, 12);
            this.grd_res_7.TabIndex = 42;
            this.grd_res_7.Text = "--";
            // 
            // grddmc_7
            // 
            this.grddmc_7.AutoSize = true;
            this.grddmc_7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_7.Location = new System.Drawing.Point(61, 9);
            this.grddmc_7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_7.Name = "grddmc_7";
            this.grddmc_7.Size = new System.Drawing.Size(20, 12);
            this.grddmc_7.TabIndex = 40;
            this.grddmc_7.Text = "NA";
            // 
            // panel12
            // 
            this.panel12.BackColor = System.Drawing.Color.White;
            this.panel12.Controls.Add(this.label96);
            this.panel12.Controls.Add(this.label85);
            this.panel12.Controls.Add(this.rd_6);
            this.panel12.Controls.Add(this.label69);
            this.panel12.Controls.Add(this.label61);
            this.panel12.Controls.Add(this.grd_res_6);
            this.panel12.Controls.Add(this.grddmc_6);
            this.panel12.Location = new System.Drawing.Point(243, 292);
            this.panel12.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(209, 103);
            this.panel12.TabIndex = 62;
            // 
            // label96
            // 
            this.label96.AutoSize = true;
            this.label96.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label96.Location = new System.Drawing.Point(158, 86);
            this.label96.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label96.Name = "label96";
            this.label96.Size = new System.Drawing.Size(46, 12);
            this.label96.TabIndex = 61;
            this.label96.Tag = "lblCavity6";
            this.label96.Text = "Cavity 6";
            // 
            // label85
            // 
            this.label85.AutoSize = true;
            this.label85.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label85.Location = new System.Drawing.Point(11, 29);
            this.label85.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label85.Name = "label85";
            this.label85.Size = new System.Drawing.Size(36, 12);
            this.label85.TabIndex = 59;
            this.label85.Tag = "lblData";
            this.label85.Text = "Data :";
            // 
            // rd_6
            // 
            this.rd_6.AutoSize = true;
            this.rd_6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_6.Location = new System.Drawing.Point(61, 29);
            this.rd_6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_6.Name = "rd_6";
            this.rd_6.Size = new System.Drawing.Size(20, 12);
            this.rd_6.TabIndex = 58;
            this.rd_6.Text = "NA";
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label69.Location = new System.Drawing.Point(11, 46);
            this.label69.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(44, 12);
            this.label69.TabIndex = 56;
            this.label69.Tag = "lblGrade";
            this.label69.Text = "Grade  :";
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label61.Location = new System.Drawing.Point(11, 9);
            this.label61.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(34, 12);
            this.label61.TabIndex = 56;
            this.label61.Text = "S/N  :";
            // 
            // grd_res_6
            // 
            this.grd_res_6.AutoSize = true;
            this.grd_res_6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_6.Location = new System.Drawing.Point(62, 46);
            this.grd_res_6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_6.Name = "grd_res_6";
            this.grd_res_6.Size = new System.Drawing.Size(13, 12);
            this.grd_res_6.TabIndex = 42;
            this.grd_res_6.Text = "--";
            // 
            // grddmc_6
            // 
            this.grddmc_6.AutoSize = true;
            this.grddmc_6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_6.Location = new System.Drawing.Point(62, 9);
            this.grddmc_6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_6.Name = "grddmc_6";
            this.grddmc_6.Size = new System.Drawing.Size(20, 12);
            this.grddmc_6.TabIndex = 40;
            this.grddmc_6.Text = "NA";
            // 
            // panel13
            // 
            this.panel13.BackColor = System.Drawing.Color.White;
            this.panel13.Controls.Add(this.label95);
            this.panel13.Controls.Add(this.label83);
            this.panel13.Controls.Add(this.rd_5);
            this.panel13.Controls.Add(this.label65);
            this.panel13.Controls.Add(this.label57);
            this.panel13.Controls.Add(this.grd_res_5);
            this.panel13.Controls.Add(this.grddmc_5);
            this.panel13.Location = new System.Drawing.Point(5, 292);
            this.panel13.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(209, 103);
            this.panel13.TabIndex = 61;
            // 
            // label95
            // 
            this.label95.AutoSize = true;
            this.label95.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label95.Location = new System.Drawing.Point(158, 86);
            this.label95.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label95.Name = "label95";
            this.label95.Size = new System.Drawing.Size(46, 12);
            this.label95.TabIndex = 60;
            this.label95.Tag = "lblCavity5";
            this.label95.Text = "Cavity 5";
            // 
            // label83
            // 
            this.label83.AutoSize = true;
            this.label83.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label83.Location = new System.Drawing.Point(11, 29);
            this.label83.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label83.Name = "label83";
            this.label83.Size = new System.Drawing.Size(36, 12);
            this.label83.TabIndex = 57;
            this.label83.Tag = "lblData";
            this.label83.Text = "Data :";
            // 
            // rd_5
            // 
            this.rd_5.AutoSize = true;
            this.rd_5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_5.Location = new System.Drawing.Point(61, 29);
            this.rd_5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_5.Name = "rd_5";
            this.rd_5.Size = new System.Drawing.Size(20, 12);
            this.rd_5.TabIndex = 56;
            this.rd_5.Text = "NA";
            // 
            // label65
            // 
            this.label65.AutoSize = true;
            this.label65.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label65.Location = new System.Drawing.Point(11, 46);
            this.label65.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(44, 12);
            this.label65.TabIndex = 52;
            this.label65.Tag = "lblGrade";
            this.label65.Text = "Grade  :";
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label57.Location = new System.Drawing.Point(11, 9);
            this.label57.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(34, 12);
            this.label57.TabIndex = 52;
            this.label57.Text = "S/N  :";
            // 
            // grd_res_5
            // 
            this.grd_res_5.AutoSize = true;
            this.grd_res_5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_5.Location = new System.Drawing.Point(61, 46);
            this.grd_res_5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_5.Name = "grd_res_5";
            this.grd_res_5.Size = new System.Drawing.Size(13, 12);
            this.grd_res_5.TabIndex = 42;
            this.grd_res_5.Text = "--";
            // 
            // grddmc_5
            // 
            this.grddmc_5.AutoSize = true;
            this.grddmc_5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_5.Location = new System.Drawing.Point(61, 9);
            this.grddmc_5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_5.Name = "grddmc_5";
            this.grddmc_5.Size = new System.Drawing.Size(20, 12);
            this.grddmc_5.TabIndex = 40;
            this.grddmc_5.Text = "NA";
            // 
            // panel14
            // 
            this.panel14.BackColor = System.Drawing.Color.White;
            this.panel14.Controls.Add(this.label94);
            this.panel14.Controls.Add(this.label79);
            this.panel14.Controls.Add(this.rd_4);
            this.panel14.Controls.Add(this.label68);
            this.panel14.Controls.Add(this.label60);
            this.panel14.Controls.Add(this.grd_res_4);
            this.panel14.Controls.Add(this.grddmc_4);
            this.panel14.Location = new System.Drawing.Point(243, 178);
            this.panel14.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(209, 103);
            this.panel14.TabIndex = 60;
            // 
            // label94
            // 
            this.label94.AutoSize = true;
            this.label94.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label94.Location = new System.Drawing.Point(157, 86);
            this.label94.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label94.Name = "label94";
            this.label94.Size = new System.Drawing.Size(46, 12);
            this.label94.TabIndex = 59;
            this.label94.Tag = "lblCavity4";
            this.label94.Text = "Cavity 4";
            // 
            // label79
            // 
            this.label79.AutoSize = true;
            this.label79.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label79.Location = new System.Drawing.Point(11, 29);
            this.label79.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label79.Name = "label79";
            this.label79.Size = new System.Drawing.Size(36, 12);
            this.label79.TabIndex = 54;
            this.label79.Tag = "lblData";
            this.label79.Text = "Data :";
            // 
            // rd_4
            // 
            this.rd_4.AutoSize = true;
            this.rd_4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_4.Location = new System.Drawing.Point(61, 29);
            this.rd_4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_4.Name = "rd_4";
            this.rd_4.Size = new System.Drawing.Size(20, 12);
            this.rd_4.TabIndex = 53;
            this.rd_4.Text = "NA";
            // 
            // label68
            // 
            this.label68.AutoSize = true;
            this.label68.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label68.Location = new System.Drawing.Point(11, 45);
            this.label68.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label68.Name = "label68";
            this.label68.Size = new System.Drawing.Size(44, 12);
            this.label68.TabIndex = 55;
            this.label68.Tag = "lblGrade";
            this.label68.Text = "Grade  :";
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label60.Location = new System.Drawing.Point(11, 9);
            this.label60.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(34, 12);
            this.label60.TabIndex = 55;
            this.label60.Text = "S/N  :";
            // 
            // grd_res_4
            // 
            this.grd_res_4.AutoSize = true;
            this.grd_res_4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_4.Location = new System.Drawing.Point(62, 45);
            this.grd_res_4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_4.Name = "grd_res_4";
            this.grd_res_4.Size = new System.Drawing.Size(13, 12);
            this.grd_res_4.TabIndex = 42;
            this.grd_res_4.Text = "--";
            // 
            // grddmc_4
            // 
            this.grddmc_4.AutoSize = true;
            this.grddmc_4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_4.Location = new System.Drawing.Point(62, 9);
            this.grddmc_4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_4.Name = "grddmc_4";
            this.grddmc_4.Size = new System.Drawing.Size(20, 12);
            this.grddmc_4.TabIndex = 40;
            this.grddmc_4.Text = "NA";
            // 
            // panel15
            // 
            this.panel15.BackColor = System.Drawing.Color.White;
            this.panel15.Controls.Add(this.label93);
            this.panel15.Controls.Add(this.label81);
            this.panel15.Controls.Add(this.rd_3);
            this.panel15.Controls.Add(this.label64);
            this.panel15.Controls.Add(this.label56);
            this.panel15.Controls.Add(this.grd_res_3);
            this.panel15.Controls.Add(this.grddmc_3);
            this.panel15.Location = new System.Drawing.Point(5, 178);
            this.panel15.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(209, 103);
            this.panel15.TabIndex = 59;
            // 
            // label93
            // 
            this.label93.AutoSize = true;
            this.label93.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label93.Location = new System.Drawing.Point(158, 86);
            this.label93.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label93.Name = "label93";
            this.label93.Size = new System.Drawing.Size(46, 12);
            this.label93.TabIndex = 58;
            this.label93.Tag = "lblCavity3";
            this.label93.Text = "Cavity 3";
            // 
            // label81
            // 
            this.label81.AutoSize = true;
            this.label81.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label81.Location = new System.Drawing.Point(11, 29);
            this.label81.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label81.Name = "label81";
            this.label81.Size = new System.Drawing.Size(36, 12);
            this.label81.TabIndex = 57;
            this.label81.Tag = "lblData";
            this.label81.Text = "Data :";
            // 
            // rd_3
            // 
            this.rd_3.AutoSize = true;
            this.rd_3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_3.Location = new System.Drawing.Point(61, 29);
            this.rd_3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_3.Name = "rd_3";
            this.rd_3.Size = new System.Drawing.Size(20, 12);
            this.rd_3.TabIndex = 56;
            this.rd_3.Text = "NA";
            // 
            // label64
            // 
            this.label64.AutoSize = true;
            this.label64.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label64.Location = new System.Drawing.Point(11, 45);
            this.label64.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label64.Name = "label64";
            this.label64.Size = new System.Drawing.Size(44, 12);
            this.label64.TabIndex = 51;
            this.label64.Tag = "lblGrade";
            this.label64.Text = "Grade  :";
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label56.Location = new System.Drawing.Point(11, 9);
            this.label56.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(34, 12);
            this.label56.TabIndex = 51;
            this.label56.Text = "S/N  :";
            // 
            // grd_res_3
            // 
            this.grd_res_3.AutoSize = true;
            this.grd_res_3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_3.Location = new System.Drawing.Point(61, 45);
            this.grd_res_3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_3.Name = "grd_res_3";
            this.grd_res_3.Size = new System.Drawing.Size(13, 12);
            this.grd_res_3.TabIndex = 42;
            this.grd_res_3.Text = "--";
            // 
            // grddmc_3
            // 
            this.grddmc_3.AutoSize = true;
            this.grddmc_3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_3.Location = new System.Drawing.Point(61, 9);
            this.grddmc_3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_3.Name = "grddmc_3";
            this.grddmc_3.Size = new System.Drawing.Size(20, 12);
            this.grddmc_3.TabIndex = 40;
            this.grddmc_3.Text = "NA";
            // 
            // panel16
            // 
            this.panel16.BackColor = System.Drawing.Color.White;
            this.panel16.Controls.Add(this.label45);
            this.panel16.Controls.Add(this.label91);
            this.panel16.Controls.Add(this.rd_2);
            this.panel16.Controls.Add(this.label67);
            this.panel16.Controls.Add(this.label59);
            this.panel16.Controls.Add(this.grd_res_2);
            this.panel16.Controls.Add(this.grddmc_2);
            this.panel16.Location = new System.Drawing.Point(243, 61);
            this.panel16.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(209, 103);
            this.panel16.TabIndex = 58;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.Location = new System.Drawing.Point(159, 86);
            this.label45.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(46, 12);
            this.label45.TabIndex = 57;
            this.label45.Tag = "lblCavity2";
            this.label45.Text = "Cavity 2";
            // 
            // label91
            // 
            this.label91.AutoSize = true;
            this.label91.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label91.Location = new System.Drawing.Point(11, 29);
            this.label91.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label91.Name = "label91";
            this.label91.Size = new System.Drawing.Size(36, 12);
            this.label91.TabIndex = 54;
            this.label91.Tag = "lblData";
            this.label91.Text = "Data :";
            // 
            // rd_2
            // 
            this.rd_2.AutoSize = true;
            this.rd_2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_2.Location = new System.Drawing.Point(61, 29);
            this.rd_2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_2.Name = "rd_2";
            this.rd_2.Size = new System.Drawing.Size(20, 12);
            this.rd_2.TabIndex = 53;
            this.rd_2.Text = "NA";
            // 
            // label67
            // 
            this.label67.AutoSize = true;
            this.label67.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label67.Location = new System.Drawing.Point(11, 46);
            this.label67.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label67.Name = "label67";
            this.label67.Size = new System.Drawing.Size(44, 12);
            this.label67.TabIndex = 54;
            this.label67.Tag = "lblGrade";
            this.label67.Text = "Grade  :";
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label59.Location = new System.Drawing.Point(11, 9);
            this.label59.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(34, 12);
            this.label59.TabIndex = 54;
            this.label59.Text = "S/N  :";
            // 
            // grd_res_2
            // 
            this.grd_res_2.AutoSize = true;
            this.grd_res_2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_2.Location = new System.Drawing.Point(62, 46);
            this.grd_res_2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_2.Name = "grd_res_2";
            this.grd_res_2.Size = new System.Drawing.Size(13, 12);
            this.grd_res_2.TabIndex = 42;
            this.grd_res_2.Text = "--";
            // 
            // grddmc_2
            // 
            this.grddmc_2.AutoSize = true;
            this.grddmc_2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_2.Location = new System.Drawing.Point(62, 9);
            this.grddmc_2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_2.Name = "grddmc_2";
            this.grddmc_2.Size = new System.Drawing.Size(20, 12);
            this.grddmc_2.TabIndex = 40;
            this.grddmc_2.Text = "NA";
            // 
            // panel17
            // 
            this.panel17.BackColor = System.Drawing.Color.White;
            this.panel17.Controls.Add(this.label44);
            this.panel17.Controls.Add(this.label77);
            this.panel17.Controls.Add(this.rd_1);
            this.panel17.Controls.Add(this.label63);
            this.panel17.Controls.Add(this.label55);
            this.panel17.Controls.Add(this.grd_res_1);
            this.panel17.Controls.Add(this.grddmc_1);
            this.panel17.Location = new System.Drawing.Point(5, 61);
            this.panel17.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(209, 103);
            this.panel17.TabIndex = 57;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(156, 86);
            this.label44.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(46, 12);
            this.label44.TabIndex = 56;
            this.label44.Tag = "lblCavity1";
            this.label44.Text = "Cavity 1";
            // 
            // label77
            // 
            this.label77.AutoSize = true;
            this.label77.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label77.Location = new System.Drawing.Point(11, 29);
            this.label77.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label77.Name = "label77";
            this.label77.Size = new System.Drawing.Size(36, 12);
            this.label77.TabIndex = 52;
            this.label77.Tag = "lblData";
            this.label77.Text = "Data :";
            // 
            // rd_1
            // 
            this.rd_1.AutoSize = true;
            this.rd_1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_1.Location = new System.Drawing.Point(61, 29);
            this.rd_1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rd_1.Name = "rd_1";
            this.rd_1.Size = new System.Drawing.Size(20, 12);
            this.rd_1.TabIndex = 51;
            this.rd_1.Text = "NA";
            // 
            // label63
            // 
            this.label63.AutoSize = true;
            this.label63.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label63.Location = new System.Drawing.Point(11, 47);
            this.label63.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(44, 12);
            this.label63.TabIndex = 45;
            this.label63.Tag = "lblGrade";
            this.label63.Text = "Grade  :";
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label55.Location = new System.Drawing.Point(11, 9);
            this.label55.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(34, 12);
            this.label55.TabIndex = 50;
            this.label55.Text = "S/N  :";
            // 
            // grd_res_1
            // 
            this.grd_res_1.AutoSize = true;
            this.grd_res_1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grd_res_1.Location = new System.Drawing.Point(61, 47);
            this.grd_res_1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grd_res_1.Name = "grd_res_1";
            this.grd_res_1.Size = new System.Drawing.Size(13, 12);
            this.grd_res_1.TabIndex = 42;
            this.grd_res_1.Text = "--";
            // 
            // grddmc_1
            // 
            this.grddmc_1.AutoSize = true;
            this.grddmc_1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grddmc_1.Location = new System.Drawing.Point(61, 9);
            this.grddmc_1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.grddmc_1.Name = "grddmc_1";
            this.grddmc_1.Size = new System.Drawing.Size(20, 12);
            this.grddmc_1.TabIndex = 40;
            this.grddmc_1.Text = "NA";
            // 
            // pnlGeneral
            // 
            this.pnlGeneral.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlGeneral.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGeneral.Controls.Add(this.cnv1ct);
            this.pnlGeneral.Controls.Add(this.label106);
            this.pnlGeneral.Controls.Add(this.lsr_mo);
            this.pnlGeneral.Controls.Add(this.label46);
            this.pnlGeneral.Controls.Add(this.lsr_usn);
            this.pnlGeneral.Controls.Add(this.label43);
            this.pnlGeneral.Controls.Add(this.panel8);
            this.pnlGeneral.Controls.Add(this.panel7);
            this.pnlGeneral.Controls.Add(this.panel6);
            this.pnlGeneral.Controls.Add(this.panel5);
            this.pnlGeneral.Controls.Add(this.panel4);
            this.pnlGeneral.Controls.Add(this.panel3);
            this.pnlGeneral.Controls.Add(this.panel2);
            this.pnlGeneral.Controls.Add(this.pnlSupport);
            this.pnlGeneral.Location = new System.Drawing.Point(16, 49);
            this.pnlGeneral.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlGeneral.Name = "pnlGeneral";
            this.pnlGeneral.Size = new System.Drawing.Size(492, 521);
            this.pnlGeneral.TabIndex = 69;
            // 
            // cnv1ct
            // 
            this.cnv1ct.AutoSize = true;
            this.cnv1ct.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cnv1ct.Location = new System.Drawing.Point(442, 41);
            this.cnv1ct.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cnv1ct.Name = "cnv1ct";
            this.cnv1ct.Size = new System.Drawing.Size(28, 16);
            this.cnv1ct.TabIndex = 68;
            this.cnv1ct.Text = "0 s";
            // 
            // label106
            // 
            this.label106.AutoSize = true;
            this.label106.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label106.Location = new System.Drawing.Point(336, 41);
            this.label106.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label106.Name = "label106";
            this.label106.Size = new System.Drawing.Size(91, 16);
            this.label106.TabIndex = 67;
            this.label106.Tag = "lblCycletimeHm";
            this.label106.Text = "CycleTime :";
            // 
            // lsr_mo
            // 
            this.lsr_mo.AutoSize = true;
            this.lsr_mo.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsr_mo.Location = new System.Drawing.Point(266, 33);
            this.lsr_mo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lsr_mo.Name = "lsr_mo";
            this.lsr_mo.Size = new System.Drawing.Size(20, 12);
            this.lsr_mo.TabIndex = 66;
            this.lsr_mo.Text = "NA";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label46.Location = new System.Drawing.Point(146, 33);
            this.label46.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(108, 12);
            this.label46.TabIndex = 65;
            this.label46.Tag = "lblMoNumber";
            this.label46.Text = "MO Number              :";
            // 
            // lsr_usn
            // 
            this.lsr_usn.AutoSize = true;
            this.lsr_usn.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsr_usn.Location = new System.Drawing.Point(266, 12);
            this.lsr_usn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lsr_usn.Name = "lsr_usn";
            this.lsr_usn.Size = new System.Drawing.Size(20, 12);
            this.lsr_usn.TabIndex = 64;
            this.lsr_usn.Text = "NA";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.Location = new System.Drawing.Point(146, 12);
            this.label43.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(108, 12);
            this.label43.TabIndex = 43;
            this.label43.Tag = "lblUnitSerNo";
            this.label43.Text = "Unit Serial Number  :";
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.White;
            this.panel8.Controls.Add(this.label42);
            this.panel8.Controls.Add(this.res7);
            this.panel8.Controls.Add(this.exec7);
            this.panel8.Controls.Add(this.cor7);
            this.panel8.Controls.Add(this.ang7);
            this.panel8.Controls.Add(this.label131);
            this.panel8.Controls.Add(this.label132);
            this.panel8.Controls.Add(this.label133);
            this.panel8.Controls.Add(this.label134);
            this.panel8.Controls.Add(this.label54);
            this.panel8.Controls.Add(this.txtdmc_8);
            this.panel8.Location = new System.Drawing.Point(264, 404);
            this.panel8.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(209, 103);
            this.panel8.TabIndex = 63;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label42.Location = new System.Drawing.Point(158, 86);
            this.label42.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(46, 12);
            this.label42.TabIndex = 75;
            this.label42.Tag = "lblCavity8";
            this.label42.Text = "Cavity 8";
            // 
            // res7
            // 
            this.res7.AutoSize = true;
            this.res7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res7.Location = new System.Drawing.Point(102, 69);
            this.res7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res7.Name = "res7";
            this.res7.Size = new System.Drawing.Size(20, 12);
            this.res7.TabIndex = 70;
            this.res7.Text = "NA";
            // 
            // exec7
            // 
            this.exec7.AutoSize = true;
            this.exec7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec7.Location = new System.Drawing.Point(102, 53);
            this.exec7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec7.Name = "exec7";
            this.exec7.Size = new System.Drawing.Size(20, 12);
            this.exec7.TabIndex = 69;
            this.exec7.Text = "NA";
            // 
            // cor7
            // 
            this.cor7.AutoSize = true;
            this.cor7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor7.Location = new System.Drawing.Point(102, 37);
            this.cor7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor7.Name = "cor7";
            this.cor7.Size = new System.Drawing.Size(20, 12);
            this.cor7.TabIndex = 68;
            this.cor7.Text = "NA";
            // 
            // ang7
            // 
            this.ang7.AutoSize = true;
            this.ang7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang7.Location = new System.Drawing.Point(102, 21);
            this.ang7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang7.Name = "ang7";
            this.ang7.Size = new System.Drawing.Size(20, 12);
            this.ang7.TabIndex = 67;
            this.ang7.Text = "NA";
            // 
            // label131
            // 
            this.label131.AutoSize = true;
            this.label131.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label131.Location = new System.Drawing.Point(11, 53);
            this.label131.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label131.Name = "label131";
            this.label131.Size = new System.Drawing.Size(74, 12);
            this.label131.TabIndex = 66;
            this.label131.Tag = "lblExectime";
            this.label131.Text = "Exec Time     :";
            // 
            // label132
            // 
            this.label132.AutoSize = true;
            this.label132.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label132.Location = new System.Drawing.Point(11, 37);
            this.label132.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label132.Name = "label132";
            this.label132.Size = new System.Drawing.Size(73, 12);
            this.label132.TabIndex = 65;
            this.label132.Tag = "lblCorrelation";
            this.label132.Text = "Correlation   :";
            // 
            // label133
            // 
            this.label133.AutoSize = true;
            this.label133.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label133.Location = new System.Drawing.Point(11, 69);
            this.label133.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label133.Name = "label133";
            this.label133.Size = new System.Drawing.Size(74, 12);
            this.label133.TabIndex = 64;
            this.label133.Tag = "lblResult";
            this.label133.Text = "Result           :";
            // 
            // label134
            // 
            this.label134.AutoSize = true;
            this.label134.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label134.Location = new System.Drawing.Point(11, 21);
            this.label134.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label134.Name = "label134";
            this.label134.Size = new System.Drawing.Size(74, 12);
            this.label134.TabIndex = 63;
            this.label134.Tag = "lblAngle";
            this.label134.Text = "Angle            :";
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label54.Location = new System.Drawing.Point(11, 9);
            this.label54.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(34, 12);
            this.label54.TabIndex = 52;
            this.label54.Text = "S/N  :";
            // 
            // txtdmc_8
            // 
            this.txtdmc_8.AutoSize = true;
            this.txtdmc_8.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_8.Location = new System.Drawing.Point(59, 9);
            this.txtdmc_8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_8.Name = "txtdmc_8";
            this.txtdmc_8.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_8.TabIndex = 40;
            this.txtdmc_8.Text = "NA";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.White;
            this.panel7.Controls.Add(this.label36);
            this.panel7.Controls.Add(this.res6);
            this.panel7.Controls.Add(this.exec6);
            this.panel7.Controls.Add(this.cor6);
            this.panel7.Controls.Add(this.ang6);
            this.panel7.Controls.Add(this.label123);
            this.panel7.Controls.Add(this.label124);
            this.panel7.Controls.Add(this.label125);
            this.panel7.Controls.Add(this.label126);
            this.panel7.Controls.Add(this.label49);
            this.panel7.Controls.Add(this.txtdmc_7);
            this.panel7.Location = new System.Drawing.Point(29, 404);
            this.panel7.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(209, 103);
            this.panel7.TabIndex = 62;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.Location = new System.Drawing.Point(158, 86);
            this.label36.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(46, 12);
            this.label36.TabIndex = 74;
            this.label36.Tag = "lblCavity7";
            this.label36.Text = "Cavity 7";
            // 
            // res6
            // 
            this.res6.AutoSize = true;
            this.res6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res6.Location = new System.Drawing.Point(102, 69);
            this.res6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res6.Name = "res6";
            this.res6.Size = new System.Drawing.Size(20, 12);
            this.res6.TabIndex = 70;
            this.res6.Text = "NA";
            // 
            // exec6
            // 
            this.exec6.AutoSize = true;
            this.exec6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec6.Location = new System.Drawing.Point(102, 53);
            this.exec6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec6.Name = "exec6";
            this.exec6.Size = new System.Drawing.Size(20, 12);
            this.exec6.TabIndex = 69;
            this.exec6.Text = "NA";
            // 
            // cor6
            // 
            this.cor6.AutoSize = true;
            this.cor6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor6.Location = new System.Drawing.Point(102, 37);
            this.cor6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor6.Name = "cor6";
            this.cor6.Size = new System.Drawing.Size(20, 12);
            this.cor6.TabIndex = 68;
            this.cor6.Text = "NA";
            // 
            // ang6
            // 
            this.ang6.AutoSize = true;
            this.ang6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang6.Location = new System.Drawing.Point(102, 21);
            this.ang6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang6.Name = "ang6";
            this.ang6.Size = new System.Drawing.Size(20, 12);
            this.ang6.TabIndex = 67;
            this.ang6.Text = "NA";
            // 
            // label123
            // 
            this.label123.AutoSize = true;
            this.label123.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label123.Location = new System.Drawing.Point(11, 53);
            this.label123.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label123.Name = "label123";
            this.label123.Size = new System.Drawing.Size(74, 12);
            this.label123.TabIndex = 66;
            this.label123.Tag = "lblExectime";
            this.label123.Text = "Exec Time     :";
            // 
            // label124
            // 
            this.label124.AutoSize = true;
            this.label124.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label124.Location = new System.Drawing.Point(11, 37);
            this.label124.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label124.Name = "label124";
            this.label124.Size = new System.Drawing.Size(73, 12);
            this.label124.TabIndex = 65;
            this.label124.Tag = "lblCorrelation";
            this.label124.Text = "Correlation   :";
            // 
            // label125
            // 
            this.label125.AutoSize = true;
            this.label125.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label125.Location = new System.Drawing.Point(11, 69);
            this.label125.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label125.Name = "label125";
            this.label125.Size = new System.Drawing.Size(74, 12);
            this.label125.TabIndex = 64;
            this.label125.Tag = "lblResult";
            this.label125.Text = "Result           :";
            // 
            // label126
            // 
            this.label126.AutoSize = true;
            this.label126.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label126.Location = new System.Drawing.Point(11, 21);
            this.label126.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label126.Name = "label126";
            this.label126.Size = new System.Drawing.Size(74, 12);
            this.label126.TabIndex = 63;
            this.label126.Tag = "lblAngle";
            this.label126.Text = "Angle            :";
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label49.Location = new System.Drawing.Point(11, 9);
            this.label49.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(34, 12);
            this.label49.TabIndex = 48;
            this.label49.Text = "S/N  :";
            // 
            // txtdmc_7
            // 
            this.txtdmc_7.AutoSize = true;
            this.txtdmc_7.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_7.Location = new System.Drawing.Point(59, 9);
            this.txtdmc_7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_7.Name = "txtdmc_7";
            this.txtdmc_7.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_7.TabIndex = 40;
            this.txtdmc_7.Text = "NA";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.Controls.Add(this.label35);
            this.panel6.Controls.Add(this.res5);
            this.panel6.Controls.Add(this.exec5);
            this.panel6.Controls.Add(this.cor5);
            this.panel6.Controls.Add(this.ang5);
            this.panel6.Controls.Add(this.label115);
            this.panel6.Controls.Add(this.label116);
            this.panel6.Controls.Add(this.label117);
            this.panel6.Controls.Add(this.label118);
            this.panel6.Controls.Add(this.label53);
            this.panel6.Controls.Add(this.txtdmc_6);
            this.panel6.Location = new System.Drawing.Point(264, 292);
            this.panel6.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(209, 103);
            this.panel6.TabIndex = 62;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(158, 86);
            this.label35.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(46, 12);
            this.label35.TabIndex = 73;
            this.label35.Tag = "lblCavity6";
            this.label35.Text = "Cavity 6";
            // 
            // res5
            // 
            this.res5.AutoSize = true;
            this.res5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res5.Location = new System.Drawing.Point(102, 70);
            this.res5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res5.Name = "res5";
            this.res5.Size = new System.Drawing.Size(20, 12);
            this.res5.TabIndex = 70;
            this.res5.Text = "NA";
            // 
            // exec5
            // 
            this.exec5.AutoSize = true;
            this.exec5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec5.Location = new System.Drawing.Point(102, 54);
            this.exec5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec5.Name = "exec5";
            this.exec5.Size = new System.Drawing.Size(20, 12);
            this.exec5.TabIndex = 69;
            this.exec5.Text = "NA";
            // 
            // cor5
            // 
            this.cor5.AutoSize = true;
            this.cor5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor5.Location = new System.Drawing.Point(102, 38);
            this.cor5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor5.Name = "cor5";
            this.cor5.Size = new System.Drawing.Size(20, 12);
            this.cor5.TabIndex = 68;
            this.cor5.Text = "NA";
            // 
            // ang5
            // 
            this.ang5.AutoSize = true;
            this.ang5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang5.Location = new System.Drawing.Point(102, 22);
            this.ang5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang5.Name = "ang5";
            this.ang5.Size = new System.Drawing.Size(20, 12);
            this.ang5.TabIndex = 67;
            this.ang5.Text = "NA";
            // 
            // label115
            // 
            this.label115.AutoSize = true;
            this.label115.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label115.Location = new System.Drawing.Point(11, 54);
            this.label115.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label115.Name = "label115";
            this.label115.Size = new System.Drawing.Size(74, 12);
            this.label115.TabIndex = 66;
            this.label115.Tag = "lblExectime";
            this.label115.Text = "Exec Time     :";
            // 
            // label116
            // 
            this.label116.AutoSize = true;
            this.label116.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label116.Location = new System.Drawing.Point(11, 38);
            this.label116.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label116.Name = "label116";
            this.label116.Size = new System.Drawing.Size(73, 12);
            this.label116.TabIndex = 65;
            this.label116.Tag = "lblCorrelation";
            this.label116.Text = "Correlation   :";
            // 
            // label117
            // 
            this.label117.AutoSize = true;
            this.label117.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label117.Location = new System.Drawing.Point(11, 70);
            this.label117.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label117.Name = "label117";
            this.label117.Size = new System.Drawing.Size(74, 12);
            this.label117.TabIndex = 64;
            this.label117.Tag = "lblResult";
            this.label117.Text = "Result           :";
            // 
            // label118
            // 
            this.label118.AutoSize = true;
            this.label118.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label118.Location = new System.Drawing.Point(11, 22);
            this.label118.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label118.Name = "label118";
            this.label118.Size = new System.Drawing.Size(74, 12);
            this.label118.TabIndex = 63;
            this.label118.Tag = "lblAngle";
            this.label118.Text = "Angle            :";
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label53.Location = new System.Drawing.Point(11, 9);
            this.label53.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(34, 12);
            this.label53.TabIndex = 51;
            this.label53.Text = "S/N  :";
            // 
            // txtdmc_6
            // 
            this.txtdmc_6.AutoSize = true;
            this.txtdmc_6.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_6.Location = new System.Drawing.Point(59, 9);
            this.txtdmc_6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_6.Name = "txtdmc_6";
            this.txtdmc_6.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_6.TabIndex = 40;
            this.txtdmc_6.Text = "NA";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.Controls.Add(this.label30);
            this.panel5.Controls.Add(this.res4);
            this.panel5.Controls.Add(this.exec4);
            this.panel5.Controls.Add(this.cor4);
            this.panel5.Controls.Add(this.ang4);
            this.panel5.Controls.Add(this.label107);
            this.panel5.Controls.Add(this.label108);
            this.panel5.Controls.Add(this.label109);
            this.panel5.Controls.Add(this.label110);
            this.panel5.Controls.Add(this.label47);
            this.panel5.Controls.Add(this.txtdmc_5);
            this.panel5.Location = new System.Drawing.Point(29, 292);
            this.panel5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(209, 103);
            this.panel5.TabIndex = 61;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(158, 86);
            this.label30.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(46, 12);
            this.label30.TabIndex = 72;
            this.label30.Tag = "lblCavity5";
            this.label30.Text = "Cavity 5";
            // 
            // res4
            // 
            this.res4.AutoSize = true;
            this.res4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res4.Location = new System.Drawing.Point(103, 70);
            this.res4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res4.Name = "res4";
            this.res4.Size = new System.Drawing.Size(20, 12);
            this.res4.TabIndex = 70;
            this.res4.Text = "NA";
            // 
            // exec4
            // 
            this.exec4.AutoSize = true;
            this.exec4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec4.Location = new System.Drawing.Point(103, 54);
            this.exec4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec4.Name = "exec4";
            this.exec4.Size = new System.Drawing.Size(20, 12);
            this.exec4.TabIndex = 69;
            this.exec4.Text = "NA";
            // 
            // cor4
            // 
            this.cor4.AutoSize = true;
            this.cor4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor4.Location = new System.Drawing.Point(103, 38);
            this.cor4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor4.Name = "cor4";
            this.cor4.Size = new System.Drawing.Size(20, 12);
            this.cor4.TabIndex = 68;
            this.cor4.Text = "NA";
            // 
            // ang4
            // 
            this.ang4.AutoSize = true;
            this.ang4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang4.Location = new System.Drawing.Point(103, 22);
            this.ang4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang4.Name = "ang4";
            this.ang4.Size = new System.Drawing.Size(20, 12);
            this.ang4.TabIndex = 67;
            this.ang4.Text = "NA";
            // 
            // label107
            // 
            this.label107.AutoSize = true;
            this.label107.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label107.Location = new System.Drawing.Point(12, 54);
            this.label107.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label107.Name = "label107";
            this.label107.Size = new System.Drawing.Size(74, 12);
            this.label107.TabIndex = 66;
            this.label107.Tag = "lblExectime";
            this.label107.Text = "Exec Time     :";
            // 
            // label108
            // 
            this.label108.AutoSize = true;
            this.label108.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label108.Location = new System.Drawing.Point(12, 38);
            this.label108.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label108.Name = "label108";
            this.label108.Size = new System.Drawing.Size(73, 12);
            this.label108.TabIndex = 65;
            this.label108.Tag = "lblCorrelation";
            this.label108.Text = "Correlation   :";
            // 
            // label109
            // 
            this.label109.AutoSize = true;
            this.label109.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label109.Location = new System.Drawing.Point(12, 70);
            this.label109.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label109.Name = "label109";
            this.label109.Size = new System.Drawing.Size(74, 12);
            this.label109.TabIndex = 64;
            this.label109.Tag = "lblResult";
            this.label109.Text = "Result           :";
            // 
            // label110
            // 
            this.label110.AutoSize = true;
            this.label110.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label110.Location = new System.Drawing.Point(12, 22);
            this.label110.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label110.Name = "label110";
            this.label110.Size = new System.Drawing.Size(74, 12);
            this.label110.TabIndex = 63;
            this.label110.Tag = "lblAngle";
            this.label110.Text = "Angle            :";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label47.Location = new System.Drawing.Point(11, 9);
            this.label47.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(34, 12);
            this.label47.TabIndex = 47;
            this.label47.Text = "S/N  :";
            // 
            // txtdmc_5
            // 
            this.txtdmc_5.AutoSize = true;
            this.txtdmc_5.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_5.Location = new System.Drawing.Point(58, 9);
            this.txtdmc_5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_5.Name = "txtdmc_5";
            this.txtdmc_5.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_5.TabIndex = 40;
            this.txtdmc_5.Text = "NA";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.label24);
            this.panel4.Controls.Add(this.res3);
            this.panel4.Controls.Add(this.exec3);
            this.panel4.Controls.Add(this.cor3);
            this.panel4.Controls.Add(this.ang3);
            this.panel4.Controls.Add(this.label99);
            this.panel4.Controls.Add(this.label100);
            this.panel4.Controls.Add(this.label101);
            this.panel4.Controls.Add(this.label102);
            this.panel4.Controls.Add(this.label52);
            this.panel4.Controls.Add(this.txtdmc_4);
            this.panel4.Location = new System.Drawing.Point(264, 178);
            this.panel4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(209, 103);
            this.panel4.TabIndex = 60;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(158, 86);
            this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(46, 12);
            this.label24.TabIndex = 71;
            this.label24.Tag = "lblCavity4";
            this.label24.Text = "Cavity 4";
            // 
            // res3
            // 
            this.res3.AutoSize = true;
            this.res3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res3.Location = new System.Drawing.Point(102, 71);
            this.res3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res3.Name = "res3";
            this.res3.Size = new System.Drawing.Size(20, 12);
            this.res3.TabIndex = 70;
            this.res3.Text = "NA";
            // 
            // exec3
            // 
            this.exec3.AutoSize = true;
            this.exec3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec3.Location = new System.Drawing.Point(102, 55);
            this.exec3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec3.Name = "exec3";
            this.exec3.Size = new System.Drawing.Size(20, 12);
            this.exec3.TabIndex = 69;
            this.exec3.Text = "NA";
            // 
            // cor3
            // 
            this.cor3.AutoSize = true;
            this.cor3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor3.Location = new System.Drawing.Point(102, 39);
            this.cor3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor3.Name = "cor3";
            this.cor3.Size = new System.Drawing.Size(20, 12);
            this.cor3.TabIndex = 68;
            this.cor3.Text = "NA";
            // 
            // ang3
            // 
            this.ang3.AutoSize = true;
            this.ang3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang3.Location = new System.Drawing.Point(102, 23);
            this.ang3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang3.Name = "ang3";
            this.ang3.Size = new System.Drawing.Size(20, 12);
            this.ang3.TabIndex = 67;
            this.ang3.Text = "NA";
            // 
            // label99
            // 
            this.label99.AutoSize = true;
            this.label99.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label99.Location = new System.Drawing.Point(11, 55);
            this.label99.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label99.Name = "label99";
            this.label99.Size = new System.Drawing.Size(74, 12);
            this.label99.TabIndex = 66;
            this.label99.Tag = "lblExectime";
            this.label99.Text = "Exec Time     :";
            // 
            // label100
            // 
            this.label100.AutoSize = true;
            this.label100.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label100.Location = new System.Drawing.Point(11, 39);
            this.label100.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label100.Name = "label100";
            this.label100.Size = new System.Drawing.Size(73, 12);
            this.label100.TabIndex = 65;
            this.label100.Tag = "lblCorrelation";
            this.label100.Text = "Correlation   :";
            // 
            // label101
            // 
            this.label101.AutoSize = true;
            this.label101.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label101.Location = new System.Drawing.Point(11, 71);
            this.label101.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label101.Name = "label101";
            this.label101.Size = new System.Drawing.Size(74, 12);
            this.label101.TabIndex = 64;
            this.label101.Tag = "lblResult";
            this.label101.Text = "Result           :";
            // 
            // label102
            // 
            this.label102.AutoSize = true;
            this.label102.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label102.Location = new System.Drawing.Point(11, 23);
            this.label102.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label102.Name = "label102";
            this.label102.Size = new System.Drawing.Size(74, 12);
            this.label102.TabIndex = 63;
            this.label102.Tag = "lblAngle";
            this.label102.Text = "Angle            :";
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label52.Location = new System.Drawing.Point(11, 9);
            this.label52.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(34, 12);
            this.label52.TabIndex = 50;
            this.label52.Text = "S/N  :";
            // 
            // txtdmc_4
            // 
            this.txtdmc_4.AutoSize = true;
            this.txtdmc_4.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_4.Location = new System.Drawing.Point(59, 9);
            this.txtdmc_4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_4.Name = "txtdmc_4";
            this.txtdmc_4.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_4.TabIndex = 40;
            this.txtdmc_4.Text = "NA";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.label23);
            this.panel3.Controls.Add(this.res2);
            this.panel3.Controls.Add(this.exec2);
            this.panel3.Controls.Add(this.cor2);
            this.panel3.Controls.Add(this.ang2);
            this.panel3.Controls.Add(this.label31);
            this.panel3.Controls.Add(this.label32);
            this.panel3.Controls.Add(this.label33);
            this.panel3.Controls.Add(this.label34);
            this.panel3.Controls.Add(this.label25);
            this.panel3.Controls.Add(this.txtdmc_3);
            this.panel3.Location = new System.Drawing.Point(29, 178);
            this.panel3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(209, 103);
            this.panel3.TabIndex = 59;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(158, 86);
            this.label23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(46, 12);
            this.label23.TabIndex = 63;
            this.label23.Tag = "lblCavity3";
            this.label23.Text = "Cavity 3";
            // 
            // res2
            // 
            this.res2.AutoSize = true;
            this.res2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res2.Location = new System.Drawing.Point(102, 71);
            this.res2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res2.Name = "res2";
            this.res2.Size = new System.Drawing.Size(20, 12);
            this.res2.TabIndex = 70;
            this.res2.Text = "NA";
            // 
            // exec2
            // 
            this.exec2.AutoSize = true;
            this.exec2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec2.Location = new System.Drawing.Point(102, 55);
            this.exec2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec2.Name = "exec2";
            this.exec2.Size = new System.Drawing.Size(20, 12);
            this.exec2.TabIndex = 69;
            this.exec2.Text = "NA";
            // 
            // cor2
            // 
            this.cor2.AutoSize = true;
            this.cor2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor2.Location = new System.Drawing.Point(102, 39);
            this.cor2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor2.Name = "cor2";
            this.cor2.Size = new System.Drawing.Size(20, 12);
            this.cor2.TabIndex = 68;
            this.cor2.Text = "NA";
            // 
            // ang2
            // 
            this.ang2.AutoSize = true;
            this.ang2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang2.Location = new System.Drawing.Point(102, 23);
            this.ang2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang2.Name = "ang2";
            this.ang2.Size = new System.Drawing.Size(20, 12);
            this.ang2.TabIndex = 67;
            this.ang2.Text = "NA";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.Location = new System.Drawing.Point(11, 55);
            this.label31.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(74, 12);
            this.label31.TabIndex = 66;
            this.label31.Tag = "lblExectime";
            this.label31.Text = "Exec Time     :";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(11, 39);
            this.label32.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(73, 12);
            this.label32.TabIndex = 65;
            this.label32.Tag = "lblCorrelation";
            this.label32.Text = "Correlation   :";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(11, 71);
            this.label33.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(74, 12);
            this.label33.TabIndex = 64;
            this.label33.Tag = "lblResult";
            this.label33.Text = "Result           :";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(11, 23);
            this.label34.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(74, 12);
            this.label34.TabIndex = 63;
            this.label34.Tag = "lblAngle";
            this.label34.Text = "Angle            :";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(11, 9);
            this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(34, 12);
            this.label25.TabIndex = 45;
            this.label25.Text = "S/N  :";
            // 
            // txtdmc_3
            // 
            this.txtdmc_3.AutoSize = true;
            this.txtdmc_3.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_3.Location = new System.Drawing.Point(58, 9);
            this.txtdmc_3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_3.Name = "txtdmc_3";
            this.txtdmc_3.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_3.TabIndex = 40;
            this.txtdmc_3.Text = "NA";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label21);
            this.panel2.Controls.Add(this.res1);
            this.panel2.Controls.Add(this.exec1);
            this.panel2.Controls.Add(this.cor1);
            this.panel2.Controls.Add(this.ang1);
            this.panel2.Controls.Add(this.label90);
            this.panel2.Controls.Add(this.label92);
            this.panel2.Controls.Add(this.label97);
            this.panel2.Controls.Add(this.label98);
            this.panel2.Controls.Add(this.label51);
            this.panel2.Controls.Add(this.txtdmc_2);
            this.panel2.Location = new System.Drawing.Point(264, 61);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(209, 103);
            this.panel2.TabIndex = 58;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(161, 86);
            this.label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(46, 12);
            this.label21.TabIndex = 56;
            this.label21.Tag = "lblCavity2";
            this.label21.Text = "Cavity 2";
            // 
            // res1
            // 
            this.res1.AutoSize = true;
            this.res1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res1.Location = new System.Drawing.Point(102, 77);
            this.res1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res1.Name = "res1";
            this.res1.Size = new System.Drawing.Size(20, 12);
            this.res1.TabIndex = 62;
            this.res1.Text = "NA";
            // 
            // exec1
            // 
            this.exec1.AutoSize = true;
            this.exec1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec1.Location = new System.Drawing.Point(102, 61);
            this.exec1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec1.Name = "exec1";
            this.exec1.Size = new System.Drawing.Size(20, 12);
            this.exec1.TabIndex = 61;
            this.exec1.Text = "NA";
            // 
            // cor1
            // 
            this.cor1.AutoSize = true;
            this.cor1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor1.Location = new System.Drawing.Point(102, 45);
            this.cor1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor1.Name = "cor1";
            this.cor1.Size = new System.Drawing.Size(20, 12);
            this.cor1.TabIndex = 60;
            this.cor1.Text = "NA";
            // 
            // ang1
            // 
            this.ang1.AutoSize = true;
            this.ang1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang1.Location = new System.Drawing.Point(102, 29);
            this.ang1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang1.Name = "ang1";
            this.ang1.Size = new System.Drawing.Size(20, 12);
            this.ang1.TabIndex = 59;
            this.ang1.Text = "NA";
            // 
            // label90
            // 
            this.label90.AutoSize = true;
            this.label90.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label90.Location = new System.Drawing.Point(11, 61);
            this.label90.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label90.Name = "label90";
            this.label90.Size = new System.Drawing.Size(74, 12);
            this.label90.TabIndex = 58;
            this.label90.Tag = "lblExectime";
            this.label90.Text = "Exec Time     :";
            // 
            // label92
            // 
            this.label92.AutoSize = true;
            this.label92.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label92.Location = new System.Drawing.Point(11, 45);
            this.label92.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label92.Name = "label92";
            this.label92.Size = new System.Drawing.Size(73, 12);
            this.label92.TabIndex = 57;
            this.label92.Tag = "lblCorrelation";
            this.label92.Text = "Correlation   :";
            // 
            // label97
            // 
            this.label97.AutoSize = true;
            this.label97.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label97.Location = new System.Drawing.Point(11, 77);
            this.label97.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label97.Name = "label97";
            this.label97.Size = new System.Drawing.Size(74, 12);
            this.label97.TabIndex = 56;
            this.label97.Tag = "lblResult";
            this.label97.Text = "Result           :";
            // 
            // label98
            // 
            this.label98.AutoSize = true;
            this.label98.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label98.Location = new System.Drawing.Point(11, 29);
            this.label98.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label98.Name = "label98";
            this.label98.Size = new System.Drawing.Size(74, 12);
            this.label98.TabIndex = 55;
            this.label98.Tag = "lblAngle";
            this.label98.Text = "Angle            :";
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label51.Location = new System.Drawing.Point(11, 9);
            this.label51.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(34, 12);
            this.label51.TabIndex = 49;
            this.label51.Text = "S/N  :";
            // 
            // txtdmc_2
            // 
            this.txtdmc_2.AutoSize = true;
            this.txtdmc_2.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_2.Location = new System.Drawing.Point(59, 9);
            this.txtdmc_2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_2.Name = "txtdmc_2";
            this.txtdmc_2.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_2.TabIndex = 40;
            this.txtdmc_2.Text = "NA";
            // 
            // pnlSupport
            // 
            this.pnlSupport.BackColor = System.Drawing.Color.White;
            this.pnlSupport.Controls.Add(this.label17);
            this.pnlSupport.Controls.Add(this.res0);
            this.pnlSupport.Controls.Add(this.exec0);
            this.pnlSupport.Controls.Add(this.cor0);
            this.pnlSupport.Controls.Add(this.ang0);
            this.pnlSupport.Controls.Add(this.label88);
            this.pnlSupport.Controls.Add(this.label86);
            this.pnlSupport.Controls.Add(this.label84);
            this.pnlSupport.Controls.Add(this.label82);
            this.pnlSupport.Controls.Add(this.label16);
            this.pnlSupport.Controls.Add(this.txtdmc_1);
            this.pnlSupport.Location = new System.Drawing.Point(29, 61);
            this.pnlSupport.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlSupport.Name = "pnlSupport";
            this.pnlSupport.Size = new System.Drawing.Size(209, 103);
            this.pnlSupport.TabIndex = 57;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(158, 86);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(46, 12);
            this.label17.TabIndex = 55;
            this.label17.Tag = "lblCavity1";
            this.label17.Text = "Cavity 1";
            // 
            // res0
            // 
            this.res0.AutoSize = true;
            this.res0.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.res0.Location = new System.Drawing.Point(102, 75);
            this.res0.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.res0.Name = "res0";
            this.res0.Size = new System.Drawing.Size(20, 12);
            this.res0.TabIndex = 54;
            this.res0.Text = "NA";
            // 
            // exec0
            // 
            this.exec0.AutoSize = true;
            this.exec0.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exec0.Location = new System.Drawing.Point(102, 59);
            this.exec0.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exec0.Name = "exec0";
            this.exec0.Size = new System.Drawing.Size(20, 12);
            this.exec0.TabIndex = 53;
            this.exec0.Text = "NA";
            // 
            // cor0
            // 
            this.cor0.AutoSize = true;
            this.cor0.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cor0.Location = new System.Drawing.Point(102, 43);
            this.cor0.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cor0.Name = "cor0";
            this.cor0.Size = new System.Drawing.Size(20, 12);
            this.cor0.TabIndex = 52;
            this.cor0.Text = "NA";
            // 
            // ang0
            // 
            this.ang0.AutoSize = true;
            this.ang0.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ang0.Location = new System.Drawing.Point(102, 27);
            this.ang0.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ang0.Name = "ang0";
            this.ang0.Size = new System.Drawing.Size(20, 12);
            this.ang0.TabIndex = 51;
            this.ang0.Text = "NA";
            // 
            // label88
            // 
            this.label88.AutoSize = true;
            this.label88.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label88.Location = new System.Drawing.Point(11, 59);
            this.label88.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label88.Name = "label88";
            this.label88.Size = new System.Drawing.Size(74, 12);
            this.label88.TabIndex = 48;
            this.label88.Tag = "lblExectime";
            this.label88.Text = "Exec Time     :";
            // 
            // label86
            // 
            this.label86.AutoSize = true;
            this.label86.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label86.Location = new System.Drawing.Point(11, 43);
            this.label86.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label86.Name = "label86";
            this.label86.Size = new System.Drawing.Size(73, 12);
            this.label86.TabIndex = 47;
            this.label86.Tag = "lblCorrelation";
            this.label86.Text = "Correlation   :";
            // 
            // label84
            // 
            this.label84.AutoSize = true;
            this.label84.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label84.Location = new System.Drawing.Point(11, 75);
            this.label84.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label84.Name = "label84";
            this.label84.Size = new System.Drawing.Size(74, 12);
            this.label84.TabIndex = 46;
            this.label84.Tag = "lblResult";
            this.label84.Text = "Result           :";
            // 
            // label82
            // 
            this.label82.AutoSize = true;
            this.label82.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label82.Location = new System.Drawing.Point(11, 27);
            this.label82.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label82.Name = "label82";
            this.label82.Size = new System.Drawing.Size(74, 12);
            this.label82.TabIndex = 45;
            this.label82.Tag = "lblAngle";
            this.label82.Text = "Angle            :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(11, 9);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(34, 12);
            this.label16.TabIndex = 43;
            this.label16.Text = "S/N  :";
            // 
            // txtdmc_1
            // 
            this.txtdmc_1.AutoSize = true;
            this.txtdmc_1.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdmc_1.Location = new System.Drawing.Point(58, 9);
            this.txtdmc_1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtdmc_1.Name = "txtdmc_1";
            this.txtdmc_1.Size = new System.Drawing.Size(20, 12);
            this.txtdmc_1.TabIndex = 40;
            this.txtdmc_1.Text = "NA";
            // 
            // HomeScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 620);
            this.Controls.Add(this.sfcsTab);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "HomeScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "HomeScreen";
            this.Load += new System.EventHandler(this.HomeScreen_Load);
            this.tabPage3.ResumeLayout(false);
            this.panel19.ResumeLayout(false);
            this.panel19.PerformLayout();
            this.pnlMachineStatus.ResumeLayout(false);
            this.pnlMachineStatus.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.conectionStatusGrid)).EndInit();
            this.pnlMachineHealth.ResumeLayout(false);
            this.pnlMachineHealth.PerformLayout();
            this.tabLog.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmlive)).EndInit();
            this.sfcsTab.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.panel10.ResumeLayout(false);
            this.panel10.PerformLayout();
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.panel13.ResumeLayout(false);
            this.panel13.PerformLayout();
            this.panel14.ResumeLayout(false);
            this.panel14.PerformLayout();
            this.panel15.ResumeLayout(false);
            this.panel15.PerformLayout();
            this.panel16.ResumeLayout(false);
            this.panel16.PerformLayout();
            this.panel17.ResumeLayout(false);
            this.panel17.PerformLayout();
            this.pnlGeneral.ResumeLayout(false);
            this.pnlGeneral.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlSupport.ResumeLayout(false);
            this.pnlSupport.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Timer timer1;
        private TabPage tabPage3;
        private Panel pnlMachineStatus;
        private Label conv2_cycleTime;
        private TextBox txt_conv2_cyctime;
        private Label label19;
        private Label label22;
        private Label label18;
        private Label label15;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label5;
        private TextBox txtMachineMode;
        private Label label4;
        private Label label7;
        private TextBox txtUph;
        private Label label8;
        private TextBox txtOverallcnt;
        private TextBox txtFailcnt;
        private TextBox txtPasscnt;
        private Label label20;
        private Label conv1_cycleTime;
        private TextBox txt_conv_cyctime;
        private Panel panel1;
        private Label label1;
        private DataGridView conectionStatusGrid;
        private Panel pnlMachineHealth;
        private Label label40;
        private Label label39;
        private Label label38;
        private Label label37;
        private Button button3;
        private Label label2;
        private LinkLabel linkLabel2;
        private Label lblShift;
        private Label label3;
        private Button button12;
        private Button button13;
        private Button button14;
        private Label lblTotaltime;
        private Label lblIdletime;
        private Label lblDowntime;
        private Label lblRunTime;
        private Label label26;
        private Label label27;
        private Label label28;
        private Label label29;
        private Button Homing;
        private TabControl tabLog;
        private TabPage tabPage2;
        private DataGridView dgvAlarmlive;
        private TabPage tabPage1;
        private ListBox lstRunningLog;
        private TabControl sfcsTab;
        private Label label6;
        private TabPage tabPage4;
        private TextBox stationtxt;
        private TextBox stgtxt;
        private Label label72;
        private TextBox linetxt;
        private Label label76;
        private Label stagetxt;
        private Label label75;
        private Label label74;
        private Label label73;
        private Label label71;
        private Label txtcurrentuser;
        private Label label41;
        private Label label13;
        private Label label14;
        private Label label9;
        private Panel panel9;
        private Label cnv2ct;
        private Label grd_mo;
        private Label label111;
        private Label label48;
        private Label grd_usn;
        private Label label50;
        private Panel panel10;
        private Label label104;
        private Label label89;
        private Label rd_8;
        private Label label70;
        private Label label62;
        private Label grd_res_8;
        private Label grddmc_8;
        private Panel panel11;
        private Label label103;
        private Label label87;
        private Label rd_7;
        private Label label66;
        private Label label58;
        private Label grd_res_7;
        private Label grddmc_7;
        private Panel panel12;
        private Label label96;
        private Label label85;
        private Label rd_6;
        private Label label69;
        private Label label61;
        private Label grd_res_6;
        private Label grddmc_6;
        private Panel panel13;
        private Label label95;
        private Label label83;
        private Label rd_5;
        private Label label65;
        private Label label57;
        private Label grd_res_5;
        private Label grddmc_5;
        private Panel panel14;
        private Label label94;
        private Label label79;
        private Label rd_4;
        private Label label68;
        private Label label60;
        private Label grd_res_4;
        private Label grddmc_4;
        private Panel panel15;
        private Label label93;
        private Label label81;
        private Label rd_3;
        private Label label64;
        private Label label56;
        private Label grd_res_3;
        private Label grddmc_3;
        private Panel panel16;
        private Label label45;
        private Label label91;
        private Label rd_2;
        private Label label67;
        private Label label59;
        private Label grd_res_2;
        private Label grddmc_2;
        private Panel panel17;
        private Label label44;
        private Label label77;
        private Label rd_1;
        private Label label63;
        private Label label55;
        private Label grd_res_1;
        private Label grddmc_1;
        private Panel pnlGeneral;
        private Label cnv1ct;
        private Label label106;
        private Label lsr_mo;
        private Label label46;
        private Label lsr_usn;
        private Label label43;
        private Panel panel8;
        private Label label42;
        private Label res7;
        private Label exec7;
        private Label cor7;
        private Label ang7;
        private Label label131;
        private Label label132;
        private Label label133;
        private Label label134;
        private Label label54;
        private Label txtdmc_8;
        private Panel panel7;
        private Label label36;
        private Label res6;
        private Label exec6;
        private Label cor6;
        private Label ang6;
        private Label label123;
        private Label label124;
        private Label label125;
        private Label label126;
        private Label label49;
        private Label txtdmc_7;
        private Panel panel6;
        private Label label35;
        private Label res5;
        private Label exec5;
        private Label cor5;
        private Label ang5;
        private Label label115;
        private Label label116;
        private Label label117;
        private Label label118;
        private Label label53;
        private Label txtdmc_6;
        private Panel panel5;
        private Label label30;
        private Label res4;
        private Label exec4;
        private Label cor4;
        private Label ang4;
        private Label label107;
        private Label label108;
        private Label label109;
        private Label label110;
        private Label label47;
        private Label txtdmc_5;
        private Panel panel4;
        private Label label24;
        private Label res3;
        private Label exec3;
        private Label cor3;
        private Label ang3;
        private Label label99;
        private Label label100;
        private Label label101;
        private Label label102;
        private Label label52;
        private Label txtdmc_4;
        private Panel panel3;
        private Label label23;
        private Label res2;
        private Label exec2;
        private Label cor2;
        private Label ang2;
        private Label label31;
        private Label label32;
        private Label label33;
        private Label label34;
        private Label label25;
        private Label txtdmc_3;
        private Panel panel2;
        private Label label21;
        private Label res1;
        private Label exec1;
        private Label cor1;
        private Label ang1;
        private Label label90;
        private Label label92;
        private Label label97;
        private Label label98;
        private Label label51;
        private Label txtdmc_2;
        private Panel pnlSupport;
        private Label label17;
        private Label res0;
        private Label exec0;
        private Label cor0;
        private Label ang0;
        private Label label88;
        private Label label86;
        private Label label84;
        private Label label82;
        private Label label16;
        private Label txtdmc_1;
        private Panel panel19;
        private Label machStatus;
        private Button ClearallButton;
    }
}