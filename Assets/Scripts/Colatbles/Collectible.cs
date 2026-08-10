using UnityEngine;
using UnityEngine.Events;

public class Collectible : MonoBehaviour
{
    [Header("Configuração do Poder")]
    public TiposDePoder tipoDesteItem;
    public enum TiposDePoder { Lentidao }


    [Header("Eventos (Efeitos Visuais e Sons)")]
    public UnityEvent OnItemCollected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            PowerManager manager = collision.GetComponent<PowerManager>();


            if (manager != null)
            {
                
                IPower poderParaDar = null;

                if (tipoDesteItem == TiposDePoder.Lentidao)
                {
                    poderParaDar = new PoderLentidao();
                }
                manager.GuardarPoder(poderParaDar);
            }


            OnItemCollected.Invoke();

            Destroy(gameObject);
        }
    }
}
