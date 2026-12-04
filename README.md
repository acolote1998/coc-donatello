# Donatello

Donatello is a Windows desktop automation tool for Clash of Clans clan donations. It watches a visible Discord chat for start and stop color signals, then uses screen pixels, mouse input, and keyboard input to navigate the game and donate available troops and spells. It does not use the Discord or Clash of Clans APIs.

## Requirements

- Windows and the .NET 10 SDK.
- A 1920 × 1080 display with Windows scaling set to 100%. The automation uses fixed screen coordinates and color checks without scale compensation.
- Discord desktop, running with the target chat visible and its message box accessible.
- Clash of Clans installed and launched through Google Play Games for PC. Do not use another installation or launcher.
- No additional hardware requirements are specified in the project.

## Screen layout

Use the primary display at 1920 × 1080:

- **Right half (x=960–1919):** Discord, full height, with the communication chat visible.
- **Upper-left quarter (x=0–959, y=0–539):** leave clear for Clash of Clans.
- **Lower-left quarter (x=0–959, y=540–1079):** Donatello. Its window is positioned and sized to this 960 × 540 area.

When a donation cycle starts, Donatello searches Windows for “clash of clans” and uses Windows key + Left, then Windows key + Up, to place the game in the upper-left area.

## Discord signals

Donatello does not read Discord messages or identify emoji shapes. It scans the fixed vertical screen line at **x=1388**, from **y=955 up to y=70**, and compares pixel colors (15 levels of tolerance per RGB channel):

- **💚 Start:** green `RGB(116, 171, 86)`.
- **🛑 Stop:** red `RGB(221, 46, 68)`.

Place the corresponding signal in the visible chat so a matching colored pixel crosses the scan line; placement and rendering matter because the program does not inspect message contents. Other matching colors on that line can trigger a signal accidentally. The start action posts a text status message. A detected stop or 15-minute timeout ends the cycle and posts 🛑. Stop checks happen between donation passes, not continuously while clicking through an open request.

## How it works

1. On launch, Donatello starts scanning Discord for the green start color.
2. On detection, it posts a start status, opens Clash of Clans through Windows search, waits for the game screen, then finds and opens clan chat using fixed pixel positions.
3. It scans for donation requests, detects the donation dialog by color, and clicks hard-coded troop and spell slots. The cycle runs for up to 15 minutes, checking for the stop color between donation passes.
4. On a detected stop or 15-minute timeout, it closes the dialog, posts 🛑 in Discord, and resumes scanning. If required game pixels or the donation dialog cannot be found, it reports the problem and returns to Discord where possible; these setup failures do not necessarily post 🛑.

The screen checks and click locations depend on the expected Discord and game layouts. Keep both applications visible in the specified positions; interface, scaling, or game changes can prevent detection or cause incorrect clicks.

## Install and run

1. Install Discord desktop and sign in. Open the target communication chat and keep it visible on the right half of the display.
2. Install Google Play Games for PC, install Clash of Clans from Google Play Games, and launch it once to complete any setup or sign-in prompts.
3. Set the primary display to 1920 × 1080 and arrange the windows as described above.
4. From the repository root, restore and run the project:

   ```powershell
   dotnet restore Donatello.csproj
   dotnet run --project Donatello.csproj
   ```

Donatello begins scanning as soon as its window opens; there is no separate start button. Close its window to stop automation. Closing cancels the current operation and releases held input.

The repository contains the application source and project files; it does not define a packaged installer or application settings file.
