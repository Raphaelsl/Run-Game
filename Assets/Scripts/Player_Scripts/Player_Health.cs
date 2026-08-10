using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Player_Health : MonoBehaviour
{
    [Header("Configurações de Vida")]
    [SerializeField]private int vidas = 3; 
    [SerializeField]private float tempoInvulneravel = 0.5f;



   
    private bool estaInvulneravel = false;

    [Header("Eventos para Animação e UI")]
    [SerializeField] private UnityEvent OnPlayerHit;   // Emitir evento OnPlayerHit (para feedback visual e Emanuel)
    [SerializeField] private UnityEvent OnPlayerDeath; // Emitir evento OnPlayerDeath (para animação do Emanuel)
    [SerializeField] private float forcaDoEmpurrao = 1f;

    [Header("Interface (UI)")]
    [SerializeField] private Text textoVidas;

    [Header("Efeitos Visuais")]
    [SerializeField] private GameObject particulaDanoPrefab;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstaculo") && estaInvulneravel == false)
        {
            Vector2 pontoDeColisao = collision.ClosestPoint(transform.position);
            if (particulaDanoPrefab != null)
            {
                Instantiate(particulaDanoPrefab, pontoDeColisao, Quaternion.identity);
            }
            TomarDano();
        }
    }

    private void TomarDano()
    {
        vidas = vidas - 1; 
        estaInvulneravel = true;
        AtualizarTextoVida();

        if (vidas <= 0)
        {
            vidas = 0; 
            OnPlayerDeath.Invoke();
            GameManager gm = FindFirstObjectByType<GameManager>();

            if (gm != null)
                {
                    gm.GameOver();
                }
            

        }
        else
        {
            OnPlayerHit.Invoke(); 
            Invoke("TirarInvulnerabilidade", tempoInvulneravel);
            GetComponent<Rigidbody2D>().AddForce(new Vector2(-forcaDoEmpurrao * 300f, 0));

            GetComponent<Player_Move>().AplicarLentidao();
        }
    }

    private void TirarInvulnerabilidade()
    {
        estaInvulneravel = false;
    }
    private void AtualizarTextoVida()
    {
        
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
    }
}
