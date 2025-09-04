using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Save : Singleton<Save>
{
    //------------------------------------------------------------------
    public static Save Instance
    {
        get { return ((Save)instance); }
        set { instance = value; }
    }

    public static Save In
    {
        get { return ((Save)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------
    // Use this for initialization
    void Start () {

        int i = PlayerPrefs.GetInt("1", 0);


        
        int wasItUsed = PlayerPrefs.GetInt("wasItUsed", 0);

        if (wasItUsed == 0)
        {
            // setup
        }
        else
        {
            // read saved
        }


    }
    public void clearAll()
    {
        PlayerPrefs.DeleteAll();
    }

    public void setLoginData(string user, string pass)
    {
        Debug.Log(user + " // " + pass);
        Debug.Log("////////////////////////////////////////////////////////////////////////////////////////////////////////");
        PlayerPrefs.SetString("user", user);
       //PlayerPrefs.SetString("pass", pass);

    }
    public void deleteLoginData()
    {

        PlayerPrefs.SetString("user", "");
        PlayerPrefs.SetString("pass", "");
    }
    public string getLoginUser()
    {
        return PlayerPrefs.GetString("user", "");
    }
    public string getPWUser()
    {
        return PlayerPrefs.GetString("pass", "");
    }



    private void setDemo()
    {
        Debug.Log("set demo");

        for (int i = 0; i < 4; i++)
        {
            PlayerPrefs.SetInt("lock_" + i.ToString(), 0);
        }
        for (int i = 4; i < 36; i++)
        {
            PlayerPrefs.SetInt("lock_" + i.ToString(), 1);
        }
        // buttons
    }



    private void setUnlocked()
    {
        for (int i = 0; i < 36; i++)
        {
            PlayerPrefs.SetInt("lock_" + i.ToString(), 0);
        }
        // buttons
    }



    private void setup()
    {
        for (int i = 0; i < 36; i++)
        {

        }
    }


	// Update is called once per frame
	void Update () {
		
	}
    /*
        load
        scores[5] = PlayerPrefs.GetInt("1", 0);
        scores[4] = PlayerPrefs.GetInt("2", 0);
        scores[3] = PlayerPrefs.GetInt("3", 0);
        scores[2] = PlayerPrefs.GetInt("4", 0);
        scores[1] = PlayerPrefs.GetInt("5", 0);

        save
        PlayerPrefs.SetInt("5", scores[1]);
        PlayerPrefs.SetInt("4", scores[2]);
        PlayerPrefs.SetInt("3", scores[3]);
        PlayerPrefs.SetInt("2", scores[4]);
        PlayerPrefs.SetInt("1", scores[5]);


    */


    //--------------------------------------------------------------------------------
    public bool getValPauzaAlways()
    {
        bool _b;   
        if (PlayerPrefs.GetInt("valPauzaAlways", 0) == 0)
        {
            _b = false;
        }
        else
        {
            _b = true;
        }
        return _b;
    }
    public void setValPauzaAlways(bool _b)
    {

        if (_b == true)
        {
            PlayerPrefs.SetInt("valPauzaAlways", 1);
        }
        else
        {
            PlayerPrefs.SetInt("valPauzaAlways", 0);
        }
    }
    //--------------------------------------------------------------------------------
    public int getValSavedLang()
    {
        return PlayerPrefs.GetInt("valSavedLang", 0);
    }
    public void setValSavedLang(int i)
    {
                           
        PlayerPrefs.SetInt("valSavedLang", i);
    }
    //--------------------------------------------------------------------------------
    public void setBtnStatus(int i, int s) // 0,1,2
    {
        if (AppManager.In.appStatus != AppManager.STATUS.FULL) return;
        PlayerPrefs.SetInt(i.ToString(), s);
    }
    public int getBtnStatus(int i)
    {
        return PlayerPrefs.GetInt(i.ToString(), 0);
    }
    public void resetBtnStatus()
    {
        for (int i=0; i < 50; i++)
        {
            setBtnStatus(i, 0);
        }
    }
    public void setUpButtons()
    {

        for (int i = 0; i < Data.In.btnImage.Length; i++)
        {
            int j = getBtnStatus(i);
            if (j == 0) Data.In.btnImage[i].sprite = Data.In.normalButton;
            if (j == 1) Data.In.btnImage[i].sprite = Data.In.playeddButton;
            if (j == 2) Data.In.btnImage[i].sprite = Data.In.markedButton;

        }
    }
    //--------------------------------------------------------------------------------------


    public void setBtnStatusDic(int i, int j) // 0,1,2
    {
        if (AppManager.In.appStatus != AppManager.STATUS.FULL) return;
        PlayerPrefs.SetInt("d" + i.ToString(), j);
        if (j == 0) Data.In.btnImageDCT[i].sprite = Data.In.normalButton;
        if (j == 1) Data.In.btnImageDCT[i].sprite = Data.In.playeddButton;
        if (j == 2) Data.In.btnImageDCT[i].sprite = Data.In.markedButton;
    }
    public int getBtnStatusDic(int i)
    {
        return PlayerPrefs.GetInt("d" + i.ToString(), 0);
    }
    public void resetBtnStatusDic()
    {
        resetWordStatus();
        resetWordVisStatus();

        for (int i = 0; i < 36; i++)
        {
            setBtnStatusDic(i, 0);
        }
    }
    public void setUpButtonsDic()
    {
        for (int i = 0; i < Data.In.btnImageDCT.Length; i++)
        {
            int j = getBtnStatusDic(i);
            if (j == 0) Data.In.btnImageDCT[i].sprite = Data.In.normalButton;
            if (j == 1) Data.In.btnImageDCT[i].sprite = Data.In.playeddButton;
            if (j == 2) Data.In.btnImageDCT[i].sprite = Data.In.markedButton;

        }
    }
    //--------------------------------------------------------------------------------------


    public void setWordStatus(int _i)
    {
        PlayerPrefs.SetInt("word"+_i.ToString(), 1);

    }
    public int getWordStatus(int _i)
    {
        int i = PlayerPrefs.GetInt("word" + _i.ToString(), 0);
        return i;
    }
    public void resetWordStatus()
    {
        for (int i = 0; i < 4000; i++)
        {
            PlayerPrefs.SetInt("word" + i.ToString(), 0);
        }

    }
    //--------------------------------------------------------------------------------------
    public void setButtonDemoMenu1()
    {
        if (AppManager.In.appStatus == AppManager.STATUS.FULL) return;

        for (int i = 0; i < Data.In.btnImage.Length; i++)
        {
            Data.In.btnImage[i].sprite = Data.In.lockedButton;
            if (i == Data.In.DemoLekce1) Data.In.btnImage[i].sprite = Data.In.normalButton;
            if (i == Data.In.DemoLekce2) Data.In.btnImage[i].sprite = Data.In.normalButton;
            
        }
    }
    public void setButtonDemoMenu2()
    {
        if (AppManager.In.appStatus == AppManager.STATUS.FULL) return;

        for (int i = 0; i < Data.In.btnImage.Length; i++)
        {
            Data.In.btnImageDCT[i].sprite = Data.In.lockedButton;
            if (i == Data.In.DemoLekce1) Data.In.btnImageDCT[i].sprite = Data.In.normalButton;
            if (i == Data.In.DemoLekce2) Data.In.btnImageDCT[i].sprite = Data.In.normalButton;
            
        }
    }
    
    //--------------------------------------------------------------------------------------


    public void setWordVisStatus(int _i)
    {
        if (AppManager.In.appStatus != AppManager.STATUS.FULL) return;
        PlayerPrefs.SetInt("Visword" + _i.ToString(), 1);

    }
    public int getWordVisStatus(int _i)
    {
        if (AppManager.In.appStatus != AppManager.STATUS.FULL) return 0;
        int i = PlayerPrefs.GetInt("Visword" + _i.ToString(), 0);
        return i;
    }
    public void resetWordVisStatus()
    {
        for (int i = 0; i < 4000; i++)
        {
            PlayerPrefs.SetInt("Visword" + i.ToString(), 0);
        }

    }
    //--------------------------------------------------------------------------------------





    public bool nextRunResetLogin()
    {
        int i = PlayerPrefs.GetInt("nextRunLoginReset", 0);
        if (i==1)
        {
            PlayerPrefs.SetInt("nextRunLoginReset", 0);
            return true;
        }
        else
        {
            return false;
        }
    }
    public void setNextRunResetLogin()
    {
        PlayerPrefs.SetInt("nextRunLoginReset", 1);
    }
    //--------------------------------------------------------------------------------

}
