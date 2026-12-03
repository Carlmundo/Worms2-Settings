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
                int setWidthOpen, setHeightOpen, setWidthCavern, setHeightCavern;
                var screen = GetDisplayResolution();
                screenRes.width = screen.Width;
                screenRes.height = screen.Height;
                
                if (screenRes.height >= 1080) {
                    setHeightOpen = 1080;
                    float numMultiplier = (float)screenRes.height / 1080f;
                    //Calculate width to match an upscaled height of 1080 (rounds down any decimals)
                    setWidthOpen = (int)(screenRes.width / numMultiplier);
                }
                else {
                    setWidthOpen = screenRes.width;
                    setHeightOpen = screenRes.height;
                }
                if (screenRes.height >= 854) {
                    float numMultiplier = (float)screenRes.height / 854f;
                    //Calculate width to match an upscaled height of 854 (rounds down any decimals)
                    int intWidth = (int)(screenRes.width / numMultiplier);
                    if (intWidth > 1916) { //Prevent width exceeding 1916
                        int intHeight = (int)(854f / intWidth * 1916f);
                        setWidthCavern = 1916;
                        setHeightCavern = intHeight;
                    }
                    else {
                        setWidthCavern = intWidth;
                        setHeightCavern = 854;
                    }
                }
                else {
                    setWidthCavern = screenRes.width;
                    setHeightCavern = screenRes.height;
                }

                //Create files
                Encoding UTF8withoutBOM = new UTF8Encoding(false);
                var parser = new FileIniDataParser();
                data.W2R = parser.ReadFile(ini.W2R);
                data.W2R["Display"]["OpenWidth"] = setWidthOpen.ToString();
                data.W2R["Display"]["OpenHeight"] = setHeightOpen.ToString();
                data.W2R["Display"]["CavernWidth"] = setWidthCavern.ToString();
                data.W2R["Display"]["CavernHeight"] = setHeightCavern.ToString();
                parser.WriteFile(ini.W2R, data.W2R, UTF8withoutBOM);
                return;
            }

            //Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Main());
        }
    }
}
