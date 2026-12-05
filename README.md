# Donatello

Donatello is a Windows desktop automation tool for Clash of Clans clan donations. It watches a visible Discord chat for start and stop color signals, then uses screen pixels, mouse input, and keyboard input to navigate the game and donate available troops and spells. It does not use the Discord or Clash of Clans APIs.

## Requirements

- Windows and the .NET 10 SDK.
- A 1920 × 1080 display with Windows scaling set to 100%. The automation uses fixed screen coordinates and color checks without scale compensation.
- Discord desktop, running with the target chat visible and its message box accessible.
- Clash of Clans installed and launched through Google Play Games for PC. Do not use another installation or launcher.

## Screen layout

Use the primary display at 1920 × 1080:

- **Right half (x=960–1919):** Discord, full height, with the communication chat visible.
- **Upper-left quarter (x=0–959, y=0–539):** leave clear for Clash of Clans.
- **Lower-left quarter (x=0–959, y=540–1079):** Donatello. Its window is positioned and sized to this 960 × 540 area.

## Discord signals

- **💚 Start**
- **🛑 Stop**

Place the corresponding signal in the visible chat so the emoji appears in the scan line; placement and rendering matter because the program does not inspect message contents.

The start action posts a text status message.

A detected stop or expiration of the 15-minute cycle deadline ends the cycle and posts 🛑.

## How it works

1. On launch, Donatello starts scanning Discord for the green start color.
2. On detection, it posts a start status, opens Clash of Clans, waits for the game screen, then finds and opens clan chat.
3. It scans for donation requests, detects the donation dialog, and clicks troop and spell slots. The 15-minute cycle deadline starts before game setup; if setup detection waits are still running when it expires, the cycle finalizes when that wait ends. Stop signals are checked between donation iterations.
4. On a detected stop or 15-minute timeout, it closes the game, posts 🛑 in Discord, waits 5 seconds, and resumes scanning the discord chat.

## Install and run

1. Install Discord desktop and sign in. Open the target communication chat (any chat that only the users who understand this system will use. Avoid cluttering this chat with unrelated messages not relevant for the bot) and keep it visible on the right half of the display.
2. Install Google Play Games for PC, install Clash of Clans from Google Play Games, and launch it once to complete any setup or sign-in prompts.
3. Set the primary display to 1920 × 1080 and arrange the windows as described above.
4. From the repository root, restore and run the project:

   ```powershell
   dotnet restore Donatello.csproj
   dotnet run --project Donatello.csproj
   ```

Donatello begins scanning as soon as its window opens; there is no separate start button. Hold **Ctrl + Shift** to close the app, or close its window to stop automation. Closing cancels the current operation and releases held input.

## Screenshots and videos

Click below to watch a video!
<a href="https://youtu.be/qsW7S7JpZuw">
  <img
    width="954"
    height="999"
    alt="Watch the demo"
    src="https://github.com/user-attachments/assets/56a293e0-74f4-4bb2-af8a-6b093abda6ba"
  />
</a>

