using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animationManager : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    public void animaceButtonMenu1(bool openAsDemo = false)
    {
        if (AppManager.In.appStatus == AppManager.STATUS.DEMO && openAsDemo == false)
        {
            //Data.In.animatorInAppPurchase.Play("SlideRight_buyApp");
            //AppManager.In.setWinINAPPPURCHASE();
            return;
        }

        Data.In.animatorMenu.Play("SlideRight_Menu");
        Data.In.animatorPlayScreen.Play("SlideLeft_PlayScreen");
        AppManager.In.setWinCONVERSATION();
    }


    public void animaceButtonMenu2(bool openAsDemo = false)
    {
        if (AppManager.In.appStatus == AppManager.STATUS.DEMO && openAsDemo == false)
        {
            //Data.In.animatorInAppPurchase.Play("SlideRight_buyApp");
            //AppManager.In.setWinINAPPPURCHASE();
            return;
        }

        Data.In.animatorMenu2.Play("SlideLeftOut_MenuDict");
        Data.In.animatorDict.Play("SlideRight_PlayScreenDict");
        AppManager.In.setWinDICTIONARY();
    }






}
