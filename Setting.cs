using System;
using System.IO;
using System.Reflection;
using System.Xml; // allow the read and write to file

namespace projectLocknStop
{



    public partial class Setting : Form
    {
        public Setting()
        {
            InitializeComponent();
        }

        private void Setting_load(object sender, EventArgs e)
        {
            txtFocus.Text = Globalvariables.FocusVal;
            txtBreak.Text = Globalvariables.BreakVal;
            if (Globalvariables.EscKeyVal == "Enable")
            {
                cbEnableEsc.Checked = true;
            }
            txtAdmPassword.Text = Globalvariables.AdminPasswVal;

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fileName = ".\\Settings.txt"; 
            string enableEscKey = "";
            if (cbEnableEsc.CheckState == CheckState.Checked)
            {
                enableEscKey = "Enable";
            }
            else
            {
                enableEscKey = "Disable";
            }

            string SettingString = "Focus=" + txtFocus.Text + "\n" + "Break=" + txtBreak.Text + "\n" + "EscKey=" + enableEscKey + "\n" + "AdminPassw=" + txtAdmPassword.Text;
            MessageBox.Show("Settings saved.");
            System.IO.StreamWriter file = new System.IO.StreamWriter(fileName);
            file.WriteLine(SettingString);
            file.Close();
            this.Close();  
        }

        private void txtAdmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFocus_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtBreak_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
