using System.Collections.Generic;

namespace SourceGit.Models
{
    public class DiffSchemeItem
    {
        public static readonly List<DiffSchemeItem> Supported = new()
        {
            new DiffSchemeItem("BlueOrange"),
            new DiffSchemeItem("CyanPurple"),
            new DiffSchemeItem("YellowGray"),
            new DiffSchemeItem("RedGreen"),
            new DiffSchemeItem("RedGreenBar"),
        };

        public string Key { get; }

        public string Name => App.Text($"Preferences.Appearance.DiffColorScheme.{Key}");

        public DiffSchemeItem(string key)
        {
            Key = key;
        }

        public override string ToString() => Name;
    }
}
