# Drawing Program

A simple **Windows Forms drawing application** developed in **C#** for the **Object-Oriented Programming** course.

This project allows the user to draw multiple geometric shapes on a canvas, customize outline and fill settings, move shapes with the mouse, delete selected shapes, and save/load drawings in **JSON** format.

## Features

- Draw different geometric shapes on the canvas
- Supported shapes:
  - Rectangle
  - Square
  - Circle
  - Line
  - Ring / Outline Circle (`Cember`)
  - Ellipse
  - Triangle
  - Parallelogram
- Choose **outline color**
- Choose **fill color**
- Enable or disable filling
- Adjust **line thickness**
- Select and **move shapes** with the mouse
- Delete the selected shape with the **Delete** key
- Save the drawing to a **JSON** file
- Load a previously saved drawing from a **JSON** file

## Technologies Used

- C#
- .NET Framework 4.7.2
- Windows Forms
- Newtonsoft.Json

## Project Structure

```text
CizimProgrami/
├── CizimProgrami.slnx
├── CizimProgrami/
│   ├── Form1.cs
│   ├── Program.cs
│   ├── Helpers/
│   ├── Models/
│   ├── Services/
│   └── Properties/
├── packages/
└── README.md
```

### Main Components

- **Form1.cs**: Main user interface and mouse-based drawing logic
- **Models/**: Shape classes such as rectangle, square, circle, ellipse, triangle, line, and parallelogram
- **Helpers/**: Utility classes such as `Nokta2D` and `SekilTipi`
- **Services/CizimYoneticisi.cs**: Manages shapes on the canvas
- **Services/DosyaIslemServisi.cs**: Handles JSON save/load operations

## How It Works

1. The user selects a shape type.
2. The user draws the shape on the drawing panel with the mouse.
3. Colors, fill option, and line thickness can be customized.
4. Existing shapes can be selected and moved.
5. The drawing can be saved as a JSON file.
6. Saved drawings can be loaded back into the application.

## Requirements

To run this project locally, you need:

- Visual Studio
- .NET Framework 4.7.2 Developer Pack

## How to Run

1. Open the solution in **Visual Studio**.
2. Restore NuGet packages if needed.
3. Build the project.
4. Run the application.

## Educational Purpose

This project was developed as a university assignment to practice:

- Object-oriented programming
- Class design and inheritance
- Windows Forms event-driven programming
- File operations
- JSON serialization and deserialization
- User interaction with graphical elements

## Notes

- The UI text and class names are partly in Turkish because the project was prepared for a course assignment.
- Saved drawings are stored in JSON format for easy reuse.
- The repository should ideally exclude temporary Visual Studio folders such as `.vs`, `bin`, and `obj`.

## Author

**Mervan Aksu**  
Sakarya University  
Computer Engineering
