using UnityEngine;

public class Controlador_Menu : MonoBehaviour
{
    //Bloque de Variables
    public GameObject panel;
    public bool estaEncendido;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panel.SetActive(false);
    }

    public void ControlPanel()
    {
        if (estaEncendido == false)
        {
            panel.SetActive(true);
            estaEncendido = true;
        } 
        else
        {
            panel.SetActive(false);
            estaEncendido = false;
        }
        
    }


}
