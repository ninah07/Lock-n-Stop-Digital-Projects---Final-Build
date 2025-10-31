namespace projectLocknStop
{
    partial class Setting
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
            lblFocus = new Label();
            lblBreak = new Label();
            txtFocus = new TextBox();
            txtBreak = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            cbEnableEsc = new CheckBox();
            lblAdmPassword = new Label();
            txtAdmPassword = new TextBox();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // lblFocus
            // 
            lblFocus.AutoSize = true;
            lblFocus.Font = new Font("Georgia", 9F);
            lblFocus.ForeColor = SystemColors.ControlDarkDark;
            lblFocus.Location = new Point(255, 100);
            lblFocus.Margin = new Padding(4, 0, 4, 0);
            lblFocus.Name = "lblFocus";
            lblFocus.Size = new Size(114, 21);
            lblFocus.TabIndex = 0;
            lblFocus.Text = "focus period:";
            // 
            // lblBreak
            // 
            lblBreak.AutoSize = true;
            lblBreak.Font = new Font("Georgia", 9F);
            lblBreak.ForeColor = SystemColors.ControlDarkDark;
            lblBreak.Location = new Point(258, 176);
            lblBreak.Margin = new Padding(4, 0, 4, 0);
            lblBreak.Name = "lblBreak";
            lblBreak.Size = new Size(116, 21);
            lblBreak.TabIndex = 1;
            lblBreak.Text = "break period:";
            // 
            // txtFocus
            // 
            txtFocus.Cursor = Cursors.IBeam;
            txtFocus.Font = new Font("Georgia", 9F);
            txtFocus.Location = new Point(377, 94);
            txtFocus.Margin = new Padding(4, 5, 4, 5);
            txtFocus.Name = "txtFocus";
            txtFocus.Size = new Size(141, 28);
            txtFocus.TabIndex = 2;
            txtFocus.KeyPress += txtFocus_KeyPress;
            // 
            // txtBreak
            // 
            txtBreak.Cursor = Cursors.IBeam;
            txtBreak.Font = new Font("Georgia", 9F);
            txtBreak.Location = new Point(377, 166);
            txtBreak.Margin = new Padding(4, 5, 4, 5);
            txtBreak.Name = "txtBreak";
            txtBreak.Size = new Size(141, 28);
            txtBreak.TabIndex = 3;
            txtBreak.KeyPress += txtBreak_KeyPress;
            // 
            // btnSave
            // 
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Georgia", 9F);
            btnSave.ForeColor = SystemColors.ControlDarkDark;
            btnSave.Location = new Point(249, 421);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(184, 38);
            btnSave.TabIndex = 4;
            btnSave.Text = "save and close";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Georgia", 9F);
            btnCancel.ForeColor = SystemColors.ControlDarkDark;
            btnCancel.Location = new Point(462, 421);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(107, 38);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 9F);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(249, 249);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(120, 21);
            label1.TabIndex = 6;
            label1.Text = "esc key to exit";
            // 
            // cbEnableEsc
            // 
            cbEnableEsc.AutoSize = true;
            cbEnableEsc.Cursor = Cursors.Hand;
            cbEnableEsc.Font = new Font("Georgia", 9F);
            cbEnableEsc.Location = new Point(377, 248);
            cbEnableEsc.Margin = new Padding(4, 5, 4, 5);
            cbEnableEsc.Name = "cbEnableEsc";
            cbEnableEsc.Size = new Size(89, 25);
            cbEnableEsc.TabIndex = 7;
            cbEnableEsc.Text = "enable";
            cbEnableEsc.UseVisualStyleBackColor = true;
            // 
            // lblAdmPassword
            // 
            lblAdmPassword.AutoSize = true;
            lblAdmPassword.Font = new Font("Georgia", 9F);
            lblAdmPassword.ForeColor = SystemColors.ControlDarkDark;
            lblAdmPassword.Location = new Point(223, 329);
            lblAdmPassword.Margin = new Padding(4, 0, 4, 0);
            lblAdmPassword.Name = "lblAdmPassword";
            lblAdmPassword.Size = new Size(146, 21);
            lblAdmPassword.TabIndex = 8;
            lblAdmPassword.Text = "admin password:";
            // 
            // txtAdmPassword
            // 
            txtAdmPassword.Cursor = Cursors.IBeam;
            txtAdmPassword.Font = new Font("Georgia", 9F);
            txtAdmPassword.Location = new Point(377, 323);
            txtAdmPassword.Margin = new Padding(4, 5, 4, 5);
            txtAdmPassword.Name = "txtAdmPassword";
            txtAdmPassword.Size = new Size(141, 28);
            txtAdmPassword.TabIndex = 9;
            txtAdmPassword.TextChanged += txtAdmPassword_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 7F);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(525, 108);
            label2.Name = "label2";
            label2.Size = new Size(58, 17);
            label2.TabIndex = 10;
            label2.Text = "seconds";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 7F);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(525, 180);
            label3.Name = "label3";
            label3.Size = new Size(58, 17);
            label3.TabIndex = 11;
            label3.Text = "seconds";
            // 
            // Setting
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(837, 547);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtAdmPassword);
            Controls.Add(lblAdmPassword);
            Controls.Add(cbEnableEsc);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtBreak);
            Controls.Add(txtFocus);
            Controls.Add(lblBreak);
            Controls.Add(lblFocus);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Setting";
            Text = "Settings";
            Load += Setting_load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFocus;
        private Label lblBreak;
        private TextBox txtFocus;
        private TextBox txtBreak;
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private CheckBox cbEnableEsc;
        private Label lblAdmPassword;
        private TextBox txtAdmPassword;
        private Label label2;
        private Label label3;
    }
}