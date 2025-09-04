using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.CoreModule;
using UnityEngine.UI;


public class KeyboardDict : Singleton<KeyboardDict>
{
    //------------------------------------------------------------------
    public static KeyboardDict Instance
    {
        get { return ((KeyboardDict)instance); }
        set { instance = value; }
    }

    public static KeyboardDict In
    {
        get { return ((KeyboardDict)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------



    // Use this for initialization
    void Start () {
		
	}

    public bool lastStatus = false;
    public bool pressedBack = false;

    // Update is called once per frame
    void Update () {

        if (Application.platform == RuntimePlatform.Android)
        {
            //if (Input.GetKey(KeyCode.Escape))
            if (Input.GetKeyUp(KeyCode.Escape))
            {
                //backPressed();
                // Insert Code Here (I.E. Load Scene, Etc)
                // OR Application.Quit();
                pressedBack = true;

                return;
            }
        }




        if (TouchScreenKeyboard.visible == true)
        {
            lastStatus = true;
        }
        if (TouchScreenKeyboard.visible == false && lastStatus == true && AppManager.In.appWin == AppManager.WINDOW.DICTIONARY)
        {
            
            //DictManager.In.txNadpis.text = "XXXXX";
            lastStatus = false;
            Invoke("KeyboardOff", 0.1f);
        }

    }





    void KeyboardOff()
    {
        if (pressedBack == true)
        {
            DictReset();
            return;
        }
        DictManager.In.kontrola();
        DictReset();
    }



    public void DictReset()
    {
        pressedBack = false;
        lastStatus = false;
    }








}
