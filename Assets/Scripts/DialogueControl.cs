using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DialogueControl : MonoBehaviour
{
    [Header("Componentes Visuais")]
    public GameObject dialogueObj; // Janela de dialogo
    public Image profileSprite;    // Sprite do perfil
    public Text speechText;        // Texto da fala
    public Text actorNameText;     // Nome do npc

    [Header("Configurações")]
    public float typingSpeed;      // Velocidade da maquina de escrever

    // Variáveis de Controle Privadas
    private bool isShowing;
    private int index;
    private string[] sentences;
    private string[] currentActorName;
    private Sprite[] actorSprite;

    // Conexão com o seu script atual do Player
    private Player_Move player;

    public static DialogueControl instance; // Singleton

    public bool IsShowing { get => isShowing; }

    private void Awake()
    {
        instance = this;
        player = FindObjectOfType<Player_Move>();
    }

    IEnumerator TypeSentence()
    {
        foreach (char letter in sentences[index].ToCharArray())
        {
            speechText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public void NextSentence()
    {
        // Se o texto já terminou de digitar (ou apertou o botão para pular a animação)
        if (speechText.text == sentences[index])
        {
            if (index < sentences.Length - 1)
            {
                index++;
                profileSprite.sprite = actorSprite[index];
                actorNameText.text = currentActorName[index];
                speechText.text = "";
                StartCoroutine(TypeSentence());
            }
            else // Terminou a conversa
            {
                speechText.text = "";
                actorNameText.text = "";
                index = 0;
                dialogueObj.SetActive(false);
                sentences = null;
                isShowing = false;
                player.isPaused = false; // Destrava o player
            }
        }
        else
        {
            
            StopAllCoroutines(); // Interrompe o TypeSentence() imediatamente
            speechText.text = sentences[index]; // Joga a frase inteira na tela
        }
    }

    public void Speech(string[] txt, string[] actorName, Sprite[] actorProfile)
    {
        if (!isShowing)
        {
            dialogueObj.SetActive(true);
            sentences = txt;
            currentActorName = actorName;
            actorSprite = actorProfile;

            profileSprite.sprite = actorSprite[index];
            actorNameText.text = currentActorName[index];

            StartCoroutine(TypeSentence());

            isShowing = true;
            player.isPaused = true; // Trava o player!
        }
    }
}
