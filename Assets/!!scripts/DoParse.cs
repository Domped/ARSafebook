using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoParse : Singleton<DoParse>
{
    //------------------------------------------------------------------
    public static DoParse Instance
    {
        get { return ((DoParse)instance); }
        set { instance = value; }
    }

    public static DoParse In
    {
        get { return ((DoParse)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------
    /*
	void Start () {
		
	}

	void Update () {
		
	}
    */
    public void setVals(int _i)
    {
        //Debug.Log("Cteni dat NOVOU metodou.... ");

        if (_i == 0)
        {
            GetComponent<Export_0>().setUp();
            return;
        }
        if (_i == 1)
        {
            GetComponent<Export_1>().setUp();
            return;
        }
        if (_i == 2)
        {
            GetComponent<Export_2>().setUp();
            return;
        }
        if (_i == 3)
        {
            GetComponent<Export_3>().setUp();
            return;
        }
        if (_i == 4)
        {
            GetComponent<Export_4>().setUp();
            return;
        }
        if (_i == 5)
        {
            GetComponent<Export_5>().setUp();
            return;
        }
        if (_i == 6)
        {
            GetComponent<Export_6>().setUp();
            return;
        }
        if (_i == 7)
        {
            GetComponent<Export_7>().setUp();
            return;
        }
        if (_i == 8)
        {
            GetComponent<Export_8>().setUp();
            return;
        }
        if (_i == 9)
        {
            GetComponent<Export_9>().setUp();
            return;
        }
        if (_i == 10)
        {
            GetComponent<Export_10>().setUp();
            return;
        }
        if (_i == 11)
        {
            GetComponent<Export_11>().setUp();
            return;
        }
        if (_i == 12)
        {
            GetComponent<Export_12>().setUp();
            return;
        }
        if (_i == 13)
        {
            GetComponent<Export_13>().setUp();
            return;
        }
        if (_i == 14)
        {
            GetComponent<Export_14>().setUp();
            return;
        }
        if (_i == 15)
        {
            GetComponent<Export_15>().setUp();
            return;
        }
        if (_i == 16)
        {
            GetComponent<Export_16>().setUp();
            return;
        }
        if (_i == 17)
        {
            GetComponent<Export_17>().setUp();
            return;
        }
        if (_i == 18)
        {
            GetComponent<Export_18>().setUp();
            return;
        }

        if (_i == 19)
        {
            GetComponent<Export_19>().setUp();
            return;
        }
        if (_i == 20)
        {
            GetComponent<Export_20>().setUp();
            return;
        }
        if (_i == 21)
        {
            GetComponent<Export_21>().setUp();
            return;
        }
        if (_i == 22)
        {
            GetComponent<Export_22>().setUp();
            return;
        }
        if (_i == 23)
        {
            GetComponent<Export_23>().setUp();
            return;
        }
        if (_i == 24)
        {
            GetComponent<Export_24>().setUp();
            return;
        }
        if (_i == 25)
        {
            GetComponent<Export_25>().setUp();
            return;
        }
        if (_i == 26)
        {
            GetComponent<Export_26>().setUp();
            return;
        }
        if (_i == 27)
        {
            GetComponent<Export_27>().setUp();
            return;
        }
        if (_i == 28)
        {
            GetComponent<Export_28>().setUp();
            return;
        }
        if (_i == 29)
        {
            GetComponent<Export_29>().setUp();
            return;
        }
        if (_i == 30)
        {
            GetComponent<Export_30>().setUp();
            return;
        }
        if (_i == 31)
        {
            GetComponent<Export_31>().setUp();
            return;
        }
        if (_i == 32)
        {
            GetComponent<Export_32>().setUp();
            return;
        }
        if (_i == 33)
        {
            GetComponent<Export_33>().setUp();
            return;
        }
        if (_i == 34)
        {
            GetComponent<Export_34>().setUp();
            return;
        }
        if (_i == 35)
        {
            GetComponent<Export_35>().setUp();
            return;
        }






    }


}
