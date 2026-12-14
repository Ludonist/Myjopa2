namespace CS2MapCompiler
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
        /// <param name="disposing">true if managed resources should be disposed; otherwise false.</param>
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
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.chkStaged = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cs2status = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.wststatus = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.outputdir = new System.Windows.Forms.Label();
            this.buildworld = new System.Windows.Forms.CheckBox();
            this.settlephys = new System.Windows.Forms.CheckBox();
            this.buildPhys = new System.Windows.Forms.CheckBox();
            this.buildVis = new System.Windows.Forms.CheckBox();
            this.buildNav = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.threadsUpDown = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbLightGPU = new System.Windows.Forms.RadioButton();
            this.rbLightCPULegacy = new System.Windows.Forms.RadioButton();
            this.rbLightNone = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lightmapres = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lightmapquality = new System.Windows.Forms.ComboBox();
            this.compression = new System.Windows.Forms.CheckBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.threadsUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "Compile";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Enabled = false;
            this.button2.Location = new System.Drawing.Point(108, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 28);
            this.button2.TabIndex = 2;
            this.button2.Text = "Cancel";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(204, 12);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(95, 28);
            this.button7.TabIndex = 3;
            this.button7.Text = "Export .bat";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // chkStaged
            // 
            this.chkStaged.AutoSize = true;
            this.chkStaged.Checked = true;
            this.chkStaged.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkStaged.Location = new System.Drawing.Point(312, 18);
            this.chkStaged.Name = "chkStaged";
            this.chkStaged.Size = new System.Drawing.Size(328, 17);
            this.chkStaged.TabIndex = 4;
            this.chkStaged.Text = "Staged compile (geometry first, lighting separately)";
            this.chkStaged.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "CS2:";
            // 
            // cs2status
            // 
            this.cs2status.AutoSize = true;
            this.cs2status.ForeColor = System.Drawing.Color.DarkRed;
            this.cs2status.Location = new System.Drawing.Point(46, 53);
            this.cs2status.Name = "cs2status";
            this.cs2status.Size = new System.Drawing.Size(57, 13);
            this.cs2status.TabIndex = 6;
            this.cs2status.Text = "Not Found";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(130, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Workshop Tools:";
            // 
            // wststatus
            // 
            this.wststatus.AutoSize = true;
            this.wststatus.ForeColor = System.Drawing.Color.DarkRed;
            this.wststatus.Location = new System.Drawing.Point(219, 53);
            this.wststatus.Name = "wststatus";
            this.wststatus.Size = new System.Drawing.Size(57, 13);
            this.wststatus.TabIndex = 8;
            this.wststatus.Text = "Not Found";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(560, 48);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(90, 28);
            this.button3.TabIndex = 9;
            this.button3.Text = "Custom Path";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(12, 84);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(110, 28);
            this.button4.TabIndex = 10;
            this.button4.Text = "Open .vmap";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Enabled = false;
            this.button5.Location = new System.Drawing.Point(128, 84);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(110, 28);
            this.button5.TabIndex = 11;
            this.button5.Text = "Change Output";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(250, 89);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Output:";
            // 
            // outputdir
            // 
            this.outputdir.AutoSize = true;
            this.outputdir.Location = new System.Drawing.Point(295, 89);
            this.outputdir.MaximumSize = new System.Drawing.Size(360, 0);
            this.outputdir.Name = "outputdir";
            this.outputdir.Size = new System.Drawing.Size(27, 13);
            this.outputdir.TabIndex = 13;
            this.outputdir.Text = "N/A";
            // 
            // buildworld
            // 
            this.buildworld.AutoSize = true;
            this.buildworld.Checked = true;
            this.buildworld.CheckState = System.Windows.Forms.CheckState.Checked;
            this.buildworld.Location = new System.Drawing.Point(12, 122);
            this.buildworld.Name = "buildworld";
            this.buildworld.Size = new System.Drawing.Size(80, 17);
            this.buildworld.TabIndex = 14;
            this.buildworld.Text = "Build World";
            this.buildworld.UseVisualStyleBackColor = true;
            // 
            // settlephys
            // 
            this.settlephys.AutoSize = true;
            this.settlephys.Checked = true;
            this.settlephys.CheckState = System.Windows.Forms.CheckState.Checked;
            this.settlephys.Location = new System.Drawing.Point(12, 146);
            this.settlephys.Name = "settlephys";
            this.settlephys.Size = new System.Drawing.Size(147, 17);
            this.settlephys.TabIndex = 15;
            this.settlephys.Text = "Pre-Settle physics objects";
            this.settlephys.UseVisualStyleBackColor = true;
            // 
            // buildPhys
            // 
            this.buildPhys.AutoSize = true;
            this.buildPhys.Checked = true;
            this.buildPhys.CheckState = System.Windows.Forms.CheckState.Checked;
            this.buildPhys.Location = new System.Drawing.Point(12, 170);
            this.buildPhys.Name = "buildPhys";
            this.buildPhys.Size = new System.Drawing.Size(88, 17);
            this.buildPhys.TabIndex = 16;
            this.buildPhys.Text = "Build Physics";
            this.buildPhys.UseVisualStyleBackColor = true;
            // 
            // buildVis
            // 
            this.buildVis.AutoSize = true;
            this.buildVis.Checked = true;
            this.buildVis.CheckState = System.Windows.Forms.CheckState.Checked;
            this.buildVis.Location = new System.Drawing.Point(12, 194);
            this.buildVis.Name = "buildVis";
            this.buildVis.Size = new System.Drawing.Size(66, 17);
            this.buildVis.TabIndex = 17;
            this.buildVis.Text = "Build Vis";
            this.buildVis.UseVisualStyleBackColor = true;
            // 
            // buildNav
            // 
            this.buildNav.AutoSize = true;
            this.buildNav.Checked = true;
            this.buildNav.CheckState = System.Windows.Forms.CheckState.Checked;
            this.buildNav.Location = new System.Drawing.Point(12, 218);
            this.buildNav.Name = "buildNav";
            this.buildNav.Size = new System.Drawing.Size(72, 17);
            this.buildNav.TabIndex = 18;
            this.buildNav.Text = "Build Nav";
            this.buildNav.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 255);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Threads:";
            // 
            // threadsUpDown
            // 
            this.threadsUpDown.Location = new System.Drawing.Point(68, 251);
            this.threadsUpDown.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this.threadsUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.threadsUpDown.Name = "threadsUpDown";
            this.threadsUpDown.Size = new System.Drawing.Size(60, 20);
            this.threadsUpDown.TabIndex = 20;
            this.threadsUpDown.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbLightGPU);
            this.groupBox1.Controls.Add(this.rbLightCPULegacy);
            this.groupBox1.Controls.Add(this.rbLightNone);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(240, 120);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(410, 120);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Lighting";
            // 
            // rbLightGPU
            // 
            this.rbLightGPU.AutoSize = true;
            this.rbLightGPU.Checked = true;
            this.rbLightGPU.Location = new System.Drawing.Point(15, 22);
            this.rbLightGPU.Name = "rbLightGPU";
            this.rbLightGPU.Size = new System.Drawing.Size(277, 17);
            this.rbLightGPU.TabIndex = 0;
            this.rbLightGPU.TabStop = true;
            this.rbLightGPU.Text = "GPU bake (default, needs RTX 20xx+ / RX 6xxx+)";
            this.rbLightGPU.UseVisualStyleBackColor = true;
            this.rbLightGPU.CheckedChanged += new System.EventHandler(this.radioLighting_CheckedChanged);
            // 
            // rbLightCPULegacy
            // 
            this.rbLightCPULegacy.AutoSize = true;
            this.rbLightCPULegacy.Location = new System.Drawing.Point(15, 45);
            this.rbLightCPULegacy.Name = "rbLightCPULegacy";
            this.rbLightCPULegacy.Size = new System.Drawing.Size(355, 17);
            this.rbLightCPULegacy.TabIndex = 1;
            this.rbLightCPULegacy.Text = "CPU legacy (-lightmapcpu, removed by Valve in early 2025)";
            this.rbLightCPULegacy.UseVisualStyleBackColor = true;
            this.rbLightCPULegacy.CheckedChanged += new System.EventHandler(this.radioLighting_CheckedChanged);
            // 
            // rbLightNone
            // 
            this.rbLightNone.AutoSize = true;
            this.rbLightNone.Location = new System.Drawing.Point(15, 68);
            this.rbLightNone.Name = "rbLightNone";
            this.rbLightNone.Size = new System.Drawing.Size(290, 17);
            this.rbLightNone.TabIndex = 2;
            this.rbLightNone.Text = "No baked lightmaps (-nolightmaps, quick playtests)";
            this.rbLightNone.UseVisualStyleBackColor = true;
            this.rbLightNone.CheckedChanged += new System.EventHandler(this.radioLighting_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(15, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(281, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "World / physics / vis / nav always run on the CPU for everyone.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(240, 255);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 22;
            this.label3.Text = "Resolution:";
            // 
            // lightmapres
            // 
            this.lightmapres.FormattingEnabled = true;
            this.lightmapres.Items.AddRange(new object[] {
            "8192",
            "4096",
            "2048",
            "1024",
            "512"});
            this.lightmapres.Location = new System.Drawing.Point(310, 251);
            this.lightmapres.Name = "lightmapres";
            this.lightmapres.Size = new System.Drawing.Size(70, 21);
            this.lightmapres.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(395, 255);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 24;
            this.label4.Text = "Quality:";
            // 
            // lightmapquality
            // 
            this.lightmapquality.FormattingEnabled = true;
            this.lightmapquality.Items.AddRange(new object[] {
            "Fast",
            "Standard",
            "Final"});
            this.lightmapquality.Location = new System.Drawing.Point(445, 251);
            this.lightmapquality.Name = "lightmapquality";
            this.lightmapquality.Size = new System.Drawing.Size(85, 21);
            this.lightmapquality.TabIndex = 25;
            // 
            // compression
            // 
            this.compression.AutoSize = true;
            this.compression.Checked = true;
            this.compression.CheckState = System.Windows.Forms.CheckState.Checked;
            this.compression.Location = new System.Drawing.Point(545, 255);
            this.compression.Name = "compression";
            this.compression.Size = new System.Drawing.Size(86, 17);
            this.compression.TabIndex = 26;
            this.compression.Text = "Compression";
            this.compression.UseVisualStyleBackColor = true;
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 8.25F);
            this.txtLog.Location = new System.Drawing.Point(12, 290);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(638, 310);
            this.txtLog.TabIndex = 27;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 612);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.compression);
            this.Controls.Add(this.lightmapquality);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lightmapres);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.threadsUpDown);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.buildNav);
            this.Controls.Add(this.buildVis);
            this.Controls.Add(this.buildPhys);
            this.Controls.Add(this.settlephys);
            this.Controls.Add(this.buildworld);
            this.Controls.Add(this.outputdir);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.wststatus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cs2status);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkStaged);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "CS2 Map Compiler (improved fork)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.threadsUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label cs2status;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label wststatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label outputdir;
        private System.Windows.Forms.CheckBox buildworld;
        private System.Windows.Forms.CheckBox settlephys;
        private System.Windows.Forms.CheckBox buildPhys;
        private System.Windows.Forms.CheckBox buildVis;
        private System.Windows.Forms.CheckBox buildNav;
        private System.Windows.Forms.CheckBox compression;
        private System.Windows.Forms.CheckBox chkStaged;
        private System.Windows.Forms.ComboBox lightmapres;
        private System.Windows.Forms.ComboBox lightmapquality;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbLightGPU;
        private System.Windows.Forms.RadioButton rbLightCPULegacy;
        private System.Windows.Forms.RadioButton rbLightNone;
        private System.Windows.Forms.NumericUpDown threadsUpDown;
        private System.Windows.Forms.TextBox txtLog;
    }
}
