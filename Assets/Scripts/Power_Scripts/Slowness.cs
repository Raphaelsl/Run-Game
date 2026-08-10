using UnityEngine;
using System.Collections;

public class PoderLentidao : IPower
{
    public string NomeDoPoder => "Lentidao";

    public void AtivarPoder(PowerManager manager)
    {
        manager.StartCoroutine(RotinaDeLentidao());
    }

    private IEnumerator RotinaDeLentidao()
    {
       
        float tempoFisicoOriginal = Time.fixedDeltaTime;

       
        Time.timeScale = 0.5f;

        
        Time.fixedDeltaTime = tempoFisicoOriginal * Time.timeScale;

        
        yield return new WaitForSecondsRealtime(2f);

        
        Time.timeScale = 1f;
        Time.fixedDeltaTime = tempoFisicoOriginal;
    }
}