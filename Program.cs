using System.ComponentModel;

namespace projectLocknStop
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            //reg hotkey and detect hotkey to exit if setting says so
            Timer hotkeyHandler = new Timer();
            // Register the hotkey: e.g., Shift + Escape as hot key
            hotkeyHandler.Register(HotKeyManager.MOD_SHIFT, Keys.Escape, () =>
            {
                // when hotkey pressed close the application if setting enable for use of this key to exit
                if (Globalvariables.EscKeyVal == "Enable")
                {
                    var answer = MessageBox.Show("You have chosen to exit the application. Would you like to proceed?",
                                "Exit",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question);

                    if (answer == DialogResult.Yes)
                    {
                        Application.Exit();
                    }
                }
            }); 

            Application.Run(new Timer());
        }
    }
}