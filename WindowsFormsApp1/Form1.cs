using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace PixelLab
{
    public partial class Form1 : Form
    {
        private Bitmap _originalBmp;
        private Bitmap _processedBmp;
        private string _currentFilePath;
        private string _activeColorSpace = "RGB";
        private bool _isUpdating = false;

        private double _angleX = 45.0 * Math.PI / 180.0;
        private double _angleY = -45.0 * Math.PI / 180.0;
        private Point _mouseLastPos;
        private bool _isMouseDown = false;
        private int _quantizationLevels = 64;

        private struct Point3D
        {
            public double X, Y, Z;
            public Color NodeColor;
            public Point3D(double x, double y, double z, Color c)
            {
                X = x; Y = y; Z = z; NodeColor = c;
            }
        }
        private Point3D[] _cubeNodes;

        public Form1()
        {
            InitializeComponent();

            this.AllowDrop = true;
            this.DragEnter += Form1_DragEnter;
            this.DragDrop += Form1_DragDrop;

            picOriginal.AllowDrop = true;
            picOriginal.DragEnter += Form1_DragEnter;
            picOriginal.DragDrop += Form1_DragDrop;

            picProcessed.AllowDrop = true;
            picProcessed.DragEnter += Form1_DragEnter;
            picProcessed.DragDrop += Form1_DragDrop;

            btnTabRGB.Click += (s, e) => SwitchColorSpaceTab("RGB", btnTabRGB);
            btnTabCMYK.Click += (s, e) => SwitchColorSpaceTab("CMYK", btnTabCMYK);
            btnTabHSV.Click += (s, e) => SwitchColorSpaceTab("HSV", btnTabHSV);
            btnTabYUV.Click += (s, e) => SwitchColorSpaceTab("YUV", btnTabYUV);
            btnTabLAB.Click += (s, e) => SwitchColorSpaceTab("LAB", btnTabLAB);
            btnTabYCbCr.Click += (s, e) => SwitchColorSpaceTab("YCbCr", btnTabYCbCr);

            trackCh1.Scroll += ApplyColorProcessing;
            trackCh2.Scroll += ApplyColorProcessing;
            trackCh3.Scroll += ApplyColorProcessing;
            trackCh4.Scroll += ApplyColorProcessing;

            chkCh1.CheckedChanged += ApplyColorProcessing;
            chkCh2.CheckedChanged += ApplyColorProcessing;
            chkCh3.CheckedChanged += ApplyColorProcessing;
            chkCh4.CheckedChanged += ApplyColorProcessing;

            trackQuantization.Scroll += TrackQuantization_Scroll;
            picProcessed.MouseClick += PicProcessed_MouseClick;

            pnl3DCanvas.Paint += Pnl3DCanvas_Paint;
            pnl3DCanvas.MouseDown += Pnl3DCanvas_MouseDown;
            pnl3DCanvas.MouseMove += Pnl3DCanvas_MouseMove;
            pnl3DCanvas.MouseUp += (s, e) => _isMouseDown = false;

            GenerateDefaultCube();
            SwitchColorSpaceTab("RGB", btnTabRGB);
        }

        #region High-Performance External File Drag & Drop Engine
        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                string droppedPath = files[0];
                string ext = Path.GetExtension(droppedPath).ToLower();

                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp")
                {
                    LoadImage(droppedPath);
                }
            }
        }
        #endregion

        private void LoadImage(string filePath)
        {
            _currentFilePath = filePath;
            FileInfo fileInfo = new FileInfo(filePath);
            lblFileName.Text = $"Name: {fileInfo.Name}";
            lblExtension.Text = $"Format: {fileInfo.Extension}";

            using (Bitmap temp = new Bitmap(filePath))
            {
                _originalBmp = new Bitmap(temp);
            }
            _processedBmp = new Bitmap(_originalBmp);

            picOriginal.Image = _originalBmp;
            picProcessed.Image = _processedBmp;

            lblDimensions.Text = $"Dimensions: {_originalBmp.Width} x {_originalBmp.Height}";
            lblSize.Text = $"Size: {(fileInfo.Length / 1024.0):F2} KB";

            ResetSliders();
            UpdateChannelsDisplay();
            ExtractImageColorsTo3DNodes();
            ApplyColorProcessing(null, null);
        }

        private void SwitchColorSpaceTab(string spaceName, Button clickedButton)
        {
            _activeColorSpace = spaceName;

            btnTabRGB.BackColor = Color.FromArgb(44, 62, 80);
            btnTabCMYK.BackColor = Color.FromArgb(44, 62, 80);
            btnTabHSV.BackColor = Color.FromArgb(44, 62, 80);
            btnTabYUV.BackColor = Color.FromArgb(44, 62, 80);
            btnTabLAB.BackColor = Color.FromArgb(44, 62, 80);
            btnTabYCbCr.BackColor = Color.FromArgb(44, 62, 80);

            clickedButton.BackColor = Color.FromArgb(52, 152, 219);

            ResetSliders();
            UpdateChannelsDisplay();
            ApplyColorProcessing(null, null);
        }

        public void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadImage(ofd.FileName);
                }
            }
        }

        private void ResetSliders()
        {
            _isUpdating = true;
            trackCh1.Value = 0; trackCh2.Value = 0; trackCh3.Value = 0; trackCh4.Value = 0;
            chkCh1.Checked = true; chkCh2.Checked = true; chkCh3.Checked = true; chkCh4.Checked = true;

            if (_activeColorSpace == "CMYK")
            {
                chkCh4.Visible = true; trackCh4.Visible = true; picCh4.Visible = true;
                chkCh1.Text = "Channel C"; chkCh2.Text = "Channel M"; chkCh3.Text = "Channel Y"; chkCh4.Text = "Channel K";
            }
            else
            {
                chkCh4.Visible = false; trackCh4.Visible = false; picCh4.Visible = false;
                if (_activeColorSpace == "RGB") { chkCh1.Text = "Channel R"; chkCh2.Text = "Channel G"; chkCh3.Text = "Channel B"; }
                else if (_activeColorSpace == "HSV") { chkCh1.Text = "Channel H"; chkCh2.Text = "Channel S"; chkCh3.Text = "Channel V"; }
                else if (_activeColorSpace == "YUV") { chkCh1.Text = "Channel Y"; chkCh2.Text = "Channel U"; chkCh3.Text = "Channel V"; }
                else if (_activeColorSpace == "LAB") { chkCh1.Text = "Channel L"; chkCh2.Text = "Channel A"; chkCh3.Text = "Channel B"; }
                else if (_activeColorSpace == "YCbCr") { chkCh1.Text = "Channel Y"; chkCh2.Text = "Channel Cb"; chkCh3.Text = "Channel Cr"; }
            }
            _isUpdating = false;
        }

        private void UpdateChannelsDisplay()
        {
            if (_originalBmp == null) return;
            int w = _originalBmp.Width; int h = _originalBmp.Height;

            Bitmap ch1Bmp = new Bitmap(w, h, PixelFormat.Format8bppIndexed);
            Bitmap ch2Bmp = new Bitmap(w, h, PixelFormat.Format8bppIndexed);
            Bitmap ch3Bmp = new Bitmap(w, h, PixelFormat.Format8bppIndexed);
            Bitmap ch4Bmp = new Bitmap(w, h, PixelFormat.Format8bppIndexed);

            ColorPalette pal = ch1Bmp.Palette;
            for (int i = 0; i < 256; i++) pal.Entries[i] = Color.FromArgb(i, i, i);
            ch1Bmp.Palette = pal; ch2Bmp.Palette = pal; ch3Bmp.Palette = pal; ch4Bmp.Palette = pal;

            BitmapData srcData = _originalBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData d1 = ch1Bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
            BitmapData d2 = ch2Bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
            BitmapData d3 = ch3Bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
            BitmapData d4 = ch4Bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);

            unsafe
            {
                byte* pSrc = (byte*)srcData.Scan0;
                byte* p1 = (byte*)d1.Scan0; byte* p2 = (byte*)d2.Scan0; byte* p3 = (byte*)d3.Scan0; byte* p4 = (byte*)d4.Scan0;

                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int srcIdx = y * srcData.Stride + x * 3;
                        byte b = pSrc[srcIdx]; byte g = pSrc[srcIdx + 1]; byte r = pSrc[srcIdx + 2];

                        int o1 = y * d1.Stride + x; int o2 = y * d2.Stride + x; int o3 = y * d3.Stride + x;

                        if (_activeColorSpace == "RGB")
                        {
                            p1[o1] = r; p2[o2] = g; p3[o3] = b;
                        }
                        else if (_activeColorSpace == "CMYK")
                        {
                            double k = 1.0 - Math.Max(r / 255.0, Math.Max(g / 255.0, b / 255.0));
                            double c = (k == 1.0) ? 0 : (1.0 - (r / 255.0) - k) / (1.0 - k);
                            double m = (k == 1.0) ? 0 : (1.0 - (g / 255.0) - k) / (1.0 - k);
                            double yellow = (k == 1.0) ? 0 : (1.0 - (b / 255.0) - k) / (1.0 - k);

                            p1[o1] = (byte)(c * 255); p2[o2] = (byte)(m * 255); p3[o3] = (byte)(yellow * 255);
                            p4[y * d4.Stride + x] = (byte)(k * 255);
                        }
                        else if (_activeColorSpace == "HSV")
                        {
                            Color tempC = Color.FromArgb(r, g, b);
                            p1[o1] = (byte)(tempC.GetHue() * 255.0 / 360.0);
                            p2[o2] = (byte)(tempC.GetSaturation() * 255);
                            p3[o3] = (byte)(tempC.GetBrightness() * 255);
                        }
                        else
                        {
                            byte yVal = (byte)(0.299 * r + 0.587 * g + 0.114 * b);
                            p1[o1] = yVal; p2[o2] = (byte)(128 + (b - yVal) * 0.564); p3[o3] = (byte)(128 + (r - yVal) * 0.713);
                        }
                    }
                }
            }

            _originalBmp.UnlockBits(srcData);
            ch1Bmp.UnlockBits(d1); ch2Bmp.UnlockBits(d2); ch3Bmp.UnlockBits(d3); ch4Bmp.UnlockBits(d4);

            picCh1.Image = ch1Bmp; picCh2.Image = ch2Bmp; picCh3.Image = ch3Bmp;
            if (_activeColorSpace == "CMYK") picCh4.Image = ch4Bmp;
        }

        private void ApplyColorProcessing(object sender, EventArgs e)
        {
            if (_originalBmp == null || _isUpdating) return;

            int w = _originalBmp.Width; int h = _originalBmp.Height;
            if (_processedBmp == null) _processedBmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);

            BitmapData srcData = _originalBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = _processedBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            unsafe
            {
                byte* pSrc = (byte*)srcData.Scan0;
                byte* pDst = (byte*)dstData.Scan0;

                int v1 = trackCh1.Value; int v2 = trackCh2.Value; int v3 = trackCh3.Value; int v4 = trackCh4.Value;
                bool c1 = chkCh1.Checked; bool c2 = chkCh2.Checked; bool c3 = chkCh3.Checked; bool c4 = chkCh4.Checked;

                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int idx = y * srcData.Stride + x * 3;
                        byte b = pSrc[idx]; byte g = pSrc[idx + 1]; byte r = pSrc[idx + 2];

                        if (_activeColorSpace == "RGB")
                        {
                            int resR = c1 ? Math.Min(255, Math.Max(0, r + v1)) : 0;
                            int resG = c2 ? Math.Min(255, Math.Max(0, g + v2)) : 0;
                            int resB = c3 ? Math.Min(255, Math.Max(0, b + v3)) : 0;
                            pDst[idx] = (byte)resB; pDst[idx + 1] = (byte)resG; pDst[idx + 2] = (byte)resR;
                        }
                        else if (_activeColorSpace == "CMYK")
                        {
                            double k = 1.0 - Math.Max(r / 255.0, Math.Max(g / 255.0, b / 255.0));
                            double cyan = (k == 1.0) ? 0 : (1.0 - (r / 255.0) - k) / (1.0 - k);
                            double magenta = (k == 1.0) ? 0 : (1.0 - (g / 255.0) - k) / (1.0 - k);
                            double yellow = (k == 1.0) ? 0 : (1.0 - (b / 255.0) - k) / (1.0 - k);

                            cyan = c1 ? Math.Min(1.0, Math.Max(0.0, cyan + (v1 / 100.0))) : 0;
                            magenta = c2 ? Math.Min(1.0, Math.Max(0.0, magenta + (v2 / 100.0))) : 0;
                            yellow = c3 ? Math.Min(1.0, Math.Max(0.0, yellow + (v3 / 100.0))) : 0;
                            k = c4 ? Math.Min(1.0, Math.Max(0.0, k + (v4 / 100.0))) : 0;

                            pDst[idx] = (byte)((1.0 - yellow) * (1.0 - k) * 255);
                            pDst[idx + 1] = (byte)((1.0 - magenta) * (1.0 - k) * 255);
                            pDst[idx + 2] = (byte)((1.0 - cyan) * (1.0 - k) * 255);
                        }
                        else
                        {
                            double factor1 = 1.0 + (v1 / 100.0);
                            double factor2 = 1.0 + (v2 / 100.0);
                            double factor3 = 1.0 + (v3 / 100.0);

                            pDst[idx] = c3 ? (byte)Math.Min(255, Math.Max(0, b * factor3)) : (byte)0;
                            pDst[idx + 1] = c2 ? (byte)Math.Min(255, Math.Max(0, g * factor2)) : (byte)0;
                            pDst[idx + 2] = c1 ? (byte)Math.Min(255, Math.Max(0, r * factor1)) : (byte)0;
                        }
                    }
                }
            }
            _originalBmp.UnlockBits(srcData); _processedBmp.UnlockBits(dstData);
            picProcessed.Image = _processedBmp;
        }

        private void TrackQuantization_Scroll(object sender, EventArgs e)
        {
            if (_originalBmp == null) return;
            int levels = trackQuantization.Value;
            lblQuantTitle.Text = $"Color Quantization: {levels} Levels";

            int w = _originalBmp.Width; int h = _originalBmp.Height;
            BitmapData srcData = _originalBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dstData = _processedBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            unsafe
            {
                byte* pSrc = (byte*)srcData.Scan0; byte* pDst = (byte*)dstData.Scan0;
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int idx = y * srcData.Stride + x * 3;
                        pDst[idx] = (byte)(Math.Round(pSrc[idx] / 255.0 * (levels - 1)) * 255 / (levels - 1));
                        pDst[idx + 1] = (byte)(Math.Round(pSrc[idx + 1] / 255.0 * (levels - 1)) * 255 / (levels - 1));
                        pDst[idx + 2] = (byte)(Math.Round(pSrc[idx + 2] / 255.0 * (levels - 1)) * 255 / (levels - 1));
                    }
                }
            }
            _originalBmp.UnlockBits(srcData); _processedBmp.UnlockBits(dstData);
            picProcessed.Image = _processedBmp;
        }

        private void PicProcessed_MouseClick(object sender, MouseEventArgs e)
        {
            if (_processedBmp == null) return;
            int realX = e.X * _processedBmp.Width / picProcessed.Width;
            int realY = e.Y * _processedBmp.Height / picProcessed.Height;
            if (realX < 0 || realX >= _processedBmp.Width || realY < 0 || realY >= _processedBmp.Height) return;

            SynchronizeAllColorSpaces(_processedBmp.GetPixel(realX, realY));
        }

        #region Original 3D Dot Mesh Color Cube Representation Logic
        private void GenerateDefaultCube()
        {
            int density = 8;
            _cubeNodes = new Point3D[density * density * density];
            int idx = 0;
            for (int r = 0; r < density; r++)
                for (int g = 0; g < density; g++)
                    for (int b = 0; b < density; b++)
                    {
                        byte rVal = (byte)(r * 255 / (density - 1));
                        byte gVal = (byte)(g * 255 / (density - 1));
                        byte bVal = (byte)(b * 255 / (density - 1));
                        _cubeNodes[idx++] = new Point3D((rVal / 255.0 * 160.0) - 80.0, (gVal / 255.0 * 160.0) - 80.0, (bVal / 255.0 * 160.0) - 80.0, Color.FromArgb(rVal, gVal, bVal));
                    }
        }

        private void ExtractImageColorsTo3DNodes()
        {
            if (_originalBmp == null) return;
            int w = _originalBmp.Width; int h = _originalBmp.Height;
            BitmapData data = _originalBmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            _cubeNodes = new Point3D[800]; Random rand = new Random();
            unsafe
            {
                byte* p = (byte*)data.Scan0;
                for (int i = 0; i < _cubeNodes.Length; i++)
                {
                    int idx = rand.Next(0, h) * data.Stride + rand.Next(0, w) * 3;
                    _cubeNodes[i] = new Point3D((p[idx + 2] / 255.0 * 160.0) - 80.0, (p[idx + 1] / 255.0 * 160.0) - 80.0, (p[idx] / 255.0 * 160.0) - 80.0, Color.FromArgb(p[idx + 2], p[idx + 1], p[idx]));
                }
            }
            _originalBmp.UnlockBits(data);
        }

        private void Pnl3DCanvas_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int cx = pnl3DCanvas.Width / 2, cy = pnl3DCanvas.Height / 2;
            double cosX = Math.Cos(_angleX), sinX = Math.Sin(_angleX), cosY = Math.Cos(_angleY), sinY = Math.Sin(_angleY);

            foreach (var node in _cubeNodes)
            {
                double x1 = node.X * cosY - node.Z * sinY;
                double z1 = node.X * sinY + node.Z * cosY;
                double y2 = node.Y * cosX - z1 * sinX;
                double z2 = node.Y * sinX + z1 * cosX;
                double scale = 250.0 / (250.0 + z2);
                using (Brush b = new SolidBrush(node.NodeColor))
                    e.Graphics.FillRectangle(b, (int)(cx + x1 * scale * 2.0), (int)(cy + y2 * scale * 2.0), 4, 4);
            }
        }

        private void Pnl3DCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            _mouseLastPos = e.Location; _isMouseDown = true;
            int cx = pnl3DCanvas.Width / 2, cy = pnl3DCanvas.Height / 2;
            double cosX = Math.Cos(_angleX), sinX = Math.Sin(_angleX), cosY = Math.Cos(_angleY), sinY = Math.Sin(_angleY);

            foreach (var node in _cubeNodes)
            {
                double x1 = node.X * cosY - node.Z * sinY; double z1 = node.X * sinY + node.Z * cosY;
                double y2 = node.Y * cosX - z1 * sinX; double z2 = node.Y * sinX + z1 * cosX;
                double scale = 250.0 / (250.0 + z2);
                if (Math.Abs(e.X - (int)(cx + x1 * scale * 2.0)) < 6 && Math.Abs(e.Y - (int)(cy + y2 * scale * 2.0)) < 6)
                {
                    SynchronizeAllColorSpaces(node.NodeColor); break;
                }
            }
        }

        private void Pnl3DCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isMouseDown)
            {
                _angleY += (e.X - _mouseLastPos.X) * 0.01; _angleX += (e.Y - _mouseLastPos.Y) * 0.01;
                _mouseLastPos = e.Location; pnl3DCanvas.Invalidate();
            }
        }
        #endregion

        private void SynchronizeAllColorSpaces(Color c)
        {
            double r = c.R; double g = c.G; double b = c.B;
            double k = 1.0 - Math.Max(r / 255.0, Math.Max(g / 255.0, b / 255.0));
            double cyan = (k == 1.0) ? 0 : (1.0 - (r / 255.0) - k) / (1.0 - k);
            double magenta = (k == 1.0) ? 0 : (1.0 - (g / 255.0) - k) / (1.0 - k);
            double yellow = (k == 1.0) ? 0 : (1.0 - (b / 255.0) - k) / (1.0 - k);

            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            double hue = c.GetHue(), saturation = (max == 0) ? 0 : 1d - (1d * min / max), value = max / 255d;

            double yVal = 0.299 * r + 0.587 * g + 0.114 * b;
            double uVal = -0.14713 * r - 0.28886 * g + 0.436 * b;
            double vVal = 0.615 * r - 0.51499 * g - 0.10001 * b;

            lblColorPicker.Text = $"=== Color Space Sync ===\n\n" +
                                  $"HEX: #{c.R:X2}{c.G:X2}{c.B:X2}\n" +
                                  $"RGB   : ({c.R}, {c.G}, {c.B})\n" +
                                  $"CMYK  : ({cyan:F2}, {magenta:F2}, {yellow:F2}, {k:F2})\n" +
                                  $"HSV   : ({hue:F1}°, {saturation:F2}, {value:F2})\n" +
                                  $"YUV   : ({yVal:F1}, {uVal:F1}, {vVal:F1})";
            lblColorPicker.BackColor = c;
            lblColorPicker.ForeColor = (r * 0.299 + g * 0.587 + b * 0.114) > 186 ? Color.Black : Color.White;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_originalBmp != null)
            {
                _processedBmp = new Bitmap(_originalBmp);
                picProcessed.Image = _processedBmp;

                trackQuantization.Value = 64;
                lblQuantTitle.Text = "Color Quantization: 64 Levels";

                _angleX = 45.0 * Math.PI / 180.0;
                _angleY = -45.0 * Math.PI / 180.0;

                ResetSliders();
                ExtractImageColorsTo3DNodes();
                ApplyColorProcessing(null, null);

                lblColorPicker.BackColor = Color.FromArgb(236, 240, 241);
                lblColorPicker.ForeColor = Color.Black;
                lblColorPicker.Text = "Settings reverted to original image context.";
                pnl3DCanvas.Invalidate();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_processedBmp != null)
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "JPEG Image|*.jpg|PNG Image|*.png";
                    if (sfd.ShowDialog() == DialogResult.OK) _processedBmp.Save(sfd.FileName);
                }
            }
        }

        private void picOriginal_Click(object sender, EventArgs e)
        {

        }

        private void trackCh4_Scroll(object sender, EventArgs e)
        {

        }
    }
}