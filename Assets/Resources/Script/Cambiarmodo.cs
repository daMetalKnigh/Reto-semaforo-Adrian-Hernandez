using UnityEngine;
using System.Collections;

public class Cambiarmodo : MonoBehaviour
{
    public Auto_mode Cambiar_AutoMode;
    public bool flag2;
    public GameObject ManualButton;
    public GameObject AutoButton;
    public GameObject RedButton;
    public GameObject YellowButton;
    public GameObject GreenButton;

    public void SwitchToManual()
    {
        Cambiar_AutoMode.CambiarRojo();

        ManualButton.SetActive(false);
        YellowButton.SetActive(true);
        RedButton.SetActive(false);
        GreenButton.SetActive(false);
        AutoButton.SetActive(false);

        Cambiar_AutoMode.CorrutinasDetener();
        flag2 = false;

    }

    public void SwitchToAuto()
    {
        if (flag2 == false)
        {
            Cambiar_AutoMode.CambiarRojo();

            Cambiar_AutoMode.flag1 = false;
            ManualButton.SetActive(false);
            AutoButton.SetActive(true);

            YellowButton.SetActive(false);
            RedButton.SetActive(false);
            GreenButton.SetActive(false);
            flag2 = true;

        }

    }

}
