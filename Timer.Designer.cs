namespace projectLocknStop
{
    partial class Timer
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
            components = new System.ComponentModel.Container();
            lblRemainingTime = new Label();
            remainingTime = new System.Windows.Forms.Timer(components);
            remainingBreakTime = new System.Windows.Forms.Timer(components);
            lblRemainingBreakTime = new Label();
            lblRemain = new Label();
            lblFocus = new Label();
            lblBreak = new Label();
            lblDisable = new Label();
            btnStart = new Button();
            btnSetting = new Button();
            animationTimer = new System.Windows.Forms.Timer(components);
            frameImage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)frameImage).BeginInit();
            SuspendLayout();
            // 
            // lblRemainingTime
            // 
            lblRemainingTime.AutoSize = true;
            lblRemainingTime.Font = new Font("Georgia", 16.2F, FontStyle.Bold);
            lblRemainingTime.ForeColor = Color.WhiteSmoke;
            lblRemainingTime.Location = new Point(310, 153);
            lblRemainingTime.Name = "lblRemainingTime";
            lblRemainingTime.Size = new Size(179, 38);
            lblRemainingTime.TabIndex = 0;
            lblRemainingTime.Text = "00:00:00";
            // 
            // remainingTime
            // 
            remainingTime.Interval = 1000;
            remainingTime.Tick += remainingTime_Tick;
            // 
            // remainingBreakTime
            // 
            remainingBreakTime.Interval = 1000;
            remainingBreakTime.Tick += remainingBreakTime_Tick;
            // 
            // lblRemainingBreakTime
            // 
            lblRemainingBreakTime.AutoSize = true;
            lblRemainingBreakTime.Font = new Font("Georgia", 16.2F, FontStyle.Bold);
            lblRemainingBreakTime.ForeColor = Color.WhiteSmoke;
            lblRemainingBreakTime.Location = new Point(310, 153);
            lblRemainingBreakTime.Name = "lblRemainingBreakTime";
            lblRemainingBreakTime.Size = new Size(179, 38);
            lblRemainingBreakTime.TabIndex = 1;
            lblRemainingBreakTime.Text = "00:00:00";
            lblRemainingBreakTime.Visible = false;
            // 
            // lblRemain
            // 
            lblRemain.AutoSize = true;
            lblRemain.Font = new Font("Georgia", 10F, FontStyle.Bold);
            lblRemain.ForeColor = Color.WhiteSmoke;
            lblRemain.Location = new Point(340, 213);
            lblRemain.Name = "lblRemain";
            lblRemain.Size = new Size(117, 24);
            lblRemain.TabIndex = 2;
            lblRemain.Text = "remaining";
            // 
            // lblFocus
            // 
            lblFocus.AutoSize = true;
            lblFocus.Font = new Font("Georgia", 16.2F, FontStyle.Bold);
            lblFocus.ForeColor = Color.WhiteSmoke;
            lblFocus.Location = new Point(306, 88);
            lblFocus.Name = "lblFocus";
            lblFocus.Size = new Size(202, 38);
            lblFocus.TabIndex = 3;
            lblFocus.Text = "focus time ";
            // 
            // lblBreak
            // 
            lblBreak.AutoSize = true;
            lblBreak.Font = new Font("Georgia", 16.2F, FontStyle.Bold);
            lblBreak.ForeColor = Color.WhiteSmoke;
            lblBreak.Location = new Point(300, 88);
            lblBreak.Name = "lblBreak";
            lblBreak.Size = new Size(201, 38);
            lblBreak.TabIndex = 4;
            lblBreak.Text = "break time";
            lblBreak.Visible = false;
            // 
            // lblDisable
            // 
            lblDisable.AutoSize = true;
            lblDisable.Font = new Font("Georgia", 10F, FontStyle.Bold);
            lblDisable.ForeColor = Color.Maroon;
            lblDisable.Location = new Point(286, 268);
            lblDisable.Name = "lblDisable";
            lblDisable.Size = new Size(231, 24);
            lblDisable.TabIndex = 5;
            lblDisable.Text = "keyboard is LOCKED.";
            lblDisable.Visible = false;
            // 
            // btnStart
            // 
            btnStart.Cursor = Cursors.Hand;
            btnStart.Font = new Font("Georgia", 9F);
            btnStart.Location = new Point(354, 315);
            btnStart.Margin = new Padding(4, 3, 4, 3);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(74, 40);
            btnStart.TabIndex = 6;
            btnStart.Text = "start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnSetting
            // 
            btnSetting.Cursor = Cursors.Hand;
            btnSetting.Font = new Font("Georgia", 7F);
            btnSetting.Location = new Point(707, 403);
            btnSetting.Margin = new Padding(4, 3, 4, 3);
            btnSetting.Name = "btnSetting";
            btnSetting.Size = new Size(80, 35);
            btnSetting.TabIndex = 7;
            btnSetting.Text = "admin";
            btnSetting.UseVisualStyleBackColor = true;
            btnSetting.Click += btnSetting_Click;
            // 
            // animationTimer
            // 
            animationTimer.Enabled = true;
            animationTimer.Interval = 145;
            animationTimer.Tick += animationTimer_Tick;
            // 
            // frameImage
            // 
            frameImage.Image = Properties.Resources.Bear1;
            frameImage.Location = new Point(12, 240);
            frameImage.Name = "frameImage";
            frameImage.Size = new Size(255, 240);
            frameImage.SizeMode = PictureBoxSizeMode.Zoom;
            frameImage.TabIndex = 8;
            frameImage.TabStop = false;
            // 
            // Timer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(800, 450);
            Controls.Add(frameImage);
            Controls.Add(btnSetting);
            Controls.Add(btnStart);
            Controls.Add(lblDisable);
            Controls.Add(lblBreak);
            Controls.Add(lblFocus);
            Controls.Add(lblRemain);
            Controls.Add(lblRemainingTime);
            Controls.Add(lblRemainingBreakTime);
            Name = "Timer";
            Text = "Lock 'n' Stop";
            Load += Timer_Load;
            ((System.ComponentModel.ISupportInitialize)frameImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRemainingTime;
        private System.Windows.Forms.Timer remainingTime;
        private System.Windows.Forms.Timer remainingBreakTime;
        private Label lblRemainingBreakTime;
        private Label lblRemain;
        private Label lblFocus;
        private Label lblBreak;
        private Label lblDisable;
        private Button btnStart;
        private Button btnSetting;
        private System.Windows.Forms.Timer animationTimer;
        private PictureBox frameImage;
    }
}
