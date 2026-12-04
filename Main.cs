using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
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

        private readonly bool deferStartupLayout = LicenseManager.UsageMode != LicenseUsageMode.Designtime;

        public Main(){
            //Batch runtime layout until the controls and settings are ready.
            if (deferStartupLayout) {
                SuspendLayout();
            }
            InitializeComponent();
            if (deferStartupLayout) {
                tblDesign.SuspendLayout();
            }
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

        private void showError(string error, bool disableControls, bool showAudio){
            if (disableControls) {
                foreach (Control c in tblDesign.Controls) {
                    c.Enabled = false;
                }
                if (showAudio) {
                    lblHeadingAudio.Enabled = true;
                    lblApplications.Enabled = true;
                    flwAudio.Enabled = true;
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
                    showError("Display settings can not be changed while the game is running.", true, true);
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
            }
            finally {
                if (deferStartupLayout) {
                    tblDesign.ResumeLayout(true);
                    ResumeLayout(true);
                }
            }
        }

        private void loadSettings(){
            //Fix flickering
            typeof(Panel).InvokeMember("DoubleBuffered",
            BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
            null, tblDesign, new object[] { true });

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
            string strSettings, strDisplay, strRenderAuto, strMode, strModeWindowed, strModeFullscreen, strModeBorderless, strResolution, strRecommended, strOpen, strWidth, strHeight, strCavern, strVsync, strShader, strShaderSmooth, strShaderClassic, strZoom, strMouseSW, strKeyboard, strTouchscreen, strGame, strExtendedChat, /*strBackflip,*/ strBlood, strFastCPU, strSave, strAudio, strApplications, strVolume, strSoundbank;
            strVsync = "V-Sync";
            strShader = "Shader";
            strSoundbank = "SoundBank";
            switch (langVal) {
                case "cs":
                    //Credit: JPEXS
                    strSettings = "Nastavení";
                    strDisplay = "Zobrazení";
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
                    strShaderSmooth = "Vyhlazený";
                    strShaderClassic = "Klasický";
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
                    strAudio = "Audio";
                    strApplications = "Aplikace";
                    strVolume = "Nastavení hlasitosti";
                    strSoundbank = "Editor zvukové banky";
                    break;
                case "de":
                    strSettings = "Einstellungen";
                    strDisplay = "Bildschirm";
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
                    strShaderSmooth = "Geglättet";
                    strShaderClassic = "Klassisch";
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
                    strAudio = "Audio";
                    strApplications = "Anwendungen";
                    strVolume = "Lautstärke";
                    strSoundbank = "Stimmenbank";
                    break;
                case "es":
                    strSettings = "Configuraciones";
                    strDisplay = "Pantalla";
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
                    strShaderSmooth = "Suavizado";
                    strShaderClassic = "Clásico";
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
                    strAudio = "Sonido";
                    strApplications = "Aplicaciones";
                    strVolume = "Volumen";
                    strSoundbank = "Banco de voces";
                    break;
                case "es-419":
                    strSettings = "Ajustes";
                    strDisplay = "Pantalla";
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
                    strShaderSmooth = "Suavizado";
                    strShaderClassic = "Clásico";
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
                    strAudio = "Sonido";
                    strApplications = "Aplicaciones";
                    strVolume = "Volumen";
                    strSoundbank = "Banco de voces";
                    break;
                case "fr":
                    strSettings = "Paramètres";
                    strDisplay = "Écran";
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
                    strShaderSmooth = "Lissé";
                    strShaderClassic = "Classique";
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
                    strAudio = "Son";
                    strApplications = "Applications";
                    strVolume = "Volume";
                    strSoundbank = "Banque de sons";
                    break;
                case "is": //Credit: rubinho146 & friends
                    strSettings = "Stillingar";
                    strDisplay = "Skjár";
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
                    strShader = "Skyggir";
                    strShaderSmooth = "Mýkt";
                    strShaderClassic = "Upprunalegt";
                    strZoom = "Aðdráttur";
                    strMouseSW = "Músarhjól";
                    strKeyboard = "Lyklaborð";
                    strTouchscreen = "Snertiskjár";
                    strGame = "Leikur";
                    strExtendedChat = "Aukin stýring á spjallglugga";
                    strBlood = "Blóð";
                    strFastCPU = "Fljótlegri umferð fyrir CPU-leikarann";
                    strSave = "Vista breytingar";
                    strAudio = "Hljóð";
                    strApplications = "Forrit";
                    strVolume = "Hljóðstillingar";
                    strSoundbank = "Hljóðsafnsritill";
                    break;
                case "it":
                    strSettings = "Impostazioni";
                    strDisplay = "Schermo";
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
                    strShaderSmooth = "Smussato";
                    strShaderClassic = "Classico";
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
                    strAudio = "Audio";
                    strApplications = "Applicazioni";
                    strVolume = "Volume";
                    strSoundbank = "Banca di voci";
                    break;
                case "nl":
                    strSettings = "Instellingen";
                    strDisplay = "Scherm";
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
                    strShaderSmooth = "Vloeiend";
                    strShaderClassic = "Klassiek";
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
                    strAudio = "Geluid";
                    strApplications = "Applicaties";
                    strVolume = "Volume";
                    //strSoundbank = "SoundBank";
                    break;
                case "pl":
                    //Credit: Dawid8 + darekols
                    strSettings = "Ustawienia";
                    strDisplay = "Obraz";
                    strRenderAuto = "Automatycznie";
                    strMode = "Tryb";
                    strModeWindowed = "Okno";
                    strModeFullscreen = "Pełny ekran";
                    strModeBorderless = "Pełny ekran bez obramowania";
                    strResolution = "Rozdzielczość";
                    strRecommended = "Użyj zalecane";
                    strOpen = "Otwarty";
                    strWidth = "Szerokość";
                    strHeight = "Wysokość";
                    strCavern = "Jaskinia";
                    strShaderSmooth = "Wygładzony";
                    strShaderClassic = "Klasyczny";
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
                    strAudio = "Dźwiek";
                    strApplications = "Aplikacje";
                    strVolume = "Głośność";
                    strSoundbank = "Edytor SoundBanków";
                    break;
                case "pt":
                    //Credit: rubinho146
                    strSettings = "Opções";
                    strDisplay = "Ecrã";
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
                    strShaderSmooth = "Suave";
                    strShaderClassic = "Clássico";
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
                    strAudio = "Som";
                    strApplications = "Aplicações";
                    strVolume = "Volume";
                    strSoundbank = "Editor de Banco de Vozes";
                    break;
                case "pt-br":
                    //Credit: rubinho146
                    strSettings = "Opções";
                    strDisplay = "Tela";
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
                    strShaderSmooth = "Suave";
                    strShaderClassic = "Clássico";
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
                    strAudio = "Som";
                    strApplications = "Aplicações";
                    strVolume = "Volume";
                    strSoundbank = "Editor de Banco de Vozes";
                    break;
                case "ru":
                    strSettings = "Настройки";
                    strDisplay = "Экран";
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
                    strShader = "Шейдер";
                    strShaderSmooth = "Сглаженный";
                    strShaderClassic = "Классический";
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
                    strAudio = "Звук";
                    strApplications = " программное обеспечение";
                    strVolume = "Громкость";
                    //strSoundbank = "SoundBank";
                    break;
                case "sv":
                    strSettings = "Inställningar";
                    strDisplay = "Skärm";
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
                    strShaderSmooth = "Utjämnad";
                    strShaderClassic = "Klassisk";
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
                    strAudio = "Ljud";
                    strApplications = "Tillämpningsprogram";
                    strVolume = "Volym";
                    //strSoundbank = "SoundBank";
                    break;
                case "zh-Hans":
                    strSettings = "设置";
                    strDisplay = "显示";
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
                    strShader = "着色器";
                    strShaderSmooth = "平滑";
                    strShaderClassic = "经典";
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
                    strAudio = "音频";
                    strApplications = "应用程序";
                    strVolume = "音量设置";
                    strSoundbank = "音效库编辑器";
                    break;
                default:
                    strSettings = "Settings";
                    strDisplay = "Display";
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
                    strShader = "Shader";
                    strShaderSmooth = "Smooth";
                    strShaderClassic = "Original";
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
                    strAudio = "Audio";
                    strApplications = "Applications";
                    strVolume = "Volume Settings";
                    strSoundbank = "SoundBank Editor";
                    break;
            }

            //Apply language to controls
            this.Text = strSettings;
            lblHeadingDisplay.Text = strDisplay;
            rbRenderAuto.Text = strRenderAuto;
            lblMode.Text = strMode;
            rbDisplayWindowed.Text = strModeWindowed;
            rbDisplayFullscreen.Text = strModeFullscreen;
            rbDisplayBorderless.Text = strModeBorderless;
            lblResolution.Text = strResolution;
            cbRecommended.Text = strRecommended;
            lblResOpen.Text = strOpen;
            lblWidthOpen.Text = strWidth;
            lblHeightOpen.Text = strHeight;
            lblResCavern.Text = strCavern;
            lblWidthCavern.Text = strWidth;
            lblHeightCavern.Text = strHeight;
            lblVsync.Text = strVsync;
            lblShader.Text = strShader;
            rbShaderBC.Text = strShaderSmooth;
            rbShaderNN.Text = strShaderClassic;
            lblZoom.Text = strZoom;
            cbZoomMouse.Text = strMouseSW;
            cbZoomKeyboard.Text = strKeyboard;
            cbZoomTouch.Text = strTouchscreen;
            lblHeadingExtended.Text = strGame;
            cbExtChat.Text = strExtendedChat;
            //cbExtBackflip.Text = strBackflip;
            cbExtBlood.Text = strBlood;
            cbFastCPU.Text = strFastCPU;
            btnSave.Text = strSave;
            lblHeadingAudio.Text = strAudio;
            lblApplications.Text = strApplications;
            btnVolume.Text = strVolume;
            btnSoundbank.Text = strSoundbank;

            //Populate
            populate();
        }

        private int iniInt(string input)
        {
            try {
                var result = Int32.Parse(input);
                return result;
            }
            catch {
                return 0;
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
                    showError(errFilesMissing, true, false);
                }
                else {
                    //Get Resolutions
                    var screen = GetDisplayResolution();
                    screenRes.width = screen.Width;
                    screenRes.height = screen.Height;

                    //Parse INI data
                    var parser = new FileIniDataParser();
                    IniParser.Model.Configuration.IniParserConfiguration config = parser.Parser.Configuration;
                    config.CommentString = ";";
                    config.SkipInvalidLines = true;
                    config.AllowDuplicateKeys = true;
                    config.AllowDuplicateSections = true;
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
                    int settingVsync = iniInt(data.W2R["Display"]["VSync"]);
                    string settingShader = iniStr(data.W2R["Enhance"]["TextureFilter"]);

                    if (settingRenderer == "direct3d9") {
                        rbRenderD3D9.Checked = true;
                    }
                    else if (settingRenderer == "opengl") {
                        rbRenderOGL.Checked = true;
                    }
                    else {
                        rbRenderAuto.Checked = true;
                    }
                    if (settingDisplayMode == "fullscreen") {
                        rbDisplayFullscreen.Checked = true;
                    }
                    else if (settingDisplayMode == "windowed") {
                        rbDisplayWindowed.Checked = true;
                    }
                    else{
                        rbDisplayBorderless.Checked = true;
                    }
                    txtWidthOpen.Text = settingWidthOpen.ToString();
                    txtHeightOpen.Text = settingHeightOpen.ToString();
                    txtWidthCavern.Text = settingWidthCavern.ToString();
                    txtHeightCavern.Text = settingHeightCavern.ToString();
                    if (settingVsync == 1) {
                        cbVsync.Checked = true;
                    }
                    if (settingShader == "nearest") {
                        rbShaderNN.Checked = true;
                    }
                    else {
                        rbShaderBC.Checked = true;
                    }

                    int settingZoomEnable = iniInt(data.W2R["Zoom"]["Enable"]);
                    if (settingZoomEnable == 1) {
                        int settingZoomMouse = iniInt(data.W2R["Zoom"]["MouseWheel"]);
                        int settingZoomKeyboard = iniInt(data.W2R["Zoom"]["Keyboard"]);
                        int settingZoomTouch = iniInt(data.W2R["Zoom"]["Touchscreen"]);
                        if (settingZoomMouse == 1) { cbZoomMouse.Checked = true; }
                        if (settingZoomKeyboard == 1) { cbZoomKeyboard.Checked = true; }
                        if (settingZoomTouch == 1) { cbZoomTouch.Checked = true; }
                    }

                    if (!File.Exists(dll.EO)) {
                        lblHeadingExtended.Visible = false;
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
                    this.ActiveControl = lblHeadingDisplay;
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
                && rbDisplayBorderless.Checked;
        }

        private void recommendedSettingChanged(object sender, EventArgs e)
        {
            if (global.ready && (!(sender is RadioButton) || ((RadioButton)sender).Checked)) {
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
                    rbDisplayBorderless.Checked = true;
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
        private void btnVolume_Click(object sender, EventArgs e)
        {
            Process.Start("volume.exe");
        }
        private void btnSoundbank_Click(object sender, EventArgs e)
        {
            ProcessStartInfo _processStartInfo = new ProcessStartInfo();
            _processStartInfo.WorkingDirectory = Path.Combine(Environment.CurrentDirectory, "Data\\Wav");
            _processStartInfo.FileName = Path.Combine(Environment.CurrentDirectory, "Data\\Wav\\BankEditor.exe");
            Process myProcess = Process.Start(_processStartInfo);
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
                data.W2R["Display"]["OpenWidth"] = txtWidthOpen.Text;
                data.W2R["Display"]["OpenHeight"] = txtHeightOpen.Text;
                data.W2R["Display"]["CavernWidth"] = txtWidthCavern.Text;
                data.W2R["Display"]["CavernHeight"] = txtHeightCavern.Text;

                if (rbDisplayWindowed.Checked) {
                    data.W2R["Display"]["DisplayMode"] = "windowed";
                }
                else if (rbDisplayFullscreen.Checked) {
                    data.W2R["Display"]["DisplayMode"] = "fullscreen";
                }
                else if (rbDisplayBorderless.Checked) {
                    data.W2R["Display"]["DisplayMode"] = "borderless";
                }

                if (cbVsync.Checked) {
                    data.W2R["Display"]["VSync"] = "1";
                }
                else {
                    data.W2R["Display"]["VSync"] = "0";
                }

                if (rbRenderD3D9.Checked) {
                    data.W2R["Display"]["Renderer"] = "direct3d9";
                }
                else if (rbRenderOGL.Checked) {
                    data.W2R["Display"]["Renderer"] = "opengl";
                }
                else {
                    data.W2R["Display"]["Renderer"] = "auto";
                }

                //[Enhance]
                if (rbShaderNN.Checked) {
                    data.W2R["Enhance"]["TextureFilter"] = "nearest";
                    data.W2R["Enhance"]["SmoothSkyGradient"] = "0";
                }
                else {
                    data.W2R["Enhance"]["TextureFilter"] = "bicubic";
                    data.W2R["Enhance"]["SmoothSkyGradient"] = "1";
                }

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
                else if (sender is CheckBox) {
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
