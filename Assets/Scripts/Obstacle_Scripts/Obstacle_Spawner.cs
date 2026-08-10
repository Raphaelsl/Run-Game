using Unity.VisualScripting;
using UnityEngine;

public class Obstacle_Spawner : MonoBehaviour
{
    [Header("Obstacle Spawner Settings")]
    public GameObject obstaculoPrefab;
    [SerializeField] private float cooldown_Sp;
    [SerializeField] private float count;
    [Header("Posição de Spawn")]
    [SerializeField] public float distanciaSpawnX ; // Quão longe para a direita ele vai nascer
    [SerializeField] public float minAlturaY;
    [SerializeField] public float maxAlturaY;

    private void Update()
    {
        // Conta o tempo usando a fração de segundos da Unity
        count = count  + Time.deltaTime;

        // Quando o tempo passa do cooldown, cria o obstáculo e zera o relógio
        if (count >= cooldown_Sp)
        {
            SpawnObstacle();
            count = 0f;
        }
    }

    private void SpawnObstacle()
    {
        // Sorteia uma altura aleatória para o obstáculo
       

        // Calcula a posição de nascimento (X do Spawner + Distância)
        Vector3 posicaoSpawn = new Vector3(transform.position.x + distanciaSpawnX, transform.position.y, 0f);

        // Instancia (cria) o objeto na cena
        Instantiate(obstaculoPrefab, posicaoSpawn, Quaternion.identity);
    }
}

