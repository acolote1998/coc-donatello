using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Donatello
{
    public partial class Donatello : Form
    {
        private const uint LeftDown = 0x02;
        private const uint LeftUp = 0x04;
        private const uint InputKeyboard = 1;
        private const uint KeyEventKeyUp = 0x0002;
        private const uint KeyEventUnicode = 0x0004;
        private const ushort VirtualKeyLeftWindows = 0x5B;
        private const ushort VirtualKeyLeft = 0x25;
        private const ushort VirtualKeyUp = 0x26;
        private const ushort VirtualKeyEscape = 0x1B;
        private const ushort VirtualKeyEnter = 0x0D;
        private const int VirtualKeyShift = 0x10;
        private const int VirtualKeyControl = 0x11;
        private const int ShowWindowRestore = 9;

        private static readonly Point DiscordScanPosition = new(1388, 955);
        private static readonly Color DiscordStartColor = Color.FromArgb(116, 171, 86);
        private static readonly Color DiscordStopColor = Color.FromArgb(221, 46, 68);
        private static readonly Color ClashOfClansColor = Color.FromArgb(202, 183, 145);
        private static readonly Color ClanChatColor = Color.FromArgb(202, 183, 145);
        private static readonly Color ClanChatOpenColor = Color.FromArgb(79, 151, 192);
        private static readonly Color DonationModalOpenBackgroundColor = Color.FromArgb(153, 138, 120);
        private static readonly Color DonationModalOpenFallbackColor = Color.FromArgb(231, 231, 231);
        private static readonly int[] TroopSlotsBeforeSpellsOrder = [0, 1, 7, 8];
        private static readonly int[] TroopSlotsAfterSpellsOrder = [2, 3, 4, 5, 6, 9, 10, 11, 12, 13];
        private static readonly int[] SpellSlotsBeforeTroopsOrder = [0, 1, 2];
        private static readonly int[] SpellSlotsAfterTroopsOrder = [3, 4, 5, 6];

        private readonly CancellationTokenSource _automationCancellation = new();
        private readonly HashSet<ushort> _pressedKeys = new();
        private Task? _automationTask;
        private DateTime? _cycleDeadline;
        private bool _leftMouseButtonHeld;
        private bool _isClosing;
        private bool _allowClose;

        private enum DiscordSignal
        {
            None,
            Start,
            Stop
        }

        private enum DonationPassResult
        {
            Completed,
            ModalNotFound,
            StopSignalDetected,
            CycleDeadlineReached
        }

        private enum WaitResult
        {
            Success,
            TimedOut,
            StopSignalDetected
        }

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extraInfo);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint inputCount, Input[] inputs, int inputSize);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr windowHandle, int command);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr windowHandle);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int virtualKey);

        [StructLayout(LayoutKind.Sequential)]
        private struct Input
        {
            public uint Type;
            public InputUnion Union;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)]
            public MouseInput Mouse;

            [FieldOffset(0)]
            public KeyboardInput Keyboard;

            [FieldOffset(0)]
            public HardwareInput Hardware;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MouseInput
        {
            public int X;
            public int Y;
            public uint MouseData;
            public uint Flags;
            public uint Time;
            public UIntPtr ExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KeyboardInput
        {
            public ushort VirtualKey;
            public ushort ScanCode;
            public uint Flags;
            public uint Time;
            public UIntPtr ExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HardwareInput
        {
            public uint Message;
            public ushort ParameterLow;
            public ushort ParameterHigh;
        }

        public Donatello()
        {
            InitializeComponent();
            DoubleBuffered = true;
            TransparencyKey = Color.Magenta;
            Shown += Donatello_Shown;
            FormClosing += Donatello_FormClosing;
            SetModeLabel("Discord scanning");
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using LinearGradientBrush background = new(
                ClientRectangle,
                Color.FromArgb(19, 32, 25),
                Color.FromArgb(55, 78, 42),
                LinearGradientMode.Vertical);
            graphics.FillRectangle(background, ClientRectangle);

            using SolidBrush shadowHill = new(Color.FromArgb(100, 12, 25, 18));
            graphics.FillPolygon(shadowHill, [
                new Point(0, 454), new Point(157, 413), new Point(303, 469),
                new Point(490, 402), new Point(674, 470), new Point(835, 422),
                new Point(960, 459), new Point(960, 540), new Point(0, 540)
            ]);

            using SolidBrush farHill = new(Color.FromArgb(65, 104, 117, 61));
            graphics.FillPolygon(farHill, [
                new Point(0, 500), new Point(135, 459), new Point(288, 510),
                new Point(445, 457), new Point(624, 510), new Point(801, 462),
                new Point(960, 501), new Point(960, 540), new Point(0, 540)
            ]);

            using Pen outerFrame = new(Color.FromArgb(195, 151, 72), 2F);
            using Pen innerFrame = new(Color.FromArgb(105, 190, 157, 94), 1F);
            graphics.DrawRectangle(outerFrame, 8, 8, 943, 523);
            graphics.DrawRectangle(innerFrame, 14, 14, 931, 511);

            DrawCastleEmblem(graphics);

            using Font titleFont = new("Segoe UI", 24F, FontStyle.Bold);
            using Font subtitleFont = new("Segoe UI", 9F, FontStyle.Bold);
            using SolidBrush titleBrush = new(Color.FromArgb(248, 239, 213));
            using SolidBrush goldBrush = new(Color.FromArgb(226, 185, 105));
            graphics.DrawString("DONATELLO", titleFont, titleBrush, 126, 28);
            graphics.DrawString("CLAN DONATION AUTOMATION", subtitleFont, goldBrush, 130, 68);

            using Pen titleRule = new(Color.FromArgb(185, 141, 66), 2F);
            graphics.DrawLine(titleRule, 130, 91, 390, 91);

            Rectangle plaque = new(38, 124, 884, 352);
            using LinearGradientBrush plaqueFill = new(
                plaque,
                Color.FromArgb(48, 65, 43),
                Color.FromArgb(31, 47, 35),
                LinearGradientMode.Vertical);
            using Pen plaqueBorder = new(Color.FromArgb(211, 169, 88), 2F);
            using Pen plaqueInset = new(Color.FromArgb(100, 234, 205, 143), 1F);
            graphics.FillRectangle(plaqueFill, plaque);
            graphics.DrawRectangle(plaqueBorder, plaque);
            graphics.DrawRectangle(plaqueInset, 46, 132, 868, 336);

            using Font captionFont = new("Segoe UI", 10F, FontStyle.Bold);
            using StringFormat centered = new()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            graphics.DrawString("CURRENT MODE", captionFont, goldBrush, new Rectangle(110, 171, 740, 24), centered);
            graphics.DrawString("CYCLE TIMER", captionFont, goldBrush, new Rectangle(110, 316, 740, 24), centered);

            using Pen divider = new(Color.FromArgb(115, 207, 170, 93), 1F);
            graphics.DrawLine(divider, 170, 298, 790, 298);

        }

        private static void DrawCastleEmblem(Graphics graphics)
        {
            Point[] shieldPoints = [
                new Point(82, 25), new Point(111, 35), new Point(108, 64),
                new Point(97, 81), new Point(82, 91), new Point(67, 81),
                new Point(56, 64), new Point(53, 35)
            ];

            using SolidBrush shieldFill = new(Color.FromArgb(141, 91, 44));
            using SolidBrush castleFill = new(Color.FromArgb(246, 221, 159));
            using Pen shieldOutline = new(Color.FromArgb(236, 193, 102), 2F);
            graphics.FillPolygon(shieldFill, shieldPoints);
            graphics.DrawPolygon(shieldOutline, shieldPoints);
            graphics.FillRectangle(castleFill, 68, 49, 28, 24);
            graphics.FillRectangle(castleFill, 65, 43, 9, 14);
            graphics.FillRectangle(castleFill, 78, 37, 9, 14);
            graphics.FillRectangle(castleFill, 91, 43, 9, 14);
            graphics.FillRectangle(shieldFill, 80, 60, 6, 13);
            graphics.FillRectangle(shieldFill, 71, 54, 4, 5);
            graphics.FillRectangle(shieldFill, 89, 54, 4, 5);
        }

        private async void Donatello_Shown(object? sender, EventArgs e)
        {
            _automationTask = RunAutomationAsync(_automationCancellation.Token);

            try
            {
                await _automationTask;
            }
            catch (OperationCanceledException) when (_automationCancellation.IsCancellationRequested)
            {
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    $"La automatización se detuvo: {exception.Message}",
                    "Donatello",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void Donatello_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_allowClose)
            {
                return;
            }

            e.Cancel = true;
            if (_isClosing)
            {
                return;
            }

            _isClosing = true;
            _automationCancellation.Cancel();
            ReleaseInput();

            if (_automationTask is not null)
            {
                try
                {
                    await _automationTask;
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception)
                {
                }
            }

            _automationCancellation.Dispose();
            _allowClose = true;
            Close();
        }

        private async Task RunAutomationAsync(CancellationToken cancellationToken)
        {
            using Bitmap pixel = new(1, 1);
            using Graphics screenCapture = Graphics.FromImage(pixel);
            ColorHelpers colorHelper = new();

            SetModeLabel("Discord scanning");
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                DiscordSignal signal = await ScanDiscordPassAsync(
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);

                if (signal != DiscordSignal.Start)
                {
                    continue;
                }

                _cycleDeadline = DateTime.Now.AddMinutes(15);
                await RunDonationCycleAsync(
                    _cycleDeadline.Value,
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);

                _cycleDeadline = null;
                SetModeLabel("Discord scanning");
                UpdateCountdownLabel();
            }
        }

        private async Task RunDonationCycleAsync(
            DateTime deadline,
            Graphics screenCapture,
            Bitmap pixel,
            ColorHelpers colorHelper,
            CancellationToken cancellationToken)
        {
            SetModeLabel("Donation mode");
            UpdateCountdownLabel();

            WaitResult preparationResult = await PrepareDonationCycleAsync(
                deadline,
                screenCapture,
                pixel,
                colorHelper,
                cancellationToken);
            if (preparationResult == WaitResult.StopSignalDetected)
            {
                SetModeLabel("Donation mode");
                await FinalizeDonationCycleAsync(cancellationToken);
                return;
            }

            if (preparationResult == WaitResult.TimedOut)
            {
                if (DateTime.Now >= deadline)
                {
                    SetModeLabel("Donation mode");
                    await FinalizeDonationCycleAsync(cancellationToken);
                }

                return;
            }

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (DateTime.Now >= deadline)
                {
                    await FinalizeDonationCycleAsync(cancellationToken);
                    return;
                }

                DonationPassResult passResult = await RunDonationPassAsync(
                    deadline,
                    colorHelper,
                    screenCapture,
                    pixel,
                    cancellationToken);

                if (passResult == DonationPassResult.ModalNotFound)
                {
                    await FocusDiscordAsync(cancellationToken);
                    return;
                }

                if (passResult == DonationPassResult.StopSignalDetected)
                {
                    SetModeLabel("Donation mode");
                    await FinalizeDonationCycleAsync(cancellationToken);
                    return;
                }

                if (passResult == DonationPassResult.CycleDeadlineReached)
                {
                    SetModeLabel("Donation mode");
                    await FinalizeDonationCycleAsync(cancellationToken);
                    return;
                }

                DiscordSignal signal = DiscordSignal.None;
                while (DateTime.Now < deadline && signal == DiscordSignal.None)
                {
                    signal = await ScanDiscordPassAsync(
                        screenCapture,
                        pixel,
                        colorHelper,
                        cancellationToken);
                }

                if (DateTime.Now >= deadline || signal == DiscordSignal.Stop)
                {
                    SetModeLabel("Donation mode");
                    await FinalizeDonationCycleAsync(cancellationToken);
                    return;
                }

                if (signal == DiscordSignal.Start)
                {
                    SetModeLabel("Donation mode");
                    continue;
                }
            }
        }

        private async Task<DiscordSignal> ScanDiscordPassAsync(
            Graphics screenCapture,
            Bitmap pixel,
            ColorHelpers colorHelper,
            CancellationToken cancellationToken)
        {
            for (int y = DiscordScanPosition.Y; y >= 70; y--)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if ((GetAsyncKeyState(VirtualKeyControl) & 0x8000) != 0
                    && (GetAsyncKeyState(VirtualKeyShift) & 0x8000) != 0)
                {
                    Environment.Exit(0);
                }

                Point position = new(DiscordScanPosition.X, y);
                Cursor.Position = position;
                Color currentColor = CapturePixel(screenCapture, pixel, position);

                if (colorHelper.IsWithinTolerance(currentColor, DiscordStartColor, 15))
                {
                    Cursor.Position = DiscordScanPosition;
                    return DiscordSignal.Start;
                }

                if (colorHelper.IsWithinTolerance(currentColor, DiscordStopColor, 15))
                {
                    Cursor.Position = DiscordScanPosition;
                    return DiscordSignal.Stop;
                }

                UpdateCountdownLabel();
                await Task.Delay(1, cancellationToken);
            }

            Cursor.Position = DiscordScanPosition;
            return DiscordSignal.None;
        }

        private async Task<WaitResult> PrepareDonationCycleAsync(
            DateTime deadline,
            Graphics screenCapture,
            Bitmap pixel,
            ColorHelpers colorHelper,
            CancellationToken cancellationToken)
        {
            ClickAt(new Point(1374, 992));
            await Task.Delay(150, cancellationToken);
            SendUnicodeText($"STARTING - DONATING UNTIL {deadline:HH:mm}");
            await Task.Delay(300, cancellationToken);
            TapKey(VirtualKeyEnter);
            await Task.Delay(500, cancellationToken);
            SendUnicodeText("💚");
            TapKey(VirtualKeyEnter);
            await Task.Delay(500, cancellationToken);

            TapKey(VirtualKeyLeftWindows);
            await Task.Delay(300, cancellationToken);
            SendUnicodeText("clash of clans");
            await Task.Delay(400, cancellationToken);
            TapKey(VirtualKeyEnter);

            WaitResult waitResult = await WaitForPixelAsync(
                    new Point(386, 255),
                    ClashOfClansColor,
                    TimeSpan.FromMinutes(10),
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);
            if (waitResult == WaitResult.StopSignalDetected)
            {
                return waitResult;
            }

            if (waitResult == WaitResult.TimedOut)
            {
                MessageBox.Show(
                    this,
                    "no se pudo detectar clash of clans corriendo",
                    "Donatello",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                await FocusDiscordAsync(cancellationToken);
                return WaitResult.TimedOut;
            }

            PressKeyDown(VirtualKeyLeftWindows);
            try
            {
                await Task.Delay(500, cancellationToken);
                TapKey(VirtualKeyLeft);
                await Task.Delay(500, cancellationToken);
                TapKey(VirtualKeyUp);
                await Task.Delay(500, cancellationToken);
            }
            finally
            {
                ReleaseKey(VirtualKeyLeftWindows);
            }

            await Task.Delay(500, cancellationToken);
            TapKey(VirtualKeyEscape);
            await Task.Delay(500, cancellationToken);

            waitResult = await WaitForClanChatAsync(
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);
            if (waitResult == WaitResult.StopSignalDetected)
            {
                return waitResult;
            }

            if (waitResult == WaitResult.TimedOut)
            {
                MessageBox.Show(
                    this,
                    "no se encontro el chat del clan",
                    "Donatello",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                await FocusDiscordAsync(cancellationToken);
                return WaitResult.TimedOut;
            }

            ClickAt(new Point(23, 296));

            waitResult = await WaitForPixelAsync(
                    new Point(28, 56),
                    ClanChatOpenColor,
                    TimeSpan.FromMinutes(5),
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);
            if (waitResult != WaitResult.Success)
            {
                if (waitResult == WaitResult.StopSignalDetected)
                {
                    return waitResult;
                }

                MessageBox.Show(
                    this,
                    "no se pudo verificar que el chat de clan haya abierto",
                    "Donatello",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                await FocusDiscordAsync(cancellationToken);
                return WaitResult.TimedOut;
            }

            return WaitResult.Success;
        }

        private async Task<WaitResult> WaitForClanChatAsync(
            Graphics screenCapture,
            Bitmap pixel,
            ColorHelpers colorHelper,
            CancellationToken cancellationToken)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            TimeSpan timeout = TimeSpan.FromMinutes(5);
            TimeSpan retryDelay = TimeSpan.FromMilliseconds(200);
            Point clanChatPixel = new(23, 296);
            while (stopwatch.Elapsed < timeout)
            {
                cancellationToken.ThrowIfCancellationRequested();
                UpdateCountdownLabel();
                Color currentColor = CapturePixel(screenCapture, pixel, clanChatPixel);
                DiscordSignal signal = await ScanDiscordPassAsync(
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);
                if (signal == DiscordSignal.Stop)
                {
                    return WaitResult.StopSignalDetected;
                }

                if (colorHelper.IsWithinTolerance(currentColor, ClanChatColor, 15))
                {
                    return WaitResult.Success;
                }

                if (stopwatch.Elapsed + retryDelay + retryDelay > timeout)
                {
                    DiscordSignal finalSignal = await ScanDiscordPassAsync(
                        screenCapture,
                        pixel,
                        colorHelper,
                        cancellationToken);
                    return finalSignal == DiscordSignal.Stop
                        ? WaitResult.StopSignalDetected
                        : WaitResult.TimedOut;
                }

                await Task.Delay(retryDelay, cancellationToken);
                ClickAt(new Point(839, 372));
                await Task.Delay(retryDelay, cancellationToken);
            }

            DiscordSignal timeoutSignal = await ScanDiscordPassAsync(
                screenCapture,
                pixel,
                colorHelper,
                cancellationToken);
            return timeoutSignal == DiscordSignal.Stop
                ? WaitResult.StopSignalDetected
                : WaitResult.TimedOut;
        }

        private async Task<WaitResult> WaitForPixelAsync(
            Point position,
            Color targetColor,
            TimeSpan timeout,
            Graphics screenCapture,
            Bitmap pixel,
            ColorHelpers colorHelper,
            CancellationToken cancellationToken)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (stopwatch.Elapsed < timeout)
            {
                cancellationToken.ThrowIfCancellationRequested();
                UpdateCountdownLabel();
                Color currentColor = CapturePixel(screenCapture, pixel, position);
                DiscordSignal signal = await ScanDiscordPassAsync(
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);
                if (signal == DiscordSignal.Stop)
                {
                    return WaitResult.StopSignalDetected;
                }

                if (colorHelper.IsWithinTolerance(currentColor, targetColor, 15))
                {
                    return WaitResult.Success;
                }

                await Task.Delay(200, cancellationToken);
            }

            DiscordSignal timeoutSignal = await ScanDiscordPassAsync(
                screenCapture,
                pixel,
                colorHelper,
                cancellationToken);
            return timeoutSignal == DiscordSignal.Stop
                ? WaitResult.StopSignalDetected
                : WaitResult.TimedOut;
        }

        private async Task<DonationPassResult> RunDonationPassAsync(
            DateTime deadline,
            ColorHelpers colorHelper,
            Graphics screenCapture,
            Bitmap pixel,
            CancellationToken cancellationToken)
        {
            bool donationButtonFound = false;
            while (!donationButtonFound && DateTime.Now < deadline)
            {
                for (int y = 74; y <= 465; y++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (DateTime.Now >= deadline)
                    {
                        break;
                    }

                    UpdateCountdownLabel();
                    Point donationButtonPixel = new(218, y);
                    Cursor.Position = donationButtonPixel;
                    Color currentPixelColor = CapturePixel(screenCapture, pixel, donationButtonPixel);

                    if (colorHelper.isToleratedGreenDonationColorValue("red", currentPixelColor.R)
                        && colorHelper.isToleratedGreenDonationColorValue("green", currentPixelColor.G)
                        && colorHelper.isToleratedGreenDonationColorValue("blue", currentPixelColor.B))
                    {
                        ClickMouse();
                        donationButtonFound = true;
                        break;
                    }

                    await Task.Delay(1, cancellationToken);
                }

                if (!donationButtonFound && DateTime.Now < deadline)
                {
                    DiscordSignal signal = await ScanDiscordPassAsync(
                        screenCapture,
                        pixel,
                        colorHelper,
                        cancellationToken);
                    if (signal == DiscordSignal.Stop)
                    {
                        return DonationPassResult.StopSignalDetected;
                    }
                }
            }

            if (!donationButtonFound)
            {
                return DonationPassResult.CycleDeadlineReached;
            }

            Point? modalReferencePixel = null;
            for (int y = 35; y < 505; y++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                UpdateCountdownLabel();
                Point potentialModalReferencePixel = new(512, y);
                Cursor.Position = potentialModalReferencePixel;
                Color currentPixelColor = CapturePixel(screenCapture, pixel, potentialModalReferencePixel);

                if (!IsDonationModalColor(colorHelper, currentPixelColor))
                {
                    await Task.Delay(1, cancellationToken);
                    continue;
                }

                modalReferencePixel = potentialModalReferencePixel;
                break;
            }

            if (modalReferencePixel is not Point referencePixel)
            {
                MessageBox.Show(
                    this,
                    "Scan detenido: no se detectó el Donation Modal.",
                    "Donatello",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return DonationPassResult.ModalNotFound;
            }

            int troopRowY = referencePixel.Y + 80;
            Point activeModalReferencePixel = referencePixel;
            Point[] troopSlots = new Point[14];
            for (int slotIndex = 0; slotIndex < troopSlots.Length; slotIndex++)
            {
                int column = slotIndex % 7;
                int row = slotIndex / 7;
                troopSlots[slotIndex] = new Point(321 + column * 53, troopRowY + row * 64);
            }

            int spellRowY = referencePixel.Y + 236;
            Point[] spellSlots = new Point[7];
            for (int slotIndex = 0; slotIndex < spellSlots.Length; slotIndex++)
            {
                spellSlots[slotIndex] = new Point(321 + slotIndex * 51, spellRowY);
            }

            bool isDonationModalOpen = true;
            bool hasTroopPage = true;
            bool hasSpellPage = true;
            int troopScrollCount = 0;
            int spellScrollCount = 0;
            while (isDonationModalOpen && (hasTroopPage || hasSpellPage))
            {
                for (int flow = 0; flow < 3 && isDonationModalOpen; flow++)
                {
                    if (hasTroopPage)
                    {
                        var result = await DonateSlotsAsync(
                            troopSlots,
                            TroopSlotsBeforeSpellsOrder,
                            5,
                            activeModalReferencePixel,
                            colorHelper,
                            screenCapture,
                            pixel,
                            cancellationToken);
                        isDonationModalOpen = result.IsOpen;
                        activeModalReferencePixel = result.ModalReferencePixel;
                        if (result.StopSignalDetected)
                        {
                            return DonationPassResult.StopSignalDetected;
                        }
                    }

                    if (isDonationModalOpen && hasSpellPage)
                    {
                        var result = await DonateSlotsAsync(
                            spellSlots,
                            SpellSlotsBeforeTroopsOrder,
                            2,
                            activeModalReferencePixel,
                            colorHelper,
                            screenCapture,
                            pixel,
                            cancellationToken);
                        isDonationModalOpen = result.IsOpen;
                        activeModalReferencePixel = result.ModalReferencePixel;
                        if (result.StopSignalDetected)
                        {
                            return DonationPassResult.StopSignalDetected;
                        }
                    }
                }

                for (int flow = 0; flow < 3 && isDonationModalOpen && (hasTroopPage || hasSpellPage); flow++)
                {
                    if (hasTroopPage)
                    {
                        var result = await DonateSlotsAsync(
                            troopSlots,
                            TroopSlotsAfterSpellsOrder,
                            5,
                            activeModalReferencePixel,
                            colorHelper,
                            screenCapture,
                            pixel,
                            cancellationToken);
                        isDonationModalOpen = result.IsOpen;
                        activeModalReferencePixel = result.ModalReferencePixel;
                        if (result.StopSignalDetected)
                        {
                            return DonationPassResult.StopSignalDetected;
                        }
                    }

                    if (isDonationModalOpen && hasSpellPage)
                    {
                        var result = await DonateSlotsAsync(
                            spellSlots,
                            SpellSlotsAfterTroopsOrder,
                            2,
                            activeModalReferencePixel,
                            colorHelper,
                            screenCapture,
                            pixel,
                            cancellationToken);
                        isDonationModalOpen = result.IsOpen;
                        activeModalReferencePixel = result.ModalReferencePixel;
                        if (result.StopSignalDetected)
                        {
                            return DonationPassResult.StopSignalDetected;
                        }
                    }
                }

                if (!isDonationModalOpen)
                {
                    break;
                }

                if (hasTroopPage)
                {
                    if (troopScrollCount < 5)
                    {
                        Cursor.Position = troopSlots[^1];
                        await DragAsync(365, "left", cancellationToken);
                        await Task.Delay(200, cancellationToken);
                        troopScrollCount++;
                    }
                    else
                    {
                        hasTroopPage = false;
                    }
                }

                if (hasSpellPage)
                {
                    if (spellScrollCount < 3)
                    {
                        Cursor.Position = spellSlots[^1];
                        await DragAsync(365, "left", cancellationToken);
                        await Task.Delay(200, cancellationToken);
                        spellScrollCount++;
                    }
                    else
                    {
                        hasSpellPage = false;
                    }
                }
            }

            return DonationPassResult.Completed;
        }

        private async Task<(bool IsOpen, Point ModalReferencePixel, bool StopSignalDetected)> DonateSlotsAsync(
            Point[] troopSlots,
            int[] slotOrder,
            int attemptsPerSlot,
            Point modalReferencePixel,
            ColorHelpers colorHelper,
            Graphics screenCapture,
            Bitmap pixel,
            CancellationToken cancellationToken)
        {
            Point activeModalReferencePixel = modalReferencePixel;
            foreach (int slotIndex in slotOrder)
            {
                Point troopSlot = troopSlots[slotIndex];
                for (int attempt = 0; attempt < attemptsPerSlot; attempt++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    UpdateCountdownLabel();
                    Cursor.Position = troopSlot;
                    await Task.Delay(200, cancellationToken);
                    ClickMouse();

                    Cursor.Position = activeModalReferencePixel;
                    Color currentModalPixelColor = CapturePixel(screenCapture, pixel, activeModalReferencePixel);

                    if (!IsDonationModalColor(colorHelper, currentModalPixelColor))
                    {
                        await Task.Delay(500, cancellationToken);
                        currentModalPixelColor = CapturePixel(screenCapture, pixel, activeModalReferencePixel);

                        if (!IsDonationModalColor(colorHelper, currentModalPixelColor)
                            && !IsDonationModalStillOpen(
                                activeModalReferencePixel,
                                colorHelper,
                                screenCapture,
                                pixel))
                        {
                            DiscordSignal modalClosedSignal = await ScanDiscordPassAsync(
                                screenCapture,
                                pixel,
                                colorHelper,
                                cancellationToken);
                            return (false, activeModalReferencePixel, modalClosedSignal == DiscordSignal.Stop);
                        }
                    }
                }

                DiscordSignal slotSignal = await ScanDiscordPassAsync(
                    screenCapture,
                    pixel,
                    colorHelper,
                    cancellationToken);
                if (slotSignal == DiscordSignal.Stop)
                {
                    return (true, activeModalReferencePixel, true);
                }
            }

            return (true, activeModalReferencePixel, false);
        }

        private async Task DragAsync(int pixels, string direction, CancellationToken cancellationToken)
        {
            int startX = Cursor.Position.X;
            int startY = Cursor.Position.Y;
            int endX = startX;
            int endY = startY;

            switch (direction.ToLowerInvariant())
            {
                case "up": endY -= pixels; break;
                case "down": endY += pixels; break;
                case "left": endX -= pixels; break;
                case "right": endX += pixels; break;
                default: return;
            }

            SetLeftMouseButton(true);
            try
            {
                for (int step = 1; step <= 60; step++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    UpdateCountdownLabel();
                    int currentX = startX + (endX - startX) * step / 60;
                    int currentY = startY + (endY - startY) * step / 60;
                    Cursor.Position = new Point(currentX, currentY);
                    await Task.Delay(10, cancellationToken);
                }

                await Task.Delay(150, cancellationToken);
            }
            finally
            {
                SetLeftMouseButton(false);
            }
        }

        private async Task FinalizeDonationCycleAsync(CancellationToken cancellationToken)
        {
            ClickAt(new Point(936, 17));
            await Task.Delay(500, cancellationToken);
            ClickAt(new Point(1421, 992));
            await Task.Delay(150, cancellationToken);
            SendUnicodeText("🛑");
            TapKey(VirtualKeyEnter);
            await Task.Delay(5000, cancellationToken);
        }

        private static bool IsDonationModalStillOpen(
            Point modalReferencePixel,
            ColorHelpers colorHelper,
            Graphics screenCapture,
            Bitmap pixel)
        {
            Color modalColor = CapturePixel(screenCapture, pixel, modalReferencePixel);
            if (IsDonationModalColor(colorHelper, modalColor))
            {
                return true;
            }

            Point backgroundPixel = new(modalReferencePixel.X - 27, modalReferencePixel.Y - 12);
            Color backgroundColor = CapturePixel(screenCapture, pixel, backgroundPixel);
            if (colorHelper.IsWithinTolerance(backgroundColor, DonationModalOpenBackgroundColor, 15))
            {
                return true;
            }

            Point fallbackPixel = new(modalReferencePixel.X, modalReferencePixel.Y + 186);
            Color fallbackColor = CapturePixel(screenCapture, pixel, fallbackPixel);
            return colorHelper.IsWithinTolerance(fallbackColor, DonationModalOpenFallbackColor, 15);
        }

        private static bool IsDonationModalColor(ColorHelpers colorHelper, Color color)
        {
            return colorHelper.isToleratedElixirDropModalColor("red", color.R)
                && colorHelper.isToleratedElixirDropModalColor("green", color.G)
                && colorHelper.isToleratedElixirDropModalColor("blue", color.B);
        }

        private static Color CapturePixel(Graphics screenCapture, Bitmap pixel, Point location)
        {
            screenCapture.CopyFromScreen(location, Point.Empty, new Size(1, 1));
            return pixel.GetPixel(0, 0);
        }

        private void ClickAt(Point position)
        {
            Cursor.Position = position;
            ClickMouse();
        }

        private void ClickMouse()
        {
            SetLeftMouseButton(true);
            SetLeftMouseButton(false);
        }

        private void SetLeftMouseButton(bool isDown)
        {
            if (_leftMouseButtonHeld == isDown)
            {
                return;
            }

            mouse_event(isDown ? LeftDown : LeftUp, 0, 0, 0, UIntPtr.Zero);
            _leftMouseButtonHeld = isDown;
        }

        private void TapKey(ushort virtualKey)
        {
            PressKeyDown(virtualKey);
            ReleaseKey(virtualKey);
        }

        private void PressKeyDown(ushort virtualKey)
        {
            SendKeyboardInput(virtualKey, 0, 0);
            _pressedKeys.Add(virtualKey);
        }

        private void ReleaseKey(ushort virtualKey)
        {
            if (!_pressedKeys.Contains(virtualKey))
            {
                return;
            }

            SendKeyboardInput(virtualKey, 0, KeyEventKeyUp);
            _pressedKeys.Remove(virtualKey);
        }

        private static void SendUnicodeText(string text)
        {
            foreach (char character in text)
            {
                SendKeyboardInput(0, character, KeyEventUnicode);
                SendKeyboardInput(0, character, KeyEventUnicode | KeyEventKeyUp);
            }
        }

        private static void SendKeyboardInput(ushort virtualKey, ushort scanCode, uint flags)
        {
            Input input = new()
            {
                Type = InputKeyboard,
                Union = new InputUnion
                {
                    Keyboard = new KeyboardInput
                    {
                        VirtualKey = virtualKey,
                        ScanCode = scanCode,
                        Flags = flags
                    }
                }
            };

            Input[] inputs = [input];
            if (SendInput(1, inputs, Marshal.SizeOf<Input>()) != 1)
            {
                throw new InvalidOperationException("No se pudo enviar una tecla al sistema.");
            }
        }

        private void ReleaseInput()
        {
            if (_leftMouseButtonHeld)
            {
                try
                {
                    SetLeftMouseButton(false);
                }
                catch (Exception)
                {
                }
            }

            foreach (ushort virtualKey in _pressedKeys)
            {
                try
                {
                    SendKeyboardInput(virtualKey, 0, KeyEventKeyUp);
                }
                catch (Exception)
                {
                }
            }

            _pressedKeys.Clear();
        }

        private static async Task FocusDiscordAsync(CancellationToken cancellationToken)
        {
            IntPtr discordWindow = IntPtr.Zero;
            foreach (Process process in Process.GetProcessesByName("Discord"))
            {
                using (process)
                {
                    discordWindow = process.MainWindowHandle;
                    if (discordWindow != IntPtr.Zero)
                    {
                        break;
                    }
                }
            }

            if (discordWindow == IntPtr.Zero)
            {
                throw new InvalidOperationException("No se encontró una ventana de Discord para reanudar el escaneo.");
            }

            ShowWindow(discordWindow, ShowWindowRestore);
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (stopwatch.Elapsed < TimeSpan.FromSeconds(5))
            {
                cancellationToken.ThrowIfCancellationRequested();
                SetForegroundWindow(discordWindow);
                if (GetForegroundWindow() == discordWindow)
                {
                    return;
                }

                await Task.Delay(100, cancellationToken);
            }

            throw new InvalidOperationException("No se pudo activar Discord para reanudar el escaneo.");
        }

        private void SetModeLabel(string mode)
        {
            lblMode.Text = mode;
            lblMode.ForeColor = mode == "Donation mode"
                ? Color.FromArgb(255, 211, 115)
                : Color.FromArgb(248, 241, 220);
            UpdateCountdownLabel();
        }

        private void UpdateCountdownLabel()
        {
            string text;
            if (_cycleDeadline is DateTime deadline)
            {
                TimeSpan remaining = deadline - DateTime.Now;
                if (remaining < TimeSpan.Zero)
                {
                    remaining = TimeSpan.Zero;
                }

                text = $"Cycle timer: {remaining:mm\\:ss}";
            }
            else
            {
                text = "Cycle timer: --:--";
            }

            if (lblCountdown.Text != text)
            {
                lblCountdown.Text = text;
            }
        }
    }
}
