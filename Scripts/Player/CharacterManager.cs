using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Glendor.Scripts.Player
{
    public class Character
    {
        public string Name { get; set; }
        public string ClassType { get; set; }
        public Dictionary<string, int> Stats { get; set; }

        public Character(string name, string classType)
        {
            Name = name;
            ClassType = classType;
            Stats = new Dictionary<string, int>
            {
                { "Health", 100 },
                { "Strength", 10 },
                { "Agility", 10 }
            };
        }

        public void UpdateStat(string statName, int value)
        {
            if (Stats.ContainsKey(statName))
            {
                Stats[statName] += value;
            }
        }
    }

    public class CharacterManager
    {
        private List<Character> characters = new List<Character>();

        public Character CreateCharacter(string name, string classType)
        {
            Character newCharacter = new Character(name, classType);
            characters.Add(newCharacter);
            return newCharacter;
        }

        public void SelectClass(Character character, string classType)
        {
            character.ClassType = classType;
        }

        public void SaveCharacterData(string filePath)
        {
            File.WriteAllText(filePath, JsonConvert.SerializeObject(characters, Formatting.Indented));
        }

        public void LoadCharacterData(string filePath)
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                characters = JsonConvert.DeserializeObject<List<Character>>(json);
            }
        }
    }
}