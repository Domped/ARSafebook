using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AppManager : Singleton<AppManager>
{
    //------------------------------------------------------------------
    public static AppManager Instance
    {
        get { return ((AppManager)instance); }
        set { instance = value; }
    }

    public static AppManager In
    {
        get { return ((AppManager)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------

    public bool newParsingMethod = true;
    public bool doExport = false;
    public bool debugData = false;

    public enum STATES // stavy aplikace
    {
        APP_STARTED,
        TRACK_IS_PLAYNG,
        TRACK_IS_FINISHED,
        TRACK_IS_CANCELED,
        TRACK_IS_PAUSED_BY_USER,
        TRACK_IS_PAUSED_BY_SET

    }
    public enum SETS // nastaveni prehravani
    {
        CONTINUAL,
        PAUSE
    }
    public enum LANG // nastaveni reci
    {
        ENG,
        CZ
    }
    public enum STATUS // nastaveni prav
    {
        DEMO,
        FULL,
        BOUGHT,
        REGISTERED
    }

    public enum WINDOW // status oken
    {
        LOGIN,
        DEMOMENU,
        CHOOSE,
        BUTTONS,
        CONVERSATION,
        BUTTONS2,
        DICTIONARY,
        SETTINGS,
        SOUNDNOTIF1,
        SOUNDNOTIF2,
        CONFIRMDELETE,
        INAPPPURCHASE
    }

    public void copyName()
    {
        Data.In.txSettingsName.text = Data.In.logedUserName.text;
    }
    public void copyName2()
    {
        Data.In.txSettingsName.text = Data.In.ti1Name.text;         
    }

    void Start()
    {

        Data.In.resetButtonScript.color = Data.In.disabledButtonColor;
        Data.In.resetButtonButtonScript.enabled = false;

        if (Save.In.nextRunResetLogin())
        {
            Save.In.deleteLoginData();
        }
        loginCHECK();
        currentLang = Save.In.getValSavedLang();





        if (Save.In.getValSavedLang() == 0)
        {
            appLang = LANG.ENG;
            //setLang(0);
        }
        else
        {
            appLang = LANG.CZ;
            //setLang(1);
        }








        //Debug.Log("currentLang  " + currentLang);
        Save.In.setUpButtons();
        //Debug.Log("currentLang  " + currentLang);
        closeHelpScreen();
        //Debug.Log("currentLang  " + currentLang);
        /*
        Data.In.btnLang1.setStatus(0);
        Data.In.btnLang2.setStatus(0);
        Data.In.btnPauseMode.setStatus(false);
        */

        //setSwitches();

        setLang(Save.In.getValSavedLang());
        //Debug.Log("currentLang  " + currentLang);
        //Debug.Log("*****************  " + Save.In.getValSavedLang() + " // " + Save.In.getValPauzaAlways());

        Data.In.pausaVzdy = Save.In.getValPauzaAlways();
        if (Data.In.pausaVzdy == true)
        {
            appSets = SETS.PAUSE;
        }
        else
        {
            appSets = SETS.CONTINUAL;
        }
        AppManager.In.appState = AppManager.STATES.APP_STARTED;
        //Debug.Log("currentLang  " + currentLang);
    }

    void setSwitches()
    {
        if (Save.In.getValSavedLang() == 0)
        {
            appLang = LANG.ENG;
            //setLang(0);
        }
        else
        {
            appLang = LANG.CZ;
            //setLang(1);
        }
        
        Data.In.btnLang1.setStatus(Save.In.getValSavedLang());
        Data.In.btnLang2.setStatus(Save.In.getValSavedLang());
        Data.In.btnPauseMode.setStatus(Save.In.getValPauzaAlways());
    }

    public int demoID = 0;
    




    public void startTrack(int id)
    {
        bool playDemo = false;

        if (id == Data.In.DemoLekce1 && appStatus == STATUS.DEMO) playDemo = true;
        if (id == Data.In.DemoLekce2 && appStatus == STATUS.DEMO) playDemo = true;

        if (appStatus == STATUS.DEMO && playDemo == false) return;


        Stop();
        closeHelpScreen();

        if (Data.In.btnImage[id].sprite.name == "appka_4English_0019_Button-demo" && appStatus == STATUS.FULL)
        {
            Data.In.btnImage[id].sprite = Data.In.playeddButton;
            Save.In.setBtnStatus(id,1);
        }

        Data.In.currentTrack = id;
        Data.In.hetaderText.text = Data.In.txFileBTN[Data.In.currentTrack].text;
        // read seaved lang
        //setLang(0);// 0 - anglictina // 1 - cestina
        // read pauzovani
        // ----------------
        doParse();
        Play();
        doTitle();

        Data.In.tt1.reset();
        Data.In.tt2.reset();
        Data.In.tt1B.reset();
        Data.In.tt2B.reset();

        Title.In.isPaused = false;

        Data.In.tx1.text = "CHRIS";
        Data.In.tx2.text = "KAROLÍNA";
        Data.In.tx1B.text = "CHRIS";
        Data.In.tx2B.text = "KAROLÍNA";

        if (doExport)
        {
            ExportData.In.setupExport(id);
            ExportData.In.addHeader();
            ExportData.In.addContent();
            ExportData.In.addFooter();
            ExportData.In.closeFile();
        }




        showSoudInfo();


    }


    //****************************
    public void showSoudInfo()
    {
        Invoke("showSoudInfo2", 1.3f);
    }

    public void showSoudInfo2()
    {
        if (Helper.firstRun1 == true)
        {
            Data.In.SoundNotif.SetActive(true);
            Helper.firstRun1 = false;
            Data.In.animatorSoundNotif.Play("SoundNotificationDown");
            Invoke("hideSoudInfo", 3f);
            //AppManager.In.setWinSOUND_NOTIF2();
        }
    }
    public void hideSoudInfo()
    {
        CancelInvoke("hideSoudInfo");
        Data.In.animatorSoundNotif.Play("SoundNotificationUp");

        //Data.In.SoundNotif.SetActive(false);


        if (AppManager.In.appWin == AppManager.WINDOW.SOUNDNOTIF1)
        {
            //AppManager.In.setWinCONVERSATION();
        }
        if (AppManager.In.appWin == AppManager.WINDOW.SOUNDNOTIF2)
        {
            //AppManager.In.setWinDICTIONARY();
        }


    }






    //**************************



    public STATES appState = STATES.APP_STARTED;
    public SETS appSets = SETS.CONTINUAL;
    public LANG appLang = LANG.ENG;
    public STATUS appStatus = STATUS.DEMO;
    public WINDOW appWin = WINDOW.LOGIN;


    public void setWinLOGIN()
    {
        appWin = WINDOW.LOGIN;
    }
    public void setWinDEMOMENU()
    {
        appWin = WINDOW.DEMOMENU;
    }
    public void setWinCHOOSE()
    {
        appWin = WINDOW.CHOOSE;
    }

    public void setWinBUTTONS()
    {
        appWin = WINDOW.BUTTONS;
    }
    public void setWinCONVERSATION()
    {
        appWin = WINDOW.CONVERSATION;
    }

    public void setWinBUTTONS2()
    {
        appWin = WINDOW.BUTTONS2;
    }
    public void setWinDICTIONARY()
    {
        appWin = WINDOW.DICTIONARY;
    }
    public void setWinCONFIRMDELETE()
    {
        appWin = WINDOW.CONFIRMDELETE;
    }
    public void setWinINAPPPURCHASE()
    {
        appWin = WINDOW.INAPPPURCHASE;
    }

    public void setWinCONVERSATION_BACK()
    {
        if (appStatus == STATUS.DEMO)
        {
            appWin = WINDOW.LOGIN;
        } 
        else
        {
            appWin = WINDOW.BUTTONS;
        }
    }

    public void setWinSETTINGS()
    {
        appWin = WINDOW.SETTINGS;
    }

    public void setWinSOUND_NOTIF1()
    {
        appWin = WINDOW.SOUNDNOTIF1;
    }
    public void setWinSOUND_NOTIF2()
    {
        appWin = WINDOW.SOUNDNOTIF2;
    }
    //------------------------------------------------------------------------------------------
    public void playNextTrack()
    {
        if (Title.In.mainCounter != (Data.In.bublina_StartTime.Length - 1)) isLAstPart = false;

        if (appSets == SETS.PAUSE && Title.In.mainCounter == (Data.In.bublina_StartTime.Length-1))
        {
            isLAstPart = true;
        }

        if (appSets == SETS.CONTINUAL || isLAstPart)
        {

            Data.In.currentTrack++;


            //------------------------------------------------------------
            if (appStatus == STATUS.DEMO) //  || isLAstPart
            {
                if (demoID == 0)
                {
                    demoID = 1;
                    //startTrack(Data.In.DemoLekce2);
                    Data.In.currentTrack = Data.In.DemoLekce2;
                }
                else
                {
                    demoID = 0;
                    //startTrack(Data.In.DemoLekce1);
                    Data.In.currentTrack = Data.In.DemoLekce1;
                }

            }
            //------------------------------------------------------------        


            if (Data.In.audioList.Length == Data.In.currentTrack) Data.In.currentTrack = 0;
            startTrack(Data.In.currentTrack);
            //Data.In.slideSceenGo.transform.position = new Vector3(-1384f, 0, 0);
            //Data.In.slideSceen
            Data.In.slideSceen.Play("slideScreen_right");
        }
        if (appSets == SETS.PAUSE && !isLAstPart)
        {
            if (AppManager.In.appState == AppManager.STATES.TRACK_IS_PAUSED_BY_SET)
            {
                Title.In.resumeTitulky();
            }
            else
            {
                Title.In.mainCounter--;
                Title.In.resumeNextTitulky();
            }
        }
        isLAstPart = false;

    }


    void playTrackInner(int id)
    {


    }

















    bool firstClicked = false;
    float delay = 2f;
    void resetFirstClicked()
    {
        firstClicked = false;
    }
    public void playPrevTrack()
    {
        //if (appSets == SETS.CONTINUAL && )




        if (appSets == SETS.CONTINUAL)
        {
            if (firstClicked == false)
            {
                firstClicked = true;
                Invoke("resetFirstClicked", delay);
                startTrack(Data.In.currentTrack);
                //Data.In.slideSceenGo.transform.position = new Vector3(2692f, 0, 0);
                //Data.In.slideSceen.Play("slideScreen_left");
            }
            else
            {
                Data.In.currentTrack--;

                //------------------------------------------------------------
                if (appStatus == STATUS.DEMO)
                {
                    if (demoID == 0)
                    {
                        demoID = 1;
                        //startTrack(Data.In.DemoLekce2);
                        Data.In.currentTrack = Data.In.DemoLekce2;
                        //Data.In.slideSceen.Play("slideScreen_left");
                    }
                    else
                    {
                        demoID = 0;
                        //startTrack(Data.In.DemoLekce1);
                        Data.In.currentTrack = Data.In.DemoLekce1;
                        //Data.In.slideSceen.Play("slideScreen_left");
                    }

                }
                //------------------------------------------------------------  

                if (Data.In.currentTrack == -1) Data.In.currentTrack = Data.In.audioList.Length - 1;
                startTrack(Data.In.currentTrack);
                firstClicked = false;
                CancelInvoke("resetFirstClicked");
                Data.In.slideSceen.Play("slideScreen_left");
            }
        }
        if (appSets == SETS.PAUSE)
        {
            if (firstClicked == false)
            {
                firstClicked = true;
                Invoke("resetFirstClicked", delay);
                //startTrack(Data.In.currentTrack);
                //Data.In.slideSceenGo.transform.position = new Vector3(2692f, 0, 0);
                //Data.In.slideSceen.Play("slideScreen_left");
                Title.In.replayTitulky();
            }
            else
            {

                firstClicked = false;
                CancelInvoke("resetFirstClicked");

                Debug.Log("count " + Title.In.mainCounter);

                if (Title.In.mainCounter == 1)
                {
                    goBackWhenPause();
                    return;
                }
                


                Title.In.resumePrevTitulky();

                
            }
            
        }



    }
    //------------------------------------------------------------------------------------------
    public void goBackWhenPause()
    {
        Data.In.currentTrack--;

        //------------------------------------------------------------
        if (appStatus == STATUS.DEMO)
        {
            if (demoID == 0)
            {
                demoID = 1;
                //startTrack(Data.In.DemoLekce2);
                Data.In.currentTrack = Data.In.DemoLekce2;
                //Data.In.slideSceen.Play("slideScreen_left");
            }
            else
            {
                demoID = 0;
                //startTrack(Data.In.DemoLekce1);
                Data.In.currentTrack = Data.In.DemoLekce1;
                //Data.In.slideSceen.Play("slideScreen_left");
            }

        }
        //------------------------------------------------------------  

        if (Data.In.currentTrack == -1) Data.In.currentTrack = Data.In.audioList.Length - 1;
        startTrack(Data.In.currentTrack);
        firstClicked = false;
        CancelInvoke("resetFirstClicked");
        Data.In.slideSceen.Play("slideScreen_left");
    }




    public bool isLAstPart = false;

    public void trackFinished()
    {
        Data.In.trackIsPlaying = false;
        Debug.Log("*************************************** track finished");
        isLAstPart = true;
        if (appStatus == STATUS.FULL)
        {
            Data.In.btnImage[Data.In.currentTrack].sprite = Data.In.markedButton;
        }
        
        Save.In.setBtnStatus(Data.In.currentTrack, 2);
        if (appSets == SETS.CONTINUAL)
        {
            playNextTrack();
        }

    }
    public void trackCanceled()
    {
        Data.In.trackIsPlaying = false;
        Debug.Log("*************************************** track canceled");
    }

    public void setPauzaAlways()
    {
        Data.In.pausaVzdy = Save.In.getValPauzaAlways();
        Data.In.pausaVzdy = !Data.In.pausaVzdy;
        Save.In.setValPauzaAlways(Data.In.pausaVzdy);
        if (Data.In.pausaVzdy == true)
        {
            appSets = SETS.PAUSE;
        }
        else
        {
            appSets = SETS.CONTINUAL;
            //Resume();
            //Title.In.resumeTitulky();
            if (!isLAstPart)
            {
                Title.In.resumeTitulky();
            }
            else
            {
                playNextTrack();
            }
            
            //Debug.Log("**********************************************  continue");
        }
        setSwitches();
    }




    // Update is called once per frame
    void Update ()
    {


        /*
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Data.In.pausaVzdy = true;//!Data.In.pausaVzdy;
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            Data.In.pausaVzdy = false;//!Data.In.pausaVzdy;
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            //replay Last
            Title.In.replayTitulky();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Title.In.resumeTitulky();
        }
        if (Input.GetKeyDown(KeyCode.U))
        {
            //stop after track
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            //continue after track
        }
        if (Input.GetKeyDown(KeyCode.O))
        {
            //RESET SAVE
        }
        */

    }


    void doParse()
    {
        if (newParsingMethod)
        {

            DoParse.In.setVals(Data.In.currentTrack);


            if (debugData)
            {
                Debug.Log("Stopa cislo:  " + Data.In.currentTrack);
                if (Data.In.bublina_who.Length != Data.In.bublina_whoB.Length)
                {
                    //Debug.Log("************** NEshoduje se pocet bublin");
                }
                else
                {
                    for (int i = 0; i < Data.In.bublina_who.Length; i++)
                    {
                        //if (Data.In.bublina_who[i] != Data.In.bublina_whoB[i]) Debug.Log("Bubliny - rozdil na miste: " + i.ToString());
                    }
                }
            


                if (Data.In.bublina_StartTime.Length != Data.In.bublina_StartTimeB.Length)
                {
                    //Debug.Log("************** NEshoduje se pocet startu casu");
                }
                /*
                else
                {
                    for (int i = 0; i < Data.In.bublina_who.Length; i++)
                    {
                        if (Data.In.bublina_who[i] != Data.In.bublina_whoB[i]) Debug.Log("Bubliny - rozdil na miste: " + i.ToString());
                    }
                }
                */

            }
            return;
        }

        //Reader.In.readTxAsset(Data.In.currentTrack, 0);
        //Reader.In.readTxAsset(Data.In.currentTrack, 1);
        Reader _d1 = Data.In.rederGO1.AddComponent<Reader>();
        if (_d1 != null) Destroy(_d1);
        Reader _d2 = Data.In.rederGO2.AddComponent<Reader>();
        if (_d2 != null) Destroy(_d2);

        Data.In.rederGO1.AddComponent<Reader>().readTxAsset(Data.In.currentTrack, 0);
        Data.In.rederGO2.AddComponent<Reader>().readTxAsset(Data.In.currentTrack, 1);

        // Sound.In.startPlayTrack(Data.In.currentTrack);


    }

    void doTitle()
    {
        Title.In.startTitle();
    }



    public void Play()
    {
        isLAstPart = false;
        Sound.In.startPlayTrack(Data.In.currentTrack);
    }
    public void Stop()
    {
        Sound.In.stopTrack();
    }
    public void Pause()
    {
        Sound.In.pauseTrack();
    }
    public void Resume()
    {
        isLAstPart = false;
        Sound.In.resumeTrack();
    }


    public void appPause()
    {
        //Time.timeScale = 0f;
        Sound.In.pauseTrack();
    }
    public void appResume()
    {
        isLAstPart = false;
        //Time.timeScale = 1f;
        Sound.In.resumeTrack();
    }

    public int currentLang = 0;


    void setLang(int i)
    {

        Debug.Log("AM **** setLang(int i) " + i);

        if (appLang == LANG.CZ)
        {
            //Save.In.setValSavedLang(1);
            currentLang = 1;
            Data.In.tx1.enabled = true;
            Data.In.tx2.enabled = true;
            Data.In.tx1B.enabled = false;
            Data.In.tx2B.enabled = false;

        }
        else
        {
            //Save.In.setValSavedLang(0);
            currentLang = 0;
            Data.In.tx1.enabled = false;
            Data.In.tx2.enabled = false;
            Data.In.tx1B.enabled = true;
            Data.In.tx2B.enabled = true;
        }
        setSwitches();
    }

    public void switchLang()
    {
        if (currentLang == 1)
        {
            appLang = LANG.ENG;
            Save.In.setValSavedLang(0);
            currentLang = 0;
            setLang(0);  
        }
        else
        {
            appLang = LANG.CZ;
            Save.In.setValSavedLang(1);
            currentLang = 1;
            setLang(1);
        }
    }


    public void setVolume()
    {
        Sound.In.setVolume();
    }


    public void setButtonColorWhite()
    {
        ColorBlock cb = Data.In.buttonSetting.colors;
        cb.normalColor = Data.In.btmMenuNormal;
        cb.pressedColor = Data.In.btmMenuNormal;
        cb.highlightedColor = Data.In.btmMenuNormal;
        Data.In.buttonSetting.colors = cb;
    }

    public void setButtonColorGray()
    {
        ColorBlock cb = Data.In.buttonSetting.colors;
        cb.normalColor = Data.In.btmMenuPresed;
        cb.pressedColor = Data.In.btmMenuPresed;
        cb.highlightedColor = Data.In.btmMenuPresed;
        Data.In.buttonSetting.colors = cb;
    }

    public void startAppFull()
    {
        appStatus = STATUS.FULL;
        Data.In.backButton.SetActive(true);
        //Data.In.backButtonDemo.SetActive(false);

    }

    public void setAppDemo()
    {
        appStatus = STATUS.DEMO;
        Data.In.backButton.SetActive(true);
        //Data.In.backButtonDemo.SetActive(true);
        //startTrack(Data.In.DemoLekce1);
        demoID = 0;
    }

    public void startAppDemo()
    {
        appStatus = STATUS.DEMO;
        Data.In.backButton.SetActive(false);
        Data.In.backButtonDemo.SetActive(true);
        startTrack(Data.In.DemoLekce1);
        demoID = 0;
    }


    public void openLink()
    {
        Application.OpenURL(Data.In.linkTo4ENG);  
    }

    public void openLink2()
    {
        Application.OpenURL(Data.In.linkTo4ENG2);
    }

    public void resetSavedData()
    {
        //Save.In.clearAll();
        Save.In.resetBtnStatus();
        Save.In.resetBtnStatusDic();
        Save.In.setUpButtons();
        Save.In.setValPauzaAlways(false);
        Save.In.setValSavedLang(0);
        Invoke("reloadApp", 0.3f);
    }

    public void resetLoginData()
    {
        Save.In.deleteLoginData();
        Invoke("reloadApp", 0.3f);
    }

    public void reloadApp()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    //---------------------------------------------------------------------------
    public void loginCHECK()
    {
        /*
        if (Save.In.getLoginUser() == "")
        {
            setupScreenNOTLoged();           
        }
        else
        {
            setupScreenLoged();
            Validity.In.tryToValidate();
            Data.In.resetButtonScript.color = Data.In.enabledButtonColor;
            Data.In.resetButtonButtonScript.enabled = true;
        }
        */
        setupScreenLoged();
    }

    public void loginDONE_OK(string u, string p)
    {
        Debug.Log("login OK");
        Save.In.setLoginData(u, p);
        Invoke ("setupScreenLoged", 1f);
        AppManager.In.appStatus = AppManager.STATUS.FULL;
    }

    public void loginDONE_KO()
    {
        Debug.Log("login KO");
        Save.In.deleteLoginData();
        setupScreenNOTLoged();
        AppManager.In.appStatus = AppManager.STATUS.DEMO;
    }

    public void setupScreenLoged()
    {
        Data.In.loged.SetActive(true);
        Data.In.notLoged.SetActive(false);
        Data.In.logedUserName.text = Save.In.getLoginUser();
        AppManager.In.appStatus = AppManager.STATUS.FULL;
    }
    public void setupScreenNOTLoged()
    {
        Data.In.loged.SetActive(false);
        Data.In.notLoged.SetActive(true);
        AppManager.In.appStatus = AppManager.STATUS.DEMO;
    }
    //---------------------------------------------------------------------------
    public void closeHelpScreen()
    {
        Data.In.helpWin.SetActive(false);
    }
    public void openHelpScreen()
    {
        Data.In.helpWin.SetActive(true);
    }
}   

