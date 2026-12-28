using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text.RegularExpressions;
using GTA;
using NativeUI;
using NativeUI.Internal;
using Font = GTA.UI.Font;

/// <summary>Stands in for the game: keys are pressed by the tests and drawing goes to a picture.</summary>
internal sealed class FakeGame : IBackend, IDisposable
{
    public float ScreenWidth { get; set; } = 1920f;
    public PointF Safezone { get; set; } = new PointF(48f, 27f);
    public int Time { get; set; }
    public bool UsingGamepad { get; set; }
    public PointF Cursor { get; set; } = new PointF(1000f, 1000f);

    public readonly HashSet<Control> Down = new HashSet<Control>();
    public readonly HashSet<Control> New = new HashSet<Control>();
    public readonly List<string> Sounds = new List<string>();
    public readonly List<string> Texts = new List<string>();
    public readonly List<RectangleF> TextBoxes = new List<RectangleF>();
    public int Disabled, ButtonUpdates;
    public float Turned;
    public Graphics Picture;
    private readonly Bitmap _scratch = new Bitmap(1, 1);
    private readonly Graphics _measure;

    public FakeGame() => _measure = Graphics.FromImage(_scratch);
    public void Dispose() { _measure.Dispose(); _scratch.Dispose(); }

    public void Rect(float x, float y, float w, float h, Color c)
    {
        if (w < 0 || h < 0 || float.IsNaN(x + y + w + h)) throw new Exception("bad rectangle");
        using (var b = new SolidBrush(c)) Picture?.FillRectangle(b, x, y, w, h);
    }

    // Approximate shapes: the real textures belong to the game.
    public void Sprite(string dict, string name, float x, float y, float w, float h, float heading, Color c)
    {
        if (Picture == null || w <= 0 || h <= 0) return;
        var r = new RectangleF(x, y, w, h);
        switch (name)
        {
            case "interaction_bgd":
                using (var b = new LinearGradientBrush(r, Color.FromArgb(60, 105, 175), Color.FromArgb(12, 28, 66), 25f)) Picture.FillRectangle(b, r);
                break;
            case "gradient_bgd": Rect(x, y, w, h, Color.FromArgb(205, 0, 0, 0)); break;
            case "gradient_nav": Rect(x, y, w, h, Color.FromArgb(240, 245, 245, 245)); break;
            case "arrowleft": Triangle(c, x + w * .62f, y + h * .28f, x + w * .62f, y + h * .72f, x + w * .36f, y + h * .5f); break;
            case "arrowright": Triangle(c, x + w * .38f, y + h * .28f, x + w * .38f, y + h * .72f, x + w * .64f, y + h * .5f); break;
            case "shop_arrows_upanddown":
                Triangle(c, x + w * .38f, y + h * .44f, x + w * .62f, y + h * .44f, x + w * .5f, y + h * .27f);
                Triangle(c, x + w * .38f, y + h * .56f, x + w * .62f, y + h * .56f, x + w * .5f, y + h * .73f);
                break;
            default:
                Color ink = name.EndsWith("b") && name.StartsWith("shop_box") ? Color.Black : c;
                using (var p = new Pen(ink, 2.5f))
                {
                    if (name.StartsWith("shop_box"))
                    {
                        Picture.DrawRectangle(p, x + w * .28f, y + h * .28f, w * .44f, h * .44f);
                        if (name.Contains("tick")) Picture.DrawLines(p, new[] { new PointF(x + w * .36f, y + h * .5f), new PointF(x + w * .46f, y + h * .62f), new PointF(x + w * .65f, y + h * .37f) });
                    }
                    else Picture.DrawEllipse(p, x + w * .28f, y + h * .28f, w * .44f, h * .44f);
                }
                break;
        }
    }
    private void Triangle(Color c, params float[] p)
    {
        using (var b = new SolidBrush(c)) Picture.FillPolygon(b, new[] { new PointF(p[0], p[1]), new PointF(p[2], p[3]), new PointF(p[4], p[5]) });
    }
    public void Image(string path, float x, float y, float w, float h, Color color) => Rect(x, y, w, h, Color.DarkSlateBlue);

    private static readonly Dictionary<string, System.Drawing.Font> Fonts = new Dictionary<string, System.Drawing.Font>();
    private static System.Drawing.Font FontFor(Font font, float scale)
    {
        string key = font + "|" + scale;
        if (!Fonts.TryGetValue(key, out System.Drawing.Font f))
            Fonts[key] = f = new System.Drawing.Font(font == Font.HouseScript ? "Segoe Script" : "Segoe UI", scale * (font == Font.HouseScript ? 46f : 56f), FontStyle.Regular, GraphicsUnit.Pixel);
        return f;
    }
    private static string Plain(string text) => Regex.Replace(text ?? "", "~[^~]*~", "");
    private float Width(string plain, Font font, float scale) => _measure.MeasureString(plain + "|", FontFor(font, scale), 100000, StringFormat.GenericTypographic).Width - _measure.MeasureString("|", FontFor(font, scale), 100000, StringFormat.GenericTypographic).Width;
    public float TextWidth(string text, Font font, float scale) => Width(Plain(text), font, scale);

    private List<string> Lines(string text, Font font, float scale, float wrap)
    {
        var lines = new List<string>();
        string line = "";
        foreach (string word in Plain(text).Split(' '))
        {
            string next = line.Length == 0 ? word : line + " " + word;
            if (wrap > 0 && line.Length > 0 && Width(next, font, scale) > wrap) { lines.Add(line); next = word; }
            line = next;
        }
        lines.Add(line);
        return lines;
    }
    public int LineCount(string text, Font font, float scale, float wrap) => Lines(text, font, scale, wrap).Count;

    public void Text(string text, float x, float y, Font font, float scale, Color color, UIResText.Alignment alignment, bool shadow, bool outline, float wrap)
    {
        if (string.IsNullOrEmpty(text)) return;
        Texts.Add(text);
        foreach (string line in Lines(text, font, scale, wrap))
        {
            float w = Width(line, font, scale), left = alignment == UIResText.Alignment.Left ? x : alignment == UIResText.Alignment.Right ? x - w : x - w / 2f;
            TextBoxes.Add(new RectangleF(left, y, w, 25f));
            if (Picture != null)
                using (var b = new SolidBrush(color)) Picture.DrawString(line, FontFor(font, scale), b, left, y, StringFormat.GenericTypographic);
            y += 25f;
        }
    }

    public bool JustPressed(Control control) => New.Contains(control);
    public bool Pressed(Control control) => Down.Contains(control);
    public string LastControls;
    public void DisableControls() { Disabled++; LastControls = "blocked"; }
    public void BlockPhone() { }
    public void ShowCursor() => LastControls = "cursor";
    public void TurnCamera(float degrees) => Turned += degrees;
    public void Sound(string name, string set) => Sounds.Add(name);
    public string ButtonIcon(Control control) => control.ToString();
    public string Localized(string label) => label == "HUD_INPUT2" ? "Select" : "Back";
    public void DrawButtons(List<ButtonHint> buttons, bool changed)
    {
        if (changed) ButtonUpdates++;
        if (Picture == null) return;
        float right = ScreenWidth - 50f;
        foreach (ButtonHint b in buttons)
        {
            float w = Width(b.Text, Font.ChaletLondon, .35f) + 50f;
            right -= w;
            Rect(right, 1010f, w - 4f, 34f, Color.FromArgb(200, 0, 0, 0));
            Text(b.Text, right + 8f, 1013f, Font.ChaletLondon, .33f, Color.White, UIResText.Alignment.Left, false, false, 0);
        }
    }
}
