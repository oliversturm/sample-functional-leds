using System;

namespace sample_functional_leds;

public enum LedModes
{
    SimpleLamp,
    OnlyW1W2,
    Red,
    Green,
    Blue,
    Palette,
    Off
}

public readonly struct Color
{
    public byte R { get; }
    public byte G { get; }
    public byte B { get; }

    public Color(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    public static readonly Color Black = new Color(0, 0, 0);
}

public sealed class WhiteLed
{
    public int Brightness { get; private set; }

    public void SetBrightness(int value)
    {
        Brightness = Math.Clamp(value, 0, 255);
    }
}

public sealed class RgbLed
{
    public Color Current { get; private set; } = Color.Black;

    public void SetColor(Color color)
    {
        Current = color;
    }
}

public sealed class LedController
{
    // Basic scaffolding to illustrate existing code sample
    private LedModes mode;
    private int r;
    private int g;
    private int b;
    private int whiteLevel;

    private readonly WhiteLed ledW1 = new WhiteLed();
    private readonly WhiteLed ledW2 = new WhiteLed();
    private readonly RgbLed rgb1 = new RgbLed();
    private readonly RgbLed rgb2 = new RgbLed();

    public LedController(LedModes initialMode = LedModes.Off)
    {
        mode = initialMode;
    }

    private void ApplyModeSideEffects()
    {
        Action effect = mode switch
        {
            LedModes.SimpleLamp => () => { r = 255; g = 255; b = 255; whiteLevel = 1; },
            LedModes.OnlyW1W2 => () => { r = g = b = 0; whiteLevel = 1; },
            LedModes.Red => () => { r = 255; g = 0; b = 0; whiteLevel = 0; },
            LedModes.Green => () => { r = 0; g = 255; b = 0; whiteLevel = 0; },
            LedModes.Blue => () => { r = 0; g = 0; b = 255; whiteLevel = 0; },
            LedModes.Palette => () => { r = 255; g = 0; b = 120; whiteLevel = 0; },
            LedModes.Off => () =>
            {
                r = 0; g = 0; b = 0; whiteLevel = 0;
                ledW1.SetBrightness(0);
                ledW2.SetBrightness(0);
                rgb1.SetColor(Color.Black);
                rgb2.SetColor(Color.Black);
            },
            _ => () => { }
        };
        effect();
    }

    public void SetMode(LedModes newMode)
    {
        mode = newMode;
        ApplyModeSideEffects();
    }

    public (int r, int g, int b, int white) GetState() => (r, g, b, whiteLevel);

    public (WhiteLed w1, WhiteLed w2, RgbLed rgb1, RgbLed rgb2) GetDevices() => (ledW1, ledW2, rgb1, rgb2);

    // Alternative variant to show precomputed lookup structure 
    private Action<LedModes> CreateApplyModeSideEffects()
    {
        var lookup = new Dictionary<LedModes, Action>
        {
            {LedModes.SimpleLamp, () => { r = 255; g = 255; b = 255; whiteLevel = 1; }},
            {LedModes.OnlyW1W2, () => { r = g = b = 0; whiteLevel = 1; }},
            {LedModes.Red, () => { r = 255; g = 0; b = 0; whiteLevel = 0; }},
            {LedModes.Green, () => { r = 0; g = 255; b = 0; whiteLevel = 0; }},
            {LedModes.Blue, () => { r = 0; g = 0; b = 255; whiteLevel = 0; }},
            {LedModes.Palette, () => { r = 255; g = 0; b = 120; whiteLevel = 0; }},
            {LedModes.Off, () =>
            {
                r = 0; g = 0; b = 0; whiteLevel = 0;
                ledW1.SetBrightness(0);
                ledW2.SetBrightness(0);
                rgb1.SetColor(Color.Black);
                rgb2.SetColor(Color.Black);
            }},
            {LedModes.Off, () => { }},
        };
        return ledMode => lookup[ledMode]();
    }

    // Must create lookup on demand, initializer is not accessible because
    // it's not static
    private Action<LedModes>? applyModeSideEffectsGenerated;
    Action<LedModes> ApplyModeSideEffectsLookup => 
        applyModeSideEffectsGenerated ??= CreateApplyModeSideEffects();

    // Sample call
    void SwitchMyLEDsUsingPrecomputedLookup() {
        ApplyModeSideEffectsLookup(LedModes.Red);
    }
}
