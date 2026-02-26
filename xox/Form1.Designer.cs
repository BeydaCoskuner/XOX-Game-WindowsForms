namespace xox
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btn0 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.tblBoard = new System.Windows.Forms.TableLayoutPanel();
            this.cmbGameMode = new System.Windows.Forms.ComboBox();
            this.rdbX = new System.Windows.Forms.RadioButton();
            this.rdbY = new System.Windows.Forms.RadioButton();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblTimerP1 = new System.Windows.Forms.Label();
            this.btnBonusP1 = new System.Windows.Forms.Button();
            this.btnBonusP2 = new System.Windows.Forms.Button();
            this.lblTimerP2 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.turnTimer = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlOnline = new System.Windows.Forms.Panel();
            this.btnconnect = new System.Windows.Forms.Button();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtOpponentIP = new System.Windows.Forms.TextBox();
            this.txtMyIP = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tblBoard.SuspendLayout();
            this.pnlOnline.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn0
            // 
            this.btn0.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn0.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btn0.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn0.Location = new System.Drawing.Point(10, 10);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(91, 91);
            this.btn0.TabIndex = 0;
            this.btn0.UseVisualStyleBackColor = false;
            this.btn0.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn1
            // 
            this.btn1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn1.Location = new System.Drawing.Point(122, 10);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(91, 91);
            this.btn1.TabIndex = 1;
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn2
            // 
            this.btn2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn2.Location = new System.Drawing.Point(231, 10);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(91, 91);
            this.btn2.TabIndex = 2;
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn3
            // 
            this.btn3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn3.Location = new System.Drawing.Point(231, 122);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(91, 91);
            this.btn3.TabIndex = 3;
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn4
            // 
            this.btn4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4.Location = new System.Drawing.Point(122, 122);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(91, 91);
            this.btn4.TabIndex = 4;
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn5
            // 
            this.btn5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn5.Location = new System.Drawing.Point(10, 122);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(91, 91);
            this.btn5.TabIndex = 5;
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn6
            // 
            this.btn6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6.Location = new System.Drawing.Point(10, 231);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(91, 91);
            this.btn6.TabIndex = 6;
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn7
            // 
            this.btn7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7.Location = new System.Drawing.Point(122, 231);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(91, 91);
            this.btn7.TabIndex = 7;
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.BoardClick);
            // 
            // btn8
            // 
            this.btn8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn8.Location = new System.Drawing.Point(231, 231);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(91, 91);
            this.btn8.TabIndex = 8;
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.BoardClick);
            // 
            // tblBoard
            // 
            this.tblBoard.ColumnCount = 3;
            this.tblBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.tblBoard.Controls.Add(this.btn0, 0, 0);
            this.tblBoard.Controls.Add(this.btn8, 2, 2);
            this.tblBoard.Controls.Add(this.btn7, 1, 2);
            this.tblBoard.Controls.Add(this.btn2, 2, 0);
            this.tblBoard.Controls.Add(this.btn6, 0, 2);
            this.tblBoard.Controls.Add(this.btn3, 2, 1);
            this.tblBoard.Controls.Add(this.btn5, 0, 1);
            this.tblBoard.Controls.Add(this.btn1, 1, 0);
            this.tblBoard.Controls.Add(this.btn4, 1, 1);
            this.tblBoard.Location = new System.Drawing.Point(424, 49);
            this.tblBoard.Name = "tblBoard";
            this.tblBoard.RowCount = 3;
            this.tblBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tblBoard.Size = new System.Drawing.Size(330, 330);
            this.tblBoard.TabIndex = 9;
            // 
            // cmbGameMode
            // 
            this.cmbGameMode.BackColor = System.Drawing.SystemColors.MenuBar;
            this.cmbGameMode.FormattingEnabled = true;
            this.cmbGameMode.Items.AddRange(new object[] {
            "Player vs Player",
            "Player vs Computer",
            "Online"});
            this.cmbGameMode.Location = new System.Drawing.Point(12, 58);
            this.cmbGameMode.Name = "cmbGameMode";
            this.cmbGameMode.Size = new System.Drawing.Size(148, 24);
            this.cmbGameMode.TabIndex = 10;
            this.cmbGameMode.Text = "Oyun Modu Seçiniz";
            this.cmbGameMode.SelectedIndexChanged += new System.EventHandler(this.cmbGameMode_SelectedIndexChanged);
            // 
            // rdbX
            // 
            this.rdbX.AutoSize = true;
            this.rdbX.Checked = true;
            this.rdbX.Location = new System.Drawing.Point(195, 60);
            this.rdbX.Name = "rdbX";
            this.rdbX.Size = new System.Drawing.Size(36, 20);
            this.rdbX.TabIndex = 11;
            this.rdbX.TabStop = true;
            this.rdbX.Text = "X";
            this.rdbX.UseVisualStyleBackColor = true;
            // 
            // rdbY
            // 
            this.rdbY.AutoSize = true;
            this.rdbY.Location = new System.Drawing.Point(260, 59);
            this.rdbY.Name = "rdbY";
            this.rdbY.Size = new System.Drawing.Size(38, 20);
            this.rdbY.TabIndex = 12;
            this.rdbY.TabStop = true;
            this.rdbY.Text = "O";
            this.rdbY.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.Silver;
            this.btnStart.Location = new System.Drawing.Point(333, 49);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(85, 43);
            this.btnStart.TabIndex = 13;
            this.btnStart.Text = "Başlat";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Silver;
            this.btnReset.Location = new System.Drawing.Point(338, 117);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(80, 43);
            this.btnReset.TabIndex = 14;
            this.btnReset.Text = "Yeniden Oyna";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblTimerP1
            // 
            this.lblTimerP1.AutoSize = true;
            this.lblTimerP1.Location = new System.Drawing.Point(83, 117);
            this.lblTimerP1.Name = "lblTimerP1";
            this.lblTimerP1.Size = new System.Drawing.Size(21, 16);
            this.lblTimerP1.TabIndex = 15;
            this.lblTimerP1.Text = "30";
            // 
            // btnBonusP1
            // 
            this.btnBonusP1.Location = new System.Drawing.Point(122, 110);
            this.btnBonusP1.Name = "btnBonusP1";
            this.btnBonusP1.Size = new System.Drawing.Size(58, 30);
            this.btnBonusP1.TabIndex = 16;
            this.btnBonusP1.Text = "+10s";
            this.btnBonusP1.UseVisualStyleBackColor = true;
            this.btnBonusP1.Click += new System.EventHandler(this.btnBonusP1_Click);
            // 
            // btnBonusP2
            // 
            this.btnBonusP2.Location = new System.Drawing.Point(122, 155);
            this.btnBonusP2.Name = "btnBonusP2";
            this.btnBonusP2.Size = new System.Drawing.Size(58, 27);
            this.btnBonusP2.TabIndex = 17;
            this.btnBonusP2.Text = "+10s";
            this.btnBonusP2.UseVisualStyleBackColor = true;
            this.btnBonusP2.Click += new System.EventHandler(this.btnBonusP2_Click);
            // 
            // lblTimerP2
            // 
            this.lblTimerP2.AutoSize = true;
            this.lblTimerP2.Location = new System.Drawing.Point(83, 166);
            this.lblTimerP2.Name = "lblTimerP2";
            this.lblTimerP2.Size = new System.Drawing.Size(21, 16);
            this.lblTimerP2.TabIndex = 18;
            this.lblTimerP2.Text = "30";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(202, 171);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(116, 16);
            this.lblStatus.TabIndex = 19;
            this.lblStatus.Text = "Durum: Bekleniyor";
            // 
            // turnTimer
            // 
            this.turnTimer.Interval = 1000;
            this.turnTimer.Tick += new System.EventHandler(this.turnTimer_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 20;
            this.label1.Text = "Oyuncu 1:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 16);
            this.label2.TabIndex = 21;
            this.label2.Text = "Oyuncu 2:";
            // 
            // pnlOnline
            // 
            this.pnlOnline.Controls.Add(this.btnconnect);
            this.pnlOnline.Controls.Add(this.txtPort);
            this.pnlOnline.Controls.Add(this.label5);
            this.pnlOnline.Controls.Add(this.txtOpponentIP);
            this.pnlOnline.Controls.Add(this.txtMyIP);
            this.pnlOnline.Controls.Add(this.label4);
            this.pnlOnline.Controls.Add(this.label3);
            this.pnlOnline.Location = new System.Drawing.Point(18, 231);
            this.pnlOnline.Name = "pnlOnline";
            this.pnlOnline.Size = new System.Drawing.Size(390, 165);
            this.pnlOnline.TabIndex = 22;
            // 
            // btnconnect
            // 
            this.btnconnect.BackColor = System.Drawing.Color.Silver;
            this.btnconnect.Location = new System.Drawing.Point(265, 49);
            this.btnconnect.Name = "btnconnect";
            this.btnconnect.Size = new System.Drawing.Size(79, 39);
            this.btnconnect.TabIndex = 6;
            this.btnconnect.Text = "Bağlan";
            this.btnconnect.UseVisualStyleBackColor = false;
            this.btnconnect.Click += new System.EventHandler(this.btnconnect_Click);
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(104, 117);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 22);
            this.txtPort.TabIndex = 5;
            this.txtPort.Text = "5000";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Port:";
            // 
            // txtOpponentIP
            // 
            this.txtOpponentIP.Location = new System.Drawing.Point(104, 73);
            this.txtOpponentIP.Name = "txtOpponentIP";
            this.txtOpponentIP.Size = new System.Drawing.Size(100, 22);
            this.txtOpponentIP.TabIndex = 3;
            // 
            // txtMyIP
            // 
            this.txtMyIP.Location = new System.Drawing.Point(105, 29);
            this.txtMyIP.Name = "txtMyIP";
            this.txtMyIP.ReadOnly = true;
            this.txtMyIP.Size = new System.Drawing.Size(100, 22);
            this.txtMyIP.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 73);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Oyuncu 2 IP:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Oyuncu 1 IP:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlOnline);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblTimerP2);
            this.Controls.Add(this.btnBonusP2);
            this.Controls.Add(this.btnBonusP1);
            this.Controls.Add(this.lblTimerP1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.rdbY);
            this.Controls.Add(this.rdbX);
            this.Controls.Add(this.cmbGameMode);
            this.Controls.Add(this.tblBoard);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tblBoard.ResumeLayout(false);
            this.pnlOnline.ResumeLayout(false);
            this.pnlOnline.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.TableLayoutPanel tblBoard;
        private System.Windows.Forms.ComboBox cmbGameMode;
        private System.Windows.Forms.RadioButton rdbX;
        private System.Windows.Forms.RadioButton rdbY;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblTimerP1;
        private System.Windows.Forms.Button btnBonusP1;
        private System.Windows.Forms.Button btnBonusP2;
        private System.Windows.Forms.Label lblTimerP2;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer turnTimer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlOnline;
        private System.Windows.Forms.TextBox txtMyIP;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnconnect;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtOpponentIP;
    }
}

