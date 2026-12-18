# WinForms Calculator

A lightweight Windows Forms calculator built in C# with keyboard support, basic error handling, and a 16-character display cap.

<img width="518" height="533" alt="image" src="https://github.com/user-attachments/assets/67a8417b-fb64-4556-98ec-16ce57b8bcc9" />


## Features

* Basic arithmetic (`+`, `-`, `*`, `/`) plus square (`x²`) and clear (`C`).

* Keyboard input via `KeyDown` / `KeyPress` (`Enter` for `=`, `Escape` to clear, and any key to dismiss an error state).

* Guarded division by zero (`"Division impossible"`) and display truncation to 16 characters.

## Project Structure

* `*.slnx` — Solution root.

* `Form1.cs` / `Form1.Designer.cs` — UI layout, event wiring, and calculator logic.

* `bin/`, `obj/`, `.vs/` — Build and IDE artifacts (ignored via `.gitignore`).

## Getting Started

### Option 1: Run the prebuilt executable (no SDK/IDE required)
1. Download the latest release `.exe` from the Releases tab.
2. Double-click to run on Windows.

### Option 2: Build and run from CLI
1. Clone the repository: `git clone <repo-url>`
2. Restore and run: `dotnet run --project calculatrice.csproj`

### Option 3: Visual Studio (optional)
1. Open the solution (`*.slnx`).
2. Build (`Ctrl + Shift + B`) and run (`F5`).
