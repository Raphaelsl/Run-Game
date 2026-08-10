using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue/New Dialogue")]
public class DialogueSettings : ScriptableObject
{
    [System.Serializable]
    public class Sentence
    {
        public string actorName;
        public Sprite profile;
        [TextArea(3, 10)] // Isso deixa a caixa de texto grande no Inspector para você digitar!
        public string text;
    }

    [Header("Falas do NPC")]
    public List<Sentence> dialogues = new List<Sentence>();
}




