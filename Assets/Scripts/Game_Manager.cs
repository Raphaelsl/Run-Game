using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Interface de Usuário")]
    [SerializeField] private GameObject telaInicial;
    [SerializeField] private GameObject painelGameOver;
    [SerializeField] private GameObject painelWin;

    private void Start()
    {
        // 1. O jogo começa congelado
        Time.timeScale = 0f;

        // 2. Garante que o botão de jogar esteja aparecendo
        telaInicial.SetActive(true);
        painelGameOver.SetActive(false);
        painelWin.SetActive(false);
    }

    
    public void IniciarJogo()
    {
        
        Time.timeScale = 1f;
        telaInicial.SetActive(false);
    }
    public void GameOver()
    {
        Time.timeScale = 0f;
        painelGameOver.SetActive(true);
    }
    public void ReiniciarJogo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void VencerJogo()
    {
        Time.timeScale = 0f;
        painelWin.SetActive(true);
    }

}
