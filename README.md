# Pixel Lab · Image processing in C#

Explore how the same photograph changes when you isolate its channels or reduce its color palette. Pixel Lab is a Windows Forms application with original and processed previews, channel views and a rotatable 3D color display.

## Run on Windows

1. Install Visual Studio with **.NET desktop development** and the **.NET Framework 4.7.2 targeting pack**.
2. Open [WindowsFormsApp1.csproj](WindowsFormsApp1/WindowsFormsApp1.csproj) directly, or open [the solution](WindowsFormsApp1.slnx) in a Visual Studio version that supports `.slnx`.
3. Build and press **F5**. You can also build from a Developer PowerShell at the repository root.

```powershell
msbuild .\WindowsFormsApp1\WindowsFormsApp1.csproj /p:Configuration=Release
.\WindowsFormsApp1\bin\Release\WindowsFormsApp1.exe
```

## Try a two-minute experiment

1. Load a JPEG, PNG or BMP with a smooth sky or a gradient. Drag and drop also works.
2. Start in **RGB**. Toggle one channel and compare the result with the original.
3. Reset the controls. Change the quantization slider from 64 to 4 levels and look for bands in the gradient.
4. Click the processed image to inspect a color. Drag inside the 3D view to rotate the point cloud.
5. Save a copy, keeping the source image for comparison.

## What the controls show

| View | What to look for |
| --- | --- |
| RGB | Red, green and blue intensity in separate panels |
| CMYK | How the black component changes the three color channels |
| HSV | Hue plus the saturation and brightness values provided by `System.Drawing.Color` |
| Additional channel views | Several tabs share a luminance/chroma preview in this version |
| 3D canvas | A sample of image colors plotted as points |

The slider specifies the number of levels **per RGB channel**. At four levels, a channel maps to 0, 85, 170 or 255. This gives up to 64 distinct RGB triples. The final number depends on the input.

## Source guide

- [Form1.cs](WindowsFormsApp1/Form1.cs) handles image loading, channel calculations, quantization and 3D interaction.
- [Form1.Designer.cs](WindowsFormsApp1/Form1.Designer.cs) defines the controls.
- [Program.cs](WindowsFormsApp1/Program.cs) starts the application.

The pixel loops access bitmap buffers through pointers. Both Debug and Release builds need `AllowUnsafeBlocks` enabled in the project file.
