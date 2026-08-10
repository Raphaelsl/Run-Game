using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private GameObject menuDePausa;

    private bool jogoPausado = false;

    private void Start()
    {
        menuDePausa.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        // Esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (jogoPausado == true)
            {
                ContinuarJogo();
            }
            else
            {
                PausarJogo();
            }
        }
    }

    
    public void ContinuarJogo()
    {
        menuDePausa.SetActive(false);
        Time.timeScale = 1f; 
        jogoPausado = false;
    }

    private void PausarJogo()
    {
        menuDePausa.SetActive(true);
        Time.timeScale = 0f; 
        jogoPausado = true;
    }

    
    public void ReiniciarJogo()
    {
        
        Time.timeScale = 1f;

        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

   
    public void SairDoJogo()
    {
        
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
}
