using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class currDictData : Singleton<currDictData>
{


    //------------------------------------------------------------------
    public static currDictData Instance
    {
        get { return ((currDictData)instance); }
        set { instance = value; }
    }

    public static currDictData In
    {
        get { return ((currDictData)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------

    public int[] id;// = new int[3235];
    public int[] idL;// = new int[3235];
    public int[] idKurz;// = new int[3235];
    public int[] idLekce;// = new int[3235];

    public string[] ang;// = new string[3235];
    public string[] fonet;// = new string[3235];
    public string[] cesky;// = new string[3235];
    public string[] zvuk;// = new string[3235];

    public int[] spravneOdpoveti;
    public int[] navstiveno;

    public int pocet = 0;
    public int poradi = -1;

    public void copyData(int _od, int _do)
    {
        pocet = _do - _od;

        id = new int[pocet];
        idL = new int[pocet];
        idKurz = new int[pocet];
        idLekce = new int[pocet];

        ang = new string[pocet];
        fonet = new string[pocet];
        cesky = new string[pocet];
        zvuk = new string[pocet];

        spravneOdpoveti = new int[pocet];
        navstiveno = new int[pocet];

        int j = -1;
        for (int i = _od; i < _do; i++)
        {
            j++;
            id[j] = dictData.In.id[i];
            idL[j] = dictData.In.idL[i];
            idKurz[j] = dictData.In.idKurz[i];
            idLekce[j] = dictData.In.idLekce[i];

            ang[j] = dictData.In.ang[i];
            fonet[j] = dictData.In.fonet[i];
            cesky[j] = dictData.In.cesky[i];
            zvuk[j] = dictData.In.zvuk[i];

            if (Save.In.getWordStatus(dictData.In.id[i]) == 1)
            {
                spravneOdpoveti[j] = 1;
            }
            else
            {
                spravneOdpoveti[j] = 0;
            }

            if (Save.In.getWordVisStatus(dictData.In.id[i]) == 1)
            {
                navstiveno[j] = 1;
            }
            else
            {
                navstiveno[j] = 0;
            }
        }

        for (int i = 0; i < id.Length; i++)
        {
            zamichat(i,Random.Range(0, id.Length-1));
        }
        poradi = -1;
        DictManager.In.txEng2.text = "";

        showSoudInfo();
    }






    public int pocetSpravnychOdp()
    {
        int sum = 0;
        for (int i = 0; i < spravneOdpoveti.Length; i++)
        {
            sum = sum + spravneOdpoveti[i];
        }
        return sum;
    }
    public int pocetNavstivenychSlov()
    {
        int sum = 0;
        for (int i = 0; i < navstiveno.Length; i++)
        {
            sum = sum + navstiveno[i];
        }
        return sum;
    }

    public void zamichat(int id1, int id2)
    {
        int tmp1 = id[id1];
        int tmp2 = idL[id1];
        int tmp3 = idKurz[id1];
        int tmp4 = idLekce[id1];
        int tmp4b = spravneOdpoveti[id1];

        string tmp5 = ang[id1];
        string tmp6 = fonet[id1];
        string tmp7 = cesky[id1];
        string tmp8 = zvuk[id1];
        //-------------------------
        id[id1] = id[id2];
        idL[id1] = idL[id2];
        idKurz[id1] = idKurz[id2];
        idLekce[id1] = idLekce[id2];
        spravneOdpoveti[id1] = spravneOdpoveti[id2];

        ang[id1] = ang[id2];
        fonet[id1] = fonet[id2];
        cesky[id1] = cesky[id2];
        zvuk[id1] = zvuk[id2];
        //-------------------------
        id[id2] = tmp1;
        idL[id2] = tmp2; 
        idKurz[id2] = tmp3; 
        idLekce[id2] = tmp4;
        spravneOdpoveti[id2] = tmp4b;

        ang[id2] = tmp5; 
        fonet[id2] = tmp6; 
        cesky[id2] = tmp7; 
        zvuk[id2] = tmp8; 
    }


    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
    public void showSoudInfo()
    {
        Invoke("showSoudInfo2", 1.3f);
    }


    public void showSoudInfo2()
    {
        if (Helper.firstRun2 == true)
        {
            Data.In.SoundNotif.SetActive(true);
            Helper.firstRun2 = false;
            Data.In.animatorSoundNotif.Play("SoundNotificationDown");
            Invoke("hideSoudInfo", 3f);
            //AppManager.In.setWinSOUND_NOTIF1();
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




}
