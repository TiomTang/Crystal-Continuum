namespace Server;

public static partial class Settings
{
    public static void SaveMonsterRarity(IReadOnlyDictionary<(string Section, string Key), string> values)
    {
        Directory.CreateDirectory(ConfigPath);
        string path = Path.Combine(ConfigPath, "MonsterRarity.ini");
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();
        foreach (var section in values.GroupBy(pair => pair.Key.Section))
        {
            string header = $"[{section.Key}]";
            int start = lines.IndexOf(header);
            if (start < 0)
            {
                if (lines.Count > 0) lines.Add(string.Empty);
                start = lines.Count;
                lines.Add(header);
            }
            int end = lines.FindIndex(start + 1, line => line.StartsWith('[') && line.EndsWith(']'));
            if (end < 0) end = lines.Count;
            foreach (var pair in section)
            {
                string prefix = pair.Key.Key + "=";
                int index = lines.FindIndex(start + 1, end - start - 1, line => line.StartsWith(prefix, StringComparison.Ordinal));
                if (index >= 0) lines[index] = prefix + pair.Value;
                else lines.Insert(end++, prefix + pair.Value);
            }
        }

        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temporary, lines);
            File.Move(temporary, path, true);
        }
        finally
        {
            File.Delete(temporary);
        }
        LoadMonsterRarity();
    }
}
