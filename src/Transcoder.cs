using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

sealed class Transcoder
{
    private static readonly Regex Lines = new Regex(@"[^\r\n]+");
    private static readonly Regex Timestamp = new Regex(@"\d+:\d{2}:\d{2}\s*$");
    private readonly Dictionary<char, char> encode = new Dictionary<char, char>();
    private readonly Dictionary<char, char> decode = new Dictionary<char, char>();

    public int Count { get { return encode.Count; } }

    public Transcoder()
    {
        using (var reader = new StreamReader(typeof(Transcoder).Assembly.GetManifestResourceStream("Codebook")))
        {
            string original = reader.ReadLine();
            string coded = reader.ReadLine();
            for (int index = 0; index < original.Length; index++)
            {
                encode.Add(original[index], coded[index]);
                decode.Add(coded[index], original[index]);
            }
        }
    }

    public string Convert(string text)
    {
        return Lines.Replace(text, match => ConvertLine(match.Value));
    }

    private string ConvertLine(string line)
    {
        if (Timestamp.IsMatch(line)) return line;
        bool restore = false;
        foreach (char letter in line)
        {
            if (encode.ContainsKey(letter)) break;
            if (decode.ContainsKey(letter)) { restore = true; break; }
        }

        var table = restore ? decode : encode;
        var output = new StringBuilder(line.Length);
        bool inRun = false;
        foreach (char letter in line)
        {
            char mapped;
            if (table.TryGetValue(letter, out mapped))
            {
                output.Append(mapped);
                inRun = true;
                continue;
            }
            if (inRun && !restore) output.Append('�');
            if (!(inRun && restore && letter == '�')) output.Append(letter);
            inRun = false;
        }
        if (inRun && !restore) output.Append('�');
        return output.ToString();
    }
}
