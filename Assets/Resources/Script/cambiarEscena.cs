using UnityEngine;
using UnityEngine.SceneManagement;

public class cambiarEscena : MonoBehaviour
{
    //Funcion para ir a escena del gameplay
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
        Debug.LogWarning("Se ha cambiado la escena a gameplay");
    }

    public void IrMenu()
    {
        SceneManager.LoadScene("Menu");
        Debug.LogWarning("Se ha cambiado la escena a menu");
    }
        
    
}
