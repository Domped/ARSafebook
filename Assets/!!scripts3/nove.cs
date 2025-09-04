using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class nove : MonoBehaviour
{
    public string linkUdaje = "https://4english.cz/privacy/";
    public string linkOdstr = "https://4english.cz/delete-user/";


    public void openUdaje() 
    {
        Application.OpenURL(linkUdaje);
    }
    public void openOdstr()
    {
        Application.OpenURL(linkOdstr);
    }


}
