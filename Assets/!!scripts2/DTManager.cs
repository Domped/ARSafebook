using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DTManager : Singleton<DTManager>
{
    //------------------------------------------------------------------
    public static DTManager Instance
    {
        get { return ((DTManager)instance); }
        set { instance = value; }
    }

    public static DTManager In
    {
        get { return ((DTManager)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------

    public void startLekce(int i)
    {
        
    }

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
