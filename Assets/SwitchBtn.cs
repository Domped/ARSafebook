using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class SwitchBtn : MonoBehaviour {

	public Button BtnSwitch;
	//public Text EN;
	public GameObject EN;
	public GameObject CZ;
	public Image OrangeRight;
	public Image OrangeLeft;
	public bool BtnClicked;

	void Start () {
		Button Btn1 = BtnSwitch.GetComponent<Button> ();
		//Btn1.onClick.AddListener (BtnSwitchClicked);

		//OrangeLeft.enabled = false;
		//BtnClicked = false;
		//CZ.SetActive (false);
	}
	void BtnSwitchClicked ()
    {
        Debug.Log("***********  BtnSwitchClicked " + BtnClicked);

		//Debug.Log ("Hello!!");
		if (BtnClicked == false) {
			OrangeRight.enabled = false;
			OrangeLeft.enabled = true;
			EN.SetActive (false);
			CZ.SetActive (true);
			BtnClicked = true;

		} else {
			OrangeRight.enabled = true;
			OrangeLeft.enabled = false;
			EN.SetActive (true);
			CZ.SetActive (false);
			BtnClicked = false;
		}







	}




    public void setStatus(bool _b)
    {
        Debug.Log("***********  setStatus(bool _b) " + _b);

        if (_b == true)
        {
            setStatus(1);
        }
        else
        {
            setStatus(0);
        }
    }

    public void setStatus(int _i)
    {
        Debug.Log("***********  setStatus(int _i) " + _i);

        if (_i == 0)
        {
            OrangeRight.enabled = false;
            OrangeLeft.enabled = true;
            EN.SetActive(false);
            CZ.SetActive(true);
            BtnClicked = false;

        }
        else
        {
            OrangeRight.enabled = true;
            OrangeLeft.enabled = false;
            EN.SetActive(true);
            CZ.SetActive(false);
            BtnClicked = true;
        }



    }








}
