# QR Code Scanner — Windows Desktop Application

<p align="center">
  **A Windows desktop application for QR code and barcode operations.**
  <br />
  Built with C# and .NET 8, combining camera integration, QR code generation, and barcode recognition libraries.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-Programming%20Language-68217A?style=for-the-badge&logo=csharp" />
  <img src="https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet" />
  <img src="https://img.shields.io/badge/Windows-Desktop%20App-0078D4?style=for-the-badge&logo=windows" />
  <img src="https://img.shields.io/badge/WinForms-UI-blue?style=for-the-badge" />
</p>

---

## 📖 Overview

**QR Code Scanner** is a Windows desktop application developed using C# and Windows Forms.

The project brings together QR code generation, barcode recognition, image handling, and camera integration through a collection of .NET libraries.

Designed as a desktop application, it provides a foundation for working with QR codes and barcode-related functionality directly within a Windows environment.

## ✨ Core Technologies & Capabilities

### 📷 Camera Integration

Powered by AForge.NET:

- Video device integration.
- Webcam access and video capture infrastructure.
- DirectShow camera-device support.

### 🔲 QR Code Generation

Using QRCoder:

- QR code generation capabilities.
- QR code image creation.
- Integration with the application's image-handling functionality.

### 🔍 QR Code & Barcode Recognition

Using ZXing.NET and Aspose.BarCode:

- Barcode recognition libraries.
- QR code decoding support.
- Image-based barcode processing.

### 🖥️ Desktop Application

- Windows Forms interface.
- Native Windows desktop application.
- .NET 8 runtime.
- Windows-specific application integration.

## 🏗️ Architecture

The application uses a desktop-based architecture, combining the Windows Forms interface with dedicated QR, barcode, camera, and image-processing libraries.

```mermaid
flowchart TD
    A[User] --> B[Windows Forms Application]

    B --> C[Camera Integration]
    B --> D[QR Code Generation]
    B --> E[Barcode Recognition]
    B --> F[Image Processing]

    C --> G[AForge.NET]
    D --> H[QRCoder]
    E --> I[ZXing.NET / Aspose.BarCode]
    F --> J[System.Drawing]

    G --> B
    H --> B
    I --> B
    J --> B
```

## 🧰 Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application development |
| .NET 8 | Runtime and framework |
| Windows Forms | Desktop user interface |
| AForge.NET | Camera and video integration |
| QRCoder | QR code generation |
| ZXing.NET | Barcode and QR recognition |
| Aspose.BarCode | Barcode processing |
| System.Drawing | Image handling |
| BCrypt.Net | Password hashing library |

## 📂 Project Structure

```text
QrCodeSannerProject/
│
├── .vscode/
│
├── QRCodeApp/
│   ├── Resources/
│   ├── Properties/
│   ├── Help_Img/
│   ├── testQr/
│   └── QRCodeApp.csproj
│
├── code_Scanner.sln
├── .gitignore
└── README.md
```

## 🚀 Getting Started

### Prerequisites

- Windows operating system.
- Visual Studio 2022 or compatible IDE.
- .NET 8 SDK.
- Windows Forms development workload.
- Webcam (if using camera functionality).

### 1. Clone the repository

```bash
git clone https://github.com/mikib2804/QrCodeSannerProject.git

cd QrCodeSannerProject
```

### 2. Open the solution

Open the solution file:

```text
code_Scanner.sln
```

Alternatively, open the solution directly through Visual Studio.

### 3. Restore dependencies

Using the .NET CLI:

```bash
dotnet restore
```

### 4. Build the application

```bash
dotnet build
```

### 5. Run the application

```bash
dotnet run --project QRCodeApp/QRCodeApp.csproj
```

Alternatively, select `QRCodeApp` as the startup project in Visual Studio and press **F5**.

## 📦 Main Dependencies

The project uses the following NuGet packages:

| Package | Version |
|---|---|
| AForge | 2.2.5 |
| AForge.Video | 2.2.5 |
| AForge.Video.DirectShow | 2.2.5 |
| Aspose.BarCode | 24.9.0 |
| QRCoder | 1.6.0 |
| ZXing.Net.Bindings.Windows.Compatibility | 0.16.12 |
| System.Drawing.Common | 8.0.8 |
| BCrypt.Net-Core | 1.6.0 |
| WinBlur | 2.0.0 |

## ⚙️ Development

The project targets:

```xml
<TargetFramework>net8.0-windows7.0</TargetFramework>
<UseWindowsForms>true</UseWindowsForms>
```

Nullable reference types and implicit global usings are enabled.

The application is configured as a Windows executable.

## 👨‍💻 Developer

**Michael Banker**

Full-Stack Engineer | Software Developer

- GitHub: [@mikib2804](https://github.com/mikib2804)
- Repository: [QrCodeSannerProject](https://github.com/mikib2804/QrCodeSannerProject)

---

<p align="center">
  **QR Code Scanner**
  <br />
  C# · .NET 8 · Windows Forms
</p>
