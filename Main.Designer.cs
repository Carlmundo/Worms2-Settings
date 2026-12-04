namespace Worms2_Settings
{
    partial class Main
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.tblDesign = new System.Windows.Forms.TableLayoutPanel();
            this.flwDisplay = new System.Windows.Forms.FlowLayoutPanel();
            this.cmbDisplay = new System.Windows.Forms.ComboBox();
            this.lblResolution = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblVsync = new System.Windows.Forms.Label();
            this.lblZoom = new System.Windows.Forms.Label();
            this.flwZoom = new System.Windows.Forms.FlowLayoutPanel();
            this.cbZoomMouse = new System.Windows.Forms.CheckBox();
            this.cbZoomKeyboard = new System.Windows.Forms.CheckBox();
            this.cbZoomTouch = new System.Windows.Forms.CheckBox();
            this.flwVsync = new System.Windows.Forms.FlowLayoutPanel();
            this.cbVsync = new System.Windows.Forms.CheckBox();
            this.lblFrameLimit = new System.Windows.Forms.Label();
            this.cmbFrameLimit = new System.Windows.Forms.ComboBox();
            this.lblError = new System.Windows.Forms.Label();
            this.flwResOpen = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWidthOpen = new System.Windows.Forms.Label();
            this.txtWidthOpen = new System.Windows.Forms.TextBox();
            this.lblHeightOpen = new System.Windows.Forms.Label();
            this.txtHeightOpen = new System.Windows.Forms.TextBox();
            this.flwResCavern = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWidthCavern = new System.Windows.Forms.Label();
            this.txtWidthCavern = new System.Windows.Forms.TextBox();
            this.lblHeightCavern = new System.Windows.Forms.Label();
            this.txtHeightCavern = new System.Windows.Forms.TextBox();
            this.lblResOpen = new System.Windows.Forms.Label();
            this.lblResCavern = new System.Windows.Forms.Label();
            this.flwRes = new System.Windows.Forms.FlowLayoutPanel();
            this.cbRecommended = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblGame = new System.Windows.Forms.Label();
            this.flwExtended = new System.Windows.Forms.FlowLayoutPanel();
            this.cbExtChat = new System.Windows.Forms.CheckBox();
            this.cbExtBlood = new System.Windows.Forms.CheckBox();
            this.cbFastCPU = new System.Windows.Forms.CheckBox();
            this.lblRenderer = new System.Windows.Forms.Label();
            this.flwRenderer = new System.Windows.Forms.FlowLayoutPanel();
            this.cmbRenderer = new System.Windows.Forms.ComboBox();
            this.lblShader = new System.Windows.Forms.Label();
            this.flwShader = new System.Windows.Forms.FlowLayoutPanel();
            this.rbShaderBC = new System.Windows.Forms.RadioButton();
            this.rbShaderNN = new System.Windows.Forms.RadioButton();
            this.lblSmoothMotion = new System.Windows.Forms.Label();
            this.flwSmoothMotion = new System.Windows.Forms.FlowLayoutPanel();
            this.cbSmoothMotion = new System.Windows.Forms.CheckBox();
            this.lblChatFontSize = new System.Windows.Forms.Label();
            this.flwChatFont = new System.Windows.Forms.FlowLayoutPanel();
            this.cmbChatFont = new System.Windows.Forms.ComboBox();
            this.timerProcess = new System.Windows.Forms.Timer(this.components);
            this.tblDesign.SuspendLayout();
            this.flwDisplay.SuspendLayout();
            this.flwZoom.SuspendLayout();
            this.flwVsync.SuspendLayout();
            this.flwResOpen.SuspendLayout();
            this.flwResCavern.SuspendLayout();
            this.flwRes.SuspendLayout();
            this.flwExtended.SuspendLayout();
            this.flwRenderer.SuspendLayout();
            this.flwShader.SuspendLayout();
            this.flwSmoothMotion.SuspendLayout();
            this.flwChatFont.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblDesign
            // 
            this.tblDesign.AutoSize = true;
            this.tblDesign.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tblDesign.BackgroundImage")));
            this.tblDesign.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tblDesign.ColumnCount = 2;
            this.tblDesign.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblDesign.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tblDesign.Controls.Add(this.flwDisplay, 1, 1);
            this.tblDesign.Controls.Add(this.lblResolution, 0, 2);
            this.tblDesign.Controls.Add(this.lblMode, 0, 1);
            this.tblDesign.Controls.Add(this.lblVsync, 0, 5);
            this.tblDesign.Controls.Add(this.lblZoom, 0, 9);
            this.tblDesign.Controls.Add(this.flwZoom, 1, 9);
            this.tblDesign.Controls.Add(this.flwVsync, 1, 5);
            this.tblDesign.Controls.Add(this.lblError, 0, 12);
            this.tblDesign.Controls.Add(this.flwResOpen, 1, 3);
            this.tblDesign.Controls.Add(this.flwResCavern, 1, 4);
            this.tblDesign.Controls.Add(this.lblResOpen, 0, 3);
            this.tblDesign.Controls.Add(this.lblResCavern, 0, 4);
            this.tblDesign.Controls.Add(this.flwRes, 1, 2);
            this.tblDesign.Controls.Add(this.btnSave, 0, 11);
            this.tblDesign.Controls.Add(this.lblGame, 0, 10);
            this.tblDesign.Controls.Add(this.flwExtended, 1, 10);
            this.tblDesign.Controls.Add(this.lblRenderer, 0, 0);
            this.tblDesign.Controls.Add(this.flwRenderer, 1, 0);
            this.tblDesign.Controls.Add(this.lblShader, 0, 6);
            this.tblDesign.Controls.Add(this.flwShader, 1, 6);
            this.tblDesign.Controls.Add(this.lblSmoothMotion, 0, 7);
            this.tblDesign.Controls.Add(this.flwSmoothMotion, 1, 7);
            this.tblDesign.Controls.Add(this.lblChatFontSize, 0, 8);
            this.tblDesign.Controls.Add(this.flwChatFont, 1, 8);
            this.tblDesign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblDesign.Location = new System.Drawing.Point(0, 0);
            this.tblDesign.Name = "tblDesign";
            this.tblDesign.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tblDesign.RowCount = 13;
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblDesign.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblDesign.Size = new System.Drawing.Size(489, 547);
            this.tblDesign.TabIndex = 0;
            // 
            // flwDisplay
            // 
            this.flwDisplay.AutoSize = true;
            this.flwDisplay.BackColor = System.Drawing.Color.Transparent;
            this.flwDisplay.Controls.Add(this.cmbDisplay);
            this.flwDisplay.Location = new System.Drawing.Point(210, 64);
            this.flwDisplay.Name = "flwDisplay";
            this.flwDisplay.Size = new System.Drawing.Size(59, 43);
            this.flwDisplay.TabIndex = 1;
            // 
            // cmbDisplay
            // 
            this.cmbDisplay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDisplay.FormattingEnabled = true;
            this.cmbDisplay.Items.AddRange(new object[] {
            "Windowed",
            "Fullscreen",
            "Borderless"});
            this.cmbDisplay.Location = new System.Drawing.Point(3, 3);
            this.cmbDisplay.Name = "cmbDisplay";
            this.cmbDisplay.Size = new System.Drawing.Size(53, 37);
            this.cmbDisplay.TabIndex = 0;
            this.cmbDisplay.SelectedIndexChanged += new System.EventHandler(this.recommendedSettingChanged);
            // 
            // lblResolution
            // 
            this.lblResolution.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblResolution.AutoSize = true;
            this.lblResolution.BackColor = System.Drawing.Color.Transparent;
            this.lblResolution.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResolution.Location = new System.Drawing.Point(66, 115);
            this.lblResolution.Margin = new System.Windows.Forms.Padding(3);
            this.lblResolution.Name = "lblResolution";
            this.lblResolution.Size = new System.Drawing.Size(138, 29);
            this.lblResolution.TabIndex = 2;
            this.lblResolution.Text = "Resolution";
            this.lblResolution.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMode
            // 
            this.lblMode.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblMode.AutoSize = true;
            this.lblMode.BackColor = System.Drawing.Color.Transparent;
            this.lblMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.Location = new System.Drawing.Point(125, 71);
            this.lblMode.Margin = new System.Windows.Forms.Padding(3);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(79, 29);
            this.lblMode.TabIndex = 1;
            this.lblMode.Text = "Mode";
            // 
            // lblVsync
            // 
            this.lblVsync.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblVsync.AutoSize = true;
            this.lblVsync.BackColor = System.Drawing.Color.Transparent;
            this.lblVsync.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVsync.Location = new System.Drawing.Point(110, 312);
            this.lblVsync.Margin = new System.Windows.Forms.Padding(3);
            this.lblVsync.MinimumSize = new System.Drawing.Size(0, 37);
            this.lblVsync.Name = "lblVsync";
            this.lblVsync.Size = new System.Drawing.Size(94, 37);
            this.lblVsync.TabIndex = 5;
            this.lblVsync.Text = "V-Sync";
            this.lblVsync.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblZoom
            // 
            this.lblZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblZoom.AutoSize = true;
            this.lblZoom.BackColor = System.Drawing.Color.Transparent;
            this.lblZoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblZoom.Location = new System.Drawing.Point(125, 484);
            this.lblZoom.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(79, 29);
            this.lblZoom.TabIndex = 9;
            this.lblZoom.Text = "Zoom";
            // 
            // flwZoom
            // 
            this.flwZoom.AutoSize = true;
            this.flwZoom.BackColor = System.Drawing.Color.Transparent;
            this.flwZoom.Controls.Add(this.cbZoomMouse);
            this.flwZoom.Controls.Add(this.cbZoomKeyboard);
            this.flwZoom.Controls.Add(this.cbZoomTouch);
            this.flwZoom.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flwZoom.Location = new System.Drawing.Point(210, 479);
            this.flwZoom.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.flwZoom.Name = "flwZoom";
            this.flwZoom.Size = new System.Drawing.Size(253, 117);
            this.flwZoom.TabIndex = 9;
            // 
            // cbZoomMouse
            // 
            this.cbZoomMouse.AutoSize = true;
            this.cbZoomMouse.Location = new System.Drawing.Point(3, 3);
            this.cbZoomMouse.Name = "cbZoomMouse";
            this.cbZoomMouse.Size = new System.Drawing.Size(247, 33);
            this.cbZoomMouse.TabIndex = 0;
            this.cbZoomMouse.Text = "Mouse scroll wheel";
            this.cbZoomMouse.UseVisualStyleBackColor = true;
            this.cbZoomMouse.CheckedChanged += new System.EventHandler(this.controlChange);
            // 
            // cbZoomKeyboard
            // 
            this.cbZoomKeyboard.AutoSize = true;
            this.cbZoomKeyboard.Location = new System.Drawing.Point(3, 42);
            this.cbZoomKeyboard.Name = "cbZoomKeyboard";
            this.cbZoomKeyboard.Size = new System.Drawing.Size(194, 33);
            this.cbZoomKeyboard.TabIndex = 1;
            this.cbZoomKeyboard.Text = "Keyboard (+/-)";
            this.cbZoomKeyboard.UseVisualStyleBackColor = true;
            this.cbZoomKeyboard.CheckedChanged += new System.EventHandler(this.controlChange);
            // 
            // cbZoomTouch
            // 
            this.cbZoomTouch.AutoSize = true;
            this.cbZoomTouch.Location = new System.Drawing.Point(3, 81);
            this.cbZoomTouch.Name = "cbZoomTouch";
            this.cbZoomTouch.Size = new System.Drawing.Size(180, 33);
            this.cbZoomTouch.TabIndex = 2;
            this.cbZoomTouch.Text = "Touchscreen";
            this.cbZoomTouch.UseVisualStyleBackColor = true;
            this.cbZoomTouch.CheckedChanged += new System.EventHandler(this.controlChange);
            // 
            // flwVsync
            // 
            this.flwVsync.AutoSize = true;
            this.flwVsync.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flwVsync.BackColor = System.Drawing.Color.Transparent;
            this.flwVsync.Controls.Add(this.cbVsync);
            this.flwVsync.Controls.Add(this.lblFrameLimit);
            this.flwVsync.Controls.Add(this.cmbFrameLimit);
            this.flwVsync.Location = new System.Drawing.Point(207, 309);
            this.flwVsync.Margin = new System.Windows.Forms.Padding(0);
            this.flwVsync.Name = "flwVsync";
            this.flwVsync.Size = new System.Drawing.Size(205, 43);
            this.flwVsync.TabIndex = 5;
            this.flwVsync.WrapContents = false;
            // 
            // cbVsync
            // 
            this.cbVsync.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbVsync.AutoSize = true;
            this.cbVsync.Location = new System.Drawing.Point(3, 11);
            this.cbVsync.Name = "cbVsync";
            this.cbVsync.Size = new System.Drawing.Size(22, 21);
            this.cbVsync.TabIndex = 0;
            this.cbVsync.UseVisualStyleBackColor = true;
            this.cbVsync.CheckedChanged += new System.EventHandler(this.controlChange);
            // 
            // lblFrameLimit
            // 
            this.lblFrameLimit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblFrameLimit.AutoSize = true;
            this.lblFrameLimit.BackColor = System.Drawing.Color.Transparent;
            this.lblFrameLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrameLimit.Location = new System.Drawing.Point(33, 3);
            this.lblFrameLimit.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.lblFrameLimit.MinimumSize = new System.Drawing.Size(0, 37);
            this.lblFrameLimit.Name = "lblFrameLimit";
            this.lblFrameLimit.Size = new System.Drawing.Size(126, 37);
            this.lblFrameLimit.TabIndex = 1;
            this.lblFrameLimit.Text = "FPS Limit";
            this.lblFrameLimit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbFrameLimit
            // 
            this.cmbFrameLimit.FormattingEnabled = true;
            this.cmbFrameLimit.Items.AddRange(new object[] {
            "Off",
            "50"});
            this.cmbFrameLimit.Location = new System.Drawing.Point(165, 3);
            this.cmbFrameLimit.Name = "cmbFrameLimit";
            this.cmbFrameLimit.Size = new System.Drawing.Size(37, 37);
            this.cmbFrameLimit.TabIndex = 2;
            this.cmbFrameLimit.SelectedIndexChanged += new System.EventHandler(this.controlChange);
            this.cmbFrameLimit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbFrameLimit_KeyPress);
            this.cmbFrameLimit.Validating += new System.ComponentModel.CancelEventHandler(this.cmbFrameLimit_Validating);
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.tblDesign.SetColumnSpan(this.lblError, 2);
            this.lblError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblError.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(16, 793);
            this.lblError.Margin = new System.Windows.Forms.Padding(3);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(515, 29);
            this.lblError.TabIndex = 0;
            this.lblError.Visible = false;
            // 
            // flwResOpen
            // 
            this.flwResOpen.AutoSize = true;
            this.flwResOpen.BackColor = System.Drawing.Color.Transparent;
            this.flwResOpen.Controls.Add(this.lblWidthOpen);
            this.flwResOpen.Controls.Add(this.txtWidthOpen);
            this.flwResOpen.Controls.Add(this.lblHeightOpen);
            this.flwResOpen.Controls.Add(this.txtHeightOpen);
            this.flwResOpen.Location = new System.Drawing.Point(210, 149);
            this.flwResOpen.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.flwResOpen.Name = "flwResOpen";
            this.flwResOpen.Size = new System.Drawing.Size(250, 80);
            this.flwResOpen.TabIndex = 3;
            // 
            // lblWidthOpen
            // 
            this.lblWidthOpen.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblWidthOpen.AutoSize = true;
            this.lblWidthOpen.Location = new System.Drawing.Point(3, 5);
            this.lblWidthOpen.Margin = new System.Windows.Forms.Padding(3);
            this.lblWidthOpen.Name = "lblWidthOpen";
            this.lblWidthOpen.Size = new System.Drawing.Size(74, 29);
            this.lblWidthOpen.TabIndex = 0;
            this.lblWidthOpen.Text = "Width";
            // 
            // txtWidthOpen
            // 
            this.txtWidthOpen.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtWidthOpen.Location = new System.Drawing.Point(83, 3);
            this.txtWidthOpen.Name = "txtWidthOpen";
            this.txtWidthOpen.Size = new System.Drawing.Size(75, 34);
            this.txtWidthOpen.TabIndex = 1;
            this.txtWidthOpen.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWidthOpen.TextChanged += new System.EventHandler(this.recommendedSettingChanged);
            this.txtWidthOpen.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRes_KeyPress);
            // 
            // lblHeightOpen
            // 
            this.lblHeightOpen.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblHeightOpen.AutoSize = true;
            this.lblHeightOpen.Location = new System.Drawing.Point(164, 5);
            this.lblHeightOpen.Margin = new System.Windows.Forms.Padding(3);
            this.lblHeightOpen.Name = "lblHeightOpen";
            this.lblHeightOpen.Size = new System.Drawing.Size(83, 29);
            this.lblHeightOpen.TabIndex = 2;
            this.lblHeightOpen.Text = "Height";
            // 
            // txtHeightOpen
            // 
            this.txtHeightOpen.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtHeightOpen.Location = new System.Drawing.Point(3, 43);
            this.txtHeightOpen.Name = "txtHeightOpen";
            this.txtHeightOpen.Size = new System.Drawing.Size(75, 34);
            this.txtHeightOpen.TabIndex = 3;
            this.txtHeightOpen.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHeightOpen.TextChanged += new System.EventHandler(this.recommendedSettingChanged);
            this.txtHeightOpen.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRes_KeyPress);
            // 
            // flwResCavern
            // 
            this.flwResCavern.AutoSize = true;
            this.flwResCavern.BackColor = System.Drawing.Color.Transparent;
            this.flwResCavern.Controls.Add(this.lblWidthCavern);
            this.flwResCavern.Controls.Add(this.txtWidthCavern);
            this.flwResCavern.Controls.Add(this.lblHeightCavern);
            this.flwResCavern.Controls.Add(this.txtHeightCavern);
            this.flwResCavern.Location = new System.Drawing.Point(210, 229);
            this.flwResCavern.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.flwResCavern.Name = "flwResCavern";
            this.flwResCavern.Size = new System.Drawing.Size(250, 80);
            this.flwResCavern.TabIndex = 4;
            // 
            // lblWidthCavern
            // 
            this.lblWidthCavern.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblWidthCavern.AutoSize = true;
            this.lblWidthCavern.Location = new System.Drawing.Point(3, 5);
            this.lblWidthCavern.Margin = new System.Windows.Forms.Padding(3);
            this.lblWidthCavern.Name = "lblWidthCavern";
            this.lblWidthCavern.Size = new System.Drawing.Size(74, 29);
            this.lblWidthCavern.TabIndex = 0;
            this.lblWidthCavern.Text = "Width";
            // 
            // txtWidthCavern
            // 
            this.txtWidthCavern.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtWidthCavern.Location = new System.Drawing.Point(83, 3);
            this.txtWidthCavern.Name = "txtWidthCavern";
            this.txtWidthCavern.Size = new System.Drawing.Size(75, 34);
            this.txtWidthCavern.TabIndex = 1;
            this.txtWidthCavern.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWidthCavern.TextChanged += new System.EventHandler(this.recommendedSettingChanged);
            // 
            // lblHeightCavern
            // 
            this.lblHeightCavern.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblHeightCavern.AutoSize = true;
            this.lblHeightCavern.Location = new System.Drawing.Point(164, 5);
            this.lblHeightCavern.Margin = new System.Windows.Forms.Padding(3);
            this.lblHeightCavern.Name = "lblHeightCavern";
            this.lblHeightCavern.Size = new System.Drawing.Size(83, 29);
            this.lblHeightCavern.TabIndex = 2;
            this.lblHeightCavern.Text = "Height";
            // 
            // txtHeightCavern
            // 
            this.txtHeightCavern.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtHeightCavern.Location = new System.Drawing.Point(3, 43);
            this.txtHeightCavern.Name = "txtHeightCavern";
            this.txtHeightCavern.Size = new System.Drawing.Size(75, 34);
            this.txtHeightCavern.TabIndex = 3;
            this.txtHeightCavern.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHeightCavern.TextChanged += new System.EventHandler(this.recommendedSettingChanged);
            // 
            // lblResOpen
            // 
            this.lblResOpen.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblResOpen.AutoSize = true;
            this.lblResOpen.BackColor = System.Drawing.Color.Transparent;
            this.lblResOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResOpen.Location = new System.Drawing.Point(131, 174);
            this.lblResOpen.Margin = new System.Windows.Forms.Padding(3);
            this.lblResOpen.Name = "lblResOpen";
            this.lblResOpen.Size = new System.Drawing.Size(73, 29);
            this.lblResOpen.TabIndex = 3;
            this.lblResOpen.Text = "Open";
            this.lblResOpen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResCavern
            // 
            this.lblResCavern.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblResCavern.AutoSize = true;
            this.lblResCavern.BackColor = System.Drawing.Color.Transparent;
            this.lblResCavern.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResCavern.Location = new System.Drawing.Point(115, 254);
            this.lblResCavern.Margin = new System.Windows.Forms.Padding(3);
            this.lblResCavern.Name = "lblResCavern";
            this.lblResCavern.Size = new System.Drawing.Size(89, 29);
            this.lblResCavern.TabIndex = 4;
            this.lblResCavern.Text = "Cavern";
            this.lblResCavern.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flwRes
            // 
            this.flwRes.AutoSize = true;
            this.flwRes.BackColor = System.Drawing.Color.Transparent;
            this.flwRes.Controls.Add(this.cbRecommended);
            this.flwRes.Location = new System.Drawing.Point(210, 110);
            this.flwRes.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.flwRes.Name = "flwRes";
            this.flwRes.Size = new System.Drawing.Size(251, 39);
            this.flwRes.TabIndex = 2;
            // 
            // cbRecommended
            // 
            this.cbRecommended.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbRecommended.AutoSize = true;
            this.cbRecommended.Location = new System.Drawing.Point(3, 3);
            this.cbRecommended.Name = "cbRecommended";
            this.cbRecommended.Size = new System.Drawing.Size(245, 33);
            this.cbRecommended.TabIndex = 0;
            this.cbRecommended.Text = "Use recommended";
            this.cbRecommended.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.cbRecommended.UseVisualStyleBackColor = true;
            this.cbRecommended.CheckedChanged += new System.EventHandler(this.cbRecommended_CheckedChanged);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.AutoSize = true;
            this.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblDesign.SetColumnSpan(this.btnSave, 2);
            this.btnSave.Location = new System.Drawing.Point(174, 728);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(10);
            this.btnSave.Size = new System.Drawing.Size(199, 59);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Save Changes";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblGame
            // 
            this.lblGame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGame.AutoSize = true;
            this.lblGame.BackColor = System.Drawing.Color.Transparent;
            this.lblGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGame.Location = new System.Drawing.Point(122, 601);
            this.lblGame.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.lblGame.Name = "lblGame";
            this.lblGame.Size = new System.Drawing.Size(82, 29);
            this.lblGame.TabIndex = 10;
            this.lblGame.Text = "Game";
            // 
            // flwExtended
            // 
            this.flwExtended.AutoSize = true;
            this.flwExtended.BackColor = System.Drawing.Color.Transparent;
            this.flwExtended.Controls.Add(this.cbExtChat);
            this.flwExtended.Controls.Add(this.cbExtBlood);
            this.flwExtended.Controls.Add(this.cbFastCPU);
            this.flwExtended.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flwExtended.Location = new System.Drawing.Point(210, 596);
            this.flwExtended.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.flwExtended.Name = "flwExtended";
            this.flwExtended.Size = new System.Drawing.Size(321, 117);
            this.flwExtended.TabIndex = 10;
            // 
            // cbExtChat
            // 
            this.cbExtChat.AutoSize = true;
            this.cbExtChat.Location = new System.Drawing.Point(3, 3);
            this.cbExtChat.Name = "cbExtChat";
            this.cbExtChat.Size = new System.Drawing.Size(315, 33);
            this.cbExtChat.TabIndex = 0;
            this.cbExtChat.Text = "Extended chat box editing";
            this.cbExtChat.UseVisualStyleBackColor = true;
            // 
            // cbExtBlood
            // 
            this.cbExtBlood.AutoSize = true;
            this.cbExtBlood.Location = new System.Drawing.Point(3, 42);
            this.cbExtBlood.Name = "cbExtBlood";
            this.cbExtBlood.Size = new System.Drawing.Size(103, 33);
            this.cbExtBlood.TabIndex = 1;
            this.cbExtBlood.Text = "Blood";
            this.cbExtBlood.UseVisualStyleBackColor = true;
            // 
            // cbFastCPU
            // 
            this.cbFastCPU.AutoSize = true;
            this.cbFastCPU.Location = new System.Drawing.Point(3, 81);
            this.cbFastCPU.Name = "cbFastCPU";
            this.cbFastCPU.Size = new System.Drawing.Size(221, 33);
            this.cbFastCPU.TabIndex = 2;
            this.cbFastCPU.Text = "Faster CPU turns";
            this.cbFastCPU.UseVisualStyleBackColor = true;
            // 
            // lblRenderer
            // 
            this.lblRenderer.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblRenderer.AutoSize = true;
            this.lblRenderer.BackColor = System.Drawing.Color.Transparent;
            this.lblRenderer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRenderer.Location = new System.Drawing.Point(81, 21);
            this.lblRenderer.Margin = new System.Windows.Forms.Padding(3, 1, 3, 3);
            this.lblRenderer.Name = "lblRenderer";
            this.lblRenderer.Size = new System.Drawing.Size(123, 29);
            this.lblRenderer.TabIndex = 0;
            this.lblRenderer.Text = "Renderer";
            // 
            // flwRenderer
            // 
            this.flwRenderer.AutoSize = true;
            this.flwRenderer.BackColor = System.Drawing.Color.Transparent;
            this.flwRenderer.Controls.Add(this.cmbRenderer);
            this.flwRenderer.Location = new System.Drawing.Point(210, 15);
            this.flwRenderer.Name = "flwRenderer";
            this.flwRenderer.Size = new System.Drawing.Size(56, 43);
            this.flwRenderer.TabIndex = 0;
            // 
            // cmbRenderer
            // 
            this.cmbRenderer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRenderer.FormattingEnabled = true;
            this.cmbRenderer.IntegralHeight = false;
            this.cmbRenderer.Items.AddRange(new object[] {
            "Auto",
            "Direct3D 9",
            "OpenGL"});
            this.cmbRenderer.Location = new System.Drawing.Point(3, 3);
            this.cmbRenderer.Name = "cmbRenderer";
            this.cmbRenderer.Size = new System.Drawing.Size(50, 37);
            this.cmbRenderer.TabIndex = 0;
            this.cmbRenderer.SelectedIndexChanged += new System.EventHandler(this.controlChange);
            // 
            // lblShader
            // 
            this.lblShader.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblShader.AutoSize = true;
            this.lblShader.BackColor = System.Drawing.Color.Transparent;
            this.lblShader.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShader.Location = new System.Drawing.Point(107, 359);
            this.lblShader.Margin = new System.Windows.Forms.Padding(3, 1, 3, 3);
            this.lblShader.Name = "lblShader";
            this.lblShader.Size = new System.Drawing.Size(97, 29);
            this.lblShader.TabIndex = 6;
            this.lblShader.Text = "Shader";
            // 
            // flwShader
            // 
            this.flwShader.AutoSize = true;
            this.flwShader.BackColor = System.Drawing.Color.Transparent;
            this.flwShader.Controls.Add(this.rbShaderBC);
            this.flwShader.Controls.Add(this.rbShaderNN);
            this.flwShader.Location = new System.Drawing.Point(210, 355);
            this.flwShader.Name = "flwShader";
            this.flwShader.Size = new System.Drawing.Size(249, 39);
            this.flwShader.TabIndex = 6;
            // 
            // rbShaderBC
            // 
            this.rbShaderBC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbShaderBC.AutoSize = true;
            this.rbShaderBC.Checked = true;
            this.rbShaderBC.Location = new System.Drawing.Point(3, 3);
            this.rbShaderBC.Name = "rbShaderBC";
            this.rbShaderBC.Size = new System.Drawing.Size(121, 33);
            this.rbShaderBC.TabIndex = 0;
            this.rbShaderBC.TabStop = true;
            this.rbShaderBC.Text = "Smooth";
            this.rbShaderBC.UseVisualStyleBackColor = true;
            // 
            // rbShaderNN
            // 
            this.rbShaderNN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbShaderNN.AutoSize = true;
            this.rbShaderNN.Location = new System.Drawing.Point(130, 3);
            this.rbShaderNN.Name = "rbShaderNN";
            this.rbShaderNN.Size = new System.Drawing.Size(116, 33);
            this.rbShaderNN.TabIndex = 1;
            this.rbShaderNN.Text = "Classic";
            this.rbShaderNN.UseVisualStyleBackColor = true;
            // 
            // lblSmoothMotion
            // 
            this.lblSmoothMotion.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblSmoothMotion.AutoSize = true;
            this.lblSmoothMotion.BackColor = System.Drawing.Color.Transparent;
            this.lblSmoothMotion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSmoothMotion.Location = new System.Drawing.Point(16, 398);
            this.lblSmoothMotion.Margin = new System.Windows.Forms.Padding(3, 1, 3, 3);
            this.lblSmoothMotion.Name = "lblSmoothMotion";
            this.lblSmoothMotion.Size = new System.Drawing.Size(188, 29);
            this.lblSmoothMotion.TabIndex = 7;
            this.lblSmoothMotion.Text = "Smooth Motion";
            // 
            // flwSmoothMotion
            // 
            this.flwSmoothMotion.AutoSize = true;
            this.flwSmoothMotion.BackColor = System.Drawing.Color.Transparent;
            this.flwSmoothMotion.Controls.Add(this.cbSmoothMotion);
            this.flwSmoothMotion.Location = new System.Drawing.Point(210, 400);
            this.flwSmoothMotion.Name = "flwSmoothMotion";
            this.flwSmoothMotion.Size = new System.Drawing.Size(28, 27);
            this.flwSmoothMotion.TabIndex = 7;
            // 
            // cbSmoothMotion
            // 
            this.cbSmoothMotion.AutoSize = true;
            this.cbSmoothMotion.Checked = true;
            this.cbSmoothMotion.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbSmoothMotion.Location = new System.Drawing.Point(3, 3);
            this.cbSmoothMotion.Name = "cbSmoothMotion";
            this.cbSmoothMotion.Size = new System.Drawing.Size(22, 21);
            this.cbSmoothMotion.TabIndex = 0;
            this.cbSmoothMotion.UseVisualStyleBackColor = true;
            this.cbSmoothMotion.CheckedChanged += new System.EventHandler(this.controlChange);
            // 
            // lblChatFontSize
            // 
            this.lblChatFontSize.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblChatFontSize.AutoSize = true;
            this.lblChatFontSize.BackColor = System.Drawing.Color.Transparent;
            this.lblChatFontSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChatFontSize.Location = new System.Drawing.Point(21, 436);
            this.lblChatFontSize.Margin = new System.Windows.Forms.Padding(3);
            this.lblChatFontSize.MinimumSize = new System.Drawing.Size(0, 37);
            this.lblChatFontSize.Name = "lblChatFontSize";
            this.lblChatFontSize.Size = new System.Drawing.Size(183, 37);
            this.lblChatFontSize.TabIndex = 8;
            this.lblChatFontSize.Text = "Chat Font Size";
            this.lblChatFontSize.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flwChatFont
            // 
            this.flwChatFont.AutoSize = true;
            this.flwChatFont.BackColor = System.Drawing.Color.Transparent;
            this.flwChatFont.Controls.Add(this.cmbChatFont);
            this.flwChatFont.Location = new System.Drawing.Point(210, 433);
            this.flwChatFont.Name = "flwChatFont";
            this.flwChatFont.Size = new System.Drawing.Size(56, 43);
            this.flwChatFont.TabIndex = 8;
            // 
            // cmbChatFont
            // 
            this.cmbChatFont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChatFont.FormattingEnabled = true;
            this.cmbChatFont.Items.AddRange(new object[] {
            "Default",
            "Small",
            "Medium",
            "Large"});
            this.cmbChatFont.Location = new System.Drawing.Point(3, 3);
            this.cmbChatFont.Name = "cmbChatFont";
            this.cmbChatFont.Size = new System.Drawing.Size(50, 37);
            this.cmbChatFont.TabIndex = 0;
            this.cmbChatFont.SelectedIndexChanged += new System.EventHandler(this.controlChange);
            // 
            // timerProcess
            // 
            this.timerProcess.Interval = 2000;
            this.timerProcess.Tick += new System.EventHandler(this.timerProcess_Tick);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(489, 547);
            this.Controls.Add(this.tblDesign);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Worms 2 Settings";
            this.Load += new System.EventHandler(this.Main_Load);
            this.tblDesign.ResumeLayout(false);
            this.tblDesign.PerformLayout();
            this.flwDisplay.ResumeLayout(false);
            this.flwZoom.ResumeLayout(false);
            this.flwZoom.PerformLayout();
            this.flwVsync.ResumeLayout(false);
            this.flwVsync.PerformLayout();
            this.flwResOpen.ResumeLayout(false);
            this.flwResOpen.PerformLayout();
            this.flwResCavern.ResumeLayout(false);
            this.flwResCavern.PerformLayout();
            this.flwRes.ResumeLayout(false);
            this.flwRes.PerformLayout();
            this.flwExtended.ResumeLayout(false);
            this.flwExtended.PerformLayout();
            this.flwRenderer.ResumeLayout(false);
            this.flwShader.ResumeLayout(false);
            this.flwShader.PerformLayout();
            this.flwSmoothMotion.ResumeLayout(false);
            this.flwSmoothMotion.PerformLayout();
            this.flwChatFont.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblDesign;
        private System.Windows.Forms.Label lblResolution;
        private System.Windows.Forms.FlowLayoutPanel flwRes;
        private System.Windows.Forms.Label lblWidthOpen;
        private System.Windows.Forms.TextBox txtWidthOpen;
        private System.Windows.Forms.Label lblHeightOpen;
        private System.Windows.Forms.TextBox txtHeightOpen;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.CheckBox cbRecommended;
        private System.Windows.Forms.ComboBox cmbDisplay;
        private System.Windows.Forms.FlowLayoutPanel flwDisplay;
        private System.Windows.Forms.CheckBox cbVsync;
        private System.Windows.Forms.Label lblFrameLimit;
        private System.Windows.Forms.ComboBox cmbFrameLimit;
        private System.Windows.Forms.Label lblVsync;
        private System.Windows.Forms.Label lblZoom;
        private System.Windows.Forms.FlowLayoutPanel flwZoom;
        private System.Windows.Forms.CheckBox cbZoomMouse;
        private System.Windows.Forms.CheckBox cbZoomKeyboard;
        private System.Windows.Forms.CheckBox cbZoomTouch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.FlowLayoutPanel flwVsync;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblSmoothMotion;
        private System.Windows.Forms.FlowLayoutPanel flwSmoothMotion;
        private System.Windows.Forms.CheckBox cbSmoothMotion;
        private System.Windows.Forms.Label lblChatFontSize;
        private System.Windows.Forms.FlowLayoutPanel flwChatFont;
        private System.Windows.Forms.ComboBox cmbChatFont;
        private System.Windows.Forms.Timer timerProcess;
        private System.Windows.Forms.FlowLayoutPanel flwResOpen;
        private System.Windows.Forms.FlowLayoutPanel flwResCavern;
        private System.Windows.Forms.Label lblWidthCavern;
        private System.Windows.Forms.TextBox txtWidthCavern;
        private System.Windows.Forms.Label lblHeightCavern;
        private System.Windows.Forms.TextBox txtHeightCavern;
        private System.Windows.Forms.Label lblResOpen;
        private System.Windows.Forms.Label lblResCavern;
        private System.Windows.Forms.Label lblShader;
        private System.Windows.Forms.FlowLayoutPanel flwShader;
        private System.Windows.Forms.RadioButton rbShaderBC;
        private System.Windows.Forms.RadioButton rbShaderNN;
        private System.Windows.Forms.Label lblGame;
        private System.Windows.Forms.FlowLayoutPanel flwExtended;
        private System.Windows.Forms.CheckBox cbExtChat;
        private System.Windows.Forms.CheckBox cbExtBlood;
        private System.Windows.Forms.Label lblRenderer;
        private System.Windows.Forms.ComboBox cmbRenderer;
        private System.Windows.Forms.FlowLayoutPanel flwRenderer;
        private System.Windows.Forms.CheckBox cbFastCPU;
    }
}

