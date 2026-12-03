using IniParser;
using System;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static Worms2_Settings.Main;

namespace Worms2_Settings
{
    internal static class Program
    {
        private static Mutex mutex = null;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
         static void Main(string[] args)
        {
            const string appName = "Worms 2 Settings";
            bool createdNew;

            mutex = new Mutex(true, appName, out createdNew);

            if (!createdNew) {
                //app is already running! Exiting the application
                return;
            }
            if (args.Length > 0 && args[0] == "/setrec") {
                System.Drawing.Size open, cavern;
                var screen = GetDisplayResolution();
                GetRecommendedResolutions(screen, out open, out cavern);

                //Create files
                Encoding UTF8withoutBOM = new UTF8Encoding(false);
                var parser = new FileIniDataParser();
                data.W2R = parser.ReadFile(ini.W2R);
                data.W2R["Display"]["OpenWidth"] = open.Width.ToString();
                data.W2R["Display"]["OpenHeight"] = open.Height.ToString();
                data.W2R["Display"]["CavernWidth"] = cavern.Width.ToString();
                data.W2R["Display"]["CavernHeight"] = cavern.Height.ToString();
                parser.WriteFile(ini.W2R, data.W2R, UTF8withoutBOM);
                return;
            }

            //Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Main());
        }
    }
}
