using UnityEngine;

public class Anim_Control : MonoBehaviour
{
    private Animator anim;

    private void Start()
    {
       
        anim = GetComponent<Animator>();
    }

    
    public void AlterarEstado(int novoEstado)
    {
        
        anim.SetInteger("state", novoEstado);
    }
}
