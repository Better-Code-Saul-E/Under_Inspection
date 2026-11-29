using System;
using System.Collections.Generic;

namespace Core2D.UI;

internal static class TextWrapper
{
    internal static IReadOnlyList<string> Wrap(
        string text, float maxWidth, Func<string, float> measure)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(measure);

        if (!float.IsFinite(maxWidth) || maxWidth <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(maxWidth), "Width must be positive and finite.");
        }

        if (text.Length == 0)
        {
            return Array.Empty<string>();
        }

        var lines = new List<string>();
        string[] explicitLines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        foreach (string explicitLine in explicitLines)
        {
            string[] words = explicitLine.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                lines.Add(string.Empty);
                continue;
            }

            string currentLine = string.Empty;

            foreach (string word in words)
            {
                string candidate = currentLine.Length == 0 ? word : currentLine + " " + word;
                if (measure(candidate) <= maxWidth)
                {
                    currentLine = candidate;
                    continue;
                }

                if (currentLine.Length > 0)
                {
                    lines.Add(currentLine);

                    if (measure(word) <= maxWidth)
                    {
                        currentLine = word;
                        continue;
                    }
                }

                // Keep an overlong word intact, on a line of its own.
                lines.Add(word);
                currentLine = string.Empty;
            }

            if (currentLine.Length > 0)
            {
                lines.Add(currentLine);
            }
        }

        return lines.AsReadOnly();
    }
}
