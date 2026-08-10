using UnityEngine;
using UnityEngine.UI;

public class Player_Inventory : MonoBehaviour
{
    [Header("Dados")]
    [SerializeField] private int totalColetado = 0;

    [Header("Interface")]
    [SerializeField] private Text textoContagem;

    private void Start()
    {
        // Garante que o texto comece zerado corretamente na tela
        AtualizarUI();
    }

    // Update is called once per frame
    public void AdicionarItem()
    {
        totalColetado = totalColetado + 1;
        AtualizarUI();
    }
    private void AtualizarUI()
    {
        if (textoContagem != null)
        {
            textoContagem.text = "Inventario: " + totalColetado;
        }
        else
        {
            Debug.LogWarning("Player_Inventory: Você esqueceu de arrastar o Texto da UI no Inspector!");
        }
    }

}
