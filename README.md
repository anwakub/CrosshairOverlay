# 🎯 CrosshairOverlay - Gaming Crosshair Overlay

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120?logo=csharp)
![License](https://img.shields.io/badge/license-MIT-blue.svg)

A powerful and customizable crosshair overlay designed for FPS gamers who want complete control over their aiming reticle. This application provides a transparent, always-on-top overlay with multiple crosshair styles, color presets, and extensive customization options.

<p align="center">
  <img src="https://via.placeholder.com/800x400/1a1a1a/00ff00?text=CrosshairOverlay" alt="CrosshairOverlay Demo">
</p>

## ✨ Features

### 🎨 Multiple Crosshair Styles
- **Circle** - Classic circular crosshair
- **Dot** - Simple center dot
- **Cross** - Traditional cross style
- **Cross with Gap** - Cross with customizable center gap
- **T-Shape** - T-shaped crosshair
- **Square** - Square outline
- **Square with Gap** - Square with corner gaps
- **Plus** - Thick plus sign
- **Circle with Dot** - Circle with center dot
- **Cross Circle** - Combined cross and circle
- **Brackets** - Corner brackets style
- **Valorant Style** - Popular Valorant-inspired crosshair

### 🎨 Color Presets
- **Lime** (Default) - Classic bright green
- **Red** - High contrast red
- **Cyan** - Electric blue-green
- **Yellow** - Bright yellow
- **Magenta** - Vivid pink
- **White** - Pure white
- **Orange** - Warm orange
- Or choose any custom color!

### ⚙️ Customization Options
- **Size Adjustment** - Scale your crosshair from tiny to large
- **Thickness Control** - Fine-tune line thickness
- **Opacity Settings** - Adjust transparency (0-100%)
- **Position Offset** - Move crosshair X/Y position
- **Gap Size** - Customize center gap for applicable styles
- **Center Dot Toggle** - Show/hide center dot

### ⌨️ Hotkeys
- **Ctrl + F1** - Toggle settings panel
- **Ctrl + F2** - Exit application

## 🚀 Installation

### Prerequisites
- Windows 10/11
- .NET 8.0 Runtime or later

### Download & Run
1. Download the latest release from the [Releases](../../releases) page
2. Extract the ZIP file
3. Run `CrosshairOverlay.exe`

### Build from Source
```bash
# Clone the repository
git clone https://github.com/yourusername/CrosshairOverlay.git

# Navigate to project directory
cd CrosshairOverlay/CrosshairOverlay

# Build the project
dotnet build -c Release

# Run the application
dotnet run -c Release
```

## 📖 Usage

1. **Launch the Application**
   - Run `CrosshairOverlay.exe`
   - The crosshair will appear in the center of your screen

2. **Open Settings Panel**
   - Press `Ctrl + F1` to open the settings panel
   - Adjust all customization options in real-time

3. **Customize Your Crosshair**
   - Choose from 12 different crosshair styles
   - Select a color preset or pick a custom color
   - Adjust size, thickness, opacity, and position
   - Toggle center dot on/off
   - Customize gap size for gap-based styles

4. **Exit the Application**
   - Press `Ctrl + F2` or close via the settings panel

## 🎮 Game Compatibility

This overlay works with **most games** as it uses a transparent, always-on-top window that is click-through. However:

- ✅ **Works with**: Most FPS games, streaming software, desktop applications
- ⚠️ **May not work with**: Games with anti-cheat systems (Valorant, CS2 with VAC enabled)
- 💡 **Tip**: Test in a practice mode first before using in competitive matches

## 🛠️ Technology Stack

- **Framework**: .NET 8.0
- **UI**: Windows Forms
- **Graphics**: GDI+ (System.Drawing)
- **Platform**: Windows

## 📸 Screenshots

<details>
<summary>View Screenshots</summary>

### Settings Panel
![Settings Panel](https://via.placeholder.com/600x400/1a1a1a/ffffff?text=Settings+Panel)

### Different Crosshair Styles
![Crosshair Styles](https://via.placeholder.com/800x300/1a1a1a/00ff00?text=Various+Crosshair+Styles)

</details>

## 🤝 Contributing

Contributions are welcome! Here's how you can help:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📋 Roadmap

- [ ] Add more crosshair styles (CS:GO, Overwatch, etc.)
- [ ] Profile system (save/load presets)
- [ ] Multi-monitor support
- [ ] Keybind customization
- [ ] Dynamic crosshair (expands on movement)
- [ ] Hit marker feature
- [ ] Configuration file export/import

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## ⚠️ Disclaimer

This software is provided as-is for personal use. While this overlay is designed to be non-intrusive and works like any other overlay application (Discord, OBS, etc.), some games with strict anti-cheat policies may flag overlay software. Use at your own risk and always check your game's terms of service.

## 💬 Support

If you encounter any issues or have questions:

- 🐛 [Report a Bug](../../issues/new?labels=bug)
- 💡 [Request a Feature](../../issues/new?labels=enhancement)
- 💬 [Ask a Question](../../discussions)

## 🌟 Show Your Support

If you find this project helpful, please consider giving it a ⭐️!

---

<p align="center">Made with ❤️ for gamers</p>
