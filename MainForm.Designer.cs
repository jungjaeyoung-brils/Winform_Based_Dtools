namespace CommunicationTool
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            tabProtocol = new TabControl();
            tabTcpClient = new TabPage();
            grpTcpClient = new GroupBox();
            lblTcpStatus = new Label();
            btnTcpDisconnect = new Button();
            btnTcpConnect = new Button();
            txtTcpPort = new TextBox();
            lblTcpPort = new Label();
            txtTcpIp = new TextBox();
            lblTcpIp = new Label();
            tabTcpServer = new TabPage();
            grpTcpServer = new GroupBox();
            lblServerStatus = new Label();
            btnServerStop = new Button();
            btnServerListen = new Button();
            txtServerPort = new TextBox();
            lblServerPort = new Label();
            txtServerIp = new TextBox();
            lblServerIp = new Label();
            tabSerial = new TabPage();
            tabUdp = new TabPage();
            tlpLog = new TableLayoutPanel();
            pnlLogHeader = new Panel();
            btnClearLog = new Button();
            lblLog = new Label();
            rtbLog = new RichTextBox();
            grpSend = new GroupBox();
            tlpSend = new TableLayoutPanel();
            pnlSendOptions = new Panel();
            chkLF = new CheckBox();
            chkCR = new CheckBox();
            rdoHex = new RadioButton();
            rdoAscii = new RadioButton();
            txtSend = new TextBox();
            btnSend = new Button();
            stsMain = new StatusStrip();
            tslStatus = new ToolStripStatusLabel();
            tslTxBytes = new ToolStripStatusLabel();
            tslRxBytes = new ToolStripStatusLabel();
            tlpMain.SuspendLayout();
            tabProtocol.SuspendLayout();
            tabTcpClient.SuspendLayout();
            grpTcpClient.SuspendLayout();
            tabTcpServer.SuspendLayout();
            grpTcpServer.SuspendLayout();
            tlpLog.SuspendLayout();
            pnlLogHeader.SuspendLayout();
            grpSend.SuspendLayout();
            tlpSend.SuspendLayout();
            pnlSendOptions.SuspendLayout();
            stsMain.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tabProtocol, 0, 0);
            tlpMain.Controls.Add(tlpLog, 0, 1);
            tlpMain.Controls.Add(grpSend, 0, 2);
            tlpMain.Controls.Add(stsMain, 0, 3);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(8);
            tlpMain.RowCount = 4;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tlpMain.Size = new Size(984, 749);
            tlpMain.TabIndex = 0;
            // 
            // tabProtocol
            // 
            tabProtocol.Controls.Add(tabTcpClient);
            tabProtocol.Controls.Add(tabTcpServer);
            tabProtocol.Controls.Add(tabSerial);
            tabProtocol.Controls.Add(tabUdp);
            tabProtocol.Dock = DockStyle.Fill;
            tabProtocol.Location = new Point(8, 8);
            tabProtocol.Margin = new Padding(0);
            tabProtocol.Name = "tabProtocol";
            tabProtocol.SelectedIndex = 0;
            tabProtocol.Size = new Size(968, 160);
            tabProtocol.TabIndex = 0;
            // 
            // tabTcpClient
            // 
            tabTcpClient.Controls.Add(grpTcpClient);
            tabTcpClient.Location = new Point(4, 26);
            tabTcpClient.Name = "tabTcpClient";
            tabTcpClient.Padding = new Padding(8);
            tabTcpClient.Size = new Size(960, 130);
            tabTcpClient.TabIndex = 0;
            tabTcpClient.Text = "TCP Client";
            tabTcpClient.UseVisualStyleBackColor = true;
            // 
            // grpTcpClient
            // 
            grpTcpClient.Controls.Add(lblTcpStatus);
            grpTcpClient.Controls.Add(btnTcpDisconnect);
            grpTcpClient.Controls.Add(btnTcpConnect);
            grpTcpClient.Controls.Add(txtTcpPort);
            grpTcpClient.Controls.Add(lblTcpPort);
            grpTcpClient.Controls.Add(txtTcpIp);
            grpTcpClient.Controls.Add(lblTcpIp);
            grpTcpClient.Dock = DockStyle.Fill;
            grpTcpClient.Location = new Point(8, 8);
            grpTcpClient.Name = "grpTcpClient";
            grpTcpClient.Size = new Size(944, 114);
            grpTcpClient.TabIndex = 0;
            grpTcpClient.TabStop = false;
            grpTcpClient.Text = "Connection Setting";
            // 
            // lblTcpStatus
            // 
            lblTcpStatus.AutoSize = true;
            lblTcpStatus.ForeColor = Color.Red;
            lblTcpStatus.Location = new Point(17, 92);
            lblTcpStatus.Name = "lblTcpStatus";
            lblTcpStatus.Size = new Size(93, 19);
            lblTcpStatus.TabIndex = 6;
            lblTcpStatus.Text = "Disconnected";
            // 
            // btnTcpDisconnect
            // 
            btnTcpDisconnect.Enabled = false;
            btnTcpDisconnect.Location = new Point(609, 42);
            btnTcpDisconnect.Name = "btnTcpDisconnect";
            btnTcpDisconnect.Size = new Size(171, 36);
            btnTcpDisconnect.TabIndex = 5;
            btnTcpDisconnect.Text = "Disconnect";
            btnTcpDisconnect.UseVisualStyleBackColor = true;
            btnTcpDisconnect.Click += btnTcpDisconnect_Click;
            // 
            // btnTcpConnect
            // 
            btnTcpConnect.Location = new Point(435, 44);
            btnTcpConnect.Name = "btnTcpConnect";
            btnTcpConnect.Size = new Size(147, 34);
            btnTcpConnect.TabIndex = 4;
            btnTcpConnect.Text = "Connect";
            btnTcpConnect.UseVisualStyleBackColor = true;
            btnTcpConnect.Click += btnTcpConnect_Click;
            // 
            // txtTcpPort
            // 
            txtTcpPort.Location = new Point(247, 50);
            txtTcpPort.Name = "txtTcpPort";
            txtTcpPort.Size = new Size(154, 25);
            txtTcpPort.TabIndex = 3;
            txtTcpPort.Text = "5000";
            // 
            // lblTcpPort
            // 
            lblTcpPort.AutoSize = true;
            lblTcpPort.Location = new Point(247, 28);
            lblTcpPort.Name = "lblTcpPort";
            lblTcpPort.Size = new Size(35, 19);
            lblTcpPort.TabIndex = 2;
            lblTcpPort.Text = "Port";
            // 
            // txtTcpIp
            // 
            txtTcpIp.Location = new Point(17, 50);
            txtTcpIp.Name = "txtTcpIp";
            txtTcpIp.Size = new Size(199, 25);
            txtTcpIp.TabIndex = 1;
            txtTcpIp.Text = "127.0.0.1";
            // 
            // lblTcpIp
            // 
            lblTcpIp.AutoSize = true;
            lblTcpIp.Location = new Point(17, 28);
            lblTcpIp.Name = "lblTcpIp";
            lblTcpIp.Size = new Size(75, 19);
            lblTcpIp.TabIndex = 0;
            lblTcpIp.Text = "IP Address";
            // 
            // tabTcpServer
            // 
            tabTcpServer.Controls.Add(grpTcpServer);
            tabTcpServer.Location = new Point(4, 26);
            tabTcpServer.Name = "tabTcpServer";
            tabTcpServer.Padding = new Padding(8);
            tabTcpServer.Size = new Size(960, 130);
            tabTcpServer.TabIndex = 1;
            tabTcpServer.Text = "TCP Server";
            tabTcpServer.UseVisualStyleBackColor = true;
            // 
            // grpTcpServer
            // 
            grpTcpServer.Controls.Add(lblServerStatus);
            grpTcpServer.Controls.Add(btnServerStop);
            grpTcpServer.Controls.Add(btnServerListen);
            grpTcpServer.Controls.Add(txtServerPort);
            grpTcpServer.Controls.Add(lblServerPort);
            grpTcpServer.Controls.Add(txtServerIp);
            grpTcpServer.Controls.Add(lblServerIp);
            grpTcpServer.Dock = DockStyle.Fill;
            grpTcpServer.Location = new Point(8, 8);
            grpTcpServer.Name = "grpTcpServer";
            grpTcpServer.Size = new Size(944, 114);
            grpTcpServer.TabIndex = 0;
            grpTcpServer.TabStop = false;
            grpTcpServer.Text = "TCP Server Settings";
            // 
            // lblServerStatus
            // 
            lblServerStatus.AutoSize = true;
            lblServerStatus.ForeColor = Color.Red;
            lblServerStatus.Location = new Point(245, 72);
            lblServerStatus.Name = "lblServerStatus";
            lblServerStatus.Size = new Size(61, 19);
            lblServerStatus.TabIndex = 6;
            lblServerStatus.Text = "Stopped";
            // 
            // btnServerStop
            // 
            btnServerStop.Enabled = false;
            btnServerStop.Location = new Point(125, 65);
            btnServerStop.Name = "btnServerStop";
            btnServerStop.Size = new Size(100, 30);
            btnServerStop.TabIndex = 5;
            btnServerStop.Text = "Stop";
            btnServerStop.UseVisualStyleBackColor = true;
            btnServerStop.Click += btnServerStop_Click;
            // 
            // btnServerListen
            // 
            btnServerListen.Location = new Point(15, 65);
            btnServerListen.Name = "btnServerListen";
            btnServerListen.Size = new Size(100, 30);
            btnServerListen.TabIndex = 4;
            btnServerListen.Text = "Listen";
            btnServerListen.UseVisualStyleBackColor = true;
            btnServerListen.Click += btnServerListen_Click;
            // 
            // txtServerPort
            // 
            txtServerPort.Location = new Point(285, 26);
            txtServerPort.Name = "txtServerPort";
            txtServerPort.Size = new Size(80, 25);
            txtServerPort.TabIndex = 3;
            txtServerPort.Text = "5000";
            // 
            // lblServerPort
            // 
            lblServerPort.AutoSize = true;
            lblServerPort.Location = new Point(245, 30);
            lblServerPort.Name = "lblServerPort";
            lblServerPort.Size = new Size(35, 19);
            lblServerPort.TabIndex = 2;
            lblServerPort.Text = "Port";
            // 
            // txtServerIp
            // 
            txtServerIp.Location = new Point(75, 26);
            txtServerIp.Name = "txtServerIp";
            txtServerIp.Size = new Size(150, 25);
            txtServerIp.TabIndex = 1;
            txtServerIp.Text = "127.0.0.1";
            // 
            // lblServerIp
            // 
            lblServerIp.AutoSize = true;
            lblServerIp.Location = new Point(15, 30);
            lblServerIp.Name = "lblServerIp";
            lblServerIp.Size = new Size(53, 19);
            lblServerIp.TabIndex = 0;
            lblServerIp.Text = "Bind IP";
            // 
            // tabSerial
            // 
            tabSerial.Location = new Point(4, 24);
            tabSerial.Name = "tabSerial";
            tabSerial.Padding = new Padding(8);
            tabSerial.Size = new Size(960, 132);
            tabSerial.TabIndex = 2;
            tabSerial.Text = "Serial";
            tabSerial.UseVisualStyleBackColor = true;
            // 
            // tabUdp
            // 
            tabUdp.Location = new Point(4, 24);
            tabUdp.Name = "tabUdp";
            tabUdp.Padding = new Padding(8);
            tabUdp.Size = new Size(960, 132);
            tabUdp.TabIndex = 3;
            tabUdp.Text = "UDP";
            tabUdp.UseVisualStyleBackColor = true;
            // 
            // tlpLog
            // 
            tlpLog.ColumnCount = 1;
            tlpLog.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLog.Controls.Add(pnlLogHeader, 0, 0);
            tlpLog.Controls.Add(rtbLog, 0, 1);
            tlpLog.Dock = DockStyle.Fill;
            tlpLog.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpLog.Location = new Point(8, 171);
            tlpLog.Margin = new Padding(0, 3, 0, 3);
            tlpLog.Name = "tlpLog";
            tlpLog.RowCount = 2;
            tlpLog.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tlpLog.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLog.Size = new Size(968, 432);
            tlpLog.TabIndex = 1;
            // 
            // pnlLogHeader
            // 
            pnlLogHeader.Controls.Add(btnClearLog);
            pnlLogHeader.Controls.Add(lblLog);
            pnlLogHeader.Dock = DockStyle.Fill;
            pnlLogHeader.Location = new Point(0, 0);
            pnlLogHeader.Margin = new Padding(0);
            pnlLogHeader.Name = "pnlLogHeader";
            pnlLogHeader.Size = new Size(968, 35);
            pnlLogHeader.TabIndex = 0;
            // 
            // btnClearLog
            // 
            btnClearLog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearLog.Location = new Point(856, 3);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(100, 30);
            btnClearLog.TabIndex = 1;
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblLog.Location = new Point(3, 8);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(134, 17);
            lblLog.TabIndex = 0;
            lblLog.Text = "Communication Log";
            // 
            // rtbLog
            // 
            rtbLog.BackColor = Color.White;
            rtbLog.DetectUrls = false;
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbLog.ForeColor = Color.Black;
            rtbLog.HideSelection = false;
            rtbLog.Location = new Point(0, 35);
            rtbLog.Margin = new Padding(0);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(968, 397);
            rtbLog.TabIndex = 1;
            rtbLog.Text = "";
            rtbLog.WordWrap = false;
            // 
            // grpSend
            // 
            grpSend.Controls.Add(tlpSend);
            grpSend.Dock = DockStyle.Fill;
            grpSend.Location = new Point(8, 609);
            grpSend.Margin = new Padding(0, 3, 0, 3);
            grpSend.Name = "grpSend";
            grpSend.Padding = new Padding(8, 3, 8, 8);
            grpSend.Size = new Size(968, 104);
            grpSend.TabIndex = 2;
            grpSend.TabStop = false;
            grpSend.Text = "Send Data";
            // 
            // tlpSend
            // 
            tlpSend.ColumnCount = 2;
            tlpSend.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSend.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpSend.Controls.Add(pnlSendOptions, 0, 0);
            tlpSend.Controls.Add(txtSend, 0, 1);
            tlpSend.Controls.Add(btnSend, 1, 1);
            tlpSend.Dock = DockStyle.Fill;
            tlpSend.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpSend.Location = new Point(8, 21);
            tlpSend.Margin = new Padding(0);
            tlpSend.Name = "tlpSend";
            tlpSend.RowCount = 2;
            tlpSend.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpSend.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSend.Size = new Size(952, 75);
            tlpSend.TabIndex = 0;
            // 
            // pnlSendOptions
            // 
            tlpSend.SetColumnSpan(pnlSendOptions, 2);
            pnlSendOptions.Controls.Add(chkLF);
            pnlSendOptions.Controls.Add(chkCR);
            pnlSendOptions.Controls.Add(rdoHex);
            pnlSendOptions.Controls.Add(rdoAscii);
            pnlSendOptions.Dock = DockStyle.Fill;
            pnlSendOptions.Location = new Point(0, 0);
            pnlSendOptions.Margin = new Padding(0);
            pnlSendOptions.Name = "pnlSendOptions";
            pnlSendOptions.Size = new Size(952, 30);
            pnlSendOptions.TabIndex = 0;
            // 
            // chkLF
            // 
            chkLF.AutoSize = true;
            chkLF.Location = new Point(225, 3);
            chkLF.Name = "chkLF";
            chkLF.Size = new Size(42, 23);
            chkLF.TabIndex = 3;
            chkLF.Text = "LF";
            chkLF.UseVisualStyleBackColor = true;
            chkLF.CheckedChanged += chkLF_CheckedChanged;
            // 
            // chkCR
            // 
            chkCR.AutoSize = true;
            chkCR.Location = new Point(165, 3);
            chkCR.Name = "chkCR";
            chkCR.Size = new Size(46, 23);
            chkCR.TabIndex = 2;
            chkCR.Text = "CR";
            chkCR.UseVisualStyleBackColor = true;
            chkCR.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // rdoHex
            // 
            rdoHex.AutoSize = true;
            rdoHex.Location = new Point(85, 3);
            rdoHex.Name = "rdoHex";
            rdoHex.Size = new Size(52, 23);
            rdoHex.TabIndex = 1;
            rdoHex.Text = "HEX";
            rdoHex.UseVisualStyleBackColor = true;
            // 
            // rdoAscii
            // 
            rdoAscii.AutoSize = true;
            rdoAscii.Checked = true;
            rdoAscii.Location = new Point(3, 3);
            rdoAscii.Name = "rdoAscii";
            rdoAscii.Size = new Size(61, 23);
            rdoAscii.TabIndex = 0;
            rdoAscii.TabStop = true;
            rdoAscii.Text = "ASCII";
            rdoAscii.UseVisualStyleBackColor = true;
            // 
            // txtSend
            // 
            txtSend.Dock = DockStyle.Fill;
            txtSend.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSend.Location = new Point(0, 33);
            txtSend.Margin = new Padding(0, 3, 3, 0);
            txtSend.Multiline = true;
            txtSend.Name = "txtSend";
            txtSend.ScrollBars = ScrollBars.Vertical;
            txtSend.Size = new Size(839, 42);
            txtSend.TabIndex = 1;
            // 
            // btnSend
            // 
            btnSend.Dock = DockStyle.Fill;
            btnSend.Enabled = false;
            btnSend.Location = new Point(845, 33);
            btnSend.Margin = new Padding(3, 3, 0, 0);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(107, 42);
            btnSend.TabIndex = 2;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // stsMain
            // 
            stsMain.AutoSize = false;
            stsMain.Dock = DockStyle.Fill;
            stsMain.Items.AddRange(new ToolStripItem[] { tslStatus, tslTxBytes, tslRxBytes });
            stsMain.Location = new Point(8, 716);
            stsMain.Name = "stsMain";
            stsMain.Size = new Size(968, 25);
            stsMain.SizingGrip = false;
            stsMain.TabIndex = 3;
            stsMain.Text = "statusStrip1";
            // 
            // tslStatus
            // 
            tslStatus.ForeColor = Color.Red;
            tslStatus.Name = "tslStatus";
            tslStatus.Size = new Size(772, 20);
            tslStatus.Spring = true;
            tslStatus.Text = "Status: Disconnected";
            tslStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tslTxBytes
            // 
            tslTxBytes.BorderSides = ToolStripStatusLabelBorderSides.Left;
            tslTxBytes.Name = "tslTxBytes";
            tslTxBytes.Padding = new Padding(10, 0, 10, 0);
            tslTxBytes.Size = new Size(90, 20);
            tslTxBytes.Text = "\tTX: 0 Bytes";
            // 
            // tslRxBytes
            // 
            tslRxBytes.BorderSides = ToolStripStatusLabelBorderSides.Left;
            tslRxBytes.Name = "tslRxBytes";
            tslRxBytes.Padding = new Padding(10, 0, 10, 0);
            tslRxBytes.Size = new Size(91, 20);
            tslRxBytes.Text = "RX: 0 Bytes";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 749);
            Controls.Add(tlpMain);
            Font = new Font("맑은 고딕", 10F, FontStyle.Regular, GraphicsUnit.Point, 129);
            MinimumSize = new Size(800, 675);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Communication Tool";
            FormClosing += MainForm_FormClosing;
            tlpMain.ResumeLayout(false);
            tabProtocol.ResumeLayout(false);
            tabTcpClient.ResumeLayout(false);
            grpTcpClient.ResumeLayout(false);
            grpTcpClient.PerformLayout();
            tabTcpServer.ResumeLayout(false);
            grpTcpServer.ResumeLayout(false);
            grpTcpServer.PerformLayout();
            tlpLog.ResumeLayout(false);
            pnlLogHeader.ResumeLayout(false);
            pnlLogHeader.PerformLayout();
            grpSend.ResumeLayout(false);
            tlpSend.ResumeLayout(false);
            tlpSend.PerformLayout();
            pnlSendOptions.ResumeLayout(false);
            pnlSendOptions.PerformLayout();
            stsMain.ResumeLayout(false);
            stsMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private TabControl tabProtocol;
        private TabPage tabTcpClient;
        private TabPage tabTcpServer;
        private TabPage tabSerial;
        private TabPage tabUdp;
        private GroupBox grpTcpClient;
        private TextBox txtTcpPort;
        private Label lblTcpPort;
        private TextBox txtTcpIp;
        private Label lblTcpIp;
        private Label lblTcpStatus;
        private Button btnTcpDisconnect;
        private Button btnTcpConnect;
        private TableLayoutPanel tlpLog;
        private Panel pnlLogHeader;
        private Button btnClearLog;
        private Label lblLog;
        private RichTextBox rtbLog;
        private GroupBox grpSend;
        private TableLayoutPanel tlpSend;
        private Panel pnlSendOptions;
        private CheckBox chkLF;
        private CheckBox chkCR;
        private RadioButton rdoHex;
        private RadioButton rdoAscii;
        private TextBox txtSend;
        private Button btnSend;
        private StatusStrip stsMain;
        private ToolStripStatusLabel tslStatus;
        private ToolStripStatusLabel tslTxBytes;
        private ToolStripStatusLabel tslRxBytes;
        private GroupBox grpTcpServer;
        private TextBox txtServerPort;
        private Label lblServerPort;
        private TextBox txtServerIp;
        private Label lblServerIp;
        private Button btnServerStop;
        private Button btnServerListen;
        private Label lblServerStatus;
    }
}
