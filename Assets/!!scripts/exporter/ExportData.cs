using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class ExportData : Singleton<ExportData>
{


    //------------------------------------------------------------------
    public static ExportData Instance
    {
        get { return ((ExportData)instance); }
        set { instance = value; }
    }

    public static ExportData In
    {
        get { return ((ExportData)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------



    StreamReader reader;
    StreamWriter writer;
    FileStream  file;

    // Use this for initialization
    void Start () {
     //   file = File.Open("Export.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
      //  writer = new StreamWriter(file);
      //  reader = new StreamReader(file);
    }
    //int i = 0;
	// Update is called once per frame
	void Update () {

        //if (Input.GetKeyUp(KeyCode.A))
        //{
        //    writer.Close();
        //    reader.Close();
        //}
    }

    int currentLecture = 0;
    public void setupExport(int _i)
    {
        currentLecture = _i;
        file = File.Open("Export_" + _i.ToString() + ".cs", FileMode.OpenOrCreate, FileAccess.ReadWrite);
        writer = new StreamWriter(file);
        reader = new StreamReader(file);
    }
    public void addHeader()
    {
        writer.WriteLine("using UnityEngine;");
        writer.WriteLine("public class Export_" + currentLecture + " : MonoBehaviour");
        writer.WriteLine("{");
        writer.WriteLine("public void setUp()");
        writer.WriteLine("{");
    }





    public void addContent()
    {
        int pocet1 = Data.In.bublina_StartTime.Length;
        //int pocet2 = Data.In.bublina_EndTime.Length;
        int pocet3 = Data.In.bublina_who.Length;
        int pocet4 = Data.In.bublina_text.Length;
        writer.WriteLine("int i = 0;");

        //writer.WriteLine("//------- " + pocet1 + " / " + pocet2 + " / " + pocet3 + " / " + pocet4);
        writer.WriteLine("//------- " + pocet1 + " / " +  " / " + pocet3 + " / " + pocet4);

        writer.WriteLine("Data.In.bublina_StartTime = new float[" + pocet1.ToString() + "];");
        //writer.WriteLine("//Data.In.bublina_EndTime = new float[" + pocet2.ToString() + "];");
        writer.WriteLine("Data.In.bublina_who = new int[" + pocet3.ToString() + "];");
        writer.WriteLine("Data.In.bublina_text = new string[" + pocet4.ToString() + "];");


        writer.WriteLine("//---------------------");

        //int pocet1B = Data.In.bublina_StartTimeB.Length;
        //int pocet2B = Data.In.bublina_EndTimeB.Length;
        //int pocet3B = Data.In.bublina_whoB.Length;
        int pocet4B = Data.In.bublina_textB.Length;
        writer.WriteLine("i = 0;");

        //writer.WriteLine("//------- " + pocet1B + " / " + pocet2B + " / " + pocet3B + " / " + pocet4B);
        writer.WriteLine("//------- " + pocet4B);

        //writer.WriteLine("//Data.In.bublina_StartTimeB = new float[" + pocet1B.ToString() + "];");
        //writer.WriteLine("//Data.In.bublina_EndTimeB = new float[" + pocet2B.ToString() + "];");
        //writer.WriteLine("//Data.In.bublina_whoB = new int[" + pocet3B.ToString() + "];");
        writer.WriteLine("Data.In.bublina_textB = new string[" + pocet4B.ToString() + "];");


        writer.WriteLine("//---------------------");

        int pocet = 0;
        string[] lines;

        string[] lines1;
        string[] lines2;
        string[] lines3;
        string[] lines4;


       // if (pocet1 > pocet1B)
       // {
            lines = new string[pocet1];
            lines1 = new string[pocet1];
            lines2 = new string[pocet1];
            lines3 = new string[pocet1];
            lines4 = new string[pocet1];
            pocet = pocet1;
       // }
       // else
       // {
       //     lines = new string[pocet1B];
      //      lines1 = new string[pocet1B];
      //      lines2 = new string[pocet1B];
      //      lines3 = new string[pocet1B];
      //      lines4 = new string[pocet1B];
       //     pocet = pocet1B;
       // }

        for (int i = 0; i < pocet1; i++)
        {
            string s1 = "/*" + i.ToString() + "*/" + "i++;";
            string s2 = "Data.In.bublina_who[i] = " + Data.In.bublina_who[i].ToString() + ";";
            string s3 = "Data.In.bublina_StartTime[i] = " + Data.In.bublina_StartTime[i].ToString() + "f;";
            string s4 = "Data.In.bublina_text[i] = \"" + Data.In.bublina_text[i] + "\";";
            //string s5 = "Data.In.bublina_EndTime[i] = " + Data.In.bublina_EndTime[i].ToString() + "f;";

           //lines[i] = s1 + s2 + s3 + s4;// + s5;
            lines1[i] = s1 + s2;
            lines2[i] = s1 + s3;
            lines3[i] = s1 + s4;
            //lines4[i] = s1 + s5;

            //writer.WriteLine("* " + i + " // " + Data.In.bublina_StartTime[i] + " // " + Data.In.bublina_text[i]);

        }

        for (int i = 0; i < pocet1; i++)
        {
            //string s1 = "/*" + i.ToString() + "*/" + "i++;";
            //string s2 = "Data.In.bublina_whoB[i] = " + Data.In.bublina_whoB[i].ToString() + ";";
            //string s3 = "Data.In.bublina_StartTimeB[i] = " + Data.In.bublina_StartTimeB[i].ToString() + "f;";
            string s4 = "Data.In.bublina_textB[i] = \"" + Data.In.bublina_textB[i] + "\";";
            //string s5 = "Data.In.bublina_EndTimeB[i] = " + Data.In.bublina_EndTimeB[i].ToString() + "f;";
            string sTab = "/***/";
            //lines[i] = lines[i] + s2 + s3 + s4;
            //lines1[i] = lines1[i] + sTab + s2;
            //lines2[i] = lines2[i] + sTab + s3;
            lines3[i] = lines3[i] + sTab + s4;
            //lines4[i] = lines4[i] + sTab + s5;
            //writer.WriteLine("* " + i + " // " + Data.In.bublina_StartTime[i] + " // " + Data.In.bublina_text[i]);

        }


        writer.WriteLine("i = -1;");
        for (int i = 0; i < pocet; i++)
        {
            writer.WriteLine(lines1[i]);
        }
        writer.WriteLine("//---------------------");

        writer.WriteLine("i = -1;");
        for (int i = 0; i < pocet; i++)
        {
            writer.WriteLine(lines2[i]);
        }
        writer.WriteLine("//---------------------");

        writer.WriteLine("i = -1;");
        for (int i = 0; i < pocet; i++)
        {
            writer.WriteLine(lines3[i]);
        }
        writer.WriteLine("//---------------------");
        writer.WriteLine("");
        /*
        writer.WriteLine("i = -1;");
        for (int i = 0; i < pocet; i++)
        {
            writer.WriteLine(lines4[i]);
        }
        writer.WriteLine("//---------------------");
        */









        //for (int i = 0; i < pocet1B; i++)
        // {

        //     writer.WriteLine("* " + i + " // " + Data.In.bublina_StartTimeB[i] + " // " + Data.In.bublina_textB[i]);

        //  }

        //   writer.WriteLine("//---------------------");


        writer.WriteLine("");



    }
    public void addFooter()
    {
        writer.WriteLine("");
        writer.WriteLine("}");
        writer.WriteLine("}");
    }
    public void closeFile()
    {
        writer.WriteLine("");
        writer.Close();
        reader.Close();
    }
}
