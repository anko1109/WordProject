using UnityEngine;
using UnityEngine.Serialization;
using System.Collections.Generic;

namespace NovelGameDialogue
{
    [System.Serializable]
    public class SpriteData
    {
        public CharacterKey CharacterKey;
        public string KeyEnum;
        [FormerlySerializedAs("CharactorSprite")]
        public Sprite CharacterSprite;
    }

    [System.Serializable]
    public class DialogueData
    {
        public CharacterKey CharacterKey;
        public string CharacterId;
        public string State;
        public string Dialogue;
    }

    [System.Serializable]
    public class CharacterSpriteList
    {
        [Header("CharacterのSpriteRenderer")]
        public CharacterKey sr;

        [Header("Spriteのデータ")]
        public List<SpriteData> spriteData;
    }
}
