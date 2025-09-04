using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Validity : Singleton<Validity>
{
    

    //------------------------------------------------------------------
public static Validity Instance
    {
        get { return ((Validity)instance); }
        set { instance = value; }
    }

    public static Validity In
    {
        get { return ((Validity)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------



    public void tryToValidate()
    {
       //StartCoroutine("ValidityProcess");
    }

    public string user;
    /*
    public IEnumerator ValidityProcess()
    {
        
        WWWForm wwwForm = new WWWForm();
        //user = Data.In.ti1Name.text;
        user = Save.In.getLoginUser();

        wwwForm.AddField("username", user);

        // Create a download object
        WWW download = new WWW(Data.In.linkToGetValidity, wwwForm);

        // Wait until the download is done
        yield return download;

        Debug.Log(download.error);
        Debug.Log(download.text);

        string[] values = download.text.Split(';');

        if (values[0].ToLower() == "ko")
        {
            Debug.Log("validity  ko " + values[0].ToLower() + " // " + user);
            Save.In.setNextRunResetLogin();
        }
        else
        {
            Debug.Log("validity  ok " + values[0].ToLower() + " // " + user);
        }
       
    }
 */



















    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
