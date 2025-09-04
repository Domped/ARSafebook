using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour {
	
	public GameObject pausePanel;
	public GameObject pauseBtn;
	public GameObject playBtn;

	void Start()
	{
		pausePanel.SetActive(false);
		playBtn.SetActive(false);
	}

	public void PauseGame()
	{
        Debug.Log("***************************  pressed");
        if (AppManager.In.appState != AppManager.STATES.TRACK_IS_PLAYNG) return;
        //AppManager.In.Pause();
		//Time.timeScale = 0;
		pausePanel.SetActive(true);
		playBtn.SetActive(true);
		pauseBtn.SetActive(false);
        Data.In.tt1.pause();
        Data.In.tt2.pause();
        Data.In.tt1B.pause();
        Data.In.tt2B.pause();
    } 
	public void ContinueGame()
	{
        //AppManager.In.Resume();
        //Time.timeScale = 1;
        pausePanel.SetActive(false);
		playBtn.SetActive(false);
		pauseBtn.SetActive(true);
        Data.In.tt1.resume();
        Data.In.tt2.resume();
        Data.In.tt1B.resume();
        Data.In.tt2B.resume();

    }

}