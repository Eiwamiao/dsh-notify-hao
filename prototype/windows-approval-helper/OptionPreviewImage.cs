using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Text;

namespace DshNotifyNativePrototype;

/// <summary>
/// Draws the read-only option preview as rounded cards. Returns the PNG path.
///
/// The body text is rendered by the toast above this image. Its estimated line
/// count reduces the image budget: a longer question leaves less vertical space
/// for options. If only half of the first card fits, that half is still drawn.
/// </summary>
internal static class OptionPreviewImage
{
    private const int Width = 640;
    private const int MaxHeight = 190;
    private const int BodyLineHeight = 28;
    private const int MaxBodyLines = 4;
    private const double BodyCharsPerLine = 22.0;
    private const int Gap = 7;
    private const int Pad = 10;
    private const int Left = 12;
    private const int InnerLeft = 16;
    private const int BadgeSize = 28;
    private const int RightPad = 14;
    private const int MaxTextLines = 2;

    public static string Render(string[] choices, string body, string directory)
    {
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "question-preview-" + Environment.ProcessId + ".png");
        using var font = CreateFont(20f);
        using var badgeFont = CreateFont(16f, FontStyle.Bold);
        using var measureBitmap = new Bitmap(1, 1);
        using var measure = Graphics.FromImage(measureBitmap);
        measure.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        var lineHeight = (int)Math.Ceiling(font.GetHeight(measure));
        var badgeLeft = Left + InnerLeft;
        var textLeft = badgeLeft + BadgeSize + 10;
        var textWidth = Width - textLeft - RightPad;
        var wrapped = choices
            .Select(choice => WrapLines(measure, choice.Trim(), font, textWidth, MaxTextLines))
            .ToList();
        var heights = wrapped.Select(lines => Pad * 2 + lines.Count * lineHeight).ToList();
        var fullHeight = heights.Sum() + Gap * Math.Max(0, heights.Count - 1);

        // The toast text area has a fixed visual footprint. Treat one body line
        // plus MaxHeight as the budget: each extra body line takes BodyLineHeight
        // away from the option image. Windows truncates the body at four lines.
        // When the body exceeds that (cannot be shown in full), follow the agreed
        // rule: leave only the top half of the first option card visible.
        var bodyLines = EstimateBodyLines(body);
        var halfFirstCard = Math.Max(1, heights[0] / 2);
        var budget = bodyLines > MaxBodyLines
            ? halfFirstCard
            : MaxHeight - (bodyLines - 1) * BodyLineHeight;
        budget = Math.Max(halfFirstCard, budget);
        var height = Math.Min(budget, Math.Max(1, fullHeight));

        using var bitmap = new Bitmap(Width, height);
        using var g = Graphics.FromImage(bitmap);
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(43, 43, 43));
        using var textBrush = new SolidBrush(Color.FromArgb(244, 244, 244));
        using var fillBrush = new SolidBrush(Color.FromArgb(58, 58, 63));
        using var badgeFillBrush = new SolidBrush(Color.FromArgb(42, 42, 47));
        using var borderPen = new Pen(Color.FromArgb(100, 100, 106), 1.6f);
        using var centered = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };

        var y = 0;
        for (var i = 0; i < choices.Length && y < height; i++)
        {
            var cardHeight = heights[i];
            using var cardPath = RoundedRect(Left, y, Width - Left * 2, cardHeight, 10);
            g.FillPath(fillBrush, cardPath);
            g.DrawPath(borderPen, cardPath);

            var badgeY = y + Pad + Math.Max(0, (lineHeight - BadgeSize) / 2);
            using var badgePath = RoundedRect(badgeLeft, badgeY, BadgeSize, BadgeSize, 6);
            g.FillPath(badgeFillBrush, badgePath);
            g.DrawPath(borderPen, badgePath);
            g.DrawString((i + 1).ToString(), badgeFont, textBrush,
                new RectangleF(badgeLeft, badgeY, BadgeSize, BadgeSize), centered);

            var textY = y + Pad;
            foreach (var line in wrapped[i])
            {
                g.DrawString(line, font, textBrush, new PointF(textLeft, textY));
                textY += lineHeight;
            }
            y += cardHeight + Gap;
        }

        bitmap.Save(path, ImageFormat.Png);
        return path;
    }

    private static Font CreateFont(float size, FontStyle style = FontStyle.Regular)
    {
        try
        {
            return new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Pixel);
        }
        catch
        {
            return new Font(FontFamily.GenericSansSerif, size, style, GraphicsUnit.Pixel);
        }
    }

    /// <summary>
    /// Estimate the toast's wrapped body height without a text-layout query API.
    /// CJK characters occupy one unit, Latin characters roughly half. Calibrated
    /// against the toast screenshot: about 22 CJK characters fit on one toast line.
    /// </summary>
    public static string FitBodyForToast(string body, int maxLines = MaxBodyLines)
    {
        if (EstimateBodyLines(body) <= maxLines) return body;

        // The system does not add an ellipsis when it clips the fourth line.
        // Break the text into four explicit lines ourselves and end the last
        // visible line with an ellipsis. The option image follows the original
        // body's line count, so the "too long" case still shows only half of the
        // first option card.
        var chars = body.Replace("\r\n", "\n").Replace('\r', '\n').ToCharArray();
        var output = new List<string>();
        var line = new StringBuilder();
        var used = 0.0;
        var index = 0;

        while (index < chars.Length && output.Count < maxLines - 1)
        {
            var ch = chars[index];
            if (ch == '\n')
            {
                output.Add(line.ToString().TrimEnd());
                line.Clear();
                used = 0;
                index++;
                continue;
            }
            var unit = BodyUnit(ch);
            if (used + unit > BodyCharsPerLine + 0.001)
            {
                output.Add(line.ToString().TrimEnd());
                line.Clear();
                used = 0;
                continue;
            }
            line.Append(ch);
            used += unit;
            index++;
        }

        // Reserve one full CJK slot for the ellipsis on the last visible line.
        line.Clear();
        used = 0;
        while (index < chars.Length)
        {
            var ch = chars[index];
            if (ch == '\n') break;
            var unit = BodyUnit(ch);
            if (used + unit > BodyCharsPerLine - 1.0 + 0.001) break;
            line.Append(ch);
            used += unit;
            index++;
        }
        output.Add(line.ToString().TrimEnd() + "…");
        return string.Join("\n", output);
    }

    private static double BodyUnit(char ch)
    {
        return ch >= 0x2E80 ? 1.0 : (char.IsWhiteSpace(ch) ? 0.35 : 0.55);
    }

    private static int EstimateBodyLines(string body)
    {
        var lines = 1;
        var used = 0.0;
        foreach (var ch in body.Replace("\r", ""))
        {
            if (ch == '\n')
            {
                lines++;
                used = 0;
                continue;
            }
            var unit = BodyUnit(ch);
            if (used + unit > BodyCharsPerLine + 0.001)
            {
                lines++;
                used = 0;
            }
            used += unit;
        }
        return Math.Max(1, lines);
    }

    private static List<string> WrapLines(Graphics g, string text, Font font, float maxWidth, int maxLines)
    {
        text = text.Replace("\r", " ").Replace("\n", " ");
        var lines = new List<string>();
        var index = 0;
        while (index < text.Length && lines.Count < maxLines)
        {
            var current = "";
            while (index < text.Length)
            {
                var candidate = current + text[index];
                if (current.Length > 0 && g.MeasureString(candidate, font).Width > maxWidth) break;
                current = candidate;
                index++;
            }
            if (current.Length == 0)
            {
                lines.Add("");
                break;
            }
            if (lines.Count == maxLines - 1 && index < text.Length) current += "…";
            lines.Add(current.TrimEnd());
        }
        if (lines.Count == 0) lines.Add("");
        return lines;
    }

    private static GraphicsPath RoundedRect(float x, float y, float w, float h, float r)
    {
        var path = new GraphicsPath();
        var d = Math.Min(r * 2, Math.Min(w, h));
        path.AddArc(x, y, d, d, 180, 90);
        path.AddArc(x + w - d, y, d, d, 270, 90);
        path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        path.AddArc(x, y + h - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
