using Unity.VisualScripting;
using UnityEngine;

public class Player_Move : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed_X;
    [SerializeField] private float moveSpeed_Y;
    private Vector2 vect;
    [SerializeField] private Anim_Control Anim;

    // 1. Mudamos para Transform (para pegar apenas a posição do pé) e LayerMask (para saber o que é chão)
    [SerializeField] private Transform peDoPlayer;
    [SerializeField] private LayerMask chaoLayer;
    private bool estaVoando; // 2. Agora isso é um verdadeiro ou falso!

    [Header("Screen Boundaries")]
    [SerializeField] private float maxY;

    [Header("Estado do Jogo")]
    [SerializeField] private bool emModoLivre = false;

    [Header("Diálogo")]
    public bool isPaused = false; // A variável que o DialogueControl vai procurar

    private float velocidadeOriginal;   

    Rigidbody2D rig;

    private void Start()
    {
        rig = GetComponent<Rigidbody2D>();

        
        peDoPlayer = transform.Find("onFloor");
        velocidadeOriginal = moveSpeed_X;
    }

    private void Update()
    {
        Vectors();
        VerificarChao(); 
        LimitPosition();
        AlterarState();
    }

    private void FixedUpdate()
    {
     
        Move();
    }

    private void Move()
    {
        float velocidadeY_Final;

        if (vect.y != 0)
        {
            velocidadeY_Final = vect.y * moveSpeed_Y;
        }
        else
        {
            velocidadeY_Final = rig.linearVelocity.y;
        }

        rig.linearVelocity = new Vector2(vect.x * moveSpeed_X, velocidadeY_Final);
    }

    private void LimitPosition()
    {
        Vector3 pos = transform.position;

        if (pos.y > maxY)
        {
            pos.y = maxY;
        }

        transform.position = pos;
    }
    public void AplicarLentidao()
    {
        
        moveSpeed_X = velocidadeOriginal * 0.3f;

        
        Invoke("RestaurarVelocidade", 0.5f);
    }
    private void RestaurarVelocidade()
    {

        moveSpeed_X = velocidadeOriginal;
    }

    private void Vectors()
    {
        // 1. A trava do Pause (Para o diálogo)
        if (isPaused)
        {
            vect = Vector2.zero;
            return; // Para o código aqui
        }

        // 2. A lógica de movimento original
        if (emModoLivre == true)
        {
            // Se estiver no Hub (Modo Livre), controle total de X
            vect.x = Input.GetAxis("Horizontal");
        }
        else
        {
            // Se NÃO estiver no modo livre (Corrida Automática)
            if (Input.GetKey(KeyCode.A))
            {
                vect.x = 0.8f; // Freio
            }
            else
            {
                vect.x = 1f; // Corrida normal
            }
        }

        // O eixo Y funciona igual para os dois modos
        vect.y = Input.GetAxis("Vertical");
    }

    // 3. Novo método para verificar fisicamente se o pé toca o chão
    private void VerificarChao()
    {
        // Cria um círculo de 0.2f no pé. Se encostar em algo da Layer "chaoLayer", é verdadeiro.
        bool tocandoNoChao = Physics2D.OverlapCircle(peDoPlayer.position, 0.1f, chaoLayer);

        // Se NÃO está tocando no chão (!), então ele está voando.
        estaVoando = !tocandoNoChao;
    }

    public void AtivarModoLivre()
    {
        emModoLivre = true;
    }

    public void AlterarState()
    {
        if (estaVoando)
        {
            Anim.AlterarEstado(2); 
        }
        else if (vect.x != 0)
        {
            Anim.AlterarEstado(1); 
        }
        else
        {
            Anim.AlterarEstado(0); 
        }
    }
    private void OnDrawGizmosSelected()
    {
        if (peDoPlayer != null)
        {
            // Pinta o círculo de vermelho
            Gizmos.color = Color.red;
            // Desenha um círculo exatamente no mesmo lugar e com o mesmo tamanho da nossa lógica
            Gizmos.DrawWireSphere(peDoPlayer.position, 0.1f);
        }
    }
}