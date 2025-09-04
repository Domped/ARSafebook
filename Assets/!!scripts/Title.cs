using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Title : Singleton<Title>
{
    //------------------------------------------------------------------
    public static Title Instance
    {
        get { return ((Title)instance); }
        set { instance = value; }
    }

    public static Title In
    {
        get { return ((Title)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------
    // Use this for initialization


    public int mainCounter = 0;
    //public int mainCounter2 = 0;
    public bool blok = true;



    public bool ignore1x = false;
    public bool isPaused = false;

    public float lastTime = 0;


    public void startTitle()
    {
        mainCounter = -1;
        //mainCounter2 = 0;
        lastTime = 0;
        blok = false;
        ignore1x = false;

    }

    public void resumeNextTitulky()
    {
        Data.In.tt1.reset();
        Data.In.tt2.reset();
        Data.In.tt1B.reset();
        Data.In.tt2B.reset();

        mainCounter++;
        //mainCounter2++;
        lastTime = 0;

        if (mainCounter < 0) mainCounter = 0;

        if (mainCounter == Data.In.bublina_StartTime.Length-1)
        {
            AppManager.In.isLAstPart = true;
            AppManager.In.playNextTrack();
            return;
        }
        Sound.In.setTime(Data.In.bublina_StartTime[mainCounter]);

        isPaused = false;
        ignore1x = true;
    }

    public void resumePrevTitulky()
    {
        Debug.Log("** prev");
        Data.In.tt1.reset();
        Data.In.tt2.reset();
        Data.In.tt1B.reset();
        Data.In.tt2B.reset();

        mainCounter--;
        //mainCounter2--;
        mainCounter--;
        //mainCounter2--;

        if (mainCounter < 0)
        {
            mainCounter = 0;
            //mainCounter2 = 0;
            return;
            //AppManager.In.isLAstPart = true;
            //AppManager.In.playPrevTrack();
            
        }

        Sound.In.setTime(Data.In.bublina_StartTime[mainCounter]);
        Sound.In.resumeTrack();
        isPaused = false;
        ignore1x = true;

     
    }

    public void resumeTitulky()
    {
        Sound.In.resumeTrack();
        //    blok = false;
        isPaused = false;
         ignore1x = true;
    }

    public void replayTitulky()
    {
        mainCounter--;
        //mainCounter2--;

        if (mainCounter < 0) { lastTime = 0;mainCounter = 0;}
        
        //if (mainCounter2 < 0) {lastTime = 0;mainCounter2 = 0; }
        
        
        Sound.In.setTime(lastTime);
        Sound.In.resumeTrack();
        isPaused = false;
        ignore1x = true;
    }


    public int najitNejblizsiIndexKCasu(float _t)
    {

        float   minDelta = 60f;
        int     minIndex = 0;

        for (int i = 0; i < Data.In.bublina_StartTime.Length; i++)
        {

            float delta = Mathf.Abs(Data.In.bublina_StartTime[i] - _t);
            if (delta < minDelta)
            {
                minDelta = delta;
                minIndex = i;
            }

        }

        return minIndex;
    }

    public int najitNejblizsiIndexKCasuB(float _t)
    {

        float minDelta = 60f;
        int minIndex = 0;

        for (int i = 0; i < Data.In.bublina_StartTime.Length; i++)
        {

            float delta = Mathf.Abs(Data.In.bublina_StartTime[i] - _t);
            if (delta < minDelta)
            {
                minDelta = delta;
                minIndex = i;
            }

        }

        return minIndex;
    }


    public float casCurr;// = Sound.In.currentPlayTime;
    public float cas1;// = Data.In.bublina_StartTime[mainCounter];
    public float cas2;// = Data.In.bublina_StartTimeB[mainCounter2];





    void Update() {

        if (blok == true) return;
        if (isPaused == true) return;


        /*
        float rr = Random.Range(0f, 45f);

        Debug.Log("************************************ " + rr);
        Debug.Log(najitNejblizsiIndexKCasu(rr));
        Debug.Log(najitNejblizsiIndexKCasuB(rr));
        */
        casCurr = Sound.In.currentPlayTime;
        if (mainCounter < 0) mainCounter = 0;
        //if (mainCounter2 < 0) mainCounter2 = 0;
        cas1 = Data.In.bublina_StartTime[mainCounter];
        cas2 = Data.In.bublina_StartTime[mainCounter];




        if (Sound.In.currentPlayTime > Data.In.bublina_StartTime[mainCounter])
        {

            
            //string zaloha1B = Data.In.tt1B.text;


            // if (Data.In.pausaVzdy == true && mainCounter>0)
            if (Data.In.pausaVzdy == true && ignore1x == false && mainCounter > 0)
                {
                Sound.In.pauseTrack();
                //Sound.In.setTime(lastTime);
                //blok = true;
                //ignore1x = true;
                isPaused = true;
                //Invoke("resumeTitulky", 5f);
                return;
            }
           ignore1x = false;


                lastTime = Sound.In.currentPlayTime;


            //Data.In.tx1.text = "";
            //Data.In.tx2.text = "";

            Data.In.tx1.color = Color.gray;
            Data.In.tx2.color = Color.gray;

            Data.In.tt1.textToShow = "";
            Data.In.tt2.textToShow = "";
            Data.In.tt1.enabled = false;
            Data.In.tt2.enabled = false;


            if (Data.In.bublina_who[mainCounter] == 1)
            {
                Data.In.tx1.text = "";
                Data.In.tx1.color = Color.black;
                //Data.In.tx1.text = Data.In.bublina_text[mainCounter];
                Data.In.tt1.enabled = true;
                Data.In.tt1.reset();
                Data.In.tt1.textToShow = Data.In.bublina_text[mainCounter];
                if (Data.In.bublina_text.Length == mainCounter + 1)
                {
                    
                    Data.In.tt1.timeToShow = 1f;
                }
                else
                {
                    Data.In.tt1.timeToShow = Data.In.bublina_StartTime[mainCounter + 1] - Data.In.bublina_StartTime[mainCounter];
                }
                Data.In.tt1.StartCoroutine("showText");
                Data.In.tt2.enabled = false;
            }
            else
            {
                Data.In.tx2.text = "";
                Data.In.tx2.color = Color.black;
                //Data.In.tx2.text = Data.In.bublina_text[mainCounter];
                Data.In.tt1.enabled = false;
                Data.In.tt2.enabled = true;
                Data.In.tt2.reset();
                Data.In.tt2.textToShow = Data.In.bublina_text[mainCounter];
                if (Data.In.bublina_text.Length == mainCounter + 1)
                {
                    
                    Data.In.tt2.timeToShow = 1f;
                }
                else
                {
                    Data.In.tt2.timeToShow = Data.In.bublina_StartTime[mainCounter + 1] - Data.In.bublina_StartTime[mainCounter];
                }
                    // Debug.Log(mainCounter + " // " + Data.In.bublina_text[mainCounter] + " // " + Data.In.bublina_EndTime[mainCounter] + " // " + Data.In.bublina_StartTime[mainCounter]);

                 Data.In.tt2.StartCoroutine("showText");
            }

            //mainCounter++;

            if (mainCounter == Data.In.bublina_text.Length) blok = true;

        }



        if (Sound.In.currentPlayTime > Data.In.bublina_StartTime[mainCounter])
        {
            //Data.In.tx1B.text = "";
            //Data.In.tx2B.text = "";


            Data.In.tx1B.color = Color.gray;
            Data.In.tx2B.color = Color.gray;

            Data.In.tt1B.textToShow = "";
            Data.In.tt2B.textToShow = "";
            Data.In.tt1B.enabled = false;
            Data.In.tt2B.enabled = false;


            if (Data.In.bublina_who[mainCounter] == 1)
            {
                Data.In.tx1B.text = "";
                Data.In.tx1B.color = Color.black;

                //Data.In.tx1B.text = Data.In.bublina_textB[mainCounter];
                Data.In.tt1B.enabled = true;
                Data.In.tt1B.reset();

                Data.In.tt1B.textToShow = Data.In.bublina_textB[mainCounter];
                if (Data.In.bublina_textB.Length == mainCounter + 1)
                {
                    
                    Data.In.tt1B.timeToShow = 1f;
                }
                else
                {
                    Data.In.tt1B.timeToShow = Data.In.bublina_StartTime[mainCounter + 1] - Data.In.bublina_StartTime[mainCounter];
                }
                Data.In.tt1B.StartCoroutine("showText");
                Data.In.tt2B.enabled = false;
            }
            else
            {
                Data.In.tx2B.text = "";
                Data.In.tx2B.color = Color.black;

                //Data.In.tx2B.text = Data.In.bublina_textB[mainCounter];
                Data.In.tt1B.enabled = false;
                Data.In.tt2B.enabled = true;
                Data.In.tt2B.reset();
                Data.In.tt2B.textToShow = Data.In.bublina_textB[mainCounter];
                if (Data.In.bublina_textB.Length == mainCounter+1)
                {
                    Data.In.tt2B.timeToShow = 1f;
                }
                else
                {
                    Data.In.tt2B.timeToShow = Data.In.bublina_StartTime[mainCounter+1] - Data.In.bublina_StartTime[mainCounter];
                }
                
                Data.In.tt2B.StartCoroutine("showText");
            }
            mainCounter++;
            if (mainCounter == Data.In.bublina_textB.Length) blok = true;
        }










    }





    void Start()
    {
      //  Data.In.tt1.enabled = false;
     //   Data.In.tt2.enabled = false;
    }
}
