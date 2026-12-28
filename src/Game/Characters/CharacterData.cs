using Microsoft.Xna.Framework;
using SonicBattleGame.Combat;
using System;
using System.Collections.Generic;

namespace SonicBattleGame.Characters;

public class CharacterData
{
    public string Name { get; set; }
    public string DisplayName { get; set; }
    public Color PreviewColor { get; set; }
    public bool IsUnlocked { get; set; }
    public int Index { get; set; }
    
    private readonly Func<Moveset> _createMoveset;

    public CharacterData(string name, string displayName, Color previewColor, bool isUnlocked, int index,
                         Func<Moveset> createMoveset = null)
    {
        Name = name;
        DisplayName = displayName;
        PreviewColor = previewColor;
        IsUnlocked = isUnlocked;
        Index = index;
        _createMoveset = createMoveset;
    }
    
    /// <summary>
    /// Cria os golpes para um novo Fighter. Sem moveset próprio, usa o básico.
    /// </summary>
    public Moveset CreateMoveset()
    {
        return _createMoveset?.Invoke() ?? new Moveset();
    }
}

public static class CharacterDatabase
{
    public static List<CharacterData> GetAllCharacters()
    {
        return new List<CharacterData>
        {
            new CharacterData("Sonic", "Sonic the Hedgehog", Color.Blue, true, 0, () => new SonicMoveset()),
            new CharacterData("Tails", "Miles \"Tails\" Prower", Color.Orange, true, 1, () => new TailsMoveset()),
            new CharacterData("Knuckles", "Knuckles the Echidna", Color.Red, true, 2, () => new KnucklesMoveset()),
            new CharacterData("Shadow", "Shadow the Hedgehog", Color.Black, true, 3, () => new ShadowMoveset()),
            new CharacterData("Locked1", "", Color.Gray, false, 4),
            new CharacterData("Locked2", "", Color.Gray, false, 5),
            new CharacterData("Locked3", "", Color.Gray, false, 6)
        };
    }
}