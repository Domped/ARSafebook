using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackButton : MonoBehaviour {

    public AppManager.WINDOW lastWin;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {

        /*
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
                activity.Call<bool>("moveTaskToBack", true);
            }
            else
            {
                Application.Quit();
            }
        }
        */


        //if (Input.GetKeyUp(KeyCode.L))
       // {
          // backPressed();
       // }

        if (Application.platform == RuntimePlatform.Android)
        {
            //if (Input.GetKey(KeyCode.Escape))
                if (Input.GetKeyUp(KeyCode.Escape))
                {
                backPressed();
                // Insert Code Here (I.E. Load Scene, Etc)
                // OR Application.Quit();

                return;
            }
        }

    }


    public void backPressed()
    {

        Debug.Log("Stisknuto ZPET");

        Data.In.SoundNotif.SetActive(false);

        if (AppManager.In.appWin == AppManager.WINDOW.LOGIN)
        {
            Application.Quit();
            return;
        }
        if (AppManager.In.appWin == AppManager.WINDOW.BUTTONS)
        {

            //Data.In.animatorLogin.Play("SlideRight");
            //Data.In.animatorMenu.Play("SlideRight_Menu_End");
            Data.In.animatorMenu.Play("SlideRight_Menu_End");
            Data.In.animatorNewMenu.Play("SlideRight_NewMenu");
            AppManager.In.setWinCHOOSE();
            return;
            
        }
        if (AppManager.In.appWin == AppManager.WINDOW.BUTTONS2)
        {

            //Data.In.animatorLogin.Play("SlideRight");
            //Data.In.animatorMenu.Play("SlideRight_Menu_End");
            Data.In.animatorMenu2.Play("SlideRightOut_MenuDict");
            Data.In.animatorNewMenu.Play("SlideRight_NewMenu");
            AppManager.In.setWinCHOOSE();
            //AppManager.In.setWinLOGIN();
            return;
        }
        if (AppManager.In.appWin == AppManager.WINDOW.CHOOSE)
        {

            Data.In.animatorLogin.Play("SlideRight");
            //Data.In.animatorMenu.Play("SlideRight_Menu_End");
            Data.In.animatorNewMenu.Play("SlideRightOut_NewMenu");
            AppManager.In.setWinLOGIN();
            return;
        }

        //if (AppManager.In.appWin == AppManager.WINDOW.DICTIONARY && AppManager.In.appStatus == AppManager.STATUS.FULL)
        if (AppManager.In.appWin == AppManager.WINDOW.DICTIONARY)
        {

            Data.In.animatorDict.Play("SlideRightOut_PlayScreenDict");
   
            //Data.In.animatorMenu.Play("SlideRight_Menu_End");
            Data.In.animatorMenu2.Play("SlideLeft_MenuDict2");
            AppManager.In.setWinBUTTONS2();
            
            return;
        }

        /*
        if (AppManager.In.appWin == AppManager.WINDOW.DICTIONARY && AppManager.In.appStatus == AppManager.STATUS.DEMO)
        {

            Data.In.animatorDict.Play("SlideRightOut_PlayScreenDict");
            Data.In.animatorLogin.Play("SlideRight");
            //Data.In.animatorMenu2.Play("SlideLeft_MenuDict2");
            AppManager.In.setWinLOGIN();

            return;
        }
        */


        if (AppManager.In.appState == AppManager.STATES.TRACK_IS_PAUSED_BY_SET)
        {
            //AppManager.In.Resume();
            Data.In.pause.ContinueGame();
        }
        if (AppManager.In.appState == AppManager.STATES.TRACK_IS_PAUSED_BY_USER)
        {
            //AppManager.In.Resume();
            Data.In.pause.ContinueGame();
        }
        /*
        if (AppManager.In.appWin == AppManager.WINDOW.CONVERSATION && AppManager.In.appStatus == AppManager.STATUS.DEMO)
        {
            Data.In.animatorPlayScreen.Play("SlideRight_PlayScreen");
            Data.In.animatorLogin.Play("SlideRight");
            AppManager.In.Stop();
            AppManager.In.setWinLOGIN();
            return;
        }
        */
        //if (AppManager.In.appWin == AppManager.WINDOW.CONVERSATION && AppManager.In.appStatus == AppManager.STATUS.FULL)
        if (AppManager.In.appWin == AppManager.WINDOW.CONVERSATION)
        {
            Data.In.animatorPlayScreen.Play("SlideRight_PlayScreen");
            Data.In.animatorMenu.Play("SlideLeft_Menu_End");
            AppManager.In.Stop();
            AppManager.In.setWinBUTTONS();
            return;
        }
        if (AppManager.In.appWin == AppManager.WINDOW.SETTINGS)
        {
            Data.In.animatorSettings.Play("SettingsHide");
            AppManager.In.setButtonColorWhite();
            //AppManager.In.setWinBUTTONS();
            AppManager.In.setWinCHOOSE();
            AppManager.In.closeHelpScreen();

            return;
        }
        if (AppManager.In.appWin == AppManager.WINDOW.DEMOMENU)
        {
            Data.In.animatorDemoMenu.Play("DemoMenu_Hide");
            AppManager.In.setWinLOGIN();

            return;
        }

        if (AppManager.In.appWin == AppManager.WINDOW.CONFIRMDELETE)
        {
            Data.In.animatorConfirmDelete.Play("EraseExplanation_Hide");
            AppManager.In.setWinSETTINGS();
            return;
        }
        if (AppManager.In.appWin == AppManager.WINDOW.INAPPPURCHASE)
        {
            Data.In.animatorInAppPurchase.Play("SlideRightOut_buyApp");
            if (lastWin == AppManager.WINDOW.BUTTONS)
            {
                AppManager.In.setWinBUTTONS();
                Data.In.animatorMenu.Play("SlideLeft_Menu_End");
            } 
            if (lastWin == AppManager.WINDOW.BUTTONS2) 
            {
                AppManager.In.setWinBUTTONS2();
                Data.In.animatorMenu2.Play("SlideLeft_MenuDict2");
            }
            if (lastWin == AppManager.WINDOW.LOGIN) 
            {
                AppManager.In.setWinLOGIN();
               // Data.In.animatorLogin.Play("SlideRight");
            }

            return;
        }
    }



    public void setLastWinButtons()
    {
        lastWin = AppManager.WINDOW.BUTTONS;
    }
    public void setLastWinButtons2()
    {
        lastWin = AppManager.WINDOW.BUTTONS2;
    }
    public void setLastWinLogin()
    {
        lastWin = AppManager.WINDOW.LOGIN;
    }

    public void setLastWinStaus()
    {
        if (lastWin == AppManager.WINDOW.BUTTONS)
        {
            AppManager.In.setWinBUTTONS();
            //Data.In.animatorMenu.Play("SlideLeft_Menu_End");
        }
        if (lastWin == AppManager.WINDOW.BUTTONS2)
        {
            AppManager.In.setWinBUTTONS2();
           // Data.In.animatorMenu2.Play("SlideLeft_MenuDict2");
        }
        if (lastWin == AppManager.WINDOW.LOGIN)
        {
            AppManager.In.setWinLOGIN();
           // Data.In.animatorLogin.Play("SlideRight");
        }
    }
}

