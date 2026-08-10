using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelExit : MonoBehaviour
{
    [Header("Configuração de Transição")]
    [SerializeField] private string nomeDaProximaCena;

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("Player"))
        {
            CarregarProximaFase();
        }
    }
    private void CarregarProximaFase()
    {
        
        if (!string.IsNullOrEmpty(nomeDaProximaCena))
        {
            Debug.Log("Carregando a fase: " + nomeDaProximaCena);
            SceneManager.LoadScene(nomeDaProximaCena);
        }
        else
        {
            Debug.LogWarning("LevelExit: Atenção! O nome da próxima cena está vazio no Inspector.");
        }
    }
}
