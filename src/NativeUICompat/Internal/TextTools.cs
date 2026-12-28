using System.Collections.Generic;
using System.Text;
using GTA.UI;

namespace NativeUI.Internal
{
    internal static class TextTools
    {
        /// <summary>Game label made of ten text pieces, so it accepts long texts.</summary>
        public const string LongLabel = "CELL_EMAIL_BCON";

        /// <summary>
        /// The game only takes 99 bytes per piece. Splits by UTF-8 bytes without breaking a letter or a ~token~.
        /// </summary>
        public static IEnumerable<string> Split(string text, int max = 99)
        {
            if (Encoding.UTF8.GetByteCount(text) <= max)
            {
                yield return text;
                yield break;
            }
            int start = 0, bytes = 0, safe = -1;
            bool token = false;
            for (int i = 0; i < text.Length;)
            {
                int chars = char.IsHighSurrogate(text[i]) && i + 1 < text.Length ? 2 : 1;
                int size = Encoding.UTF8.GetByteCount(text.Substring(i, chars));
                if (bytes + size > max)
                {
                    int cut = token && safe > start ? safe : i;
                    yield return text.Substring(start, cut - start);
                    start = cut;
                    bytes = Encoding.UTF8.GetByteCount(text.Substring(start, i - start));
                }
                if (text[i] == '~')
                {
                    if (!token)
                        safe = i;
                    token = !token;
                }
                bytes += size;
                i += chars;
            }
            if (start < text.Length)
                yield return text.Substring(start);
        }

        /// <summary>Shortens a text with "..." until it fits.</summary>
        public static string Fit(string text, Font font, float scale, float width)
        {
            IBackend g = Backend.Current;
            if (string.IsNullOrEmpty(text) || g.TextWidth(text, font, scale) <= width)
                return text;
            int low = 0, high = text.Length;
            while (low < high)
            {
                int middle = (low + high + 1) / 2;
                if (g.TextWidth(text.Substring(0, middle) + "...", font, scale) <= width)
                    low = middle;
                else
                    high = middle - 1;
            }
            if (low > 0 && char.IsHighSurrogate(text[low - 1]))
                low--;
            return text.Substring(0, low).TrimEnd() + "...";
        }
    }
}
