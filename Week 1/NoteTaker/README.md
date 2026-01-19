# NoteTaker

A note-taking desktop application built with C# Windows Forms and deployed using WiX Toolset.

## Features

- 📝 Save/Load notes as JSON
- 📊 Word and character count
- 🎨 Modern UI

## Structure

```
├── src/                # C# source code
└── installer/          # WiX installer (Product.wxs)
```

## Build

```powershell
# Build app
cd src
dotnet build -c Release

# Build MSI
cd installer
wix build Product.wxs -o NoteTaker.msi
```

## Dependencies

- Newtonsoft.Json v13.0.3
