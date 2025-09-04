using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sound : Singleton<Sound>
{
    //------------------------------------------------------------------
    public static Sound Instance
    {
        get { return ((Sound)instance); }
        set { instance = value; }
    }

    public static Sound In
    {
        get { return ((Sound)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------

    public bool isPlayng = false;
    public bool isFinished = false;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update ()
    {
        //Debug.Log(Data.In.aSource.time);
        currentPlayTime = Data.In.aSource.time;

        if (currentPlayTime > 0)
        {
        Data.In.trackStatusSlider1.value = currentPlayTime / Data.In.aSource.clip.length;
        Data.In.trackStatusSlider2.value = currentPlayTime / Data.In.aSource.clip.length;
          //  Debug.Log(Data.In.aSource.clip.length + " // " + currentPlayTime);
        }
        else
        {
            Data.In.trackStatusSlider1.value = 0;
            Data.In.trackStatusSlider2.value = 0;
        }


        /*
        if (isFinished)
        {
            Data.In.trackStatusSlider1.value = 1f;
            Data.In.trackStatusSlider2.value = 1f;
            return;
        }*/
        
     //   isPlayng = false;
     //   isFinished = false;



        if (Mathf.Abs(Data.In.currentTrackLength - currentPlayTime)<0.3f && Data.In.trackIsPlaying)
        {
            isFinished = true;
            isPlayng = true;
            Debug.Log("********************************************************************  finished");
            AppManager.In.appState = AppManager.STATES.TRACK_IS_FINISHED;
            AppManager.In.trackFinished();
            //AppManager.In.appState = AppManager.STATES.TRACK_IS_FINISHED;
        }
    }

    public float currentPlayTime = 0;

    public void startPlayTrack(int id)
    {
        //Debug.Log("----------------------------------- track started");
        Data.In.aSource.clip = Data.In.audioList[id];
        Data.In.aSource.time = 0;
        Data.In.aSource.Play();
        Data.In.currentTrackLength = Data.In.aSource.clip.length;
        Data.In.trackIsPlaying = true;
        isPlayng = false;
        isFinished = false;
        AppManager.In.appState = AppManager.STATES.TRACK_IS_PLAYNG;
        //Debug.Log("track started");
    }

    public void stopTrack()
    {
        Data.In.aSource.Stop();
        AppManager.In.appState = AppManager.STATES.TRACK_IS_PAUSED_BY_USER;
    }

    public void pauseTrack()
    {
        Data.In.aSource.Pause();
        AppManager.In.appState = AppManager.STATES.TRACK_IS_PAUSED_BY_SET;
    }
    public void pauseTrackClickOnScreen()
    {
        //if (AppManager.In.appState == AppManager.STATES.TRACK_IS_PAUSED_BY_SET) return;
        if (AppManager.In.appState != AppManager.STATES.TRACK_IS_PLAYNG) return;
        Data.In.aSource.Pause();
        AppManager.In.appState = AppManager.STATES.TRACK_IS_PAUSED_BY_USER;
    }
    public void resumeTrack()
    {
        Data.In.aSource.Play();
        AppManager.In.appState = AppManager.STATES.TRACK_IS_PLAYNG;
    }

    public void setTime(float _t)
    {
        Data.In.aSource.time = _t;
    }

    public void setVolume()
    {
        Data.In.aSource.volume = Data.In.volumeSlider.value;
    }




}
