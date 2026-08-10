using System.Collections.Generic;
using UnityEngine;

public class NPC_Dialogue : MonoBehaviour
{
    [Header("Configuração de Interação")]
    public float dialogueRange;
    public LayerMask playerLayer;
    public DialogueSettings dialogue;

    private bool playerHit;
    private List<string> sentences = new List<string>();
    private List<string> actorName = new List<string>();
    private List<Sprite> actorSprite = new List<Sprite>();

    void Start()
    {
        GetNPCInfo();
    }

    void Update()
    {
        // 1. Verifica constantemente se o player está na área
        playerHit = Physics2D.OverlapCircle(transform.position, dialogueRange, playerLayer);

        // 2. Se o player estiver na área E apertar 'E', começa a falar
        if (Input.GetKeyDown(KeyCode.E) && playerHit)
        {
            DialogueControl.instance.Speech(sentences.ToArray(), actorName.ToArray(), actorSprite.ToArray());
        }
    }

    void GetNPCInfo()
    {
        // Extrai as informações do seu ScriptableObject e passa para as listas locais
        for (int i = 0; i < dialogue.dialogues.Count; i++)
        {
            sentences.Add(dialogue.dialogues[i].text);
            actorName.Add(dialogue.dialogues[i].actorName);
            actorSprite.Add(dialogue.dialogues[i].profile);
        }
    }

    // Desenha o círculo azul de interação do NPC na Unity
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, dialogueRange);
    }
}