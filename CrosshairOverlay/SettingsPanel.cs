using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrosshairOverlay
{
    public class SettingsPanel : Form
    {
        // Events for settings changes
        public event Action<Color>? OnColorChanged;
        public event Action<int>? OnCrosshairSizeChanged;
        public event Action<int>? OnOffsetXChanged;
        public event Action<int>? OnOffsetYChanged;
        public event Action<int>? OnThicknessChanged;
        public event Action<bool>? OnDotToggled;
        public event Action<int>? OnOpacityChanged;
        public event Action<CrosshairStyle>? OnCrosshairStyleChanged;
        public event Action<int>? OnGapSizeChanged;

        private TrackBar sizeTrackBar = null!;
        private TrackBar offsetXTrackBar = null!;
        private TrackBar offsetYTrackBar = null!;
        private TrackBar thicknessTrackBar = null!;
        private TrackBar opacityTrackBar = null!;
        private TrackBar gapSizeTrackBar = null!;
        private CheckBox showDotCheckBox = null!;
        private Button colorButton = null!;
        private ComboBox styleComboBox = null!;
        private FlowLayoutPanel colorPresetsPanel = null!;
        private Label sizeLabel = null!;
        private Label offsetXLabel = null!;
        private Label offsetYLabel = null!;
        private Label thicknessLabel = null!;
        private Label opacityLabel = null!;
        private Label gapSizeLabel = null!;
        private Label instructionsLabel = null!;

        private Color currentColor = Color.Lime;

        public SettingsPanel(Form parent)
        {
            InitializeComponents();
            this.Owner = parent;
        }

        private void InitializeComponents()
        {
            this.Text = "Crosshair Settings - Press Ctrl+F1 to Toggle";
            this.Size = new Size(420, 750);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.AutoScroll = true;

            int yPos = 20;
            int controlHeight = 60;

            // Instructions
            instructionsLabel = new Label
            {
                Text = "Hotkeys:\nCtrl+F1 - Toggle Settings\nCtrl+F2 - Exit Application",
                Location = new Point(20, yPos),
                Size = new Size(380, 60),
                ForeColor = Color.FromArgb(100, 255, 100),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            this.Controls.Add(instructionsLabel);
            yPos += 70;

            // Style selector
            Label styleLabelText = new Label
            {
                Text = "Crosshair Style:",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(styleLabelText);

            styleComboBox = new ComboBox
            {
                Location = new Point(180, yPos),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9)
            };
            
            // Add all crosshair styles
            foreach (CrosshairStyle style in Enum.GetValues(typeof(CrosshairStyle)))
            {
                styleComboBox.Items.Add(FormatStyleName(style));
            }
            styleComboBox.SelectedIndex = 0;
            styleComboBox.SelectedIndexChanged += (s, e) => 
            {
                CrosshairStyle selectedStyle = (CrosshairStyle)styleComboBox.SelectedIndex;
                OnCrosshairStyleChanged?.Invoke(selectedStyle);
            };
            this.Controls.Add(styleComboBox);
            yPos += 40;

            // Color presets section
            Label presetsLabelText = new Label
            {
                Text = "Color Presets:",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(presetsLabelText);
            yPos += 30;

            colorPresetsPanel = new FlowLayoutPanel
            {
                Location = new Point(20, yPos),
                Size = new Size(380, 80),
                AutoScroll = false,
                WrapContents = true
            };

            // Add color preset buttons
            foreach (var preset in ColorPresets.Presets)
            {
                Button presetBtn = new Button
                {
                    Size = new Size(35, 35),
                    BackColor = preset.Color,
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(3),
                    Cursor = Cursors.Hand,
                    Tag = preset.Color
                };
                presetBtn.FlatAppearance.BorderColor = Color.White;
                presetBtn.FlatAppearance.BorderSize = 2;
                
                // Tooltip
                ToolTip tooltip = new ToolTip();
                tooltip.SetToolTip(presetBtn, preset.Name);
                
                presetBtn.Click += (s, e) =>
                {
                    currentColor = (Color)((Button)s!).Tag;
                    colorButton.BackColor = currentColor;
                    colorButton.ForeColor = GetContrastColor(currentColor);
                    OnColorChanged?.Invoke(currentColor);
                };
                
                colorPresetsPanel.Controls.Add(presetBtn);
            }
            
            this.Controls.Add(colorPresetsPanel);
            yPos += 90;

            // Color picker
            Label colorLabelText = new Label
            {
                Text = "Crosshair Color:",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(colorLabelText);

            colorButton = new Button
            {
                Text = "Choose Color",
                Location = new Point(180, yPos),
                Size = new Size(120, 30),
                BackColor = currentColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            colorButton.FlatAppearance.BorderColor = Color.White;
            colorButton.Click += ColorButton_Click;
            this.Controls.Add(colorButton);
            yPos += controlHeight;

            // Size slider
            sizeLabel = new Label
            {
                Text = "Size: 20",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(sizeLabel);

            sizeTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(350, 45),
                Minimum = 5,
                Maximum = 100,
                Value = 20,
                TickFrequency = 5
            };
            sizeTrackBar.ValueChanged += (s, e) => 
            {
                sizeLabel.Text = $"Size: {sizeTrackBar.Value}";
                OnCrosshairSizeChanged?.Invoke(sizeTrackBar.Value);
            };
            this.Controls.Add(sizeTrackBar);
            yPos += controlHeight;

            // Thickness slider
            thicknessLabel = new Label
            {
                Text = "Thickness: 2",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(thicknessLabel);

            thicknessTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(350, 45),
                Minimum = 1,
                Maximum = 10,
                Value = 2,
                TickFrequency = 1
            };
            thicknessTrackBar.ValueChanged += (s, e) => 
            {
                thicknessLabel.Text = $"Thickness: {thicknessTrackBar.Value}";
                OnThicknessChanged?.Invoke(thicknessTrackBar.Value);
            };
            this.Controls.Add(thicknessTrackBar);
            yPos += controlHeight;

            // Opacity slider
            opacityLabel = new Label
            {
                Text = "Opacity: 100%",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(opacityLabel);

            opacityTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(350, 45),
                Minimum = 10,
                Maximum = 255,
                Value = 255,
                TickFrequency = 25
            };
            opacityTrackBar.ValueChanged += (s, e) => 
            {
                int percentage = (int)((opacityTrackBar.Value / 255.0) * 100);
                opacityLabel.Text = $"Opacity: {percentage}%";
                OnOpacityChanged?.Invoke(opacityTrackBar.Value);
            };
            this.Controls.Add(opacityTrackBar);
            yPos += controlHeight;

            // Horizontal offset
            offsetXLabel = new Label
            {
                Text = "Horizontal Offset: 0",
                Location = new Point(20, yPos),
                Size = new Size(200, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(offsetXLabel);

            offsetXTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(350, 45),
                Minimum = -500,
                Maximum = 500,
                Value = 0,
                TickFrequency = 50
            };
            offsetXTrackBar.ValueChanged += (s, e) => 
            {
                offsetXLabel.Text = $"Horizontal Offset: {offsetXTrackBar.Value}";
                OnOffsetXChanged?.Invoke(offsetXTrackBar.Value);
            };
            this.Controls.Add(offsetXTrackBar);
            yPos += controlHeight;

            // Vertical offset
            offsetYLabel = new Label
            {
                Text = "Vertical Offset: 0",
                Location = new Point(20, yPos),
                Size = new Size(200, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(offsetYLabel);

            offsetYTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(350, 45),
                Minimum = -500,
                Maximum = 500,
                Value = 0,
                TickFrequency = 50
            };
            offsetYTrackBar.ValueChanged += (s, e) => 
            {
                offsetYLabel.Text = $"Vertical Offset: {offsetYTrackBar.Value}";
                OnOffsetYChanged?.Invoke(offsetYTrackBar.Value);
            };
            this.Controls.Add(offsetYTrackBar);
            yPos += controlHeight;

            // Gap size slider
            gapSizeLabel = new Label
            {
                Text = "Gap Size: 4",
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(gapSizeLabel);

            gapSizeTrackBar = new TrackBar
            {
                Location = new Point(20, yPos + 25),
                Size = new Size(350, 45),
                Minimum = 0,
                Maximum = 30,
                Value = 4,
                TickFrequency = 2
            };
            gapSizeTrackBar.ValueChanged += (s, e) => 
            {
                gapSizeLabel.Text = $"Gap Size: {gapSizeTrackBar.Value}";
                OnGapSizeChanged?.Invoke(gapSizeTrackBar.Value);
            };
            this.Controls.Add(gapSizeTrackBar);
            yPos += controlHeight;

            // Show center dot checkbox
            showDotCheckBox = new CheckBox
            {
                Text = "Show Center Dot",
                Location = new Point(20, yPos),
                Size = new Size(200, 25),
                Checked = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            showDotCheckBox.CheckedChanged += (s, e) => 
            {
                OnDotToggled?.Invoke(showDotCheckBox.Checked);
            };
            this.Controls.Add(showDotCheckBox);
        }

        private string FormatStyleName(CrosshairStyle style)
        {
            // Convert enum name to readable format
            // e.g., "CrossGap" -> "Cross Gap"
            string name = style.ToString();
            if (name == "ValorantStyle") return "Valorant Style";
            if (name == "TShape") return "T-Shape";
            if (name == "CircleDot") return "Circle + Dot";
            if (name == "CrossCircle") return "Cross + Circle";
            if (name == "CrossGap") return "Cross (Gap)";
            if (name == "SquareGap") return "Square (Gap)";
            return name;
        }

        private void ColorButton_Click(object? sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = currentColor;
                colorDialog.FullOpen = true;
                
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    currentColor = colorDialog.Color;
                    colorButton.BackColor = currentColor;
                    colorButton.ForeColor = GetContrastColor(currentColor);
                    OnColorChanged?.Invoke(currentColor);
                }
            }
        }

        private Color GetContrastColor(Color color)
        {
            int brightness = (int)Math.Sqrt(
                color.R * color.R * 0.299 +
                color.G * color.G * 0.587 +
                color.B * color.B * 0.114);

            return brightness > 130 ? Color.Black : Color.White;
        }
    }
}
