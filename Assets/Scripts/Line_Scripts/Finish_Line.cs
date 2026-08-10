using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            if (collision.transform.position.x > transform.position.x)
            {
                Player_Move player = collision.GetComponent<Player_Move>();
                if (player != null)
                {
                    player.AtivarModoLivre();
                }

                GetComponent<BoxCollider2D>().isTrigger = false;
            }
        }
    }
}