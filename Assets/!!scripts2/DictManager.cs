using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DictManager : Singleton<DictManager>
{
    //------------------------------------------------------------------
    public static DictManager Instance
    {
        get { return ((DictManager)instance); }
        set { instance = value; }
    }

    public static DictManager In
    {
        get { return ((DictManager)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------

    public GameObject btnKontrola;
    public GameObject btnNext;
    public GameObject btnHelp;
    public TextMeshProUGUI txCze;
    public TextMeshProUGUI txEng;
    public TMP_InputField txEng2;

    public TextMeshProUGUI txFonetic;

    public Slider progressBar;
    public GameObject reproduktor;
    public GameObject odpovedOK;
    public GameObject odpovedOK2;
    public GameObject odpovedKO;

    public TextMeshProUGUI progresStatus;

    public TextMeshProUGUI txNadpis;
    public TextMeshProUGUI[] txBtns;

    public void startDict(int id)
    {
        DictManager.In.txEng2.enabled = true;
        /*
        if (AppManager.In.appStatus == AppManager.STATUS.DEMO)
        {
            Data.In.butnDictBack.SetActive(false);
            Data.In.butnDictBackDEMO.SetActive(true);
        }
        else
        {
            Data.In.butnDictBack.SetActive(true);
            Data.In.butnDictBackDEMO.SetActive(false);
        }
        */
        Data.In.butnDictBack.SetActive(true);
        Data.In.butnDictBackDEMO.SetActive(false);

        dictData.In.setLekce(id);
        dictData.In.setCurrentID();
        //Save.In.setBtnStatusDic(id, 2); 
        if (Save.In.getWordStatus(currDictData.In.id[currDictData.In.poradi]) == 1)
        {
            odpovedOK2.SetActive(true);
        }
    }



    public int demoLekce = 0;
    public void startDemo()
    {
        startDict(demoLekce);
    }




    public void kontrola(int nn = 0)
    {
        dictData.In.porovnat(nn);
    }

    public void nextWord()
    {
        DictManager.In.txEng2.enabled = true;
        dictData.In.nextID();
        txEng.text = "";
        txEng2.text = "";
        odpovedOK.SetActive(false);
        odpovedOK2.SetActive(false);
        odpovedKO.SetActive(false);
        reproduktor.SetActive(false);

        if (Save.In.getWordStatus(currDictData.In.id[currDictData.In.poradi]) == 1)
        {
            odpovedOK2.SetActive(true);
        }

        //----------------------------------------------------------------------------
        //Save.In.setWordVisStatus(currDictData.In.id[currDictData.In.poradi]);
        //currDictData.In.navstiveno[currDictData.In.poradi] = 1;

}




    public void prevWord()
    {
        DictManager.In.txEng2.enabled = true;
        currDictData.In.poradi--;
        currDictData.In.poradi--;
        if (currDictData.In.poradi < -1)
        {
            currDictData.In.poradi = currDictData.In.pocet-2;
        }
        dictData.In.nextID();
        txEng.text = "";
        txEng2.text = "";
        odpovedOK.SetActive(false);
        odpovedKO.SetActive(false);
        odpovedOK2.SetActive(false);
        reproduktor.SetActive(false);

        if (Save.In.getWordStatus(currDictData.In.id[currDictData.In.poradi]) == 1)
        {
            odpovedOK2.SetActive(true);
        }

    }




    public void help()
    {
        dictData.In.heplID();
        odpovedOK.SetActive(false);
        odpovedKO.SetActive(false);
        odpovedOK2.SetActive(false);
        reproduktor.SetActive(true);
    }

    public void setInitBtn()
    {
        btnKontrola.SetActive(true);
        btnNext.SetActive(false);
        btnHelp.SetActive(true);

        odpovedOK.SetActive(false);
        odpovedOK2.SetActive(false);
        odpovedKO.SetActive(false);
        reproduktor.SetActive(false);
    }
    public void setFinBtn()
    {
        btnKontrola.SetActive(false);
        btnNext.SetActive(true);
        btnHelp.SetActive(false);
        odpovedOK2.SetActive(false);

        //odpovedOK.SetActive(false);
        //odpovedKO.SetActive(false);
        //reproduktor.SetActive(false);
    }


    public void sipkaNext()
    {
        nextWord();
    }
    public void sipkaPrev()
    {
        prevWord();
    }




    // Use this for initialization
    void Start () {
        Save.In.setUpButtonsDic();
    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
