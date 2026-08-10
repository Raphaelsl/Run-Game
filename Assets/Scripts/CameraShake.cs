using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Conexão")]
    [SerializeField] private CinemachineCamera cameraVirtual;
        
    private CinemachineBasicMultiChannelPerlin controleDeRuido;

    [Header("Configurações do Shake")]
    [SerializeField] private float intensidade = 3f;
    [SerializeField] private float frequencia = 15f;
    [SerializeField] private float duracao = 0.5f;

    private void Start()
    {
        // Ao começar o jogo, o script procura o componente de tremor dentro da câmera
        if (cameraVirtual != null)
        {
            controleDeRuido = cameraVirtual.GetComponent<CinemachineBasicMultiChannelPerlin>();

            // Garante que o jogo comece sem a tela tremendo
            PararShake();
        }
        else
        {
            Debug.LogWarning("Camera Shake Nao configurado");
        }
    }
    public void AtivarShake()
    {
        if (controleDeRuido != null)
        {
            // Liga o tremor com a força configurada
            controleDeRuido.AmplitudeGain = intensidade;
            controleDeRuido.FrequencyGain = frequencia;

            // Agenda para desligar após o tempo da duração (0.2s)
            Invoke("PararShake", duracao);
        }
    }
    private void PararShake()
    {
        if (controleDeRuido != null)
        {
            // Zera a força do tremor
            controleDeRuido.AmplitudeGain = 0f;
            controleDeRuido.FrequencyGain = 0f;
        }
    }

}
