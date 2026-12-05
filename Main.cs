using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using IniParser;
using IniParser.Model;

namespace Worms2_Settings
{
    public partial class Main : Form{

        private static readonly string[] rendererValues = { "auto", "direct3d9", "opengl" };
        private static readonly string[] displayModeValues = { "windowed", "fullscreen", "borderless" };
        private static readonly string[] chatFontValues = { "default", "small", "medium", "large" };
        //XP's whole-window compositing paints solid blocks over transparent flow panels.
        private static readonly bool useCompositedPainting = Environment.OSVersion.Version.Major >= 6;
        private readonly List<int> frameLimitValues = new List<int> { 0, 50 };

        private readonly bool deferStartupLayout = LicenseManager.UsageMode != LicenseUsageMode.Designtime;

        public Main(){
            //Batch runtime layout until the controls and settings are ready.
            if (deferStartupLayout) {
                SuspendLayout();
            }
            InitializeComponent();
            if (deferStartupLayout) {
                tblDesign.SuspendLayout();
                //Each flow panel lays out its own row when labels and values change.
                foreach (Control row in tblDesign.Controls) {
                    if (row is FlowLayoutPanel) row.SuspendLayout();
                }
            }
        }

        protected override CreateParams CreateParams
        {
            get {
                CreateParams parameters = base.CreateParams;
                if (deferStartupLayout && useCompositedPainting) {
                    //Buffer the whole control tree, including native controls on CLR 2.0.
                    const int WS_EX_COMPOSITED = 0x02000000;
                    parameters.ExStyle |= WS_EX_COMPOSITED;
                }
                return parameters;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            BeginInvoke(new MethodInvoker(clearStartupSelection));
        }

        private void clearStartupSelection()
        {
            ActiveControl = null;
            cmbFrameLimit.Select(cmbFrameLimit.Text.Length, 0);
        }

        public static class global{
            //Ready var
            public static bool ready = false;
            //Set sound effects
            public static System.Media.SoundPlayer sndOption = new System.Media.SoundPlayer(@"Data\\Wav\\Effects\\CrossImpact.wav");
            public static System.Media.SoundPlayer sndSave = new System.Media.SoundPlayer(@"Data\\Wav\\Speech\\yessir.wav");
        }
        public static class screenRes
        {
            public static int width, height;
        }
        public static class dll{
            public static string W2R = "ddraw.dll";
            public static string EO = "wkExtendedOptions.dll";
        }
        public static class ini{
            public static string W2R = "render.ini";
            public static string EO = "ExtendedOptions.ini";
        }
        public static class data{
            public static IniData W2R,EO;
        }

        internal static FileIniDataParser CreateIniParser()
        {
            var parser = new FileIniDataParser();
            var config = parser.Parser.Configuration;
            config.CommentString = ";";
            config.SkipInvalidLines = true;
            config.AllowDuplicateKeys = true;
            config.AllowDuplicateSections = true;
            return parser;
        }

        #region DisplayResolution
        [DllImport("gdi32.dll", CharSet = CharSet.Auto, SetLastError = true, ExactSpelling = true)]
        public static extern int GetDeviceCaps(IntPtr hDC, int nIndex);

        public enum DeviceCap
        {
            VERTRES = 10,
            DESKTOPVERTRES = 117
        }

        public static double GetWindowsScreenScalingFactor(bool percentage = true)
        {
            //Create Graphics object from the current windows handle
            Graphics GraphicsObject = Graphics.FromHwnd(IntPtr.Zero);
            //Get Handle to the device context associated with this Graphics object
            IntPtr DeviceContextHandle = GraphicsObject.GetHdc();
            //Call GetDeviceCaps with the Handle to retrieve the Screen Height
            int LogicalScreenHeight = GetDeviceCaps(DeviceContextHandle, (int)DeviceCap.VERTRES);
            int PhysicalScreenHeight = GetDeviceCaps(DeviceContextHandle, (int)DeviceCap.DESKTOPVERTRES);
            //Divide the Screen Heights to get the scaling factor and round it to two decimals
            double ScreenScalingFactor = Math.Round(PhysicalScreenHeight / (double)LogicalScreenHeight, 2);
            //If requested as percentage - convert it
            if (percentage) {
                ScreenScalingFactor *= 100.0;
            }
            //Release the Handle and Dispose of the GraphicsObject object
            GraphicsObject.ReleaseHdc(DeviceContextHandle);
            GraphicsObject.Dispose();
            //Return the Scaling Factor
            return ScreenScalingFactor;
        }

        public static Size GetDisplayResolution()
        {
            var sf = GetWindowsScreenScalingFactor(false);
            var screenWidth = Screen.PrimaryScreen.Bounds.Width * sf;
            var screenHeight = Screen.PrimaryScreen.Bounds.Height * sf;
            return new Size((int)screenWidth, (int)screenHeight);
        }

        #endregion

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DisplayMode
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public ushort dmSpecVersion;
            public ushort dmDriverVersion;
            public ushort dmSize;
            public ushort dmDriverExtra;
            public uint dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public uint dmDisplayOrientation;
            public uint dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;
            public ushort dmLogPixels;
            public uint dmBitsPerPel;
            public uint dmPelsWidth;
            public uint dmPelsHeight;
            public uint dmDisplayFlags;
            public uint dmDisplayFrequency;
            public uint dmICMMethod;
            public uint dmICMIntent;
            public uint dmMediaType;
            public uint dmDitherType;
            public uint dmReserved1;
            public uint dmReserved2;
            public uint dmPanningWidth;
            public uint dmPanningHeight;
        }

        [DllImport("user32.dll", EntryPoint = "EnumDisplaySettingsW", CharSet = CharSet.Unicode, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumDisplaySettings(string deviceName, int modeIndex, ref DisplayMode displayMode);

        private void populateFrameLimits(string offText)
        {
            frameLimitValues.Clear();
            frameLimitValues.Add(0);
            frameLimitValues.Add(50);
            string deviceName = Screen.PrimaryScreen.DeviceName;
            const int currentSettings = -1;
            DisplayMode currentMode = new DisplayMode();
            currentMode.dmSize = (ushort)Marshal.SizeOf(typeof(DisplayMode));
            if (EnumDisplaySettings(deviceName, currentSettings, ref currentMode)) {
                for (int modeIndex = 0; ; modeIndex++) {
                    DisplayMode mode = new DisplayMode();
                    mode.dmSize = (ushort)Marshal.SizeOf(typeof(DisplayMode));
                    if (!EnumDisplaySettings(deviceName, modeIndex, ref mode)) {
                        break;
                    }
                    if (mode.dmPelsWidth != currentMode.dmPelsWidth || mode.dmPelsHeight != currentMode.dmPelsHeight) {
                        continue;
                    }
                    int frequency = (int)mode.dmDisplayFrequency;
                    if (frequency > 1 && !frameLimitValues.Contains(frequency)) {
                        frameLimitValues.Add(frequency);
                    }
                }
            }
            frameLimitValues.Sort();
            cmbFrameLimit.Items.Clear();
            foreach (int limit in frameLimitValues) {
                cmbFrameLimit.Items.Add(limit == 0 ? offText : limit.ToString(CultureInfo.InvariantCulture));
            }
            cmbFrameLimit.SelectedIndex = 0;
            fitComboBox(cmbFrameLimit);
            cmbFrameLimit.Height = cmbFrameLimit.PreferredHeight;
        }

        private int getFrameLimit()
        {
            int limit;
            return int.TryParse(cmbFrameLimit.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out limit) ? limit : 0;
        }

        private void setFrameLimit(int limit)
        {
            int index = frameLimitValues.IndexOf(limit);
            cmbFrameLimit.SelectedIndex = index;
            cmbFrameLimit.Text = index >= 0 ? cmbFrameLimit.Items[index].ToString() : limit.ToString(CultureInfo.InvariantCulture);
            fitComboBox(cmbFrameLimit);
        }

        private void cmbFrameLimit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9')) {
                e.Handled = true;
            }
        }

        private void cmbFrameLimit_Validating(object sender, CancelEventArgs e)
        {
            setFrameLimit(getFrameLimit());
        }

        private void showError(string error, bool disableControls){
            if (disableControls) {
                foreach (Control c in tblDesign.Controls) {
                    c.Enabled = false;
                }
            }
            lblError.Enabled = true;
            lblError.Visible = true;
            lblError.Text = error;
        }

        private void hideError(){
            foreach (Control c in tblDesign.Controls) {
                c.Enabled = true;
            }
            lblError.Visible = false;
            lblError.Text = "";
        }

        private void processCheck() {
            Process[] ProcessW2 = Process.GetProcessesByName("worms2");
            if (ProcessW2.Length > 0) {
                if (!lblError.Visible) {
                    showError("Display settings can not be changed while the game is running.", true);
                }
            }
            else {
                if (lblError.Visible) {
                    hideError();
                }
            }
        }

        private void Main_Load(object sender, EventArgs e){
            try {
                loadSettings();
                //Set final row heights while layout is suspended and before the form is visible.
                int rowHeight = cmbFrameLimit.Height;
                lblVsync.MinimumSize = new Size(0, rowHeight);
                lblFrameLimit.MinimumSize = new Size(0, rowHeight);
                lblChatFontSize.MinimumSize = new Size(0, cmbChatFont.Height);
            }
            finally {
                if (deferStartupLayout) {
                    foreach (Control row in tblDesign.Controls) {
                        if (row is FlowLayoutPanel) row.ResumeLayout(true);
                    }
                    tblDesign.ResumeLayout(true);
                    ResumeLayout(true);
                }
            }
        }

        private void loadSettings(){
            //Buffer the background panel and use managed row buffering on XP.
            PropertyInfo doubleBuffered = typeof(Panel).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            doubleBuffered.SetValue(tblDesign, true, null);
            if (!useCompositedPainting) {
                foreach (Control row in tblDesign.Controls) {
                    if (row is FlowLayoutPanel) {
                        doubleBuffered.SetValue(row, true, null);
                    }
                }
            }

            //Check Language
            string langFile = "language.txt";
            string[] langArr = { "cs", "de", "en", "es", "es-419", "fr", "is", "it", "nl", "pl", "pt", "pt-br", "ru", "sv", "zh-Hans" };
            string langVal;
            if (File.Exists(langFile)) {
                langVal = File.ReadAllText(langFile).Trim();
                if (!Array.Exists(langArr, element => element == langVal)) {
                    langVal = "en";
                }
            }
            else {
                langVal = "en";
            }
            
            //Translation variables
            string strSettings, strRenderAuto, strMode, strModeWindowed, strModeFullscreen, strModeBorderless, strResolution, strRecommended, strOpen, strWidth, strHeight, strCavern, strVsync, strFrameLimit, strOff, strShader, strShaderSmooth, strShaderClassic, strSmoothMotion, strChatFontSize, strChatFontDefault, strChatFontSmall, strChatFontMedium, strChatFontLarge, strZoom, strMouseSW, strKeyboard, strTouchscreen, strGame, strExtendedChat, /*strBackflip,*/ strBlood, strFastCPU, strSave;
            strVsync = "V-Sync";
            strShader = "Shader";
            switch (langVal) {
                case "cs":
                    //Credit: JPEXS
                    strSettings = "Nastavení";
                    strRenderAuto = "Automaticky";
                    strMode = "Režim";
                    strModeWindowed = "V okně";
                    strModeFullscreen = "Celá obrazovka";
                    strModeBorderless = "Bez rámečku";
                    strResolution = "Rozlišení";
                    strRecommended = "Použít doporučené";
                    strOpen = "Otevřený";
                    strWidth = "Šířka";
                    strHeight = "Výška";
                    strCavern = "Jeskyně";
                    strFrameLimit = "Omezení FPS";
                    strOff = "Ne";
                    strShaderSmooth = "Vyhlazený";
                    strShaderClassic = "Klasický";
                    strSmoothMotion = "Plynulý pohyb";
                    strChatFontSize = "Velikost písma v chatu";
                    strChatFontDefault = "Výchozí";
                    strChatFontSmall = "Malá";
                    strChatFontMedium = "Střední";
                    strChatFontLarge = "Velká";
                    strZoom = "Přiblížení";
                    strMouseSW = "Skrolováním kolečkem myši";
                    strKeyboard = "Klávesnicí";
                    strTouchscreen = "Dotykem obrazovky";
                    strGame = "Hra";
                    strExtendedChat = "Rozšířená editace chatovacího okna";
                    //strBackflip = "Salto vzad";
                    strBlood = "Krev";
                    strFastCPU = "Rychlejší tahy počítače";
                    strSave = "Uložit změny";
                    break;
                case "de":
                    strSettings = "Einstellungen";
                    strRenderAuto = "Automatisch";
                    strMode = "Betriebsart";
                    strModeWindowed = "Fenstermodus";
                    strModeFullscreen = "Vollbild";
                    strModeBorderless = "Fenster ohne Rand";
                    strResolution = "Auflösung";
                    strRecommended = "Empfohlen";
                    strOpen = "Offen";
                    strWidth = "Breite";
                    strHeight = "Höhe";
                    strCavern = "Höhle";
                    strVsync = "Bildschirmsynchronisation";
                    strFrameLimit = "FPS-Limit";
                    strOff = "Aus";
                    strShaderSmooth = "Geglättet";
                    strShaderClassic = "Klassisch";
                    strSmoothMotion = "Flüssige Bewegung";
                    strChatFontSize = "Schriftgröße im Chat";
                    strChatFontDefault = "Standard";
                    strChatFontSmall = "Klein";
                    strChatFontMedium = "Mittel";
                    strChatFontLarge = "Groß";
                    strZoom = "Zoomen";
                    strMouseSW = "Mäusen mit Drehrad";
                    strKeyboard = "Tastatur";
                    strTouchscreen = "Berührungsbildschirm";
                    strGame = "Spiel";
                    strExtendedChat = "Erweiterten Chat-Bereich bearbeiten";
                    //strBackflip = "Backflip";
                    strBlood = "Blut";
                    strFastCPU = "Schneller denkender Computerspieler";
                    strSave = "Speichern";
                    break;
                case "es":
                    strSettings = "Configuraciones";
                    strRenderAuto = "Automático";
                    strMode = "Modo";
                    strModeWindowed = "Ventana";
                    strModeFullscreen = "Pantalla completa";
                    strModeBorderless = "Ventana sin bordes";
                    strResolution = "Resolución";
                    strRecommended = "Usar parámetros recomendados";
                    strOpen = "Abrir";
                    strWidth = "Anchura";
                    strHeight = "Altura";
                    strCavern = "Cueva";
                    strFrameLimit = "Límite de FPS";
                    strOff = "Desactivado";
                    strShaderSmooth = "Suavizado";
                    strShaderClassic = "Clásico";
                    strSmoothMotion = "Movimiento fluido";
                    strChatFontSize = "Tamaño de letra del chat";
                    strChatFontDefault = "Predeterminado";
                    strChatFontSmall = "Pequeño";
                    strChatFontMedium = "Mediano";
                    strChatFontLarge = "Grande";
                    strZoom = "Zoom";
                    strMouseSW = "Rueda de desplazamiento";
                    strKeyboard = "Teclado";
                    strTouchscreen = "Pantalla Táctil";
                    strGame = "Juego";
                    strExtendedChat = "Edición extendida chat box";
                    //strBackflip = "Salto mortal hacia atrás";
                    strBlood = "Sangre";
                    strFastCPU = "Jugador del ordenador que piensa más rápido";
                    strSave = "Guardar Cambios";
                    break;
                case "es-419":
                    strSettings = "Ajustes";
                    strRenderAuto = "Automático";
                    strMode = "Modo";
                    strModeWindowed = "Ventana";
                    strModeFullscreen = "Pantalla completa";
                    strModeBorderless = "Ventana sin bordes";
                    strResolution = "Resolución";
                    strRecommended = "Usar parámetros recomendados";
                    strOpen = "Al aire libre";
                    strWidth = "Anchura";
                    strHeight = "Altura";
                    strCavern = "Caverna";
                    strFrameLimit = "Límite de FPS";
                    strOff = "Desactivado";
                    strShaderSmooth = "Suavizado";
                    strShaderClassic = "Clásico";
                    strSmoothMotion = "Movimiento fluido";
                    strChatFontSize = "Tamaño de letra del chat";
                    strChatFontDefault = "Predeterminado";
                    strChatFontSmall = "Pequeño";
                    strChatFontMedium = "Mediano";
                    strChatFontLarge = "Grande";
                    strZoom = "Zoom";
                    strMouseSW = "Rueda de desplazamiento";
                    strKeyboard = "Teclado";
                    strTouchscreen = "Pantalla Táctil";
                    strGame = "Juego";
                    strExtendedChat = "Edición ampliada del recuadro de charla";
                    //strBackflip = "Salto mortal hacia atrás";
                    strBlood = "Sangre";
                    strFastCPU = "Jugador de la computadora que piensa más rápido";
                    strSave = "Guardar Cambios";
                    break;
                case "fr":
                    strSettings = "Paramètres";
                    strRenderAuto = "Automatique";
                    strMode = "Mode";
                    strModeWindowed = "Fenêtré";
                    strModeFullscreen = "Plein écran";
                    strModeBorderless = "Fenêtré sans bordure";
                    strResolution = "Résolution";
                    strRecommended = "Recommander";
                    strOpen = "Ouvrir";
                    strWidth = "Largeur";
                    strHeight = "Hauteur";
                    strCavern = "Souterrain";
                    strFrameLimit = "Limite d’images/s";
                    strOff = "Désactivé";
                    strShaderSmooth = "Lissé";
                    strShaderClassic = "Classique";
                    strSmoothMotion = "Mouvement fluide";
                    strChatFontSize = "Taille du texte du chat";
                    strChatFontDefault = "Par défaut";
                    strChatFontSmall = "Petite";
                    strChatFontMedium = "Moyenne";
                    strChatFontLarge = "Grande";
                    strZoom = "Zoom";
                    strMouseSW = "Molette de souris";
                    strKeyboard = "Clavier";
                    strTouchscreen = "Écran tactile";
                    strGame = "Jeu";
                    strExtendedChat = "Édition des boîtes de conversation";
                    //strBackflip = "Salto arrière";
                    strBlood = "Sang";
                    strFastCPU = "Joueur ordinateur qui réfléchit plus vite";
                    strSave = "Sauvegarder les modifications";
                    break;
                case "is": //Credit: rubinho146 & friends
                    strSettings = "Stillingar";
                    strRenderAuto = "Sjálfvirka";
                    strMode = "Hamur";
                    strModeWindowed = "Gluggahamur";
                    strModeFullscreen = "Fullskjár";
                    strModeBorderless = "Rammafrír";
                    strResolution = "Upplausn";
                    strRecommended = "Nota ráðlagt";
                    strOpen = "Opinn";
                    strWidth = "Breidd";
                    strHeight = "Hæð";
                    strCavern = "Hellir";
                    strFrameLimit = "Rammatíðnimörk";
                    strOff = "Slökkt";
                    strShader = "Skyggir";
                    strShaderSmooth = "Mýkt";
                    strShaderClassic = "Upprunalegt";
                    strSmoothMotion = "Mjúkar hreyfingar";
                    strChatFontSize = "Leturstærð spjalls";
                    strChatFontDefault = "Sjálfgefið";
                    strChatFontSmall = "Lítið";
                    strChatFontMedium = "Meðalstórt";
                    strChatFontLarge = "Stórt";
                    strZoom = "Aðdráttur";
                    strMouseSW = "Músarhjól";
                    strKeyboard = "Lyklaborð";
                    strTouchscreen = "Snertiskjár";
                    strGame = "Leikur";
                    strExtendedChat = "Aukin stýring á spjallglugga";
                    strBlood = "Blóð";
                    strFastCPU = "Fljótlegri umferð fyrir CPU-leikarann";
                    strSave = "Vista breytingar";
                    break;
                case "it":
                    strSettings = "Impostazioni";
                    strRenderAuto = "Automatico";
                    strMode = "Modalità";
                    strModeWindowed = "A finestra";
                    strModeFullscreen = "Schermo intero";
                    strModeBorderless = "Borderless";
                    strResolution = "Risoluzione";
                    strRecommended = "Consigliato";
                    strOpen = "Apri";
                    strWidth = "Larghezza";
                    strHeight = "Height";
                    strCavern = "Caverna";
                    strFrameLimit = "Limite FPS";
                    strOff = "Disattivato";
                    strShaderSmooth = "Smussato";
                    strShaderClassic = "Classico";
                    strSmoothMotion = "Movimento fluido";
                    strChatFontSize = "Dimensione caratteri chat";
                    strChatFontDefault = "Predefinita";
                    strChatFontSmall = "Piccola";
                    strChatFontMedium = "Media";
                    strChatFontLarge = "Grande";
                    strZoom = "Zoom";
                    strMouseSW = "Rotella scorrimento mouse";
                    strKeyboard = "Tastiera";
                    strTouchscreen = "Touch screen";
                    strGame = "Gioco";
                    strExtendedChat = "Ingrandisci finestra conversazione";
                    //strBackflip = "Salto mortale all'indietro";
                    strBlood = "Sangue";
                    strFastCPU = "Giocatore del computer più veloce a pensare";
                    strSave = "Salva";
                    break;
                case "nl":
                    strSettings = "Instellingen";
                    strRenderAuto = "Automatisch";
                    strMode = "Modus";
                    strModeWindowed = "Venster";
                    strModeFullscreen = "Volledig scherm";
                    strModeBorderless = "Randloos volledig scherm";
                    strResolution = "Resolutie";
                    strRecommended = "Aanbevolen";
                    strOpen = "Open";
                    strWidth = "Breedte";
                    strHeight = "Hoogte";
                    strCavern = "Grot";
                    strFrameLimit = "FPS-limiet";
                    strOff = "Uit";
                    strShaderSmooth = "Vloeiend";
                    strShaderClassic = "Klassiek";
                    strSmoothMotion = "Vloeiende beweging";
                    strChatFontSize = "Lettergrootte chat";
                    strChatFontDefault = "Standaard";
                    strChatFontSmall = "Klein";
                    strChatFontMedium = "Gemiddeld";
                    strChatFontLarge = "Groot";
                    strZoom = "Zoom";
                    strMouseSW = "Scrollwieltje";
                    strKeyboard = "Toetsenbord";
                    strTouchscreen = "Aanraakscherm";
                    strGame = "Spel";
                    strExtendedChat = "Chat box editen";
                    //strBackflip = "Achterwaartse salto";
                    strBlood = "Bloed";
                    strFastCPU = "Sneller denkende computerspeler";
                    strSave = "Opslaan";
                    break;
                case "pl":
                    //Credit: Dawid8 + darekols
                    strSettings = "Ustawienia";
                    strRenderAuto = "Automatyczny";
                    strMode = "Tryb";
                    strModeWindowed = "Okno";
                    strModeFullscreen = "Pełny ekran";
                    strModeBorderless = "Bez krawędzi";
                    strResolution = "Rozdzielczość";
                    strRecommended = "Użyj zalecane";
                    strOpen = "Otwarty";
                    strWidth = "Szerokość";
                    strHeight = "Wysokość";
                    strCavern = "Jaskinia";
                    strFrameLimit = "Limit Klatek";
                    strOff = "Wyłączony";
                    strShaderSmooth = "Wygładzony";
                    strShaderClassic = "Klasyczny";
                    strSmoothMotion = "Płynny Ruch";
                    strChatFontSize = "Rozmiar czcionki czatu";
                    strChatFontDefault = "Domyślny";
                    strChatFontSmall = "Mały";
                    strChatFontMedium = "Średni";
                    strChatFontLarge = "Duży";
                    strZoom = "Przybliżenie";
                    strMouseSW = "Rolka myszki";
                    strKeyboard = "Klawiatura";
                    strTouchscreen = "Ekran dotykowy";
                    strGame = "Gra";
                    strExtendedChat = "Rozszerzona edycja chatów";
                    //strBackflip = "Salto w tył";
                    strBlood = "Krew";
                    strFastCPU = "Szybsze tury komputera";
                    strSave = "Zapisz";
                    break;
                case "pt":
                    //Credit: rubinho146
                    strSettings = "Opções";
                    strRenderAuto = "Automático";
                    strMode = "Modo";
                    strModeWindowed = "Janela";
                    strModeFullscreen = "Ecrã inteiro";
                    strModeBorderless = "Ecrã inteiro sem borda";
                    strResolution = "Resolução";
                    strRecommended = "Utilizar recomendado";
                    strOpen = "Aberto";
                    strWidth = "Largura";
                    strHeight = "Altura";
                    strCavern = "Caverna";
                    strFrameLimit = "Limite de FPS";
                    strOff = "Desligado";
                    strShaderSmooth = "Suave";
                    strShaderClassic = "Clássico";
                    strSmoothMotion = "Movimento suave";
                    strChatFontSize = "Tamanho da letra do chat";
                    strChatFontDefault = "Predefinido";
                    strChatFontSmall = "Pequeno";
                    strChatFontMedium = "Médio";
                    strChatFontLarge = "Grande";
                    strZoom = "Zoom";
                    strMouseSW = "Roda do Rato";
                    strKeyboard = "Teclado";
                    strTouchscreen = "Ecrã tátil";
                    strGame = "Jogo";
                    strExtendedChat = "Edição alargada da caixa de conversação";
                    //strBackflip = "Mortal para trás";
                    strBlood = "Sangue";
                    strFastCPU = "Turnos rápidos para o CPU";
                    strSave = "Guardar";
                    break;
                case "pt-br":
                    //Credit: rubinho146
                    strSettings = "Opções";
                    strRenderAuto = "Automático";
                    strMode = "Modo";
                    strModeWindowed = "Janela";
                    strModeFullscreen = "Tela cheia";
                    strModeBorderless = "Tela cheia sem borda";
                    strResolution = "Resolução";
                    strRecommended = "Usar recomendado";
                    strOpen = "Abrir";
                    strWidth = "Largura";
                    strHeight = "Altura";
                    strCavern = "Caverna";
                    strFrameLimit = "Limite de FPS";
                    strOff = "Desativado";
                    strShaderSmooth = "Suave";
                    strShaderClassic = "Clássico";
                    strSmoothMotion = "Movimento suave";
                    strChatFontSize = "Tamanho da fonte do chat";
                    strChatFontDefault = "Padrão";
                    strChatFontSmall = "Pequeno";
                    strChatFontMedium = "Médio";
                    strChatFontLarge = "Grande";
                    strZoom = "Zoom";
                    strMouseSW = "Roda do Mouse";
                    strKeyboard = "Teclado";
                    strTouchscreen = "Tela tátil";
                    strGame = "Jogo";
                    strExtendedChat = "Edição de caixa de bate-papo estendida";
                    //strBackflip = "Mortal para trás";
                    strBlood = "Sangue";
                    strFastCPU = "Turnos rápidos para o CPU";
                    strSave = "Salvar";
                    break;
                case "ru":
                    strSettings = "Настройки";
                    strRenderAuto = "Автоматически";
                    strMode = "режим";
                    strModeWindowed = "Оконный";
                    strModeFullscreen = "Во весь экран";
                    strModeBorderless = "оконный без рамки";
                    strResolution = "Разрешение экрана";
                    strRecommended = "сове́товать";
                    strOpen = "Открытый";
                    strWidth = "ширину";
                    strHeight = "высоту";
                    strCavern = "Пещера";
                    strVsync = "Вертикальная синхронизация";
                    strFrameLimit = "Лимит FPS";
                    strOff = "Выкл.";
                    strShader = "Шейдер";
                    strShaderSmooth = "Сглаженный";
                    strShaderClassic = "Классический";
                    strSmoothMotion = "Плавное движение";
                    strChatFontSize = "Размер шрифта чата";
                    strChatFontDefault = "По умолчанию";
                    strChatFontSmall = "Маленький";
                    strChatFontMedium = "Средний";
                    strChatFontLarge = "Большой";
                    strZoom = "давать крупный план";
                    strMouseSW = "колесом прокрутки";
                    strKeyboard = "Клавиатура";
                    strTouchscreen = "Сенсорный экран";
                    strGame = "Игра";
                    strExtendedChat = "Расширенные настройки окна чата";
                    //strBackflip = "Сальто назад";
                    strBlood = "Кровь";
                    strFastCPU = "Быстрее думающий компьютерный игрок";
                    strSave = "Сохранить";
                    break;
                case "sv":
                    strSettings = "Inställningar";
                    strRenderAuto = "Automatiskt";
                    strMode = "Läge";
                    strModeWindowed = "Fönster";
                    strModeFullscreen = "Fullskärm";
                    strModeBorderless = "Borderless";
                    strResolution = "Upplösning";
                    strRecommended = "Rekommenderade";
                    strOpen = "Öppen";
                    strWidth = "Bredd";
                    strHeight = "Höjd";
                    strCavern = "Grotta";
                    strFrameLimit = "FPS-gräns";
                    strOff = "Av";
                    strShaderSmooth = "Utjämnad";
                    strShaderClassic = "Klassisk";
                    strSmoothMotion = "Mjuka rörelser";
                    strChatFontSize = "Chattens textstorlek";
                    strChatFontDefault = "Standard";
                    strChatFontSmall = "Liten";
                    strChatFontMedium = "Medel";
                    strChatFontLarge = "Stor";
                    strZoom = "Zoom";
                    strMouseSW = "Skrollhjul";
                    strKeyboard = "Tangentbord";
                    strTouchscreen = "Pekskärm";
                    strGame = "Spel";
                    strExtendedChat = "Utökad chat box editering";
                    //strBackflip = "Bakåtvolt";
                    strBlood = "Blod";
                    strFastCPU = "Snabbare tänkande datorspelare";
                    strSave = "Spara";
                    break;
                case "zh-Hans":
                    strSettings = "设置";
                    strRenderAuto = "自动";
                    strMode = "模式";
                    strModeWindowed = "窗口化";
                    strModeFullscreen = "全屏";
                    strModeBorderless = "无边框";
                    strResolution = "分辨率";
                    strRecommended = "使用推荐设置";
                    strOpen = "打开";
                    strWidth = "宽度";
                    strHeight = "高度";
                    strCavern = "洞穴";
                    strFrameLimit = "帧率上限";
                    strOff = "不限";
                    strShader = "着色器";
                    strShaderSmooth = "平滑";
                    strShaderClassic = "经典";
                    strSmoothMotion = "平滑运动";
                    strChatFontSize = "聊天字号";
                    strChatFontDefault = "默认";
                    strChatFontSmall = "小";
                    strChatFontMedium = "中";
                    strChatFontLarge = "大";
                    strZoom = "缩放";
                    strMouseSW = "鼠标滚轮";
                    strKeyboard = "键盘";
                    strTouchscreen = "触摸屏";
                    strGame = "游戏";
                    strExtendedChat = "扩展聊天框编辑";
                    //strBackflip = "后空翻";
                    strBlood = "血";
                    strFastCPU = "电脑即刻行动";
                    strSave = "保存更改";
                    break;
                default:
                    strSettings = "Settings";
                    strRenderAuto = "Auto";
                    strMode = "Mode";
                    strModeWindowed = "Windowed";
                    strModeFullscreen = "Fullscreen";
                    strModeBorderless = "Borderless";
                    strResolution = "Resolution";
                    strRecommended = "Use recommended";
                    strOpen = "Open";
                    strWidth = "Width";
                    strHeight = "Height";
                    strCavern = "Cavern";
                    strFrameLimit = "FPS Limit";
                    strOff = "Off";
                    strShader = "Shader";
                    strShaderSmooth = "Smooth";
                    strShaderClassic = "Original";
                    strSmoothMotion = "Smooth Motion";
                    strChatFontSize = "Chat Font Size";
                    strChatFontDefault = "Default";
                    strChatFontSmall = "Small";
                    strChatFontMedium = "Medium";
                    strChatFontLarge = "Large";
                    strZoom = "Zoom";
                    strMouseSW = "Mouse scroll wheel";
                    strKeyboard = "Keyboard";
                    strTouchscreen = "Touchscreen";
                    strGame = "Game";
                    strExtendedChat = "Extended chat box editing";
                    //strBackflip = "Backflip";
                    strBlood = "Blood";
                    strFastCPU = "Faster CPU turns";
                    strSave = "Save Changes";
                    break;
            }

            //Apply language to controls
            this.Text = strSettings;
            cmbRenderer.Items.Clear();
            cmbRenderer.Items.AddRange(new object[] { strRenderAuto, "Direct3D 9", "OpenGL" });
            cmbRenderer.SelectedIndex = 0;
            fitComboBox(cmbRenderer);
            lblMode.Text = strMode;
            cmbDisplay.Items.Clear();
            cmbDisplay.Items.AddRange(new object[] { strModeWindowed, strModeFullscreen, strModeBorderless });
            cmbDisplay.SelectedIndex = 2;
            fitComboBox(cmbDisplay);
            lblResolution.Text = strResolution;
            cbRecommended.Text = strRecommended;
            lblResOpen.Text = strOpen;
            lblWidthOpen.Text = strWidth;
            lblHeightOpen.Text = strHeight;
            lblResCavern.Text = strCavern;
            lblWidthCavern.Text = strWidth;
            lblHeightCavern.Text = strHeight;
            lblVsync.Text = strVsync;
            lblFrameLimit.Text = strFrameLimit;
            populateFrameLimits(strOff);
            lblShader.Text = strShader;
            rbShaderBC.Text = strShaderSmooth;
            rbShaderNN.Text = strShaderClassic;
            lblSmoothMotion.Text = strSmoothMotion;
            lblChatFontSize.Text = strChatFontSize;
            cmbChatFont.Items.Clear();
            cmbChatFont.Items.AddRange(new object[] { strChatFontDefault, strChatFontSmall, strChatFontMedium, strChatFontLarge });
            cmbChatFont.SelectedIndex = 2;
            fitComboBox(cmbChatFont);
            cmbChatFont.Height = cmbChatFont.PreferredHeight;
            lblZoom.Text = strZoom;
            cbZoomMouse.Text = strMouseSW;
            cbZoomKeyboard.Text = strKeyboard;
            cbZoomTouch.Text = strTouchscreen;
            lblGame.Text = strGame;
            cbExtChat.Text = strExtendedChat;
            //cbExtBackflip.Text = strBackflip;
            cbExtBlood.Text = strBlood;
            cbFastCPU.Text = strFastCPU;
            btnSave.Text = strSave;

            //Populate
            populate();
        }

        private void fitComboBox(ComboBox comboBox)
        {
            int textWidth = TextRenderer.MeasureText(comboBox.Text, comboBox.Font).Width;
            foreach (string item in comboBox.Items) {
                textWidth = Math.Max(textWidth, TextRenderer.MeasureText(item, comboBox.Font).Width);
            }
            comboBox.Width = Math.Max(comboBox.Width, textWidth + SystemInformation.VerticalScrollBarWidth + 10);
        }

        private int iniInt(string input, int fallback = 0)
        {
            try {
                var result = Int32.Parse(input);
                return result;
            }
            catch {
                return fallback;
            }
        }

        private string iniStr(string input, string failString="false")
        {
            try {
                var result = input;
                return result;
            }
            catch {
                return failString;
            }
        }

        private void populate()
        {
            //Define Errors that may not be translated
            string errFilesMissing = "Error: files missing, please reinstall Worms 2 Plus.";

            //Populate current settings

            try {
                //Check for all required files
                if (!File.Exists(dll.W2R) || !File.Exists(ini.W2R)) {
                    showError(errFilesMissing, true);
                }
                else {
                    //Get Resolutions
                    var screen = GetDisplayResolution();
                    screenRes.width = screen.Width;
                    screenRes.height = screen.Height;

                    //Parse INI data
                    var parser = CreateIniParser();
                    data.W2R = parser.ReadFile(ini.W2R);

                    //Get current values
                    string settingRenderer = iniStr(data.W2R["Display"]["Renderer"]);
                    string settingDisplayMode = iniStr(data.W2R["Display"]["DisplayMode"]);
                    int settingWidthOpen = iniInt(data.W2R["Display"]["OpenWidth"]);
                    int settingHeightOpen = iniInt(data.W2R["Display"]["OpenHeight"]);
                    if (settingWidthOpen == 0) {
                        settingWidthOpen = screenRes.width;
                    }
                    if (settingHeightOpen == 0) {
                        settingHeightOpen = screenRes.height;
                    }
                    int settingWidthCavern = iniInt(data.W2R["Display"]["CavernWidth"]);
                    int settingHeightCavern = iniInt(data.W2R["Display"]["CavernHeight"]);
                    if (settingWidthCavern == 0)
                    {
                        settingWidthCavern = settingWidthOpen;
                    }
                    if (settingHeightCavern == 0)
                    {
                        settingHeightCavern = settingHeightOpen;
                    }
                    int settingVsync;
                    if (!int.TryParse(data.W2R["Display"]["VSync"], out settingVsync)) {
                        settingVsync = 1;
                    }
                    int settingFrameLimit = iniInt(data.W2R["Display"]["LimitFPS"]);
                    string settingShader = iniStr(data.W2R["Enhance"]["TextureFilter"]);
                    int settingSmoothMotion;
                    if (!int.TryParse(data.W2R["Enhance"]["SmoothMotion"], out settingSmoothMotion)) {
                        settingSmoothMotion = 1;
                    }
                    string settingChatFont = iniStr(data.W2R["Enhance"]["ChatFont"]);

                    int rendererIndex = Array.IndexOf(rendererValues, (settingRenderer ?? string.Empty).Trim().ToLowerInvariant());
                    cmbRenderer.SelectedIndex = rendererIndex >= 0 ? rendererIndex : 0;
                    int displayModeIndex = Array.IndexOf(displayModeValues, (settingDisplayMode ?? string.Empty).Trim().ToLowerInvariant());
                    cmbDisplay.SelectedIndex = displayModeIndex >= 0 ? displayModeIndex : 2;
                    txtWidthOpen.Text = settingWidthOpen.ToString();
                    txtHeightOpen.Text = settingHeightOpen.ToString();
                    txtWidthCavern.Text = settingWidthCavern.ToString();
                    txtHeightCavern.Text = settingHeightCavern.ToString();
                    cbVsync.Checked = settingVsync == 1;
                    setFrameLimit(Math.Max(0, settingFrameLimit));
                    if (settingShader == "nearest") {
                        rbShaderNN.Checked = true;
                    }
                    else {
                        rbShaderBC.Checked = true;
                    }

                    cbSmoothMotion.Checked = settingSmoothMotion != 0;
                    int chatFontIndex = Array.IndexOf(chatFontValues, (settingChatFont ?? string.Empty).Trim().ToLowerInvariant());
                    cmbChatFont.SelectedIndex = chatFontIndex >= 0 ? chatFontIndex : 2;

                    int settingZoomEnable = iniInt(data.W2R["Zoom"]["Enable"], 1);
                    int settingZoomMouse = iniInt(data.W2R["Zoom"]["MouseWheel"], 1);
                    int settingZoomKeyboard = iniInt(data.W2R["Zoom"]["Keyboard"], 1);
                    int settingZoomTouch = iniInt(data.W2R["Zoom"]["Touchscreen"], 1);
                    cbZoomMouse.Checked = settingZoomEnable == 1 && settingZoomMouse == 1;
                    cbZoomKeyboard.Checked = settingZoomEnable == 1 && settingZoomKeyboard == 1;
                    cbZoomTouch.Checked = settingZoomEnable == 1 && settingZoomTouch == 1;

                    if (!File.Exists(dll.EO)) {
                        lblGame.Visible = false;
                        flwExtended.Visible = false;
                    }
                    else {
                        if (File.Exists(ini.EO)) {
                            data.EO = parser.ReadFile(ini.EO);
                            int settingExtendedChat = iniInt(data.EO["Settings"]["ExtendedChat"]);
                            //int settingBackflip = iniInt(data.EO["Settings"]["Backflip"]);
                            int settingBlood = iniInt(data.EO["Settings"]["RedBlood"]);
                            int settingFastCPU = iniInt(data.EO["Settings"]["FastCPU"]);
                            if (settingExtendedChat == 1) { cbExtChat.Checked = true; }
                            //if (settingBackflip == 1) { cbExtBackflip.Checked = true; }
                            if (settingBlood == 1) { cbExtBlood.Checked = true; }
                            if (settingFastCPU == 1) { cbFastCPU.Checked = true; }
                        }
                        else {
                            cbExtChat.Checked = true;
                            cbFastCPU.Checked = true;
                            //cbExtBackflip.Checked = true;
                            Encoding UTF8withoutBOM = new UTF8Encoding(false);
                            data.EO = new IniData();
                            data.EO["Settings"]["ExtendedChat"] = "1";
                            data.EO["Settings"]["RedBlood"] = "0";
                            data.EO["Settings"]["FastCPU"] = "1";
                            parser.WriteFile(ini.EO, data.EO, UTF8withoutBOM);
                        }
                    }
                    updateRecommendedCheck();
                    processCheck();
                    global.ready = true;
                    timerProcess.Enabled = true;
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        public static void GetRecommendedResolutions(Size display, out Size open, out Size cavern)
        {
            open = display;
            cavern = display;
            if (display.Height >= 1080) {
                float numMultiplier = (float)display.Height / 1080f;
                //Calculate width to match an upscaled height of 1080 (rounds down any decimals)
                open = new Size((int)(display.Width / numMultiplier), 1080);
            }
            if (display.Height >= 854) {
                float numMultiplier = (float)display.Height / 854f;
                //Calculate width to match an upscaled height of 854 (rounds down any decimals)
                int intWidth = (int)(display.Width / numMultiplier);
                if (intWidth > 1916) { //Prevent width exceeding 1916
                    cavern = new Size(1916, (int)(854f / intWidth * 1916f));
                }
                else {
                    cavern = new Size(intWidth, 854);
                }
            }
        }

        private void updateRecommendedCheck()
        {
            Size open, cavern;
            GetRecommendedResolutions(new Size(screenRes.width, screenRes.height), out open, out cavern);
            cbRecommended.Checked = iniInt(txtWidthOpen.Text) == open.Width
                && iniInt(txtHeightOpen.Text) == open.Height
                && iniInt(txtWidthCavern.Text) == cavern.Width
                && iniInt(txtHeightCavern.Text) == cavern.Height
                && cmbDisplay.SelectedIndex == 2;
        }

        private void recommendedSettingChanged(object sender, EventArgs e)
        {
            if (global.ready) {
                updateRecommendedCheck();
            }
        }

        private void cbRecommended_CheckedChanged(object sender, EventArgs e)
        {
            if (cbRecommended.Checked) {
                bool wasReady = global.ready;
                global.ready = false;
                try {
                    Size open, cavern;
                    GetRecommendedResolutions(new Size(screenRes.width, screenRes.height), out open, out cavern);
                    txtWidthOpen.Text = open.Width.ToString();
                    txtHeightOpen.Text = open.Height.ToString();
                    txtWidthCavern.Text = cavern.Width.ToString();
                    txtHeightCavern.Text = cavern.Height.ToString();
                    cmbDisplay.SelectedIndex = 2;
                }
                finally {
                    global.ready = wasReady;
                }
            }
            txtWidthOpen.Enabled = !cbRecommended.Checked;
            txtHeightOpen.Enabled = !cbRecommended.Checked;
            txtWidthCavern.Enabled = !cbRecommended.Checked;
            txtHeightCavern.Enabled = !cbRecommended.Checked;
        }

        private void timerProcess_Tick(object sender, EventArgs e)
        {
            processCheck();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {            
            try {
                //Write files as UTF-8 without BOM
                Encoding UTF8withoutBOM = new UTF8Encoding(false);

                //Clean up Resolution input
                removeLeadingZeroes(txtWidthOpen);
                removeLeadingZeroes(txtHeightOpen);
                txtWidthOpen.Text = txtWidthOpen.Text.Trim();
                txtHeightOpen.Text = txtHeightOpen.Text.Trim();

                //Use recommended resolution if either value is not a number
                if (!int.TryParse(txtWidthOpen.Text, out _) || !int.TryParse(txtHeightOpen.Text, out _)) {
                    global.ready = false;
                    cbRecommended.Checked = false;
                    cbRecommended.Checked = true;
                    global.ready = true;
                }

                removeLeadingZeroes(txtWidthCavern);
                removeLeadingZeroes(txtHeightCavern);
                txtWidthCavern.Text = txtWidthCavern.Text.Trim();
                txtHeightCavern.Text = txtHeightCavern.Text.Trim();
                //Use recommended resolution if either value is not a number
                if (!int.TryParse(txtWidthCavern.Text, out _) || !int.TryParse(txtHeightCavern.Text, out _)) {
                    global.ready = false;
                    cbRecommended.Checked = false;
                    cbRecommended.Checked = true;
                    global.ready = true;
                }

                string setCheckbox(bool value) => value ? "1" : "0";
                var parser = new FileIniDataParser();
                //render.ini
                //[Display]
                data.W2R["Display"]["Renderer"] = cmbRenderer.SelectedIndex >= 0 ? rendererValues[cmbRenderer.SelectedIndex] : "auto";
                data.W2R["Display"]["DisplayMode"] = cmbDisplay.SelectedIndex >= 0 ? displayModeValues[cmbDisplay.SelectedIndex] : "borderless";
                data.W2R["Display"]["OpenWidth"] = txtWidthOpen.Text;
                data.W2R["Display"]["OpenHeight"] = txtHeightOpen.Text;
                data.W2R["Display"]["CavernWidth"] = txtWidthCavern.Text;
                data.W2R["Display"]["CavernHeight"] = txtHeightCavern.Text;
                if (cbVsync.Checked) {
                    data.W2R["Display"]["VSync"] = "1";
                }
                else {
                    data.W2R["Display"]["VSync"] = "0";
                }
                int frameLimit = getFrameLimit();
                setFrameLimit(frameLimit);
                data.W2R["Display"]["LimitFPS"] = frameLimit.ToString(CultureInfo.InvariantCulture);
                //[Enhance]
                if (rbShaderNN.Checked) {
                    data.W2R["Enhance"]["TextureFilter"] = "nearest";
                    data.W2R["Enhance"]["SmoothSkyGradient"] = "0";
                }
                else {
                    data.W2R["Enhance"]["TextureFilter"] = "bicubic";
                    data.W2R["Enhance"]["SmoothSkyGradient"] = "1";
                }

                data.W2R["Enhance"]["SmoothMotion"] = setCheckbox(cbSmoothMotion.Checked);
                data.W2R["Enhance"]["ChatFont"] = cmbChatFont.SelectedIndex >= 0 ? chatFontValues[cmbChatFont.SelectedIndex] : "medium";

                //[Zoom]
                if (!cbZoomMouse.Checked && !cbZoomKeyboard.Checked && !cbZoomTouch.Checked)
                {
                    data.W2R["Zoom"]["Enable"] = "0";
                    data.W2R["Zoom"]["MouseWheel"] = "0";
                    data.W2R["Zoom"]["Keyboard"] = "0";
                    data.W2R["Zoom"]["Touchscreen"] = "0";
                }
                else
                {
                    data.W2R["Zoom"]["Enable"] = "1";
                    data.W2R["Zoom"]["MouseWheel"] = setCheckbox(cbZoomMouse.Checked);
                    data.W2R["Zoom"]["Keyboard"] = setCheckbox(cbZoomKeyboard.Checked);
                    data.W2R["Zoom"]["Touchscreen"] = setCheckbox(cbZoomTouch.Checked);
                }
                parser.WriteFile(ini.W2R, data.W2R, UTF8withoutBOM);

                //ExtendedOptions.ini
                if (flwExtended.Visible) {
                    //[Settings]
                    data.EO["Settings"]["ExtendedChat"] = setCheckbox(cbExtChat.Checked);
                    //data.EO["Settings"]["Backflip"] = setCheckbox(cbExtBackflip.Checked);
                    data.EO["Settings"]["RedBlood"] = setCheckbox(cbExtBlood.Checked);
                    data.EO["Settings"]["FastCPU"] = setCheckbox(cbFastCPU.Checked);
                    parser.WriteFile(ini.EO, data.EO, UTF8withoutBOM);
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message,"Error");
            }
            try { global.sndSave.Play(); }
            catch { }
        }
        private void controlChange(object sender, EventArgs e)
        {
            if (global.ready) {
                if (sender is RadioButton) {
                    if ((sender as RadioButton).Checked) {
                        try {global.sndOption.Play();}
                        catch { }
                    }
                }
                else if (sender is CheckBox || sender is ComboBox) {
                    try { global.sndOption.Play(); }
                    catch { }
                }
            }
        }

        private void txtRes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
            }
        }

        private void removeLeadingZeroes(object sender)
        {
            string resVal = (sender as TextBox).Text;
            if (resVal[0].ToString() == "0") {
                (sender as TextBox).Text = resVal.TrimStart(new Char[] { '0' });
            }
        }

    }
}
