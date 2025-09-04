using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;

//public class Reader : Singleton<Reader>

public class Reader : MonoBehaviour
{
    /*
    //------------------------------------------------------------------
    public static Reader Instance
    {
        get { return ((Reader)instance); }
        set { instance = value; }
    }

    public static Reader In
    {
        get { return ((Reader)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------
    */
    int counter = 0;
    string line;
    ArrayList rawData = new ArrayList();
    ArrayList sortData = new ArrayList();
    string ret = "<br>";

    int pocetBublin = 0;

    void Start()
    {
     //   readTxAsset();
    }

    public void readTxAsset(int _n, int _lang)
    {
        Debug.Log("Cteni dat starou metodou.... ");

        TextAsset txInfo;

        if (_lang == 0)
        {
            txInfo = Data.In.txFileCZ[_n];
        }
        else
        {
            txInfo = Data.In.txFileENG[_n];
        }

        //Debug.Log("******************************************* " + txInfo.name + "  //  " + _n);
        
        if (txInfo != null)
        {

            using (StreamReader sr = new StreamReader(new MemoryStream(txInfo.bytes)))
            {

                //Debug.Log("1111111111111111111111111111111111 ******************************************* ");

                string _tmpStr = "";
                int _tmpCounter = 0;
                bool isWritingText = false;
                counter=0;
                pocetBublin=0;

                while ((line = sr.ReadLine()) != null)
                {

                    //Debug.Log("2222222222222222221111111111111111111111111111111111 ******************************************* ");

                    //System.Console.WriteLine(line);
                    if (line == "" || line == "*")
                    {
                        continue;
                    }

                    if (line == "...->TextEnd")
                    {
                        isWritingText = false;
                        rawData.Add(_tmpStr + ";" + _tmpCounter.ToString());
                        counter++;
                        continue;
                    }

                    if (isWritingText)
                    { 
                        if (_tmpCounter == 0)
                        {
                            _tmpStr = "tx;" + line;
                        }
                        else
                        {
                            _tmpStr = _tmpStr + ret + line;
                        }
                        
                        _tmpCounter++;
                        continue;
                    }

                    if (line == "...TextStart->")
                    {
                        isWritingText = true;
                        _tmpCounter = 0;
                        _tmpStr = "";
                        pocetBublin++;
                        continue;
                    }


                    rawData.Add(line);
                    counter++;

                }
                sr.Close();
            }

            for (int i = 0; i < rawData.Count; i++)
            {

               // Debug.Log(i.ToString() + " // " + rawData[i].ToString());

                if ((rawData[i].ToString()).IndexOf("->Chris->") > 0) rawData[i] = "bb1;" + rawData[i].ToString();
                if ((rawData[i].ToString()).IndexOf("->Karolina->") > 0) rawData[i] = "bb2;" + rawData[i].ToString();

                rawData[i] = (rawData[i].ToString()).Replace("---------------------------------------------------------ZVUK START->", "ss;");
                rawData[i] = (rawData[i].ToString()).Replace("---------------------------------------------------------ZVUK KONEC->", "se;");
                rawData[i] = (rawData[i].ToString()).Replace("->", ";");

            }

            //Debug.Log(pocetBublin);


            if (_lang == 0)
            {
                Data.In.bublina_StartTime = new float[pocetBublin];
                Data.In.bublina_EndTime = new float[pocetBublin];
                Data.In.bublina_who = new int[pocetBublin];
                Data.In.bublina_text = new string[pocetBublin];
            }
            else
            {
                Data.In.bublina_StartTimeB = new float[pocetBublin];
                Data.In.bublina_EndTimeB = new float[pocetBublin];
                Data.In.bublina_whoB = new int[pocetBublin];
                Data.In.bublina_textB = new string[pocetBublin];
            }


            /*Debug.Log(" ************************************************************************* ");
            Debug.Log(" ************************************************************************* ");
            Debug.Log(" ************************************************************************* ");
            Debug.Log(" ************************************************************************* ");
            Debug.Log(" ************************************************************************* ");*/


            // Data.In.
            if (_lang == 0)
            {
                int bbCitac = 0;
                    for (int i = 0; i < rawData.Count; i++)
                
                    {




                    //Debug.Log(i.ToString() + " // " + rawData[i].ToString());


                            string[] _s = (rawData[i].ToString()).Split(';');
                            if (_s[0] == "bb1" || _s[0] == "bb2")
                            {



                                int.TryParse(_s[1], out bbCitac);
                                bbCitac--;

                        float f1;
                                float f2;
                                float.TryParse(_s[4], out f1);
                                float.TryParse(_s[5], out f2);
                               // Debug.Log(bbCitac + " // " + pocetBublin + " // " + i);
                                Data.In.bublina_StartTime[bbCitac] = f1;
                                Data.In.bublina_EndTime[bbCitac] = f2;
                                if (_s[0] == "bb1") Data.In.bublina_who[bbCitac] = 1;
                                if (_s[0] == "bb2") Data.In.bublina_who[bbCitac] = 2;

                            }
                            if (_s[0] == "tx")
                            {
                                Data.In.bublina_text[bbCitac] = _s[1];
                            }


                        }

            }
            else
            {
                int bbCitac = 0;
                for (int i = 0; i < rawData.Count; i++)
             
                    {



                    //Debug.Log(i.ToString() + " // " + rawData[i].ToString());


                    string[] _s = (rawData[i].ToString()).Split(';');
                    if (_s[0] == "bb1" || _s[0] == "bb2")
                    {

                       // Debug.Log(bbCitac + " // " + pocetBublin + " // " + i);

                        int.TryParse(_s[1], out bbCitac);
                        bbCitac--;

                        float f1;
                        float f2;
                        float.TryParse(_s[4], out f1);
                        float.TryParse(_s[5], out f2);
                        Data.In.bublina_StartTimeB[bbCitac] = f1;
                        Data.In.bublina_EndTimeB[bbCitac] = f2;
                        if (_s[0] == "bb1") Data.In.bublina_whoB[bbCitac] = 1;
                        if (_s[0] == "bb2") Data.In.bublina_whoB[bbCitac] = 2;

                    }
                    if (_s[0] == "tx")
                    {
                        Data.In.bublina_textB[bbCitac] = _s[1];
                    }


                }





            }









            /*
            Debug.Log(" ************************************************************************* ");
            Debug.Log(" ************************************************************************* ");


            for (int i = 0; i < pocetBublin; i++)
            {

                Debug.Log(Data.In.bublina_StartTime[i]);
                Debug.Log(Data.In.bublina_EndTime[i]);
                Debug.Log(Data.In.bublina_who[i]);
                Debug.Log(Data.In.bublina_text[i]);
                Debug.Log(" ************************************************************************* ");
                Debug.Log(" ************************************************************************* ");

            }
            */
        }
        else
        {
            Debug.LogError("////////////////////////// txt null");
        }

    }
}


/*
public void readParse()
{

}


*/

/*
public TextMeshPro tx;

public data _d;

// Use this for initialization
void Start () {


//    tx.text = "aaaa";
//    Start22();

}










void Start22()
{


  //   TextAsset level = Resources.Load<TextAsset>(_d.txFileCZ[1]);

   // TextAsset level = Resources.Load()



    //    <TextAsset>(_d.txFileCZ[1]);


    //   TextAsset level = Resources.Load<TextAsset>("Levels/" + levelName);


    ///Debug.Log(level.ToString());
    Debug.Log(_d.txFileCZ[1].ToString());
    TextAsset level = _d.txFileCZ[1];
    if (level != null)
{
 using(StreamReader sr = new StreamReader(new MemoryStream(level.bytes)))
 {
            tx.text = sr.ReadLine();
 }
}


}
















// Update is called once per frame
void Update () {

}
*/
/*
void Start()
{



    readTxAsset();

}

}*/
