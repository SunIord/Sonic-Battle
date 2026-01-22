using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace SonicBattleGame.Characters;

public class CharacterData
{
    public string Name { get; set; }
    public string DisplayName { get; set; }
    public Color PreviewColor { get; set; }
    public bool IsUnlocked { get; set; }
    public int Index { get; set; }
    public string IconPath { get; set; }
    public string PreviewImagePath { get; set; }

    public CharacterData(string name, string displayName, Color previewColor, bool isUnlocked, int index,
                        string iconPath = null, string previewImagePath = null)
    {
        Name = name;
        DisplayName = displayName;
        PreviewColor = previewColor;
        IsUnlocked = isUnlocked;
        Index = index;
        IconPath = iconPath;
        PreviewImagePath = previewImagePath;
    }
}

public static class CharacterDatabase
{
    public static List<CharacterData> GetAllCharacters()
    {
        return new List<CharacterData>
        {
            new CharacterData("Sonic", "Sonic the Hedgehog", Color.Blue, true, 0, 
                "../../assets/icons/sonic.png",
                "../../assets/previews/sonic.png"),
            
            new CharacterData("Tails", "Miles \"Tails\" Prower", Color.Orange, true, 1, 
                "../../assets/icons/tails.png",
                "../../assets/previews/tails.png"),
            
            new CharacterData("Knuckles", "Knuckles the Echidna", Color.Red, true, 2, 
                "../../assets/icons/knuckles.png",
                "../../assets/previews/knuckles.png"),
            
            new CharacterData("Shadow", "Shadow the Hedgehog", Color.Black, true, 3, 
                "../../assets/icons/shadow.png",
                "../../assets/previews/shadow.png"),
            
            new CharacterData("Locked1", "", Color.Gray, false, 4),
            new CharacterData("Locked2", "", Color.Gray, false, 5),
            new CharacterData("Locked3", "", Color.Gray, false, 6)
        };
    }
}