using System.Drawing;

namespace CrosshairOverlay
{
    public static class ColorPresets
    {
        public static readonly (string Name, Color Color)[] Presets = new[]
        {
            ("Lime Green", Color.FromArgb(0, 255, 0)),
            ("Cyan", Color.FromArgb(0, 255, 255)),
            ("Hot Pink", Color.FromArgb(255, 0, 255)),
            ("Yellow", Color.FromArgb(255, 255, 0)),
            ("Red", Color.FromArgb(255, 0, 0)),
            ("White", Color.FromArgb(255, 255, 255)),
            ("Orange", Color.FromArgb(255, 165, 0)),
            ("Purple", Color.FromArgb(138, 43, 226)),
            ("Neon Green", Color.FromArgb(57, 255, 20)),
            ("Aqua Blue", Color.FromArgb(0, 191, 255))
        };
    }
}
