using UnityEngine;

//Tiene las corrutinas dentro
using System.Collections;

public class Auto_mode : MonoBehaviour
{
    public GameObject[] bloquesColores;
    public bool flag1;
    public Coroutine miCorrutina;

    //Corrutina, suelen ser privadas
    private IEnumerator CorrutinaAutoRotate()
    {
        CambiarRojo();
        yield return new WaitForSeconds(1f);
        CambiarAmarillo();
        yield return new WaitForSeconds(1f);
        CambiarVerde();
        yield return new WaitForSeconds(1f);
        flag1 = false;
        AutoRotate();
        
    }

    public void AutoRotate()
    {
        if (flag1 == false)
        {
            miCorrutina = StartCoroutine(CorrutinaAutoRotate());
        }

        flag1 = true;
    }

    public void CorrutinasDetener()
    {
        StopAllCoroutines();
    }

    public void CorrutinaAutoDetener()
    {
        StopCoroutine(miCorrutina);
        miCorrutina = null;
    }
    


    public void CambiarRojo()
    {
        //Se enciende el indice 0 que es el rojo
        bloquesColores[0].SetActive(true);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAmarillo()
    {
        //Se enciende el indice 1 que es el amarillo
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarVerde()
    {
        //Se enciende el indice 2 que es el rojo
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }

}
