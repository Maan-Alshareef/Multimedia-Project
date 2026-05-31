namespace PixelLab
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnTabYCbCr = new System.Windows.Forms.Button();
            this.btnTabLAB = new System.Windows.Forms.Button();
            this.btnTabYUV = new System.Windows.Forms.Button();
            this.btnTabHSV = new System.Windows.Forms.Button();
            this.btnTabCMYK = new System.Windows.Forms.Button();
            this.btnTabRGB = new System.Windows.Forms.Button();
            this.picOriginal = new System.Windows.Forms.PictureBox();
            this.picProcessed = new System.Windows.Forms.PictureBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlMetadata = new System.Windows.Forms.Panel();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblDimensions = new System.Windows.Forms.Label();
            this.lblExtension = new System.Windows.Forms.Label();
            this.lblFileName = new System.Windows.Forms.Label();
            this.lblMetaTitle = new System.Windows.Forms.Label();
            this.picCh1 = new System.Windows.Forms.PictureBox();
            this.picCh2 = new System.Windows.Forms.PictureBox();
            this.picCh3 = new System.Windows.Forms.PictureBox();
            this.picCh4 = new System.Windows.Forms.PictureBox();
            this.trackCh1 = new System.Windows.Forms.TrackBar();
            this.trackCh2 = new System.Windows.Forms.TrackBar();
            this.trackCh3 = new System.Windows.Forms.TrackBar();
            this.trackCh4 = new System.Windows.Forms.TrackBar();
            this.chkCh1 = new System.Windows.Forms.CheckBox();
            this.chkCh2 = new System.Windows.Forms.CheckBox();
            this.chkCh3 = new System.Windows.Forms.CheckBox();
            this.chkCh4 = new System.Windows.Forms.CheckBox();
            this.lblColorPicker = new System.Windows.Forms.Label();
            this.trackQuantization = new System.Windows.Forms.TrackBar();
            this.lblQuantTitle = new System.Windows.Forms.Label();
            this.pnl3DCanvas = new System.Windows.Forms.Panel();
            this.lbl3DTitle = new System.Windows.Forms.Label();
            this.pnlTopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).BeginInit();
            this.pnlMetadata.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCh1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCh2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCh3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCh4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackQuantization)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlTopBar.Controls.Add(this.btnTabYCbCr);
            this.pnlTopBar.Controls.Add(this.btnTabLAB);
            this.pnlTopBar.Controls.Add(this.btnTabYUV);
            this.pnlTopBar.Controls.Add(this.btnTabHSV);
            this.pnlTopBar.Controls.Add(this.btnTabCMYK);
            this.pnlTopBar.Controls.Add(this.btnTabRGB);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1475, 55);
            this.pnlTopBar.TabIndex = 0;
            // 
            // btnTabYCbCr
            // 
            this.btnTabYCbCr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabYCbCr.FlatAppearance.BorderSize = 0;
            this.btnTabYCbCr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabYCbCr.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabYCbCr.ForeColor = System.Drawing.Color.White;
            this.btnTabYCbCr.Location = new System.Drawing.Point(583, 0);
            this.btnTabYCbCr.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTabYCbCr.Name = "btnTabYCbCr";
            this.btnTabYCbCr.Size = new System.Drawing.Size(117, 55);
            this.btnTabYCbCr.TabIndex = 5;
            this.btnTabYCbCr.Text = "YCbCr";
            this.btnTabYCbCr.UseVisualStyleBackColor = true;
            // 
            // btnTabLAB
            // 
            this.btnTabLAB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabLAB.FlatAppearance.BorderSize = 0;
            this.btnTabLAB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabLAB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabLAB.ForeColor = System.Drawing.Color.White;
            this.btnTabLAB.Location = new System.Drawing.Point(467, 0);
            this.btnTabLAB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTabLAB.Name = "btnTabLAB";
            this.btnTabLAB.Size = new System.Drawing.Size(117, 55);
            this.btnTabLAB.TabIndex = 4;
            this.btnTabLAB.Text = "LAB";
            this.btnTabLAB.UseVisualStyleBackColor = true;
            // 
            // btnTabYUV
            // 
            this.btnTabYUV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabYUV.FlatAppearance.BorderSize = 0;
            this.btnTabYUV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabYUV.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabYUV.ForeColor = System.Drawing.Color.White;
            this.btnTabYUV.Location = new System.Drawing.Point(350, 0);
            this.btnTabYUV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTabYUV.Name = "btnTabYUV";
            this.btnTabYUV.Size = new System.Drawing.Size(117, 55);
            this.btnTabYUV.TabIndex = 3;
            this.btnTabYUV.Text = "YUV";
            this.btnTabYUV.UseVisualStyleBackColor = true;
            // 
            // btnTabHSV
            // 
            this.btnTabHSV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabHSV.FlatAppearance.BorderSize = 0;
            this.btnTabHSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabHSV.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabHSV.ForeColor = System.Drawing.Color.White;
            this.btnTabHSV.Location = new System.Drawing.Point(233, 0);
            this.btnTabHSV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTabHSV.Name = "btnTabHSV";
            this.btnTabHSV.Size = new System.Drawing.Size(117, 55);
            this.btnTabHSV.TabIndex = 2;
            this.btnTabHSV.Text = "HSV";
            this.btnTabHSV.UseVisualStyleBackColor = true;
            // 
            // btnTabCMYK
            // 
            this.btnTabCMYK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabCMYK.FlatAppearance.BorderSize = 0;
            this.btnTabCMYK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabCMYK.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabCMYK.ForeColor = System.Drawing.Color.White;
            this.btnTabCMYK.Location = new System.Drawing.Point(117, 0);
            this.btnTabCMYK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTabCMYK.Name = "btnTabCMYK";
            this.btnTabCMYK.Size = new System.Drawing.Size(117, 55);
            this.btnTabCMYK.TabIndex = 1;
            this.btnTabCMYK.Text = "CMYK";
            this.btnTabCMYK.UseVisualStyleBackColor = true;
            // 
            // btnTabRGB
            // 
            this.btnTabRGB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnTabRGB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabRGB.FlatAppearance.BorderSize = 0;
            this.btnTabRGB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabRGB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabRGB.ForeColor = System.Drawing.Color.White;
            this.btnTabRGB.Location = new System.Drawing.Point(0, 0);
            this.btnTabRGB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTabRGB.Name = "btnTabRGB";
            this.btnTabRGB.Size = new System.Drawing.Size(117, 55);
            this.btnTabRGB.TabIndex = 0;
            this.btnTabRGB.Text = "RGB";
            this.btnTabRGB.UseVisualStyleBackColor = false;
            // 
            // picOriginal
            // 
            this.picOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOriginal.Location = new System.Drawing.Point(14, 129);
            this.picOriginal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picOriginal.Name = "picOriginal";
            this.picOriginal.Size = new System.Drawing.Size(303, 246);
            this.picOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOriginal.TabIndex = 1;
            this.picOriginal.TabStop = false;
            this.picOriginal.Click += new System.EventHandler(this.picOriginal_Click);
            // 
            // picProcessed
            // 
            this.picProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProcessed.Location = new System.Drawing.Point(332, 129);
            this.picProcessed.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picProcessed.Name = "picProcessed";
            this.picProcessed.Size = new System.Drawing.Size(303, 246);
            this.picProcessed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProcessed.TabIndex = 2;
            this.picProcessed.TabStop = false;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(14, 74);
            this.btnLoad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(117, 39);
            this.btnLoad.TabIndex = 3;
            this.btnLoad.Text = "Load Image";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(138, 74);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(117, 39);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(261, 74);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(117, 39);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save Image";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlMetadata
            // 
            this.pnlMetadata.BackColor = System.Drawing.Color.White;
            this.pnlMetadata.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMetadata.Controls.Add(this.lblSize);
            this.pnlMetadata.Controls.Add(this.lblDimensions);
            this.pnlMetadata.Controls.Add(this.lblExtension);
            this.pnlMetadata.Controls.Add(this.lblFileName);
            this.pnlMetadata.Controls.Add(this.lblMetaTitle);
            this.pnlMetadata.Location = new System.Drawing.Point(648, 129);
            this.pnlMetadata.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMetadata.Name = "pnlMetadata";
            this.pnlMetadata.Size = new System.Drawing.Size(280, 160);
            this.pnlMetadata.TabIndex = 6;
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(12, 123);
            this.lblSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(36, 17);
            this.lblSize.TabIndex = 4;
            this.lblSize.Text = "Size:";
            // 
            // lblDimensions
            // 
            this.lblDimensions.AutoSize = true;
            this.lblDimensions.Location = new System.Drawing.Point(12, 92);
            this.lblDimensions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDimensions.Name = "lblDimensions";
            this.lblDimensions.Size = new System.Drawing.Size(82, 17);
            this.lblDimensions.TabIndex = 3;
            this.lblDimensions.Text = "Dimensions:";
            // 
            // lblExtension
            // 
            this.lblExtension.AutoSize = true;
            this.lblExtension.Location = new System.Drawing.Point(12, 62);
            this.lblExtension.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExtension.Name = "lblExtension";
            this.lblExtension.Size = new System.Drawing.Size(57, 17);
            this.lblExtension.TabIndex = 2;
            this.lblExtension.Text = "Format:";
            // 
            // lblFileName
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(12, 31);
            this.lblFileName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(48, 17);
            this.lblFileName.TabIndex = 1;
            this.lblFileName.Text = "Name:";
            // 
            // lblMetaTitle
            // 
            this.lblMetaTitle.AutoSize = true;
            this.lblMetaTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetaTitle.Location = new System.Drawing.Point(4, 4);
            this.lblMetaTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMetaTitle.Name = "lblMetaTitle";
            this.lblMetaTitle.Size = new System.Drawing.Size(128, 17);
            this.lblMetaTitle.TabIndex = 0;
            this.lblMetaTitle.Text = "Image Metadata:";
            // 
            // picCh1
            // 
            this.picCh1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCh1.Location = new System.Drawing.Point(14, 406);
            this.picCh1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picCh1.Name = "picCh1";
            this.picCh1.Size = new System.Drawing.Size(146, 123);
            this.picCh1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCh1.TabIndex = 7;
            this.picCh1.TabStop = false;
            // 
            // picCh2
            // 
            this.picCh2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCh2.Location = new System.Drawing.Point(175, 406);
            this.picCh2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picCh2.Name = "picCh2";
            this.picCh2.Size = new System.Drawing.Size(146, 123);
            this.picCh2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCh2.TabIndex = 8;
            this.picCh2.TabStop = false;
            // 
            // picCh3
            // 
            this.picCh3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCh3.Location = new System.Drawing.Point(336, 406);
            this.picCh3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picCh3.Name = "picCh3";
            this.picCh3.Size = new System.Drawing.Size(146, 123);
            this.picCh3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCh3.TabIndex = 9;
            this.picCh3.TabStop = false;
            // 
            // picCh4
            // 
            this.picCh4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCh4.Location = new System.Drawing.Point(496, 406);
            this.picCh4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picCh4.Name = "picCh4";
            this.picCh4.Size = new System.Drawing.Size(146, 123);
            this.picCh4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCh4.TabIndex = 10;
            this.picCh4.TabStop = false;
            // 
            // trackCh1
            // 
            this.trackCh1.Location = new System.Drawing.Point(14, 578);
            this.trackCh1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trackCh1.Maximum = 100;
            this.trackCh1.Minimum = -100;
            this.trackCh1.Name = "trackCh1";
            this.trackCh1.Size = new System.Drawing.Size(146, 56);
            this.trackCh1.TabIndex = 11;
            // 
            // trackCh2
            // 
            this.trackCh2.Location = new System.Drawing.Point(175, 578);
            this.trackCh2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trackCh2.Maximum = 100;
            this.trackCh2.Minimum = -100;
            this.trackCh2.Name = "trackCh2";
            this.trackCh2.Size = new System.Drawing.Size(146, 56);
            this.trackCh2.TabIndex = 12;
            // 
            // trackCh3
            // 
            this.trackCh3.Location = new System.Drawing.Point(336, 578);
            this.trackCh3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trackCh3.Maximum = 100;
            this.trackCh3.Minimum = -100;
            this.trackCh3.Name = "trackCh3";
            this.trackCh3.Size = new System.Drawing.Size(146, 56);
            this.trackCh3.TabIndex = 13;
            // 
            // trackCh4
            // 
            this.trackCh4.Location = new System.Drawing.Point(496, 578);
            this.trackCh4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trackCh4.Maximum = 100;
            this.trackCh4.Minimum = -100;
            this.trackCh4.Name = "trackCh4";
            this.trackCh4.Size = new System.Drawing.Size(146, 56);
            this.trackCh4.TabIndex = 14;
            this.trackCh4.Scroll += new System.EventHandler(this.trackCh4_Scroll);
            // 
            // chkCh1
            // 
            this.chkCh1.AutoSize = true;
            this.chkCh1.Checked = true;
            this.chkCh1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCh1.Location = new System.Drawing.Point(14, 548);
            this.chkCh1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkCh1.Name = "chkCh1";
            this.chkCh1.Size = new System.Drawing.Size(92, 21);
            this.chkCh1.TabIndex = 15;
            this.chkCh1.Text = "Channel R";
            this.chkCh1.UseVisualStyleBackColor = true;
            // 
            // chkCh2
            // 
            this.chkCh2.AutoSize = true;
            this.chkCh2.Checked = true;
            this.chkCh2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCh2.Location = new System.Drawing.Point(175, 548);
            this.chkCh2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkCh2.Name = "chkCh2";
            this.chkCh2.Size = new System.Drawing.Size(92, 21);
            this.chkCh2.TabIndex = 16;
            this.chkCh2.Text = "Channel G";
            this.chkCh2.UseVisualStyleBackColor = true;
            // 
            // chkCh3
            // 
            this.chkCh3.AutoSize = true;
            this.chkCh3.Checked = true;
            this.chkCh3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCh3.Location = new System.Drawing.Point(336, 548);
            this.chkCh3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkCh3.Name = "chkCh3";
            this.chkCh3.Size = new System.Drawing.Size(91, 21);
            this.chkCh3.TabIndex = 17;
            this.chkCh3.Text = "Channel B";
            this.chkCh3.UseVisualStyleBackColor = true;
            // 
            // chkCh4
            // 
            this.chkCh4.AutoSize = true;
            this.chkCh4.Checked = true;
            this.chkCh4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCh4.Location = new System.Drawing.Point(496, 548);
            this.chkCh4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkCh4.Name = "chkCh4";
            this.chkCh4.Size = new System.Drawing.Size(91, 21);
            this.chkCh4.TabIndex = 18;
            this.chkCh4.Text = "Channel K";
            this.chkCh4.UseVisualStyleBackColor = true;
            // 
            // lblColorPicker
            // 
            this.lblColorPicker.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.lblColorPicker.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblColorPicker.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblColorPicker.Location = new System.Drawing.Point(648, 302);
            this.lblColorPicker.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblColorPicker.Name = "lblColorPicker";
            this.lblColorPicker.Size = new System.Drawing.Size(280, 228);
            this.lblColorPicker.TabIndex = 19;
            this.lblColorPicker.Text = "Click on any processed pixel or 3D node to sync color spaces...";
            this.lblColorPicker.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // trackQuantization
            // 
            this.trackQuantization.Location = new System.Drawing.Point(14, 677);
            this.trackQuantization.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trackQuantization.Maximum = 64;
            this.trackQuantization.Minimum = 2;
            this.trackQuantization.Name = "trackQuantization";
            this.trackQuantization.Size = new System.Drawing.Size(628, 56);
            this.trackQuantization.TabIndex = 20;
            this.trackQuantization.Value = 64;
            // 
            // lblQuantTitle
            // 
            this.lblQuantTitle.AutoSize = true;
            this.lblQuantTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantTitle.Location = new System.Drawing.Point(14, 646);
            this.lblQuantTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuantTitle.Name = "lblQuantTitle";
            this.lblQuantTitle.Size = new System.Drawing.Size(191, 20);
            this.lblQuantTitle.TabIndex = 21;
            this.lblQuantTitle.Text = "Color Quantization: Levels";
            // 
            // pnl3DCanvas
            // 
            this.pnl3DCanvas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.pnl3DCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl3DCanvas.Location = new System.Drawing.Point(945, 129);
            this.pnl3DCanvas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl3DCanvas.Name = "pnl3DCanvas";
            this.pnl3DCanvas.Size = new System.Drawing.Size(515, 590);
            this.pnl3DCanvas.TabIndex = 23;
            // 
            // lbl3DTitle
            // 
            this.lbl3DTitle.AutoSize = true;
            this.lbl3DTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl3DTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lbl3DTitle.Location = new System.Drawing.Point(945, 92);
            this.lbl3DTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl3DTitle.Name = "lbl3DTitle";
            this.lbl3DTitle.Size = new System.Drawing.Size(290, 23);
            this.lbl3DTitle.TabIndex = 24;
            this.lbl3DTitle.Text = "Interactive 3D Color Vector Matrix:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1475, 752);
            this.Controls.Add(this.lbl3DTitle);
            this.Controls.Add(this.pnl3DCanvas);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.lblQuantTitle);
            this.Controls.Add(this.trackQuantization);
            this.Controls.Add(this.lblColorPicker);
            this.Controls.Add(this.chkCh4);
            this.Controls.Add(this.chkCh3);
            this.Controls.Add(this.chkCh2);
            this.Controls.Add(this.chkCh1);
            this.Controls.Add(this.trackCh4);
            this.Controls.Add(this.trackCh3);
            this.Controls.Add(this.trackCh2);
            this.Controls.Add(this.trackCh1);
            this.Controls.Add(this.picCh4);
            this.Controls.Add(this.picCh3);
            this.Controls.Add(this.picCh2);
            this.Controls.Add(this.picCh1);
            this.Controls.Add(this.pnlMetadata);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.picProcessed);
            this.Controls.Add(this.picOriginal);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "PixelLab - Integrated Multimedia Color Engine Environment";
            this.pnlTopBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).EndInit();
            this.pnlMetadata.ResumeLayout(false);
            this.pnlMetadata.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCh1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCh2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCh3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCh4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackCh4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackQuantization)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Button btnTabRGB;
        private System.Windows.Forms.Button btnTabCMYK;
        private System.Windows.Forms.Button btnTabHSV;
        private System.Windows.Forms.Button btnTabYUV;
        private System.Windows.Forms.Button btnTabLAB;
        private System.Windows.Forms.Button btnTabYCbCr;
        private System.Windows.Forms.PictureBox picOriginal;
        private System.Windows.Forms.PictureBox picProcessed;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlMetadata;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblDimensions;
        private System.Windows.Forms.Label lblExtension;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.Label lblMetaTitle;
        private System.Windows.Forms.PictureBox picCh1;
        private System.Windows.Forms.PictureBox picCh2;
        private System.Windows.Forms.PictureBox picCh3;
        private System.Windows.Forms.PictureBox picCh4;
        private System.Windows.Forms.TrackBar trackCh1;
        private System.Windows.Forms.TrackBar trackCh2;
        private System.Windows.Forms.TrackBar trackCh3;
        private System.Windows.Forms.TrackBar trackCh4;
        private System.Windows.Forms.CheckBox chkCh1;
        private System.Windows.Forms.CheckBox chkCh2;
        private System.Windows.Forms.CheckBox chkCh3;
        private System.Windows.Forms.CheckBox chkCh4;
        private System.Windows.Forms.Label lblColorPicker;
        private System.Windows.Forms.TrackBar trackQuantization;
        private System.Windows.Forms.Label lblQuantTitle;
        private System.Windows.Forms.Panel pnl3DCanvas;
        private System.Windows.Forms.Label lbl3DTitle;
    }
}