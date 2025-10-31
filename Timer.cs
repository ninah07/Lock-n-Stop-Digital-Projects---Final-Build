
using System.Windows.Forms;
using Utilities;
using System;
using System.IO;
using System.Reflection; 
using Microsoft.VisualBasic; 


namespace projectLocknStop
{

    public partial class Timer : Form
    {
        globalKeyboardHook gkh = new globalKeyboardHook(); 
        private int countdownTimer = 0; 
        private int countdownBreakTimer = 0; 
        private string EscKeyEnable = "Disable";
        private List<string> frames = new List<string>(new String[] {"Bear1", "Bear2", "Bear3", "Bear4", "Bear5", "Bear6", "Bear7", "Bear8", "Bear9"});
        private int currFrame = 0; 

        public Timer()
        {
            InitializeComponent();
        }

        public void LoadSettingInfo() //reading setting info that we store / save to and from the txt file
        {

            string fileName = ".\\Settings.txt"; 
            System.IO.StreamReader file = new System.IO.StreamReader(fileName);

            int lineNum = 4;
            string lineString = null;

            for (int i = 1; i <= lineNum; i++)
            {
                lineString = file.ReadLine();

                if (i == 1) // focus time value is on line 1
                {
                    string[] strFocus = lineString.Split('=');
                    Globalvariables.FocusVal = strFocus[1];
                    countdownTimer = Convert.ToInt32(Globalvariables.FocusVal);
                }
                else if (i == 2) // break time value is on line 2
                {
                    string[] strBreak = lineString.Split('=');
                    Globalvariables.BreakVal = strBreak[1];
                    countdownBreakTimer = Convert.ToInt32(Globalvariables.BreakVal);
                }
                else if (i == 3) // esc key enable indicator is on line 3
                {
                    string[] strEscKey = lineString.Split('=');
                    Globalvariables.EscKeyVal = strEscKey[1];
                    EscKeyEnable = Globalvariables.EscKeyVal;
                }
                else if (i == 4)
                {
                    string[] strPassw = lineString.Split('=');
                    Globalvariables.AdminPasswVal = strPassw[1];
                }
            }
            file.Close();
        }

        private void Timer_Load(object sender, EventArgs e)
        {
            // when form load we need to know what the focus and break time is and store them in the global variable
            LoadSettingInfo();
        }

        private void remainingTime_Tick(object sender, EventArgs e)
        {

            countdownTimer--;

            if (countdownTimer >= 0)
            {
                gkh.unhook();
                TimeSpan remainingTime = TimeSpan.FromSeconds(countdownTimer);
                lblRemainingTime.Text = remainingTime.ToString(@"hh\:mm\:ss");
                if (countdownTimer == 30)
                {
                    MessageBox.Show("30 seconds remaining. Prepare for a break :)");
                }

            }

            else
            {
                remainingTime.Stop();
                lblRemainingTime.Visible = false;
                lblRemainingBreakTime.Visible = true;
                lblFocus.Visible = false;
                lblBreak.Visible = true;
                lblDisable.Visible = true;
                countdownBreakTimer = Convert.ToInt32(Globalvariables.BreakVal); 
                remainingBreakTime.Start();
                remainingBreakTime_Tick(sender, e);

                gkh.hook();

                gkh.HookedKeys.Add(Keys.A);
                gkh.HookedKeys.Add(Keys.B);
                gkh.HookedKeys.Add(Keys.C);
                gkh.HookedKeys.Add(Keys.D);
                gkh.HookedKeys.Add(Keys.E);
                gkh.HookedKeys.Add(Keys.F);
                gkh.HookedKeys.Add(Keys.G);
                gkh.HookedKeys.Add(Keys.H);
                gkh.HookedKeys.Add(Keys.I);
                gkh.HookedKeys.Add(Keys.J);
                gkh.HookedKeys.Add(Keys.K);
                gkh.HookedKeys.Add(Keys.L);
                gkh.HookedKeys.Add(Keys.M);
                gkh.HookedKeys.Add(Keys.N);
                gkh.HookedKeys.Add(Keys.O);
                gkh.HookedKeys.Add(Keys.P);
                gkh.HookedKeys.Add(Keys.Q);
                gkh.HookedKeys.Add(Keys.R);
                gkh.HookedKeys.Add(Keys.S);
                gkh.HookedKeys.Add(Keys.T);
                gkh.HookedKeys.Add(Keys.U);
                gkh.HookedKeys.Add(Keys.V);
                gkh.HookedKeys.Add(Keys.W);
                gkh.HookedKeys.Add(Keys.X);
                gkh.HookedKeys.Add(Keys.Y);
                gkh.HookedKeys.Add(Keys.Z);
                gkh.HookedKeys.Add(Keys.Left);
                gkh.HookedKeys.Add(Keys.Right);
                gkh.HookedKeys.Add(Keys.Up);
                gkh.HookedKeys.Add(Keys.Down);
                gkh.HookedKeys.Add(Keys.Enter);
                gkh.HookedKeys.Add(Keys.Tab);
                gkh.HookedKeys.Add(Keys.ControlKey);
                gkh.HookedKeys.Add(Keys.Alt);
                gkh.HookedKeys.Add(Keys.Delete);
                gkh.HookedKeys.Add(Keys.Back);
                gkh.HookedKeys.Add(Keys.Insert);
                gkh.HookedKeys.Add(Keys.Space);

                gkh.KeyDown += new KeyEventHandler(gkh_KeyDown);
                gkh.KeyUp += new KeyEventHandler(gkh_KeyUp);

            }
        }

        private void remainingBreakTime_Tick(object sender, EventArgs e)
        {
            countdownBreakTimer--;

            if (countdownBreakTimer >= 0)
            {
                TimeSpan remainingBreakTime = TimeSpan.FromSeconds(countdownBreakTimer);
                lblRemainingBreakTime.Text = remainingBreakTime.ToString(@"hh\:mm\:ss");
            }

            else
            {
                remainingBreakTime.Stop();
                lblRemainingTime.Visible = true;
                lblRemainingBreakTime.Visible = false;
                lblFocus.Visible = true;
                lblBreak.Visible = false;
                lblDisable.Visible = false;
                countdownTimer = Convert.ToInt32(Globalvariables.FocusVal); 
                remainingTime.Start();
            }
        }

        void gkh_KeyUp(object sender, KeyEventArgs e)
        {
            e.Handled = true; 
        }

        void gkh_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true; 
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            LoadSettingInfo();
            remainingTime.Start(); 
            btnStart.Enabled = false;
            btnSetting.Enabled = false;
            btnStart.BackColor = Color.WhiteSmoke;
            btnSetting.BackColor = Color.WhiteSmoke;
            this.ControlBox = false; 
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            string passw = Interaction.InputBox("Please enter password", "Setting Access", "", -1, -1);
            //open the setting form to allow update to settings if the password entered the same as the one stored in setting
            if (passw == Globalvariables.AdminPasswVal)
            {
                Setting SettingForm = new Setting();
                SettingForm.Show();
            }
            else
            {
                MessageBox.Show("Sorry, password not matched. Cannot access Settings.");
            }

        }

        // this is to handle the hotkey to let Shift+Esc to work
        private static int _hotkeyId = 0;

        private Action _callback;
        public void Register(int modifier, Keys key, Action callback)
        {
            _hotkeyId = this.GetHashCode(); // A unique ID for the hotkey
            _callback = callback;
            HotKeyManager.RegisterHotKey(this.Handle, _hotkeyId, modifier, (int)key);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == HotKeyManager.WM_HOTKEY && (int)m.WParam == _hotkeyId)
            {
                _callback?.Invoke();
            }
            base.WndProc(ref m);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            HotKeyManager.UnregisterHotKey(this.Handle, _hotkeyId);
            base.OnHandleDestroyed(e);
        }

        private void animationTimer_Tick(object sender, EventArgs e)
        {
            currFrame = ((currFrame + 1) % frames.Count());
            Bitmap bmp = (Bitmap)Properties.Resources.ResourceManager.GetObject(frames[currFrame]);
            frameImage.Image = bmp; 
        }
    }

    public static class Globalvariables
    {
        public static string FocusVal = "";
        public static string BreakVal = "";
        public static string EscKeyVal = "";
        public static string AdminPasswVal = "";
    }
}
