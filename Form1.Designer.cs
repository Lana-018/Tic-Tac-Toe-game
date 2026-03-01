namespace Test
{
    partial class Form1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtMainText = new System.Windows.Forms.TextBox();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.btnChangeTextColor = new System.Windows.Forms.Button();
            this.btnChangePageColor = new System.Windows.Forms.Button();
            this.btnItalicText = new System.Windows.Forms.Button();
            this.btnUnderlined = new System.Windows.Forms.Button();
            this.btnBold = new System.Windows.Forms.Button();
            this.btnAlignLeft = new System.Windows.Forms.Button();
            this.btnAlignRight = new System.Windows.Forms.Button();
            this.btnRTL = new System.Windows.Forms.Button();
            this.btnCenter = new System.Windows.Forms.Button();
            this.btnLTR = new System.Windows.Forms.Button();
            this.numericUpDown_ForeSize = new System.Windows.Forms.NumericUpDown();
            this.btnFontSettings = new System.Windows.Forms.Button();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.btnSave = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.btnOpen = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnFolderBrowzing = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_ForeSize)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtMainText);
            this.groupBox1.Location = new System.Drawing.Point(151, 85);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(487, 353);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtMainText
            // 
            this.txtMainText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMainText.Location = new System.Drawing.Point(3, 16);
            this.txtMainText.Multiline = true;
            this.txtMainText.Name = "txtMainText";
            this.txtMainText.Size = new System.Drawing.Size(481, 334);
            this.txtMainText.TabIndex = 0;
            // 
            // btnChangeTextColor
            // 
            this.btnChangeTextColor.BackgroundImage = global::Test.Properties.Resources.textColor;
            this.btnChangeTextColor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnChangeTextColor.Location = new System.Drawing.Point(107, 101);
            this.btnChangeTextColor.Name = "btnChangeTextColor";
            this.btnChangeTextColor.Size = new System.Drawing.Size(41, 27);
            this.btnChangeTextColor.TabIndex = 10;
            this.btnChangeTextColor.UseVisualStyleBackColor = true;
            this.btnChangeTextColor.Click += new System.EventHandler(this.btnChangeTextColor_Click);
            // 
            // btnChangePageColor
            // 
            this.btnChangePageColor.BackgroundImage = global::Test.Properties.Resources.color;
            this.btnChangePageColor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnChangePageColor.Location = new System.Drawing.Point(107, 134);
            this.btnChangePageColor.Name = "btnChangePageColor";
            this.btnChangePageColor.Size = new System.Drawing.Size(41, 27);
            this.btnChangePageColor.TabIndex = 9;
            this.btnChangePageColor.UseVisualStyleBackColor = true;
            this.btnChangePageColor.Click += new System.EventHandler(this.btnChangePageColor_Click);
            // 
            // btnItalicText
            // 
            this.btnItalicText.BackgroundImage = global::Test.Properties.Resources.italic__1_;
            this.btnItalicText.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnItalicText.Location = new System.Drawing.Point(345, 61);
            this.btnItalicText.Name = "btnItalicText";
            this.btnItalicText.Size = new System.Drawing.Size(32, 28);
            this.btnItalicText.TabIndex = 8;
            this.btnItalicText.UseVisualStyleBackColor = true;
            this.btnItalicText.Click += new System.EventHandler(this.btnItalicText_Click);
            // 
            // btnUnderlined
            // 
            this.btnUnderlined.BackgroundImage = global::Test.Properties.Resources.underline__1_;
            this.btnUnderlined.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnUnderlined.Location = new System.Drawing.Point(307, 61);
            this.btnUnderlined.Name = "btnUnderlined";
            this.btnUnderlined.Size = new System.Drawing.Size(32, 28);
            this.btnUnderlined.TabIndex = 7;
            this.btnUnderlined.UseVisualStyleBackColor = true;
            this.btnUnderlined.Click += new System.EventHandler(this.btnUnderlined_Click);
            // 
            // btnBold
            // 
            this.btnBold.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnBold.BackgroundImage = global::Test.Properties.Resources.bold__1_;
            this.btnBold.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnBold.Location = new System.Drawing.Point(269, 61);
            this.btnBold.Name = "btnBold";
            this.btnBold.Size = new System.Drawing.Size(32, 28);
            this.btnBold.TabIndex = 6;
            this.btnBold.UseVisualStyleBackColor = false;
            this.btnBold.Click += new System.EventHandler(this.btnBold_Click);
            // 
            // btnAlignLeft
            // 
            this.btnAlignLeft.BackgroundImage = global::Test.Properties.Resources.leftAlignment1;
            this.btnAlignLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAlignLeft.Location = new System.Drawing.Point(527, 61);
            this.btnAlignLeft.Name = "btnAlignLeft";
            this.btnAlignLeft.Size = new System.Drawing.Size(32, 28);
            this.btnAlignLeft.TabIndex = 5;
            this.btnAlignLeft.UseVisualStyleBackColor = true;
            this.btnAlignLeft.Click += new System.EventHandler(this.btnAlignLeft_Click);
            // 
            // btnAlignRight
            // 
            this.btnAlignRight.BackgroundImage = global::Test.Properties.Resources.rightAlignment__1_;
            this.btnAlignRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAlignRight.Location = new System.Drawing.Point(603, 62);
            this.btnAlignRight.Name = "btnAlignRight";
            this.btnAlignRight.Size = new System.Drawing.Size(32, 28);
            this.btnAlignRight.TabIndex = 4;
            this.btnAlignRight.UseVisualStyleBackColor = true;
            this.btnAlignRight.Click += new System.EventHandler(this.btnAlignRight_Click);
            // 
            // btnRTL
            // 
            this.btnRTL.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRTL.BackgroundImage = global::Test.Properties.Resources.rtl__1_;
            this.btnRTL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnRTL.Location = new System.Drawing.Point(213, 61);
            this.btnRTL.Name = "btnRTL";
            this.btnRTL.Size = new System.Drawing.Size(50, 29);
            this.btnRTL.TabIndex = 3;
            this.btnRTL.UseVisualStyleBackColor = false;
            this.btnRTL.Click += new System.EventHandler(this.btnRTL_Click);
            // 
            // btnCenter
            // 
            this.btnCenter.BackgroundImage = global::Test.Properties.Resources.centerAlignment1;
            this.btnCenter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnCenter.Location = new System.Drawing.Point(565, 62);
            this.btnCenter.Name = "btnCenter";
            this.btnCenter.Size = new System.Drawing.Size(32, 28);
            this.btnCenter.TabIndex = 2;
            this.btnCenter.UseVisualStyleBackColor = true;
            this.btnCenter.Click += new System.EventHandler(this.btnCenter_Click);
            // 
            // btnLTR
            // 
            this.btnLTR.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLTR.BackgroundImage = global::Test.Properties.Resources.ltr__1_;
            this.btnLTR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnLTR.Location = new System.Drawing.Point(157, 61);
            this.btnLTR.Name = "btnLTR";
            this.btnLTR.Size = new System.Drawing.Size(50, 29);
            this.btnLTR.TabIndex = 1;
            this.btnLTR.UseVisualStyleBackColor = false;
            this.btnLTR.Click += new System.EventHandler(this.btnLTR_Click);
            // 
            // numericUpDown_ForeSize
            // 
            this.numericUpDown_ForeSize.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDown_ForeSize.Location = new System.Drawing.Point(89, 167);
            this.numericUpDown_ForeSize.Minimum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numericUpDown_ForeSize.Name = "numericUpDown_ForeSize";
            this.numericUpDown_ForeSize.Size = new System.Drawing.Size(59, 20);
            this.numericUpDown_ForeSize.TabIndex = 11;
            this.numericUpDown_ForeSize.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numericUpDown_ForeSize.ValueChanged += new System.EventHandler(this.numericUpDown_ForeSize_ValueChanged);
            // 
            // btnFontSettings
            // 
            this.btnFontSettings.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnFontSettings.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFontSettings.Location = new System.Drawing.Point(34, 203);
            this.btnFontSettings.Name = "btnFontSettings";
            this.btnFontSettings.Size = new System.Drawing.Size(114, 24);
            this.btnFontSettings.TabIndex = 12;
            this.btnFontSettings.Text = "Font settings";
            this.btnFontSettings.UseVisualStyleBackColor = false;
            this.btnFontSettings.Click += new System.EventHandler(this.btnFontSettings_Click);
            // 
            // fontDialog1
            // 
            this.fontDialog1.ShowApply = true;
            this.fontDialog1.ShowColor = true;
            this.fontDialog1.Apply += new System.EventHandler(this.fontDialog1_Apply);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnSave.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(161, 21);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(102, 30);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnOpen.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpen.Location = new System.Drawing.Point(276, 21);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(101, 30);
            this.btnOpen.TabIndex = 14;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = false;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnFolderBrowzing
            // 
            this.btnFolderBrowzing.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnFolderBrowzing.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFolderBrowzing.Location = new System.Drawing.Point(654, 101);
            this.btnFolderBrowzing.Name = "btnFolderBrowzing";
            this.btnFolderBrowzing.Size = new System.Drawing.Size(120, 60);
            this.btnFolderBrowzing.TabIndex = 15;
            this.btnFolderBrowzing.Text = "Folder browzing";
            this.btnFolderBrowzing.UseVisualStyleBackColor = false;
            this.btnFolderBrowzing.Click += new System.EventHandler(this.btnFolderBrowzing_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnFolderBrowzing);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnFontSettings);
            this.Controls.Add(this.numericUpDown_ForeSize);
            this.Controls.Add(this.btnChangeTextColor);
            this.Controls.Add(this.btnChangePageColor);
            this.Controls.Add(this.btnItalicText);
            this.Controls.Add(this.btnUnderlined);
            this.Controls.Add(this.btnBold);
            this.Controls.Add(this.btnAlignLeft);
            this.Controls.Add(this.btnAlignRight);
            this.Controls.Add(this.btnRTL);
            this.Controls.Add(this.btnCenter);
            this.Controls.Add(this.btnLTR);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Very Simple Word";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_ForeSize)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtMainText;
        private System.Windows.Forms.Button btnLTR;
        private System.Windows.Forms.Button btnCenter;
        private System.Windows.Forms.Button btnRTL;
        private System.Windows.Forms.Button btnAlignRight;
        private System.Windows.Forms.Button btnAlignLeft;
        private System.Windows.Forms.Button btnBold;
        private System.Windows.Forms.Button btnUnderlined;
        private System.Windows.Forms.Button btnItalicText;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button btnChangePageColor;
        private System.Windows.Forms.Button btnChangeTextColor;
        private System.Windows.Forms.NumericUpDown numericUpDown_ForeSize;
        private System.Windows.Forms.Button btnFontSettings;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnFolderBrowzing;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}

