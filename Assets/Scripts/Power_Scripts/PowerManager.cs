using UnityEngine;

public class PowerManager : MonoBehaviour
{
    private IPower poderGuardado = null;

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.E) && poderGuardado != null)
        {
            UsarPoder();
        }
    }

    public void GuardarPoder(IPower novoPoder)
    {
        poderGuardado = novoPoder;
        Debug.Log("Poder guardado: " + poderGuardado.NomeDoPoder);
    }

    private void UsarPoder()
    {
        Debug.Log("Usando poder: " + poderGuardado.NomeDoPoder);
        poderGuardado.AtivarPoder(this); 
        poderGuardado = null; 
    }
}