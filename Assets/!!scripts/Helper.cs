using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Helper : Singleton<Helper>
{
    public static bool firstRun1 = true;
    public static bool firstRun2 = true;
    //------------------------------------------------------------------
    public static Helper Instance
    {
        get { return ((Helper)instance); }
        set { instance = value; }
    }

    public static Helper In
    {
        get { return ((Helper)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
