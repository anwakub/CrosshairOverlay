using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CrosshairOverlay
{
    public class CrosshairForm : Form
    {
        // Crosshair properties
        private Color crosshairColor = Color.Lime;
        private int crosshairSize = 20;
        private int offsetX = 0;
        private int offsetY = 0;
        private int thickness = 2;
        private bool showDot = true;
        private int opacity = 255;
        private CrosshairStyle currentStyle = CrosshairStyle.Circle;
        private int gapSize = 4;

        // Settings panel
        private SettingsPanel? settingsPanel;
        private bool settingsVisible = false;

        // Timer to keep overlay on top (for fullscreen games)
        private System.Windows.Forms.Timer? topMostTimer;

        // Hotkey
        private const int WM_HOTKEY = 0x0312;
        private const int SETTINGS_HOTKEY_ID = 1;
        private const int EXIT_HOTKEY_ID = 2;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public CrosshairForm()
        {
            InitializeForm();
            RegisterHotKeys();
        }

        private void InitializeForm()
        {
            // Form settings for transparent overlay
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.TransparencyKey = Color.Magenta;
            this.BackColor = Color.Magenta;
            
            // Set form to fullscreen
            this.WindowState = FormWindowState.Maximized;
            this.Bounds = Screen.PrimaryScreen.Bounds;

            // Make click-through
            int initialStyle = GetWindowLong(this.Handle, -20);
            SetWindowLong(this.Handle, -20, initialStyle | 0x80000 | 0x20);

            // Double buffering for smooth rendering
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | 
                         ControlStyles.AllPaintingInWmPaint | 
                         ControlStyles.UserPaint, true);

            // Paint event
            this.Paint += CrosshairForm_Paint;

            // Setup timer to force TopMost for fullscreen games
            topMostTimer = new System.Windows.Forms.Timer();
            topMostTimer.Interval = 100; // Check every 100ms
            topMostTimer.Tick += (s, e) => 
            {
                if (!this.TopMost)
                {
                    this.TopMost = true;
                }
                // Force window to top Z-order
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            };
            topMostTimer.Start();
        }

        // Windows API for forcing window position
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private void RegisterHotKeys()
        {
            // Register F1 to toggle settings (MOD_CONTROL = 0x0002, F1 = 0x70)
            RegisterHotKey(this.Handle, SETTINGS_HOTKEY_ID, 0x0002, 0x70); // Ctrl+F1
            
            // Register F2 to exit (MOD_CONTROL = 0x0002, F2 = 0x71)
            RegisterHotKey(this.Handle, EXIT_HOTKEY_ID, 0x0002, 0x71); // Ctrl+F2
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                
                if (id == SETTINGS_HOTKEY_ID)
                {
                    ToggleSettings();
                }
                else if (id == EXIT_HOTKEY_ID)
                {
                    CloseApplication();
                }
            }
        }

        private void ToggleSettings()
        {
            settingsVisible = !settingsVisible;

            if (settingsVisible)
            {
                if (settingsPanel == null)
                {
                    settingsPanel = new SettingsPanel(this);
                    settingsPanel.OnColorChanged += (color) => { crosshairColor = color; Invalidate(); };
                    settingsPanel.OnCrosshairSizeChanged += (size) => { crosshairSize = size; Invalidate(); };
                    settingsPanel.OnOffsetXChanged += (offset) => { offsetX = offset; Invalidate(); };
                    settingsPanel.OnOffsetYChanged += (offset) => { offsetY = offset; Invalidate(); };
                    settingsPanel.OnThicknessChanged += (thick) => { thickness = thick; Invalidate(); };
                    settingsPanel.OnDotToggled += (show) => { showDot = show; Invalidate(); };
                    settingsPanel.OnOpacityChanged += (op) => { opacity = op; Invalidate(); };
                    settingsPanel.OnCrosshairStyleChanged += (style) => { currentStyle = style; Invalidate(); };
                    settingsPanel.OnGapSizeChanged += (gap) => { gapSize = gap; Invalidate(); };
                    settingsPanel.FormClosed += (s, e) => { settingsVisible = false; settingsPanel = null; };
                }
                settingsPanel.Show();
                settingsPanel.BringToFront();
            }
            else
            {
                settingsPanel?.Hide();
            }
        }

        private void CloseApplication()
        {
            UnregisterHotKey(this.Handle, SETTINGS_HOTKEY_ID);
            UnregisterHotKey(this.Handle, EXIT_HOTKEY_ID);
            Application.Exit();
        }

        private void CrosshairForm_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Calculate center position with offset
            int centerX = this.Width / 2 + offsetX;
            int centerY = this.Height / 2 + offsetY;

            // Create color with opacity
            Color drawColor = Color.FromArgb(opacity, crosshairColor);

            // Draw based on selected style
            switch (currentStyle)
            {
                case CrosshairStyle.Circle:
                    DrawCircle(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.Dot:
                    DrawDot(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.Cross:
                    DrawCross(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.CrossGap:
                    DrawCrossGap(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.TShape:
                    DrawTShape(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.Square:
                    DrawSquare(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.SquareGap:
                    DrawSquareGap(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.Plus:
                    DrawPlus(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.CircleDot:
                    DrawCircleDot(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.CrossCircle:
                    DrawCrossCircle(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.Brackets:
                    DrawBrackets(g, centerX, centerY, drawColor);
                    break;
                case CrosshairStyle.ValorantStyle:
                    DrawValorantStyle(g, centerX, centerY, drawColor);
                    break;
            }
        }

        // Drawing methods for each style
        private void DrawCircle(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                int radius = crosshairSize;
                g.DrawEllipse(pen, centerX - radius, centerY - radius, radius * 2, radius * 2);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawDot(Graphics g, int centerX, int centerY, Color color)
        {
            using (SolidBrush brush = new SolidBrush(color))
            {
                int dotSize = crosshairSize / 3;
                g.FillEllipse(brush, centerX - dotSize, centerY - dotSize, dotSize * 2, dotSize * 2);
            }
        }

        private void DrawCross(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                // Horizontal line
                g.DrawLine(pen, centerX - crosshairSize, centerY, centerX + crosshairSize, centerY);
                // Vertical line
                g.DrawLine(pen, centerX, centerY - crosshairSize, centerX, centerY + crosshairSize);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawCrossGap(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                // Horizontal lines (left and right)
                g.DrawLine(pen, centerX - crosshairSize, centerY, centerX - gapSize, centerY);
                g.DrawLine(pen, centerX + gapSize, centerY, centerX + crosshairSize, centerY);
                
                // Vertical lines (top and bottom)
                g.DrawLine(pen, centerX, centerY - crosshairSize, centerX, centerY - gapSize);
                g.DrawLine(pen, centerX, centerY + gapSize, centerX, centerY + crosshairSize);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawTShape(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                // Horizontal line (top)
                g.DrawLine(pen, centerX - crosshairSize, centerY - gapSize, centerX + crosshairSize, centerY - gapSize);
                // Vertical line (down from center)
                g.DrawLine(pen, centerX, centerY - gapSize, centerX, centerY + crosshairSize);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawSquare(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                int size = crosshairSize;
                g.DrawRectangle(pen, centerX - size, centerY - size, size * 2, size * 2);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawSquareGap(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                int size = crosshairSize;
                int halfGap = gapSize / 2;

                // Top left
                g.DrawLine(pen, centerX - size, centerY - size, centerX - halfGap, centerY - size);
                g.DrawLine(pen, centerX - size, centerY - size, centerX - size, centerY - halfGap);

                // Top right
                g.DrawLine(pen, centerX + halfGap, centerY - size, centerX + size, centerY - size);
                g.DrawLine(pen, centerX + size, centerY - size, centerX + size, centerY - halfGap);

                // Bottom left
                g.DrawLine(pen, centerX - size, centerY + halfGap, centerX - size, centerY + size);
                g.DrawLine(pen, centerX - size, centerY + size, centerX - halfGap, centerY + size);

                // Bottom right
                g.DrawLine(pen, centerX + size, centerY + halfGap, centerX + size, centerY + size);
                g.DrawLine(pen, centerX + halfGap, centerY + size, centerX + size, centerY + size);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawPlus(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                int lineLength = crosshairSize;
                int lineWidth = crosshairSize / 3;

                // Horizontal rectangle
                g.FillRectangle(new SolidBrush(color), 
                    centerX - lineLength, centerY - lineWidth / 2, 
                    lineLength * 2, lineWidth);

                // Vertical rectangle
                g.FillRectangle(new SolidBrush(color), 
                    centerX - lineWidth / 2, centerY - lineLength, 
                    lineWidth, lineLength * 2);
            }
        }

        private void DrawCircleDot(Graphics g, int centerX, int centerY, Color color)
        {
            DrawCircle(g, centerX, centerY, color);
            DrawCenterDot(g, centerX, centerY, color);
        }

        private void DrawCrossCircle(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                // Draw circle
                int radius = crosshairSize;
                g.DrawEllipse(pen, centerX - radius, centerY - radius, radius * 2, radius * 2);

                // Draw cross
                g.DrawLine(pen, centerX - crosshairSize, centerY, centerX + crosshairSize, centerY);
                g.DrawLine(pen, centerX, centerY - crosshairSize, centerX, centerY + crosshairSize);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawBrackets(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                int size = crosshairSize;
                int bracketLength = size / 2;

                // Top-left bracket
                g.DrawLine(pen, centerX - size, centerY - size, centerX - size + bracketLength, centerY - size);
                g.DrawLine(pen, centerX - size, centerY - size, centerX - size, centerY - size + bracketLength);

                // Top-right bracket
                g.DrawLine(pen, centerX + size - bracketLength, centerY - size, centerX + size, centerY - size);
                g.DrawLine(pen, centerX + size, centerY - size, centerX + size, centerY - size + bracketLength);

                // Bottom-left bracket
                g.DrawLine(pen, centerX - size, centerY + size - bracketLength, centerX - size, centerY + size);
                g.DrawLine(pen, centerX - size, centerY + size, centerX - size + bracketLength, centerY + size);

                // Bottom-right bracket
                g.DrawLine(pen, centerX + size, centerY + size - bracketLength, centerX + size, centerY + size);
                g.DrawLine(pen, centerX + size - bracketLength, centerY + size, centerX + size, centerY + size);

                if (showDot)
                {
                    DrawCenterDot(g, centerX, centerY, color);
                }
            }
        }

        private void DrawValorantStyle(Graphics g, int centerX, int centerY, Color color)
        {
            using (Pen pen = new Pen(color, thickness))
            {
                // Draw cross with gap (Valorant-style)
                int offset = gapSize;
                
                // Horizontal lines
                g.DrawLine(pen, centerX - crosshairSize, centerY, centerX - offset, centerY);
                g.DrawLine(pen, centerX + offset, centerY, centerX + crosshairSize, centerY);
                
                // Vertical lines (only top)
                g.DrawLine(pen, centerX, centerY - crosshairSize, centerX, centerY - offset);
                
                // Always show center dot for Valorant style
                DrawCenterDot(g, centerX, centerY, color);
            }
        }

        private void DrawCenterDot(Graphics g, int centerX, int centerY, Color color)
        {
            using (SolidBrush brush = new SolidBrush(color))
            {
                int dotSize = Math.Max(2, thickness);
                g.FillEllipse(brush, centerX - dotSize, centerY - dotSize, dotSize * 2, dotSize * 2);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            topMostTimer?.Stop();
            topMostTimer?.Dispose();
            UnregisterHotKey(this.Handle, SETTINGS_HOTKEY_ID);
            UnregisterHotKey(this.Handle, EXIT_HOTKEY_ID);
            base.OnFormClosing(e);
        }
    }
}
