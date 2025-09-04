using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class dictData : Singleton<dictData>
{
    //------------------------------------------------------------------
    public static dictData Instance
    {
        get { return ((dictData)instance); }
        set { instance = value; }
    }

    public static dictData In
    {
        get { return ((dictData)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------




    // Use this for initialization
    void Start () {
        ReadData();
    //    InvokeRepeating("getCurrentID", 1f, 0.4f);
    }
	
	// Update is called once per frame
	void Update () {

    }




    public int i = -1;
    public int zaznamu = 3235;
    public int[] id = new int[3235];
    public int[] idL = new int[3235];
    public int[] idKurz = new int[3235];
    public int[] idLekce = new int[3235];

    public string[] ang = new string[3235];
    public string[] fonet = new string[3235];
    public string[] cesky = new string[3235];
    public string[] zvuk = new string[3235];


    public int[] kurzID = new int[94];
    public int[] lekceID = new int[94];
    public int[] startID = new int[94];
    public int[] endID = new int[94];


    public bool finished = false;





    public void ReadData()
    {

        int j, xx;
        i = -1;
        j = 1; i++; id[i] = 1; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "about"; fonet[i] = "/əˈbaʊt/"; cesky[i] = "o (kom, čem)"; zvuk[i] = "about";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2; i++; id[i] = 2; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "afternoon"; fonet[i] = "/ˌɑːftəˈnuːn/"; cesky[i] = "odpoledne"; zvuk[i] = "afternoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3; i++; id[i] = 3; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "beer"; fonet[i] = "/bɪər/"; cesky[i] = "pivo"; zvuk[i] = "beer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 4; i++; id[i] = 4; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "bye"; fonet[i] = "/baɪ/"; cesky[i] = "ahoj, čau"; zvuk[i] = "bye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 5; i++; id[i] = 5; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "cook"; fonet[i] = "/kʊk/"; cesky[i] = "vařit"; zvuk[i] = "cook";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 6; i++; id[i] = 6; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "cooking"; fonet[i] = "/ˈkʊkɪŋ/"; cesky[i] = "vaření"; zvuk[i] = "cooking";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 7; i++; id[i] = 7; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "the Czech Republic"; fonet[i] = "/ˌtʃek rɪˈpʌblɪk/"; cesky[i] = "Česká republika"; zvuk[i] = "czech-republic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 8; i++; id[i] = 8; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "do"; fonet[i] = "/du:/"; cesky[i] = "dělat"; zvuk[i] = "do";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 9; i++; id[i] = 9; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "drink"; fonet[i] = "/drɪŋk/"; cesky[i] = "pít"; zvuk[i] = "drink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 10; i++; id[i] = 10; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "drinking"; fonet[i] = "/ˈdrɪŋkɪŋ/"; cesky[i] = "pití"; zvuk[i] = "drinking";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 11; i++; id[i] = 11; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "England"; fonet[i] = "/ˈɪŋɡlənd/"; cesky[i] = "Anglie"; zvuk[i] = "england";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 12; i++; id[i] = 12; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "Angličan"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 13; i++; id[i] = 13; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "enjoy"; fonet[i] = "/ɪnˈdʒɔɪ/"; cesky[i] = "užívat si"; zvuk[i] = "enjoy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 14; i++; id[i] = 14; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "evening"; fonet[i] = "/ˈiːvnɪŋ/"; cesky[i] = "večer"; zvuk[i] = "evening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 15; i++; id[i] = 15; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "fine"; fonet[i] = "/faɪn/"; cesky[i] = "fajn"; zvuk[i] = "fine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 16; i++; id[i] = 16; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "free"; fonet[i] = "/friː/"; cesky[i] = "volný"; zvuk[i] = "free";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 17; i++; id[i] = 17; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "from"; fonet[i] = "/frɒm/"; cesky[i] = "z"; zvuk[i] = "from";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 18; i++; id[i] = 18; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "go"; fonet[i] = "/ɡəʊ/"; cesky[i] = "jít"; zvuk[i] = "go";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 19; i++; id[i] = 19; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "good"; fonet[i] = "/ɡʊd/"; cesky[i] = "dobrý, dobře"; zvuk[i] = "good";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 20; i++; id[i] = 20; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "goodbye"; fonet[i] = "/ɡʊdˈbaɪ/"; cesky[i] = "na shledanou"; zvuk[i] = "goodbye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 21; i++; id[i] = 21; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "great"; fonet[i] = "/ɡreɪt/"; cesky[i] = "skvělý, skvěle"; zvuk[i] = "great";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 22; i++; id[i] = 22; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "guitar"; fonet[i] = "/ɡɪˈtɑːr/"; cesky[i] = "kytara"; zvuk[i] = "guitar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 23; i++; id[i] = 23; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "have to"; fonet[i] = "/hæv tuː/"; cesky[i] = "muset"; zvuk[i] = "have-to";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 24; i++; id[i] = 24; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "hello"; fonet[i] = "/helˈəʊ/"; cesky[i] = "ahoj"; zvuk[i] = "hello";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 25; i++; id[i] = 25; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "hi"; fonet[i] = "/haɪ/"; cesky[i] = "čau"; zvuk[i] = "hi";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 26; i++; id[i] = 26; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "how"; fonet[i] = "/haʊ/"; cesky[i] = "jak, jaký"; zvuk[i] = "how";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 27; i++; id[i] = 27; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "in"; fonet[i] = "/ɪn/"; cesky[i] = "v"; zvuk[i] = "in";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 28; i++; id[i] = 28; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "late"; fonet[i] = "/leɪt/"; cesky[i] = "pozdě"; zvuk[i] = "late";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 29; i++; id[i] = 29; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "later"; fonet[i] = "/ˈleɪtər/"; cesky[i] = "později"; zvuk[i] = "later";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 30; i++; id[i] = 30; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "like"; fonet[i] = "/laɪk/"; cesky[i] = "mít rád"; zvuk[i] = "like";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 31; i++; id[i] = 31; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "listen"; fonet[i] = "/ˈlɪsən/"; cesky[i] = "poslouchat"; zvuk[i] = "listen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 32; i++; id[i] = 32; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "listening"; fonet[i] = "/ˈlɪsnɪŋ/"; cesky[i] = "poslouchání"; zvuk[i] = "listening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 33; i++; id[i] = 33; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "meet"; fonet[i] = "/miːt/"; cesky[i] = "setkat se"; zvuk[i] = "meet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 34; i++; id[i] = 34; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "morning"; fonet[i] = "/ˈmɔːnɪŋ/"; cesky[i] = "ráno"; zvuk[i] = "morning";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 35; i++; id[i] = 35; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "music"; fonet[i] = "/ˈmjuːzɪk/"; cesky[i] = "hudba"; zvuk[i] = "music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 36; i++; id[i] = 36; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "my"; fonet[i] = "/maɪ/"; cesky[i] = "moje"; zvuk[i] = "my";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 37; i++; id[i] = 37; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "name"; fonet[i] = "/neɪm/"; cesky[i] = "jméno"; zvuk[i] = "name";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 38; i++; id[i] = 38; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "nice"; fonet[i] = "/naɪs/"; cesky[i] = "pěkný, pěkně"; zvuk[i] = "nice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 39; i++; id[i] = 39; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "night"; fonet[i] = "/naɪt/"; cesky[i] = "noc"; zvuk[i] = "night";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 40; i++; id[i] = 40; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "now"; fonet[i] = "/naʊ/"; cesky[i] = "teď"; zvuk[i] = "now";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 41; i++; id[i] = 41; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "old"; fonet[i] = "/əʊld/"; cesky[i] = "starý"; zvuk[i] = "old";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 42; i++; id[i] = 42; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 43; i++; id[i] = 43; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "playing"; fonet[i] = "/ˈpleɪɪŋ/"; cesky[i] = "hraní"; zvuk[i] = "playing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 44; i++; id[i] = 44; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "read"; fonet[i] = "/riːd/"; cesky[i] = "číst"; zvuk[i] = "read";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 45; i++; id[i] = 45; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "reading"; fonet[i] = "/ˈriːdɪŋ/"; cesky[i] = "čtení"; zvuk[i] = "reading";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 46; i++; id[i] = 46; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "see"; fonet[i] = "/siː/"; cesky[i] = "vidět"; zvuk[i] = "see";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 47; i++; id[i] = 47; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "shop"; fonet[i] = "/ʃɒp/"; cesky[i] = "nakupovat"; zvuk[i] = "shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 48; i++; id[i] = 48; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "shopping"; fonet[i] = "/ˈʃɒpɪŋ/"; cesky[i] = "nakupování"; zvuk[i] = "shopping";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 49; i++; id[i] = 49; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "tennis"; fonet[i] = "/ˈtenɪs/"; cesky[i] = "tenis"; zvuk[i] = "tennis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 50; i++; id[i] = 50; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "thank you"; fonet[i] = "/ˈθæŋk ˌjuː/"; cesky[i] = "děkuji"; zvuk[i] = "thank-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 51; i++; id[i] = 51; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "today"; fonet[i] = "/təˈdeɪ/"; cesky[i] = "dnes"; zvuk[i] = "today";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 52; i++; id[i] = 52; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "too"; fonet[i] = "/tuː/"; cesky[i] = "také"; zvuk[i] = "too";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 53; i++; id[i] = 53; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "the United States"; fonet[i] = "/ˌjʊnaɪtɪd ˌsteɪts/"; cesky[i] = "Spojené státy"; zvuk[i] = "united-states";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 54; i++; id[i] = 54; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "very"; fonet[i] = "/ˈveri/"; cesky[i] = "velmi"; zvuk[i] = "very";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 55; i++; id[i] = 55; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "well"; fonet[i] = "/wel/"; cesky[i] = "dobře"; zvuk[i] = "well";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 56; i++; id[i] = 56; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "what"; fonet[i] = "/wɒt/"; cesky[i] = "co"; zvuk[i] = "what";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 57; i++; id[i] = 57; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "where"; fonet[i] = "/weər/"; cesky[i] = "kde"; zvuk[i] = "where";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 58; i++; id[i] = 58; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "year"; fonet[i] = "/jɪər/"; cesky[i] = "rok"; zvuk[i] = "year";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 59; i++; id[i] = 59; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "your"; fonet[i] = "/jɔːr/"; cesky[i] = "tvoje"; zvuk[i] = "your";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 60; i++; id[i] = 60; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "accountant"; fonet[i] = "/əˈkaʊntənt/"; cesky[i] = "účetní"; zvuk[i] = "accountant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 61; i++; id[i] = 61; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "actor"; fonet[i] = "/ˈæktər/"; cesky[i] = "herec"; zvuk[i] = "actor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 62; i++; id[i] = 62; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "actress"; fonet[i] = "/ˈæktrəs/"; cesky[i] = "herečka"; zvuk[i] = "actress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 63; i++; id[i] = 63; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "chef"; fonet[i] = "/ʃef/"; cesky[i] = "kuchař"; zvuk[i] = "chef";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 64; i++; id[i] = 64; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "doctor"; fonet[i] = "/ˈdɒktər/"; cesky[i] = "doktor"; zvuk[i] = "doctor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 65; i++; id[i] = 65; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "engineer"; fonet[i] = "/ˌendʒɪˈnɪər/"; cesky[i] = "technik"; zvuk[i] = "engineer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 66; i++; id[i] = 66; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "firefighter"; fonet[i] = "/ˈfaɪəˌfaɪtər/"; cesky[i] = "hasič"; zvuk[i] = "firefighter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 67; i++; id[i] = 67; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "flight attendant"; fonet[i] = "/ˈflaɪt əˌtendənt/"; cesky[i] = "stevard, letuška"; zvuk[i] = "flight-attendant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 68; i++; id[i] = 68; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "journalist"; fonet[i] = "/ˈdʒɜːnəlɪst/"; cesky[i] = "novinář"; zvuk[i] = "journalist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 69; i++; id[i] = 69; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "lawyer"; fonet[i] = "/ˈlɔɪər/"; cesky[i] = "právník"; zvuk[i] = "lawyer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 70; i++; id[i] = 70; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "manager"; fonet[i] = "/ˈmænɪdʒər/"; cesky[i] = "manažer"; zvuk[i] = "manager";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 71; i++; id[i] = 71; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "mechanic"; fonet[i] = "/məˈkænɪk/"; cesky[i] = "mechanik"; zvuk[i] = "mechanic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 72; i++; id[i] = 72; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "nurse"; fonet[i] = "/nɜːs/"; cesky[i] = "zdravotní sestra"; zvuk[i] = "nurse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 73; i++; id[i] = 73; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "photographer"; fonet[i] = "/fəˈtɒɡrəfər/"; cesky[i] = "fotograf"; zvuk[i] = "photographer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 74; i++; id[i] = 74; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "pilot"; fonet[i] = "/ˈpaɪlət/"; cesky[i] = "pilot"; zvuk[i] = "pilot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 75; i++; id[i] = 75; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "police officer"; fonet[i] = "/pəˈliːs ˌɒfɪsər/"; cesky[i] = "policista"; zvuk[i] = "police-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 76; i++; id[i] = 76; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "programmer"; fonet[i] = "/ˈprəʊɡræmər/"; cesky[i] = "programátor"; zvuk[i] = "programmer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 77; i++; id[i] = 77; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "scientist"; fonet[i] = "/ˈsaɪəntɪst/"; cesky[i] = "vědec"; zvuk[i] = "scientist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 78; i++; id[i] = 78; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "secretary"; fonet[i] = "/ˈsekrətəri/"; cesky[i] = "sekretářka"; zvuk[i] = "secretary";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 79; i++; id[i] = 79; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "shop assistant"; fonet[i] = "/ˈʃɒp əˌsɪstənt/"; cesky[i] = "prodavač"; zvuk[i] = "shop-assistant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 80; i++; id[i] = 80; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "student"; fonet[i] = "/ˈstjuːdənt/"; cesky[i] = "student"; zvuk[i] = "student";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 81; i++; id[i] = 81; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "teacher"; fonet[i] = "/ˈtiːtʃər/"; cesky[i] = "učitel"; zvuk[i] = "teacher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 82; i++; id[i] = 82; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "travel agent"; fonet[i] = "/ˈtrævəl ˌeɪdʒənt/"; cesky[i] = "cestovní agent"; zvuk[i] = "travel-agent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 83; i++; id[i] = 83; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "waiter"; fonet[i] = "/ˈweɪtər/"; cesky[i] = "číšník"; zvuk[i] = "waiter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 84; i++; id[i] = 84; xx = 1; idKurz[i] = 17; idLekce[i] = 1; ang[i] = "waitress"; fonet[i] = "/ˈweɪtrəs/"; cesky[i] = "servírka"; zvuk[i] = "waitress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 85; i++; id[i] = 85; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "achoo"; fonet[i] = "/əˈtʃuː/"; cesky[i] = "hepčík"; zvuk[i] = "achoo";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 86; i++; id[i] = 86; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "also"; fonet[i] = "/ˈɔːlsəʊ/"; cesky[i] = "také"; zvuk[i] = "also";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 87; i++; id[i] = 87; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "bless me"; fonet[i] = "/blɛs miː/"; cesky[i] = "na zdraví (mně)"; zvuk[i] = "bless-me";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 88; i++; id[i] = 88; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "bless you"; fonet[i] = "/blɛs juː/"; cesky[i] = "na zdraví (tobě)"; zvuk[i] = "bless-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 89; i++; id[i] = 89; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "bread"; fonet[i] = "/bred/"; cesky[i] = "chléb"; zvuk[i] = "bread";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 90; i++; id[i] = 90; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "buy"; fonet[i] = "/baɪ/"; cesky[i] = "koupit"; zvuk[i] = "buy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 91; i++; id[i] = 91; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "can"; fonet[i] = "/kæn/"; cesky[i] = "moci, umět"; zvuk[i] = "can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 92; i++; id[i] = 92; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "can't"; fonet[i] = "/kænt/"; cesky[i] = "nemoci, neumět"; zvuk[i] = "cant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 93; i++; id[i] = 93; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "capital"; fonet[i] = "/ˈkæpɪtəl/"; cesky[i] = "hlavní město"; zvuk[i] = "capital";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 94; i++; id[i] = 94; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "excuse me"; fonet[i] = "/ɪksˈkjuːs miː/"; cesky[i] = "promiňte"; zvuk[i] = "excuse-me";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 95; i++; id[i] = 95; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "hear"; fonet[i] = "/hɪər/"; cesky[i] = "slyšet"; zvuk[i] = "hear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 96; i++; id[i] = 96; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "know"; fonet[i] = "/nəʊ/"; cesky[i] = "vědět, znát"; zvuk[i] = "know";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 97; i++; id[i] = 97; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "live"; fonet[i] = "/lɪv/"; cesky[i] = "bydlet, žít"; zvuk[i] = "live";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 98; i++; id[i] = 98; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "London"; fonet[i] = "/ˈlʌndən/"; cesky[i] = "Londýn"; zvuk[i] = "london";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 99; i++; id[i] = 99; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "many"; fonet[i] = "/ˈmeni/"; cesky[i] = "hodně (počitatelné)"; zvuk[i] = "many";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 100; i++; id[i] = 100; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "matter"; fonet[i] = "/ˈmætər/"; cesky[i] = "záležitost, věc"; zvuk[i] = "matter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 101; i++; id[i] = 101; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "much"; fonet[i] = "/mʌtʃ/"; cesky[i] = "hodně (nepočitatelné)"; zvuk[i] = "much";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 102; i++; id[i] = 102; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "of course"; fonet[i] = "/ɒv kɔːs/"; cesky[i] = "samozřejmě"; zvuk[i] = "of-course";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 103; i++; id[i] = 103; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "pardon"; fonet[i] = "/ˈpɑːdən/"; cesky[i] = "pardon"; zvuk[i] = "pardon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 104; i++; id[i] = 104; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "person"; fonet[i] = "/ˈpɜːsən/"; cesky[i] = "člověk"; zvuk[i] = "person";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 105; i++; id[i] = 105; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "people"; fonet[i] = "/ˈpiːpəl/"; cesky[i] = "lidé"; zvuk[i] = "people";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 106; i++; id[i] = 106; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "please"; fonet[i] = "/pliːz/"; cesky[i] = "prosím"; zvuk[i] = "please";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 107; i++; id[i] = 107; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "problem"; fonet[i] = "/ˈprɒbləm/"; cesky[i] = "problém"; zvuk[i] = "problem";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 108; i++; id[i] = 108; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "say"; fonet[i] = "/seɪ/"; cesky[i] = "říct"; zvuk[i] = "say";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 109; i++; id[i] = 109; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "said"; fonet[i] = "/sed"; cesky[i] = "řekl/a"; zvuk[i] = "said";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 110; i++; id[i] = 110; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "some"; fonet[i] = "/sʌm/"; cesky[i] = "nějaký"; zvuk[i] = "some";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 111; i++; id[i] = 111; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "sorry"; fonet[i] = "/ˈsɒri/"; cesky[i] = "promiňte"; zvuk[i] = "sorry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 112; i++; id[i] = 112; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "tell"; fonet[i] = "/tel/"; cesky[i] = "povědět"; zvuk[i] = "tell";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 113; i++; id[i] = 113; xx = 1; idKurz[i] = 17; idLekce[i] = 2; ang[i] = "welcome"; fonet[i] = "/ˈwelkəm/"; cesky[i] = "vítat"; zvuk[i] = "welcome";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 114; i++; id[i] = 311; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "agree"; fonet[i] = "/əˈɡriː/"; cesky[i] = "souhlasit, shodnout se"; zvuk[i] = "agree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 115; i++; id[i] = 312; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "April"; fonet[i] = "/ˈeɪprəl/"; cesky[i] = "duben"; zvuk[i] = "april";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 116; i++; id[i] = 313; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "August"; fonet[i] = "/ɔːˈɡʌst/"; cesky[i] = "srpen"; zvuk[i] = "august";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 117; i++; id[i] = 314; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "autumn"; fonet[i] = "/ˈɔːtəm/"; cesky[i] = "podzim"; zvuk[i] = "autumn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 118; i++; id[i] = 315; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "birthday"; fonet[i] = "/ˈbɜːθdeɪ/"; cesky[i] = "narozeniny"; zvuk[i] = "birthday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 119; i++; id[i] = 316; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "celebrate"; fonet[i] = "/ˈseləbreɪt/"; cesky[i] = "oslavovat, slavit"; zvuk[i] = "celebrate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 120; i++; id[i] = 317; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Christmas"; fonet[i] = "/ˈkrɪsməs/"; cesky[i] = "Vánoce"; zvuk[i] = "christmas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 121; i++; id[i] = 318; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "date"; fonet[i] = "/deɪt/"; cesky[i] = "datum"; zvuk[i] = "date";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 122; i++; id[i] = 319; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "day"; fonet[i] = "/deɪ/"; cesky[i] = "den"; zvuk[i] = "day";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 123; i++; id[i] = 320; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "December"; fonet[i] = "/dɪˈsembər/"; cesky[i] = "prosinec"; zvuk[i] = "december";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 124; i++; id[i] = 321; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Easter"; fonet[i] = "/ˈiːstər/"; cesky[i] = "Velikonoce"; zvuk[i] = "easter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 125; i++; id[i] = 322; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "eight"; fonet[i] = "/eɪt/"; cesky[i] = "8"; zvuk[i] = "eight";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 126; i++; id[i] = 323; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "eighteen"; fonet[i] = "/ˌeɪˈtiːn/"; cesky[i] = "18"; zvuk[i] = "eighteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 127; i++; id[i] = 324; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "eighth"; fonet[i] = "/eɪtθ/"; cesky[i] = "osmý"; zvuk[i] = "eighth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 128; i++; id[i] = 325; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "eighty"; fonet[i] = "/ˈeɪti/"; cesky[i] = "80"; zvuk[i] = "eighty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 129; i++; id[i] = 326; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "eleven"; fonet[i] = "/ɪˈlevən/"; cesky[i] = "11"; zvuk[i] = "eleven";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 130; i++; id[i] = 327; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "eleventh"; fonet[i] = "/ɪˈlevənθ/"; cesky[i] = "jedenáctý"; zvuk[i] = "eleventh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 131; i++; id[i] = 328; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "February"; fonet[i] = "/ˈfebruəri/"; cesky[i] = "únor"; zvuk[i] = "february";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 132; i++; id[i] = 329; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "fifteen"; fonet[i] = "/ˌfɪfˈtiːn/"; cesky[i] = "15"; zvuk[i] = "fifteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 133; i++; id[i] = 330; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "fifth"; fonet[i] = "/fɪfθ/"; cesky[i] = "pátý"; zvuk[i] = "fifth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 134; i++; id[i] = 331; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "fifty"; fonet[i] = "/ˈfɪfti/"; cesky[i] = "50"; zvuk[i] = "fifty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 135; i++; id[i] = 332; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "first"; fonet[i] = "/ˈfɜːst/"; cesky[i] = "první"; zvuk[i] = "first";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 136; i++; id[i] = 333; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "five"; fonet[i] = "/faɪv/"; cesky[i] = "5"; zvuk[i] = "five";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 137; i++; id[i] = 334; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "fortieth"; fonet[i] = "/ˈfɔːtiəθ/"; cesky[i] = "čtyřicátý"; zvuk[i] = "fortieth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 138; i++; id[i] = 335; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "forty"; fonet[i] = "/ˈfɔːti/"; cesky[i] = "40"; zvuk[i] = "forty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 139; i++; id[i] = 336; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "four"; fonet[i] = "/fɔː/"; cesky[i] = "4"; zvuk[i] = "four";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 140; i++; id[i] = 337; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "fourteen"; fonet[i] = "/ˌfɔːˈtiːn/"; cesky[i] = "14"; zvuk[i] = "fourteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 141; i++; id[i] = 338; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "fourth"; fonet[i] = "/fɔːθ/"; cesky[i] = "čtvrtý"; zvuk[i] = "fourth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 142; i++; id[i] = 339; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Friday"; fonet[i] = "/ˈfraɪdeɪ/"; cesky[i] = "pátek"; zvuk[i] = "friday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 143; i++; id[i] = 340; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "get up"; fonet[i] = "/ɡet ʌp/"; cesky[i] = "vstávat"; zvuk[i] = "get-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 144; i++; id[i] = 341; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "half"; fonet[i] = "/hɑːf/"; cesky[i] = "polovina"; zvuk[i] = "half";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 145; i++; id[i] = 342; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "hundredth"; fonet[i] = "/ˈhʌndrətθ/"; cesky[i] = "stý"; zvuk[i] = "hundredth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 146; i++; id[i] = 343; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "January"; fonet[i] = "/ˈdʒænjuəri/"; cesky[i] = "leden"; zvuk[i] = "january";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 147; i++; id[i] = 344; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "July"; fonet[i] = "/dʒuˈlaɪ/"; cesky[i] = "červenec"; zvuk[i] = "july";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 148; i++; id[i] = 345; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "June"; fonet[i] = "/dʒuːn/"; cesky[i] = "červen"; zvuk[i] = "june";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 149; i++; id[i] = 346; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "March"; fonet[i] = "/mɑːtʃ/"; cesky[i] = "březen"; zvuk[i] = "march";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 150; i++; id[i] = 347; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "May"; fonet[i] = "/meɪ/"; cesky[i] = "květen"; zvuk[i] = "may";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 151; i++; id[i] = 348; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "mine"; fonet[i] = "/maɪn/"; cesky[i] = "můj"; zvuk[i] = "mine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 152; i++; id[i] = 349; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Monday"; fonet[i] = "/ˈmʌndeɪ/"; cesky[i] = "pondělí"; zvuk[i] = "monday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 153; i++; id[i] = 350; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "month"; fonet[i] = "/mʌnθ/"; cesky[i] = "měsíc"; zvuk[i] = "month";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 154; i++; id[i] = 351; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "name day"; fonet[i] = "/ˈneɪm ˌdeɪ/"; cesky[i] = "svátek"; zvuk[i] = "name-day";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 155; i++; id[i] = 352; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "nine"; fonet[i] = "/naɪn/"; cesky[i] = "9"; zvuk[i] = "nine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 156; i++; id[i] = 353; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "nineteen"; fonet[i] = "/ˌnaɪnˈtiːn/"; cesky[i] = "19"; zvuk[i] = "nineteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 157; i++; id[i] = 354; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "ninety"; fonet[i] = "/ˈnaɪnti/"; cesky[i] = "90"; zvuk[i] = "ninety";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 158; i++; id[i] = 355; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "ninth"; fonet[i] = "/naɪnθ/"; cesky[i] = "devátý"; zvuk[i] = "ninth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 159; i++; id[i] = 356; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "November"; fonet[i] = "/nəʊˈvembər/"; cesky[i] = "listopad"; zvuk[i] = "november";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 160; i++; id[i] = 357; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "o'clock"; fonet[i] = "/əˈklɒk/"; cesky[i] = "hodina (při určování času)"; zvuk[i] = "o-clock";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 161; i++; id[i] = 358; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "October"; fonet[i] = "/ɒkˈtəʊbər/"; cesky[i] = "říjen"; zvuk[i] = "october";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 162; i++; id[i] = 359; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "one"; fonet[i] = "/wʌn/"; cesky[i] = "1"; zvuk[i] = "one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 163; i++; id[i] = 360; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "one hundred"; fonet[i] = "/wʌn ˈhʌndrəd/"; cesky[i] = "100"; zvuk[i] = "one-hundred";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 164; i++; id[i] = 361; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "one hundred and one"; fonet[i] = "/wʌn ˈhʌndrəd ən wʌn/"; cesky[i] = "101"; zvuk[i] = "one-hundred-and-one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 165; i++; id[i] = 362; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "one hundred and twenty-one"; fonet[i] = "/wʌn ˈhʌndrəd ən ˌtwenti ˈwʌn/"; cesky[i] = "121"; zvuk[i] = "one-hundred-and-twenty-one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 166; i++; id[i] = 363; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "one million"; fonet[i] = "/wʌn ˈmɪljən/"; cesky[i] = "1000000"; zvuk[i] = "one-million";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 167; i++; id[i] = 364; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "one thousand"; fonet[i] = "/wʌn ˈθaʊ.zənd/"; cesky[i] = "1000"; zvuk[i] = "one-thousand";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 168; i++; id[i] = 365; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "one thousand two hundred and ten"; fonet[i] = "/wʌn ˈθaʊ.zənd tu: ˈhʌndrəd ən ten/"; cesky[i] = "1210"; zvuk[i] = "one-thousand-two-hundred-and-ten";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 169; i++; id[i] = 366; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "past"; fonet[i] = "/pɑːst/"; cesky[i] = "po"; zvuk[i] = "past";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 170; i++; id[i] = 367; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "quarter"; fonet[i] = "/ˈkwɔːtər/"; cesky[i] = "čtvrt"; zvuk[i] = "quarter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 171; i++; id[i] = 368; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "quite"; fonet[i] = "/kwaɪt/"; cesky[i] = "docela"; zvuk[i] = "quite";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 172; i++; id[i] = 369; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "really"; fonet[i] = "/ˈrɪəli/"; cesky[i] = "opravdu"; zvuk[i] = "really";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 173; i++; id[i] = 370; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Saturday"; fonet[i] = "/ˈsætədeɪ/"; cesky[i] = "sobota"; zvuk[i] = "saturday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 174; i++; id[i] = 371; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "second"; fonet[i] = "/ˈsekənd/"; cesky[i] = "druhý"; zvuk[i] = "second";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 175; i++; id[i] = 372; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "September"; fonet[i] = "/sepˈtembər/"; cesky[i] = "září"; zvuk[i] = "september";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 176; i++; id[i] = 373; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "seven"; fonet[i] = "/ˈsevən/"; cesky[i] = "7"; zvuk[i] = "seven";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 177; i++; id[i] = 374; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "seventeen"; fonet[i] = "/ˌsevənˈtiːn/"; cesky[i] = "17"; zvuk[i] = "seventeen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 178; i++; id[i] = 375; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "seventh"; fonet[i] = "/ˈsevənθ/"; cesky[i] = "sedmý"; zvuk[i] = "seventh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 179; i++; id[i] = 376; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "seventy"; fonet[i] = "/ˈsevənti/"; cesky[i] = "70"; zvuk[i] = "seventy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 180; i++; id[i] = 377; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "shame"; fonet[i] = "/ʃeɪm/"; cesky[i] = "škoda"; zvuk[i] = "shame";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 181; i++; id[i] = 378; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "six"; fonet[i] = "/sɪks/"; cesky[i] = "6"; zvuk[i] = "six";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 182; i++; id[i] = 379; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "sixteen"; fonet[i] = "/ˌsɪkˈstiːn/"; cesky[i] = "16"; zvuk[i] = "sixteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 183; i++; id[i] = 380; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "sixth"; fonet[i] = "/sɪksθ/"; cesky[i] = "šestý"; zvuk[i] = "sixth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 184; i++; id[i] = 381; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "sixty"; fonet[i] = "/ˈsɪksti/"; cesky[i] = "60"; zvuk[i] = "sixty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 185; i++; id[i] = 382; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "spring"; fonet[i] = "/sprɪŋ/"; cesky[i] = "jaro"; zvuk[i] = "spring";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 186; i++; id[i] = 383; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "summer"; fonet[i] = "/ˈsʌmər/"; cesky[i] = "léto"; zvuk[i] = "summer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 187; i++; id[i] = 384; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Sunday"; fonet[i] = "/ˈsʌndeɪ/"; cesky[i] = "neděle"; zvuk[i] = "sunday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 188; i++; id[i] = 385; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "ten"; fonet[i] = "/ten/"; cesky[i] = "10"; zvuk[i] = "ten";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 189; i++; id[i] = 386; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "tenth"; fonet[i] = "/tenθ/"; cesky[i] = "desátý"; zvuk[i] = "tenth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 190; i++; id[i] = 387; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "third"; fonet[i] = "/θɜːd/"; cesky[i] = "třetí"; zvuk[i] = "third";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 191; i++; id[i] = 388; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "thirteen"; fonet[i] = "/θɜːˈtiːn/"; cesky[i] = "13"; zvuk[i] = "thirteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 192; i++; id[i] = 389; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "thirtieth"; fonet[i] = "/ˈθɜːtiəθ/"; cesky[i] = "třicátý"; zvuk[i] = "thirtieth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 193; i++; id[i] = 390; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "thirty"; fonet[i] = "/ˈθɜːti/"; cesky[i] = "30"; zvuk[i] = "thirty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 194; i++; id[i] = 391; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "three"; fonet[i] = "/θriː/"; cesky[i] = "3"; zvuk[i] = "three";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 195; i++; id[i] = 392; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Thursday"; fonet[i] = "/ˈθɜːzdeɪ/"; cesky[i] = "čtvrtek"; zvuk[i] = "thursday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 196; i++; id[i] = 393; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Tuesday"; fonet[i] = "/ˈtʃuːzdeɪ/"; cesky[i] = "úterý"; zvuk[i] = "tuesday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 197; i++; id[i] = 394; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "twelve"; fonet[i] = "/twelv/"; cesky[i] = "12"; zvuk[i] = "twelve";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 198; i++; id[i] = 395; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "twentieth"; fonet[i] = "/ˈtwentiəθ/"; cesky[i] = "dvacátý"; zvuk[i] = "twentieth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 199; i++; id[i] = 396; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "twenty"; fonet[i] = "/ˈtwenti/"; cesky[i] = "20"; zvuk[i] = "twenty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 200; i++; id[i] = 397; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "twenty-first"; fonet[i] = "/ˌtwenti ˈfɜːst/"; cesky[i] = "dvacátý první"; zvuk[i] = "twenty-first";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 201; i++; id[i] = 398; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "twenty-one"; fonet[i] = "/ˌtwenti ˈwʌn/"; cesky[i] = "21"; zvuk[i] = "twenty-one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 202; i++; id[i] = 399; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "twenty-second"; fonet[i] = "/ˌtwenti ˈsekənd/"; cesky[i] = "dvacátý druhý"; zvuk[i] = "twenty-second";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 203; i++; id[i] = 400; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "twenty-two"; fonet[i] = "/ˌtwenti ˈtuː/"; cesky[i] = "22"; zvuk[i] = "twenty-two";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 204; i++; id[i] = 401; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "two"; fonet[i] = "/tuː/"; cesky[i] = "2"; zvuk[i] = "two";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 205; i++; id[i] = 402; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "two hundred"; fonet[i] = "/tu: ˈhʌndrəd/"; cesky[i] = "200"; zvuk[i] = "two-hundred";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 206; i++; id[i] = 403; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "Wednesday"; fonet[i] = "/ˈwenzdeɪ/"; cesky[i] = "středa"; zvuk[i] = "Wednesday2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 207; i++; id[i] = 404; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "week"; fonet[i] = "/wiːk/"; cesky[i] = "týden"; zvuk[i] = "week";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 208; i++; id[i] = 405; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "weekday"; fonet[i] = "/ˈwiːkdeɪ/"; cesky[i] = "pracovní den"; zvuk[i] = "weekday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 209; i++; id[i] = 406; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "weekend"; fonet[i] = "/ˌwiːkˈend/"; cesky[i] = "víkend"; zvuk[i] = "weekend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 210; i++; id[i] = 407; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "when"; fonet[i] = "/wen/"; cesky[i] = "kdy"; zvuk[i] = "when";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 211; i++; id[i] = 408; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "winter"; fonet[i] = "/ˈwɪntər/"; cesky[i] = "zima"; zvuk[i] = "winter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 212; i++; id[i] = 409; xx = 1; idKurz[i] = 17; idLekce[i] = 3; ang[i] = "year"; fonet[i] = "/jɪər/"; cesky[i] = "rok"; zvuk[i] = "year";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 213; i++; id[i] = 148; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "autumn"; fonet[i] = "/ˈɔːtəm/"; cesky[i] = "podzim"; zvuk[i] = "autumn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 214; i++; id[i] = 149; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "cloud"; fonet[i] = "/klaʊd/"; cesky[i] = "mrak"; zvuk[i] = "cloud";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 215; i++; id[i] = 150; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "cloudy"; fonet[i] = "/ˈklaʊdi/"; cesky[i] = "zataženo"; zvuk[i] = "cloudy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 216; i++; id[i] = 151; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "cold"; fonet[i] = "/kəʊld/"; cesky[i] = "zima"; zvuk[i] = "cold";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 217; i++; id[i] = 152; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "fog"; fonet[i] = "/fɒɡ/"; cesky[i] = "mlha"; zvuk[i] = "fog";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 218; i++; id[i] = 153; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "foggy"; fonet[i] = "/ˈfɒɡi/"; cesky[i] = "mlhavo"; zvuk[i] = "foggy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 219; i++; id[i] = 154; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "freezing"; fonet[i] = "/ˈfriːzɪŋ/"; cesky[i] = "mrznout"; zvuk[i] = "freezing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 220; i++; id[i] = 155; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "fun"; fonet[i] = "/fʌn/"; cesky[i] = "zábava"; zvuk[i] = "fun";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 221; i++; id[i] = 156; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "hail"; fonet[i] = "/heɪl/"; cesky[i] = "kroupy"; zvuk[i] = "hail";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 222; i++; id[i] = 157; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "here"; fonet[i] = "/hɪər/"; cesky[i] = "tady"; zvuk[i] = "here";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 223; i++; id[i] = 158; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "hope"; fonet[i] = "/həʊp/"; cesky[i] = "doufat"; zvuk[i] = "hope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 224; i++; id[i] = 159; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "hot"; fonet[i] = "/hɒt/"; cesky[i] = "horko"; zvuk[i] = "hot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 225; i++; id[i] = 160; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "lightning"; fonet[i] = "/ˈlaɪtnɪŋ/"; cesky[i] = "blesk"; zvuk[i] = "lightning";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 226; i++; id[i] = 161; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "a lot"; fonet[i] = "/lɒt/"; cesky[i] = "hodně"; zvuk[i] = "lot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 227; i++; id[i] = 162; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "oh dear"; fonet[i] = "/əʊ dɪər/"; cesky[i] = "mankote"; zvuk[i] = "oh-dear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 228; i++; id[i] = 163; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "prefer"; fonet[i] = "/prɪˈfɜːr/"; cesky[i] = "dávat přednost"; zvuk[i] = "prefer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 229; i++; id[i] = 164; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "rain"; fonet[i] = "/reɪn/"; cesky[i] = "déšť"; zvuk[i] = "rain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 230; i++; id[i] = 165; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "rainbow"; fonet[i] = "/ˈreɪnbəʊ/"; cesky[i] = "duha"; zvuk[i] = "rainbow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 231; i++; id[i] = 166; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "seasons"; fonet[i] = "/ˈsiːzəns/"; cesky[i] = "roční období"; zvuk[i] = "seasons";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 232; i++; id[i] = 167; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "ski"; fonet[i] = "/skiː/"; cesky[i] = "lyžovat"; zvuk[i] = "ski";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 233; i++; id[i] = 168; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "skiing"; fonet[i] = "/ˈskiːɪŋ/"; cesky[i] = "lyžování"; zvuk[i] = "skiing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 234; i++; id[i] = 169; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "snow"; fonet[i] = "/snəʊ/"; cesky[i] = "sníh"; zvuk[i] = "snow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 235; i++; id[i] = 170; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "sound"; fonet[i] = "/saʊnd/"; cesky[i] = "znít"; zvuk[i] = "sound";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 236; i++; id[i] = 171; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "spring"; fonet[i] = "/sprɪŋ/"; cesky[i] = "jaro"; zvuk[i] = "spring";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 237; i++; id[i] = 172; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "storm"; fonet[i] = "/stɔːm/"; cesky[i] = "bouřka"; zvuk[i] = "storm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 238; i++; id[i] = 173; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "summer"; fonet[i] = "/ˈsʌmər/"; cesky[i] = "léto"; zvuk[i] = "summer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 239; i++; id[i] = 174; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "sun"; fonet[i] = "/sʌn/"; cesky[i] = "slunce"; zvuk[i] = "sun";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 240; i++; id[i] = 175; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "sunny"; fonet[i] = "/ˈsʌni/"; cesky[i] = "slunečno"; zvuk[i] = "sunny";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 241; i++; id[i] = 176; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "swim"; fonet[i] = "/swɪm/"; cesky[i] = "plavat"; zvuk[i] = "swim";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 242; i++; id[i] = 177; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "swimming"; fonet[i] = "/ˈswɪmɪŋ/"; cesky[i] = "plavání"; zvuk[i] = "swimming";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 243; i++; id[i] = 178; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "there"; fonet[i] = "/ðeər/"; cesky[i] = "tam"; zvuk[i] = "there";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 244; i++; id[i] = 179; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "thunder"; fonet[i] = "/ˈθʌndər/"; cesky[i] = "hrom"; zvuk[i] = "thunder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 245; i++; id[i] = 180; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "umbrella"; fonet[i] = "/ʌmˈbrelə/"; cesky[i] = "deštník"; zvuk[i] = "umbrella";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 246; i++; id[i] = 181; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "warm"; fonet[i] = "/wɔːm/"; cesky[i] = "teplo"; zvuk[i] = "warm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 247; i++; id[i] = 182; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "weather"; fonet[i] = "/ˈweðər/"; cesky[i] = "počasí"; zvuk[i] = "weather";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 248; i++; id[i] = 183; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "windy"; fonet[i] = "/ˈwɪndi/"; cesky[i] = "větrno"; zvuk[i] = "windy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 249; i++; id[i] = 184; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "winter"; fonet[i] = "/ˈwɪntər/"; cesky[i] = "zima (období)"; zvuk[i] = "winter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 250; i++; id[i] = 185; xx = 1; idKurz[i] = 17; idLekce[i] = 4; ang[i] = "why"; fonet[i] = "/waɪ/"; cesky[i] = "proč"; zvuk[i] = "why";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 251; i++; id[i] = 114; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "any"; fonet[i] = "/ˈeni/"; cesky[i] = "žádný"; zvuk[i] = "any";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 252; i++; id[i] = 115; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "aunt"; fonet[i] = "/ɑːnt/"; cesky[i] = "teta"; zvuk[i] = "aunt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 253; i++; id[i] = 116; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "big"; fonet[i] = "/bɪɡ/"; cesky[i] = "velký"; zvuk[i] = "big";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 254; i++; id[i] = 117; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "brother"; fonet[i] = "/ˈbrʌðər/"; cesky[i] = "bratr"; zvuk[i] = "brother";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 255; i++; id[i] = 118; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "brother-in-law"; fonet[i] = "/ˈbrʌðərɪnlɔː/"; cesky[i] = "švagr"; zvuk[i] = "brother-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 256; i++; id[i] = 119; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "child"; fonet[i] = "/tʃaɪld/"; cesky[i] = "dítě"; zvuk[i] = "child";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 257; i++; id[i] = 120; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "children"; fonet[i] = "/ˈtʃɪldrən/"; cesky[i] = "děti"; zvuk[i] = "children";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 258; i++; id[i] = 121; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "cousin"; fonet[i] = "/ˈkʌzən/"; cesky[i] = "bratranec,sestřenice"; zvuk[i] = "cousin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 259; i++; id[i] = 122; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "dad"; fonet[i] = "/dæd/"; cesky[i] = "tatínek, táta"; zvuk[i] = "dad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 260; i++; id[i] = 123; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "daughter"; fonet[i] = "/ˈdɔːtər/"; cesky[i] = "dcera"; zvuk[i] = "daughter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 261; i++; id[i] = 124; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "family"; fonet[i] = "/ˈfæməli/"; cesky[i] = "rodina"; zvuk[i] = "family";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 262; i++; id[i] = 125; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "father"; fonet[i] = "/ˈfɑːðər/"; cesky[i] = "otec"; zvuk[i] = "father";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 263; i++; id[i] = 126; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "father-in-law"; fonet[i] = "/ˈfɑːðərɪnlɔː/"; cesky[i] = "tchán"; zvuk[i] = "father-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 264; i++; id[i] = 127; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "grandad"; fonet[i] = "/ˈɡrændæd/"; cesky[i] = "děda"; zvuk[i] = "grandad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 265; i++; id[i] = 128; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "grandfather"; fonet[i] = "/ˈɡrænfɑːðər/"; cesky[i] = "dědeček"; zvuk[i] = "grandfather";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 266; i++; id[i] = 129; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "grandma"; fonet[i] = "/ˈɡrænmɑː/"; cesky[i] = "babička (neformálně)"; zvuk[i] = "grandma";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 267; i++; id[i] = 130; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "grandmother"; fonet[i] = "/ˈɡrænmʌðər/"; cesky[i] = "babička"; zvuk[i] = "grandmother";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 268; i++; id[i] = 131; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "grandparents"; fonet[i] = "/ˈɡrænpeərənts/"; cesky[i] = "prarodiče"; zvuk[i] = "grandparents";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 269; i++; id[i] = 132; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "just"; fonet[i] = "/dʒʌst/"; cesky[i] = "právě, zrovna"; zvuk[i] = "just";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 270; i++; id[i] = 133; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "mother"; fonet[i] = "/ˈmʌðər/"; cesky[i] = "matka"; zvuk[i] = "mother";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 271; i++; id[i] = 134; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "mother-in-law"; fonet[i] = "/ˈmʌðərɪnlɔː/"; cesky[i] = "tchýně"; zvuk[i] = "mother-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 272; i++; id[i] = 135; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "mum"; fonet[i] = "/mʌm/"; cesky[i] = "maminka, máma"; zvuk[i] = "mum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 273; i++; id[i] = 136; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "only"; fonet[i] = "/ˈəʊnli/"; cesky[i] = "pouze, jen"; zvuk[i] = "only";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 274; i++; id[i] = 137; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "an only child"; fonet[i] = "/ˌəʊnli ˈtʃaɪld/"; cesky[i] = "jedináček"; zvuk[i] = "only-child";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 275; i++; id[i] = 138; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "other"; fonet[i] = "/ˈʌðər/"; cesky[i] = "jiný, další"; zvuk[i] = "other";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 276; i++; id[i] = 139; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "parents"; fonet[i] = "/ˈpeərənts/"; cesky[i] = "rodiče"; zvuk[i] = "parents";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 277; i++; id[i] = 140; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "siblings"; fonet[i] = "/ˈsɪblɪŋs/"; cesky[i] = "sourozenci"; zvuk[i] = "siblings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 278; i++; id[i] = 141; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "sister"; fonet[i] = "/ˈsɪstər/"; cesky[i] = "sestra"; zvuk[i] = "sister";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 279; i++; id[i] = 142; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "sister-in-law"; fonet[i] = "/ˈsɪstərɪnlɔː/"; cesky[i] = "švagrová"; zvuk[i] = "sister-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 280; i++; id[i] = 143; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "son"; fonet[i] = "/sʌn/"; cesky[i] = "syn"; zvuk[i] = "son";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 281; i++; id[i] = 144; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "soon"; fonet[i] = "/suːn/"; cesky[i] = "brzy"; zvuk[i] = "soon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 282; i++; id[i] = 145; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "uncle"; fonet[i] = "/ˈʌŋkəl/"; cesky[i] = "strýc, strejda"; zvuk[i] = "uncle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 283; i++; id[i] = 146; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "visit"; fonet[i] = "/ˈvɪzɪt/"; cesky[i] = "navštívit"; zvuk[i] = "visit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 284; i++; id[i] = 147; xx = 1; idKurz[i] = 17; idLekce[i] = 5; ang[i] = "young"; fonet[i] = "/jʌŋ/"; cesky[i] = "mladý"; zvuk[i] = "young";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 285; i++; id[i] = 218; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "block of flats"; fonet[i] = "/blɒk əv ˈflæts/"; cesky[i] = "panelák"; zvuk[i] = "block-of-flats";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 286; i++; id[i] = 219; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "busy"; fonet[i] = "/ˈbɪzi/"; cesky[i] = "hektický, rušný"; zvuk[i] = "busy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 287; i++; id[i] = 220; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "centre"; fonet[i] = "/ˈsentə/"; cesky[i] = "centrum, střed"; zvuk[i] = "centre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 288; i++; id[i] = 221; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "city"; fonet[i] = "/ˈsɪti/"; cesky[i] = "město"; zvuk[i] = "city";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 289; i++; id[i] = 222; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "close"; fonet[i] = "/kləʊz/"; cesky[i] = "blízko, blízký"; zvuk[i] = "close";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 290; i++; id[i] = 223; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "closer"; fonet[i] = "/ˈkləʊsə/"; cesky[i] = "blíž, bližší"; zvuk[i] = "closer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 291; i++; id[i] = 224; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "cool"; fonet[i] = "/kuːl/"; cesky[i] = "super"; zvuk[i] = "cool";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 292; i++; id[i] = 225; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "countryside"; fonet[i] = "/ˈkʌntrisaɪd/"; cesky[i] = "venkov"; zvuk[i] = "countryside";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 293; i++; id[i] = 226; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "detached"; fonet[i] = "/dɪˈtætʃt/"; cesky[i] = "samostatně stojící"; zvuk[i] = "detached";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 294; i++; id[i] = 227; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "flat"; fonet[i] = "/flæt/"; cesky[i] = "byt"; zvuk[i] = "flat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 295; i++; id[i] = 228; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "floor"; fonet[i] = "/flɔː/"; cesky[i] = "poschodí, patro"; zvuk[i] = "floor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 296; i++; id[i] = 229; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "friend"; fonet[i] = "/frend/"; cesky[i] = "kamarád/ka"; zvuk[i] = "friend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 297; i++; id[i] = 230; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "ground floor"; fonet[i] = "/ɡraʊnd flɔː/"; cesky[i] = "přízemí"; zvuk[i] = "ground-floor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 298; i++; id[i] = 231; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "have"; fonet[i] = "/hæv/"; cesky[i] = "mít, vlastnit"; zvuk[i] = "have";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 299; i++; id[i] = 232; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "house"; fonet[i] = "/haʊs/"; cesky[i] = "dům"; zvuk[i] = "house";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 300; i++; id[i] = 233; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "lift"; fonet[i] = "/lɪft/"; cesky[i] = "výtah"; zvuk[i] = "lift";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 301; i++; id[i] = 234; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "live"; fonet[i] = "/lɪv/"; cesky[i] = "bydlet, žít"; zvuk[i] = "live";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 302; i++; id[i] = 235; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "modern"; fonet[i] = "/ˈmɒdən/"; cesky[i] = "moderní"; zvuk[i] = "modern";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 303; i++; id[i] = 236; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "need"; fonet[i] = "/niːd/"; cesky[i] = "potřebovat"; zvuk[i] = "need";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 304; i++; id[i] = 237; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "new"; fonet[i] = "/njuː/"; cesky[i] = "nový"; zvuk[i] = "new";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 305; i++; id[i] = 238; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "quiet"; fonet[i] = "/ˈkwaɪət/"; cesky[i] = "tichý, klidný"; zvuk[i] = "quiet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 306; i++; id[i] = 239; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "semi-detached"; fonet[i] = "/ˌsemi dɪˈtætʃt/"; cesky[i] = "půl(domek)"; zvuk[i] = "semi-detached";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 307; i++; id[i] = 240; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "small"; fonet[i] = "/smɔːl/"; cesky[i] = "malý"; zvuk[i] = "small";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 308; i++; id[i] = 241; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "stairs"; fonet[i] = "/steəz/"; cesky[i] = "schody, schodiště"; zvuk[i] = "stairs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 309; i++; id[i] = 242; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "that"; fonet[i] = "/ðæt/"; cesky[i] = "to, toto"; zvuk[i] = "that";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 310; i++; id[i] = 243; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "use"; fonet[i] = "/juːz/"; cesky[i] = "použít, užívat"; zvuk[i] = "use";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 311; i++; id[i] = 244; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "want to"; fonet[i] = "/wɒnt tə/"; cesky[i] = "chtít"; zvuk[i] = "want-to";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 312; i++; id[i] = 245; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "was"; fonet[i] = "/wɒz/"; cesky[i] = "byl/a"; zvuk[i] = "was";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 313; i++; id[i] = 246; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "with"; fonet[i] = "/wɪð/"; cesky[i] = "s"; zvuk[i] = "with";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 314; i++; id[i] = 247; xx = 1; idKurz[i] = 17; idLekce[i] = 6; ang[i] = "work"; fonet[i] = "/wɜːk/"; cesky[i] = "práce"; zvuk[i] = "work";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 315; i++; id[i] = 410; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "also"; fonet[i] = "/ˈɔːlsəʊ/"; cesky[i] = "také"; zvuk[i] = "also";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 316; i++; id[i] = 411; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "armchair"; fonet[i] = "/ˈɑːmtʃeər/"; cesky[i] = "křeslo"; zvuk[i] = "armchair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 317; i++; id[i] = 412; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "balcony"; fonet[i] = "/ˈbælkəni/"; cesky[i] = "balkón"; zvuk[i] = "balcony";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 318; i++; id[i] = 413; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "bath"; fonet[i] = "/bɑːθ/"; cesky[i] = "vana"; zvuk[i] = "bath";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 319; i++; id[i] = 414; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "bathroom"; fonet[i] = "/ˈbɑːθruːm/"; cesky[i] = "koupelna"; zvuk[i] = "bathroom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 320; i++; id[i] = 415; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "bed"; fonet[i] = "/bed/"; cesky[i] = "postel"; zvuk[i] = "bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 321; i++; id[i] = 416; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "bedroom"; fonet[i] = "/ˈbedruːm/"; cesky[i] = "ložnice"; zvuk[i] = "bedroom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 322; i++; id[i] = 417; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "bedside table"; fonet[i] = "/ˌbedsaɪd ˈteɪbəl/"; cesky[i] = "noční stolek"; zvuk[i] = "bedside-table";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 323; i++; id[i] = 418; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "bin"; fonet[i] = "/bɪn/"; cesky[i] = "odpadkový koš"; zvuk[i] = "bin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 324; i++; id[i] = 419; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "bookshelf"; fonet[i] = "/ˈbʊkʃelf/"; cesky[i] = "police na knihy"; zvuk[i] = "bookshelf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 325; i++; id[i] = 420; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "carpet"; fonet[i] = "/ˈkɑːpɪt/"; cesky[i] = "koberec"; zvuk[i] = "carpet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 326; i++; id[i] = 421; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "chair"; fonet[i] = "/tʃeə/"; cesky[i] = "židle"; zvuk[i] = "chair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 327; i++; id[i] = 422; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "coffee table"; fonet[i] = "/ˈkɒfi ˌteɪbəl/"; cesky[i] = "čajový stolek"; zvuk[i] = "coffee-table";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 328; i++; id[i] = 423; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "computer"; fonet[i] = "/kəmˈpjuːtər/"; cesky[i] = "počítač"; zvuk[i] = "computer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 329; i++; id[i] = 424; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "cooker"; fonet[i] = "/ˈkʊkə/"; cesky[i] = "sporák, vařič"; zvuk[i] = "cooker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 330; i++; id[i] = 425; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "couch"; fonet[i] = "/kaʊtʃ/"; cesky[i] = "gauč"; zvuk[i] = "couch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 331; i++; id[i] = 426; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "cupboard"; fonet[i] = "/ˈkʌbəd/"; cesky[i] = "kredenc"; zvuk[i] = "cupboard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 332; i++; id[i] = 427; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "desk"; fonet[i] = "/desk/"; cesky[i] = "psací stůl"; zvuk[i] = "desk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 333; i++; id[i] = 428; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "dishwasher"; fonet[i] = "/ˈdɪʃˌwɒʃə/"; cesky[i] = "myčka"; zvuk[i] = "dishwasher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 334; i++; id[i] = 429; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "door"; fonet[i] = "/dɔː/"; cesky[i] = "dveře"; zvuk[i] = "door";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 335; i++; id[i] = 430; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "drawer"; fonet[i] = "/drɔːə/"; cesky[i] = "šuplík"; zvuk[i] = "drawer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 336; i++; id[i] = 431; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "freezer"; fonet[i] = "/ˈfriː.zə/"; cesky[i] = "mrazák"; zvuk[i] = "freezer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 337; i++; id[i] = 432; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "fridge"; fonet[i] = "/frɪdʒ/"; cesky[i] = "lednice"; zvuk[i] = "fridge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 338; i++; id[i] = 433; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "furniture"; fonet[i] = "/ˈfɜːnɪtʃər/"; cesky[i] = "nábytek"; zvuk[i] = "furniture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 339; i++; id[i] = 434; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "good luck"; fonet[i] = "/ɡʊd lʌk/"; cesky[i] = "hodně štěstí"; zvuk[i] = "good-luck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 340; i++; id[i] = 435; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "hall"; fonet[i] = "/hɔːl/"; cesky[i] = "chodba"; zvuk[i] = "hall";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 341; i++; id[i] = 436; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "kitchen"; fonet[i] = "/ˈkɪtʃən/"; cesky[i] = "kuchyně"; zvuk[i] = "kitchen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 342; i++; id[i] = 437; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "lamp"; fonet[i] = "/læmp/"; cesky[i] = "lampa"; zvuk[i] = "lamp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 343; i++; id[i] = 438; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "laptop"; fonet[i] = "/ˈlæptɒp/"; cesky[i] = "notebook, přenosný počítač"; zvuk[i] = "laptop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 344; i++; id[i] = 439; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "light"; fonet[i] = "/laɪt/"; cesky[i] = "světlo"; zvuk[i] = "light";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 345; i++; id[i] = 440; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "living room"; fonet[i] = "/ˈlɪvɪŋ ˌruːm/"; cesky[i] = "obývací pokoj"; zvuk[i] = "living-room";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 346; i++; id[i] = 441; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "luck"; fonet[i] = "/lʌk/"; cesky[i] = "štěstí"; zvuk[i] = "luck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 347; i++; id[i] = 442; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "mirror"; fonet[i] = "/ˈmɪrə/"; cesky[i] = "zrcadlo"; zvuk[i] = "mirror";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 348; i++; id[i] = 443; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "oven"; fonet[i] = "/ˈʌvən/"; cesky[i] = "trouba"; zvuk[i] = "oven";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 349; i++; id[i] = 444; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "picture"; fonet[i] = "/ˈpɪktʃər/"; cesky[i] = "obraz"; zvuk[i] = "picture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 350; i++; id[i] = 445; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "put up"; fonet[i] = "/pʊt ʌp/"; cesky[i] = "pověsit"; zvuk[i] = "put-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 351; i++; id[i] = 446; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "room"; fonet[i] = "/ruːm/"; cesky[i] = "pokoj"; zvuk[i] = "room";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 352; i++; id[i] = 447; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "sink"; fonet[i] = "/sɪŋk/"; cesky[i] = "umyvadlo"; zvuk[i] = "sink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 353; i++; id[i] = 448; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "shelf"; fonet[i] = "/ʃelf/"; cesky[i] = "police"; zvuk[i] = "shelf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 354; i++; id[i] = 449; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "shower"; fonet[i] = "/ʃaʊə/"; cesky[i] = "sprcha"; zvuk[i] = "shower";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 355; i++; id[i] = 450; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "still"; fonet[i] = "/stɪl/"; cesky[i] = "pořád, ještě"; zvuk[i] = "still";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 356; i++; id[i] = 451; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "table"; fonet[i] = "/ˈteɪbəl/"; cesky[i] = "stůl"; zvuk[i] = "table";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 357; i++; id[i] = 452; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "toilet"; fonet[i] = "/ˈtɔɪ.lət/"; cesky[i] = "záchod"; zvuk[i] = "toilet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 358; i++; id[i] = 453; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "TV"; fonet[i] = "/ˌtiːˈviː/"; cesky[i] = "televize"; zvuk[i] = "tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 359; i++; id[i] = 454; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "wall"; fonet[i] = "/wɔːl/"; cesky[i] = "zeď"; zvuk[i] = "wall";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 360; i++; id[i] = 455; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "wallpaper"; fonet[i] = "/ˈwɔːlˌpeɪpə/"; cesky[i] = "plakát"; zvuk[i] = "wallpaper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 361; i++; id[i] = 456; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "wardrobe"; fonet[i] = "/ˈwɔːdrəʊb/"; cesky[i] = "skříň"; zvuk[i] = "wardrobe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 362; i++; id[i] = 457; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "washing machine"; fonet[i] = "/ˈwɒʃɪŋ məˌʃiːn/"; cesky[i] = "pračka"; zvuk[i] = "washing-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 363; i++; id[i] = 458; xx = 1; idKurz[i] = 17; idLekce[i] = 7; ang[i] = "window"; fonet[i] = "/ˈwɪndəʊ/"; cesky[i] = "okno"; zvuk[i] = "window";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 364; i++; id[i] = 459; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "boring"; fonet[i] = "/ˈbɔːrɪŋ/"; cesky[i] = "nudný"; zvuk[i] = "boring";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 365; i++; id[i] = 460; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "clean"; fonet[i] = "/kliːn/"; cesky[i] = "čistit, vyčistit"; zvuk[i] = "clean";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 366; i++; id[i] = 461; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "dirty"; fonet[i] = "/ˈdɜːti/"; cesky[i] = "špinavý"; zvuk[i] = "dirty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 367; i++; id[i] = 462; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "dishes"; fonet[i] = "/ˈdɪʃɪz/"; cesky[i] = "nádobí"; zvuk[i] = "dishes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 368; i++; id[i] = 463; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "do the washing"; fonet[i] = "/duː ðə ˈwɒʃɪŋ/"; cesky[i] = "prát prádlo"; zvuk[i] = "do-the-washing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 369; i++; id[i] = 464; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "dry"; fonet[i] = "/draɪ/"; cesky[i] = "suchý"; zvuk[i] = "dry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 370; i++; id[i] = 465; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "dust"; fonet[i] = "/dʌst/"; cesky[i] = "utírat prach"; zvuk[i] = "dust";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 371; i++; id[i] = 466; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "hard"; fonet[i] = "/hɑːd/"; cesky[i] = "těžký, tvrdý"; zvuk[i] = "hard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 372; i++; id[i] = 467; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "housework"; fonet[i] = "/ˈhaʊswɜːk/"; cesky[i] = "domácí práce"; zvuk[i] = "housework";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 373; i++; id[i] = 468; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "iron"; fonet[i] = "/aɪən/"; cesky[i] = "žehlit"; zvuk[i] = "iron";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 374; i++; id[i] = 469; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "mop"; fonet[i] = "/mɒp/"; cesky[i] = "vytírat"; zvuk[i] = "mop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 375; i++; id[i] = 470; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "then"; fonet[i] = "/ðen/"; cesky[i] = "poté, pak"; zvuk[i] = "then";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 376; i++; id[i] = 471; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "thing"; fonet[i] = "/θɪŋ/"; cesky[i] = "věc"; zvuk[i] = "thing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 377; i++; id[i] = 472; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "tidy"; fonet[i] = "/ˈtaɪdi/"; cesky[i] = "uklízet"; zvuk[i] = "tidy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 378; i++; id[i] = 473; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "vacuum"; fonet[i] = "/ˈvækjuːm/"; cesky[i] = "vysávat"; zvuk[i] = "vacuum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 379; i++; id[i] = 474; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "vacuum cleaner"; fonet[i] = "/ˈvækjuːm ˌkliːnə/"; cesky[i] = "vysavač"; zvuk[i] = "vacuum-cleaner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 380; i++; id[i] = 475; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "wash up"; fonet[i] = "/wɒʃ ʌp/"; cesky[i] = "umývat nádobí"; zvuk[i] = "wash-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 381; i++; id[i] = 476; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "washing"; fonet[i] = "/ˈwɒʃ.ɪŋ/"; cesky[i] = "mytí, umývání"; zvuk[i] = "washing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 382; i++; id[i] = 784; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "broom"; fonet[i] = "/bruːm/"; cesky[i] = "koště"; zvuk[i] = "broom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 383; i++; id[i] = 785; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "brush"; fonet[i] = "/brʌʃ/"; cesky[i] = "smetáček"; zvuk[i] = "brush";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 384; i++; id[i] = 786; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "dustpan"; fonet[i] = "/ˈdʌstpæn/"; cesky[i] = "lopatka"; zvuk[i] = "dust-pan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 385; i++; id[i] = 787; xx = 1; idKurz[i] = 17; idLekce[i] = 8; ang[i] = "sweep"; fonet[i] = "/swiːp/"; cesky[i] = "zametat"; zvuk[i] = "sweep";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 386; i++; id[i] = 477; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "angry"; fonet[i] = "/ˈæŋɡri/"; cesky[i] = "naštvaný, rozzlobený"; zvuk[i] = "angry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 387; i++; id[i] = 478; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "bills"; fonet[i] = "/bɪlz/"; cesky[i] = "účty"; zvuk[i] = "bills";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 388; i++; id[i] = 479; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "electricity"; fonet[i] = "/ˌelɪkˈtrɪsəti/"; cesky[i] = "elektřina"; zvuk[i] = "electricity";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 389; i++; id[i] = 480; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "expensive"; fonet[i] = "/ɪkˈspensɪv/"; cesky[i] = "drahý"; zvuk[i] = "expensive";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 390; i++; id[i] = 481; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "gas"; fonet[i] = "/ɡæs/"; cesky[i] = "plyn"; zvuk[i] = "gas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 391; i++; id[i] = 482; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "landlord"; fonet[i] = "/ˈlændlɔːd/"; cesky[i] = "bytný"; zvuk[i] = "landlord";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 392; i++; id[i] = 483; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "money"; fonet[i] = "/ˈmʌni/"; cesky[i] = "peníze"; zvuk[i] = "money";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 393; i++; id[i] = 484; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "mortgage"; fonet[i] = "/ˈmɔːɡɪdʒ/"; cesky[i] = "hypotéka"; zvuk[i] = "mortgage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 394; i++; id[i] = 485; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "no"; fonet[i] = "/nəʊ/"; cesky[i] = "ne, žádný"; zvuk[i] = "no";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 395; i++; id[i] = 486; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "pay"; fonet[i] = "/peɪ/"; cesky[i] = "zaplatit, platit"; zvuk[i] = "pay";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 396; i++; id[i] = 487; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "rent"; fonet[i] = "/rent/"; cesky[i] = "nájem"; zvuk[i] = "rent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 397; i++; id[i] = 488; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "to rent"; fonet[i] = "/tə rent/"; cesky[i] = "pronajmout"; zvuk[i] = "to-rent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 398; i++; id[i] = 489; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "this"; fonet[i] = "/ðɪs/"; cesky[i] = "tento"; zvuk[i] = "this";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 399; i++; id[i] = 490; xx = 1; idKurz[i] = 17; idLekce[i] = 9; ang[i] = "water"; fonet[i] = "/ˈwɔːtə/"; cesky[i] = "voda"; zvuk[i] = "water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 400; i++; id[i] = 491; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "apple"; fonet[i] = "/ˈæpəl/"; cesky[i] = "jablko"; zvuk[i] = "apple";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 401; i++; id[i] = 492; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "apricot"; fonet[i] = "/ˈeɪprɪkɒt/"; cesky[i] = "meruňka"; zvuk[i] = "apricot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 402; i++; id[i] = 493; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "bacon"; fonet[i] = "/ˈbeɪkən/"; cesky[i] = "slanina"; zvuk[i] = "bacon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 403; i++; id[i] = 494; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "banana"; fonet[i] = "/bəˈnɑːnə/"; cesky[i] = "banán"; zvuk[i] = "banana";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 404; i++; id[i] = 495; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "basil"; fonet[i] = "/ˈbæzəl/"; cesky[i] = "bazalka"; zvuk[i] = "basil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 405; i++; id[i] = 496; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "beans"; fonet[i] = "/biːnz/"; cesky[i] = "fazole"; zvuk[i] = "beans";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 406; i++; id[i] = 497; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "beef"; fonet[i] = "/biːf/"; cesky[i] = "hovězí maso"; zvuk[i] = "beef";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 407; i++; id[i] = 498; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "beer"; fonet[i] = "/bɪər/"; cesky[i] = "pivo"; zvuk[i] = "beer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 408; i++; id[i] = 499; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "beetroot"; fonet[i] = "/ˈbiːtruːt/"; cesky[i] = "červená řepa"; zvuk[i] = "beetroot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 409; i++; id[i] = 500; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "biscuit"; fonet[i] = "/ˈbɪskɪt/"; cesky[i] = "sušenka, oplatka"; zvuk[i] = "biscuit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 410; i++; id[i] = 501; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "bitter"; fonet[i] = "/ˈbɪtə/"; cesky[i] = "hořký"; zvuk[i] = "bitter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 411; i++; id[i] = 502; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "blackberry"; fonet[i] = "/ˈblækbəri/"; cesky[i] = "ostružina"; zvuk[i] = "blackberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 412; i++; id[i] = 503; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "blackcurrant"; fonet[i] = "/ˌblækˈkʌrənt/"; cesky[i] = "černý rybíz"; zvuk[i] = "blackcurrant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 413; i++; id[i] = 504; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "blueberry"; fonet[i] = "/ˈbluːˌberi/"; cesky[i] = "borůvka"; zvuk[i] = "blueberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 414; i++; id[i] = 505; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "bread"; fonet[i] = "/bred/"; cesky[i] = "chléb"; zvuk[i] = "bread";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 415; i++; id[i] = 506; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "breakfast"; fonet[i] = "/ˈbrekfəst/"; cesky[i] = "snídaně"; zvuk[i] = "breakfast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 416; i++; id[i] = 507; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "broccoli"; fonet[i] = "/ˈbrɒkəli/"; cesky[i] = "brokolice"; zvuk[i] = "broccoli";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 417; i++; id[i] = 508; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "butter"; fonet[i] = "/ˈbʌtər/"; cesky[i] = "máslo"; zvuk[i] = "butter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 418; i++; id[i] = 509; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cabbage"; fonet[i] = "/ˈkæbɪdʒ/"; cesky[i] = "zelí"; zvuk[i] = "cabbage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 419; i++; id[i] = 510; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cake"; fonet[i] = "/keɪk/"; cesky[i] = "koláč, dort"; zvuk[i] = "cake";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 420; i++; id[i] = 511; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "carrot"; fonet[i] = "/ˈkærət/"; cesky[i] = "mrkev"; zvuk[i] = "carrot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 421; i++; id[i] = 512; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "carp"; fonet[i] = "/kɑːp/"; cesky[i] = "kapr"; zvuk[i] = "carp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 422; i++; id[i] = 513; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cauliflower"; fonet[i] = "/ˈkɒlɪˌflaʊər/"; cesky[i] = "květák"; zvuk[i] = "cauliflower";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 423; i++; id[i] = 514; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "celery"; fonet[i] = "/ˈseləri/"; cesky[i] = "celer"; zvuk[i] = "celery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 424; i++; id[i] = 515; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "champagne"; fonet[i] = "/ʃæmˈpeɪn/"; cesky[i] = "šampaňské"; zvuk[i] = "champagne";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 425; i++; id[i] = 516; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cheese"; fonet[i] = "/tʃiːz/"; cesky[i] = "sýr"; zvuk[i] = "cheese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 426; i++; id[i] = 517; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cherry"; fonet[i] = "/ˈtʃeri/"; cesky[i] = "třešeň"; zvuk[i] = "cherry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 427; i++; id[i] = 518; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "chicken"; fonet[i] = "/ˈtʃɪkɪn/"; cesky[i] = "kuře, kuřecí maso"; zvuk[i] = "chicken";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 428; i++; id[i] = 519; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "chips"; fonet[i] = "/tʃɪps/"; cesky[i] = "hranolky"; zvuk[i] = "chips";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 429; i++; id[i] = 520; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "chives"; fonet[i] = "/tʃaɪvz/"; cesky[i] = "pažitka"; zvuk[i] = "chives";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 430; i++; id[i] = 521; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "chocolate"; fonet[i] = "/ˈtʃɒklət/"; cesky[i] = "čokoláda"; zvuk[i] = "chocolate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 431; i++; id[i] = 522; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cocktail"; fonet[i] = "/ˈkɒkteɪl/"; cesky[i] = "koktejl"; zvuk[i] = "cocktail";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 432; i++; id[i] = 523; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "coconut"; fonet[i] = "/ˈkəʊkənʌt/"; cesky[i] = "kokos"; zvuk[i] = "coconut";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 433; i++; id[i] = 524; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "coffee"; fonet[i] = "/ˈkɒfi/"; cesky[i] = "káva"; zvuk[i] = "coffee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 434; i++; id[i] = 525; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cold"; fonet[i] = "/kəʊld/"; cesky[i] = "studený"; zvuk[i] = "cold";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 435; i++; id[i] = 526; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "corn"; fonet[i] = "/kɔːn/"; cesky[i] = "kukuřice"; zvuk[i] = "corn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 436; i++; id[i] = 527; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "courgette"; fonet[i] = "/kɔːˈʒet/"; cesky[i] = "cuketa"; zvuk[i] = "courgette";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 437; i++; id[i] = 528; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "couscous"; fonet[i] = "/ˈkuːskuːs/"; cesky[i] = "kuskus"; zvuk[i] = "couscous";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 438; i++; id[i] = 529; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "cream"; fonet[i] = "/kriːm/"; cesky[i] = "smetana"; zvuk[i] = "cream";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 439; i++; id[i] = 530; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "crisps"; fonet[i] = "/krɪsps/"; cesky[i] = "chipsy, brambůrky"; zvuk[i] = "crisps";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 440; i++; id[i] = 531; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "dairy product"; fonet[i] = "/ˈdeəri ˈprɒdʌkt/"; cesky[i] = "mléčný výrobek"; zvuk[i] = "dairy-product";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 441; i++; id[i] = 532; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "dinner"; fonet[i] = "/ˈdɪnə/"; cesky[i] = "večeře"; zvuk[i] = "dinner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 442; i++; id[i] = 533; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "dumpling"; fonet[i] = "/ˈdʌmplɪŋ/"; cesky[i] = "knedlík"; zvuk[i] = "dumpling";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 443; i++; id[i] = 534; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "eat"; fonet[i] = "/iːt/"; cesky[i] = "jíst"; zvuk[i] = "eat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 444; i++; id[i] = 535; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "eggs"; fonet[i] = "/eɡ/"; cesky[i] = "vajíčka"; zvuk[i] = "eggs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 445; i++; id[i] = 536; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "fish"; fonet[i] = "/fɪʃ/"; cesky[i] = "ryba"; zvuk[i] = "fish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 446; i++; id[i] = 537; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "flour"; fonet[i] = "/flaʊə/"; cesky[i] = "mouka"; zvuk[i] = "flour";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 447; i++; id[i] = 538; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "fruit"; fonet[i] = "/fruːt/"; cesky[i] = "ovoce"; zvuk[i] = "fruit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 448; i++; id[i] = 539; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "garlic"; fonet[i] = "/ˈɡɑːlɪk/"; cesky[i] = "česnek"; zvuk[i] = "garlic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 449; i++; id[i] = 540; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "grapes"; fonet[i] = "/ɡreɪps/"; cesky[i] = "hroznové víno"; zvuk[i] = "grapes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 450; i++; id[i] = 541; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "ham"; fonet[i] = "/hæm/"; cesky[i] = "šunka"; zvuk[i] = "ham";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 451; i++; id[i] = 542; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "horseradish"; fonet[i] = "/ˈhɔːsˌrædɪʃ/"; cesky[i] = "křen"; zvuk[i] = "horseradish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 452; i++; id[i] = 543; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "hot"; fonet[i] = "/hɒt/"; cesky[i] = "horký"; zvuk[i] = "hot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 453; i++; id[i] = 544; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "hot meal"; fonet[i] = "/hɒt mɪəl/"; cesky[i] = "teplé jídlo"; zvuk[i] = "hot-meal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 454; i++; id[i] = 545; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "ice cream"; fonet[i] = "/ˌaɪs ˈkriːm/"; cesky[i] = "zmrzlina"; zvuk[i] = "ice-cream";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 455; i++; id[i] = 546; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "jam"; fonet[i] = "/dʒæm/"; cesky[i] = "džem"; zvuk[i] = "jam";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 456; i++; id[i] = 547; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "juice"; fonet[i] = "/dʒuːs/"; cesky[i] = "džus"; zvuk[i] = "juice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 457; i++; id[i] = 548; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "ketchup"; fonet[i] = "/ˈketʃʌp/"; cesky[i] = "kečup"; zvuk[i] = "ketchup";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 458; i++; id[i] = 549; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "lamb"; fonet[i] = "/læm/"; cesky[i] = "jehněčí"; zvuk[i] = "lamb";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 459; i++; id[i] = 550; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "lemon"; fonet[i] = "/ˈlemən/"; cesky[i] = "citrón"; zvuk[i] = "lemon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 460; i++; id[i] = 551; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "lemonade"; fonet[i] = "/ˌleməˈneɪd/"; cesky[i] = "citronáda"; zvuk[i] = "lemonade";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 461; i++; id[i] = 552; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "lettuce"; fonet[i] = "/ˈletɪs/"; cesky[i] = "hlávkový salát"; zvuk[i] = "lettuce";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 462; i++; id[i] = 553; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "lime"; fonet[i] = "/laɪm/"; cesky[i] = "limetka"; zvuk[i] = "lime";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 463; i++; id[i] = 554; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "lunch"; fonet[i] = "/lʌntʃ/"; cesky[i] = "oběd"; zvuk[i] = "lunch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 464; i++; id[i] = 555; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "mango"; fonet[i] = "/ˈmæŋɡəʊ/"; cesky[i] = "mango"; zvuk[i] = "mango";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 465; i++; id[i] = 556; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "marjoram"; fonet[i] = "/ˈmɑːdʒərəm/"; cesky[i] = "mojoránka"; zvuk[i] = "marjoram";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 466; i++; id[i] = 557; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "mashed potatoes"; fonet[i] = "/ˌmæʃt pəˈteɪtəʊz/"; cesky[i] = "bramborová kaše"; zvuk[i] = "mashed-potatoes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 467; i++; id[i] = 558; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "mayonnaise"; fonet[i] = "/ˌmeɪəˈneɪz/"; cesky[i] = "majonéza"; zvuk[i] = "mayonnaise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 468; i++; id[i] = 559; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "meal"; fonet[i] = "/mɪəl/"; cesky[i] = "jídlo"; zvuk[i] = "meal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 469; i++; id[i] = 560; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "meat"; fonet[i] = "/miːt/"; cesky[i] = "maso"; zvuk[i] = "meat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 470; i++; id[i] = 561; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "melon"; fonet[i] = "/ˈmelən/"; cesky[i] = "meloun"; zvuk[i] = "melon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 471; i++; id[i] = 562; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "milk"; fonet[i] = "/mɪlk/"; cesky[i] = "mléko"; zvuk[i] = "milk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 472; i++; id[i] = 563; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "mincemeat"; fonet[i] = "/ˈmɪnsmiːt/"; cesky[i] = "mleté maso"; zvuk[i] = "mincemeat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 473; i++; id[i] = 564; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "mushroom"; fonet[i] = "/ˈmʌʃruːm/"; cesky[i] = "houba"; zvuk[i] = "mushroom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 474; i++; id[i] = 565; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "mustard"; fonet[i] = "/ˈmʌstəd/"; cesky[i] = "hořčice"; zvuk[i] = "mustard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 475; i++; id[i] = 566; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "oil"; fonet[i] = "/ɔɪl/"; cesky[i] = "olej"; zvuk[i] = "oil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 476; i++; id[i] = 567; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "onion"; fonet[i] = "/ˈʌnjən/"; cesky[i] = "cibule"; zvuk[i] = "onion";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 477; i++; id[i] = 568; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "orange"; fonet[i] = "/ˈɒrɪndʒ/"; cesky[i] = "pomeranč"; zvuk[i] = "orange";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 478; i++; id[i] = 569; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "parsley"; fonet[i] = "/ˈpɑːsli/"; cesky[i] = "petžel"; zvuk[i] = "parsley";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 479; i++; id[i] = 570; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "pasta"; fonet[i] = "/ˈpæstə/"; cesky[i] = "těstoviny"; zvuk[i] = "pasta";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 480; i++; id[i] = 571; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "peach"; fonet[i] = "/piːtʃ/"; cesky[i] = "broskev"; zvuk[i] = "peach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 481; i++; id[i] = 572; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "pear"; fonet[i] = "/peə/"; cesky[i] = "hruška"; zvuk[i] = "pear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 482; i++; id[i] = 573; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "peas"; fonet[i] = "/piːz/"; cesky[i] = "hrášek"; zvuk[i] = "peas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 483; i++; id[i] = 574; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "pepper"; fonet[i] = "/ˈpepə/"; cesky[i] = "pepř, paprika"; zvuk[i] = "pepper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 484; i++; id[i] = 575; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "pickles"; fonet[i] = "/ˈpɪkəlz/"; cesky[i] = "kyselé okurky"; zvuk[i] = "pickles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 485; i++; id[i] = 576; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "pineapple"; fonet[i] = "/ˈpaɪnˌæpəl/"; cesky[i] = "ananas"; zvuk[i] = "pineapple";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 486; i++; id[i] = 577; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "plum"; fonet[i] = "/plʌm/"; cesky[i] = "švestka"; zvuk[i] = "plum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 487; i++; id[i] = 578; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "popcorn"; fonet[i] = "/ˈpɒpkɔːn/"; cesky[i] = "popcorn"; zvuk[i] = "popcorn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 488; i++; id[i] = 579; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "pork"; fonet[i] = "/pɔːk/"; cesky[i] = "vepřové maso"; zvuk[i] = "pork";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 489; i++; id[i] = 580; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "porridge"; fonet[i] = "/ˈpɒrɪdʒ/"; cesky[i] = "ovesná kaše"; zvuk[i] = "porridge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 490; i++; id[i] = 581; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "potatoes"; fonet[i] = "/pəˈteɪtəʊz/"; cesky[i] = "brambory"; zvuk[i] = "potatoes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 491; i++; id[i] = 582; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "potato salad"; fonet[i] = "/pəˌteɪtəʊ ˈsæləd/"; cesky[i] = "bramborový salát"; zvuk[i] = "potato-salad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 492; i++; id[i] = 583; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "radish"; fonet[i] = "/ˈrædɪʃ/"; cesky[i] = "ředkvičky"; zvuk[i] = "radish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 493; i++; id[i] = 584; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "raspberry"; fonet[i] = "/ˈrɑːzbəri/"; cesky[i] = "malina"; zvuk[i] = "raspberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 494; i++; id[i] = 585; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "redcurrant"; fonet[i] = "/ˈredˌkʌrənt/"; cesky[i] = "červený rybíz"; zvuk[i] = "redcurrant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 495; i++; id[i] = 586; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "rice"; fonet[i] = "/raɪs/"; cesky[i] = "rýže"; zvuk[i] = "rice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 496; i++; id[i] = 587; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "rum"; fonet[i] = "/rʌm/"; cesky[i] = "rum"; zvuk[i] = "rum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 497; i++; id[i] = 588; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "salad"; fonet[i] = "/ˈsæləd/"; cesky[i] = "salát"; zvuk[i] = "salad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 498; i++; id[i] = 589; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "salami"; fonet[i] = "/səˈlɑːmi/"; cesky[i] = "salám"; zvuk[i] = "salami";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 499; i++; id[i] = 590; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "salmon"; fonet[i] = "/ˈsæmən/"; cesky[i] = "losos"; zvuk[i] = "salmon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 500; i++; id[i] = 591; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "salt"; fonet[i] = "/sɒlt/"; cesky[i] = "sůl"; zvuk[i] = "salt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 501; i++; id[i] = 592; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "salty"; fonet[i] = "/ˈsɒlti/"; cesky[i] = "slaný"; zvuk[i] = "salty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 502; i++; id[i] = 593; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "sandwich"; fonet[i] = "/ˈsænwɪdʒ/"; cesky[i] = "sedvič"; zvuk[i] = "sandwich";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 503; i++; id[i] = 594; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "seafood"; fonet[i] = "/ˈsiːfuːd/"; cesky[i] = "mořské plody"; zvuk[i] = "seafood";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 504; i++; id[i] = 595; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "soft drink"; fonet[i] = "/ˌsɒft ˈdrɪŋk/"; cesky[i] = "nealkoholický nápoj"; zvuk[i] = "soft-drink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 505; i++; id[i] = 596; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "soup"; fonet[i] = "/suːp/"; cesky[i] = "polévka"; zvuk[i] = "soup";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 506; i++; id[i] = 597; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "spirit"; fonet[i] = "/ˈspɪrɪt/"; cesky[i] = "tvrdý alkohol"; zvuk[i] = "spirit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 507; i++; id[i] = 598; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "spring onion"; fonet[i] = "/ˌsprɪŋ ˈʌnjən/"; cesky[i] = "jarní cibulka"; zvuk[i] = "spring-onion";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 508; i++; id[i] = 599; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "sparkling water"; fonet[i] = "/ˌspɑːklɪŋ ˈwɔːtə/"; cesky[i] = "perlivá voda"; zvuk[i] = "sparkling-water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 509; i++; id[i] = 600; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "spicy"; fonet[i] = "/ˈspaɪsi/"; cesky[i] = "kořeněný, pikantní"; zvuk[i] = "spicy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 510; i++; id[i] = 601; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "spinach"; fonet[i] = "/ˈspɪnɪtʃ/"; cesky[i] = "špenát"; zvuk[i] = "spinach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 511; i++; id[i] = 602; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "steak"; fonet[i] = "/steɪk/"; cesky[i] = "steak"; zvuk[i] = "steak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 512; i++; id[i] = 603; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "still water"; fonet[i] = "/stɪl ˈwɔːtə/"; cesky[i] = "neperlivá voda"; zvuk[i] = "still-water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 513; i++; id[i] = 604; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "strawberry"; fonet[i] = "/ˈstrɔːbəri/"; cesky[i] = "jahoda"; zvuk[i] = "strawberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 514; i++; id[i] = 605; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "sour"; fonet[i] = "/saʊə/"; cesky[i] = "kyselý"; zvuk[i] = "sour";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 515; i++; id[i] = 606; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "sugar"; fonet[i] = "/ˈʃʊɡə/"; cesky[i] = "curk"; zvuk[i] = "sugar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 516; i++; id[i] = 607; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "sweet"; fonet[i] = "/swiːt/"; cesky[i] = "sladký"; zvuk[i] = "sweet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 517; i++; id[i] = 608; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "tea"; fonet[i] = "/tiː/"; cesky[i] = "čaj"; zvuk[i] = "tea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 518; i++; id[i] = 609; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "tofu"; fonet[i] = "/ˈtəʊfuː/"; cesky[i] = "tofu"; zvuk[i] = "tofu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 519; i++; id[i] = 610; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "trout"; fonet[i] = "/traʊt/"; cesky[i] = "pstruh"; zvuk[i] = "trout";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 520; i++; id[i] = 611; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "turkey"; fonet[i] = "/ˈtɜːki/"; cesky[i] = "krůta, krocan"; zvuk[i] = "turkey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 521; i++; id[i] = 612; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "vegetable"; fonet[i] = "/ˈvedʒtəbəl/"; cesky[i] = "zelenina"; zvuk[i] = "vegetable";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 522; i++; id[i] = 613; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "vinegar"; fonet[i] = "/ˈvɪnɪɡə/"; cesky[i] = "ocet"; zvuk[i] = "vinegar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 523; i++; id[i] = 614; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "watermelon"; fonet[i] = "/ˈwɔːtəˌmelən/"; cesky[i] = "vodní meloun"; zvuk[i] = "watermelon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 524; i++; id[i] = 615; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "wine"; fonet[i] = "/waɪn/"; cesky[i] = "víno"; zvuk[i] = "wine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 525; i++; id[i] = 616; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "yeast"; fonet[i] = "/jiːst/"; cesky[i] = "droždí"; zvuk[i] = "yeast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 526; i++; id[i] = 617; xx = 1; idKurz[i] = 17; idLekce[i] = 10; ang[i] = "yoghurt"; fonet[i] = "/ˈjɒɡət/"; cesky[i] = "jogurt"; zvuk[i] = "yoghurt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 527; i++; id[i] = 618; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "aisle"; fonet[i] = "/aɪl/"; cesky[i] = "ulička"; zvuk[i] = "aisle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 528; i++; id[i] = 619; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "bag"; fonet[i] = "/bæɡ/"; cesky[i] = "taška"; zvuk[i] = "bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 529; i++; id[i] = 620; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "bakery"; fonet[i] = "/ˈbeɪkəri/"; cesky[i] = "pekárna"; zvuk[i] = "bakery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 530; i++; id[i] = 621; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "basket"; fonet[i] = "/ˈbɑːskɪt/"; cesky[i] = "košík"; zvuk[i] = "basket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 531; i++; id[i] = 622; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "butcher"; fonet[i] = "/ˈbʊtʃər/"; cesky[i] = "řezník"; zvuk[i] = "butcher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 532; i++; id[i] = 623; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "cashier"; fonet[i] = "/kæʃˈɪər/"; cesky[i] = "pokladní"; zvuk[i] = "cashier";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 533; i++; id[i] = 624; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "change"; fonet[i] = "/tʃeɪndʒ/"; cesky[i] = "peníze nazpět"; zvuk[i] = "change";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 534; i++; id[i] = 625; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "checkouts"; fonet[i] = "/ˈtʃekaʊts/"; cesky[i] = "pokladny"; zvuk[i] = "checkouts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 535; i++; id[i] = 626; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "chemist"; fonet[i] = "/ˈkemɪst/"; cesky[i] = "drogerie"; zvuk[i] = "chemist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 536; i++; id[i] = 627; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "close"; fonet[i] = "/kləʊz/"; cesky[i] = "zavřeno"; zvuk[i] = "close";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 537; i++; id[i] = 628; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "coin"; fonet[i] = "/kɔɪn/"; cesky[i] = "mince"; zvuk[i] = "coin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 538; i++; id[i] = 629; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "counter"; fonet[i] = "/ˈkaʊntə/"; cesky[i] = "pult"; zvuk[i] = "counter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 539; i++; id[i] = 630; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "debit card"; fonet[i] = "/ˈdebɪt ˌkɑːd/"; cesky[i] = "debetní karta"; zvuk[i] = "debit-card";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 540; i++; id[i] = 631; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "discount"; fonet[i] = "/ˈdɪskaʊnt/"; cesky[i] = "sleva"; zvuk[i] = "discount";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 541; i++; id[i] = 632; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "farmers' market"; fonet[i] = "/ˈfɑːməz ˌmɑːkɪt/"; cesky[i] = "farmářský trh"; zvuk[i] = "farmers'-market";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 542; i++; id[i] = 633; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "fresh"; fonet[i] = "/freʃ/"; cesky[i] = "čerstvý"; zvuk[i] = "fresh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 543; i++; id[i] = 634; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "frozen"; fonet[i] = "/ˈfrəʊzən/"; cesky[i] = "mražený"; zvuk[i] = "frozen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 544; i++; id[i] = 635; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "grocery"; fonet[i] = "/ˈɡrəʊsəri/"; cesky[i] = "potraviny, obchod s potravinami"; zvuk[i] = "grocery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 545; i++; id[i] = 636; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "idea"; fonet[i] = "/aɪˈdɪə/"; cesky[i] = "nápad"; zvuk[i] = "idea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 546; i++; id[i] = 637; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "newsagent"; fonet[i] = "/ˈnjuːzˌeɪdʒənt/"; cesky[i] = "trafika, novinový stánek"; zvuk[i] = "newsagent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 547; i++; id[i] = 638; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "offer"; fonet[i] = "/ˈɒfər/"; cesky[i] = "nabídka"; zvuk[i] = "offer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 548; i++; id[i] = 639; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "online"; fonet[i] = "/ˈɒnlaɪn/"; cesky[i] = "online, na internetu"; zvuk[i] = "online";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 549; i++; id[i] = 640; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "open"; fonet[i] = "/ˈəʊpən/"; cesky[i] = "otevřeno"; zvuk[i] = "open";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 550; i++; id[i] = 641; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "order"; fonet[i] = "/ˈɔːdər/"; cesky[i] = "objednávka"; zvuk[i] = "order";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 551; i++; id[i] = 642; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "plastic bag"; fonet[i] = "/ˈplæstɪk bæɡ/"; cesky[i] = "igelitka"; zvuk[i] = "plastic-bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 552; i++; id[i] = 643; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "queue"; fonet[i] = "/kjuː/"; cesky[i] = "fronta"; zvuk[i] = "queue";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 553; i++; id[i] = 644; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "receipt"; fonet[i] = "/rɪˈsiːt/"; cesky[i] = "účtenka"; zvuk[i] = "receipt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 554; i++; id[i] = 645; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "self-checkouts"; fonet[i] = "/self ˈtʃekaʊts/"; cesky[i] = "samoobslužné pokladny"; zvuk[i] = "self-checkouts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 555; i++; id[i] = 646; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "shopping"; fonet[i] = "/ˈʃɒp.ɪŋ/"; cesky[i] = "nakupování"; zvuk[i] = "shopping";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 556; i++; id[i] = 647; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "shopping centre"; fonet[i] = "/ˈʃɒpɪŋ ˌsentər/"; cesky[i] = "nákupní centrum"; zvuk[i] = "shopping-centre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 557; i++; id[i] = 648; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "shopping list"; fonet[i] = "/ˈʃɒpɪŋ ˌlɪst/"; cesky[i] = "nákupní seznam"; zvuk[i] = "shopping-list";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 558; i++; id[i] = 649; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "shopping trolley"; fonet[i] = "/ˈʃɒpɪŋ ˌtrɒl.i/"; cesky[i] = "nákupní vozík"; zvuk[i] = "shopping-trolley";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 559; i++; id[i] = 650; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "special"; fonet[i] = "/ˈspeʃəl/"; cesky[i] = "speciální"; zvuk[i] = "special";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 560; i++; id[i] = 651; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "stationery shop"; fonet[i] = "/ˈsteɪʃənəri ʃɒp/"; cesky[i] = "papírnictví"; zvuk[i] = "stationery-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 561; i++; id[i] = 652; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "supermarket"; fonet[i] = "/ˈsuːpəˌmɑːkɪt/"; cesky[i] = "supermarket"; zvuk[i] = "supermarket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 562; i++; id[i] = 653; xx = 1; idKurz[i] = 17; idLekce[i] = 11; ang[i] = "to shop"; fonet[i] = "/tə ʃɒp/"; cesky[i] = "nakupovat"; zvuk[i] = "to-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 563; i++; id[i] = 654; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "a pinch of"; fonet[i] = "/ə pɪnʧ ɒv/"; cesky[i] = "špetka …"; zvuk[i] = "a-pinch-of";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 564; i++; id[i] = 655; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "add"; fonet[i] = "/æd/"; cesky[i] = "přidat"; zvuk[i] = "add";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 565; i++; id[i] = 656; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "bake"; fonet[i] = "/beɪk/"; cesky[i] = "péct"; zvuk[i] = "bake";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 566; i++; id[i] = 657; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "baking tray"; fonet[i] = "/ˈbeɪkɪŋ ˌtreɪ/ "; cesky[i] = "pečící plech"; zvuk[i] = "baking-tray";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 567; i++; id[i] = 658; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "boil"; fonet[i] = "/bɔɪl/"; cesky[i] = "vařit, vřít"; zvuk[i] = "boil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 568; i++; id[i] = 659; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "bowl"; fonet[i] = "/bəʊl/ "; cesky[i] = "míska, miska"; zvuk[i] = "bowl";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 569; i++; id[i] = 660; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "chop"; fonet[i] = "/tʃɒp/ "; cesky[i] = "sekat"; zvuk[i] = "chop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 570; i++; id[i] = 661; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "chopping board"; fonet[i] = "/ˈʧɒpɪŋ bɔːd/"; cesky[i] = "prkénko na krájení"; zvuk[i] = "chopping-board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 571; i++; id[i] = 662; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "colander"; fonet[i] = "/ˈkɒləndər/ "; cesky[i] = "cedník"; zvuk[i] = "colander";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 572; i++; id[i] = 663; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "cuisine"; fonet[i] = "/kwɪˈziːn/"; cesky[i] = "kuchyně (tradiční jídla)"; zvuk[i] = "cuisine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 573; i++; id[i] = 664; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "cup"; fonet[i] = "/kʌp/"; cesky[i] = "šálek"; zvuk[i] = "cup";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 574; i++; id[i] = 665; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "cut"; fonet[i] = "/kʌt/"; cesky[i] = "krájet"; zvuk[i] = "cut";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 575; i++; id[i] = 666; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "cutlery"; fonet[i] = "/ˈkʌtləri/ "; cesky[i] = "příbory"; zvuk[i] = "cutlery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 576; i++; id[i] = 667; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "dip"; fonet[i] = "/dɪp/ "; cesky[i] = "namáčet"; zvuk[i] = "dip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 577; i++; id[i] = 668; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "dough"; fonet[i] = "/dəʊ/ "; cesky[i] = "těsto"; zvuk[i] = "dough";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 578; i++; id[i] = 669; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "dry"; fonet[i] = "/draɪ/"; cesky[i] = "sušit, suchý"; zvuk[i] = "dry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 579; i++; id[i] = 670; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "fork"; fonet[i] = "/fɔːk/ "; cesky[i] = "vidlička"; zvuk[i] = "fork";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 580; i++; id[i] = 671; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "fry"; fonet[i] = "/fraɪ/"; cesky[i] = "smažit"; zvuk[i] = "fry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 581; i++; id[i] = 672; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "frying pan"; fonet[i] = "/ˈfraɪɪŋ pæn/"; cesky[i] = "pánev na smažení"; zvuk[i] = "frying-pan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 582; i++; id[i] = 673; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "grate"; fonet[i] = "/ɡreɪt/"; cesky[i] = "strouhat"; zvuk[i] = "grate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 583; i++; id[i] = 674; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "grater"; fonet[i] = "/ˈɡreɪtə/ "; cesky[i] = "struhadlo"; zvuk[i] = "grater";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 584; i++; id[i] = 675; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "gravy"; fonet[i] = "/ˈɡreɪvi/"; cesky[i] = "šťáva z masa"; zvuk[i] = "gravy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 585; i++; id[i] = 676; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "ingredient"; fonet[i] = "/ɪnˈɡriːdiənt/ "; cesky[i] = "ingredience"; zvuk[i] = "ingredient";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 586; i++; id[i] = 677; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "knife"; fonet[i] = "/naɪf/"; cesky[i] = "nůž"; zvuk[i] = "knife";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 587; i++; id[i] = 678; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "ladle"; fonet[i] = "/ˈleɪdəl/"; cesky[i] = "naběračka"; zvuk[i] = "ladle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 588; i++; id[i] = 679; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "mash"; fonet[i] = "/mæʃ/"; cesky[i] = "mačkat, rozmačkat"; zvuk[i] = "mash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 589; i++; id[i] = 680; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "meat mallet"; fonet[i] = "/miːt ˈmælɪt/"; cesky[i] = "palička na maso"; zvuk[i] = "meat-mallet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 590; i++; id[i] = 681; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "melt"; fonet[i] = "/melt/ "; cesky[i] = "tát, roztát"; zvuk[i] = "melt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 591; i++; id[i] = 682; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "mix"; fonet[i] = "/mɪks/"; cesky[i] = "mixovat"; zvuk[i] = "mix";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 592; i++; id[i] = 683; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "mug"; fonet[i] = "/mʌɡ/"; cesky[i] = "hrnek"; zvuk[i] = "mug";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 593; i++; id[i] = 684; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "peel"; fonet[i] = "/piːl/ "; cesky[i] = "loupat, škrábat"; zvuk[i] = "peel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 594; i++; id[i] = 685; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "peeler"; fonet[i] = "/ˈpiːlə/ "; cesky[i] = "škrabka"; zvuk[i] = "peeler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 595; i++; id[i] = 686; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "plate"; fonet[i] = "/pleɪt/"; cesky[i] = "talíř"; zvuk[i] = "plate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 596; i++; id[i] = 687; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "pour"; fonet[i] = "/pɔː/ "; cesky[i] = "nalévat"; zvuk[i] = "poor2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 597; i++; id[i] = 688; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "roast"; fonet[i] = "/rəʊst/"; cesky[i] = "péct (maso)"; zvuk[i] = "roast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 598; i++; id[i] = 689; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "sauce"; fonet[i] = "/sɔːs/ "; cesky[i] = "omáčka"; zvuk[i] = "sauce";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 599; i++; id[i] = 690; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "saucepan"; fonet[i] = "/ˈsɔːspən/"; cesky[i] = "rendlík"; zvuk[i] = "saucepan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 600; i++; id[i] = 691; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "saucer"; fonet[i] = "/ˈsɔːsə/"; cesky[i] = "podšálek"; zvuk[i] = "saucer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 601; i++; id[i] = 692; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "scales"; fonet[i] = "/skeɪlz/"; cesky[i] = "kuhyňská váha"; zvuk[i] = "scales";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 602; i++; id[i] = 693; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "simmer"; fonet[i] = "/ˈsɪmə/"; cesky[i] = "probublávat"; zvuk[i] = "simmer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 603; i++; id[i] = 694; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "slice"; fonet[i] = "/slaɪs/"; cesky[i] = "krájet (na plátky)"; zvuk[i] = "slice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 604; i++; id[i] = 695; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "smoke"; fonet[i] = "/sməʊk/"; cesky[i] = "udit, kouřit"; zvuk[i] = "smoke";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 605; i++; id[i] = 696; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "spoon"; fonet[i] = "/spuːn/ "; cesky[i] = "lžíce"; zvuk[i] = "spoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 606; i++; id[i] = 697; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "spread"; fonet[i] = "/spred/"; cesky[i] = "rozetřít"; zvuk[i] = "spread";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 607; i++; id[i] = 698; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "stir"; fonet[i] = "/stɜː/"; cesky[i] = "míchat"; zvuk[i] = "stir";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 608; i++; id[i] = 699; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "table spoon"; fonet[i] = "/ˈteɪbl spuːn/"; cesky[i] = "polévková lžíce"; zvuk[i] = "tablespoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 609; i++; id[i] = 700; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "taste"; fonet[i] = "/teɪst/"; cesky[i] = "ochutnat, chutnat"; zvuk[i] = "taste";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 610; i++; id[i] = 701; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "tea spoon"; fonet[i] = "/tiː spuːn/"; cesky[i] = "čajová lžička"; zvuk[i] = "teaspoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 611; i++; id[i] = 702; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "tin"; fonet[i] = "/tɪn/"; cesky[i] = "plechovka, konzerva"; zvuk[i] = "tin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 612; i++; id[i] = 703; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "wash"; fonet[i] = "/wɒʃ/ "; cesky[i] = "mýt, umýt"; zvuk[i] = "wash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 613; i++; id[i] = 704; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "whisk"; fonet[i] = "/wɪsk/ "; cesky[i] = "šlehat, našlehat"; zvuk[i] = "whisk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 614; i++; id[i] = 705; xx = 1; idKurz[i] = 17; idLekce[i] = 12; ang[i] = "wooden spoon"; fonet[i] = "/ˈwʊdn spuːn/ "; cesky[i] = "vařečka"; zvuk[i] = "wooden-spoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 615; i++; id[i] = 706; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "amazing"; fonet[i] = "/əˈmeɪzɪŋ/"; cesky[i] = "úžasný"; zvuk[i] = "amazing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 616; i++; id[i] = 707; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "bar"; fonet[i] = "/bɑː/"; cesky[i] = "bar"; zvuk[i] = "bar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 617; i++; id[i] = 708; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "bill"; fonet[i] = "/bɪl/"; cesky[i] = "účet"; zvuk[i] = "bill";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 618; i++; id[i] = 709; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "cafe"; fonet[i] = "/ˈkæfeɪ/"; cesky[i] = "kavárna"; zvuk[i] = "cafe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 619; i++; id[i] = 710; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "chef"; fonet[i] = "/ʃef/"; cesky[i] = "šéfkuchař"; zvuk[i] = "chef";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 620; i++; id[i] = 711; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "delicious"; fonet[i] = "/dɪˈlɪʃəs/"; cesky[i] = "výborný"; zvuk[i] = "delicious";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 621; i++; id[i] = 712; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "dessert"; fonet[i] = "/dɪˈzɜːt/"; cesky[i] = "dezert"; zvuk[i] = "dessert";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 622; i++; id[i] = 713; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "enjoy your meal"; fonet[i] = "/ɪnˈʤɔɪ jɔː miːl/"; cesky[i] = "doboru chuť"; zvuk[i] = "enjoy-your-meal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 623; i++; id[i] = 714; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "fast food"; fonet[i] = "/ˌfɑːst ˈfuːd/"; cesky[i] = "rychlé občerstvení"; zvuk[i] = "fast-food";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 624; i++; id[i] = 715; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "guest"; fonet[i] = "/ɡest/"; cesky[i] = "zákazník"; zvuk[i] = "guest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 625; i++; id[i] = 716; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "hungry"; fonet[i] = "/ˈhʌŋɡri/"; cesky[i] = "hladový"; zvuk[i] = "hungry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 626; i++; id[i] = 717; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "leave"; fonet[i] = "/liːv/"; cesky[i] = "nechat"; zvuk[i] = "leave";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 627; i++; id[i] = 718; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "main course"; fonet[i] = "/ˌmeɪn ˈkɔːs/"; cesky[i] = "hlavní chod"; zvuk[i] = "main-course";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 628; i++; id[i] = 719; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "make"; fonet[i] = "/meɪk/"; cesky[i] = "dělat"; zvuk[i] = "make";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 629; i++; id[i] = 720; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "medium"; fonet[i] = "/ˈmiːdiəm/"; cesky[i] = "středně propečený (steak,…)"; zvuk[i] = "medium";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 630; i++; id[i] = 721; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "menu"; fonet[i] = "/ˈmenjuː/"; cesky[i] = "jídelní lístek"; zvuk[i] = "menu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 631; i++; id[i] = 722; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "napkin"; fonet[i] = "/ˈnæpkɪn/"; cesky[i] = "ubrousek"; zvuk[i] = "napkin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 632; i++; id[i] = 723; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "pub"; fonet[i] = "/pʌb/"; cesky[i] = "hospoda"; zvuk[i] = "pub";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 633; i++; id[i] = 724; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "rare"; fonet[i] = "/reə/"; cesky[i] = "krvavý (steak,…)"; zvuk[i] = "rare";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 634; i++; id[i] = 725; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "ready"; fonet[i] = "/ˈredi/"; cesky[i] = "připravený, hotový"; zvuk[i] = "ready";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 635; i++; id[i] = 726; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "recommend"; fonet[i] = "/ˌrekəˈmend/"; cesky[i] = "doporučit"; zvuk[i] = "recommend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 636; i++; id[i] = 727; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "reservation"; fonet[i] = "/ˌrezəˈveɪʃən/"; cesky[i] = "rezervace"; zvuk[i] = "reservation";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 637; i++; id[i] = 728; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "restaurant"; fonet[i] = "/ˈrestrɒnt/"; cesky[i] = "restaurace"; zvuk[i] = "restaurant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 638; i++; id[i] = 729; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "set menu"; fonet[i] = "/set ˈmenjuː /"; cesky[i] = "denní nabídka"; zvuk[i] = "set-menu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 639; i++; id[i] = 730; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "side dish"; fonet[i] = "/ˈsaɪd ˌdɪʃ/"; cesky[i] = "příloha"; zvuk[i] = "side-dish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 640; i++; id[i] = 731; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "starter"; fonet[i] = "/ˈstɑːtə/"; cesky[i] = "předkrm"; zvuk[i] = "starter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 641; i++; id[i] = 732; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "tap water"; fonet[i] = "/ˈtæp ˌwɔːtər/"; cesky[i] = "kohoutková voda"; zvuk[i] = "tap-water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 642; i++; id[i] = 733; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "tip"; fonet[i] = "/tɪp/"; cesky[i] = "spropitné"; zvuk[i] = "tip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 643; i++; id[i] = 734; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "waiter"; fonet[i] = "/ˈweɪtə/"; cesky[i] = "číšník"; zvuk[i] = "waiter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 644; i++; id[i] = 735; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "waitress"; fonet[i] = "/ˈweɪtrəs/"; cesky[i] = "servírka"; zvuk[i] = "waitress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 645; i++; id[i] = 736; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "well done"; fonet[i] = "/wel dʌn/"; cesky[i] = "propečený (steak,…)"; zvuk[i] = "well-done";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 646; i++; id[i] = 737; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "wine list"; fonet[i] = "/waɪn lɪst/"; cesky[i] = "vinný lístek"; zvuk[i] = "wine-list";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 647; i++; id[i] = 738; xx = 1; idKurz[i] = 17; idLekce[i] = 13; ang[i] = "yummy"; fonet[i] = "/ˈjʌmi/"; cesky[i] = "mňamka"; zvuk[i] = "yummy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 648; i++; id[i] = 739; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "ankle"; fonet[i] = "/ˈæŋkəl/"; cesky[i] = "kotník"; zvuk[i] = "ankle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 649; i++; id[i] = 740; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "arms"; fonet[i] = "/ɑːmz/"; cesky[i] = "paže"; zvuk[i] = "arms";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 650; i++; id[i] = 741; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "back"; fonet[i] = "/bæk/"; cesky[i] = "záda"; zvuk[i] = "back";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 651; i++; id[i] = 742; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "body"; fonet[i] = "/ˈbɒdi/"; cesky[i] = "tělo"; zvuk[i] = "body";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 652; i++; id[i] = 743; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "bottom"; fonet[i] = "/ˈbɒtəm/"; cesky[i] = "zadek"; zvuk[i] = "bottom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 653; i++; id[i] = 744; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "brain"; fonet[i] = "/breɪn/"; cesky[i] = "mozek"; zvuk[i] = "brain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 654; i++; id[i] = 745; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "breast"; fonet[i] = "/brest/"; cesky[i] = "prso"; zvuk[i] = "breast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 655; i++; id[i] = 746; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "calf"; fonet[i] = "/kɑːf/"; cesky[i] = "lýtko"; zvuk[i] = "calf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 656; i++; id[i] = 747; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "cheek"; fonet[i] = "/tʃiːk/"; cesky[i] = "tvář"; zvuk[i] = "cheek";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 657; i++; id[i] = 748; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "chest"; fonet[i] = "/tʃest/"; cesky[i] = "hruď"; zvuk[i] = "chest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 658; i++; id[i] = 749; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "ear"; fonet[i] = "/ɪə/"; cesky[i] = "ucho"; zvuk[i] = "ear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 659; i++; id[i] = 750; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "elbow"; fonet[i] = "/ˈelbəʊ/"; cesky[i] = "loket"; zvuk[i] = "elbow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 660; i++; id[i] = 751; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "eyebrow"; fonet[i] = "/ˈaɪbraʊ/"; cesky[i] = "obočí"; zvuk[i] = "eyebrow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 661; i++; id[i] = 752; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "eye"; fonet[i] = "/aɪ/"; cesky[i] = "oko"; zvuk[i] = "eye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 662; i++; id[i] = 753; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "face"; fonet[i] = "/feɪs/"; cesky[i] = "obličej"; zvuk[i] = "face";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 663; i++; id[i] = 754; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "feet"; fonet[i] = "/fiːt/"; cesky[i] = "chodidla"; zvuk[i] = "feet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 664; i++; id[i] = 755; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "finger"; fonet[i] = "/ˈfɪŋɡə/"; cesky[i] = "prst (u ruky)"; zvuk[i] = "finger";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 665; i++; id[i] = 756; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "foot"; fonet[i] = "/fʊt/"; cesky[i] = "chodidlo"; zvuk[i] = "foot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 666; i++; id[i] = 757; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "forehead"; fonet[i] = "/ˈfɔːhed/"; cesky[i] = "čelo"; zvuk[i] = "forehead";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 667; i++; id[i] = 758; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "hair"; fonet[i] = "/heə/"; cesky[i] = "vlasy"; zvuk[i] = "hair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 668; i++; id[i] = 759; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "hand"; fonet[i] = "/hænd/"; cesky[i] = "ruka"; zvuk[i] = "hand";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 669; i++; id[i] = 760; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "head"; fonet[i] = "/hed/"; cesky[i] = "hlava"; zvuk[i] = "head";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 670; i++; id[i] = 761; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "heart"; fonet[i] = "/hɑːt/"; cesky[i] = "srdce"; zvuk[i] = "heart";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 671; i++; id[i] = 762; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "heel"; fonet[i] = "/hiːl/"; cesky[i] = "pata"; zvuk[i] = "heel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 672; i++; id[i] = 763; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "kidney"; fonet[i] = "/ˈkɪdni/"; cesky[i] = "ledvina"; zvuk[i] = "kidney";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 673; i++; id[i] = 764; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "knee"; fonet[i] = "/niː/"; cesky[i] = "koleno"; zvuk[i] = "knee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 674; i++; id[i] = 765; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "leg"; fonet[i] = "/leg/"; cesky[i] = "noha"; zvuk[i] = "leg";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 675; i++; id[i] = 766; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "lip"; fonet[i] = "/lɪp/"; cesky[i] = "ret"; zvuk[i] = "lip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 676; i++; id[i] = 767; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "liver"; fonet[i] = "/ˈlɪvər/"; cesky[i] = "játra"; zvuk[i] = "liver";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 677; i++; id[i] = 768; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "lungs"; fonet[i] = "/lʌŋz/"; cesky[i] = "plíce"; zvuk[i] = "lungs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 678; i++; id[i] = 769; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "mouth"; fonet[i] = "/maʊθ/"; cesky[i] = "ústa"; zvuk[i] = "mouth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 679; i++; id[i] = 770; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "neck"; fonet[i] = "/nek/"; cesky[i] = "krk"; zvuk[i] = "neck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 680; i++; id[i] = 771; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "nose"; fonet[i] = "/nəʊz/"; cesky[i] = "nos"; zvuk[i] = "nose";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 681; i++; id[i] = 772; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "palm"; fonet[i] = "/pɑːm/"; cesky[i] = "dlaň"; zvuk[i] = "palm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 682; i++; id[i] = 773; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "shoulder"; fonet[i] = "/ˈʃəʊldə/"; cesky[i] = "rameno"; zvuk[i] = "shoulder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 683; i++; id[i] = 774; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "skeleton"; fonet[i] = "/ˈskelətən/"; cesky[i] = "kostra"; zvuk[i] = "skeleton";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 684; i++; id[i] = 775; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "skin"; fonet[i] = "/skɪn/"; cesky[i] = "kůže"; zvuk[i] = "skin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 685; i++; id[i] = 776; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "stomach"; fonet[i] = "/ˈstʌmək/"; cesky[i] = "žaludek, břicho"; zvuk[i] = "stomach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 686; i++; id[i] = 777; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "teeth"; fonet[i] = "/tiːθ/"; cesky[i] = "zuby"; zvuk[i] = "teeth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 687; i++; id[i] = 778; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "thigh"; fonet[i] = "/θaɪ/"; cesky[i] = "stehno"; zvuk[i] = "thigh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 688; i++; id[i] = 779; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "toe"; fonet[i] = "/təʊ/"; cesky[i] = "prst (u nohy)"; zvuk[i] = "toe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 689; i++; id[i] = 780; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "tongue"; fonet[i] = "/tʌŋ/"; cesky[i] = "jazyk"; zvuk[i] = "tongue";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 690; i++; id[i] = 781; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "tooth"; fonet[i] = "/tuːθ/"; cesky[i] = "zub"; zvuk[i] = "tooth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 691; i++; id[i] = 782; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "veins"; fonet[i] = "/veɪnz/"; cesky[i] = "žíly"; zvuk[i] = "veins";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 692; i++; id[i] = 783; xx = 1; idKurz[i] = 17; idLekce[i] = 14; ang[i] = "wrist"; fonet[i] = "/rɪst/"; cesky[i] = "zápěstí"; zvuk[i] = "wrist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 693; i++; id[i] = 800; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "ache"; fonet[i] = "/eɪk/"; cesky[i] = "bolest"; zvuk[i] = "ache";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 694; i++; id[i] = 801; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "allergy"; fonet[i] = "/ˈælədʒi/"; cesky[i] = "alergie"; zvuk[i] = "allergy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 695; i++; id[i] = 802; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "ambulance"; fonet[i] = "/ˈæmbjələns/"; cesky[i] = "záchranka"; zvuk[i] = "ambulance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 696; i++; id[i] = 803; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "antibiotics"; fonet[i] = "/ˌæntibaɪˈɒtɪk/"; cesky[i] = "antibiotika"; zvuk[i] = "antibiotics";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 697; i++; id[i] = 804; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "appointment"; fonet[i] = "/əˈpɔɪntmənt/"; cesky[i] = "termín u lékaře"; zvuk[i] = "appointment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 698; i++; id[i] = 805; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "blister"; fonet[i] = "/ˈblɪstə/"; cesky[i] = "puchýř"; zvuk[i] = "blister";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 699; i++; id[i] = 806; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "bruise"; fonet[i] = "/bruːz/"; cesky[i] = "modřina"; zvuk[i] = "bruise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 700; i++; id[i] = 807; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "cancer"; fonet[i] = "/ˈkænsə/"; cesky[i] = "rakovina"; zvuk[i] = "cancer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 701; i++; id[i] = 808; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "cast"; fonet[i] = "/kɑːst/"; cesky[i] = "sádra"; zvuk[i] = "cast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 702; i++; id[i] = 809; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "cough"; fonet[i] = "/kɒf/"; cesky[i] = "kašel"; zvuk[i] = "cough";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 703; i++; id[i] = 810; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "crutches"; fonet[i] = "/ˈkrʌʧɪz/"; cesky[i] = "berle"; zvuk[i] = "crutches";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 704; i++; id[i] = 811; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "C-section"; fonet[i] = "/ˈsiːˌsekʃən/"; cesky[i] = "císařský řez"; zvuk[i] = "c-section";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 705; i++; id[i] = 812; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "dentist"; fonet[i] = "/ˈdentɪst/"; cesky[i] = "zubař"; zvuk[i] = "dentist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 706; i++; id[i] = 813; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "diagnosis"; fonet[i] = "/ˌdaɪəɡˈnəʊsɪs/"; cesky[i] = "diagnóza"; zvuk[i] = "diagnosis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 707; i++; id[i] = 814; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "dislocate"; fonet[i] = "/ˈdɪsləkeɪt/"; cesky[i] = "vymknout"; zvuk[i] = "dislocate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 708; i++; id[i] = 815; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "doctor"; fonet[i] = "/ˈdɒktə/"; cesky[i] = "doktor"; zvuk[i] = "doctor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 709; i++; id[i] = 816; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "feel"; fonet[i] = "/fiːl/"; cesky[i] = "cítit se"; zvuk[i] = "feel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 710; i++; id[i] = 817; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "fever"; fonet[i] = "/ˈfiːvə/"; cesky[i] = "horečka"; zvuk[i] = "fever";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 711; i++; id[i] = 818; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "flu"; fonet[i] = "/fluː/"; cesky[i] = "chřipka"; zvuk[i] = "flu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 712; i++; id[i] = 819; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "general practitioner"; fonet[i] = "/ˌdʒenərəl ˈpræktɪs/"; cesky[i] = "obvodní lékař"; zvuk[i] = "general-practitioner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 713; i++; id[i] = 820; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "get well"; fonet[i] = "/ɡet ˈwel/"; cesky[i] = "uzdravit se"; zvuk[i] = "get-well";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 714; i++; id[i] = 821; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "GP"; fonet[i] = "/ˌdʒiː ˈpiː/"; cesky[i] = "obvodní lékař (zkratka)"; zvuk[i] = "gp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 715; i++; id[i] = 822; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "headache"; fonet[i] = "/ˈhedeɪk/"; cesky[i] = "bolest hlavy"; zvuk[i] = "headache";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 716; i++; id[i] = 823; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "health"; fonet[i] = "/helθ/"; cesky[i] = "zdraví"; zvuk[i] = "health";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 717; i++; id[i] = 824; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "hospital"; fonet[i] = "/ˈhɒspɪtəl/"; cesky[i] = "nemocnince"; zvuk[i] = "hospital";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 718; i++; id[i] = 825; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "hurt"; fonet[i] = "/hɜːt/"; cesky[i] = "bolet"; zvuk[i] = "hurt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 719; i++; id[i] = 826; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "check-up"; fonet[i] = "/ˈtʃek ʌp/"; cesky[i] = "kontrola"; zvuk[i] = "check-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 720; i++; id[i] = 827; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "chicken pox"; fonet[i] = "/ˈtʃɪkɪnpɒks/"; cesky[i] = "neštovice"; zvuk[i] = "chicken-pox";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 721; i++; id[i] = 828; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "ill"; fonet[i] = "/ɪl/"; cesky[i] = "nemocný"; zvuk[i] = "ill";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 722; i++; id[i] = 829; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "illness"; fonet[i] = "/ˈɪlnəs/"; cesky[i] = "nemoc"; zvuk[i] = "illness";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 723; i++; id[i] = 830; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "infection"; fonet[i] = "/ɪnˈfekʃən/"; cesky[i] = "infekce"; zvuk[i] = "infection";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 724; i++; id[i] = 831; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "injury"; fonet[i] = "/ˈɪndʒəri/"; cesky[i] = "zranění"; zvuk[i] = "injury";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 725; i++; id[i] = 832; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "insurance"; fonet[i] = "/ɪnˈʃɔːrəns/"; cesky[i] = "pojištění"; zvuk[i] = "insurance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 726; i++; id[i] = 833; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "long"; fonet[i] = "/lɒŋ/"; cesky[i] = "dlouhý, dlouze"; zvuk[i] = "long";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 727; i++; id[i] = 834; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "maybe"; fonet[i] = "/ˈmeɪbi/"; cesky[i] = "možná"; zvuk[i] = "maybe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 728; i++; id[i] = 835; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "medicine"; fonet[i] = "/ˈmedɪsən/"; cesky[i] = "lék"; zvuk[i] = "medicine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 729; i++; id[i] = 836; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "nurse"; fonet[i] = "/nɜːs/"; cesky[i] = "zdravotní sestra"; zvuk[i] = "nurse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 730; i++; id[i] = 837; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "operation"; fonet[i] = "/ˌɒpərˈeɪʃən/"; cesky[i] = "operace"; zvuk[i] = "operation";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 731; i++; id[i] = 838; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "optician"; fonet[i] = "/ɒpˈtɪʃən/"; cesky[i] = "optik"; zvuk[i] = "optician";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 732; i++; id[i] = 839; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "painkiller"; fonet[i] = "/ˈpeɪnˌkɪlər/"; cesky[i] = "lék proti bolesti"; zvuk[i] = "painkiller";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 733; i++; id[i] = 840; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "painful"; fonet[i] = "/ˈpeɪnfəl/"; cesky[i] = "bolestivý"; zvuk[i] = "painful";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 734; i++; id[i] = 841; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "patient"; fonet[i] = "/ˈpeɪʃənt/"; cesky[i] = "pacient"; zvuk[i] = "patient";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 735; i++; id[i] = 842; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "pharmacy"; fonet[i] = "/ˈfɑːməsi/"; cesky[i] = "lékárna"; zvuk[i] = "pharmacy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 736; i++; id[i] = 843; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "plaster"; fonet[i] = "/ˈplɑːstə/"; cesky[i] = "náplast"; zvuk[i] = "plaster";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 737; i++; id[i] = 844; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "prescription"; fonet[i] = "/prɪˈskrɪpʃən/"; cesky[i] = "předpis"; zvuk[i] = "prescription";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 738; i++; id[i] = 845; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "probably"; fonet[i] = "/ˈprɒbəbli/"; cesky[i] = "pravděpodobně"; zvuk[i] = "probably";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 739; i++; id[i] = 846; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "sick"; fonet[i] = "/sɪk/"; cesky[i] = "špatně"; zvuk[i] = "sick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 740; i++; id[i] = 847; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "sore throat"; fonet[i] = "/ˌsɔː ˈθrəʊt/"; cesky[i] = "bolest v krku"; zvuk[i] = "sore-throat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 741; i++; id[i] = 848; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "stomach ache"; fonet[i] = "/ˈstʌmək ˌeɪk/"; cesky[i] = "bolest břicha"; zvuk[i] = "stomach-ache";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 742; i++; id[i] = 849; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "surgeon"; fonet[i] = "/ˈsɜːdʒən/"; cesky[i] = "chirurg"; zvuk[i] = "surgeon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 743; i++; id[i] = 850; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "time"; fonet[i] = "/taɪm/"; cesky[i] = "čas"; zvuk[i] = "time";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 744; i++; id[i] = 851; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "wait"; fonet[i] = "/weɪt/"; cesky[i] = "čekat"; zvuk[i] = "weight2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 745; i++; id[i] = 852; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "waiting room"; fonet[i] = "/ˈweɪtɪŋ ˌruːm/"; cesky[i] = "čekárna"; zvuk[i] = "waiting-room";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 746; i++; id[i] = 853; xx = 1; idKurz[i] = 17; idLekce[i] = 15; ang[i] = "wrong"; fonet[i] = "/rɒŋ/"; cesky[i] = "špatný, špatně"; zvuk[i] = "wrong";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 747; i++; id[i] = 854; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "accident"; fonet[i] = "/ˈæksɪdənt/"; cesky[i] = "nehoda"; zvuk[i] = "accident";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 748; i++; id[i] = 855; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "ambulance"; fonet[i] = "/ˈæmbjələns/"; cesky[i] = "záchranka"; zvuk[i] = "ambulance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 749; i++; id[i] = 856; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "bag"; fonet[i] = "/bæɡ/"; cesky[i] = "taška, batoh"; zvuk[i] = "bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 750; i++; id[i] = 857; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "bleed"; fonet[i] = "/bliːd/"; cesky[i] = "krvácet"; zvuk[i] = "bleed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 751; i++; id[i] = 858; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "broken"; fonet[i] = "/ˈbrəʊkən/"; cesky[i] = "zlomený"; zvuk[i] = "broken";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 752; i++; id[i] = 859; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "burglar"; fonet[i] = "/ˈbɜːɡlə/"; cesky[i] = "bytový lupič"; zvuk[i] = "burglar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 753; i++; id[i] = 860; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "burn"; fonet[i] = "/bɜːn/"; cesky[i] = "hořet"; zvuk[i] = "burn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 754; i++; id[i] = 861; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "call"; fonet[i] = "/kɔːl/"; cesky[i] = "volat"; zvuk[i] = "call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 755; i++; id[i] = 862; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "car crash"; fonet[i] = "/ˈkɑː kræʃ/"; cesky[i] = "dopravní nehoda"; zvuk[i] = "car-crash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 756; i++; id[i] = 863; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "CPR"; fonet[i] = "/ˌsiː piːˈ ɑː/"; cesky[i] = "resuscitace"; zvuk[i] = "cpr";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 757; i++; id[i] = 864; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "drown"; fonet[i] = "/draʊn/"; cesky[i] = "topit se, utopit se"; zvuk[i] = "drown";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 758; i++; id[i] = 865; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "emergency"; fonet[i] = "/ɪˈmɜːdʒənsi/"; cesky[i] = "pohotovost"; zvuk[i] = "emergency";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 759; i++; id[i] = 866; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "fire department"; fonet[i] = "/ˈfaɪə dɪˌpɑːtmənt/"; cesky[i] = "hasiči"; zvuk[i] = "fire-department";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 760; i++; id[i] = 867; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "give birth"; fonet[i] = "/ɡɪv bɜːθ/"; cesky[i] = "rodit"; zvuk[i] = "give-birth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 761; i++; id[i] = 868; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "gun"; fonet[i] = "/ɡʌn/"; cesky[i] = "pistole"; zvuk[i] = "gun";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 762; i++; id[i] = 869; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "heart attack"; fonet[i] = "/ˈhɑːt əˌtæk/"; cesky[i] = "infarkt"; zvuk[i] = "heart-attack";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 763; i++; id[i] = 870; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "number"; fonet[i] = "/ˈnʌmbə/"; cesky[i] = "číslo"; zvuk[i] = "number";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 764; i++; id[i] = 871; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "on fire"; fonet[i] = "/ɒn faɪə/"; cesky[i] = "hořící, v plamenech"; zvuk[i] = "on-fire";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 765; i++; id[i] = 872; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "police"; fonet[i] = "/pəˈliːs/"; cesky[i] = "policie"; zvuk[i] = "police";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 766; i++; id[i] = 873; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "safe"; fonet[i] = "/seɪf/"; cesky[i] = "bezpečný"; zvuk[i] = "safe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 767; i++; id[i] = 874; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "smoke"; fonet[i] = "/sməʊk/"; cesky[i] = "kouř"; zvuk[i] = "smoke";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 768; i++; id[i] = 875; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "stab"; fonet[i] = "/stæb/"; cesky[i] = "bodnout"; zvuk[i] = "stab";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 769; i++; id[i] = 876; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "steal"; fonet[i] = "/stiːl/"; cesky[i] = "krást, ukrást"; zvuk[i] = "steel2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 770; i++; id[i] = 877; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "suspicious"; fonet[i] = "/səˈspɪʃəs/"; cesky[i] = "podezřelý"; zvuk[i] = "suspicious";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 771; i++; id[i] = 878; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "terrorist"; fonet[i] = "/ˈterərɪst/"; cesky[i] = "terorista"; zvuk[i] = "terrorist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 772; i++; id[i] = 879; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "thief"; fonet[i] = "/θiːf/"; cesky[i] = "zloděj"; zvuk[i] = "thief";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 773; i++; id[i] = 880; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "threaten"; fonet[i] = "/ˈθretən/"; cesky[i] = "hrozit, vyhrožovat"; zvuk[i] = "threaten2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 774; i++; id[i] = 881; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "to be injured"; fonet[i] = "/tə biː ˈɪn.dʒəd/"; cesky[i] = "být zraněný"; zvuk[i] = "to-be-injured";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 775; i++; id[i] = 882; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "unconscious"; fonet[i] = "/ʌnˈkɒnʃəs/"; cesky[i] = "v bezvědomí"; zvuk[i] = "unconscious";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 776; i++; id[i] = 883; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "useful"; fonet[i] = "/ˈjuːsfəl/"; cesky[i] = "užitečný"; zvuk[i] = "useful";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 777; i++; id[i] = 884; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "violent"; fonet[i] = "/ˈvaɪələnt/"; cesky[i] = "násilný"; zvuk[i] = "violent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 778; i++; id[i] = 885; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "weapon"; fonet[i] = "/ˈwepən/"; cesky[i] = "zbraň"; zvuk[i] = "weapon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 779; i++; id[i] = 886; xx = 1; idKurz[i] = 17; idLekce[i] = 16; ang[i] = "wound"; fonet[i] = "/wuːnd/"; cesky[i] = "zranění, rána"; zvuk[i] = "wound";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 780; i++; id[i] = 248; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "American"; fonet[i] = "/əˈmerɪkən/"; cesky[i] = "Američan, Američanka"; zvuk[i] = "american";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 781; i++; id[i] = 249; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "another"; fonet[i] = "/əˈnʌðər/"; cesky[i] = "další"; zvuk[i] = "another";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 782; i++; id[i] = 250; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Austria"; fonet[i] = "/ˈɒstriə/"; cesky[i] = "Rakousko"; zvuk[i] = "austria";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 783; i++; id[i] = 251; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Austrian"; fonet[i] = "/ˈɒstriːən/"; cesky[i] = "Rakušan, Rakušanka"; zvuk[i] = "austrian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 784; i++; id[i] = 252; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "because"; fonet[i] = "/bɪˈkɒz/"; cesky[i] = "protože"; zvuk[i] = "because";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 785; i++; id[i] = 253; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Britain"; fonet[i] = "/ˈbrɪtən/"; cesky[i] = "Británie"; zvuk[i] = "britain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 786; i++; id[i] = 254; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "British"; fonet[i] = "/ˈbrɪtɪʃ/"; cesky[i] = "Brit, Britka"; zvuk[i] = "british";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 787; i++; id[i] = 255; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "but"; fonet[i] = "/bʌt/"; cesky[i] = "ale"; zvuk[i] = "but";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 788; i++; id[i] = 256; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "China"; fonet[i] = "/ˈtʃaɪnə/"; cesky[i] = "Čína"; zvuk[i] = "china";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 789; i++; id[i] = 257; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Chinese"; fonet[i] = "/tʃaɪˈniːz/"; cesky[i] = "Číňan, Číňanka"; zvuk[i] = "chinese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 790; i++; id[i] = 258; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "country"; fonet[i] = "/ˈkʌntri/"; cesky[i] = "země"; zvuk[i] = "country";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 791; i++; id[i] = 259; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Croatia"; fonet[i] = "/krəʊˈeɪʃə/"; cesky[i] = "Chrovatsko"; zvuk[i] = "croatia";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 792; i++; id[i] = 260; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Croatian"; fonet[i] = "/krəʊˈeɪʃən/"; cesky[i] = "Chrovat, Chrovatka"; zvuk[i] = "croatian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 793; i++; id[i] = 261; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Czech"; fonet[i] = "/tʃek/"; cesky[i] = "Čech/ška"; zvuk[i] = "czech";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 794; i++; id[i] = 262; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "(the) Czech Republic"; fonet[i] = "/ˌtʃek rɪˈpʌblɪk/"; cesky[i] = "Česká republika"; zvuk[i] = "czech-republic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 795; i++; id[i] = 263; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "difficult"; fonet[i] = "/ˈdɪfɪkəlt/"; cesky[i] = "obtížný, složitý"; zvuk[i] = "difficult";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 796; i++; id[i] = 264; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "England"; fonet[i] = "/ˈɪŋɡlənd/"; cesky[i] = "Anglie"; zvuk[i] = "england";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 797; i++; id[i] = 265; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "Angličan, Angličanka"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 798; i++; id[i] = 266; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "favourite"; fonet[i] = "/ˈfeɪvərɪt/"; cesky[i] = "oblíbený"; zvuk[i] = "favourite";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 799; i++; id[i] = 267; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "food"; fonet[i] = "/fuːd/"; cesky[i] = "jídlo"; zvuk[i] = "food";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 800; i++; id[i] = 268; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "France"; fonet[i] = "/frɑːns/"; cesky[i] = "Francie"; zvuk[i] = "france";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 801; i++; id[i] = 269; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "French"; fonet[i] = "/frentʃ/"; cesky[i] = "Franzouz, francouzka"; zvuk[i] = "french";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 802; i++; id[i] = 270; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "friendly"; fonet[i] = "/ˈfrendli/"; cesky[i] = "přátelský"; zvuk[i] = "friendly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 803; i++; id[i] = 271; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "German"; fonet[i] = "/ˈdʒɜːmən/"; cesky[i] = "Němec, Němka"; zvuk[i] = "german";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 804; i++; id[i] = 272; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Germany"; fonet[i] = "/ˈdʒɜːməni/"; cesky[i] = "Německo"; zvuk[i] = "germany";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 805; i++; id[i] = 273; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Greece"; fonet[i] = "/ɡriːs/"; cesky[i] = "Řecko"; zvuk[i] = "greece";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 806; i++; id[i] = 274; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Greek"; fonet[i] = "/ɡriːk/"; cesky[i] = "Řek, Řekyně"; zvuk[i] = "greek";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 807; i++; id[i] = 275; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Hungarian"; fonet[i] = "/hʌŋˈɡeəriən/"; cesky[i] = "Maďar, Maďarka"; zvuk[i] = "hungarian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 808; i++; id[i] = 276; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Hungary"; fonet[i] = "/ˈhʌŋɡəri/"; cesky[i] = "Maďarsko"; zvuk[i] = "hungary";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 809; i++; id[i] = 277; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Italian"; fonet[i] = "/ɪˈtæljən/"; cesky[i] = "Ital, Italka"; zvuk[i] = "italian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 810; i++; id[i] = 278; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Italy"; fonet[i] = "/ˈɪtəli/"; cesky[i] = "Itálie"; zvuk[i] = "italy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 811; i++; id[i] = 279; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Japan"; fonet[i] = "/dʒəˈpæn/"; cesky[i] = "Japonsko"; zvuk[i] = "japan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 812; i++; id[i] = 280; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Japanese"; fonet[i] = "/ˌdʒæpənˈiːz/"; cesky[i] = "Japonec, Japonka"; zvuk[i] = "japanese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 813; i++; id[i] = 281; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "kingdom"; fonet[i] = "/ˈkɪŋdəm/"; cesky[i] = "království"; zvuk[i] = "kingdom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 814; i++; id[i] = 282; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "language"; fonet[i] = "/ˈlæŋɡwɪdʒ/"; cesky[i] = "jazyk"; zvuk[i] = "language";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 815; i++; id[i] = 283; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "learn"; fonet[i] = "/ˈlɜːn/"; cesky[i] = "učit se"; zvuk[i] = "learn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 816; i++; id[i] = 284; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "little"; fonet[i] = "/ˈlɪtəl/"; cesky[i] = "malý"; zvuk[i] = "little";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 817; i++; id[i] = 285; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Mexican"; fonet[i] = "/ˈmeksɪkən/"; cesky[i] = "Mexičan, Mexičanka"; zvuk[i] = "mexican";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 818; i++; id[i] = 286; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Mexico"; fonet[i] = "/ˈmeksɪkəʊ/"; cesky[i] = "Mexiko"; zvuk[i] = "mexico";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 819; i++; id[i] = 287; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Poland"; fonet[i] = "/ˈpəʊlənd/"; cesky[i] = "Polsko"; zvuk[i] = "poland";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 820; i++; id[i] = 288; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Polish"; fonet[i] = "/ˈpɒlɪʃ/"; cesky[i] = "Polák, Polka"; zvuk[i] = "polish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 821; i++; id[i] = 289; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Portugal"; fonet[i] = "/ˈpɔːtʃəɡəl/"; cesky[i] = "Portugalsko"; zvuk[i] = "portugal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 822; i++; id[i] = 290; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Portuguese"; fonet[i] = "/ˌpɔːtʃəˈɡiːz/"; cesky[i] = "Portugalec, Portugalka"; zvuk[i] = "portuguese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 823; i++; id[i] = 291; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "republic"; fonet[i] = "/rɪˈpʌblɪk/"; cesky[i] = "republika"; zvuk[i] = "republic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 824; i++; id[i] = 292; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Russia"; fonet[i] = "/ˈrʌʃə/"; cesky[i] = "Rusko"; zvuk[i] = "russia";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 825; i++; id[i] = 293; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Russian"; fonet[i] = "/ˈrʌʃən/"; cesky[i] = "Rus, Ruska"; zvuk[i] = "russian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 826; i++; id[i] = 294; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Scotland"; fonet[i] = "/ˈskɒtlənd/"; cesky[i] = "Skotsko"; zvuk[i] = "scotland";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 827; i++; id[i] = 295; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Scottish"; fonet[i] = "/ˈskɒtɪʃ/"; cesky[i] = "Skot, Skotka"; zvuk[i] = "scottish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 828; i++; id[i] = 296; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Slovak"; fonet[i] = "/ˈsləʊvæk/"; cesky[i] = "Slovák, Slovenka"; zvuk[i] = "slovak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 829; i++; id[i] = 297; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Slovakia"; fonet[i] = "/sləˈvækiə/"; cesky[i] = "Slovensko"; zvuk[i] = "slovakia";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 830; i++; id[i] = 298; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Spain"; fonet[i] = "/speɪn/"; cesky[i] = "Španělsko"; zvuk[i] = "spain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 831; i++; id[i] = 299; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Spanish"; fonet[i] = "/ˈspænɪʃ/"; cesky[i] = "Španěl, Španělka"; zvuk[i] = "spanish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 832; i++; id[i] = 300; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "speak"; fonet[i] = "/spiːk/"; cesky[i] = "mluvit"; zvuk[i] = "speak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 833; i++; id[i] = 301; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "state"; fonet[i] = "/steɪt/"; cesky[i] = "stát"; zvuk[i] = "state";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 834; i++; id[i] = 302; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Sweden"; fonet[i] = "/ˈswiːdən/"; cesky[i] = "Švédsko"; zvuk[i] = "sweden";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 835; i++; id[i] = 303; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Swedish"; fonet[i] = "/ˈswiːdɪʃ/"; cesky[i] = "Švéd, Švédka"; zvuk[i] = "swedish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 836; i++; id[i] = 304; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Thai"; fonet[i] = "/taɪ/"; cesky[i] = "Thajec, Thajka"; zvuk[i] = "thai";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 837; i++; id[i] = 305; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "Thailand"; fonet[i] = "/ˈtaɪlænd/"; cesky[i] = "Thajsko"; zvuk[i] = "thailand";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 838; i++; id[i] = 306; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "think"; fonet[i] = "/θɪŋk/"; cesky[i] = "myslet si"; zvuk[i] = "think";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 839; i++; id[i] = 307; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "(the) UK"; fonet[i] = "/ˌjuːˈkeɪ/"; cesky[i] = "Spojené království (zkratka)"; zvuk[i] = "uk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 840; i++; id[i] = 308; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "(the) United Kingdom"; fonet[i] = "/jʊˌnaɪtɪd ˈkɪŋdəm/"; cesky[i] = "Spojené království"; zvuk[i] = "united-kingdom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 841; i++; id[i] = 309; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "(the) United States of America"; fonet[i] = "/ˌjʊnaɪtɪd ˌsteɪts əv əˈmerɪkə/"; cesky[i] = "Spojené státy americké"; zvuk[i] = "united-states-of-america";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 842; i++; id[i] = 310; xx = 1; idKurz[i] = 17; idLekce[i] = 17; ang[i] = "(the) USA"; fonet[i] = "/ˌjuːesˈeɪ/"; cesky[i] = "Spojené státy americké (zkratka)"; zvuk[i] = "usa";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 843; i++; id[i] = 186; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "across"; fonet[i] = "/əˈkrɒs/"; cesky[i] = "přes"; zvuk[i] = "across";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 844; i++; id[i] = 187; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "around"; fonet[i] = "/əˈraʊnd/"; cesky[i] = "okolo"; zvuk[i] = "around";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 845; i++; id[i] = 188; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "behind"; fonet[i] = "/bɪˈhaɪnd/"; cesky[i] = "za"; zvuk[i] = "behind";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 846; i++; id[i] = 189; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "between"; fonet[i] = "/bɪˈtwiːn/"; cesky[i] = "mezi"; zvuk[i] = "between";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 847; i++; id[i] = 190; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "bridge"; fonet[i] = "/brɪdʒ/"; cesky[i] = "most"; zvuk[i] = "bridge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 848; i++; id[i] = 191; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "cross"; fonet[i] = "/krɒs/"; cesky[i] = "přejít"; zvuk[i] = "cross";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 849; i++; id[i] = 192; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "end"; fonet[i] = "/end/"; cesky[i] = "konec"; zvuk[i] = "end";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 850; i++; id[i] = 193; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "far"; fonet[i] = "/fɑːr/"; cesky[i] = "daleko"; zvuk[i] = "far";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 851; i++; id[i] = 194; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "first"; fonet[i] = "/ˈfɜːst/"; cesky[i] = "první"; zvuk[i] = "first";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 852; i++; id[i] = 195; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "get"; fonet[i] = "/ɡet/"; cesky[i] = "dostat (se)"; zvuk[i] = "get";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 853; i++; id[i] = 196; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "in front of"; fonet[i] = "/ɪn frʌnt ɒv/"; cesky[i] = "před"; zvuk[i] = "in-front-of";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 854; i++; id[i] = 197; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "left"; fonet[i] = "/left/"; cesky[i] = "levá, vlevo"; zvuk[i] = "left";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 855; i++; id[i] = 198; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "memorial"; fonet[i] = "/məˈmɔːriəl/"; cesky[i] = "památník"; zvuk[i] = "memorial";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 856; i++; id[i] = 199; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "near"; fonet[i] = "/nɪər/"; cesky[i] = "blízko"; zvuk[i] = "near";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 857; i++; id[i] = 200; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "next to"; fonet[i] = "/nekst tuː/"; cesky[i] = "vedle"; zvuk[i] = "next-to";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 858; i++; id[i] = 201; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "opposite"; fonet[i] = "/ˈɒpəzɪt/"; cesky[i] = "naproti"; zvuk[i] = "opposite";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 859; i++; id[i] = 202; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "palace"; fonet[i] = "/ˈpælɪs/"; cesky[i] = "palác"; zvuk[i] = "palace";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 860; i++; id[i] = 203; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "past"; fonet[i] = "/pɑːst/"; cesky[i] = "podél"; zvuk[i] = "past";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 861; i++; id[i] = 204; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "path"; fonet[i] = "/pɑːθ/"; cesky[i] = "cesta"; zvuk[i] = "path";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 862; i++; id[i] = 205; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "place"; fonet[i] = "/pleɪs/"; cesky[i] = "místo"; zvuk[i] = "place";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 863; i++; id[i] = 206; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "right"; fonet[i] = "/raɪt/"; cesky[i] = "vpravo, správně"; zvuk[i] = "right";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 864; i++; id[i] = 207; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "river"; fonet[i] = "/ˈrɪvər/"; cesky[i] = "řeka"; zvuk[i] = "river";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 865; i++; id[i] = 208; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "road"; fonet[i] = "/rəʊd/"; cesky[i] = "silnice"; zvuk[i] = "road";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 866; i++; id[i] = 209; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "second"; fonet[i] = "/ˈsekənd/"; cesky[i] = "druhý"; zvuk[i] = "second";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 867; i++; id[i] = 210; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "stop"; fonet[i] = "/stɒp/"; cesky[i] = "zastavit"; zvuk[i] = "stop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 868; i++; id[i] = 211; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "straight on"; fonet[i] = "/streɪt ɒn/"; cesky[i] = "rovně"; zvuk[i] = "straight-on";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 869; i++; id[i] = 212; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "take"; fonet[i] = "/teɪk/"; cesky[i] = "vzít"; zvuk[i] = "take";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 870; i++; id[i] = 213; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "third"; fonet[i] = "/θɜːd/"; cesky[i] = "třetí"; zvuk[i] = "third";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 871; i++; id[i] = 214; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "trip"; fonet[i] = "/trɪp/"; cesky[i] = "výlet"; zvuk[i] = "trip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 872; i++; id[i] = 215; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "turn"; fonet[i] = "/tɜːn/"; cesky[i] = "zatočit"; zvuk[i] = "turn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 873; i++; id[i] = 216; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "until"; fonet[i] = "/ənˈtɪl/"; cesky[i] = "do (kdy)"; zvuk[i] = "until";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 874; i++; id[i] = 217; xx = 1; idKurz[i] = 17; idLekce[i] = 18; ang[i] = "walk"; fonet[i] = "/wɔːk/"; cesky[i] = "chodit, jít"; zvuk[i] = "walk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 875; i++; id[i] = 887; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "airline"; fonet[i] = "/ˈeəlaɪn/"; cesky[i] = "aerolinie, letecká společnost"; zvuk[i] = "airline";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 876; i++; id[i] = 888; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "airport"; fonet[i] = "/ˈeəpɔːt/"; cesky[i] = "letiště"; zvuk[i] = "airport";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 877; i++; id[i] = 889; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "aeroplane"; fonet[i] = "/ˈeərəpleɪn/"; cesky[i] = "letadlo (další verze)"; zvuk[i] = "aeroplane";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 878; i++; id[i] = 890; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "arrival"; fonet[i] = "/əˈraɪvəl/"; cesky[i] = "přílet"; zvuk[i] = "arrival";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 879; i++; id[i] = 891; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "baggage claim"; fonet[i] = "/ˈbæɡɪdʒ kleɪm/"; cesky[i] = "výdej zavazadel"; zvuk[i] = "baggage-claim";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 880; i++; id[i] = 892; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "board"; fonet[i] = "/bɔːd/"; cesky[i] = "nastoupit, nástup"; zvuk[i] = "board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 881; i++; id[i] = 893; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "boarding pass"; fonet[i] = "/ˈbɔːdɪŋ ˌpɑːs/"; cesky[i] = "palubní jízdenka"; zvuk[i] = "boarding-pass";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 882; i++; id[i] = 894; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "business class"; fonet[i] = "/ˈbɪznɪs ˌklɑːs/"; cesky[i] = "obchodní třída"; zvuk[i] = "business-class";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 883; i++; id[i] = 895; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "cabin crew"; fonet[i] = "/ˈkæbɪn ˌkruː/"; cesky[i] = "posádka"; zvuk[i] = "cabin-crew";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 884; i++; id[i] = 896; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "call"; fonet[i] = "/kɔːl/"; cesky[i] = "volat"; zvuk[i] = "call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 885; i++; id[i] = 897; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "carry-on bag"; fonet[i] = "/ˈkæri-ɒn bæg/"; cesky[i] = "příruční zavazadlo"; zvuk[i] = "carry-on-bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 886; i++; id[i] = 898; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "cockpit"; fonet[i] = "/ˈkɒkpɪt/"; cesky[i] = "pilotní kabina"; zvuk[i] = "cockpit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 887; i++; id[i] = 899; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "customs"; fonet[i] = "/ˈkʌstəmz/"; cesky[i] = "celnice"; zvuk[i] = "customs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 888; i++; id[i] = 900; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "delay"; fonet[i] = "/dɪˈleɪ/"; cesky[i] = "zpoždění"; zvuk[i] = "delay";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 889; i++; id[i] = 901; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "departure"; fonet[i] = "/dɪˈpɑːtʃə/"; cesky[i] = "odlet"; zvuk[i] = "departure";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 890; i++; id[i] = 902; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "departure lounge"; fonet[i] = "/dɪˈpɑːtʃə ˌlaʊndʒ/"; cesky[i] = "odletová hala"; zvuk[i] = "departure-lounge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 891; i++; id[i] = 903; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "duty-free shop"; fonet[i] = "/ˈdjuːtɪ ˈfriː ʃɒp/"; cesky[i] = "bezcelní obchod"; zvuk[i] = "duty-free-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 892; i++; id[i] = 904; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "economy class"; fonet[i] = "/ɪˈkɒnəmi ˌklɑːs/"; cesky[i] = "turistická třída"; zvuk[i] = "economy-class";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 893; i++; id[i] = 905; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "emergency exit"; fonet[i] = "/ɪˈmɜːʤənsi ˈeksɪt/"; cesky[i] = "únikový východ"; zvuk[i] = "emergency-exit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 894; i++; id[i] = 906; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "flight"; fonet[i] = "/flaɪt/"; cesky[i] = "let"; zvuk[i] = "flight";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 895; i++; id[i] = 907; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "fly"; fonet[i] = "/flaɪ/"; cesky[i] = "letět"; zvuk[i] = "fly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 896; i++; id[i] = 908; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "gate"; fonet[i] = "/ɡeɪt/"; cesky[i] = "příchod k letadlům"; zvuk[i] = "gate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 897; i++; id[i] = 909; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "check-in desk"; fonet[i] = "/ˈtʃek ɪn desk/"; cesky[i] = "odbavovací přepážka"; zvuk[i] = "check-in-desk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 898; i++; id[i] = 910; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "jet lag"; fonet[i] = "/ˈdʒet ˌlæɡ/"; cesky[i] = "pásmová nemoc z časového posunu"; zvuk[i] = "jet-lag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 899; i++; id[i] = 911; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "land"; fonet[i] = "/lænd/"; cesky[i] = "přistát"; zvuk[i] = "land";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 900; i++; id[i] = 912; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "life jacket"; fonet[i] = "/ˈlaɪf ˌdʒækɪt/"; cesky[i] = "záchranná vesta"; zvuk[i] = "life-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 901; i++; id[i] = 913; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "luggage"; fonet[i] = "/ˈlʌɡɪdʒ/"; cesky[i] = "zavazadlo"; zvuk[i] = "luggage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 902; i++; id[i] = 914; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "order"; fonet[i] = "/ˈɔː.də/"; cesky[i] = "objednat"; zvuk[i] = "order";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 903; i++; id[i] = 915; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "overhead locker"; fonet[i] = "/ˈəʊvəhed ˈlɒkə/"; cesky[i] = "horní skříňka"; zvuk[i] = "overhead-locker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 904; i++; id[i] = 916; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "oxygen mask"; fonet[i] = "/ˈɒksɪdʒən ˌmɑːsk/"; cesky[i] = "kyslíková maska"; zvuk[i] = "oxygen-mask";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 905; i++; id[i] = 917; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "passport"; fonet[i] = "/ˈpɑːspɔːt/"; cesky[i] = "pas"; zvuk[i] = "passport";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 906; i++; id[i] = 918; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "passport control"; fonet[i] = "/ˈpɑːspɔːt kənˈtrəʊl/"; cesky[i] = "pasová kontrola"; zvuk[i] = "passport-control";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 907; i++; id[i] = 919; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "pilot"; fonet[i] = "/ˈpaɪlət/"; cesky[i] = "pilot"; zvuk[i] = "pilot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 908; i++; id[i] = 920; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "plane"; fonet[i] = "/pleɪn/"; cesky[i] = "letadlo (kratší verze)"; zvuk[i] = "plane";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 909; i++; id[i] = 921; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "seat"; fonet[i] = "/siːt/"; cesky[i] = "sedadlo"; zvuk[i] = "seat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 910; i++; id[i] = 922; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "seatbelt"; fonet[i] = "/ˈsiːt ˌbelt/"; cesky[i] = "bezpečnostní pás"; zvuk[i] = "seatbelt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 911; i++; id[i] = 923; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "security"; fonet[i] = "/sɪˈkjʊərəti/"; cesky[i] = "bezpečnostní rám"; zvuk[i] = "security";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 912; i++; id[i] = 924; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "steward"; fonet[i] = "/ˈstjuːəd/"; cesky[i] = "stevard"; zvuk[i] = "steward";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 913; i++; id[i] = 925; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "stewardess"; fonet[i] = "/ˈstjuːədes/"; cesky[i] = "letuška"; zvuk[i] = "stewardess";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 914; i++; id[i] = 926; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "take"; fonet[i] = "/teɪk/"; cesky[i] = "vzít"; zvuk[i] = "take";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 915; i++; id[i] = 927; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "take off"; fonet[i] = "/teɪk ɒf/"; cesky[i] = "vzlet"; zvuk[i] = "take-off";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 916; i++; id[i] = 928; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "taxi"; fonet[i] = "/ˈtæksi/"; cesky[i] = "taxík"; zvuk[i] = "taxi2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 917; i++; id[i] = 929; xx = 1; idKurz[i] = 17; idLekce[i] = 19; ang[i] = "turbulence"; fonet[i] = "/ˈtɜːbjələns/"; cesky[i] = "turbulence"; zvuk[i] = "turbulance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 918; i++; id[i] = 930; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "air conditioner"; fonet[i] = "/ˈeə kənˌdɪʃənər/"; cesky[i] = "klimatizace"; zvuk[i] = "air-conditioner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 919; i++; id[i] = 931; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "all-inclusive"; fonet[i] = "/ˌɔːl ɪnˈkluːsɪv/"; cesky[i] = "all-inclusive"; zvuk[i] = "all-inclusive";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 920; i++; id[i] = 932; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "balcony"; fonet[i] = "/ˈbælkəni/"; cesky[i] = "balkón"; zvuk[i] = "balcony";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 921; i++; id[i] = 933; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "bar"; fonet[i] = "/bɑːr/"; cesky[i] = "bar"; zvuk[i] = "bar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 922; i++; id[i] = 934; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "beach"; fonet[i] = "/biːtʃ/"; cesky[i] = "pláž"; zvuk[i] = "beach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 923; i++; id[i] = 935; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "bed and breakfast"; fonet[i] = "/ˌbed ən ˈbrekfəst/"; cesky[i] = "nocleh se snídaní"; zvuk[i] = "bed-and-breakfast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 924; i++; id[i] = 936; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "bed linen"; fonet[i] = "/ˈbed ˌlɪnɪn/"; cesky[i] = "povlečení"; zvuk[i] = "bed-linen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 925; i++; id[i] = 937; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "board"; fonet[i] = "/bɔːd/"; cesky[i] = "stravování"; zvuk[i] = "board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 926; i++; id[i] = 938; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "book"; fonet[i] = "/bʊk/"; cesky[i] = "rezervovat"; zvuk[i] = "book";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 927; i++; id[i] = 939; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "by e-mail"; fonet[i] = "/baɪ iːmeɪl/"; cesky[i] = "e-mailem"; zvuk[i] = "by-e-mail";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 928; i++; id[i] = 940; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "by phone"; fonet[i] = "/baɪ fəʊn/"; cesky[i] = "telefonem"; zvuk[i] = "by-phone";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 929; i++; id[i] = 941; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "credit card"; fonet[i] = "/ˈkredɪt ˌkɑːd/"; cesky[i] = "creditní karta"; zvuk[i] = "credit-card";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 930; i++; id[i] = 942; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "deposit"; fonet[i] = "/dɪˈpɒzɪt/"; cesky[i] = "záloha"; zvuk[i] = "deposit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 931; i++; id[i] = 943; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "double bed"; fonet[i] = "/ˌdʌbəl ˈbed/"; cesky[i] = "dvojlůžko"; zvuk[i] = "double-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 932; i++; id[i] = 944; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "expiration date"; fonet[i] = "/ˌekspəˈreɪʃən ˌdeɪt/"; cesky[i] = "den vypršení platnosti"; zvuk[i] = "expiration-date";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 933; i++; id[i] = 945; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "extra bed"; fonet[i] = "/ˈekstrə bed/"; cesky[i] = "přistýlka"; zvuk[i] = "extra-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 934; i++; id[i] = 946; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "find"; fonet[i] = "/faɪnd/"; cesky[i] = "najít"; zvuk[i] = "find";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 935; i++; id[i] = 947; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "full board"; fonet[i] = "/ˌfʊl ˈbɔːd/"; cesky[i] = "plná penze"; zvuk[i] = "full-board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 936; i++; id[i] = 948; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "hair dryer"; fonet[i] = "/ˈheər ˌdrɑɪər/"; cesky[i] = "fén"; zvuk[i] = "hairdryer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 937; i++; id[i] = 949; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "half board"; fonet[i] = "/ˌha:f ˈbɔːd/"; cesky[i] = "polopenze"; zvuk[i] = "half-board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 938; i++; id[i] = 950; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "heating"; fonet[i] = "/ˈhiːtɪŋ/"; cesky[i] = "topení"; zvuk[i] = "heating";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 939; i++; id[i] = 951; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "hostel"; fonet[i] = "/ˈhɒstəl/"; cesky[i] = "noclehárna, ubytvona"; zvuk[i] = "hostel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 940; i++; id[i] = 952; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "hotel"; fonet[i] = "/həʊˈtel/"; cesky[i] = "hotel"; zvuk[i] = "hotel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 941; i++; id[i] = 953; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "check in"; fonet[i] = "/ʧek ɪn/"; cesky[i] = "přihlášení (na hotel)"; zvuk[i] = "check-in";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 942; i++; id[i] = 954; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "check out"; fonet[i] = "/ʧek aʊt/"; cesky[i] = "odhlášení (z hotelu)"; zvuk[i] = "check-out";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 943; i++; id[i] = 955; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "key"; fonet[i] = "/kiː/"; cesky[i] = "klíč"; zvuk[i] = "key";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 944; i++; id[i] = 956; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "maid"; fonet[i] = "/meɪd/"; cesky[i] = "pokojská"; zvuk[i] = "maid";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 945; i++; id[i] = 957; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "motel"; fonet[i] = "/məʊˈtel/"; cesky[i] = "motel"; zvuk[i] = "motel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 946; i++; id[i] = 958; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "open"; fonet[i] = "/ˈəʊpən/"; cesky[i] = "otevřený"; zvuk[i] = "open";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 947; i++; id[i] = 959; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "overlook"; fonet[i] = "/ˌəʊvəˈlʊk/"; cesky[i] = "mít vyhlídku na"; zvuk[i] = "overlook";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 948; i++; id[i] = 960; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "reception"; fonet[i] = "/rɪˈsepʃən/"; cesky[i] = "recepce"; zvuk[i] = "reception";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 949; i++; id[i] = 961; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "receptionist"; fonet[i] = "/rɪˈsepʃənɪst/"; cesky[i] = "recepční"; zvuk[i] = "receptionist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 950; i++; id[i] = 962; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "room service"; fonet[i] = "/ˈruːm ˌsɜːvɪs/"; cesky[i] = "pokojová služba"; zvuk[i] = "room-service";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 951; i++; id[i] = 963; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "sea"; fonet[i] = "/siː/"; cesky[i] = "moře"; zvuk[i] = "sea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 952; i++; id[i] = 964; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "single bed"; fonet[i] = "/ˌsɪŋɡəl ˈbed/"; cesky[i] = "jednolůžko"; zvuk[i] = "single-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 953; i++; id[i] = 965; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "smoke-free"; fonet[i] = "/ˌsməʊk ˈfriː/"; cesky[i] = "nekuřácký"; zvuk[i] = "smoke-free";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 954; i++; id[i] = 966; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "staff"; fonet[i] = "/stɑːf/"; cesky[i] = "personál"; zvuk[i] = "staff";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 955; i++; id[i] = 967; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "swimming pool"; fonet[i] = "/ˈswɪmɪŋ ˌpuːl/"; cesky[i] = "bazén"; zvuk[i] = "swimming-pool";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 956; i++; id[i] = 968; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "telephone"; fonet[i] = "/ˈtelɪfəʊn/"; cesky[i] = "telefon"; zvuk[i] = "telephone";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 957; i++; id[i] = 969; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "towel"; fonet[i] = "/taʊəl/"; cesky[i] = "ručník"; zvuk[i] = "towel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 958; i++; id[i] = 970; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "twin bed"; fonet[i] = "/ˌtwɪn ˈbed/"; cesky[i] = "dvě samostatná lůžka"; zvuk[i] = "twin-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 959; i++; id[i] = 971; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "vacancy"; fonet[i] = "/ˈveɪkənsi/"; cesky[i] = "volné místo"; zvuk[i] = "vacancy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 960; i++; id[i] = 972; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "view"; fonet[i] = "/vjuː/"; cesky[i] = "výhled"; zvuk[i] = "view";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 961; i++; id[i] = 973; xx = 1; idKurz[i] = 17; idLekce[i] = 20; ang[i] = "wake-up call"; fonet[i] = "/ˈweɪk ʌp ˌkɔːl/"; cesky[i] = "buzení telefonem"; zvuk[i] = "wake-up-call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 962; i++; id[i] = 974; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "bikini"; fonet[i] = "/bɪˈkiːni/"; cesky[i] = "bikiny"; zvuk[i] = "bikini";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 963; i++; id[i] = 975; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "cap"; fonet[i] = "/kæp/"; cesky[i] = "kšiltovku"; zvuk[i] = "cap";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 964; i++; id[i] = 976; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "dress"; fonet[i] = "/dres/"; cesky[i] = "šaty"; zvuk[i] = "dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 965; i++; id[i] = 977; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "flip-flops"; fonet[i] = "/ˈflɪpflɒp/"; cesky[i] = "žabky"; zvuk[i] = "flip-flops";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 966; i++; id[i] = 978; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "hat"; fonet[i] = "/hæt/"; cesky[i] = "klobouk"; zvuk[i] = "hat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 967; i++; id[i] = 979; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "sandals"; fonet[i] = "/ˈsændəl/"; cesky[i] = "sandále"; zvuk[i] = "sandals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 968; i++; id[i] = 980; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "shoes"; fonet[i] = "/ʃuːs/"; cesky[i] = "boty"; zvuk[i] = "shoes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 969; i++; id[i] = 981; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "shorts"; fonet[i] = "/ʃɔːt/"; cesky[i] = "kraťasy"; zvuk[i] = "shorts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 970; i++; id[i] = 982; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "skirt"; fonet[i] = "/skɜːt/"; cesky[i] = "sukně"; zvuk[i] = "skirt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 971; i++; id[i] = 983; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "sunglasses"; fonet[i] = "/ˈsʌŋɡlɑːsɪz/"; cesky[i] = "sluneční brýle"; zvuk[i] = "sunglasses";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 972; i++; id[i] = 984; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "swimming trunks"; fonet[i] = "/ˈswɪmɪŋ ˌtrʌŋks/"; cesky[i] = "koupací šortky"; zvuk[i] = "swimming-trunks";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 973; i++; id[i] = 985; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "swimsuit"; fonet[i] = "/ˈswɪmsuːt/"; cesky[i] = "plavky"; zvuk[i] = "swimsuit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 974; i++; id[i] = 986; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "tank top"; fonet[i] = "/ˈtæŋk ˌtɒp/"; cesky[i] = "tílko"; zvuk[i] = "tank-top";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 975; i++; id[i] = 987; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "t-shirt"; fonet[i] = "/ˈtiːʃɜːt/"; cesky[i] = "tričko"; zvuk[i] = "t-shirt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 976; i++; id[i] = 988; xx = 1; idKurz[i] = 17; idLekce[i] = 21; ang[i] = "wear"; fonet[i] = "/weə/"; cesky[i] = "nosit"; zvuk[i] = "wear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 977; i++; id[i] = 989; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "boots"; fonet[i] = "/buːts/"; cesky[i] = "boty"; zvuk[i] = "boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 978; i++; id[i] = 990; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "coat"; fonet[i] = "/kəʊt/"; cesky[i] = "kabát"; zvuk[i] = "coat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 979; i++; id[i] = 991; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "gloves"; fonet[i] = "/ɡlʌvz/"; cesky[i] = "rukavice"; zvuk[i] = "gloves";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 980; i++; id[i] = 992; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "high boots"; fonet[i] = "/haɪ buːts/"; cesky[i] = "kozačky"; zvuk[i] = "high-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 981; i++; id[i] = 993; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "hiking boots"; fonet[i] = "/ˈhaɪkɪŋ buːts/"; cesky[i] = "pohorky"; zvuk[i] = "hiking-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 982; i++; id[i] = 994; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "jumper"; fonet[i] = "/ˈdʒʌmpə/"; cesky[i] = "mikina"; zvuk[i] = "jumper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 983; i++; id[i] = 995; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "long johns"; fonet[i] = "/ˈlɒŋ ˌdʒɒnz/"; cesky[i] = "podvlíkačky"; zvuk[i] = "long-johns";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 984; i++; id[i] = 996; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "puffer jacket"; fonet[i] = "/ˈpʌfə ˈʤækɪt/"; cesky[i] = "péřová bunda"; zvuk[i] = "puffer-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 985; i++; id[i] = 997; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "scarf"; fonet[i] = "/skɑːf/"; cesky[i] = "šála"; zvuk[i] = "scarf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 986; i++; id[i] = 998; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "snow boots"; fonet[i] = "/snəʊ buːts/"; cesky[i] = "sněhule"; zvuk[i] = "snow-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 987; i++; id[i] = 999; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "socks"; fonet[i] = "/sɒks/"; cesky[i] = "ponožky"; zvuk[i] = "socks";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 988; i++; id[i] = 1000; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "thermal underwear"; fonet[i] = "/ˌθɜːməl ˈʌndəweə/"; cesky[i] = "termo prádlo"; zvuk[i] = "thermal-underwear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 989; i++; id[i] = 1001; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "tights"; fonet[i] = "/taɪts/"; cesky[i] = "punčocháče"; zvuk[i] = "tights";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 990; i++; id[i] = 1002; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "trousers"; fonet[i] = "/ˈtraʊzəz/"; cesky[i] = "kalhoty"; zvuk[i] = "trousers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 991; i++; id[i] = 1003; xx = 1; idKurz[i] = 17; idLekce[i] = 22; ang[i] = "woolly hat"; fonet[i] = "/ˈwʊli hæt/"; cesky[i] = "vlněná čepice"; zvuk[i] = "woolly-hat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 992; i++; id[i] = 1004; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "boxers"; fonet[i] = "/ˈbɒksəz/"; cesky[i] = "boxerky"; zvuk[i] = "boxers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 993; i++; id[i] = 1005; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "bra"; fonet[i] = "/brɑː/"; cesky[i] = "podprsenka"; zvuk[i] = "bra";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 994; i++; id[i] = 1006; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "cardigan"; fonet[i] = "/ˈkɑːdɪɡən/"; cesky[i] = "vestička, světřík"; zvuk[i] = "cardigan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 995; i++; id[i] = 1007; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "casual clothes"; fonet[i] = "/ˈkæʒuəl kləʊðz/"; cesky[i] = "volnočasové oblečení"; zvuk[i] = "casual-clothes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 996; i++; id[i] = 1008; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "denim jacket"; fonet[i] = "/ˈden.ɪm ˈdʒækɪt/"; cesky[i] = "džínová bunda"; zvuk[i] = "denim-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 997; i++; id[i] = 1009; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "dressing gown"; fonet[i] = "/ˈdresɪŋ ˌɡaʊn/"; cesky[i] = "župan"; zvuk[i] = "dressing-gown";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 998; i++; id[i] = 1010; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "jacket"; fonet[i] = "/ˈdʒækɪt/"; cesky[i] = "bunda"; zvuk[i] = "jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 999; i++; id[i] = 1011; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "jeans"; fonet[i] = "/dʒiːnz/"; cesky[i] = "džíny"; zvuk[i] = "jeans";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1000; i++; id[i] = 1012; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "knickers"; fonet[i] = "/ˈnɪkəz/"; cesky[i] = "kalhotky"; zvuk[i] = "knickers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1001; i++; id[i] = 1013; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "leather jacket"; fonet[i] = "/ˈleðə ˈdʒækɪt/"; cesky[i] = "kožená bunda"; zvuk[i] = "leather-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1002; i++; id[i] = 1014; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "leggings"; fonet[i] = "/ˈleɡɪŋz/"; cesky[i] = "legíny"; zvuk[i] = "leggings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1003; i++; id[i] = 1015; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "nightie"; fonet[i] = "/ˈnaɪti/"; cesky[i] = "dámská košile"; zvuk[i] = "nightie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1004; i++; id[i] = 1016; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "panties"; fonet[i] = "/ˈpæntiz/"; cesky[i] = "kalhotky"; zvuk[i] = "panties";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1005; i++; id[i] = 1017; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "pants"; fonet[i] = "/pænts/"; cesky[i] = "slipy"; zvuk[i] = "pants";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1006; i++; id[i] = 1018; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "pyjamas"; fonet[i] = "/pɪˈdʒɑːməz/"; cesky[i] = "požamo"; zvuk[i] = "pyjamas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1007; i++; id[i] = 1019; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "slippers"; fonet[i] = "/ˈslɪpəz/"; cesky[i] = "bačkory"; zvuk[i] = "slippers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1008; i++; id[i] = 1020; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "sweater"; fonet[i] = "/ˈswetə/"; cesky[i] = "svetr"; zvuk[i] = "sweater";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1009; i++; id[i] = 1021; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "sweatpants"; fonet[i] = "/ˈswetpænts/"; cesky[i] = "tepláky"; zvuk[i] = "sweatpants";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1010; i++; id[i] = 1022; xx = 1; idKurz[i] = 17; idLekce[i] = 23; ang[i] = "underwear"; fonet[i] = "/ˈʌndəweə/"; cesky[i] = "spodní prádlo"; zvuk[i] = "underwear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1011; i++; id[i] = 1023; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "belt"; fonet[i] = "/belt/"; cesky[i] = "pásek"; zvuk[i] = "belt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1012; i++; id[i] = 1024; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "black tie"; fonet[i] = "/ˌblæk ˈtaɪ/"; cesky[i] = "společenské oblečení"; zvuk[i] = "black-tie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1013; i++; id[i] = 1025; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "bow-tie"; fonet[i] = "/ˌbəʊ ˈtaɪ/"; cesky[i] = "motýlek"; zvuk[i] = "bow-tie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1014; i++; id[i] = 1026; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "bride"; fonet[i] = "/braɪd/"; cesky[i] = "nevěsta"; zvuk[i] = "bride";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1015; i++; id[i] = 1027; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "dress code"; fonet[i] = "/ˈdres ˌkəʊd/"; cesky[i] = "předepsané oblečení"; zvuk[i] = "dress-code";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1016; i++; id[i] = 1028; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "formal clothes"; fonet[i] = "/ˈfɔːməl kləʊðz/"; cesky[i] = "společenské oblečení"; zvuk[i] = "formal-clothes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1017; i++; id[i] = 1029; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "handkerchief"; fonet[i] = "/ˈhæŋkətʃiːf/"; cesky[i] = "kapeník"; zvuk[i] = "handkerchief";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1018; i++; id[i] = 1030; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "long dress"; fonet[i] = "/lɒŋ dres/"; cesky[i] = "dlouhé šaty"; zvuk[i] = "long-dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1019; i++; id[i] = 1031; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "shame"; fonet[i] = "/ʃeɪm/"; cesky[i] = "ostuda, škoda"; zvuk[i] = "shame";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1020; i++; id[i] = 1032; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "shirt"; fonet[i] = "/ʃɜːt/"; cesky[i] = "košile"; zvuk[i] = "shirt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1021; i++; id[i] = 1033; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "short dress"; fonet[i] = "/ʃɔːt dres/"; cesky[i] = "krátké šaty"; zvuk[i] = "short-dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1022; i++; id[i] = 1034; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "smart"; fonet[i] = "/smɑːt/"; cesky[i] = "chytrý, elegantní"; zvuk[i] = "smart";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1023; i++; id[i] = 1035; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "smart-casual"; fonet[i] = "/smɑːt ˈkæʒ.u.əl/"; cesky[i] = "neformálně-elegantní oblečení"; zvuk[i] = "smart-casual";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1024; i++; id[i] = 1036; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "suit"; fonet[i] = "/suːt/"; cesky[i] = "oblek"; zvuk[i] = "suit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1025; i++; id[i] = 1037; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "tie"; fonet[i] = "/taɪ/"; cesky[i] = "kravata"; zvuk[i] = "tie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1026; i++; id[i] = 1038; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "waistcoat"; fonet[i] = "/ˈweɪskəʊt/"; cesky[i] = "vesta od obleku"; zvuk[i] = "waistcoat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1027; i++; id[i] = 1039; xx = 1; idKurz[i] = 17; idLekce[i] = 24; ang[i] = "wedding dress"; fonet[i] = "/ˈwedɪŋ dres/"; cesky[i] = "svatební šaty"; zvuk[i] = "wedding-dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1028; i++; id[i] = 1040; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "animal"; fonet[i] = "/ˈænɪməl/"; cesky[i] = "zvíře"; zvuk[i] = "animal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1029; i++; id[i] = 1041; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "cage"; fonet[i] = "/keɪdʒ/"; cesky[i] = "klec"; zvuk[i] = "cage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1030; i++; id[i] = 1042; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "cat"; fonet[i] = "/kæt/"; cesky[i] = "kočka"; zvuk[i] = "cat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1031; i++; id[i] = 1043; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "claws"; fonet[i] = "/klɔːz/"; cesky[i] = "drápy"; zvuk[i] = "claws";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1032; i++; id[i] = 1044; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "collar"; fonet[i] = "/ˈkɒlə/"; cesky[i] = "obojek"; zvuk[i] = "collar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1033; i++; id[i] = 1045; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "dog"; fonet[i] = "/dɒɡ/"; cesky[i] = "pes"; zvuk[i] = "dog";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1034; i++; id[i] = 1046; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "ferret"; fonet[i] = "/ˈferɪt/"; cesky[i] = "fretka"; zvuk[i] = "ferret";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1035; i++; id[i] = 1047; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "fish"; fonet[i] = "/fɪʃ/"; cesky[i] = "ryba"; zvuk[i] = "fish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1036; i++; id[i] = 1048; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "fur"; fonet[i] = "/fɜː/"; cesky[i] = "srst"; zvuk[i] = "fur";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1037; i++; id[i] = 1049; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "goldfish"; fonet[i] = "/ˈɡəʊldfɪʃ/"; cesky[i] = "zlatá ryba"; zvuk[i] = "goldfish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1038; i++; id[i] = 1050; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "guinea pig"; fonet[i] = "/ˈɡɪni ˌpɪɡ/"; cesky[i] = "morče"; zvuk[i] = "guinea-pig";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1039; i++; id[i] = 1051; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "hamster"; fonet[i] = "/ˈhæmstə/"; cesky[i] = "křeček"; zvuk[i] = "hamster";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1040; i++; id[i] = 1052; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "hedgehog"; fonet[i] = "/ˈhedʒhɒɡ/"; cesky[i] = "ježek"; zvuk[i] = "hedgehog";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1041; i++; id[i] = 1053; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "kitten"; fonet[i] = "/ˈkɪtən/"; cesky[i] = "kotě"; zvuk[i] = "kitten";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1042; i++; id[i] = 1054; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "leash"; fonet[i] = "/liːʃ/"; cesky[i] = "vodítko"; zvuk[i] = "leash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1043; i++; id[i] = 1055; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "muzzle"; fonet[i] = "/ˈmʌzəl/"; cesky[i] = "náhubek, čumák"; zvuk[i] = "muzzle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1044; i++; id[i] = 1056; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "pet"; fonet[i] = "/pet/"; cesky[i] = "domácí zvíře"; zvuk[i] = "pet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1045; i++; id[i] = 1057; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "puppy"; fonet[i] = "/ˈpʌpi/"; cesky[i] = "štěně"; zvuk[i] = "puppy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1046; i++; id[i] = 1058; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "rabbit"; fonet[i] = "/ˈræbɪt/"; cesky[i] = "králík"; zvuk[i] = "rabbit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1047; i++; id[i] = 1059; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "rat"; fonet[i] = "/ræt/"; cesky[i] = "krysa"; zvuk[i] = "rat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1048; i++; id[i] = 1060; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "tank"; fonet[i] = "/tæŋk/"; cesky[i] = "akvárium"; zvuk[i] = "tank";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1049; i++; id[i] = 1061; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "walk"; fonet[i] = "/wɔːk/"; cesky[i] = "venčení"; zvuk[i] = "walk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1050; i++; id[i] = 1062; xx = 1; idKurz[i] = 17; idLekce[i] = 25; ang[i] = "whisker"; fonet[i] = "/ˈwɪskər/"; cesky[i] = "vousy, vousky, kníry"; zvuk[i] = "whisker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1051; i++; id[i] = 1063; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "bird"; fonet[i] = "/bɜːd/"; cesky[i] = "pták"; zvuk[i] = "bird";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1052; i++; id[i] = 1064; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "calf"; fonet[i] = "/kɑːf/"; cesky[i] = "tele"; zvuk[i] = "calf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1053; i++; id[i] = 1065; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "cockerel"; fonet[i] = "/ˈkɒkərəl/ "; cesky[i] = "kohout"; zvuk[i] = "cockerel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1054; i++; id[i] = 1066; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "cow"; fonet[i] = "/kaʊ/"; cesky[i] = "kráva"; zvuk[i] = "cow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1055; i++; id[i] = 1067; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "donkey"; fonet[i] = "/ˈdɒŋki/"; cesky[i] = "osel"; zvuk[i] = "donkey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1056; i++; id[i] = 1068; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "duck"; fonet[i] = "/dʌk/"; cesky[i] = "kachna"; zvuk[i] = "duck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1057; i++; id[i] = 1069; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "farm"; fonet[i] = "/fɑːm/"; cesky[i] = "farma"; zvuk[i] = "farm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1058; i++; id[i] = 1070; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "farm animals"; fonet[i] = "/fɑːm ˈænɪməls/"; cesky[i] = "hospodářská zvířata"; zvuk[i] = "farm-animals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1059; i++; id[i] = 1071; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "geese"; fonet[i] = "/ɡiːs/"; cesky[i] = "husy"; zvuk[i] = "geese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1060; i++; id[i] = 1072; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "goat"; fonet[i] = "/ɡəʊt/"; cesky[i] = "koza"; zvuk[i] = "goat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1061; i++; id[i] = 1073; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "goose"; fonet[i] = "/ɡuːs/"; cesky[i] = "husa"; zvuk[i] = "goose";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1062; i++; id[i] = 1074; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "hen"; fonet[i] = "/hen/"; cesky[i] = "slepice"; zvuk[i] = "hen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1063; i++; id[i] = 1075; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "henhouse"; fonet[i] = "/ˈhɛnhaʊs/"; cesky[i] = "kurník"; zvuk[i] = "henhouse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1064; i++; id[i] = 1076; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "horse"; fonet[i] = "/hɔːs/"; cesky[i] = "kůň"; zvuk[i] = "horse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1065; i++; id[i] = 1077; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "chicken"; fonet[i] = "/ˈtʃɪkɪn/"; cesky[i] = "kuře"; zvuk[i] = "chicken";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1066; i++; id[i] = 1078; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "kid"; fonet[i] = "/kɪd/"; cesky[i] = "kůzle"; zvuk[i] = "kid";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1067; i++; id[i] = 1079; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "lamb"; fonet[i] = "/læm/"; cesky[i] = "jehně"; zvuk[i] = "lamb";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1068; i++; id[i] = 1080; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "pig"; fonet[i] = "/pɪɡ/"; cesky[i] = "prase"; zvuk[i] = "pig";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1069; i++; id[i] = 1081; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "piglet"; fonet[i] = "/ˈpɪɡlət/"; cesky[i] = "sele"; zvuk[i] = "piglet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1070; i++; id[i] = 1082; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "sheep"; fonet[i] = "/ʃiːp/"; cesky[i] = "ovce"; zvuk[i] = "sheep";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1071; i++; id[i] = 1083; xx = 1; idKurz[i] = 17; idLekce[i] = 26; ang[i] = "stables"; fonet[i] = "/ˈsteɪbəlz/"; cesky[i] = "stáje"; zvuk[i] = "stables";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1072; i++; id[i] = 1084; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "annoying"; fonet[i] = "/əˈnɔɪɪŋ/"; cesky[i] = "nepříjemné, otravné"; zvuk[i] = "annoying";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1073; i++; id[i] = 1085; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "ant"; fonet[i] = "/ænt/"; cesky[i] = "mravenec"; zvuk[i] = "ant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1074; i++; id[i] = 1086; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "bee"; fonet[i] = "/biː/"; cesky[i] = "včela"; zvuk[i] = "bee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1075; i++; id[i] = 1087; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "beetle"; fonet[i] = "/ˈbiːtəl/"; cesky[i] = "brouk (s tvrdým krunýřem)"; zvuk[i] = "beetle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1076; i++; id[i] = 1088; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "bumblebee"; fonet[i] = "/ˈbʌmbəlbiː/"; cesky[i] = "čmelák"; zvuk[i] = "bumblebee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1077; i++; id[i] = 1089; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "butterfly"; fonet[i] = "/ˈbʌtəflaɪ/"; cesky[i] = "motýl"; zvuk[i] = "butterfly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1078; i++; id[i] = 1090; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "caterpillar"; fonet[i] = "/ˈkætəpɪlə/"; cesky[i] = "housenka"; zvuk[i] = "caterpillar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1079; i++; id[i] = 1091; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "cockroach"; fonet[i] = "/ˈkɒkrəʊtʃ/"; cesky[i] = "šváb"; zvuk[i] = "cockroach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1080; i++; id[i] = 1092; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "crawling"; fonet[i] = "/krɔːl/"; cesky[i] = "lezoucí, plazící"; zvuk[i] = "crawling";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1081; i++; id[i] = 1093; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "earthworm"; fonet[i] = "/ˈɜːθwɜːm/"; cesky[i] = "žížala"; zvuk[i] = "earthworm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1082; i++; id[i] = 1094; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "firefly"; fonet[i] = "/ˈfaɪəflaɪ/"; cesky[i] = "světluška"; zvuk[i] = "firefly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1083; i++; id[i] = 1095; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "fly"; fonet[i] = "/flaɪ/"; cesky[i] = "moucha"; zvuk[i] = "fly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1084; i++; id[i] = 1096; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "flying"; fonet[i] = "/ˈflaɪɪŋ/"; cesky[i] = "létavé"; zvuk[i] = "flying";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1085; i++; id[i] = 1097; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "insects"; fonet[i] = "/ˈɪnsekt/"; cesky[i] = "hmyz, brouci"; zvuk[i] = "insects";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1086; i++; id[i] = 1098; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "ladybird"; fonet[i] = "/ˈleɪdibɜːd/"; cesky[i] = "beruška"; zvuk[i] = "ladybird";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1087; i++; id[i] = 1099; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "mosquito"; fonet[i] = "/məˈskiːtəʊ/"; cesky[i] = "komár"; zvuk[i] = "mosquito";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1088; i++; id[i] = 1100; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "spider"; fonet[i] = "/ˈspaɪdər/"; cesky[i] = "pavouk"; zvuk[i] = "spider";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1089; i++; id[i] = 1101; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "tick"; fonet[i] = "/tɪk/"; cesky[i] = "klíště"; zvuk[i] = "tick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1090; i++; id[i] = 1102; xx = 1; idKurz[i] = 17; idLekce[i] = 27; ang[i] = "wasp"; fonet[i] = "/wɒsp/"; cesky[i] = "vosa"; zvuk[i] = "wasp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1091; i++; id[i] = 1103; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "bear"; fonet[i] = "/beə/"; cesky[i] = "medvěd"; zvuk[i] = "bear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1092; i++; id[i] = 1104; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "birds"; fonet[i] = "/bɜːds/"; cesky[i] = "ptáci"; zvuk[i] = "birds";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1093; i++; id[i] = 1105; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "crocodile"; fonet[i] = "/ˈkrɒkədaɪl/"; cesky[i] = "krokodýl"; zvuk[i] = "crocodile";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1094; i++; id[i] = 1106; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "elephant"; fonet[i] = "/ˈelɪfənt/"; cesky[i] = "slon"; zvuk[i] = "elephant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1095; i++; id[i] = 1107; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "emu"; fonet[i] = "/ˈiːmjuː/"; cesky[i] = "emu"; zvuk[i] = "emu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1096; i++; id[i] = 1108; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "exotic animals"; fonet[i] = "/ɪɡˈzɒtɪk ˈæn.ɪ.məls/"; cesky[i] = "exotická zvířata"; zvuk[i] = "exotic-animals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1097; i++; id[i] = 1109; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "flamingo"; fonet[i] = "/fləˈmɪŋɡəʊ/"; cesky[i] = "plaměňák"; zvuk[i] = "flamingo";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1098; i++; id[i] = 1110; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "giraffe"; fonet[i] = "/dʒɪˈrɑːf/"; cesky[i] = "žirafa"; zvuk[i] = "giraffe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1099; i++; id[i] = 1111; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "gorilla"; fonet[i] = "/ɡəˈrɪlə/"; cesky[i] = "gorila"; zvuk[i] = "gorilla";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1100; i++; id[i] = 1112; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "hippo"; fonet[i] = "/ˈhɪpəʊ/"; cesky[i] = "hroch"; zvuk[i] = "hippo";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1101; i++; id[i] = 1113; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "cheetah"; fonet[i] = "/ˈtʃiːtə/"; cesky[i] = "gepard"; zvuk[i] = "cheetah";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1102; i++; id[i] = 1114; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "chimpanzee"; fonet[i] = "/ˌtʃɪmpænˈziː/"; cesky[i] = "šimpanz"; zvuk[i] = "chimpanzee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1103; i++; id[i] = 1115; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "lion"; fonet[i] = "/ˈlaɪən/"; cesky[i] = "lev"; zvuk[i] = "lion";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1104; i++; id[i] = 1116; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "lizard"; fonet[i] = "/ˈlɪzəd/"; cesky[i] = "ještěrka"; zvuk[i] = "lizard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1105; i++; id[i] = 1117; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "llama"; fonet[i] = "/ˈlɑːmə/"; cesky[i] = "lama"; zvuk[i] = "llama";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1106; i++; id[i] = 1118; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "mammals"; fonet[i] = "/ˈmæməls/"; cesky[i] = "savci"; zvuk[i] = "mammals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1107; i++; id[i] = 1119; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "monkey"; fonet[i] = "/ˈmʌŋki/"; cesky[i] = "opice"; zvuk[i] = "monkey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1108; i++; id[i] = 1120; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "ostrich"; fonet[i] = "/ˈɒstrɪtʃ/"; cesky[i] = "pštros"; zvuk[i] = "ostrich";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1109; i++; id[i] = 1121; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "panda"; fonet[i] = "/ˈpændə/"; cesky[i] = "panda"; zvuk[i] = "panda";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1110; i++; id[i] = 1122; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "penguin"; fonet[i] = "/ˈpeŋɡwɪn/"; cesky[i] = "tučňák"; zvuk[i] = "penguin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1111; i++; id[i] = 1123; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "reptiles"; fonet[i] = "/ˈreptaɪls/"; cesky[i] = "plazi"; zvuk[i] = "reptiles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1112; i++; id[i] = 1124; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "rhino"; fonet[i] = "/ˈraɪnəʊ/"; cesky[i] = "nosorožec"; zvuk[i] = "rhino";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1113; i++; id[i] = 1125; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "snake"; fonet[i] = "/sneɪk/"; cesky[i] = "had"; zvuk[i] = "snake";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1114; i++; id[i] = 1126; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "tiger"; fonet[i] = "/ˈtaɪɡə/"; cesky[i] = "tygr"; zvuk[i] = "tiger";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1115; i++; id[i] = 1127; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "tortoise"; fonet[i] = "/ˈtɔːtəs/"; cesky[i] = "suchozemská želva"; zvuk[i] = "tortoise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1116; i++; id[i] = 1128; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "turtle"; fonet[i] = "/ˈtɜːtəl/"; cesky[i] = "želva"; zvuk[i] = "turtle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1117; i++; id[i] = 1129; xx = 1; idKurz[i] = 17; idLekce[i] = 28; ang[i] = "zebra"; fonet[i] = "/ˈzebrə/"; cesky[i] = "zebra"; zvuk[i] = "zebra";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1118; i++; id[i] = 1130; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "adverts"; fonet[i] = "/ˈædvɜːts/"; cesky[i] = "reklamy"; zvuk[i] = "adverts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1119; i++; id[i] = 1131; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "classical music"; fonet[i] = "/ˈklæsɪkəl ˈmju:zɪk/"; cesky[i] = "klasická hudba"; zvuk[i] = "classical-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1120; i++; id[i] = 1132; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "country music"; fonet[i] = "/ˈkʌntri ˌmjuːzɪk/"; cesky[i] = "country hudba"; zvuk[i] = "country-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1121; i++; id[i] = 1133; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "crime series"; fonet[i] = "/kraɪm ˈsɪəriːz/"; cesky[i] = "kriminálka"; zvuk[i] = "crime-series";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1122; i++; id[i] = 1134; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "drama series"; fonet[i] = "/ˈdrɑːmə ˈsɪəriːz/"; cesky[i] = "dramtické seriály"; zvuk[i] = "drama-series";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1123; i++; id[i] = 1135; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "entertainment"; fonet[i] = "/entəˈteɪnmənt/"; cesky[i] = "zábavní pořad"; zvuk[i] = "entertainment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1124; i++; id[i] = 1136; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "films"; fonet[i] = "/fɪlm/"; cesky[i] = "filmy"; zvuk[i] = "films";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1125; i++; id[i] = 1137; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "game show"; fonet[i] = "/ˈɡeɪm ˌʃəʊ/"; cesky[i] = "televizní soutěž"; zvuk[i] = "gameshow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1126; i++; id[i] = 1138; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "change"; fonet[i] = "/tʃeɪndʒ/"; cesky[i] = "změnit, přepnout"; zvuk[i] = "change";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1127; i++; id[i] = 1139; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "channel"; fonet[i] = "/ˈtʃænəl/"; cesky[i] = "televizní kanál"; zvuk[i] = "channel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1128; i++; id[i] = 1140; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "listen"; fonet[i] = "/ˈlɪsən/"; cesky[i] = "poslouhat"; zvuk[i] = "listen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1129; i++; id[i] = 1141; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "listen to the radio"; fonet[i] = "/ˈlɪsən tuː ðə ˈreɪdiəʊ/"; cesky[i] = "poslouchat rádio"; zvuk[i] = "listen-to-the-radio";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1130; i++; id[i] = 1142; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "music"; fonet[i] = "/ˈmjuːzɪk/"; cesky[i] = "hudba"; zvuk[i] = "music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1131; i++; id[i] = 1143; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "news"; fonet[i] = "/njuːz/"; cesky[i] = "zprávy"; zvuk[i] = "news";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1132; i++; id[i] = 1144; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "pop music"; fonet[i] = "/ˌpɒp ˈmjuːzɪk/"; cesky[i] = "popová hudba"; zvuk[i] = "pop-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1133; i++; id[i] = 1145; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "presenter"; fonet[i] = "/prɪˈzentə/"; cesky[i] = "moderátor"; zvuk[i] = "presenter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1134; i++; id[i] = 1146; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "radio"; fonet[i] = "/ˈreɪdiəʊ/"; cesky[i] = "rádio"; zvuk[i] = "radio";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1135; i++; id[i] = 1147; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "radio station"; fonet[i] = "/ˈreɪdɪəʊ ˈsteɪʃən/"; cesky[i] = "rádiová stanice"; zvuk[i] = "radio-station";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1136; i++; id[i] = 1148; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "reality tv"; fonet[i] = "/riˈælɪti tiːˌviː/"; cesky[i] = "reality show"; zvuk[i] = "reality-tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1137; i++; id[i] = 1149; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "rock music"; fonet[i] = "/rɒk ˈmjuːzɪk/"; cesky[i] = "roková hudba"; zvuk[i] = "rock-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1138; i++; id[i] = 1150; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "sitcom"; fonet[i] = "/ˈsɪtkɒm/"; cesky[i] = "situáční komedie"; zvuk[i] = "sitcom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1139; i++; id[i] = 1151; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "soap opera"; fonet[i] = "/ˈsəʊp ˌɒpərə/"; cesky[i] = "telenovela"; zvuk[i] = "soap-opera";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1140; i++; id[i] = 1152; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "switch off"; fonet[i] = "/swɪtʃ off/"; cesky[i] = "vypnout"; zvuk[i] = "switch-off";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1141; i++; id[i] = 1153; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "switch on"; fonet[i] = "/swɪtʃ on/"; cesky[i] = "zapnout"; zvuk[i] = "switch-on";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1142; i++; id[i] = 1154; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "talk show"; fonet[i] = "/ˈtɔːk ˌʃəʊ/"; cesky[i] = "talk show"; zvuk[i] = "talk-show";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1143; i++; id[i] = 1155; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "television"; fonet[i] = "/ˈtelɪvɪʒən/"; cesky[i] = "televize"; zvuk[i] = "television";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1144; i++; id[i] = 1156; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "tv"; fonet[i] = "/ˌtiːˈviː/"; cesky[i] = "televize (zkráceně)"; zvuk[i] = "tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1145; i++; id[i] = 1157; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "tv programme"; fonet[i] = "/ˌtiːˈviː ˈprəʊɡræm/"; cesky[i] = "televizní program"; zvuk[i] = "tv-programme";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1146; i++; id[i] = 1158; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "tv series"; fonet[i] = "/ˌtiːˈviː ˈsɪəriːz/"; cesky[i] = "seriály"; zvuk[i] = "tv-series";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1147; i++; id[i] = 1159; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "watch"; fonet[i] = "/wɒʧ/"; cesky[i] = "koukat, sledovat, dívat se"; zvuk[i] = "watch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1148; i++; id[i] = 1160; xx = 1; idKurz[i] = 17; idLekce[i] = 29; ang[i] = "watch the tv"; fonet[i] = "/wɒʧ ðə ˌtiːˈviː/"; cesky[i] = "koukat na televizi"; zvuk[i] = "watch-the-tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1149; i++; id[i] = 1161; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "act"; fonet[i] = "/ækt/"; cesky[i] = "dějství"; zvuk[i] = "act";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1150; i++; id[i] = 1162; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "action"; fonet[i] = "/ˈækʃən/"; cesky[i] = "akční"; zvuk[i] = "action";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1151; i++; id[i] = 1163; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "action thriller"; fonet[i] = "/ˈækʃən ˈθrɪlə/"; cesky[i] = "akční detektivka"; zvuk[i] = "action-thriller";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1152; i++; id[i] = 1164; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "actor"; fonet[i] = "/ˈæktə/"; cesky[i] = "herec"; zvuk[i] = "actor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1153; i++; id[i] = 1165; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "actress"; fonet[i] = "/ˈæktrəs/"; cesky[i] = "herečka"; zvuk[i] = "actress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1154; i++; id[i] = 1166; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "audience"; fonet[i] = "/ˈɔːdiəns/"; cesky[i] = "diváci"; zvuk[i] = "audience";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1155; i++; id[i] = 1167; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "auditorium"; fonet[i] = "/ˌɔːdɪˈtɔːriəm/"; cesky[i] = "hlediště"; zvuk[i] = "auditorium";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1156; i++; id[i] = 1168; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "ballet"; fonet[i] = "/ˈbæleɪ/"; cesky[i] = "balet"; zvuk[i] = "ballet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1157; i++; id[i] = 1169; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "buy a ticket"; fonet[i] = "/baɪ ə ˈtɪkɪt/"; cesky[i] = "koupit lístek"; zvuk[i] = "buy-a-ticket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1158; i++; id[i] = 1170; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "canvas"; fonet[i] = "/ˈkænvəs/"; cesky[i] = "plátno"; zvuk[i] = "canvas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1159; i++; id[i] = 1171; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "cinema"; fonet[i] = "/ˈsɪnəmə/"; cesky[i] = "kino"; zvuk[i] = "cinema";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1160; i++; id[i] = 1172; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "comedy"; fonet[i] = "/ˈkɒmədi/"; cesky[i] = "komedie"; zvuk[i] = "comedy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1161; i++; id[i] = 1173; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "genre"; fonet[i] = "/ˈʒɑ̃ːrə/"; cesky[i] = "žánr"; zvuk[i] = "genre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1162; i++; id[i] = 1174; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "intermission"; fonet[i] = "/ˌɪntəˈmɪʃən/"; cesky[i] = "přestávka"; zvuk[i] = "intermission";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1163; i++; id[i] = 1175; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "musical"; fonet[i] = "/ˈmjuːzɪkəl/"; cesky[i] = "muzikál"; zvuk[i] = "musical";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1164; i++; id[i] = 1176; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "national"; fonet[i] = "/ˈnæʃənəl/"; cesky[i] = "národní"; zvuk[i] = "national";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1165; i++; id[i] = 1177; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "popcorn"; fonet[i] = "/ˈpɒpkɔːn/"; cesky[i] = "popcorn"; zvuk[i] = "popcorn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1166; i++; id[i] = 1178; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "production"; fonet[i] = "/prəˈdʌkʃən/"; cesky[i] = "produkce, výroba, dílo"; zvuk[i] = "production";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1167; i++; id[i] = 1179; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "programme"; fonet[i] = "/ˈprəʊɡræm/"; cesky[i] = "program"; zvuk[i] = "programme";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1168; i++; id[i] = 1180; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "romantic"; fonet[i] = "/rəʊˈmæntɪk/"; cesky[i] = "romantické"; zvuk[i] = "romantic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1169; i++; id[i] = 1181; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "romantic comedy"; fonet[i] = "/rəʊˈmæntɪk ˈkɒmədi/"; cesky[i] = "romantická komedie"; zvuk[i] = "romantic-comedy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1170; i++; id[i] = 1182; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "row"; fonet[i] = "/rəʊ/"; cesky[i] = "řada"; zvuk[i] = "row";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1171; i++; id[i] = 1183; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "screen"; fonet[i] = "/skriːn/"; cesky[i] = "obrazovka"; zvuk[i] = "screen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1172; i++; id[i] = 1184; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "seat"; fonet[i] = "/siːt/"; cesky[i] = "sedadlo"; zvuk[i] = "seat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1173; i++; id[i] = 1185; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "speakers"; fonet[i] = "/ˈspiːkəz/"; cesky[i] = "reproduktory"; zvuk[i] = "speakers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1174; i++; id[i] = 1186; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "stage"; fonet[i] = "/steɪdʒ/"; cesky[i] = "jeviště"; zvuk[i] = "stage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1175; i++; id[i] = 1187; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "theatre"; fonet[i] = "/ˈθɪətə/"; cesky[i] = "divadlo"; zvuk[i] = "theatre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1176; i++; id[i] = 1188; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "theatre play"; fonet[i] = "/ˈθɪətə pleɪ/"; cesky[i] = "divadelní hra"; zvuk[i] = "theatreplay2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1177; i++; id[i] = 1189; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "thriller"; fonet[i] = "/ˈθrɪlə/"; cesky[i] = "detektivka"; zvuk[i] = "thriller";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1178; i++; id[i] = 1190; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "tragedy"; fonet[i] = "/ˈtrædʒədi/"; cesky[i] = "tragédie"; zvuk[i] = "tragedy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1179; i++; id[i] = 1191; xx = 1; idKurz[i] = 17; idLekce[i] = 30; ang[i] = "usherette"; fonet[i] = "/ˌʌʃəˈret/"; cesky[i] = "uvaděčka"; zvuk[i] = "usherette";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1180; i++; id[i] = 1192; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "admission fee"; fonet[i] = "/ədˈmɪʃən fiː/"; cesky[i] = "vstupní poplatek"; zvuk[i] = "admission-fee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1181; i++; id[i] = 1193; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "archeological museum"; fonet[i] = "/ˌɑːkɪəˈlɒʤɪkəl mjuːˈzɪəm/"; cesky[i] = "archeologické muzeum"; zvuk[i] = "archeological-museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1182; i++; id[i] = 1194; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "art gallery"; fonet[i] = "/ˈɑːt ˌɡæləri/"; cesky[i] = "galerie výtvarného umění"; zvuk[i] = "art-gallery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1183; i++; id[i] = 1195; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "artefact"; fonet[i] = "/ˈɑːtəfækt/"; cesky[i] = "artefakty"; zvuk[i] = "artefact";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1184; i++; id[i] = 1196; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "audio-guide"; fonet[i] = "/ˈɔːdɪˌəʊ gaɪd/"; cesky[i] = "zvukového průvodce"; zvuk[i] = "audio-guide";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1185; i++; id[i] = 1197; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "café"; fonet[i] = "/ˈkæfeɪ/"; cesky[i] = "kavárna"; zvuk[i] = "cafe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1186; i++; id[i] = 1198; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "city museum"; fonet[i] = "/ˈsɪti mjuːˈzɪəm/"; cesky[i] = "městské muzeum"; zvuk[i] = "city-museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1187; i++; id[i] = 1199; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "collection"; fonet[i] = "/kəˈlekʃən/"; cesky[i] = "sbírky"; zvuk[i] = "collection";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1188; i++; id[i] = 1200; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "culture"; fonet[i] = "/ˈkʌltʃə/"; cesky[i] = "kulturní"; zvuk[i] = "culture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1189; i++; id[i] = 1201; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "curator"; fonet[i] = "/kjʊˈreɪtə/"; cesky[i] = "kurátor"; zvuk[i] = "curator";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1190; i++; id[i] = 1202; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "donation"; fonet[i] = "/dəʊˈneɪʃən/"; cesky[i] = "příspěvek"; zvuk[i] = "donation";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1191; i++; id[i] = 1203; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "entrance"; fonet[i] = "/ˈɛntrəns/"; cesky[i] = "vstupné"; zvuk[i] = "entrance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1192; i++; id[i] = 1204; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "exhibition"; fonet[i] = "/ˌeksɪˈbɪʃən/"; cesky[i] = "výstava"; zvuk[i] = "exhibition";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1193; i++; id[i] = 1205; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "fossils"; fonet[i] = "/ˈfɒsəls/"; cesky[i] = "fosílie"; zvuk[i] = "fossils";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1194; i++; id[i] = 1206; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "gallery"; fonet[i] = "/ˈɡæləri/"; cesky[i] = "galerie"; zvuk[i] = "gallery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1195; i++; id[i] = 1207; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "gift shop"; fonet[i] = "/ˈɡɪft ˌʃɒp/"; cesky[i] = "dárkový obchod"; zvuk[i] = "gift-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1196; i++; id[i] = 1208; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "guide"; fonet[i] = "/ˈgaɪd/"; cesky[i] = "průvodce"; zvuk[i] = "guide";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1197; i++; id[i] = 1209; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "museum"; fonet[i] = "/mjuːˈziːəm/"; cesky[i] = "muzeum"; zvuk[i] = "museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1198; i++; id[i] = 1210; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "natural history museum"; fonet[i] = "/ˈnæʧrəl ˈhɪstəri mjuːˈzɪəm/"; cesky[i] = "přírodovědecké muzeum"; zvuk[i] = "natural-history-museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1199; i++; id[i] = 1211; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "on display"; fonet[i] = "/on dɪˈspleɪ/"; cesky[i] = "vystavené"; zvuk[i] = "on-display";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1200; i++; id[i] = 1212; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "paintings"; fonet[i] = "/ˈpeɪntɪŋ/"; cesky[i] = "obrazy"; zvuk[i] = "paintings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1201; i++; id[i] = 1213; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "pay"; fonet[i] = "/peɪ/"; cesky[i] = "platit"; zvuk[i] = "pay";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1202; i++; id[i] = 1214; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "sculpture"; fonet[i] = "/ˈskʌlptʃə/"; cesky[i] = "socha"; zvuk[i] = "sculpture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1203; i++; id[i] = 1215; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "souvenir"; fonet[i] = "/ˌsuːvənˈɪə/"; cesky[i] = "suvenýr"; zvuk[i] = "souvenir";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1204; i++; id[i] = 1216; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "take photographs"; fonet[i] = "/teɪk ˈfəʊtəgrɑːfs/"; cesky[i] = "fotit"; zvuk[i] = "take-photographs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1205; i++; id[i] = 1217; xx = 1; idKurz[i] = 17; idLekce[i] = 31; ang[i] = "tours"; fonet[i] = "/tʊəz/"; cesky[i] = "prohlídka"; zvuk[i] = "tours";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1206; i++; id[i] = 1218; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "bluebells"; fonet[i] = "/ˈbluːbelz/"; cesky[i] = "zvonky"; zvuk[i] = "bluebells";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1207; i++; id[i] = 1219; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "bouquet"; fonet[i] = "/buˈkeɪ/"; cesky[i] = "kytici"; zvuk[i] = "bouquet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1208; i++; id[i] = 1220; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "cactus"; fonet[i] = "/ˈkæktəs/"; cesky[i] = "kaktus"; zvuk[i] = "cactus";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1209; i++; id[i] = 1221; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "colourful"; fonet[i] = "/ˈkʌləfəl/"; cesky[i] = "barevné"; zvuk[i] = "colourful";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1210; i++; id[i] = 1222; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "coniferous"; fonet[i] = "/ˈkɒnɪfə/"; cesky[i] = "jehličnany"; zvuk[i] = "coniferous";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1211; i++; id[i] = 1223; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "daffodils"; fonet[i] = "/ˈdæfədɪl/"; cesky[i] = "narcisy"; zvuk[i] = "daffodils";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1212; i++; id[i] = 1224; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "daisy"; fonet[i] = "/ˈdeɪzi/"; cesky[i] = "sedmikráska"; zvuk[i] = "daisy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1213; i++; id[i] = 1225; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "deciduous"; fonet[i] = "/dɪˈsɪdʒuəs/"; cesky[i] = "listnaté stromy"; zvuk[i] = "deciduous";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1214; i++; id[i] = 1226; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "field"; fonet[i] = "/fiːld/"; cesky[i] = "louka"; zvuk[i] = "field";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1215; i++; id[i] = 1227; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "fir tree"; fonet[i] = "/ˈfɜː triː/"; cesky[i] = "jedle"; zvuk[i] = "fir-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1216; i++; id[i] = 1228; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "flower shop"; fonet[i] = "/flaʊə ʃɒp/"; cesky[i] = "květinářství"; zvuk[i] = "flower-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1217; i++; id[i] = 1229; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "flowers"; fonet[i] = "/flaʊəs/"; cesky[i] = "květiny"; zvuk[i] = "flowers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1218; i++; id[i] = 1230; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "forest"; fonet[i] = "/ˈfɒrɪst/"; cesky[i] = "les"; zvuk[i] = "forest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1219; i++; id[i] = 1231; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "herbs"; fonet[i] = "/hɜːbz/"; cesky[i] = "bylinky"; zvuk[i] = "herbs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1220; i++; id[i] = 1232; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "leaves"; fonet[i] = "/liːvz/"; cesky[i] = "listy"; zvuk[i] = "leaves";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1221; i++; id[i] = 1233; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "maple tree"; fonet[i] = "/ˈmeɪpəl triː/"; cesky[i] = "javor"; zvuk[i] = "maple-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1222; i++; id[i] = 1234; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "moss"; fonet[i] = "/mɒs/"; cesky[i] = "mech"; zvuk[i] = "moss";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1223; i++; id[i] = 1235; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "oak tree"; fonet[i] = "/əʊk triː/"; cesky[i] = "dub"; zvuk[i] = "oak-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1224; i++; id[i] = 1236; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "pine tree"; fonet[i] = "/paɪn triː/"; cesky[i] = "borovice"; zvuk[i] = "pine-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1225; i++; id[i] = 1237; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "plants"; fonet[i] = "/plɑːnt/"; cesky[i] = "rostliny"; zvuk[i] = "plants";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1226; i++; id[i] = 1238; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "tree"; fonet[i] = "/triː/"; cesky[i] = "strom"; zvuk[i] = "tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1227; i++; id[i] = 1239; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "tulips"; fonet[i] = "/ˈtʃuːlɪp/"; cesky[i] = "tulipány"; zvuk[i] = "tulips";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1228; i++; id[i] = 1240; xx = 1; idKurz[i] = 17; idLekce[i] = 32; ang[i] = "woods"; fonet[i] = "/wʊdz/"; cesky[i] = "lesík"; zvuk[i] = "woods";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1229; i++; id[i] = 1241; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "bulbs"; fonet[i] = "/bʌlb/"; cesky[i] = "sazeničky, cibulka"; zvuk[i] = "bulbs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1230; i++; id[i] = 1242; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "cut"; fonet[i] = "/kʌt/"; cesky[i] = "sekat"; zvuk[i] = "cut";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1231; i++; id[i] = 1243; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "dig"; fonet[i] = "/dɪg/"; cesky[i] = "kopat"; zvuk[i] = "dig";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1232; i++; id[i] = 1244; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "do gardening"; fonet[i] = "/duː ˈgɑːdnɪŋ/"; cesky[i] = "zahradničit"; zvuk[i] = "do-gardening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1233; i++; id[i] = 1245; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "flowers"; fonet[i] = "/ˈflaʊəz/"; cesky[i] = "květiny"; zvuk[i] = "flowers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1234; i++; id[i] = 1246; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "garden"; fonet[i] = "/ˈgɑːdn/"; cesky[i] = "zahrada"; zvuk[i] = "garden";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1235; i++; id[i] = 1247; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "gardening"; fonet[i] = "/ˈgɑːdnɪŋ/"; cesky[i] = "práce na zahradě, zahradničení"; zvuk[i] = "gardening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1236; i++; id[i] = 1248; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "grass"; fonet[i] = "/grɑːs/"; cesky[i] = "tráva"; zvuk[i] = "grass";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1237; i++; id[i] = 1249; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "hedge"; fonet[i] = "/hɛʤ/"; cesky[i] = "živý plot"; zvuk[i] = "hedge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1238; i++; id[i] = 1250; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "hedge trimmer"; fonet[i] = "/hɛʤ ˈtrɪmə/"; cesky[i] = "nůžky na plot"; zvuk[i] = "hedge-trimmer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1239; i++; id[i] = 1251; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "hose"; fonet[i] = "/həʊz/"; cesky[i] = "hadice"; zvuk[i] = "hose";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1240; i++; id[i] = 1252; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "chainsaw"; fonet[i] = "/ˈʧeɪnsɔː/"; cesky[i] = "motorová pila"; zvuk[i] = "chainsaw";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1241; i++; id[i] = 1253; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "lawn"; fonet[i] = "/lɔːn/"; cesky[i] = "trávník"; zvuk[i] = "lawn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1242; i++; id[i] = 1254; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "lawnmower"; fonet[i] = "/ˈlɔːnˌməʊə/"; cesky[i] = "sekačka na trávu"; zvuk[i] = "lawnmower";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1243; i++; id[i] = 1255; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "mow"; fonet[i] = "/məʊ/"; cesky[i] = "sekat, kosit, žnout"; zvuk[i] = "mow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1244; i++; id[i] = 1256; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "plant"; fonet[i] = "/plɑːnt/"; cesky[i] = "rostlina"; zvuk[i] = "plant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1245; i++; id[i] = 1257; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "rake"; fonet[i] = "/reɪk/"; cesky[i] = "hrabat, hrábě"; zvuk[i] = "rake2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1246; i++; id[i] = 1258; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "saw"; fonet[i] = "/sɔː/"; cesky[i] = "pila, řezat"; zvuk[i] = "saw";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1247; i++; id[i] = 1259; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "soil"; fonet[i] = "/sɔɪl/"; cesky[i] = "hlína"; zvuk[i] = "soil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1248; i++; id[i] = 1260; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "spade"; fonet[i] = "/speɪd/"; cesky[i] = "rýč"; zvuk[i] = "spade";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1249; i++; id[i] = 1261; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "trowel"; fonet[i] = "/ˈtraʊəl/"; cesky[i] = "lopatka"; zvuk[i] = "trowel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1250; i++; id[i] = 1262; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "water"; fonet[i] = "/ˈwɔːtə/"; cesky[i] = "zalévat"; zvuk[i] = "water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1251; i++; id[i] = 1263; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "watering can"; fonet[i] = "/ˈwɔːtərɪŋ kæn/"; cesky[i] = "konev"; zvuk[i] = "watering-can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1252; i++; id[i] = 1264; xx = 1; idKurz[i] = 17; idLekce[i] = 33; ang[i] = "wood"; fonet[i] = "/wʊd/"; cesky[i] = "dřevo"; zvuk[i] = "wood";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1253; i++; id[i] = 1265; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "arena"; fonet[i] = "/əˈriːnə/"; cesky[i] = "aréna"; zvuk[i] = "arena";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1254; i++; id[i] = 1266; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "ball"; fonet[i] = "/bɔːl/"; cesky[i] = "míč"; zvuk[i] = "ball";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1255; i++; id[i] = 1267; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "dribble"; fonet[i] = "/ˈdrɪbl/"; cesky[i] = "driblovat"; zvuk[i] = "dribble";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1256; i++; id[i] = 1268; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "basket"; fonet[i] = "/ˈbɑːskɪt/"; cesky[i] = "košík"; zvuk[i] = "basket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1257; i++; id[i] = 1269; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "basketball"; fonet[i] = "/ˈbɑːskɪtˌbɔːl/"; cesky[i] = "basketball"; zvuk[i] = "basketball";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1258; i++; id[i] = 1270; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "bounce"; fonet[i] = "/baʊns/"; cesky[i] = "skákat, odskočit"; zvuk[i] = "bounce";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1259; i++; id[i] = 1271; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "court"; fonet[i] = "/kɔːt/"; cesky[i] = "hřiště"; zvuk[i] = "court";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1260; i++; id[i] = 1272; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "cricket"; fonet[i] = "/ˈkrɪkɪt/"; cesky[i] = "kriket"; zvuk[i] = "cricket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1261; i++; id[i] = 1273; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "football"; fonet[i] = "/ˈfʊtbɔːl/"; cesky[i] = "fotbal"; zvuk[i] = "football";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1262; i++; id[i] = 1274; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "goal"; fonet[i] = "/gəʊl/"; cesky[i] = "fotbalová branka"; zvuk[i] = "goal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1263; i++; id[i] = 1275; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "goalkeeper"; fonet[i] = "/ˈgəʊlˌkiːpə/"; cesky[i] = "brankář"; zvuk[i] = "goalkeeper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1264; i++; id[i] = 1276; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "hit"; fonet[i] = "/hɪt/"; cesky[i] = "udeřit, trefit"; zvuk[i] = "hit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1265; i++; id[i] = 1277; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "ice rink"; fonet[i] = "/aɪs rɪŋk/"; cesky[i] = "kluziště"; zvuk[i] = "ice-rink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1266; i++; id[i] = 1278; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "ice-hockey"; fonet[i] = "/ˈaɪsˌhɒki/"; cesky[i] = "lední hokej"; zvuk[i] = "ice-hockey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1267; i++; id[i] = 1279; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "ice-hockey stick"; fonet[i] = "/ˈaɪsˌhɒki stɪk/"; cesky[i] = "hokejka"; zvuk[i] = "ice-hockey-stick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1268; i++; id[i] = 1280; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "kick"; fonet[i] = "/kɪk/"; cesky[i] = "kop"; zvuk[i] = "kick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1269; i++; id[i] = 1281; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "match"; fonet[i] = "/mæʧ/"; cesky[i] = "zápas"; zvuk[i] = "match";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1270; i++; id[i] = 1282; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "pitch"; fonet[i] = "/pɪʧ/"; cesky[i] = "stoupání"; zvuk[i] = "pitch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1271; i++; id[i] = 1283; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "player"; fonet[i] = "/ˈpleɪə/"; cesky[i] = "hráč"; zvuk[i] = "player";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1272; i++; id[i] = 1284; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "puck"; fonet[i] = "/pʌk/"; cesky[i] = "puk"; zvuk[i] = "puck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1273; i++; id[i] = 1285; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "rugby"; fonet[i] = "/ˈrʌgbi/"; cesky[i] = "ragby"; zvuk[i] = "rugby";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1274; i++; id[i] = 1286; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "season ticket"; fonet[i] = "/ˈsiːzn ˈtɪkɪt/"; cesky[i] = "permanentka"; zvuk[i] = "season-ticket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1275; i++; id[i] = 1287; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "skate"; fonet[i] = "/skeɪt/"; cesky[i] = "bruslit"; zvuk[i] = "skate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1276; i++; id[i] = 1288; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "stadium"; fonet[i] = "/ˈsteɪdjəm/"; cesky[i] = "stadión"; zvuk[i] = "stadium";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1277; i++; id[i] = 1289; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "team sports"; fonet[i] = "/tiːm spɔːts/"; cesky[i] = "kolektivní sporty"; zvuk[i] = "team-sports";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1278; i++; id[i] = 1290; xx = 1; idKurz[i] = 17; idLekce[i] = 34; ang[i] = "ticket"; fonet[i] = "/ˈtɪkɪt/"; cesky[i] = "lístek, vstupenka"; zvuk[i] = "ticket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1279; i++; id[i] = 1291; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "biathlon"; fonet[i] = "/baɪˈæθlən/"; cesky[i] = "biatlon"; zvuk[i] = "biathlon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1280; i++; id[i] = 1292; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "carabiner"; fonet[i] = "/ˈkærəbɪnə/"; cesky[i] = "karabina"; zvuk[i] = "carabiner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1281; i++; id[i] = 1293; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "club"; fonet[i] = "/klʌb/"; cesky[i] = "hůl"; zvuk[i] = "club";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1282; i++; id[i] = 1294; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "course"; fonet[i] = "/kɔːs/"; cesky[i] = "hřiště"; zvuk[i] = "course";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1283; i++; id[i] = 1295; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "court"; fonet[i] = "/kɔːt/"; cesky[i] = "kurt"; zvuk[i] = "court";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1284; i++; id[i] = 1296; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "cross-country skiing"; fonet[i] = "/ˈkrɒsˈkʌntri ˈskiːɪŋ /"; cesky[i] = "běh na lyžích"; zvuk[i] = "cross-country-skiing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1285; i++; id[i] = 1297; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "equipment"; fonet[i] = "/ɪˈkwɪpmənt/"; cesky[i] = "vybavení"; zvuk[i] = "equipment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1286; i++; id[i] = 1298; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "golf"; fonet[i] = "/gɒlf/"; cesky[i] = "golf"; zvuk[i] = "golf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1287; i++; id[i] = 1299; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "helmet"; fonet[i] = "/ˈhelmɪt/"; cesky[i] = "helma"; zvuk[i] = "helmet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1288; i++; id[i] = 1300; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "hit"; fonet[i] = "/hɪt/"; cesky[i] = "udeřit"; zvuk[i] = "hit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1289; i++; id[i] = 1301; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "ball"; fonet[i] = "/bɔːl/"; cesky[i] = "míč"; zvuk[i] = "ball";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1290; i++; id[i] = 1302; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "hole"; fonet[i] = "/həʊl/"; cesky[i] = "jamka"; zvuk[i] = "hole";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1291; i++; id[i] = 1303; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "chairlift"; fonet[i] = "/ˈtʃeəlɪft/"; cesky[i] = "sedačková lanovka"; zvuk[i] = "chairlift";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1292; i++; id[i] = 1304; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "chalk"; fonet[i] = "/ʧɔːk/"; cesky[i] = "křída"; zvuk[i] = "chalk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1293; i++; id[i] = 1305; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "individual sports"; fonet[i] = "/ˌɪndɪˈvɪdjʊəl spɔːts/"; cesky[i] = "individuální sporty"; zvuk[i] = "individual-sports";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1294; i++; id[i] = 1306; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "lend"; fonet[i] = "/lend/"; cesky[i] = "půjčit"; zvuk[i] = "lend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1295; i++; id[i] = 1307; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "net"; fonet[i] = "/net/"; cesky[i] = "síť"; zvuk[i] = "net";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1296; i++; id[i] = 1308; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "racket"; fonet[i] = "/ˈrækɪt/"; cesky[i] = "raketa"; zvuk[i] = "racket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1297; i++; id[i] = 1309; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "rock climbing"; fonet[i] = "/rɒk ˈklaɪmɪŋ/"; cesky[i] = "horolezectví"; zvuk[i] = "rock-climbing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1298; i++; id[i] = 1310; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "rock-climbing wall"; fonet[i] = "/rɒk-ˈklaɪmɪŋ wɔːl/"; cesky[i] = "horolezecká stěna"; zvuk[i] = "rock-climbing-wall";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1299; i++; id[i] = 1311; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "rope"; fonet[i] = "/rəʊp/"; cesky[i] = "lano"; zvuk[i] = "rope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1300; i++; id[i] = 1312; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "shooting"; fonet[i] = "/ˈʃuːtɪŋ/"; cesky[i] = "střílení"; zvuk[i] = "shooting";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1301; i++; id[i] = 1313; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "shot"; fonet[i] = "/ʃɒt/"; cesky[i] = "úder"; zvuk[i] = "shot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1302; i++; id[i] = 1314; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "ski"; fonet[i] = "/skiː/"; cesky[i] = "lyže"; zvuk[i] = "ski";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1303; i++; id[i] = 1315; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "ski boots"; fonet[i] = "/skiː buːts/"; cesky[i] = "lyžařské boty"; zvuk[i] = "ski-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1304; i++; id[i] = 1316; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "ski poles"; fonet[i] = "/skiː pəʊlz/"; cesky[i] = "lyžařské hůlky"; zvuk[i] = "ski-poles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1305; i++; id[i] = 1317; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "skiing"; fonet[i] = "/ˈskiːɪŋ/"; cesky[i] = "lyžování"; zvuk[i] = "skiing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1306; i++; id[i] = 1318; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "slope"; fonet[i] = "/sləʊp/"; cesky[i] = "sjezdovka"; zvuk[i] = "slope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1307; i++; id[i] = 1319; xx = 1; idKurz[i] = 17; idLekce[i] = 35; ang[i] = "tennis"; fonet[i] = "/ˈtenɪs/"; cesky[i] = "tenis"; zvuk[i] = "tennis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1308; i++; id[i] = 1320; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "aerobics"; fonet[i] = "/eəˈrəʊbɪks/"; cesky[i] = "aerobik"; zvuk[i] = "aerobics";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1309; i++; id[i] = 1321; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "bench"; fonet[i] = "/benʧ/"; cesky[i] = "lavice"; zvuk[i] = "bench";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1310; i++; id[i] = 1322; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "exercise"; fonet[i] = "/ˈeksəsaɪzɪz/"; cesky[i] = "cvičení, cvičit"; zvuk[i] = "exercise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1311; i++; id[i] = 1323; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "build"; fonet[i] = "/bɪld/"; cesky[i] = "stavět, vytvořit"; zvuk[i] = "build";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1312; i++; id[i] = 1324; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "muscles"; fonet[i] = "/ˈmʌslz/"; cesky[i] = "svaly"; zvuk[i] = "muscles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1313; i++; id[i] = 1325; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "do stretches"; fonet[i] = "/duː ˈstreʧɪz/"; cesky[i] = "protáhnout se"; zvuk[i] = "do-stretches";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1314; i++; id[i] = 1326; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "fitness"; fonet[i] = "/ˈfɪtnəs/"; cesky[i] = "kondice"; zvuk[i] = "fitness";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1315; i++; id[i] = 1327; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "fitness centre"; fonet[i] = "/ˈfɪtnɪs ˈsɛntə/"; cesky[i] = "fitness centrum"; zvuk[i] = "fitness-centre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1316; i++; id[i] = 1328; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "gym"; fonet[i] = "/ʤɪm/"; cesky[i] = "tělocvična"; zvuk[i] = "gym";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1317; i++; id[i] = 1329; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "jump"; fonet[i] = "/ʤʌmp/"; cesky[i] = "skok"; zvuk[i] = "jump";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1318; i++; id[i] = 1330; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "lift"; fonet[i] = "/lɪft/"; cesky[i] = "zvedat"; zvuk[i] = "lift";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1319; i++; id[i] = 1331; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "membership"; fonet[i] = "/ˈmembəʃɪp/"; cesky[i] = "členství"; zvuk[i] = "membership";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1320; i++; id[i] = 1332; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "press-ups"; fonet[i] = "/pres-ʌps/"; cesky[i] = "kliky"; zvuk[i] = "press-ups";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1321; i++; id[i] = 1333; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "row"; fonet[i] = "/rəʊ/"; cesky[i] = "veslovat"; zvuk[i] = "row";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1322; i++; id[i] = 1334; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "rowing machine"; fonet[i] = "/ˈrəʊɪŋ məˈʃiːn/"; cesky[i] = "veslovací trenažér"; zvuk[i] = "rowing-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1323; i++; id[i] = 1335; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "run"; fonet[i] = "/rʌn/"; cesky[i] = "běh"; zvuk[i] = "run";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1324; i++; id[i] = 1336; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "sit-ups"; fonet[i] = "/sɪt-ʌps/"; cesky[i] = "sedy-lehy"; zvuk[i] = "sit-ups";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1325; i++; id[i] = 1337; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "squats"; fonet[i] = "/skwɒts/"; cesky[i] = "dřepy"; zvuk[i] = "squats";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1326; i++; id[i] = 1338; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "trampoline"; fonet[i] = "/ˈtræmpəliːn/"; cesky[i] = "trampolína"; zvuk[i] = "trampoline";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1327; i++; id[i] = 1339; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "treadmill"; fonet[i] = "/ˈtredmɪl/"; cesky[i] = "běžecký pás"; zvuk[i] = "treadmill";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1328; i++; id[i] = 1340; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "warm-up"; fonet[i] = "/wɔːm-ʌp/"; cesky[i] = "zahřát se"; zvuk[i] = "warm-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1329; i++; id[i] = 1341; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "weights"; fonet[i] = "/weɪts/"; cesky[i] = "závaží"; zvuk[i] = "weights";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1330; i++; id[i] = 1342; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "workout"; fonet[i] = "/ˈwɜːkaʊt/"; cesky[i] = "cvičení"; zvuk[i] = "workout";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1331; i++; id[i] = 1343; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "yoga"; fonet[i] = "/ˈjəʊgə/"; cesky[i] = "jóga"; zvuk[i] = "yoga";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1332; i++; id[i] = 1344; xx = 1; idKurz[i] = 17; idLekce[i] = 36; ang[i] = "yoga mat"; fonet[i] = "/ˈjəʊgə mæt/"; cesky[i] = "podložka na jógu"; zvuk[i] = "yoga-mat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1333; i++; id[i] = 1460; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "bin"; fonet[i] = "/bɪn/"; cesky[i] = "odpadkový koš"; zvuk[i] = "bin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1334; i++; id[i] = 1461; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "briefcase"; fonet[i] = "/ˈbri:fkeɪs/"; cesky[i] = "aktovka"; zvuk[i] = "briefcase";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1335; i++; id[i] = 1462; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "calendar"; fonet[i] = "/ˈkæləndə/"; cesky[i] = "kalendář"; zvuk[i] = "calendar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1336; i++; id[i] = 1463; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "clipboard"; fonet[i] = "/ˈklɪpbɔːd/"; cesky[i] = "nástěnka"; zvuk[i] = "clipboard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1337; i++; id[i] = 1464; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "coffee machine"; fonet[i] = "/ˈkɒfi məˌʃiːn/"; cesky[i] = "kávovar"; zvuk[i] = "coffee-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1338; i++; id[i] = 1465; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "computer"; fonet[i] = "/kəmˈpjuːtə/"; cesky[i] = "počitač"; zvuk[i] = "computer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1339; i++; id[i] = 1466; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "desk"; fonet[i] = "/desk/"; cesky[i] = "psací stůl"; zvuk[i] = "desk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1340; i++; id[i] = 1467; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "desk lamp"; fonet[i] = "/desk læmp/"; cesky[i] = "stolní lampa"; zvuk[i] = "desk-lamp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1341; i++; id[i] = 1468; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "envelope"; fonet[i] = "/ˈenvələʊp/"; cesky[i] = "obálka"; zvuk[i] = "envelope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1342; i++; id[i] = 1469; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "equipment"; fonet[i] = "/ɪˈkwɪpmənt/"; cesky[i] = "vybavení"; zvuk[i] = "equipment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1343; i++; id[i] = 1470; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "fan"; fonet[i] = "/fæn/"; cesky[i] = "větrák"; zvuk[i] = "fan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1344; i++; id[i] = 1471; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "fax machine"; fonet[i] = "/fæks məˈʃiːn/"; cesky[i] = "fax"; zvuk[i] = "fax-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1345; i++; id[i] = 1472; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "filling cabinet"; fonet[i] = "/ˈfaɪlɪŋ ˌkæbɪnət/"; cesky[i] = "kartotéka"; zvuk[i] = "filling-cabinet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1346; i++; id[i] = 1473; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "fire alarm"; fonet[i] = "/ˈfaɪər əˌlɑːm/"; cesky[i] = "požární alarm"; zvuk[i] = "fire-alarm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1347; i++; id[i] = 1474; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "fire extinguisher"; fonet[i] = "/ˈfaɪər ɪkˌstɪŋɡwɪʃə/"; cesky[i] = "hasící přístroj"; zvuk[i] = "fire-extinguisher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1348; i++; id[i] = 1475; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "first aid kit"; fonet[i] = "/ˌfɜːst ˈeɪd kɪt/"; cesky[i] = "lékárnička první pomoci"; zvuk[i] = "first-aid-kit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1349; i++; id[i] = 1476; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "folder"; fonet[i] = "/ˈfəʊldə/"; cesky[i] = "složka"; zvuk[i] = "folder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1350; i++; id[i] = 1477; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "furniture"; fonet[i] = "/ˈfɜːnɪtʃə/"; cesky[i] = "nábytek"; zvuk[i] = "furniture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1351; i++; id[i] = 1478; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "hole punch"; fonet[i] = "/ˈhəʊl ˌpʌntʃ/"; cesky[i] = "děrovačka"; zvuk[i] = "hole-punch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1352; i++; id[i] = 1479; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "chair"; fonet[i] = "/tʃeə/"; cesky[i] = "židle"; zvuk[i] = "chair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1353; i++; id[i] = 1480; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "keyboard"; fonet[i] = "/ˈkiːbɔːd/"; cesky[i] = "klávesnice"; zvuk[i] = "keyboard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1354; i++; id[i] = 1481; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "laptop"; fonet[i] = "/ˈlæptɒp/"; cesky[i] = "notebook"; zvuk[i] = "laptop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1355; i++; id[i] = 1482; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "light switch"; fonet[i] = "/laɪt swɪtʃ/"; cesky[i] = "vypínač"; zvuk[i] = "light-switch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1356; i++; id[i] = 1483; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "memory"; fonet[i] = "/ˈmeməri/"; cesky[i] = "paměť"; zvuk[i] = "memory";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1357; i++; id[i] = 1484; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "monitor"; fonet[i] = "/ˈmɒnɪtə/"; cesky[i] = "monitor"; zvuk[i] = "monitor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1358; i++; id[i] = 1485; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "mouse"; fonet[i] = "/maʊs/"; cesky[i] = "myš"; zvuk[i] = "mouse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1359; i++; id[i] = 1486; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "notepad"; fonet[i] = "/ˈnəʊtpæd/"; cesky[i] = "poznámkový blok"; zvuk[i] = "notepad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1360; i++; id[i] = 1487; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "office"; fonet[i] = "/ˈɒfɪs/"; cesky[i] = "kancelář"; zvuk[i] = "office";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1361; i++; id[i] = 1488; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "other"; fonet[i] = "/ˈʌðə/"; cesky[i] = "další"; zvuk[i] = "other";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1362; i++; id[i] = 1489; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "paper"; fonet[i] = "/ˈpeɪpə/"; cesky[i] = "papír"; zvuk[i] = "paper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1363; i++; id[i] = 1490; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "paper clip"; fonet[i] = "/ˈpeɪpə ˌklɪp/"; cesky[i] = "kancelářská svorka"; zvuk[i] = "paper-clip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1364; i++; id[i] = 1491; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "pen"; fonet[i] = "/pen/"; cesky[i] = "tužka"; zvuk[i] = "pen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1365; i++; id[i] = 1492; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "pencil"; fonet[i] = "/ˈpensəl/"; cesky[i] = "propiska"; zvuk[i] = "pencil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1366; i++; id[i] = 1493; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "pencil sharpener"; fonet[i] = "/ˈpensəl ˌʃɑːpənər/"; cesky[i] = "ořezávátko"; zvuk[i] = "pencil-sharpener";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1367; i++; id[i] = 1494; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "photocopier"; fonet[i] = "/ˈfəʊtəʊˌkɒpiə/"; cesky[i] = "kopírka"; zvuk[i] = "photocopier";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1368; i++; id[i] = 1495; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "post-it notes"; fonet[i] = "/ˈpəʊst ɪt ˌnəʊts/"; cesky[i] = "lepící poznámkový bloček"; zvuk[i] = "post-it-notes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1369; i++; id[i] = 1496; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "printer"; fonet[i] = "/ˈprɪntə/"; cesky[i] = "tiskárna"; zvuk[i] = "printer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1370; i++; id[i] = 1497; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "rubber stamp"; fonet[i] = "/ˌrʌbə ˈstæmp/"; cesky[i] = "razítko"; zvuk[i] = "rubber-stamp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1371; i++; id[i] = 1498; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "ruler"; fonet[i] = "/ˈruːlə/"; cesky[i] = "pravítko"; zvuk[i] = "ruler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1372; i++; id[i] = 1499; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "safe"; fonet[i] = "/seɪf/"; cesky[i] = "trezor"; zvuk[i] = "safe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1373; i++; id[i] = 1500; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "safety"; fonet[i] = "/ˈseɪfti/"; cesky[i] = "bezpečnost"; zvuk[i] = "safety";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1374; i++; id[i] = 1501; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "scanner"; fonet[i] = "/ˈskænə/"; cesky[i] = "skener"; zvuk[i] = "scanner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1375; i++; id[i] = 1502; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "scissors"; fonet[i] = "/ˈsɪz.əz/"; cesky[i] = "nůžky"; zvuk[i] = "scissors";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1376; i++; id[i] = 1503; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "sellotape"; fonet[i] = "/ˈseləteɪp/"; cesky[i] = "lepící páska"; zvuk[i] = "sellotape";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1377; i++; id[i] = 1504; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "shredder"; fonet[i] = "/ˈʃredə/"; cesky[i] = "skartovačka"; zvuk[i] = "shredder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1378; i++; id[i] = 1505; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "smoke alarm"; fonet[i] = "/sməʊk əˈlɑːm/"; cesky[i] = "kouřový alarm"; zvuk[i] = "smoke-alarm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1379; i++; id[i] = 1506; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "stapler"; fonet[i] = "/ˈsteɪplə/"; cesky[i] = "sešívačka"; zvuk[i] = "stapler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1380; i++; id[i] = 1507; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "stationery"; fonet[i] = "/ˈsteɪʃənəri/"; cesky[i] = "kancelářské potřeby"; zvuk[i] = "stationery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1381; i++; id[i] = 1508; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "telephone"; fonet[i] = "/ˈtelɪfəʊn/"; cesky[i] = "telefon"; zvuk[i] = "telephone";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1382; i++; id[i] = 1509; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "USB stick"; fonet[i] = "/ˌjuː esˈbiː stɪk/"; cesky[i] = "USB disk"; zvuk[i] = "USB-stick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1383; i++; id[i] = 1510; xx = 0; idKurz[i] = 17; idLekce[i] = 51; ang[i] = "water cooler"; fonet[i] = "/ˈwɔːtə ˌkuːlər/"; cesky[i] = "voda"; zvuk[i] = "water-cooler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1384; i++; id[i] = 1511; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "collaborate"; fonet[i] = "/kəˈlæbəreɪt/"; cesky[i] = "spolupracovat"; zvuk[i] = "collaborate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1385; i++; id[i] = 1512; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "conference call"; fonet[i] = "/ˈkɒnfərəns ˌkɔːl/"; cesky[i] = "konferenční hovor"; zvuk[i] = "conference-call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1386; i++; id[i] = 1513; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "customer care"; fonet[i] = "/ˈkʌstəmə keə/"; cesky[i] = "péče o zákazníky"; zvuk[i] = "customer-care";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1387; i++; id[i] = 1514; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "director"; fonet[i] = "/daɪˈrektə/"; cesky[i] = "ředitel"; zvuk[i] = "director";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1388; i++; id[i] = 1515; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "employee"; fonet[i] = "/ɪmˈplɔɪiː/"; cesky[i] = "zaměstnanec"; zvuk[i] = "employee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1389; i++; id[i] = 1516; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "executive assistant"; fonet[i] = "/ɪɡˈzekjətɪv əˈsɪstənt/"; cesky[i] = "výkonný asistent"; zvuk[i] = "executive-assistant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1390; i++; id[i] = 1517; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "guest"; fonet[i] = "/ɡest/"; cesky[i] = "host"; zvuk[i] = "guest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1391; i++; id[i] = 1518; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "human resources"; fonet[i] = "/ˌhjuːmən rɪˈzɔːsɪz/"; cesky[i] = "lidské zdroje"; zvuk[i] = "human-resources";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1392; i++; id[i] = 1519; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "chief business officer"; fonet[i] = "/ˌtʃiːf ˈbɪznɪs ˈɒfɪsər/"; cesky[i] = "Obchodní ředitel"; zvuk[i] = "chief-business-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1393; i++; id[i] = 1520; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "chief executive officer"; fonet[i] = "/ˌtʃiːf ɪɡˌzekjʊtɪv ˈɒfɪsər/"; cesky[i] = "Výkonný ředitel"; zvuk[i] = "chief-executive-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1394; i++; id[i] = 1521; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "chief financial officer"; fonet[i] = "/ˌtʃiːf faɪˈnænʃəl ˈɒfɪsər/"; cesky[i] = "Finanční ředitel"; zvuk[i] = "chief-financial-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1395; i++; id[i] = 1522; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "chief information officer"; fonet[i] = "/ˌtʃiːf ˌɪnfəˈmeɪʃən ˈɒfɪsər/"; cesky[i] = "Ředitel informačních systémů"; zvuk[i] = "chief-information-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1396; i++; id[i] = 1523; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "chief operations officer"; fonet[i] = "/ˌtʃiːf ˌɒpərˈeɪʃənz ˈɒfɪsər/"; cesky[i] = "Provozní ředitel"; zvuk[i] = "chief-operations-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1397; i++; id[i] = 1524; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "chief technology officer"; fonet[i] = "/ˌtʃiːf tekˈnɒləʒi ˈɒfɪsər/"; cesky[i] = "Technický ředitel"; zvuk[i] = "chief-technology-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1398; i++; id[i] = 1525; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "idea"; fonet[i] = "/aɪˈdɪə/"; cesky[i] = "nápad"; zvuk[i] = "idea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1399; i++; id[i] = 1526; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "manager"; fonet[i] = "/ˈmænɪdʒər/"; cesky[i] = "manažer"; zvuk[i] = "manager";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1400; i++; id[i] = 1527; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "meeting"; fonet[i] = "/ˈmiːtɪŋ/"; cesky[i] = "jednání"; zvuk[i] = "meeting";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1401; i++; id[i] = 1528; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "minute taker"; fonet[i] = "/ˈmɪnɪt ˈteɪkə/"; cesky[i] = "zapisovatel"; zvuk[i] = "minute-taker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1402; i++; id[i] = 1529; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "minutes"; fonet[i] = "/ˈmɪnəts/"; cesky[i] = "poznámky"; zvuk[i] = "minutes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1403; i++; id[i] = 1530; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "public relations"; fonet[i] = "/ˌpʌblɪk rɪˈleɪʃənz/"; cesky[i] = "vztahy s veřejností"; zvuk[i] = "public-relations";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1404; i++; id[i] = 1531; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "sales"; fonet[i] = "/seɪlz/"; cesky[i] = "obchod"; zvuk[i] = "sales";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1405; i++; id[i] = 1532; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "team leader"; fonet[i] = "/tiːm ˈliːdə/"; cesky[i] = "týmový vedoucí"; zvuk[i] = "team-leader";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1406; i++; id[i] = 1533; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "type"; fonet[i] = "/taɪp/"; cesky[i] = "typ"; zvuk[i] = "type";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1407; i++; id[i] = 1534; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "vote"; fonet[i] = "/vəʊt/"; cesky[i] = "hlasovat"; zvuk[i] = "vote";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1408; i++; id[i] = 1535; xx = 0; idKurz[i] = 17; idLekce[i] = 52; ang[i] = "wrap up the meeting"; fonet[i] = "/ræp ʌp ðə ˈmiːtɪŋ/"; cesky[i] = "ukončit meeting"; zvuk[i] = "wrap-up-the-meeting";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1409; i++; id[i] = 1536; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "answer"; fonet[i] = "/ˈɑːnsə/"; cesky[i] = "odpověď"; zvuk[i] = "answer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1410; i++; id[i] = 1537; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "ask"; fonet[i] = "/ɑːsk/"; cesky[i] = "zeptat se"; zvuk[i] = "ask";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1411; i++; id[i] = 1538; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "communication"; fonet[i] = "/kəˌmjuːnɪˈkeɪʃən/"; cesky[i] = "komunikace"; zvuk[i] = "communication";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1412; i++; id[i] = 1539; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "formal"; fonet[i] = "/ˈfɔːməl/"; cesky[i] = "formální"; zvuk[i] = "formal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1413; i++; id[i] = 1540; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "good afternoon"; fonet[i] = "/ˌɡʊd ˌɑːftəˈnuːn/"; cesky[i] = "dobré odpoledne"; zvuk[i] = "good-afternoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1414; i++; id[i] = 1541; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "good evening"; fonet[i] = "/ˌɡʊd ˈiːvnɪŋ/"; cesky[i] = "dobrý večer"; zvuk[i] = "good-evening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1415; i++; id[i] = 1542; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "good morning"; fonet[i] = "/ˌɡʊd ˈmɔːnɪŋ/"; cesky[i] = "dobré ráno"; zvuk[i] = "good-morning";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1416; i++; id[i] = 1543; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "goodbye"; fonet[i] = "/ɡʊdˈbaɪ/"; cesky[i] = "nashledanou"; zvuk[i] = "goodbye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1417; i++; id[i] = 1544; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "greetings"; fonet[i] = "/ˈɡriːtɪŋz/"; cesky[i] = "pozdravení"; zvuk[i] = "greetings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1418; i++; id[i] = 1545; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "hear"; fonet[i] = "/hɪə/"; cesky[i] = "slyšet"; zvuk[i] = "hear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1419; i++; id[i] = 1546; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "job"; fonet[i] = "/dʒɒb/"; cesky[i] = "práce"; zvuk[i] = "job";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1420; i++; id[i] = 1547; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "job vacancy"; fonet[i] = "/dʒɒb ˈveɪkənsi/"; cesky[i] = "volné pracovní místo"; zvuk[i] = "job-vacancy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1421; i++; id[i] = 1548; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "listen"; fonet[i] = "/ˈlɪsən/"; cesky[i] = "poslouchat"; zvuk[i] = "listen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1422; i++; id[i] = 1549; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "miss"; fonet[i] = "/mɪs/"; cesky[i] = "slečna (zkratka)"; zvuk[i] = "miss";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1423; i++; id[i] = 1550; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "mister"; fonet[i] = "/ˈmɪstə/"; cesky[i] = "muž"; zvuk[i] = "mister";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1424; i++; id[i] = 1551; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "Mrs"; fonet[i] = "/ˈmɪsɪz/"; cesky[i] = "vdaná žena (zkratka)"; zvuk[i] = "Mrs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1425; i++; id[i] = 1552; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "Ms"; fonet[i] = "/mɪz/"; cesky[i] = "žena (nevíme stav - zkratka)"; zvuk[i] = "Ms";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1426; i++; id[i] = 1553; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "oral"; fonet[i] = "/ˈɔːrəl/"; cesky[i] = "ústní"; zvuk[i] = "oral";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1427; i++; id[i] = 1554; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "write"; fonet[i] = "/raɪt/"; cesky[i] = "psát"; zvuk[i] = "write";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1428; i++; id[i] = 1555; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "question"; fonet[i] = "/ˈkwestʃən/"; cesky[i] = "otázka"; zvuk[i] = "question";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1429; i++; id[i] = 1556; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "read"; fonet[i] = "/riːd/"; cesky[i] = "číst"; zvuk[i] = "read";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1430; i++; id[i] = 1557; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "saying goodbye"; fonet[i] = "/ˈseɪɪŋ ɡʊdˈbaɪ/"; cesky[i] = "rozloučení"; zvuk[i] = "saying-goodbye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1431; i++; id[i] = 1558; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "see"; fonet[i] = "/siː/"; cesky[i] = "vidět"; zvuk[i] = "see";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1432; i++; id[i] = 1559; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "titles"; fonet[i] = "/ˈtaɪtəlz/"; cesky[i] = "oslovení"; zvuk[i] = "titles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1433; i++; id[i] = 1560; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "website"; fonet[i] = "/ˈwebsaɪt/"; cesky[i] = "internetová stránka"; zvuk[i] = "website";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1434; i++; id[i] = 1561; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "yours faithfully"; fonet[i] = "/jɔːz ˈfeɪθfəli/"; cesky[i] = "s úctou (neznámý adresát)"; zvuk[i] = "yours-faithfully";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1435; i++; id[i] = 1562; xx = 0; idKurz[i] = 17; idLekce[i] = 53; ang[i] = "yours sincerely"; fonet[i] = "/jɔːz sɪnˈsɪəli/"; cesky[i] = "s úctou (známý adresát)"; zvuk[i] = "yours-sincerely";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1436; i++; id[i] = 1563; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "a lot"; fonet[i] = "/ə lɒt/"; cesky[i] = "hodně"; zvuk[i] = "a-lot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1437; i++; id[i] = 1564; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "asap"; fonet[i] = "/ˌeɪ es eɪˈpiː/"; cesky[i] = "co nejdříve (zkratka)"; zvuk[i] = "asap";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1438; i++; id[i] = 1565; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "brb"; fonet[i] = "/bi: a: bi:/"; cesky[i] = "budu hned zpět (zkratka)"; zvuk[i] = "brb";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1439; i++; id[i] = 1566; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "btw"; fonet[i] = "/biː tiː ˈdʌbljuː/"; cesky[i] = "mimochodem (zkratka)"; zvuk[i] = "btw";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1440; i++; id[i] = 1567; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "bye"; fonet[i] = "/baɪ/"; cesky[i] = "ahoj (rozloučení)"; zvuk[i] = "bye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1441; i++; id[i] = 1568; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "dear"; fonet[i] = "/dɪə/"; cesky[i] = "milá/ý"; zvuk[i] = "dear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1442; i++; id[i] = 1569; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "e.g."; fonet[i] = "/iːˈdʒiː/"; cesky[i] = "například (zkratka)"; zvuk[i] = "e.g.";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1443; i++; id[i] = 1570; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "etc."; fonet[i] = "/ɪt ˈsɛtrə/"; cesky[i] = "a tak dále (zkratka)"; zvuk[i] = "etc.";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1444; i++; id[i] = 1571; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "fyi"; fonet[i] = "/ef waɪ aɪ/"; cesky[i] = "pro vaši informaci (zkratka)"; zvuk[i] = "fyi";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1445; i++; id[i] = 1572; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "hello"; fonet[i] = "/heˈləʊ/"; cesky[i] = "ahoj (pozdravení)"; zvuk[i] = "hello";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1446; i++; id[i] = 1573; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "hey"; fonet[i] = "/heɪ/"; cesky[i] = "čus (pozdravení)"; zvuk[i] = "hey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1447; i++; id[i] = 1574; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "hi"; fonet[i] = "/haɪ/"; cesky[i] = "čau (pozdravení)"; zvuk[i] = "hi";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1448; i++; id[i] = 1575; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "how are you"; fonet[i] = "/haʊ ɑː juː/"; cesky[i] = "jak se máš"; zvuk[i] = "how-are-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1449; i++; id[i] = 1576; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "how is it going"; fonet[i] = "/haʊ ɪz ɪt ˈduːɪŋ/"; cesky[i] = "jak to jde"; zvuk[i] = "how-is-it-going";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1450; i++; id[i] = 1577; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "i.e."; fonet[i] = "/ˌaɪ ˈiː/"; cesky[i] = "to je (zkratka)"; zvuk[i] = "i.e.";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1451; i++; id[i] = 1578; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "idk"; fonet[i] = "/aɪ diː keɪ/"; cesky[i] = "nevím"; zvuk[i] = "idk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1452; i++; id[i] = 1579; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "informal"; fonet[i] = "/ɪnˈfɔːməl/"; cesky[i] = "neformální"; zvuk[i] = "informal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1453; i++; id[i] = 1580; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "later"; fonet[i] = "/ˈleɪtə/"; cesky[i] = "později"; zvuk[i] = "later";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1454; i++; id[i] = 1581; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "rsvp"; fonet[i] = "/ˌɑː res viːˈpiː/"; cesky[i] = "odpovězte prosím (zkratka)"; zvuk[i] = "rsvp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1455; i++; id[i] = 1582; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "see you later"; fonet[i] = "/siː juː ˈleɪtə/"; cesky[i] = "uvidíme se později"; zvuk[i] = "see-you-later";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1456; i++; id[i] = 1583; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "tbh"; fonet[i] = "/tiː biː eɪʧ/"; cesky[i] = "abych byl/a upřímný/á (zkratka)"; zvuk[i] = "tbh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1457; i++; id[i] = 1584; xx = 0; idKurz[i] = 17; idLekce[i] = 54; ang[i] = "thanks"; fonet[i] = "/θæŋks/"; cesky[i] = "děkuji (zkráceně)"; zvuk[i] = "thanks";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1458; i++; id[i] = 1345; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "about"; fonet[i] = "/əˈbaʊt/"; cesky[i] = "o (kom, čem)"; zvuk[i] = "about";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1459; i++; id[i] = 1346; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "afternoon"; fonet[i] = "/ˌɑːftəˈnuːn/"; cesky[i] = "odpoledne"; zvuk[i] = "afternoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1460; i++; id[i] = 1347; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "beer"; fonet[i] = "/bɪər/"; cesky[i] = "pivo"; zvuk[i] = "beer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1461; i++; id[i] = 1348; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "bye"; fonet[i] = "/baɪ/"; cesky[i] = "ahoj, čau"; zvuk[i] = "bye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1462; i++; id[i] = 1349; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "cook"; fonet[i] = "/kʊk/"; cesky[i] = "vařit"; zvuk[i] = "cook";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1463; i++; id[i] = 1350; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "cooking"; fonet[i] = "/ˈkʊkɪŋ/"; cesky[i] = "vaření"; zvuk[i] = "cooking";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1464; i++; id[i] = 1351; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "the Czech Republic"; fonet[i] = "/ˌtʃek rɪˈpʌblɪk/"; cesky[i] = "Česká republika"; zvuk[i] = "czech-republic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1465; i++; id[i] = 1352; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "do"; fonet[i] = "/du:/"; cesky[i] = "dělat"; zvuk[i] = "do";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1466; i++; id[i] = 1353; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "drink"; fonet[i] = "/drɪŋk/"; cesky[i] = "pít"; zvuk[i] = "drink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1467; i++; id[i] = 1354; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "drinking"; fonet[i] = "/ˈdrɪŋkɪŋ/"; cesky[i] = "pití"; zvuk[i] = "drinking";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1468; i++; id[i] = 1355; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "England"; fonet[i] = "/ˈɪŋɡlənd/"; cesky[i] = "Anglie"; zvuk[i] = "england";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1469; i++; id[i] = 1356; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "Angličan"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1470; i++; id[i] = 1357; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "enjoy"; fonet[i] = "/ɪnˈdʒɔɪ/"; cesky[i] = "užívat si"; zvuk[i] = "enjoy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1471; i++; id[i] = 1358; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "evening"; fonet[i] = "/ˈiːvnɪŋ/"; cesky[i] = "večer"; zvuk[i] = "evening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1472; i++; id[i] = 1359; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "fine"; fonet[i] = "/faɪn/"; cesky[i] = "fajn"; zvuk[i] = "fine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1473; i++; id[i] = 1360; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "free"; fonet[i] = "/friː/"; cesky[i] = "volný"; zvuk[i] = "free";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1474; i++; id[i] = 1361; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "from"; fonet[i] = "/frɒm/"; cesky[i] = "z"; zvuk[i] = "from";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1475; i++; id[i] = 1362; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "go"; fonet[i] = "/ɡəʊ/"; cesky[i] = "jít"; zvuk[i] = "go";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1476; i++; id[i] = 1363; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "good"; fonet[i] = "/ɡʊd/"; cesky[i] = "dobrý, dobře"; zvuk[i] = "good";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1477; i++; id[i] = 1364; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "goodbye"; fonet[i] = "/ɡʊdˈbaɪ/"; cesky[i] = "na shledanou"; zvuk[i] = "goodbye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1478; i++; id[i] = 1365; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "great"; fonet[i] = "/ɡreɪt/"; cesky[i] = "skvělý, skvěle"; zvuk[i] = "great";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1479; i++; id[i] = 1366; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "guitar"; fonet[i] = "/ɡɪˈtɑːr/"; cesky[i] = "kytara"; zvuk[i] = "guitar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1480; i++; id[i] = 1367; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "have to"; fonet[i] = "/hæv tuː/"; cesky[i] = "muset"; zvuk[i] = "have-to";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1481; i++; id[i] = 1368; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "hello"; fonet[i] = "/helˈəʊ/"; cesky[i] = "ahoj"; zvuk[i] = "hello";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1482; i++; id[i] = 1369; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "hi"; fonet[i] = "/haɪ/"; cesky[i] = "čau"; zvuk[i] = "hi";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1483; i++; id[i] = 1370; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "how"; fonet[i] = "/haʊ/"; cesky[i] = "jak, jaký"; zvuk[i] = "how";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1484; i++; id[i] = 1371; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "in"; fonet[i] = "/ɪn/"; cesky[i] = "v"; zvuk[i] = "in";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1485; i++; id[i] = 1372; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "late"; fonet[i] = "/leɪt/"; cesky[i] = "pozdě"; zvuk[i] = "late";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1486; i++; id[i] = 1373; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "later"; fonet[i] = "/ˈleɪtər/"; cesky[i] = "později"; zvuk[i] = "later";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1487; i++; id[i] = 1374; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "like"; fonet[i] = "/laɪk/"; cesky[i] = "mít rád"; zvuk[i] = "like";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1488; i++; id[i] = 1375; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "listen"; fonet[i] = "/ˈlɪsən/"; cesky[i] = "poslouchat"; zvuk[i] = "listen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1489; i++; id[i] = 1376; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "listening"; fonet[i] = "/ˈlɪsnɪŋ/"; cesky[i] = "poslouchání"; zvuk[i] = "listening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1490; i++; id[i] = 1377; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "meet"; fonet[i] = "/miːt/"; cesky[i] = "setkat se"; zvuk[i] = "meet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1491; i++; id[i] = 1378; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "morning"; fonet[i] = "/ˈmɔːnɪŋ/"; cesky[i] = "ráno"; zvuk[i] = "morning";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1492; i++; id[i] = 1379; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "music"; fonet[i] = "/ˈmjuːzɪk/"; cesky[i] = "hudba"; zvuk[i] = "music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1493; i++; id[i] = 1380; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "my"; fonet[i] = "/maɪ/"; cesky[i] = "moje"; zvuk[i] = "my";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1494; i++; id[i] = 1381; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "name"; fonet[i] = "/neɪm/"; cesky[i] = "jméno"; zvuk[i] = "name";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1495; i++; id[i] = 1382; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "nice"; fonet[i] = "/naɪs/"; cesky[i] = "pěkný, pěkně"; zvuk[i] = "nice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1496; i++; id[i] = 1383; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "night"; fonet[i] = "/naɪt/"; cesky[i] = "noc"; zvuk[i] = "night";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1497; i++; id[i] = 1384; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "now"; fonet[i] = "/naʊ/"; cesky[i] = "teď"; zvuk[i] = "now";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1498; i++; id[i] = 1385; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "old"; fonet[i] = "/əʊld/"; cesky[i] = "starý"; zvuk[i] = "old";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1499; i++; id[i] = 1386; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1500; i++; id[i] = 1387; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "playing"; fonet[i] = "/ˈpleɪɪŋ/"; cesky[i] = "hraní"; zvuk[i] = "playing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1501; i++; id[i] = 1388; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "read"; fonet[i] = "/riːd/"; cesky[i] = "číst"; zvuk[i] = "read";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1502; i++; id[i] = 1389; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "reading"; fonet[i] = "/ˈriːdɪŋ/"; cesky[i] = "čtení"; zvuk[i] = "reading";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1503; i++; id[i] = 1390; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "see"; fonet[i] = "/siː/"; cesky[i] = "vidět"; zvuk[i] = "see";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1504; i++; id[i] = 1391; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "shop"; fonet[i] = "/ʃɒp/"; cesky[i] = "nakupovat"; zvuk[i] = "shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1505; i++; id[i] = 1392; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "shopping"; fonet[i] = "/ˈʃɒpɪŋ/"; cesky[i] = "nakupování"; zvuk[i] = "shopping";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1506; i++; id[i] = 1393; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "tennis"; fonet[i] = "/ˈtenɪs/"; cesky[i] = "tenis"; zvuk[i] = "tennis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1507; i++; id[i] = 1394; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "thank you"; fonet[i] = "/ˈθæŋk ˌjuː/"; cesky[i] = "děkuji"; zvuk[i] = "thank-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1508; i++; id[i] = 1395; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "today"; fonet[i] = "/təˈdeɪ/"; cesky[i] = "dnes"; zvuk[i] = "today";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1509; i++; id[i] = 1396; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "too"; fonet[i] = "/tuː/"; cesky[i] = "také"; zvuk[i] = "too";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1510; i++; id[i] = 1397; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "the United States"; fonet[i] = "/ˌjʊnaɪtɪd ˌsteɪts/"; cesky[i] = "Spojené státy"; zvuk[i] = "united-states";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1511; i++; id[i] = 1398; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "very"; fonet[i] = "/ˈveri/"; cesky[i] = "velmi"; zvuk[i] = "very";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1512; i++; id[i] = 1399; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "well"; fonet[i] = "/wel/"; cesky[i] = "dobře"; zvuk[i] = "well";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1513; i++; id[i] = 1400; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "what"; fonet[i] = "/wɒt/"; cesky[i] = "co"; zvuk[i] = "what";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1514; i++; id[i] = 1401; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "where"; fonet[i] = "/weər/"; cesky[i] = "kde"; zvuk[i] = "where";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1515; i++; id[i] = 1402; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "year"; fonet[i] = "/jɪər/"; cesky[i] = "rok"; zvuk[i] = "year";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1516; i++; id[i] = 1403; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "your"; fonet[i] = "/jɔːr/"; cesky[i] = "tvoje"; zvuk[i] = "your";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1517; i++; id[i] = 1404; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "accountant"; fonet[i] = "/əˈkaʊntənt/"; cesky[i] = "účetní"; zvuk[i] = "accountant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1518; i++; id[i] = 1405; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "actor"; fonet[i] = "/ˈæktər/"; cesky[i] = "herec"; zvuk[i] = "actor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1519; i++; id[i] = 1406; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "actress"; fonet[i] = "/ˈæktrəs/"; cesky[i] = "herečka"; zvuk[i] = "actress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1520; i++; id[i] = 1407; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "chef"; fonet[i] = "/ʃef/"; cesky[i] = "kuchař"; zvuk[i] = "chef";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1521; i++; id[i] = 1408; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "doctor"; fonet[i] = "/ˈdɒktər/"; cesky[i] = "doktor"; zvuk[i] = "doctor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1522; i++; id[i] = 1409; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "engineer"; fonet[i] = "/ˌendʒɪˈnɪər/"; cesky[i] = "technik"; zvuk[i] = "engineer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1523; i++; id[i] = 1410; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "firefighter"; fonet[i] = "/ˈfaɪəˌfaɪtər/"; cesky[i] = "hasič"; zvuk[i] = "firefighter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1524; i++; id[i] = 1411; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "flight attendant"; fonet[i] = "/ˈflaɪt əˌtendənt/"; cesky[i] = "stevard, letuška"; zvuk[i] = "flight-attendant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1525; i++; id[i] = 1412; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "journalist"; fonet[i] = "/ˈdʒɜːnəlɪst/"; cesky[i] = "novinář"; zvuk[i] = "journalist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1526; i++; id[i] = 1413; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "lawyer"; fonet[i] = "/ˈlɔɪər/"; cesky[i] = "právník"; zvuk[i] = "lawyer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1527; i++; id[i] = 1414; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "manager"; fonet[i] = "/ˈmænɪdʒər/"; cesky[i] = "manažer"; zvuk[i] = "manager";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1528; i++; id[i] = 1415; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "mechanic"; fonet[i] = "/məˈkænɪk/"; cesky[i] = "mechanik"; zvuk[i] = "mechanic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1529; i++; id[i] = 1416; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "nurse"; fonet[i] = "/nɜːs/"; cesky[i] = "zdravotní sestra"; zvuk[i] = "nurse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1530; i++; id[i] = 1417; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "photographer"; fonet[i] = "/fəˈtɒɡrəfər/"; cesky[i] = "fotograf"; zvuk[i] = "photographer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1531; i++; id[i] = 1418; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "pilot"; fonet[i] = "/ˈpaɪlət/"; cesky[i] = "pilot"; zvuk[i] = "pilot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1532; i++; id[i] = 1419; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "police officer"; fonet[i] = "/pəˈliːs ˌɒfɪsər/"; cesky[i] = "policista"; zvuk[i] = "police-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1533; i++; id[i] = 1420; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "programmer"; fonet[i] = "/ˈprəʊɡræmər/"; cesky[i] = "programátor"; zvuk[i] = "programmer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1534; i++; id[i] = 1421; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "scientist"; fonet[i] = "/ˈsaɪəntɪst/"; cesky[i] = "vědec"; zvuk[i] = "scientist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1535; i++; id[i] = 1422; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "secretary"; fonet[i] = "/ˈsekrətəri/"; cesky[i] = "sekretářka"; zvuk[i] = "secretary";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1536; i++; id[i] = 1423; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "shop assistant"; fonet[i] = "/ˈʃɒp əˌsɪstənt/"; cesky[i] = "prodavač"; zvuk[i] = "shop-assistant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1537; i++; id[i] = 1424; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "student"; fonet[i] = "/ˈstjuːdənt/"; cesky[i] = "student"; zvuk[i] = "student";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1538; i++; id[i] = 1425; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "teacher"; fonet[i] = "/ˈtiːtʃər/"; cesky[i] = "učitel"; zvuk[i] = "teacher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1539; i++; id[i] = 1426; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "travel agent"; fonet[i] = "/ˈtrævəl ˌeɪdʒənt/"; cesky[i] = "cestovní agent"; zvuk[i] = "travel-agent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1540; i++; id[i] = 1427; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "waiter"; fonet[i] = "/ˈweɪtər/"; cesky[i] = "číšník"; zvuk[i] = "waiter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1541; i++; id[i] = 1428; xx = 1; idKurz[i] = 21; idLekce[i] = 37; ang[i] = "waitress"; fonet[i] = "/ˈweɪtrəs/"; cesky[i] = "servírka"; zvuk[i] = "waitress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1542; i++; id[i] = 1429; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "achoo"; fonet[i] = "/əˈtʃuː/"; cesky[i] = "hepčík"; zvuk[i] = "achoo";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1543; i++; id[i] = 1430; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "also"; fonet[i] = "/ˈɔːlsəʊ/"; cesky[i] = "také"; zvuk[i] = "also";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1544; i++; id[i] = 1431; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "bless me"; fonet[i] = "/blɛs miː/"; cesky[i] = "na zdraví (mně)"; zvuk[i] = "bless-me";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1545; i++; id[i] = 1432; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "bless you"; fonet[i] = "/blɛs juː/"; cesky[i] = "na zdraví (tobě)"; zvuk[i] = "bless-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1546; i++; id[i] = 1433; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "bread"; fonet[i] = "/bred/"; cesky[i] = "chléb"; zvuk[i] = "bread";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1547; i++; id[i] = 1434; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "buy"; fonet[i] = "/baɪ/"; cesky[i] = "koupit"; zvuk[i] = "buy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1548; i++; id[i] = 1435; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "can"; fonet[i] = "/kæn/"; cesky[i] = "moci, umět"; zvuk[i] = "can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1549; i++; id[i] = 1436; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "can't"; fonet[i] = "/kænt/"; cesky[i] = "nemoci, neumět"; zvuk[i] = "cant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1550; i++; id[i] = 1437; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "capital"; fonet[i] = "/ˈkæpɪtəl/"; cesky[i] = "hlavní město"; zvuk[i] = "capital";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1551; i++; id[i] = 1438; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "excuse me"; fonet[i] = "/ɪksˈkjuːs miː/"; cesky[i] = "promiňte"; zvuk[i] = "excuse-me";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1552; i++; id[i] = 1439; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "hear"; fonet[i] = "/hɪər/"; cesky[i] = "slyšet"; zvuk[i] = "hear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1553; i++; id[i] = 1440; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "know"; fonet[i] = "/nəʊ/"; cesky[i] = "vědět, znát"; zvuk[i] = "know";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1554; i++; id[i] = 1441; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "live"; fonet[i] = "/lɪv/"; cesky[i] = "bydlet, žít"; zvuk[i] = "live";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1555; i++; id[i] = 1442; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "London"; fonet[i] = "/ˈlʌndən/"; cesky[i] = "Londýn"; zvuk[i] = "london";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1556; i++; id[i] = 1443; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "many"; fonet[i] = "/ˈmeni/"; cesky[i] = "hodně (počitatelné)"; zvuk[i] = "many";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1557; i++; id[i] = 1444; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "matter"; fonet[i] = "/ˈmætər/"; cesky[i] = "záležitost, věc"; zvuk[i] = "matter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1558; i++; id[i] = 1445; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "much"; fonet[i] = "/mʌtʃ/"; cesky[i] = "hodně (nepočitatelné)"; zvuk[i] = "much";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1559; i++; id[i] = 1446; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "of course"; fonet[i] = "/ɒv kɔːs/"; cesky[i] = "samozřejmě"; zvuk[i] = "of-course";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1560; i++; id[i] = 1447; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "pardon"; fonet[i] = "/ˈpɑːdən/"; cesky[i] = "pardon"; zvuk[i] = "pardon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1561; i++; id[i] = 1448; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "person"; fonet[i] = "/ˈpɜːsən/"; cesky[i] = "člověk"; zvuk[i] = "person";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1562; i++; id[i] = 1449; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "people"; fonet[i] = "/ˈpiːpəl/"; cesky[i] = "lidé"; zvuk[i] = "people";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1563; i++; id[i] = 1450; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "please"; fonet[i] = "/pliːz/"; cesky[i] = "prosím"; zvuk[i] = "please";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1564; i++; id[i] = 1451; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "problem"; fonet[i] = "/ˈprɒbləm/"; cesky[i] = "problém"; zvuk[i] = "problem";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1565; i++; id[i] = 1452; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "say"; fonet[i] = "/seɪ/"; cesky[i] = "říct"; zvuk[i] = "say";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1566; i++; id[i] = 1453; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "said"; fonet[i] = "/sed"; cesky[i] = "řekl/a"; zvuk[i] = "said";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1567; i++; id[i] = 1454; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "some"; fonet[i] = "/sʌm/"; cesky[i] = "nějaký"; zvuk[i] = "some";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1568; i++; id[i] = 1455; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "sorry"; fonet[i] = "/ˈsɒri/"; cesky[i] = "promiňte"; zvuk[i] = "sorry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1569; i++; id[i] = 1456; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "tell"; fonet[i] = "/tel/"; cesky[i] = "povědět"; zvuk[i] = "tell";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1570; i++; id[i] = 1457; xx = 1; idKurz[i] = 21; idLekce[i] = 38; ang[i] = "welcome"; fonet[i] = "/ˈwelkəm/"; cesky[i] = "vítat"; zvuk[i] = "welcome";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1571; i++; id[i] = 1585; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "always"; fonet[i] = "/ˈɔːlweɪz/"; cesky[i] = "vždy"; zvuk[i] = "always";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1572; i++; id[i] = 1586; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "books"; fonet[i] = "/bʊks/"; cesky[i] = "knihy"; zvuk[i] = "books";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1573; i++; id[i] = 1587; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "buy"; fonet[i] = "/baɪ/"; cesky[i] = "koupit"; zvuk[i] = "buy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1574; i++; id[i] = 1588; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "chocolate"; fonet[i] = "/ˈtʃɒklət/"; cesky[i] = "čokoláda"; zvuk[i] = "chocolate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1575; i++; id[i] = 1589; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "day"; fonet[i] = "/deɪ/"; cesky[i] = "den"; zvuk[i] = "day";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1576; i++; id[i] = 1590; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "drink"; fonet[i] = "/drɪŋk/"; cesky[i] = "pít"; zvuk[i] = "drink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1577; i++; id[i] = 1591; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "eat"; fonet[i] = "/iːt/"; cesky[i] = "jíst"; zvuk[i] = "eat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1578; i++; id[i] = 1592; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "angličtina"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1579; i++; id[i] = 1593; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "every"; fonet[i] = "/ˈevri/"; cesky[i] = "každý"; zvuk[i] = "every";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1580; i++; id[i] = 1594; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "every day"; fonet[i] = "/ˈevri deɪ/"; cesky[i] = "každý den"; zvuk[i] = "every-day";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1581; i++; id[i] = 1595; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "food"; fonet[i] = "/fuːd/"; cesky[i] = "jídlo"; zvuk[i] = "food";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1582; i++; id[i] = 1596; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1583; i++; id[i] = 1597; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1584; i++; id[i] = 1598; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "is"; fonet[i] = "/ɪz/"; cesky[i] = "je (on, ona, ono)"; zvuk[i] = "is";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1585; i++; id[i] = 1599; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "it"; fonet[i] = "/ɪt/"; cesky[i] = "to, ono"; zvuk[i] = "it";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1586; i++; id[i] = 1600; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "like"; fonet[i] = "/laɪk/"; cesky[i] = "mít rád"; zvuk[i] = "like";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1587; i++; id[i] = 1601; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "never"; fonet[i] = "/ˈnevə/"; cesky[i] = "nikdy"; zvuk[i] = "never";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1588; i++; id[i] = 1602; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "often"; fonet[i] = "/ˈɒfn/"; cesky[i] = "často"; zvuk[i] = "often";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1589; i++; id[i] = 1603; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1590; i++; id[i] = 1604; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "positive"; fonet[i] = "/ˈpɒzətɪv/"; cesky[i] = "kladný, pozitivní"; zvuk[i] = "positive";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1591; i++; id[i] = 1605; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "read"; fonet[i] = "/riːd/"; cesky[i] = "číst"; zvuk[i] = "read";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1592; i++; id[i] = 1606; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "sentence"; fonet[i] = "/ˈsentəns/"; cesky[i] = "věta"; zvuk[i] = "sentence";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1593; i++; id[i] = 1607; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1594; i++; id[i] = 1608; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "sometimes"; fonet[i] = "/ˈsʌmtaɪmz/"; cesky[i] = "občas"; zvuk[i] = "sometimes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1595; i++; id[i] = 1609; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "study"; fonet[i] = "/ˈstʌdi/"; cesky[i] = "studovat"; zvuk[i] = "study";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1596; i++; id[i] = 1610; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "tennis"; fonet[i] = "/ˈtenɪs/"; cesky[i] = "tenis"; zvuk[i] = "tennis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1597; i++; id[i] = 1611; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "they"; fonet[i] = "/ðeɪ/"; cesky[i] = "oni, ony"; zvuk[i] = "they";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1598; i++; id[i] = 1612; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "TV"; fonet[i] = "/ˌtiːˈviː/"; cesky[i] = "televize"; zvuk[i] = "tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1599; i++; id[i] = 1613; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "usually"; fonet[i] = "/ˈjuːʒuəli/"; cesky[i] = "obvykle"; zvuk[i] = "usually";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1600; i++; id[i] = 1614; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "watch"; fonet[i] = "/wɒtʃ/"; cesky[i] = "dívat se"; zvuk[i] = "watch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1601; i++; id[i] = 1615; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "water"; fonet[i] = "/ˈwɔːtə/"; cesky[i] = "voda"; zvuk[i] = "water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1602; i++; id[i] = 1616; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "we"; fonet[i] = "/wiː/"; cesky[i] = "my"; zvuk[i] = "we";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1603; i++; id[i] = 1617; xx = 0; idKurz[i] = 24; idLekce[i] = 39; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1604; i++; id[i] = 1618; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "am"; fonet[i] = "/æm/"; cesky[i] = "jsem"; zvuk[i] = "am";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1605; i++; id[i] = 1619; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "are"; fonet[i] = "/ɑː/"; cesky[i] = "jsou, jsi, jste"; zvuk[i] = "are";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1606; i++; id[i] = 1620; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "bad"; fonet[i] = "/bæd/"; cesky[i] = "špatný"; zvuk[i] = "bad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1607; i++; id[i] = 1621; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "be"; fonet[i] = "/biː/"; cesky[i] = "být"; zvuk[i] = "be";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1608; i++; id[i] = 1622; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "big"; fonet[i] = "/bɪɡ/"; cesky[i] = "veliký"; zvuk[i] = "big";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1609; i++; id[i] = 1623; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "Czech"; fonet[i] = "/tʃek/"; cesky[i] = "Čech, čeština"; zvuk[i] = "czech";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1610; i++; id[i] = 1624; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "good"; fonet[i] = "/ɡʊd/"; cesky[i] = "dobrý"; zvuk[i] = "good";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1611; i++; id[i] = 1625; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1612; i++; id[i] = 1626; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1613; i++; id[i] = 1627; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "is"; fonet[i] = "/ɪz/"; cesky[i] = "je (on, ona, ono)"; zvuk[i] = "is";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1614; i++; id[i] = 1628; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "it"; fonet[i] = "/ɪt/"; cesky[i] = "to, ono"; zvuk[i] = "it";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1615; i++; id[i] = 1629; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1616; i++; id[i] = 1630; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "small"; fonet[i] = "/smɔːl/"; cesky[i] = "malý"; zvuk[i] = "small";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1617; i++; id[i] = 1631; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "they"; fonet[i] = "/ðeɪ/"; cesky[i] = "oni, ony"; zvuk[i] = "they";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1618; i++; id[i] = 1632; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "we"; fonet[i] = "/wiː/"; cesky[i] = "my"; zvuk[i] = "we";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1619; i++; id[i] = 1633; xx = 0; idKurz[i] = 24; idLekce[i] = 40; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1620; i++; id[i] = 1634; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "am"; fonet[i] = "/æm/"; cesky[i] = "jsem"; zvuk[i] = "am";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1621; i++; id[i] = 1635; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "are"; fonet[i] = "/ɑː/"; cesky[i] = "jsou, jsi, jste"; zvuk[i] = "are";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1622; i++; id[i] = 1636; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "be"; fonet[i] = "/biː/"; cesky[i] = "být"; zvuk[i] = "be";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1623; i++; id[i] = 1637; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "big"; fonet[i] = "/bɪɡ/"; cesky[i] = "veliký"; zvuk[i] = "big";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1624; i++; id[i] = 1638; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "British"; fonet[i] = "/ˈbrɪtɪʃ/"; cesky[i] = "Brit, Britka"; zvuk[i] = "british";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1625; i++; id[i] = 1639; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "Czech"; fonet[i] = "/tʃek/"; cesky[i] = "Čech, čeština"; zvuk[i] = "czech";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1626; i++; id[i] = 1640; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1627; i++; id[i] = 1641; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1628; i++; id[i] = 1642; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "is"; fonet[i] = "/ɪz/"; cesky[i] = "je (on, ona, ono)"; zvuk[i] = "is";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1629; i++; id[i] = 1643; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "it"; fonet[i] = "/ɪt/"; cesky[i] = "to, ono"; zvuk[i] = "it";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1630; i++; id[i] = 1644; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "new"; fonet[i] = "/njuː/"; cesky[i] = "nový"; zvuk[i] = "new";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1631; i++; id[i] = 1645; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "no"; fonet[i] = "/nəʊ/"; cesky[i] = "ne"; zvuk[i] = "no";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1632; i++; id[i] = 1646; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "not"; fonet[i] = "/nɒt/"; cesky[i] = "ne (tvoření záporu)"; zvuk[i] = "not";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1633; i++; id[i] = 1647; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "old"; fonet[i] = "/əʊld/"; cesky[i] = "starý"; zvuk[i] = "old";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1634; i++; id[i] = 1648; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1635; i++; id[i] = 1649; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "they"; fonet[i] = "/ðeɪ/"; cesky[i] = "oni, ony"; zvuk[i] = "they";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1636; i++; id[i] = 1650; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "we"; fonet[i] = "/wiː/"; cesky[i] = "my"; zvuk[i] = "we";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1637; i++; id[i] = 1651; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "yes"; fonet[i] = "/jes/"; cesky[i] = "ano"; zvuk[i] = "yes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1638; i++; id[i] = 1652; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1639; i++; id[i] = 1653; xx = 0; idKurz[i] = 24; idLekce[i] = 41; ang[i] = "young"; fonet[i] = "/jʌŋ/"; cesky[i] = "mladý"; zvuk[i] = "young";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1640; i++; id[i] = 1654; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "am"; fonet[i] = "/æm/"; cesky[i] = "jsem"; zvuk[i] = "am";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1641; i++; id[i] = 1655; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "are"; fonet[i] = "/ɑː/"; cesky[i] = "jsou, jsi, jste"; zvuk[i] = "are";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1642; i++; id[i] = 1656; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "be"; fonet[i] = "/biː/"; cesky[i] = "být"; zvuk[i] = "be";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1643; i++; id[i] = 1657; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "big"; fonet[i] = "/bɪɡ/"; cesky[i] = "veliký"; zvuk[i] = "big";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1644; i++; id[i] = 1658; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "Czech"; fonet[i] = "/tʃek/"; cesky[i] = "Čech, čeština"; zvuk[i] = "czech";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1645; i++; id[i] = 1659; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "happy"; fonet[i] = "/ˈhæpi/"; cesky[i] = "šťastný, veselý"; zvuk[i] = "happy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1646; i++; id[i] = 1660; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1647; i++; id[i] = 1661; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1648; i++; id[i] = 1662; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "is"; fonet[i] = "/ɪz/"; cesky[i] = "je (on, ona, ono)"; zvuk[i] = "is";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1649; i++; id[i] = 1663; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "it"; fonet[i] = "/ɪt/"; cesky[i] = "to, ono"; zvuk[i] = "it";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1650; i++; id[i] = 1664; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "no"; fonet[i] = "/nəʊ/"; cesky[i] = "ne"; zvuk[i] = "no";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1651; i++; id[i] = 1665; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "not"; fonet[i] = "/nɒt/"; cesky[i] = "ne (tvoření záporu)"; zvuk[i] = "not";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1652; i++; id[i] = 1666; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "sad"; fonet[i] = "/sæd/"; cesky[i] = "smutný"; zvuk[i] = "sad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1653; i++; id[i] = 1667; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1654; i++; id[i] = 1668; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "they"; fonet[i] = "/ðeɪ/"; cesky[i] = "oni, ony"; zvuk[i] = "they";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1655; i++; id[i] = 1669; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "we"; fonet[i] = "/wiː/"; cesky[i] = "my"; zvuk[i] = "we";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1656; i++; id[i] = 1670; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "yes"; fonet[i] = "/jes/"; cesky[i] = "ano"; zvuk[i] = "yes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1657; i++; id[i] = 1671; xx = 0; idKurz[i] = 24; idLekce[i] = 42; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1658; i++; id[i] = 1672; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "chocolate"; fonet[i] = "/ˈtʃɒklət/"; cesky[i] = "čokoláda"; zvuk[i] = "chocolate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1659; i++; id[i] = 1673; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "coffee"; fonet[i] = "/ˈkɒfi/"; cesky[i] = "káva"; zvuk[i] = "coffee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1660; i++; id[i] = 1674; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "day"; fonet[i] = "/deɪ/"; cesky[i] = "den"; zvuk[i] = "day";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1661; i++; id[i] = 1675; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "do"; fonet[i] = "/duː/"; cesky[i] = "dělat"; zvuk[i] = "do";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1662; i++; id[i] = 1676; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "does"; fonet[i] = "/dʌz/"; cesky[i] = "dělá (on, ona, to/ono)"; zvuk[i] = "does";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1663; i++; id[i] = 1677; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "every"; fonet[i] = "/ˈevri/"; cesky[i] = "každý"; zvuk[i] = "every";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1664; i++; id[i] = 1678; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1665; i++; id[i] = 1679; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "like"; fonet[i] = "/laɪk/"; cesky[i] = "mít rád"; zvuk[i] = "like";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1666; i++; id[i] = 1680; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "make"; fonet[i] = "/meɪk/"; cesky[i] = "dělat (vytvářet)"; zvuk[i] = "make";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1667; i++; id[i] = 1681; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "negative"; fonet[i] = "/ˈneɡətɪv/"; cesky[i] = "záporný, negativní"; zvuk[i] = "negative";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1668; i++; id[i] = 1682; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "not"; fonet[i] = "/nɒt/"; cesky[i] = "ne (tvoření záporu)"; zvuk[i] = "not";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1669; i++; id[i] = 1683; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1670; i++; id[i] = 1684; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "sentence"; fonet[i] = "/ˈsentəns/"; cesky[i] = "věta"; zvuk[i] = "sentence";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1671; i++; id[i] = 1685; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1672; i++; id[i] = 1686; xx = 0; idKurz[i] = 24; idLekce[i] = 43; ang[i] = "tennis"; fonet[i] = "/ˈtenɪs/"; cesky[i] = "tenis"; zvuk[i] = "tennis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1673; i++; id[i] = 1687; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "chocolate"; fonet[i] = "/ˈtʃɒklət/"; cesky[i] = "čokoláda"; zvuk[i] = "chocolate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1674; i++; id[i] = 1688; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "cook"; fonet[i] = "/kʊk/"; cesky[i] = "varřit"; zvuk[i] = "cook";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1675; i++; id[i] = 1689; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "dinner"; fonet[i] = "/ˈdɪnə/"; cesky[i] = "večeře"; zvuk[i] = "dinner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1676; i++; id[i] = 1690; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "do"; fonet[i] = "/duː/"; cesky[i] = "dělat"; zvuk[i] = "do";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1677; i++; id[i] = 1691; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "does"; fonet[i] = "/dʌz/"; cesky[i] = "dělá (on, ona, to/ono)"; zvuk[i] = "does";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1678; i++; id[i] = 1692; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "have"; fonet[i] = "/hæv/"; cesky[i] = "mít"; zvuk[i] = "have";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1679; i++; id[i] = 1693; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1680; i++; id[i] = 1694; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "like"; fonet[i] = "/laɪk/"; cesky[i] = "mít rád"; zvuk[i] = "like";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1681; i++; id[i] = 1695; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "question"; fonet[i] = "/ˈkwestʃən/"; cesky[i] = "otázka"; zvuk[i] = "question";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1682; i++; id[i] = 1696; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "sentence"; fonet[i] = "/ˈsentəns/"; cesky[i] = "věta"; zvuk[i] = "sentence";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1683; i++; id[i] = 1697; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "tea"; fonet[i] = "/tiː/"; cesky[i] = "čaj"; zvuk[i] = "tea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1684; i++; id[i] = 1698; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "time"; fonet[i] = "/taɪm/"; cesky[i] = "čas"; zvuk[i] = "time";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1685; i++; id[i] = 1699; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "want"; fonet[i] = "/wɒnt/"; cesky[i] = "chtít"; zvuk[i] = "want";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1686; i++; id[i] = 1700; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "work"; fonet[i] = "/wɜːk/"; cesky[i] = "pracovat"; zvuk[i] = "work";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1687; i++; id[i] = 1701; xx = 0; idKurz[i] = 24; idLekce[i] = 44; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1688; i++; id[i] = 1702; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "can"; fonet[i] = "/kæn/"; cesky[i] = "moci, umět"; zvuk[i] = "can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1689; i++; id[i] = 1703; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "cook"; fonet[i] = "/kʊk/"; cesky[i] = "vařit"; zvuk[i] = "cook";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1690; i++; id[i] = 1704; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1691; i++; id[i] = 1705; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "help"; fonet[i] = "/help/"; cesky[i] = "pomoci, pomoct"; zvuk[i] = "help";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1692; i++; id[i] = 1706; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "hockey"; fonet[i] = "/ˈhɒki/"; cesky[i] = "hokej"; zvuk[i] = "hockey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1693; i++; id[i] = 1707; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1694; i++; id[i] = 1708; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "it"; fonet[i] = "/ɪt/"; cesky[i] = "to, ono"; zvuk[i] = "it";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1695; i++; id[i] = 1709; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1696; i++; id[i] = 1710; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1697; i++; id[i] = 1711; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "skate"; fonet[i] = "/skeɪt/"; cesky[i] = "bruslit"; zvuk[i] = "skate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1698; i++; id[i] = 1712; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "swim"; fonet[i] = "/swɪm/"; cesky[i] = "plavat"; zvuk[i] = "swim";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1699; i++; id[i] = 1713; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "the guitar"; fonet[i] = "/ðiː ɡɪˈtɑː/"; cesky[i] = "kytara"; zvuk[i] = "the-guitar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1700; i++; id[i] = 1714; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "they"; fonet[i] = "/ðeɪ/"; cesky[i] = "oni, ony"; zvuk[i] = "they";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1701; i++; id[i] = 1715; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "we"; fonet[i] = "/wiː/"; cesky[i] = "my"; zvuk[i] = "we";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1702; i++; id[i] = 1716; xx = 0; idKurz[i] = 24; idLekce[i] = 45; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1703; i++; id[i] = 1717; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "anything"; fonet[i] = "/ˈeniθɪŋ/"; cesky[i] = "nic (v záporu), něco (v otázce)"; zvuk[i] = "anything";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1704; i++; id[i] = 1718; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "can"; fonet[i] = "/kæn/"; cesky[i] = "moci, umět"; zvuk[i] = "can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1705; i++; id[i] = 1719; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "cannot"; fonet[i] = "/ˈkænɒt/"; cesky[i] = "nemoci, neumět"; zvuk[i] = "cannot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1706; i++; id[i] = 1720; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "choose"; fonet[i] = "/tʃuːz/"; cesky[i] = "vybrat"; zvuk[i] = "choose";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1707; i++; id[i] = 1721; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "angličtina"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1708; i++; id[i] = 1722; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "find"; fonet[i] = "/faɪnd/"; cesky[i] = "najít, hledat"; zvuk[i] = "find";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1709; i++; id[i] = 1723; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1710; i++; id[i] = 1724; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1711; i++; id[i] = 1725; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "it"; fonet[i] = "/ɪt/"; cesky[i] = "to, ono"; zvuk[i] = "it";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1712; i++; id[i] = 1726; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "not"; fonet[i] = "/nɒt/"; cesky[i] = "ne (tvoření záporu)"; zvuk[i] = "not";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1713; i++; id[i] = 1727; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1714; i++; id[i] = 1728; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "speak"; fonet[i] = "/spiːk/"; cesky[i] = "mluvit"; zvuk[i] = "speak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1715; i++; id[i] = 1729; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "they"; fonet[i] = "/ðeɪ/"; cesky[i] = "oni, ony"; zvuk[i] = "they";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1716; i++; id[i] = 1730; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "we"; fonet[i] = "/wiː/"; cesky[i] = "my"; zvuk[i] = "we";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1717; i++; id[i] = 1731; xx = 0; idKurz[i] = 24; idLekce[i] = 46; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1718; i++; id[i] = 1732; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "can"; fonet[i] = "/kæn/"; cesky[i] = "moci, umět"; zvuk[i] = "can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1719; i++; id[i] = 1733; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "can't"; fonet[i] = "/kænt/"; cesky[i] = "nemoci, neumět"; zvuk[i] = "can't";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1720; i++; id[i] = 1734; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "angličtina"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1721; i++; id[i] = 1735; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "golf"; fonet[i] = "/ɡɒlf/"; cesky[i] = "golf"; zvuk[i] = "golf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1722; i++; id[i] = 1736; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "he"; fonet[i] = "/hiː/"; cesky[i] = "on"; zvuk[i] = "he";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1723; i++; id[i] = 1737; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1724; i++; id[i] = 1738; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "it"; fonet[i] = "/ɪt/"; cesky[i] = "to, ono"; zvuk[i] = "it";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1725; i++; id[i] = 1739; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "no"; fonet[i] = "/nəʊ/"; cesky[i] = "ne"; zvuk[i] = "no";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1726; i++; id[i] = 1740; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1727; i++; id[i] = 1741; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1728; i++; id[i] = 1742; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "speak"; fonet[i] = "/spiːk/"; cesky[i] = "mluvit"; zvuk[i] = "speak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1729; i++; id[i] = 1743; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "they"; fonet[i] = "/ðeɪ/"; cesky[i] = "oni, ony"; zvuk[i] = "they";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1730; i++; id[i] = 1744; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "we"; fonet[i] = "/wiː/"; cesky[i] = "my"; zvuk[i] = "we";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1731; i++; id[i] = 1745; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "yes"; fonet[i] = "/jes/"; cesky[i] = "ano"; zvuk[i] = "yes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1732; i++; id[i] = 1746; xx = 0; idKurz[i] = 24; idLekce[i] = 47; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1733; i++; id[i] = 1747; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "am"; fonet[i] = "/æm/"; cesky[i] = "jsem"; zvuk[i] = "am";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1734; i++; id[i] = 1748; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "be"; fonet[i] = "/biː/"; cesky[i] = "být"; zvuk[i] = "be";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1735; i++; id[i] = 1749; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "eat"; fonet[i] = "/iːt/"; cesky[i] = "jíst"; zvuk[i] = "eat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1736; i++; id[i] = 1750; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "fly"; fonet[i] = "/flaɪ/"; cesky[i] = "letět"; zvuk[i] = "fly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1737; i++; id[i] = 1751; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "football"; fonet[i] = "/ˈfʊtbɔːl/"; cesky[i] = "fotbal"; zvuk[i] = "football";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1738; i++; id[i] = 1752; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1739; i++; id[i] = 1753; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "is"; fonet[i] = "/ɪz/"; cesky[i] = "je (on, ona, ono)"; zvuk[i] = "is";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1740; i++; id[i] = 1754; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "lie"; fonet[i] = "/laɪ/"; cesky[i] = "lhát"; zvuk[i] = "lie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1741; i++; id[i] = 1755; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1742; i++; id[i] = 1756; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "positive"; fonet[i] = "/ˈpɒzətɪv/"; cesky[i] = "kladný, pozitivní"; zvuk[i] = "positive";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1743; i++; id[i] = 1757; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "sentence"; fonet[i] = "/ˈsentəns/"; cesky[i] = "věta"; zvuk[i] = "sentence";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1744; i++; id[i] = 1758; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1745; i++; id[i] = 1759; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "swim"; fonet[i] = "/swɪm/"; cesky[i] = "plavat"; zvuk[i] = "swim";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1746; i++; id[i] = 1760; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "walk"; fonet[i] = "/wɔːk/"; cesky[i] = "chodit, procházet"; zvuk[i] = "walk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1747; i++; id[i] = 1761; xx = 0; idKurz[i] = 24; idLekce[i] = 48; ang[i] = "write"; fonet[i] = "/raɪt/"; cesky[i] = "psát"; zvuk[i] = "write";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1748; i++; id[i] = 1762; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "am"; fonet[i] = "/æm/"; cesky[i] = "jsem"; zvuk[i] = "am";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1749; i++; id[i] = 1763; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "be"; fonet[i] = "/biː/"; cesky[i] = "být"; zvuk[i] = "be";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1750; i++; id[i] = 1764; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "dinner"; fonet[i] = "/ˈdɪnə/"; cesky[i] = "večeře"; zvuk[i] = "dinner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1751; i++; id[i] = 1765; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "eat"; fonet[i] = "/iːt/"; cesky[i] = "jíst"; zvuk[i] = "eat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1752; i++; id[i] = 1766; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "football"; fonet[i] = "/ˈfʊtbɔːl/"; cesky[i] = "fotbal"; zvuk[i] = "football";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1753; i++; id[i] = 1767; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "go"; fonet[i] = "/ɡəʊ/"; cesky[i] = "jít"; zvuk[i] = "go";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1754; i++; id[i] = 1768; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "home"; fonet[i] = "/həʊm/"; cesky[i] = "domov, bydliště"; zvuk[i] = "home";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1755; i++; id[i] = 1769; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "I"; fonet[i] = "/aɪ/"; cesky[i] = "já"; zvuk[i] = "i";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1756; i++; id[i] = 1770; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "is"; fonet[i] = "/ɪz/"; cesky[i] = "je (on, ona, ono)"; zvuk[i] = "is";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1757; i++; id[i] = 1771; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "negative"; fonet[i] = "/ˈneɡətɪv/"; cesky[i] = "záporný, negativní"; zvuk[i] = "negative";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1758; i++; id[i] = 1772; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "not"; fonet[i] = "/nɒt/"; cesky[i] = "ne (tvoření záporu)"; zvuk[i] = "not";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1759; i++; id[i] = 1773; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1760; i++; id[i] = 1774; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "run"; fonet[i] = "/rʌn/"; cesky[i] = "běhat"; zvuk[i] = "run";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1761; i++; id[i] = 1775; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "sentence"; fonet[i] = "/ˈsentəns/"; cesky[i] = "věta"; zvuk[i] = "sentence";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1762; i++; id[i] = 1776; xx = 0; idKurz[i] = 24; idLekce[i] = 49; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1763; i++; id[i] = 1777; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "a lot"; fonet[i] = "/ə lɒt/"; cesky[i] = "hodně"; zvuk[i] = "a-lot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1764; i++; id[i] = 1778; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "are"; fonet[i] = "/ɑː/"; cesky[i] = "jsou, jsi, jste"; zvuk[i] = "are";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1765; i++; id[i] = 1779; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "be"; fonet[i] = "/biː/"; cesky[i] = "být"; zvuk[i] = "be";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1766; i++; id[i] = 1780; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "beer"; fonet[i] = "/bɪə/"; cesky[i] = "pivo"; zvuk[i] = "beer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1767; i++; id[i] = 1781; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "brush"; fonet[i] = "/brʌʃ/"; cesky[i] = "čistit, česat"; zvuk[i] = "brush";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1768; i++; id[i] = 1782; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "drink"; fonet[i] = "/drɪŋk/"; cesky[i] = "pít"; zvuk[i] = "drink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1769; i++; id[i] = 1783; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "football"; fonet[i] = "/ˈfʊtbɔːl/"; cesky[i] = "fotbal"; zvuk[i] = "football";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1770; i++; id[i] = 1784; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "is"; fonet[i] = "/ɪz/"; cesky[i] = "je (on, ona, ono)"; zvuk[i] = "is";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1771; i++; id[i] = 1785; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1772; i++; id[i] = 1786; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "question"; fonet[i] = "/ˈkwestʃən/"; cesky[i] = "otázka"; zvuk[i] = "question";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1773; i++; id[i] = 1787; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "sentence"; fonet[i] = "/ˈsentəns/"; cesky[i] = "věta"; zvuk[i] = "sentence";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1774; i++; id[i] = 1788; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "she"; fonet[i] = "/ʃiː/"; cesky[i] = "ona"; zvuk[i] = "she";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1775; i++; id[i] = 1789; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "teeth"; fonet[i] = "/tiːθ/"; cesky[i] = "zuby"; zvuk[i] = "teeth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1776; i++; id[i] = 1790; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "work"; fonet[i] = "/wɜːk/"; cesky[i] = "pracovat"; zvuk[i] = "work";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1777; i++; id[i] = 1791; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "you"; fonet[i] = "/juː/"; cesky[i] = "ty, vy"; zvuk[i] = "you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1778; i++; id[i] = 1792; xx = 0; idKurz[i] = 24; idLekce[i] = 50; ang[i] = "your"; fonet[i] = "/jɔː/"; cesky[i] = "tvůj, váš"; zvuk[i] = "your";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1779; i++; id[i] = 1793; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "about"; fonet[i] = "/əˈbaʊt/"; cesky[i] = "o (kom, čem)"; zvuk[i] = "about";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1780; i++; id[i] = 1794; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "afternoon"; fonet[i] = "/ˌɑːftəˈnuːn/"; cesky[i] = "odpoledne"; zvuk[i] = "afternoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1781; i++; id[i] = 1795; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "beer"; fonet[i] = "/bɪər/"; cesky[i] = "pivo"; zvuk[i] = "beer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1782; i++; id[i] = 1796; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "bye"; fonet[i] = "/baɪ/"; cesky[i] = "ahoj, čau"; zvuk[i] = "bye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1783; i++; id[i] = 1797; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "cook"; fonet[i] = "/kʊk/"; cesky[i] = "vařit"; zvuk[i] = "cook";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1784; i++; id[i] = 1798; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "cooking"; fonet[i] = "/ˈkʊkɪŋ/"; cesky[i] = "vaření"; zvuk[i] = "cooking";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1785; i++; id[i] = 1799; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "the Czech Republic"; fonet[i] = "/ˌtʃek rɪˈpʌblɪk/"; cesky[i] = "Česká republika"; zvuk[i] = "czech-republic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1786; i++; id[i] = 1800; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "do"; fonet[i] = "/du:/"; cesky[i] = "dělat"; zvuk[i] = "do";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1787; i++; id[i] = 1801; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "drink"; fonet[i] = "/drɪŋk/"; cesky[i] = "pít"; zvuk[i] = "drink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1788; i++; id[i] = 1802; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "drinking"; fonet[i] = "/ˈdrɪŋkɪŋ/"; cesky[i] = "pití"; zvuk[i] = "drinking";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1789; i++; id[i] = 1803; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "England"; fonet[i] = "/ˈɪŋɡlənd/"; cesky[i] = "Anglie"; zvuk[i] = "england";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1790; i++; id[i] = 1804; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "Angličan"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1791; i++; id[i] = 1805; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "enjoy"; fonet[i] = "/ɪnˈdʒɔɪ/"; cesky[i] = "užívat si"; zvuk[i] = "enjoy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1792; i++; id[i] = 1806; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "evening"; fonet[i] = "/ˈiːvnɪŋ/"; cesky[i] = "večer"; zvuk[i] = "evening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1793; i++; id[i] = 1807; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "fine"; fonet[i] = "/faɪn/"; cesky[i] = "fajn"; zvuk[i] = "fine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1794; i++; id[i] = 1808; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "free"; fonet[i] = "/friː/"; cesky[i] = "volný"; zvuk[i] = "free";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1795; i++; id[i] = 1809; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "from"; fonet[i] = "/frɒm/"; cesky[i] = "z"; zvuk[i] = "from";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1796; i++; id[i] = 1810; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "go"; fonet[i] = "/ɡəʊ/"; cesky[i] = "jít"; zvuk[i] = "go";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1797; i++; id[i] = 1811; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "good"; fonet[i] = "/ɡʊd/"; cesky[i] = "dobrý, dobře"; zvuk[i] = "good";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1798; i++; id[i] = 1812; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "goodbye"; fonet[i] = "/ɡʊdˈbaɪ/"; cesky[i] = "na shledanou"; zvuk[i] = "goodbye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1799; i++; id[i] = 1813; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "great"; fonet[i] = "/ɡreɪt/"; cesky[i] = "skvělý, skvěle"; zvuk[i] = "great";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1800; i++; id[i] = 1814; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "guitar"; fonet[i] = "/ɡɪˈtɑːr/"; cesky[i] = "kytara"; zvuk[i] = "guitar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1801; i++; id[i] = 1815; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "have to"; fonet[i] = "/hæv tuː/"; cesky[i] = "muset"; zvuk[i] = "have-to";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1802; i++; id[i] = 1816; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "hello"; fonet[i] = "/helˈəʊ/"; cesky[i] = "ahoj"; zvuk[i] = "hello";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1803; i++; id[i] = 1817; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "hi"; fonet[i] = "/haɪ/"; cesky[i] = "čau"; zvuk[i] = "hi";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1804; i++; id[i] = 1818; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "how"; fonet[i] = "/haʊ/"; cesky[i] = "jak, jaký"; zvuk[i] = "how";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1805; i++; id[i] = 1819; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "in"; fonet[i] = "/ɪn/"; cesky[i] = "v"; zvuk[i] = "in";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1806; i++; id[i] = 1820; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "late"; fonet[i] = "/leɪt/"; cesky[i] = "pozdě"; zvuk[i] = "late";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1807; i++; id[i] = 1821; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "later"; fonet[i] = "/ˈleɪtər/"; cesky[i] = "později"; zvuk[i] = "later";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1808; i++; id[i] = 1822; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "like"; fonet[i] = "/laɪk/"; cesky[i] = "mít rád"; zvuk[i] = "like";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1809; i++; id[i] = 1823; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "listen"; fonet[i] = "/ˈlɪsən/"; cesky[i] = "poslouchat"; zvuk[i] = "listen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1810; i++; id[i] = 1824; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "listening"; fonet[i] = "/ˈlɪsnɪŋ/"; cesky[i] = "poslouchání"; zvuk[i] = "listening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1811; i++; id[i] = 1825; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "meet"; fonet[i] = "/miːt/"; cesky[i] = "setkat se"; zvuk[i] = "meet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1812; i++; id[i] = 1826; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "morning"; fonet[i] = "/ˈmɔːnɪŋ/"; cesky[i] = "ráno"; zvuk[i] = "morning";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1813; i++; id[i] = 1827; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "music"; fonet[i] = "/ˈmjuːzɪk/"; cesky[i] = "hudba"; zvuk[i] = "music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1814; i++; id[i] = 1828; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "my"; fonet[i] = "/maɪ/"; cesky[i] = "moje"; zvuk[i] = "my";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1815; i++; id[i] = 1829; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "name"; fonet[i] = "/neɪm/"; cesky[i] = "jméno"; zvuk[i] = "name";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1816; i++; id[i] = 1830; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "nice"; fonet[i] = "/naɪs/"; cesky[i] = "pěkný, pěkně"; zvuk[i] = "nice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1817; i++; id[i] = 1831; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "night"; fonet[i] = "/naɪt/"; cesky[i] = "noc"; zvuk[i] = "night";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1818; i++; id[i] = 1832; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "now"; fonet[i] = "/naʊ/"; cesky[i] = "teď"; zvuk[i] = "now";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1819; i++; id[i] = 1833; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "old"; fonet[i] = "/əʊld/"; cesky[i] = "starý"; zvuk[i] = "old";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1820; i++; id[i] = 1834; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "play"; fonet[i] = "/pleɪ/"; cesky[i] = "hrát"; zvuk[i] = "play";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1821; i++; id[i] = 1835; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "playing"; fonet[i] = "/ˈpleɪɪŋ/"; cesky[i] = "hraní"; zvuk[i] = "playing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1822; i++; id[i] = 1836; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "read"; fonet[i] = "/riːd/"; cesky[i] = "číst"; zvuk[i] = "read";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1823; i++; id[i] = 1837; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "reading"; fonet[i] = "/ˈriːdɪŋ/"; cesky[i] = "čtení"; zvuk[i] = "reading";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1824; i++; id[i] = 1838; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "see"; fonet[i] = "/siː/"; cesky[i] = "vidět"; zvuk[i] = "see";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1825; i++; id[i] = 1839; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "shop"; fonet[i] = "/ʃɒp/"; cesky[i] = "nakupovat"; zvuk[i] = "shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1826; i++; id[i] = 1840; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "shopping"; fonet[i] = "/ˈʃɒpɪŋ/"; cesky[i] = "nakupování"; zvuk[i] = "shopping";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1827; i++; id[i] = 1841; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "tennis"; fonet[i] = "/ˈtenɪs/"; cesky[i] = "tenis"; zvuk[i] = "tennis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1828; i++; id[i] = 1842; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "thank you"; fonet[i] = "/ˈθæŋk ˌjuː/"; cesky[i] = "děkuji"; zvuk[i] = "thank-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1829; i++; id[i] = 1843; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "today"; fonet[i] = "/təˈdeɪ/"; cesky[i] = "dnes"; zvuk[i] = "today";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1830; i++; id[i] = 1844; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "too"; fonet[i] = "/tuː/"; cesky[i] = "také"; zvuk[i] = "too";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1831; i++; id[i] = 1845; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "the United States"; fonet[i] = "/ˌjʊnaɪtɪd ˌsteɪts/"; cesky[i] = "Spojené státy"; zvuk[i] = "united-states";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1832; i++; id[i] = 1846; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "very"; fonet[i] = "/ˈveri/"; cesky[i] = "velmi"; zvuk[i] = "very";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1833; i++; id[i] = 1847; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "well"; fonet[i] = "/wel/"; cesky[i] = "dobře"; zvuk[i] = "well";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1834; i++; id[i] = 1848; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "what"; fonet[i] = "/wɒt/"; cesky[i] = "co"; zvuk[i] = "what";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1835; i++; id[i] = 1849; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "where"; fonet[i] = "/weər/"; cesky[i] = "kde"; zvuk[i] = "where";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1836; i++; id[i] = 1850; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "year"; fonet[i] = "/jɪər/"; cesky[i] = "rok"; zvuk[i] = "year";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1837; i++; id[i] = 1851; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "your"; fonet[i] = "/jɔːr/"; cesky[i] = "tvoje"; zvuk[i] = "your";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1838; i++; id[i] = 1852; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "accountant"; fonet[i] = "/əˈkaʊntənt/"; cesky[i] = "účetní"; zvuk[i] = "accountant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1839; i++; id[i] = 1853; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "actor"; fonet[i] = "/ˈæktər/"; cesky[i] = "herec"; zvuk[i] = "actor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1840; i++; id[i] = 1854; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "actress"; fonet[i] = "/ˈæktrəs/"; cesky[i] = "herečka"; zvuk[i] = "actress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1841; i++; id[i] = 1855; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "chef"; fonet[i] = "/ʃef/"; cesky[i] = "kuchař"; zvuk[i] = "chef";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1842; i++; id[i] = 1856; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "doctor"; fonet[i] = "/ˈdɒktər/"; cesky[i] = "doktor"; zvuk[i] = "doctor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1843; i++; id[i] = 1857; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "engineer"; fonet[i] = "/ˌendʒɪˈnɪər/"; cesky[i] = "technik"; zvuk[i] = "engineer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1844; i++; id[i] = 1858; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "firefighter"; fonet[i] = "/ˈfaɪəˌfaɪtər/"; cesky[i] = "hasič"; zvuk[i] = "firefighter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1845; i++; id[i] = 1859; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "flight attendant"; fonet[i] = "/ˈflaɪt əˌtendənt/"; cesky[i] = "stevard, letuška"; zvuk[i] = "flight-attendant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1846; i++; id[i] = 1860; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "journalist"; fonet[i] = "/ˈdʒɜːnəlɪst/"; cesky[i] = "novinář"; zvuk[i] = "journalist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1847; i++; id[i] = 1861; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "lawyer"; fonet[i] = "/ˈlɔɪər/"; cesky[i] = "právník"; zvuk[i] = "lawyer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1848; i++; id[i] = 1862; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "manager"; fonet[i] = "/ˈmænɪdʒər/"; cesky[i] = "manažer"; zvuk[i] = "manager";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1849; i++; id[i] = 1863; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "mechanic"; fonet[i] = "/məˈkænɪk/"; cesky[i] = "mechanik"; zvuk[i] = "mechanic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1850; i++; id[i] = 1864; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "nurse"; fonet[i] = "/nɜːs/"; cesky[i] = "zdravotní sestra"; zvuk[i] = "nurse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1851; i++; id[i] = 1865; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "photographer"; fonet[i] = "/fəˈtɒɡrəfər/"; cesky[i] = "fotograf"; zvuk[i] = "photographer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1852; i++; id[i] = 1866; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "pilot"; fonet[i] = "/ˈpaɪlət/"; cesky[i] = "pilot"; zvuk[i] = "pilot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1853; i++; id[i] = 1867; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "police officer"; fonet[i] = "/pəˈliːs ˌɒfɪsər/"; cesky[i] = "policista"; zvuk[i] = "police-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1854; i++; id[i] = 1868; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "programmer"; fonet[i] = "/ˈprəʊɡræmər/"; cesky[i] = "programátor"; zvuk[i] = "programmer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1855; i++; id[i] = 1869; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "scientist"; fonet[i] = "/ˈsaɪəntɪst/"; cesky[i] = "vědec"; zvuk[i] = "scientist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1856; i++; id[i] = 1870; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "secretary"; fonet[i] = "/ˈsekrətəri/"; cesky[i] = "sekretářka"; zvuk[i] = "secretary";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1857; i++; id[i] = 1871; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "shop assistant"; fonet[i] = "/ˈʃɒp əˌsɪstənt/"; cesky[i] = "prodavač"; zvuk[i] = "shop-assistant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1858; i++; id[i] = 1872; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "student"; fonet[i] = "/ˈstjuːdənt/"; cesky[i] = "student"; zvuk[i] = "student";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1859; i++; id[i] = 1873; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "teacher"; fonet[i] = "/ˈtiːtʃər/"; cesky[i] = "učitel"; zvuk[i] = "teacher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1860; i++; id[i] = 1874; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "travel agent"; fonet[i] = "/ˈtrævəl ˌeɪdʒənt/"; cesky[i] = "cestovní agent"; zvuk[i] = "travel-agent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1861; i++; id[i] = 1875; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "waiter"; fonet[i] = "/ˈweɪtər/"; cesky[i] = "číšník"; zvuk[i] = "waiter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1862; i++; id[i] = 1876; xx = 1; idKurz[i] = 24; idLekce[i] = 61; ang[i] = "waitress"; fonet[i] = "/ˈweɪtrəs/"; cesky[i] = "servírka"; zvuk[i] = "waitress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1863; i++; id[i] = 1877; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "achoo"; fonet[i] = "/əˈtʃuː/"; cesky[i] = "hepčík"; zvuk[i] = "achoo";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1864; i++; id[i] = 1878; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "also"; fonet[i] = "/ˈɔːlsəʊ/"; cesky[i] = "také"; zvuk[i] = "also";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1865; i++; id[i] = 1879; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "bless me"; fonet[i] = "/blɛs miː/"; cesky[i] = "na zdraví (mně)"; zvuk[i] = "bless-me";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1866; i++; id[i] = 1880; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "bless you"; fonet[i] = "/blɛs juː/"; cesky[i] = "na zdraví (tobě)"; zvuk[i] = "bless-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1867; i++; id[i] = 1881; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "bread"; fonet[i] = "/bred/"; cesky[i] = "chléb"; zvuk[i] = "bread";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1868; i++; id[i] = 1882; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "buy"; fonet[i] = "/baɪ/"; cesky[i] = "koupit"; zvuk[i] = "buy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1869; i++; id[i] = 1883; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "can"; fonet[i] = "/kæn/"; cesky[i] = "moci, umět"; zvuk[i] = "can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1870; i++; id[i] = 1884; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "can't"; fonet[i] = "/kænt/"; cesky[i] = "nemoci, neumět"; zvuk[i] = "cant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1871; i++; id[i] = 1885; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "capital"; fonet[i] = "/ˈkæpɪtəl/"; cesky[i] = "hlavní město"; zvuk[i] = "capital";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1872; i++; id[i] = 1886; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "excuse me"; fonet[i] = "/ɪksˈkjuːs miː/"; cesky[i] = "promiňte"; zvuk[i] = "excuse-me";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1873; i++; id[i] = 1887; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "hear"; fonet[i] = "/hɪər/"; cesky[i] = "slyšet"; zvuk[i] = "hear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1874; i++; id[i] = 1888; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "know"; fonet[i] = "/nəʊ/"; cesky[i] = "vědět, znát"; zvuk[i] = "know";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1875; i++; id[i] = 1889; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "live"; fonet[i] = "/lɪv/"; cesky[i] = "bydlet, žít"; zvuk[i] = "live";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1876; i++; id[i] = 1890; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "London"; fonet[i] = "/ˈlʌndən/"; cesky[i] = "Londýn"; zvuk[i] = "london";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1877; i++; id[i] = 1891; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "many"; fonet[i] = "/ˈmeni/"; cesky[i] = "hodně (počitatelné)"; zvuk[i] = "many";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1878; i++; id[i] = 1892; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "matter"; fonet[i] = "/ˈmætər/"; cesky[i] = "záležitost, věc"; zvuk[i] = "matter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1879; i++; id[i] = 1893; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "much"; fonet[i] = "/mʌtʃ/"; cesky[i] = "hodně (nepočitatelné)"; zvuk[i] = "much";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1880; i++; id[i] = 1894; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "of course"; fonet[i] = "/ɒv kɔːs/"; cesky[i] = "samozřejmě"; zvuk[i] = "of-course";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1881; i++; id[i] = 1895; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "pardon"; fonet[i] = "/ˈpɑːdən/"; cesky[i] = "pardon"; zvuk[i] = "pardon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1882; i++; id[i] = 1896; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "person"; fonet[i] = "/ˈpɜːsən/"; cesky[i] = "člověk"; zvuk[i] = "person";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1883; i++; id[i] = 1897; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "people"; fonet[i] = "/ˈpiːpəl/"; cesky[i] = "lidé"; zvuk[i] = "people";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1884; i++; id[i] = 1898; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "please"; fonet[i] = "/pliːz/"; cesky[i] = "prosím"; zvuk[i] = "please";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1885; i++; id[i] = 1899; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "problem"; fonet[i] = "/ˈprɒbləm/"; cesky[i] = "problém"; zvuk[i] = "problem";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1886; i++; id[i] = 1900; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "say"; fonet[i] = "/seɪ/"; cesky[i] = "říct"; zvuk[i] = "say";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1887; i++; id[i] = 1901; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "said"; fonet[i] = "/sed"; cesky[i] = "řekl/a"; zvuk[i] = "said";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1888; i++; id[i] = 1902; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "some"; fonet[i] = "/sʌm/"; cesky[i] = "nějaký"; zvuk[i] = "some";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1889; i++; id[i] = 1903; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "sorry"; fonet[i] = "/ˈsɒri/"; cesky[i] = "promiňte"; zvuk[i] = "sorry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1890; i++; id[i] = 1904; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "tell"; fonet[i] = "/tel/"; cesky[i] = "povědět"; zvuk[i] = "tell";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1891; i++; id[i] = 1905; xx = 1; idKurz[i] = 24; idLekce[i] = 62; ang[i] = "welcome"; fonet[i] = "/ˈwelkəm/"; cesky[i] = "vítat"; zvuk[i] = "welcome";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1892; i++; id[i] = 2103; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "agree"; fonet[i] = "/əˈɡriː/"; cesky[i] = "souhlasit, shodnout se"; zvuk[i] = "agree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1893; i++; id[i] = 2104; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "April"; fonet[i] = "/ˈeɪprəl/"; cesky[i] = "duben"; zvuk[i] = "april";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1894; i++; id[i] = 2105; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "August"; fonet[i] = "/ɔːˈɡʌst/"; cesky[i] = "srpen"; zvuk[i] = "august";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1895; i++; id[i] = 2106; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "autumn"; fonet[i] = "/ˈɔːtəm/"; cesky[i] = "podzim"; zvuk[i] = "autumn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1896; i++; id[i] = 2107; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "birthday"; fonet[i] = "/ˈbɜːθdeɪ/"; cesky[i] = "narozeniny"; zvuk[i] = "birthday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1897; i++; id[i] = 2108; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "celebrate"; fonet[i] = "/ˈseləbreɪt/"; cesky[i] = "oslavovat, slavit"; zvuk[i] = "celebrate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1898; i++; id[i] = 2109; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Christmas"; fonet[i] = "/ˈkrɪsməs/"; cesky[i] = "Vánoce"; zvuk[i] = "christmas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1899; i++; id[i] = 2110; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "date"; fonet[i] = "/deɪt/"; cesky[i] = "datum"; zvuk[i] = "date";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1900; i++; id[i] = 2111; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "day"; fonet[i] = "/deɪ/"; cesky[i] = "den"; zvuk[i] = "day";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1901; i++; id[i] = 2112; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "December"; fonet[i] = "/dɪˈsembər/"; cesky[i] = "prosinec"; zvuk[i] = "december";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1902; i++; id[i] = 2113; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Easter"; fonet[i] = "/ˈiːstər/"; cesky[i] = "Velikonoce"; zvuk[i] = "easter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1903; i++; id[i] = 2114; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "eight"; fonet[i] = "/eɪt/"; cesky[i] = "8"; zvuk[i] = "eight";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1904; i++; id[i] = 2115; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "eighteen"; fonet[i] = "/ˌeɪˈtiːn/"; cesky[i] = "18"; zvuk[i] = "eighteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1905; i++; id[i] = 2116; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "eighth"; fonet[i] = "/eɪtθ/"; cesky[i] = "osmý"; zvuk[i] = "eighth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1906; i++; id[i] = 2117; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "eighty"; fonet[i] = "/ˈeɪti/"; cesky[i] = "80"; zvuk[i] = "eighty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1907; i++; id[i] = 2118; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "eleven"; fonet[i] = "/ɪˈlevən/"; cesky[i] = "11"; zvuk[i] = "eleven";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1908; i++; id[i] = 2119; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "eleventh"; fonet[i] = "/ɪˈlevənθ/"; cesky[i] = "jedenáctý"; zvuk[i] = "eleventh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1909; i++; id[i] = 2120; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "February"; fonet[i] = "/ˈfebruəri/"; cesky[i] = "únor"; zvuk[i] = "february";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1910; i++; id[i] = 2121; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "fifteen"; fonet[i] = "/ˌfɪfˈtiːn/"; cesky[i] = "15"; zvuk[i] = "fifteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1911; i++; id[i] = 2122; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "fifth"; fonet[i] = "/fɪfθ/"; cesky[i] = "pátý"; zvuk[i] = "fifth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1912; i++; id[i] = 2123; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "fifty"; fonet[i] = "/ˈfɪfti/"; cesky[i] = "50"; zvuk[i] = "fifty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1913; i++; id[i] = 2124; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "first"; fonet[i] = "/ˈfɜːst/"; cesky[i] = "první"; zvuk[i] = "first";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1914; i++; id[i] = 2125; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "five"; fonet[i] = "/faɪv/"; cesky[i] = "5"; zvuk[i] = "five";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1915; i++; id[i] = 2126; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "fortieth"; fonet[i] = "/ˈfɔːtiəθ/"; cesky[i] = "čtyřicátý"; zvuk[i] = "fortieth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1916; i++; id[i] = 2127; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "forty"; fonet[i] = "/ˈfɔːti/"; cesky[i] = "40"; zvuk[i] = "forty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1917; i++; id[i] = 2128; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "four"; fonet[i] = "/fɔː/"; cesky[i] = "4"; zvuk[i] = "four";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1918; i++; id[i] = 2129; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "fourteen"; fonet[i] = "/ˌfɔːˈtiːn/"; cesky[i] = "14"; zvuk[i] = "fourteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1919; i++; id[i] = 2130; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "fourth"; fonet[i] = "/fɔːθ/"; cesky[i] = "čtvrtý"; zvuk[i] = "fourth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1920; i++; id[i] = 2131; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Friday"; fonet[i] = "/ˈfraɪdeɪ/"; cesky[i] = "pátek"; zvuk[i] = "friday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1921; i++; id[i] = 2132; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "get up"; fonet[i] = "/ɡet ʌp/"; cesky[i] = "vstávat"; zvuk[i] = "get-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1922; i++; id[i] = 2133; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "half"; fonet[i] = "/hɑːf/"; cesky[i] = "polovina"; zvuk[i] = "half";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1923; i++; id[i] = 2134; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "hundredth"; fonet[i] = "/ˈhʌndrətθ/"; cesky[i] = "stý"; zvuk[i] = "hundredth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1924; i++; id[i] = 2135; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "January"; fonet[i] = "/ˈdʒænjuəri/"; cesky[i] = "leden"; zvuk[i] = "january";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1925; i++; id[i] = 2136; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "July"; fonet[i] = "/dʒuˈlaɪ/"; cesky[i] = "červenec"; zvuk[i] = "july";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1926; i++; id[i] = 2137; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "June"; fonet[i] = "/dʒuːn/"; cesky[i] = "červen"; zvuk[i] = "june";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1927; i++; id[i] = 2138; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "March"; fonet[i] = "/mɑːtʃ/"; cesky[i] = "březen"; zvuk[i] = "march";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1928; i++; id[i] = 2139; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "May"; fonet[i] = "/meɪ/"; cesky[i] = "květen"; zvuk[i] = "may";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1929; i++; id[i] = 2140; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "mine"; fonet[i] = "/maɪn/"; cesky[i] = "můj"; zvuk[i] = "mine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1930; i++; id[i] = 2141; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Monday"; fonet[i] = "/ˈmʌndeɪ/"; cesky[i] = "pondělí"; zvuk[i] = "monday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1931; i++; id[i] = 2142; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "month"; fonet[i] = "/mʌnθ/"; cesky[i] = "měsíc"; zvuk[i] = "month";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1932; i++; id[i] = 2143; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "name day"; fonet[i] = "/ˈneɪm ˌdeɪ/"; cesky[i] = "svátek"; zvuk[i] = "name-day";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1933; i++; id[i] = 2144; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "nine"; fonet[i] = "/naɪn/"; cesky[i] = "9"; zvuk[i] = "nine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1934; i++; id[i] = 2145; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "nineteen"; fonet[i] = "/ˌnaɪnˈtiːn/"; cesky[i] = "19"; zvuk[i] = "nineteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1935; i++; id[i] = 2146; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "ninety"; fonet[i] = "/ˈnaɪnti/"; cesky[i] = "90"; zvuk[i] = "ninety";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1936; i++; id[i] = 2147; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "ninth"; fonet[i] = "/naɪnθ/"; cesky[i] = "devátý"; zvuk[i] = "ninth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1937; i++; id[i] = 2148; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "November"; fonet[i] = "/nəʊˈvembər/"; cesky[i] = "listopad"; zvuk[i] = "november";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1938; i++; id[i] = 2149; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "o'clock"; fonet[i] = "/əˈklɒk/"; cesky[i] = "hodina (při určování času)"; zvuk[i] = "o-clock";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1939; i++; id[i] = 2150; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "October"; fonet[i] = "/ɒkˈtəʊbər/"; cesky[i] = "říjen"; zvuk[i] = "october";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1940; i++; id[i] = 2151; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "one"; fonet[i] = "/wʌn/"; cesky[i] = "1"; zvuk[i] = "one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1941; i++; id[i] = 2152; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "one hundred"; fonet[i] = "/wʌn ˈhʌndrəd/"; cesky[i] = "100"; zvuk[i] = "one-hundred";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1942; i++; id[i] = 2153; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "one hundred and one"; fonet[i] = "/wʌn ˈhʌndrəd ən wʌn/"; cesky[i] = "101"; zvuk[i] = "one-hundred-and-one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1943; i++; id[i] = 2154; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "one hundred and twenty-one"; fonet[i] = "/wʌn ˈhʌndrəd ən ˌtwenti ˈwʌn/"; cesky[i] = "121"; zvuk[i] = "one-hundred-and-twenty-one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1944; i++; id[i] = 2155; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "one million"; fonet[i] = "/wʌn ˈmɪljən/"; cesky[i] = "1000000"; zvuk[i] = "one-million";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1945; i++; id[i] = 2156; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "one thousand"; fonet[i] = "/wʌn ˈθaʊ.zənd/"; cesky[i] = "1000"; zvuk[i] = "one-thousand";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1946; i++; id[i] = 2157; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "one thousand two hundred and ten"; fonet[i] = "/wʌn ˈθaʊ.zənd tu: ˈhʌndrəd ən ten/"; cesky[i] = "1210"; zvuk[i] = "one-thousand-two-hundred-and-ten";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1947; i++; id[i] = 2158; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "past"; fonet[i] = "/pɑːst/"; cesky[i] = "po"; zvuk[i] = "past";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1948; i++; id[i] = 2159; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "quarter"; fonet[i] = "/ˈkwɔːtər/"; cesky[i] = "čtvrt"; zvuk[i] = "quarter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1949; i++; id[i] = 2160; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "quite"; fonet[i] = "/kwaɪt/"; cesky[i] = "docela"; zvuk[i] = "quite";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1950; i++; id[i] = 2161; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "really"; fonet[i] = "/ˈrɪəli/"; cesky[i] = "opravdu"; zvuk[i] = "really";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1951; i++; id[i] = 2162; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Saturday"; fonet[i] = "/ˈsætədeɪ/"; cesky[i] = "sobota"; zvuk[i] = "saturday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1952; i++; id[i] = 2163; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "second"; fonet[i] = "/ˈsekənd/"; cesky[i] = "druhý"; zvuk[i] = "second";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1953; i++; id[i] = 2164; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "September"; fonet[i] = "/sepˈtembər/"; cesky[i] = "září"; zvuk[i] = "september";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1954; i++; id[i] = 2165; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "seven"; fonet[i] = "/ˈsevən/"; cesky[i] = "7"; zvuk[i] = "seven";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1955; i++; id[i] = 2166; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "seventeen"; fonet[i] = "/ˌsevənˈtiːn/"; cesky[i] = "17"; zvuk[i] = "seventeen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1956; i++; id[i] = 2167; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "seventh"; fonet[i] = "/ˈsevənθ/"; cesky[i] = "sedmý"; zvuk[i] = "seventh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1957; i++; id[i] = 2168; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "seventy"; fonet[i] = "/ˈsevənti/"; cesky[i] = "70"; zvuk[i] = "seventy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1958; i++; id[i] = 2169; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "shame"; fonet[i] = "/ʃeɪm/"; cesky[i] = "škoda"; zvuk[i] = "shame";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1959; i++; id[i] = 2170; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "six"; fonet[i] = "/sɪks/"; cesky[i] = "6"; zvuk[i] = "six";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1960; i++; id[i] = 2171; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "sixteen"; fonet[i] = "/ˌsɪkˈstiːn/"; cesky[i] = "16"; zvuk[i] = "sixteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1961; i++; id[i] = 2172; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "sixth"; fonet[i] = "/sɪksθ/"; cesky[i] = "šestý"; zvuk[i] = "sixth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1962; i++; id[i] = 2173; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "sixty"; fonet[i] = "/ˈsɪksti/"; cesky[i] = "60"; zvuk[i] = "sixty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1963; i++; id[i] = 2174; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "spring"; fonet[i] = "/sprɪŋ/"; cesky[i] = "jaro"; zvuk[i] = "spring";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1964; i++; id[i] = 2175; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "summer"; fonet[i] = "/ˈsʌmər/"; cesky[i] = "léto"; zvuk[i] = "summer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1965; i++; id[i] = 2176; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Sunday"; fonet[i] = "/ˈsʌndeɪ/"; cesky[i] = "neděle"; zvuk[i] = "sunday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1966; i++; id[i] = 2177; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "ten"; fonet[i] = "/ten/"; cesky[i] = "10"; zvuk[i] = "ten";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1967; i++; id[i] = 2178; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "tenth"; fonet[i] = "/tenθ/"; cesky[i] = "desátý"; zvuk[i] = "tenth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1968; i++; id[i] = 2179; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "third"; fonet[i] = "/θɜːd/"; cesky[i] = "třetí"; zvuk[i] = "third";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1969; i++; id[i] = 2180; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "thirteen"; fonet[i] = "/θɜːˈtiːn/"; cesky[i] = "13"; zvuk[i] = "thirteen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1970; i++; id[i] = 2181; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "thirtieth"; fonet[i] = "/ˈθɜːtiəθ/"; cesky[i] = "třicátý"; zvuk[i] = "thirtieth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1971; i++; id[i] = 2182; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "thirty"; fonet[i] = "/ˈθɜːti/"; cesky[i] = "30"; zvuk[i] = "thirty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1972; i++; id[i] = 2183; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "three"; fonet[i] = "/θriː/"; cesky[i] = "3"; zvuk[i] = "three";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1973; i++; id[i] = 2184; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Thursday"; fonet[i] = "/ˈθɜːzdeɪ/"; cesky[i] = "čtvrtek"; zvuk[i] = "thursday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1974; i++; id[i] = 2185; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Tuesday"; fonet[i] = "/ˈtʃuːzdeɪ/"; cesky[i] = "úterý"; zvuk[i] = "tuesday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1975; i++; id[i] = 2186; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "twelve"; fonet[i] = "/twelv/"; cesky[i] = "12"; zvuk[i] = "twelve";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1976; i++; id[i] = 2187; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "twentieth"; fonet[i] = "/ˈtwentiəθ/"; cesky[i] = "dvacátý"; zvuk[i] = "twentieth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1977; i++; id[i] = 2188; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "twenty"; fonet[i] = "/ˈtwenti/"; cesky[i] = "20"; zvuk[i] = "twenty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1978; i++; id[i] = 2189; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "twenty-first"; fonet[i] = "/ˌtwenti ˈfɜːst/"; cesky[i] = "dvacátý první"; zvuk[i] = "twenty-first";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1979; i++; id[i] = 2190; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "twenty-one"; fonet[i] = "/ˌtwenti ˈwʌn/"; cesky[i] = "21"; zvuk[i] = "twenty-one";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1980; i++; id[i] = 2191; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "twenty-second"; fonet[i] = "/ˌtwenti ˈsekənd/"; cesky[i] = "dvacátý druhý"; zvuk[i] = "twenty-second";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1981; i++; id[i] = 2192; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "twenty-two"; fonet[i] = "/ˌtwenti ˈtuː/"; cesky[i] = "22"; zvuk[i] = "twenty-two";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1982; i++; id[i] = 2193; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "two"; fonet[i] = "/tuː/"; cesky[i] = "2"; zvuk[i] = "two";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1983; i++; id[i] = 2194; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "two hundred"; fonet[i] = "/tu: ˈhʌndrəd/"; cesky[i] = "200"; zvuk[i] = "two-hundred";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1984; i++; id[i] = 2195; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "Wednesday"; fonet[i] = "/ˈwenzdeɪ/"; cesky[i] = "středa"; zvuk[i] = "Wednesday2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1985; i++; id[i] = 2196; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "week"; fonet[i] = "/wiːk/"; cesky[i] = "týden"; zvuk[i] = "week";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1986; i++; id[i] = 2197; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "weekday"; fonet[i] = "/ˈwiːkdeɪ/"; cesky[i] = "pracovní den"; zvuk[i] = "weekday";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1987; i++; id[i] = 2198; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "weekend"; fonet[i] = "/ˌwiːkˈend/"; cesky[i] = "víkend"; zvuk[i] = "weekend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1988; i++; id[i] = 2199; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "when"; fonet[i] = "/wen/"; cesky[i] = "kdy"; zvuk[i] = "when";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1989; i++; id[i] = 2200; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "winter"; fonet[i] = "/ˈwɪntər/"; cesky[i] = "zima"; zvuk[i] = "winter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1990; i++; id[i] = 2201; xx = 1; idKurz[i] = 24; idLekce[i] = 63; ang[i] = "year"; fonet[i] = "/jɪər/"; cesky[i] = "rok"; zvuk[i] = "year";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1991; i++; id[i] = 1940; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "autumn"; fonet[i] = "/ˈɔːtəm/"; cesky[i] = "podzim"; zvuk[i] = "autumn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1992; i++; id[i] = 1941; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "cloud"; fonet[i] = "/klaʊd/"; cesky[i] = "mrak"; zvuk[i] = "cloud";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1993; i++; id[i] = 1942; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "cloudy"; fonet[i] = "/ˈklaʊdi/"; cesky[i] = "zataženo"; zvuk[i] = "cloudy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1994; i++; id[i] = 1943; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "cold"; fonet[i] = "/kəʊld/"; cesky[i] = "zima"; zvuk[i] = "cold";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1995; i++; id[i] = 1944; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "fog"; fonet[i] = "/fɒɡ/"; cesky[i] = "mlha"; zvuk[i] = "fog";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1996; i++; id[i] = 1945; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "foggy"; fonet[i] = "/ˈfɒɡi/"; cesky[i] = "mlhavo"; zvuk[i] = "foggy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1997; i++; id[i] = 1946; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "freezing"; fonet[i] = "/ˈfriːzɪŋ/"; cesky[i] = "mrznout"; zvuk[i] = "freezing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1998; i++; id[i] = 1947; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "fun"; fonet[i] = "/fʌn/"; cesky[i] = "zábava"; zvuk[i] = "fun";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 1999; i++; id[i] = 1948; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "hail"; fonet[i] = "/heɪl/"; cesky[i] = "kroupy"; zvuk[i] = "hail";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2000; i++; id[i] = 1949; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "here"; fonet[i] = "/hɪər/"; cesky[i] = "tady"; zvuk[i] = "here";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2001; i++; id[i] = 1950; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "hope"; fonet[i] = "/həʊp/"; cesky[i] = "doufat"; zvuk[i] = "hope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2002; i++; id[i] = 1951; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "hot"; fonet[i] = "/hɒt/"; cesky[i] = "horko"; zvuk[i] = "hot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2003; i++; id[i] = 1952; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "lightning"; fonet[i] = "/ˈlaɪtnɪŋ/"; cesky[i] = "blesk"; zvuk[i] = "lightning";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2004; i++; id[i] = 1953; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "a lot"; fonet[i] = "/lɒt/"; cesky[i] = "hodně"; zvuk[i] = "lot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2005; i++; id[i] = 1954; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "oh dear"; fonet[i] = "/əʊ dɪər/"; cesky[i] = "mankote"; zvuk[i] = "oh-dear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2006; i++; id[i] = 1955; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "prefer"; fonet[i] = "/prɪˈfɜːr/"; cesky[i] = "dávat přednost"; zvuk[i] = "prefer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2007; i++; id[i] = 1956; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "rain"; fonet[i] = "/reɪn/"; cesky[i] = "déšť"; zvuk[i] = "rain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2008; i++; id[i] = 1957; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "rainbow"; fonet[i] = "/ˈreɪnbəʊ/"; cesky[i] = "duha"; zvuk[i] = "rainbow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2009; i++; id[i] = 1958; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "seasons"; fonet[i] = "/ˈsiːzəns/"; cesky[i] = "roční období"; zvuk[i] = "seasons";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2010; i++; id[i] = 1959; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "ski"; fonet[i] = "/skiː/"; cesky[i] = "lyžovat"; zvuk[i] = "ski";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2011; i++; id[i] = 1960; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "skiing"; fonet[i] = "/ˈskiːɪŋ/"; cesky[i] = "lyžování"; zvuk[i] = "skiing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2012; i++; id[i] = 1961; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "snow"; fonet[i] = "/snəʊ/"; cesky[i] = "sníh"; zvuk[i] = "snow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2013; i++; id[i] = 1962; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "sound"; fonet[i] = "/saʊnd/"; cesky[i] = "znít"; zvuk[i] = "sound";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2014; i++; id[i] = 1963; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "spring"; fonet[i] = "/sprɪŋ/"; cesky[i] = "jaro"; zvuk[i] = "spring";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2015; i++; id[i] = 1964; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "storm"; fonet[i] = "/stɔːm/"; cesky[i] = "bouřka"; zvuk[i] = "storm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2016; i++; id[i] = 1965; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "summer"; fonet[i] = "/ˈsʌmər/"; cesky[i] = "léto"; zvuk[i] = "summer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2017; i++; id[i] = 1966; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "sun"; fonet[i] = "/sʌn/"; cesky[i] = "slunce"; zvuk[i] = "sun";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2018; i++; id[i] = 1967; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "sunny"; fonet[i] = "/ˈsʌni/"; cesky[i] = "slunečno"; zvuk[i] = "sunny";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2019; i++; id[i] = 1968; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "swim"; fonet[i] = "/swɪm/"; cesky[i] = "plavat"; zvuk[i] = "swim";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2020; i++; id[i] = 1969; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "swimming"; fonet[i] = "/ˈswɪmɪŋ/"; cesky[i] = "plavání"; zvuk[i] = "swimming";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2021; i++; id[i] = 1970; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "there"; fonet[i] = "/ðeər/"; cesky[i] = "tam"; zvuk[i] = "there";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2022; i++; id[i] = 1971; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "thunder"; fonet[i] = "/ˈθʌndər/"; cesky[i] = "hrom"; zvuk[i] = "thunder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2023; i++; id[i] = 1972; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "umbrella"; fonet[i] = "/ʌmˈbrelə/"; cesky[i] = "deštník"; zvuk[i] = "umbrella";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2024; i++; id[i] = 1973; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "warm"; fonet[i] = "/wɔːm/"; cesky[i] = "teplo"; zvuk[i] = "warm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2025; i++; id[i] = 1974; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "weather"; fonet[i] = "/ˈweðər/"; cesky[i] = "počasí"; zvuk[i] = "weather";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2026; i++; id[i] = 1975; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "windy"; fonet[i] = "/ˈwɪndi/"; cesky[i] = "větrno"; zvuk[i] = "windy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2027; i++; id[i] = 1976; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "winter"; fonet[i] = "/ˈwɪntər/"; cesky[i] = "zima (období)"; zvuk[i] = "winter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2028; i++; id[i] = 1977; xx = 1; idKurz[i] = 24; idLekce[i] = 64; ang[i] = "why"; fonet[i] = "/waɪ/"; cesky[i] = "proč"; zvuk[i] = "why";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2029; i++; id[i] = 1906; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "any"; fonet[i] = "/ˈeni/"; cesky[i] = "žádný"; zvuk[i] = "any";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2030; i++; id[i] = 1907; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "aunt"; fonet[i] = "/ɑːnt/"; cesky[i] = "teta"; zvuk[i] = "aunt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2031; i++; id[i] = 1908; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "big"; fonet[i] = "/bɪɡ/"; cesky[i] = "velký"; zvuk[i] = "big";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2032; i++; id[i] = 1909; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "brother"; fonet[i] = "/ˈbrʌðər/"; cesky[i] = "bratr"; zvuk[i] = "brother";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2033; i++; id[i] = 1910; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "brother-in-law"; fonet[i] = "/ˈbrʌðərɪnlɔː/"; cesky[i] = "švagr"; zvuk[i] = "brother-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2034; i++; id[i] = 1911; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "child"; fonet[i] = "/tʃaɪld/"; cesky[i] = "dítě"; zvuk[i] = "child";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2035; i++; id[i] = 1912; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "children"; fonet[i] = "/ˈtʃɪldrən/"; cesky[i] = "děti"; zvuk[i] = "children";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2036; i++; id[i] = 1913; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "cousin"; fonet[i] = "/ˈkʌzən/"; cesky[i] = "bratranec,sestřenice"; zvuk[i] = "cousin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2037; i++; id[i] = 1914; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "dad"; fonet[i] = "/dæd/"; cesky[i] = "tatínek, táta"; zvuk[i] = "dad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2038; i++; id[i] = 1915; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "daughter"; fonet[i] = "/ˈdɔːtər/"; cesky[i] = "dcera"; zvuk[i] = "daughter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2039; i++; id[i] = 1916; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "family"; fonet[i] = "/ˈfæməli/"; cesky[i] = "rodina"; zvuk[i] = "family";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2040; i++; id[i] = 1917; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "father"; fonet[i] = "/ˈfɑːðər/"; cesky[i] = "otec"; zvuk[i] = "father";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2041; i++; id[i] = 1918; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "father-in-law"; fonet[i] = "/ˈfɑːðərɪnlɔː/"; cesky[i] = "tchán"; zvuk[i] = "father-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2042; i++; id[i] = 1919; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "grandad"; fonet[i] = "/ˈɡrændæd/"; cesky[i] = "děda"; zvuk[i] = "grandad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2043; i++; id[i] = 1920; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "grandfather"; fonet[i] = "/ˈɡrænfɑːðər/"; cesky[i] = "dědeček"; zvuk[i] = "grandfather";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2044; i++; id[i] = 1921; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "grandma"; fonet[i] = "/ˈɡrænmɑː/"; cesky[i] = "babička (neformálně)"; zvuk[i] = "grandma";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2045; i++; id[i] = 1922; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "grandmother"; fonet[i] = "/ˈɡrænmʌðər/"; cesky[i] = "babička"; zvuk[i] = "grandmother";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2046; i++; id[i] = 1923; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "grandparents"; fonet[i] = "/ˈɡrænpeərənts/"; cesky[i] = "prarodiče"; zvuk[i] = "grandparents";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2047; i++; id[i] = 1924; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "just"; fonet[i] = "/dʒʌst/"; cesky[i] = "právě, zrovna"; zvuk[i] = "just";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2048; i++; id[i] = 1925; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "mother"; fonet[i] = "/ˈmʌðər/"; cesky[i] = "matka"; zvuk[i] = "mother";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2049; i++; id[i] = 1926; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "mother-in-law"; fonet[i] = "/ˈmʌðərɪnlɔː/"; cesky[i] = "tchýně"; zvuk[i] = "mother-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2050; i++; id[i] = 1927; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "mum"; fonet[i] = "/mʌm/"; cesky[i] = "maminka, máma"; zvuk[i] = "mum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2051; i++; id[i] = 1928; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "only"; fonet[i] = "/ˈəʊnli/"; cesky[i] = "pouze, jen"; zvuk[i] = "only";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2052; i++; id[i] = 1929; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "an only child"; fonet[i] = "/ˌəʊnli ˈtʃaɪld/"; cesky[i] = "jedináček"; zvuk[i] = "only-child";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2053; i++; id[i] = 1930; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "other"; fonet[i] = "/ˈʌðər/"; cesky[i] = "jiný, další"; zvuk[i] = "other";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2054; i++; id[i] = 1931; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "parents"; fonet[i] = "/ˈpeərənts/"; cesky[i] = "rodiče"; zvuk[i] = "parents";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2055; i++; id[i] = 1932; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "siblings"; fonet[i] = "/ˈsɪblɪŋs/"; cesky[i] = "sourozenci"; zvuk[i] = "siblings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2056; i++; id[i] = 1933; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "sister"; fonet[i] = "/ˈsɪstər/"; cesky[i] = "sestra"; zvuk[i] = "sister";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2057; i++; id[i] = 1934; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "sister-in-law"; fonet[i] = "/ˈsɪstərɪnlɔː/"; cesky[i] = "švagrová"; zvuk[i] = "sister-in-law";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2058; i++; id[i] = 1935; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "son"; fonet[i] = "/sʌn/"; cesky[i] = "syn"; zvuk[i] = "son";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2059; i++; id[i] = 1936; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "soon"; fonet[i] = "/suːn/"; cesky[i] = "brzy"; zvuk[i] = "soon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2060; i++; id[i] = 1937; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "uncle"; fonet[i] = "/ˈʌŋkəl/"; cesky[i] = "strýc, strejda"; zvuk[i] = "uncle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2061; i++; id[i] = 1938; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "visit"; fonet[i] = "/ˈvɪzɪt/"; cesky[i] = "navštívit"; zvuk[i] = "visit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2062; i++; id[i] = 1939; xx = 1; idKurz[i] = 24; idLekce[i] = 65; ang[i] = "young"; fonet[i] = "/jʌŋ/"; cesky[i] = "mladý"; zvuk[i] = "young";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2063; i++; id[i] = 2010; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "block of flats"; fonet[i] = "/blɒk əv ˈflæts/"; cesky[i] = "panelák"; zvuk[i] = "block-of-flats";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2064; i++; id[i] = 2011; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "busy"; fonet[i] = "/ˈbɪzi/"; cesky[i] = "hektický, rušný"; zvuk[i] = "busy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2065; i++; id[i] = 2012; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "centre"; fonet[i] = "/ˈsentə/"; cesky[i] = "centrum, střed"; zvuk[i] = "centre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2066; i++; id[i] = 2013; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "city"; fonet[i] = "/ˈsɪti/"; cesky[i] = "město"; zvuk[i] = "city";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2067; i++; id[i] = 2014; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "close"; fonet[i] = "/kləʊz/"; cesky[i] = "blízko, blízký"; zvuk[i] = "close";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2068; i++; id[i] = 2015; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "closer"; fonet[i] = "/ˈkləʊsə/"; cesky[i] = "blíž, bližší"; zvuk[i] = "closer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2069; i++; id[i] = 2016; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "cool"; fonet[i] = "/kuːl/"; cesky[i] = "super"; zvuk[i] = "cool";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2070; i++; id[i] = 2017; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "countryside"; fonet[i] = "/ˈkʌntrisaɪd/"; cesky[i] = "venkov"; zvuk[i] = "countryside";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2071; i++; id[i] = 2018; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "detached"; fonet[i] = "/dɪˈtætʃt/"; cesky[i] = "samostatně stojící"; zvuk[i] = "detached";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2072; i++; id[i] = 2019; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "flat"; fonet[i] = "/flæt/"; cesky[i] = "byt"; zvuk[i] = "flat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2073; i++; id[i] = 2020; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "floor"; fonet[i] = "/flɔː/"; cesky[i] = "poschodí, patro"; zvuk[i] = "floor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2074; i++; id[i] = 2021; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "friend"; fonet[i] = "/frend/"; cesky[i] = "kamarád/ka"; zvuk[i] = "friend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2075; i++; id[i] = 2022; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "ground floor"; fonet[i] = "/ɡraʊnd flɔː/"; cesky[i] = "přízemí"; zvuk[i] = "ground-floor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2076; i++; id[i] = 2023; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "have"; fonet[i] = "/hæv/"; cesky[i] = "mít, vlastnit"; zvuk[i] = "have";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2077; i++; id[i] = 2024; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "house"; fonet[i] = "/haʊs/"; cesky[i] = "dům"; zvuk[i] = "house";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2078; i++; id[i] = 2025; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "lift"; fonet[i] = "/lɪft/"; cesky[i] = "výtah"; zvuk[i] = "lift";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2079; i++; id[i] = 2026; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "live"; fonet[i] = "/lɪv/"; cesky[i] = "bydlet, žít"; zvuk[i] = "live";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2080; i++; id[i] = 2027; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "modern"; fonet[i] = "/ˈmɒdən/"; cesky[i] = "moderní"; zvuk[i] = "modern";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2081; i++; id[i] = 2028; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "need"; fonet[i] = "/niːd/"; cesky[i] = "potřebovat"; zvuk[i] = "need";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2082; i++; id[i] = 2029; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "new"; fonet[i] = "/njuː/"; cesky[i] = "nový"; zvuk[i] = "new";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2083; i++; id[i] = 2030; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "quiet"; fonet[i] = "/ˈkwaɪət/"; cesky[i] = "tichý, klidný"; zvuk[i] = "quiet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2084; i++; id[i] = 2031; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "semi-detached"; fonet[i] = "/ˌsemi dɪˈtætʃt/"; cesky[i] = "půl(domek)"; zvuk[i] = "semi-detached";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2085; i++; id[i] = 2032; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "small"; fonet[i] = "/smɔːl/"; cesky[i] = "malý"; zvuk[i] = "small";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2086; i++; id[i] = 2033; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "stairs"; fonet[i] = "/steəz/"; cesky[i] = "schody, schodiště"; zvuk[i] = "stairs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2087; i++; id[i] = 2034; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "that"; fonet[i] = "/ðæt/"; cesky[i] = "to, toto"; zvuk[i] = "that";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2088; i++; id[i] = 2035; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "use"; fonet[i] = "/juːz/"; cesky[i] = "použít, užívat"; zvuk[i] = "use";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2089; i++; id[i] = 2036; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "want to"; fonet[i] = "/wɒnt tə/"; cesky[i] = "chít"; zvuk[i] = "want-to";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2090; i++; id[i] = 2037; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "was"; fonet[i] = "/wɒz/"; cesky[i] = "byl/a"; zvuk[i] = "was";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2091; i++; id[i] = 2038; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "with"; fonet[i] = "/wɪð/"; cesky[i] = "s"; zvuk[i] = "with";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2092; i++; id[i] = 2039; xx = 1; idKurz[i] = 24; idLekce[i] = 66; ang[i] = "work"; fonet[i] = "/wɜːk/"; cesky[i] = "práce"; zvuk[i] = "work";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2093; i++; id[i] = 2202; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "also"; fonet[i] = "/ˈɔːlsəʊ/"; cesky[i] = "také"; zvuk[i] = "also";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2094; i++; id[i] = 2203; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "armchair"; fonet[i] = "/ˈɑːmtʃeər/"; cesky[i] = "křeslo"; zvuk[i] = "armchair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2095; i++; id[i] = 2204; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "balcony"; fonet[i] = "/ˈbælkəni/"; cesky[i] = "balkón"; zvuk[i] = "balcony";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2096; i++; id[i] = 2205; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "bath"; fonet[i] = "/bɑːθ/"; cesky[i] = "vana"; zvuk[i] = "bath";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2097; i++; id[i] = 2206; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "bathroom"; fonet[i] = "/ˈbɑːθruːm/"; cesky[i] = "koupelna"; zvuk[i] = "bathroom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2098; i++; id[i] = 2207; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "bed"; fonet[i] = "/bed/"; cesky[i] = "postel"; zvuk[i] = "bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2099; i++; id[i] = 2208; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "bedroom"; fonet[i] = "/ˈbedruːm/"; cesky[i] = "ložnice"; zvuk[i] = "bedroom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2100; i++; id[i] = 2209; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "bedside table"; fonet[i] = "/ˌbedsaɪd ˈteɪbəl/"; cesky[i] = "noční stolek"; zvuk[i] = "bedside-table";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2101; i++; id[i] = 2210; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "bin"; fonet[i] = "/bɪn/"; cesky[i] = "odpadkový koš"; zvuk[i] = "bin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2102; i++; id[i] = 2211; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "bookshelf"; fonet[i] = "/ˈbʊkʃelf/"; cesky[i] = "police na knihy"; zvuk[i] = "bookshelf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2103; i++; id[i] = 2212; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "carpet"; fonet[i] = "/ˈkɑːpɪt/"; cesky[i] = "koberec"; zvuk[i] = "carpet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2104; i++; id[i] = 2213; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "chair"; fonet[i] = "/tʃeə/"; cesky[i] = "židle"; zvuk[i] = "chair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2105; i++; id[i] = 2214; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "coffee table"; fonet[i] = "/ˈkɒfi ˌteɪbəl/"; cesky[i] = "čajový stolek"; zvuk[i] = "coffee-table";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2106; i++; id[i] = 2215; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "computer"; fonet[i] = "/kəmˈpjuːtər/"; cesky[i] = "počítač"; zvuk[i] = "computer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2107; i++; id[i] = 2216; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "cooker"; fonet[i] = "/ˈkʊkə/"; cesky[i] = "sporák, vařič"; zvuk[i] = "cooker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2108; i++; id[i] = 2217; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "couch"; fonet[i] = "/kaʊtʃ/"; cesky[i] = "gauč"; zvuk[i] = "couch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2109; i++; id[i] = 2218; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "cupboard"; fonet[i] = "/ˈkʌbəd/"; cesky[i] = "kredenc"; zvuk[i] = "cupboard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2110; i++; id[i] = 2219; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "desk"; fonet[i] = "/desk/"; cesky[i] = "psací stůl"; zvuk[i] = "desk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2111; i++; id[i] = 2220; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "dishwasher"; fonet[i] = "/ˈdɪʃˌwɒʃə/"; cesky[i] = "myčka"; zvuk[i] = "dishwasher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2112; i++; id[i] = 2221; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "door"; fonet[i] = "/dɔː/"; cesky[i] = "dveře"; zvuk[i] = "door";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2113; i++; id[i] = 2222; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "drawer"; fonet[i] = "/drɔːə/"; cesky[i] = "šuplík"; zvuk[i] = "drawer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2114; i++; id[i] = 2223; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "freezer"; fonet[i] = "/ˈfriː.zə/"; cesky[i] = "mrazák"; zvuk[i] = "freezer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2115; i++; id[i] = 2224; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "fridge"; fonet[i] = "/frɪdʒ/"; cesky[i] = "lednice"; zvuk[i] = "fridge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2116; i++; id[i] = 2225; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "furniture"; fonet[i] = "/ˈfɜːnɪtʃər/"; cesky[i] = "nábytek"; zvuk[i] = "furniture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2117; i++; id[i] = 2226; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "good luck"; fonet[i] = "/ɡʊd lʌk/"; cesky[i] = "hodně štěstí"; zvuk[i] = "good-luck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2118; i++; id[i] = 2227; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "hall"; fonet[i] = "/hɔːl/"; cesky[i] = "chodba"; zvuk[i] = "hall";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2119; i++; id[i] = 2228; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "kitchen"; fonet[i] = "/ˈkɪtʃən/"; cesky[i] = "kuchyně"; zvuk[i] = "kitchen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2120; i++; id[i] = 2229; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "lamp"; fonet[i] = "/læmp/"; cesky[i] = "lampa"; zvuk[i] = "lamp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2121; i++; id[i] = 2230; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "laptop"; fonet[i] = "/ˈlæptɒp/"; cesky[i] = "notebook, přenosný počítač"; zvuk[i] = "laptop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2122; i++; id[i] = 2231; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "light"; fonet[i] = "/laɪt/"; cesky[i] = "světlo"; zvuk[i] = "light";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2123; i++; id[i] = 2232; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "living room"; fonet[i] = "/ˈlɪvɪŋ ˌruːm/"; cesky[i] = "obývací pokoj"; zvuk[i] = "living-room";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2124; i++; id[i] = 2233; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "luck"; fonet[i] = "/lʌk/"; cesky[i] = "štěstí"; zvuk[i] = "luck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2125; i++; id[i] = 2234; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "mirror"; fonet[i] = "/ˈmɪrə/"; cesky[i] = "zrcadlo"; zvuk[i] = "mirror";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2126; i++; id[i] = 2235; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "oven"; fonet[i] = "/ˈʌvən/"; cesky[i] = "trouba"; zvuk[i] = "oven";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2127; i++; id[i] = 2236; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "picture"; fonet[i] = "/ˈpɪktʃər/"; cesky[i] = "obraz"; zvuk[i] = "picture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2128; i++; id[i] = 2237; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "put up"; fonet[i] = "/pʊt ʌp/"; cesky[i] = "pověsit"; zvuk[i] = "put-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2129; i++; id[i] = 2238; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "room"; fonet[i] = "/ruːm/"; cesky[i] = "pokoj"; zvuk[i] = "room";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2130; i++; id[i] = 2239; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "sink"; fonet[i] = "/sɪŋk/"; cesky[i] = "umyvadlo"; zvuk[i] = "sink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2131; i++; id[i] = 2240; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "shelf"; fonet[i] = "/ʃelf/"; cesky[i] = "police"; zvuk[i] = "shelf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2132; i++; id[i] = 2241; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "shower"; fonet[i] = "/ʃaʊə/"; cesky[i] = "sprcha"; zvuk[i] = "shower";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2133; i++; id[i] = 2242; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "still"; fonet[i] = "/stɪl/"; cesky[i] = "pořád, ještě"; zvuk[i] = "still";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2134; i++; id[i] = 2243; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "table"; fonet[i] = "/ˈteɪbəl/"; cesky[i] = "stůl"; zvuk[i] = "table";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2135; i++; id[i] = 2244; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "toilet"; fonet[i] = "/ˈtɔɪ.lət/"; cesky[i] = "záchod"; zvuk[i] = "toilet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2136; i++; id[i] = 2245; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "TV"; fonet[i] = "/ˌtiːˈviː/"; cesky[i] = "televize"; zvuk[i] = "tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2137; i++; id[i] = 2246; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "wall"; fonet[i] = "/wɔːl/"; cesky[i] = "zeď"; zvuk[i] = "wall";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2138; i++; id[i] = 2247; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "wallpaper"; fonet[i] = "/ˈwɔːlˌpeɪpə/"; cesky[i] = "plakát"; zvuk[i] = "wallpaper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2139; i++; id[i] = 2248; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "wardrobe"; fonet[i] = "/ˈwɔːdrəʊb/"; cesky[i] = "skříň"; zvuk[i] = "wardrobe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2140; i++; id[i] = 2249; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "washing machine"; fonet[i] = "/ˈwɒʃɪŋ məˌʃiːn/"; cesky[i] = "pračka"; zvuk[i] = "washing-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2141; i++; id[i] = 2250; xx = 1; idKurz[i] = 24; idLekce[i] = 67; ang[i] = "window"; fonet[i] = "/ˈwɪndəʊ/"; cesky[i] = "okno"; zvuk[i] = "window";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2142; i++; id[i] = 2251; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "boring"; fonet[i] = "/ˈbɔːrɪŋ/"; cesky[i] = "nudný"; zvuk[i] = "boring";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2143; i++; id[i] = 2252; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "clean"; fonet[i] = "/kliːn/"; cesky[i] = "čistit, vyčistit"; zvuk[i] = "clean";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2144; i++; id[i] = 2253; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "dirty"; fonet[i] = "/ˈdɜːti/"; cesky[i] = "špinavý"; zvuk[i] = "dirty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2145; i++; id[i] = 2254; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "dishes"; fonet[i] = "/ˈdɪʃɪz/"; cesky[i] = "nádobí"; zvuk[i] = "dishes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2146; i++; id[i] = 2255; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "do the washing"; fonet[i] = "/duː ðə ˈwɒʃɪŋ/"; cesky[i] = "prát prádlo"; zvuk[i] = "do-the-washing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2147; i++; id[i] = 2256; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "dry"; fonet[i] = "/draɪ/"; cesky[i] = "suchý"; zvuk[i] = "dry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2148; i++; id[i] = 2257; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "dust"; fonet[i] = "/dʌst/"; cesky[i] = "utírat prach"; zvuk[i] = "dust";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2149; i++; id[i] = 2258; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "hard"; fonet[i] = "/hɑːd/"; cesky[i] = "těžký, tvrdý"; zvuk[i] = "hard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2150; i++; id[i] = 2259; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "housework"; fonet[i] = "/ˈhaʊswɜːk/"; cesky[i] = "domácí práce"; zvuk[i] = "housework";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2151; i++; id[i] = 2260; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "iron"; fonet[i] = "/aɪən/"; cesky[i] = "žehlit"; zvuk[i] = "iron";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2152; i++; id[i] = 2261; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "mop"; fonet[i] = "/mɒp/"; cesky[i] = "vytírat"; zvuk[i] = "mop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2153; i++; id[i] = 2262; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "then"; fonet[i] = "/ðen/"; cesky[i] = "poté, pak"; zvuk[i] = "then";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2154; i++; id[i] = 2263; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "thing"; fonet[i] = "/θɪŋ/"; cesky[i] = "věc"; zvuk[i] = "thing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2155; i++; id[i] = 2264; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "tidy"; fonet[i] = "/ˈtaɪdi/"; cesky[i] = "uklízet"; zvuk[i] = "tidy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2156; i++; id[i] = 2265; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "vacuum"; fonet[i] = "/ˈvækjuːm/"; cesky[i] = "vysávat"; zvuk[i] = "vacuum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2157; i++; id[i] = 2266; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "vacuum cleaner"; fonet[i] = "/ˈvækjuːm ˌkliːnə/"; cesky[i] = "vysavač"; zvuk[i] = "vacuum-cleaner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2158; i++; id[i] = 2267; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "wash up"; fonet[i] = "/wɒʃ ʌp/"; cesky[i] = "umývat nádobí"; zvuk[i] = "wash-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2159; i++; id[i] = 2268; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "washing"; fonet[i] = "/ˈwɒʃ.ɪŋ/"; cesky[i] = "mytí, umývání"; zvuk[i] = "washing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2160; i++; id[i] = 2576; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "broom"; fonet[i] = "/bruːm/"; cesky[i] = "koště"; zvuk[i] = "broom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2161; i++; id[i] = 2577; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "brush"; fonet[i] = "/brʌʃ/"; cesky[i] = "smetáček"; zvuk[i] = "brush";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2162; i++; id[i] = 2578; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "dustpan"; fonet[i] = "/ˈdʌstpæn/"; cesky[i] = "lopatka"; zvuk[i] = "dust-pan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2163; i++; id[i] = 2579; xx = 1; idKurz[i] = 24; idLekce[i] = 68; ang[i] = "sweep"; fonet[i] = "/swiːp/"; cesky[i] = "zametat"; zvuk[i] = "sweep";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2164; i++; id[i] = 2269; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "angry"; fonet[i] = "/ˈæŋɡri/"; cesky[i] = "naštvaný, rozzlobený"; zvuk[i] = "angry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2165; i++; id[i] = 2270; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "bills"; fonet[i] = "/bɪlz/"; cesky[i] = "účty"; zvuk[i] = "bills";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2166; i++; id[i] = 2271; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "electricity"; fonet[i] = "/ˌelɪkˈtrɪsəti/"; cesky[i] = "elektřina"; zvuk[i] = "electricity";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2167; i++; id[i] = 2272; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "expensive"; fonet[i] = "/ɪkˈspensɪv/"; cesky[i] = "drahý"; zvuk[i] = "expensive";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2168; i++; id[i] = 2273; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "gas"; fonet[i] = "/ɡæs/"; cesky[i] = "plyn"; zvuk[i] = "gas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2169; i++; id[i] = 2274; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "landlord"; fonet[i] = "/ˈlændlɔːd/"; cesky[i] = "bytný"; zvuk[i] = "landlord";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2170; i++; id[i] = 2275; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "money"; fonet[i] = "/ˈmʌni/"; cesky[i] = "peníze"; zvuk[i] = "money";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2171; i++; id[i] = 2276; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "mortgage"; fonet[i] = "/ˈmɔːɡɪdʒ/"; cesky[i] = "hypotéka"; zvuk[i] = "mortgage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2172; i++; id[i] = 2277; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "no"; fonet[i] = "/nəʊ/"; cesky[i] = "ne, žádný"; zvuk[i] = "no";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2173; i++; id[i] = 2278; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "pay"; fonet[i] = "/peɪ/"; cesky[i] = "zaplatit, platit"; zvuk[i] = "pay";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2174; i++; id[i] = 2279; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "rent"; fonet[i] = "/rent/"; cesky[i] = "nájem"; zvuk[i] = "rent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2175; i++; id[i] = 2280; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "to rent"; fonet[i] = "/tə rent/"; cesky[i] = "pronajmout"; zvuk[i] = "to-rent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2176; i++; id[i] = 2281; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "this"; fonet[i] = "/ðɪs/"; cesky[i] = "tento"; zvuk[i] = "this";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2177; i++; id[i] = 2282; xx = 1; idKurz[i] = 24; idLekce[i] = 69; ang[i] = "water"; fonet[i] = "/ˈwɔːtə/"; cesky[i] = "voda"; zvuk[i] = "water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2178; i++; id[i] = 2283; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "apple"; fonet[i] = "/ˈæpəl/"; cesky[i] = "jablko"; zvuk[i] = "apple";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2179; i++; id[i] = 2284; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "apricot"; fonet[i] = "/ˈeɪprɪkɒt/"; cesky[i] = "meruňka"; zvuk[i] = "apricot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2180; i++; id[i] = 2285; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "bacon"; fonet[i] = "/ˈbeɪkən/"; cesky[i] = "slanina"; zvuk[i] = "bacon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2181; i++; id[i] = 2286; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "banana"; fonet[i] = "/bəˈnɑːnə/"; cesky[i] = "banán"; zvuk[i] = "banana";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2182; i++; id[i] = 2287; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "basil"; fonet[i] = "/ˈbæzəl/"; cesky[i] = "bazalka"; zvuk[i] = "basil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2183; i++; id[i] = 2288; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "beans"; fonet[i] = "/biːnz/"; cesky[i] = "fazole"; zvuk[i] = "beans";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2184; i++; id[i] = 2289; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "beef"; fonet[i] = "/biːf/"; cesky[i] = "hovězí maso"; zvuk[i] = "beef";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2185; i++; id[i] = 2290; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "beer"; fonet[i] = "/bɪər/"; cesky[i] = "pivo"; zvuk[i] = "beer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2186; i++; id[i] = 2291; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "beetroot"; fonet[i] = "/ˈbiːtruːt/"; cesky[i] = "červená řepa"; zvuk[i] = "beetroot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2187; i++; id[i] = 2292; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "biscuit"; fonet[i] = "/ˈbɪskɪt/"; cesky[i] = "sušenka, oplatka"; zvuk[i] = "biscuit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2188; i++; id[i] = 2293; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "bitter"; fonet[i] = "/ˈbɪtə/"; cesky[i] = "hořký"; zvuk[i] = "bitter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2189; i++; id[i] = 2294; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "blackberry"; fonet[i] = "/ˈblækbəri/"; cesky[i] = "ostružina"; zvuk[i] = "blackberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2190; i++; id[i] = 2295; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "blackcurrant"; fonet[i] = "/ˌblækˈkʌrənt/"; cesky[i] = "černý rybíz"; zvuk[i] = "blackcurrant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2191; i++; id[i] = 2296; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "blueberry"; fonet[i] = "/ˈbluːˌberi/"; cesky[i] = "borůvka"; zvuk[i] = "blueberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2192; i++; id[i] = 2297; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "bread"; fonet[i] = "/bred/"; cesky[i] = "chléb"; zvuk[i] = "bread";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2193; i++; id[i] = 2298; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "breakfast"; fonet[i] = "/ˈbrekfəst/"; cesky[i] = "snídaně"; zvuk[i] = "breakfast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2194; i++; id[i] = 2299; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "broccoli"; fonet[i] = "/ˈbrɒkəli/"; cesky[i] = "brokolice"; zvuk[i] = "broccoli";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2195; i++; id[i] = 2300; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "butter"; fonet[i] = "/ˈbʌtər/"; cesky[i] = "máslo"; zvuk[i] = "butter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2196; i++; id[i] = 2301; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cabbage"; fonet[i] = "/ˈkæbɪdʒ/"; cesky[i] = "zelí"; zvuk[i] = "cabbage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2197; i++; id[i] = 2302; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cake"; fonet[i] = "/keɪk/"; cesky[i] = "koláč, dort"; zvuk[i] = "cake";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2198; i++; id[i] = 2303; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "carrot"; fonet[i] = "/ˈkærət/"; cesky[i] = "mrkev"; zvuk[i] = "carrot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2199; i++; id[i] = 2304; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "carp"; fonet[i] = "/kɑːp/"; cesky[i] = "kapr"; zvuk[i] = "carp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2200; i++; id[i] = 2305; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cauliflower"; fonet[i] = "/ˈkɒlɪˌflaʊər/"; cesky[i] = "květák"; zvuk[i] = "cauliflower";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2201; i++; id[i] = 2306; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "celery"; fonet[i] = "/ˈseləri/"; cesky[i] = "celer"; zvuk[i] = "celery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2202; i++; id[i] = 2307; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "champagne"; fonet[i] = "/ʃæmˈpeɪn/"; cesky[i] = "šampaňské"; zvuk[i] = "champagne";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2203; i++; id[i] = 2308; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cheese"; fonet[i] = "/tʃiːz/"; cesky[i] = "sýr"; zvuk[i] = "cheese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2204; i++; id[i] = 2309; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cherry"; fonet[i] = "/ˈtʃeri/"; cesky[i] = "třešeň"; zvuk[i] = "cherry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2205; i++; id[i] = 2310; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "chicken"; fonet[i] = "/ˈtʃɪkɪn/"; cesky[i] = "kuře, kuřecí maso"; zvuk[i] = "chicken";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2206; i++; id[i] = 2311; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "chips"; fonet[i] = "/tʃɪps/"; cesky[i] = "hranolky"; zvuk[i] = "chips";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2207; i++; id[i] = 2312; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "chives"; fonet[i] = "/tʃaɪvz/"; cesky[i] = "pažitka"; zvuk[i] = "chives";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2208; i++; id[i] = 2313; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "chocolate"; fonet[i] = "/ˈtʃɒklət/"; cesky[i] = "čokoláda"; zvuk[i] = "chocolate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2209; i++; id[i] = 2314; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cocktail"; fonet[i] = "/ˈkɒkteɪl/"; cesky[i] = "koktejl"; zvuk[i] = "cocktail";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2210; i++; id[i] = 2315; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "coconut"; fonet[i] = "/ˈkəʊkənʌt/"; cesky[i] = "kokos"; zvuk[i] = "coconut";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2211; i++; id[i] = 2316; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "coffee"; fonet[i] = "/ˈkɒfi/"; cesky[i] = "káva"; zvuk[i] = "coffee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2212; i++; id[i] = 2317; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cold"; fonet[i] = "/kəʊld/"; cesky[i] = "studený"; zvuk[i] = "cold";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2213; i++; id[i] = 2318; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "corn"; fonet[i] = "/kɔːn/"; cesky[i] = "kukuřice"; zvuk[i] = "corn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2214; i++; id[i] = 2319; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "courgette"; fonet[i] = "/kɔːˈʒet/"; cesky[i] = "cuketa"; zvuk[i] = "courgette";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2215; i++; id[i] = 2320; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "couscous"; fonet[i] = "/ˈkuːskuːs/"; cesky[i] = "kuskus"; zvuk[i] = "couscous";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2216; i++; id[i] = 2321; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "cream"; fonet[i] = "/kriːm/"; cesky[i] = "smetana"; zvuk[i] = "cream";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2217; i++; id[i] = 2322; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "crisps"; fonet[i] = "/krɪsps/"; cesky[i] = "chipsy, brambůrky"; zvuk[i] = "crisps";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2218; i++; id[i] = 2323; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "dairy product"; fonet[i] = "/ˈdeəri ˈprɒdʌkt/"; cesky[i] = "mléčný výrobek"; zvuk[i] = "dairy-product";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2219; i++; id[i] = 2324; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "dinner"; fonet[i] = "/ˈdɪnə/"; cesky[i] = "večeře"; zvuk[i] = "dinner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2220; i++; id[i] = 2325; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "dumpling"; fonet[i] = "/ˈdʌmplɪŋ/"; cesky[i] = "knedlík"; zvuk[i] = "dumpling";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2221; i++; id[i] = 2326; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "eat"; fonet[i] = "/iːt/"; cesky[i] = "jíst"; zvuk[i] = "eat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2222; i++; id[i] = 2327; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "eggs"; fonet[i] = "/eɡ/"; cesky[i] = "vajíčka"; zvuk[i] = "eggs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2223; i++; id[i] = 2328; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "fish"; fonet[i] = "/fɪʃ/"; cesky[i] = "ryba"; zvuk[i] = "fish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2224; i++; id[i] = 2329; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "flour"; fonet[i] = "/flaʊə/"; cesky[i] = "mouka"; zvuk[i] = "flour";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2225; i++; id[i] = 2330; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "fruit"; fonet[i] = "/fruːt/"; cesky[i] = "ovoce"; zvuk[i] = "fruit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2226; i++; id[i] = 2331; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "garlic"; fonet[i] = "/ˈɡɑːlɪk/"; cesky[i] = "česnek"; zvuk[i] = "garlic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2227; i++; id[i] = 2332; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "grapes"; fonet[i] = "/ɡreɪps/"; cesky[i] = "hroznové víno"; zvuk[i] = "grapes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2228; i++; id[i] = 2333; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "ham"; fonet[i] = "/hæm/"; cesky[i] = "šunka"; zvuk[i] = "ham";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2229; i++; id[i] = 2334; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "horseradish"; fonet[i] = "/ˈhɔːsˌrædɪʃ/"; cesky[i] = "křen"; zvuk[i] = "horseradish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2230; i++; id[i] = 2335; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "hot"; fonet[i] = "/hɒt/"; cesky[i] = "horký"; zvuk[i] = "hot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2231; i++; id[i] = 2336; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "hot meal"; fonet[i] = "/hɒt mɪəl/"; cesky[i] = "teplé jídlo"; zvuk[i] = "hot-meal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2232; i++; id[i] = 2337; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "ice cream"; fonet[i] = "/ˌaɪs ˈkriːm/"; cesky[i] = "zmrzlina"; zvuk[i] = "ice-cream";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2233; i++; id[i] = 2338; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "jam"; fonet[i] = "/dʒæm/"; cesky[i] = "džem"; zvuk[i] = "jam";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2234; i++; id[i] = 2339; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "juice"; fonet[i] = "/dʒuːs/"; cesky[i] = "džus"; zvuk[i] = "juice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2235; i++; id[i] = 2340; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "ketchup"; fonet[i] = "/ˈketʃʌp/"; cesky[i] = "kečup"; zvuk[i] = "ketchup";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2236; i++; id[i] = 2341; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "lamb"; fonet[i] = "/læm/"; cesky[i] = "jehněčí"; zvuk[i] = "lamb";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2237; i++; id[i] = 2342; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "lemon"; fonet[i] = "/ˈlemən/"; cesky[i] = "citrón"; zvuk[i] = "lemon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2238; i++; id[i] = 2343; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "lemonade"; fonet[i] = "/ˌleməˈneɪd/"; cesky[i] = "citronáda"; zvuk[i] = "lemonade";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2239; i++; id[i] = 2344; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "lettuce"; fonet[i] = "/ˈletɪs/"; cesky[i] = "hlávkový salát"; zvuk[i] = "lettuce";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2240; i++; id[i] = 2345; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "lime"; fonet[i] = "/laɪm/"; cesky[i] = "limetka"; zvuk[i] = "lime";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2241; i++; id[i] = 2346; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "lunch"; fonet[i] = "/lʌntʃ/"; cesky[i] = "oběd"; zvuk[i] = "lunch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2242; i++; id[i] = 2347; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "mango"; fonet[i] = "/ˈmæŋɡəʊ/"; cesky[i] = "mango"; zvuk[i] = "mango";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2243; i++; id[i] = 2348; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "marjoram"; fonet[i] = "/ˈmɑːdʒərəm/"; cesky[i] = "mojoránka"; zvuk[i] = "marjoram";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2244; i++; id[i] = 2349; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "mashed potatoes"; fonet[i] = "/ˌmæʃt pəˈteɪtəʊz/"; cesky[i] = "bramborová kaše"; zvuk[i] = "mashed-potatoes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2245; i++; id[i] = 2350; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "mayonnaise"; fonet[i] = "/ˌmeɪəˈneɪz/"; cesky[i] = "majonéza"; zvuk[i] = "mayonnaise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2246; i++; id[i] = 2351; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "meal"; fonet[i] = "/mɪəl/"; cesky[i] = "jídlo"; zvuk[i] = "meal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2247; i++; id[i] = 2352; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "meat"; fonet[i] = "/miːt/"; cesky[i] = "maso"; zvuk[i] = "meat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2248; i++; id[i] = 2353; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "melon"; fonet[i] = "/ˈmelən/"; cesky[i] = "meloun"; zvuk[i] = "melon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2249; i++; id[i] = 2354; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "milk"; fonet[i] = "/mɪlk/"; cesky[i] = "mléko"; zvuk[i] = "milk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2250; i++; id[i] = 2355; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "mincemeat"; fonet[i] = "/ˈmɪnsmiːt/"; cesky[i] = "mleté maso"; zvuk[i] = "mincemeat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2251; i++; id[i] = 2356; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "mushroom"; fonet[i] = "/ˈmʌʃruːm/"; cesky[i] = "houba"; zvuk[i] = "mushroom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2252; i++; id[i] = 2357; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "mustard"; fonet[i] = "/ˈmʌstəd/"; cesky[i] = "hořčice"; zvuk[i] = "mustard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2253; i++; id[i] = 2358; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "oil"; fonet[i] = "/ɔɪl/"; cesky[i] = "olej"; zvuk[i] = "oil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2254; i++; id[i] = 2359; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "onion"; fonet[i] = "/ˈʌnjən/"; cesky[i] = "cibule"; zvuk[i] = "onion";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2255; i++; id[i] = 2360; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "orange"; fonet[i] = "/ˈɒrɪndʒ/"; cesky[i] = "pomeranč"; zvuk[i] = "orange";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2256; i++; id[i] = 2361; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "parsley"; fonet[i] = "/ˈpɑːsli/"; cesky[i] = "petžel"; zvuk[i] = "parsley";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2257; i++; id[i] = 2362; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "pasta"; fonet[i] = "/ˈpæstə/"; cesky[i] = "těstoviny"; zvuk[i] = "pasta";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2258; i++; id[i] = 2363; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "peach"; fonet[i] = "/piːtʃ/"; cesky[i] = "broskev"; zvuk[i] = "peach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2259; i++; id[i] = 2364; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "pear"; fonet[i] = "/peə/"; cesky[i] = "hruška"; zvuk[i] = "pear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2260; i++; id[i] = 2365; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "peas"; fonet[i] = "/piːz/"; cesky[i] = "hrášek"; zvuk[i] = "peas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2261; i++; id[i] = 2366; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "pepper"; fonet[i] = "/ˈpepə/"; cesky[i] = "pepř, paprika"; zvuk[i] = "pepper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2262; i++; id[i] = 2367; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "pickles"; fonet[i] = "/ˈpɪkəlz/"; cesky[i] = "kyselé okurky"; zvuk[i] = "pickles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2263; i++; id[i] = 2368; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "pineapple"; fonet[i] = "/ˈpaɪnˌæpəl/"; cesky[i] = "ananas"; zvuk[i] = "pineapple";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2264; i++; id[i] = 2369; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "plum"; fonet[i] = "/plʌm/"; cesky[i] = "švestka"; zvuk[i] = "plum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2265; i++; id[i] = 2370; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "popcorn"; fonet[i] = "/ˈpɒpkɔːn/"; cesky[i] = "popcorn"; zvuk[i] = "popcorn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2266; i++; id[i] = 2371; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "pork"; fonet[i] = "/pɔːk/"; cesky[i] = "vepřové maso"; zvuk[i] = "pork";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2267; i++; id[i] = 2372; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "porridge"; fonet[i] = "/ˈpɒrɪdʒ/"; cesky[i] = "ovesná kaše"; zvuk[i] = "porridge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2268; i++; id[i] = 2373; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "potatoes"; fonet[i] = "/pəˈteɪtəʊz/"; cesky[i] = "brambory"; zvuk[i] = "potatoes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2269; i++; id[i] = 2374; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "potato salad"; fonet[i] = "/pəˌteɪtəʊ ˈsæləd/"; cesky[i] = "bramborový salát"; zvuk[i] = "potato-salad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2270; i++; id[i] = 2375; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "radish"; fonet[i] = "/ˈrædɪʃ/"; cesky[i] = "ředkvičky"; zvuk[i] = "radish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2271; i++; id[i] = 2376; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "raspberry"; fonet[i] = "/ˈrɑːzbəri/"; cesky[i] = "malina"; zvuk[i] = "raspberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2272; i++; id[i] = 2377; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "redcurrant"; fonet[i] = "/ˈredˌkʌrənt/"; cesky[i] = "červený rybíz"; zvuk[i] = "redcurrant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2273; i++; id[i] = 2378; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "rice"; fonet[i] = "/raɪs/"; cesky[i] = "rýže"; zvuk[i] = "rice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2274; i++; id[i] = 2379; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "rum"; fonet[i] = "/rʌm/"; cesky[i] = "rum"; zvuk[i] = "rum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2275; i++; id[i] = 2380; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "salad"; fonet[i] = "/ˈsæləd/"; cesky[i] = "salát"; zvuk[i] = "salad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2276; i++; id[i] = 2381; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "salami"; fonet[i] = "/səˈlɑːmi/"; cesky[i] = "salám"; zvuk[i] = "salami";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2277; i++; id[i] = 2382; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "salmon"; fonet[i] = "/ˈsæmən/"; cesky[i] = "losos"; zvuk[i] = "salmon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2278; i++; id[i] = 2383; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "salt"; fonet[i] = "/sɒlt/"; cesky[i] = "sůl"; zvuk[i] = "salt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2279; i++; id[i] = 2384; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "salty"; fonet[i] = "/ˈsɒlti/"; cesky[i] = "slaný"; zvuk[i] = "salty";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2280; i++; id[i] = 2385; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "sandwich"; fonet[i] = "/ˈsænwɪdʒ/"; cesky[i] = "sedvič"; zvuk[i] = "sandwich";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2281; i++; id[i] = 2386; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "seafood"; fonet[i] = "/ˈsiːfuːd/"; cesky[i] = "mořské plody"; zvuk[i] = "seafood";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2282; i++; id[i] = 2387; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "soft drink"; fonet[i] = "/ˌsɒft ˈdrɪŋk/"; cesky[i] = "nealkoholický nápoj"; zvuk[i] = "soft-drink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2283; i++; id[i] = 2388; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "soup"; fonet[i] = "/suːp/"; cesky[i] = "polévka"; zvuk[i] = "soup";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2284; i++; id[i] = 2389; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "spirit"; fonet[i] = "/ˈspɪrɪt/"; cesky[i] = "tvrdý alkohol"; zvuk[i] = "spirit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2285; i++; id[i] = 2390; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "spring onion"; fonet[i] = "/ˌsprɪŋ ˈʌnjən/"; cesky[i] = "jarní cibulka"; zvuk[i] = "spring-onion";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2286; i++; id[i] = 2391; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "sparkling water"; fonet[i] = "/ˌspɑːklɪŋ ˈwɔːtə/"; cesky[i] = "perlivá voda"; zvuk[i] = "sparkling-water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2287; i++; id[i] = 2392; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "spicy"; fonet[i] = "/ˈspaɪsi/"; cesky[i] = "kořeněný, pikantní"; zvuk[i] = "spicy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2288; i++; id[i] = 2393; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "spinach"; fonet[i] = "/ˈspɪnɪtʃ/"; cesky[i] = "špenát"; zvuk[i] = "spinach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2289; i++; id[i] = 2394; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "steak"; fonet[i] = "/steɪk/"; cesky[i] = "steak"; zvuk[i] = "steak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2290; i++; id[i] = 2395; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "still water"; fonet[i] = "/stɪl ˈwɔːtə/"; cesky[i] = "neperlivá voda"; zvuk[i] = "still-water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2291; i++; id[i] = 2396; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "strawberry"; fonet[i] = "/ˈstrɔːbəri/"; cesky[i] = "jahoda"; zvuk[i] = "strawberry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2292; i++; id[i] = 2397; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "sour"; fonet[i] = "/saʊə/"; cesky[i] = "kyselý"; zvuk[i] = "sour";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2293; i++; id[i] = 2398; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "sugar"; fonet[i] = "/ˈʃʊɡə/"; cesky[i] = "curk"; zvuk[i] = "sugar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2294; i++; id[i] = 2399; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "sweet"; fonet[i] = "/swiːt/"; cesky[i] = "sladký"; zvuk[i] = "sweet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2295; i++; id[i] = 2400; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "tea"; fonet[i] = "/tiː/"; cesky[i] = "čaj"; zvuk[i] = "tea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2296; i++; id[i] = 2401; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "tofu"; fonet[i] = "/ˈtəʊfuː/"; cesky[i] = "tofu"; zvuk[i] = "tofu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2297; i++; id[i] = 2402; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "trout"; fonet[i] = "/traʊt/"; cesky[i] = "pstruh"; zvuk[i] = "trout";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2298; i++; id[i] = 2403; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "turkey"; fonet[i] = "/ˈtɜːki/"; cesky[i] = "krůta, krocan"; zvuk[i] = "turkey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2299; i++; id[i] = 2404; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "vegetable"; fonet[i] = "/ˈvedʒtəbəl/"; cesky[i] = "zelenina"; zvuk[i] = "vegetable";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2300; i++; id[i] = 2405; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "vinegar"; fonet[i] = "/ˈvɪnɪɡə/"; cesky[i] = "ocet"; zvuk[i] = "vinegar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2301; i++; id[i] = 2406; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "watermelon"; fonet[i] = "/ˈwɔːtəˌmelən/"; cesky[i] = "vodní meloun"; zvuk[i] = "watermelon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2302; i++; id[i] = 2407; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "wine"; fonet[i] = "/waɪn/"; cesky[i] = "víno"; zvuk[i] = "wine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2303; i++; id[i] = 2408; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "yeast"; fonet[i] = "/jiːst/"; cesky[i] = "droždí"; zvuk[i] = "yeast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2304; i++; id[i] = 2409; xx = 1; idKurz[i] = 24; idLekce[i] = 70; ang[i] = "yoghurt"; fonet[i] = "/ˈjɒɡət/"; cesky[i] = "jogurt"; zvuk[i] = "yoghurt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2305; i++; id[i] = 2410; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "aisle"; fonet[i] = "/aɪl/"; cesky[i] = "ulička"; zvuk[i] = "aisle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2306; i++; id[i] = 2411; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "bag"; fonet[i] = "/bæɡ/"; cesky[i] = "taška"; zvuk[i] = "bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2307; i++; id[i] = 2412; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "bakery"; fonet[i] = "/ˈbeɪkəri/"; cesky[i] = "pekárna"; zvuk[i] = "bakery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2308; i++; id[i] = 2413; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "basket"; fonet[i] = "/ˈbɑːskɪt/"; cesky[i] = "košík"; zvuk[i] = "basket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2309; i++; id[i] = 2414; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "butcher"; fonet[i] = "/ˈbʊtʃər/"; cesky[i] = "řezník"; zvuk[i] = "butcher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2310; i++; id[i] = 2415; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "cashier"; fonet[i] = "/kæʃˈɪər/"; cesky[i] = "pokladní"; zvuk[i] = "cashier";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2311; i++; id[i] = 2416; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "change"; fonet[i] = "/tʃeɪndʒ/"; cesky[i] = "peníze nazpět"; zvuk[i] = "change";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2312; i++; id[i] = 2417; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "checkouts"; fonet[i] = "/ˈtʃekaʊts/"; cesky[i] = "pokladny"; zvuk[i] = "checkouts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2313; i++; id[i] = 2418; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "chemist"; fonet[i] = "/ˈkemɪst/"; cesky[i] = "drogerie"; zvuk[i] = "chemist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2314; i++; id[i] = 2419; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "close"; fonet[i] = "/kləʊz/"; cesky[i] = "zavřeno"; zvuk[i] = "close";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2315; i++; id[i] = 2420; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "coin"; fonet[i] = "/kɔɪn/"; cesky[i] = "mince"; zvuk[i] = "coin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2316; i++; id[i] = 2421; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "counter"; fonet[i] = "/ˈkaʊntə/"; cesky[i] = "pult"; zvuk[i] = "counter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2317; i++; id[i] = 2422; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "debit card"; fonet[i] = "/ˈdebɪt ˌkɑːd/"; cesky[i] = "debetní karta"; zvuk[i] = "debit-card";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2318; i++; id[i] = 2423; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "discount"; fonet[i] = "/ˈdɪskaʊnt/"; cesky[i] = "sleva"; zvuk[i] = "discount";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2319; i++; id[i] = 2424; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "farmers' market"; fonet[i] = "/ˈfɑːməz ˌmɑːkɪt/"; cesky[i] = "farmářský trh"; zvuk[i] = "farmers'-market";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2320; i++; id[i] = 2425; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "fresh"; fonet[i] = "/freʃ/"; cesky[i] = "čerstvý"; zvuk[i] = "fresh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2321; i++; id[i] = 2426; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "frozen"; fonet[i] = "/ˈfrəʊzən/"; cesky[i] = "mražený"; zvuk[i] = "frozen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2322; i++; id[i] = 2427; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "grocery"; fonet[i] = "/ˈɡrəʊsəri/"; cesky[i] = "potraviny, obchod s potravinami"; zvuk[i] = "grocery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2323; i++; id[i] = 2428; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "idea"; fonet[i] = "/aɪˈdɪə/"; cesky[i] = "nápad"; zvuk[i] = "idea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2324; i++; id[i] = 2429; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "newsagent"; fonet[i] = "/ˈnjuːzˌeɪdʒənt/"; cesky[i] = "trafika, novinový stánek"; zvuk[i] = "newsagent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2325; i++; id[i] = 2430; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "offer"; fonet[i] = "/ˈɒfər/"; cesky[i] = "nabídka"; zvuk[i] = "offer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2326; i++; id[i] = 2431; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "online"; fonet[i] = "/ˈɒnlaɪn/"; cesky[i] = "online, na internetu"; zvuk[i] = "online";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2327; i++; id[i] = 2432; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "open"; fonet[i] = "/ˈəʊpən/"; cesky[i] = "otevřeno"; zvuk[i] = "open";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2328; i++; id[i] = 2433; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "order"; fonet[i] = "/ˈɔːdər/"; cesky[i] = "objednávka"; zvuk[i] = "order";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2329; i++; id[i] = 2434; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "plastic bag"; fonet[i] = "/ˈplæstɪk bæɡ/"; cesky[i] = "igelitka"; zvuk[i] = "plastic-bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2330; i++; id[i] = 2435; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "queue"; fonet[i] = "/kjuː/"; cesky[i] = "fronta"; zvuk[i] = "queue";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2331; i++; id[i] = 2436; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "receipt"; fonet[i] = "/rɪˈsiːt/"; cesky[i] = "účtenka"; zvuk[i] = "receipt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2332; i++; id[i] = 2437; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "self-checkouts"; fonet[i] = "/self ˈtʃekaʊts/"; cesky[i] = "samoobslužné pokladny"; zvuk[i] = "self-checkouts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2333; i++; id[i] = 2438; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "shopping"; fonet[i] = "/ˈʃɒp.ɪŋ/"; cesky[i] = "nakupování"; zvuk[i] = "shopping";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2334; i++; id[i] = 2439; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "shopping centre"; fonet[i] = "/ˈʃɒpɪŋ ˌsentər/"; cesky[i] = "nákupní centrum"; zvuk[i] = "shopping-centre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2335; i++; id[i] = 2440; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "shopping list"; fonet[i] = "/ˈʃɒpɪŋ ˌlɪst/"; cesky[i] = "nákupní seznam"; zvuk[i] = "shopping-list";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2336; i++; id[i] = 2441; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "shopping trolley"; fonet[i] = "/ˈʃɒpɪŋ ˌtrɒl.i/"; cesky[i] = "nákupní vozík"; zvuk[i] = "shopping-trolley";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2337; i++; id[i] = 2442; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "special"; fonet[i] = "/ˈspeʃəl/"; cesky[i] = "speciální"; zvuk[i] = "special";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2338; i++; id[i] = 2443; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "stationery shop"; fonet[i] = "/ˈsteɪʃənəri ʃɒp/"; cesky[i] = "papírnictví"; zvuk[i] = "stationery-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2339; i++; id[i] = 2444; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "supermarket"; fonet[i] = "/ˈsuːpəˌmɑːkɪt/"; cesky[i] = "supermarket"; zvuk[i] = "supermarket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2340; i++; id[i] = 2445; xx = 1; idKurz[i] = 24; idLekce[i] = 71; ang[i] = "to shop"; fonet[i] = "/tə ʃɒp/"; cesky[i] = "nakupovat"; zvuk[i] = "to-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2341; i++; id[i] = 2446; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "a pinch of"; fonet[i] = "/ə pɪnʧ ɒv/"; cesky[i] = "špetka …"; zvuk[i] = "a-pinch-of";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2342; i++; id[i] = 2447; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "add"; fonet[i] = "/æd/"; cesky[i] = "přidat"; zvuk[i] = "add";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2343; i++; id[i] = 2448; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "bake"; fonet[i] = "/beɪk/"; cesky[i] = "péct"; zvuk[i] = "bake";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2344; i++; id[i] = 2449; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "baking tray"; fonet[i] = "/ˈbeɪkɪŋ ˌtreɪ/ "; cesky[i] = "pečící plech"; zvuk[i] = "baking-tray";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2345; i++; id[i] = 2450; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "boil"; fonet[i] = "/bɔɪl/"; cesky[i] = "vařit, vřít"; zvuk[i] = "boil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2346; i++; id[i] = 2451; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "bowl"; fonet[i] = "/bəʊl/ "; cesky[i] = "míska, miska"; zvuk[i] = "bowl";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2347; i++; id[i] = 2452; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "chop"; fonet[i] = "/tʃɒp/ "; cesky[i] = "sekat"; zvuk[i] = "chop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2348; i++; id[i] = 2453; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "chopping board"; fonet[i] = "/ˈʧɒpɪŋ bɔːd/"; cesky[i] = "prkénko na krájení"; zvuk[i] = "chopping-board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2349; i++; id[i] = 2454; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "colander"; fonet[i] = "/ˈkɒləndər/ "; cesky[i] = "cedník"; zvuk[i] = "colander";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2350; i++; id[i] = 2455; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "cuisine"; fonet[i] = "/kwɪˈziːn/"; cesky[i] = "kuchyně (tradiční jídla)"; zvuk[i] = "cuisine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2351; i++; id[i] = 2456; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "cup"; fonet[i] = "/kʌp/"; cesky[i] = "šálek"; zvuk[i] = "cup";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2352; i++; id[i] = 2457; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "cut"; fonet[i] = "/kʌt/"; cesky[i] = "krájet"; zvuk[i] = "cut";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2353; i++; id[i] = 2458; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "cutlery"; fonet[i] = "/ˈkʌtləri/ "; cesky[i] = "příbory"; zvuk[i] = "cutlery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2354; i++; id[i] = 2459; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "dip"; fonet[i] = "/dɪp/ "; cesky[i] = "namáčet"; zvuk[i] = "dip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2355; i++; id[i] = 2460; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "dough"; fonet[i] = "/dəʊ/ "; cesky[i] = "těsto"; zvuk[i] = "dough";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2356; i++; id[i] = 2461; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "dry"; fonet[i] = "/draɪ/"; cesky[i] = "sušit, suchý"; zvuk[i] = "dry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2357; i++; id[i] = 2462; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "fork"; fonet[i] = "/fɔːk/ "; cesky[i] = "vidlička"; zvuk[i] = "fork";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2358; i++; id[i] = 2463; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "fry"; fonet[i] = "/fraɪ/"; cesky[i] = "smažit"; zvuk[i] = "fry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2359; i++; id[i] = 2464; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "frying pan"; fonet[i] = "/ˈfraɪɪŋ pæn/"; cesky[i] = "pánev na smažení"; zvuk[i] = "frying-pan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2360; i++; id[i] = 2465; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "grate"; fonet[i] = "/ɡreɪt/"; cesky[i] = "strouhat"; zvuk[i] = "grate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2361; i++; id[i] = 2466; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "grater"; fonet[i] = "/ˈɡreɪtə/ "; cesky[i] = "struhadlo"; zvuk[i] = "grater";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2362; i++; id[i] = 2467; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "gravy"; fonet[i] = "/ˈɡreɪvi/"; cesky[i] = "šťáva z masa"; zvuk[i] = "gravy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2363; i++; id[i] = 2468; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "ingredient"; fonet[i] = "/ɪnˈɡriːdiənt/ "; cesky[i] = "ingredience"; zvuk[i] = "ingredient";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2364; i++; id[i] = 2469; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "knife"; fonet[i] = "/naɪf/"; cesky[i] = "nůž"; zvuk[i] = "knife";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2365; i++; id[i] = 2470; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "ladle"; fonet[i] = "/ˈleɪdəl/"; cesky[i] = "naběračka"; zvuk[i] = "ladle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2366; i++; id[i] = 2471; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "mash"; fonet[i] = "/mæʃ/"; cesky[i] = "mačkat, rozmačkat"; zvuk[i] = "mash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2367; i++; id[i] = 2472; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "meat mallet"; fonet[i] = "/miːt ˈmælɪt/"; cesky[i] = "palička na maso"; zvuk[i] = "meat-mallet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2368; i++; id[i] = 2473; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "melt"; fonet[i] = "/melt/ "; cesky[i] = "tát, roztát"; zvuk[i] = "melt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2369; i++; id[i] = 2474; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "mix"; fonet[i] = "/mɪks/"; cesky[i] = "mixovat"; zvuk[i] = "mix";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2370; i++; id[i] = 2475; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "mug"; fonet[i] = "/mʌɡ/"; cesky[i] = "hrnek"; zvuk[i] = "mug";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2371; i++; id[i] = 2476; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "peel"; fonet[i] = "/piːl/ "; cesky[i] = "loupat, škrábat"; zvuk[i] = "peel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2372; i++; id[i] = 2477; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "peeler"; fonet[i] = "/ˈpiːlə/ "; cesky[i] = "škrabka"; zvuk[i] = "peeler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2373; i++; id[i] = 2478; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "plate"; fonet[i] = "/pleɪt/"; cesky[i] = "talíř"; zvuk[i] = "plate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2374; i++; id[i] = 2479; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "pour"; fonet[i] = "/pɔː/ "; cesky[i] = "nalévat"; zvuk[i] = "poor2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2375; i++; id[i] = 2480; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "roast"; fonet[i] = "/rəʊst/"; cesky[i] = "péct (maso)"; zvuk[i] = "roast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2376; i++; id[i] = 2481; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "sauce"; fonet[i] = "/sɔːs/ "; cesky[i] = "omáčka"; zvuk[i] = "sauce";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2377; i++; id[i] = 2482; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "saucepan"; fonet[i] = "/ˈsɔːspən/"; cesky[i] = "rendlík"; zvuk[i] = "saucepan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2378; i++; id[i] = 2483; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "saucer"; fonet[i] = "/ˈsɔːsə/"; cesky[i] = "podšálek"; zvuk[i] = "saucer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2379; i++; id[i] = 2484; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "scales"; fonet[i] = "/skeɪlz/"; cesky[i] = "kuhyňská váha"; zvuk[i] = "scales";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2380; i++; id[i] = 2485; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "simmer"; fonet[i] = "/ˈsɪmə/"; cesky[i] = "probublávat"; zvuk[i] = "simmer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2381; i++; id[i] = 2486; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "slice"; fonet[i] = "/slaɪs/"; cesky[i] = "krájet (na plátky)"; zvuk[i] = "slice";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2382; i++; id[i] = 2487; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "smoke"; fonet[i] = "/sməʊk/"; cesky[i] = "udit, kouřit"; zvuk[i] = "smoke";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2383; i++; id[i] = 2488; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "spoon"; fonet[i] = "/spuːn/ "; cesky[i] = "lžíce"; zvuk[i] = "spoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2384; i++; id[i] = 2489; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "spread"; fonet[i] = "/spred/"; cesky[i] = "rozetřít"; zvuk[i] = "spread";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2385; i++; id[i] = 2490; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "stir"; fonet[i] = "/stɜː/"; cesky[i] = "míchat"; zvuk[i] = "stir";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2386; i++; id[i] = 2491; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "table spoon"; fonet[i] = "/ˈteɪbl spuːn/"; cesky[i] = "polévková lžíce"; zvuk[i] = "tablespoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2387; i++; id[i] = 2492; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "taste"; fonet[i] = "/teɪst/"; cesky[i] = "ochutnat, chutnat"; zvuk[i] = "taste";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2388; i++; id[i] = 2493; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "tea spoon"; fonet[i] = "/tiː spuːn/"; cesky[i] = "čajová lžička"; zvuk[i] = "teaspoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2389; i++; id[i] = 2494; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "tin"; fonet[i] = "/tɪn/"; cesky[i] = "plechovka, konzerva"; zvuk[i] = "tin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2390; i++; id[i] = 2495; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "wash"; fonet[i] = "/wɒʃ/ "; cesky[i] = "mýt, umýt"; zvuk[i] = "wash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2391; i++; id[i] = 2496; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "whisk"; fonet[i] = "/wɪsk/ "; cesky[i] = "šlehat, našlehat"; zvuk[i] = "whisk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2392; i++; id[i] = 2497; xx = 1; idKurz[i] = 24; idLekce[i] = 72; ang[i] = "wooden spoon"; fonet[i] = "/ˈwʊdn spuːn/ "; cesky[i] = "vařečka"; zvuk[i] = "wooden-spoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2393; i++; id[i] = 2498; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "amazing"; fonet[i] = "/əˈmeɪzɪŋ/"; cesky[i] = "úžasný"; zvuk[i] = "amazing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2394; i++; id[i] = 2499; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "bar"; fonet[i] = "/bɑː/"; cesky[i] = "bar"; zvuk[i] = "bar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2395; i++; id[i] = 2500; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "bill"; fonet[i] = "/bɪl/"; cesky[i] = "účet"; zvuk[i] = "bill";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2396; i++; id[i] = 2501; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "cafe"; fonet[i] = "/ˈkæfeɪ/"; cesky[i] = "kavárna"; zvuk[i] = "cafe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2397; i++; id[i] = 2502; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "chef"; fonet[i] = "/ʃef/"; cesky[i] = "šéfkuchař"; zvuk[i] = "chef";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2398; i++; id[i] = 2503; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "delicious"; fonet[i] = "/dɪˈlɪʃəs/"; cesky[i] = "výborný"; zvuk[i] = "delicious";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2399; i++; id[i] = 2504; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "dessert"; fonet[i] = "/dɪˈzɜːt/"; cesky[i] = "dezert"; zvuk[i] = "dessert";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2400; i++; id[i] = 2505; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "enjoy your meal"; fonet[i] = "/ɪnˈʤɔɪ jɔː miːl/"; cesky[i] = "doboru chuť"; zvuk[i] = "enjoy-your-meal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2401; i++; id[i] = 2506; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "fast food"; fonet[i] = "/ˌfɑːst ˈfuːd/"; cesky[i] = "rychlé občerstvení"; zvuk[i] = "fast-food";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2402; i++; id[i] = 2507; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "guest"; fonet[i] = "/ɡest/"; cesky[i] = "zákazník"; zvuk[i] = "guest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2403; i++; id[i] = 2508; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "hungry"; fonet[i] = "/ˈhʌŋɡri/"; cesky[i] = "hladový"; zvuk[i] = "hungry";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2404; i++; id[i] = 2509; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "leave"; fonet[i] = "/liːv/"; cesky[i] = "nechat"; zvuk[i] = "leave";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2405; i++; id[i] = 2510; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "main course"; fonet[i] = "/ˌmeɪn ˈkɔːs/"; cesky[i] = "hlavní chod"; zvuk[i] = "main-course";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2406; i++; id[i] = 2511; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "make"; fonet[i] = "/meɪk/"; cesky[i] = "dělat"; zvuk[i] = "make";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2407; i++; id[i] = 2512; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "medium"; fonet[i] = "/ˈmiːdiəm/"; cesky[i] = "středně propečený (steak,…)"; zvuk[i] = "medium";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2408; i++; id[i] = 2513; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "menu"; fonet[i] = "/ˈmenjuː/"; cesky[i] = "jídelní lístek"; zvuk[i] = "menu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2409; i++; id[i] = 2514; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "napkin"; fonet[i] = "/ˈnæpkɪn/"; cesky[i] = "ubrousek"; zvuk[i] = "napkin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2410; i++; id[i] = 2515; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "pub"; fonet[i] = "/pʌb/"; cesky[i] = "hospoda"; zvuk[i] = "pub";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2411; i++; id[i] = 2516; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "rare"; fonet[i] = "/reə/"; cesky[i] = "krvavý (steak,…)"; zvuk[i] = "rare";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2412; i++; id[i] = 2517; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "ready"; fonet[i] = "/ˈredi/"; cesky[i] = "připravený, hotový"; zvuk[i] = "ready";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2413; i++; id[i] = 2518; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "recommend"; fonet[i] = "/ˌrekəˈmend/"; cesky[i] = "doporučit"; zvuk[i] = "recommend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2414; i++; id[i] = 2519; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "reservation"; fonet[i] = "/ˌrezəˈveɪʃən/"; cesky[i] = "rezervace"; zvuk[i] = "reservation";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2415; i++; id[i] = 2520; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "restaurant"; fonet[i] = "/ˈrestrɒnt/"; cesky[i] = "restaurace"; zvuk[i] = "restaurant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2416; i++; id[i] = 2521; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "set menu"; fonet[i] = "/set ˈmenjuː /"; cesky[i] = "denní nabídka"; zvuk[i] = "set-menu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2417; i++; id[i] = 2522; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "side dish"; fonet[i] = "/ˈsaɪd ˌdɪʃ/"; cesky[i] = "příloha"; zvuk[i] = "side-dish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2418; i++; id[i] = 2523; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "starter"; fonet[i] = "/ˈstɑːtə/"; cesky[i] = "předkrm"; zvuk[i] = "starter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2419; i++; id[i] = 2524; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "tap water"; fonet[i] = "/ˈtæp ˌwɔːtər/"; cesky[i] = "kohoutková voda"; zvuk[i] = "tap-water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2420; i++; id[i] = 2525; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "tip"; fonet[i] = "/tɪp/"; cesky[i] = "spropitné"; zvuk[i] = "tip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2421; i++; id[i] = 2526; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "waiter"; fonet[i] = "/ˈweɪtə/"; cesky[i] = "číšník"; zvuk[i] = "waiter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2422; i++; id[i] = 2527; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "waitress"; fonet[i] = "/ˈweɪtrəs/"; cesky[i] = "servírka"; zvuk[i] = "waitress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2423; i++; id[i] = 2528; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "well done"; fonet[i] = "/wel dʌn/"; cesky[i] = "propečený (steak,…)"; zvuk[i] = "well-done";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2424; i++; id[i] = 2529; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "wine list"; fonet[i] = "/waɪn lɪst/"; cesky[i] = "vinný lístek"; zvuk[i] = "wine-list";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2425; i++; id[i] = 2530; xx = 1; idKurz[i] = 24; idLekce[i] = 73; ang[i] = "yummy"; fonet[i] = "/ˈjʌmi/"; cesky[i] = "mňamka"; zvuk[i] = "yummy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2426; i++; id[i] = 2531; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "ankle"; fonet[i] = "/ˈæŋkəl/"; cesky[i] = "kotník"; zvuk[i] = "ankle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2427; i++; id[i] = 2532; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "arms"; fonet[i] = "/ɑːmz/"; cesky[i] = "paže"; zvuk[i] = "arms";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2428; i++; id[i] = 2533; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "back"; fonet[i] = "/bæk/"; cesky[i] = "záda"; zvuk[i] = "back";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2429; i++; id[i] = 2534; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "body"; fonet[i] = "/ˈbɒdi/"; cesky[i] = "tělo"; zvuk[i] = "body";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2430; i++; id[i] = 2535; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "bottom"; fonet[i] = "/ˈbɒtəm/"; cesky[i] = "zadek"; zvuk[i] = "bottom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2431; i++; id[i] = 2536; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "brain"; fonet[i] = "/breɪn/"; cesky[i] = "mozek"; zvuk[i] = "brain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2432; i++; id[i] = 2537; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "breast"; fonet[i] = "/brest/"; cesky[i] = "prso"; zvuk[i] = "breast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2433; i++; id[i] = 2538; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "calf"; fonet[i] = "/kɑːf/"; cesky[i] = "lýtko"; zvuk[i] = "calf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2434; i++; id[i] = 2539; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "cheek"; fonet[i] = "/tʃiːk/"; cesky[i] = "tvář"; zvuk[i] = "cheek";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2435; i++; id[i] = 2540; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "chest"; fonet[i] = "/tʃest/"; cesky[i] = "hruď"; zvuk[i] = "chest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2436; i++; id[i] = 2541; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "ear"; fonet[i] = "/ɪə/"; cesky[i] = "ucho"; zvuk[i] = "ear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2437; i++; id[i] = 2542; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "elbow"; fonet[i] = "/ˈelbəʊ/"; cesky[i] = "loket"; zvuk[i] = "elbow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2438; i++; id[i] = 2543; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "eyebrow"; fonet[i] = "/ˈaɪbraʊ/"; cesky[i] = "obočí"; zvuk[i] = "eyebrow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2439; i++; id[i] = 2544; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "eye"; fonet[i] = "/aɪ/"; cesky[i] = "oko"; zvuk[i] = "eye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2440; i++; id[i] = 2545; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "face"; fonet[i] = "/feɪs/"; cesky[i] = "obličej"; zvuk[i] = "face";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2441; i++; id[i] = 2546; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "feet"; fonet[i] = "/fiːt/"; cesky[i] = "chodidla"; zvuk[i] = "feet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2442; i++; id[i] = 2547; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "finger"; fonet[i] = "/ˈfɪŋɡə/"; cesky[i] = "prst (u ruky)"; zvuk[i] = "finger";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2443; i++; id[i] = 2548; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "foot"; fonet[i] = "/fʊt/"; cesky[i] = "chodidlo"; zvuk[i] = "foot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2444; i++; id[i] = 2549; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "forehead"; fonet[i] = "/ˈfɔːhed/"; cesky[i] = "čelo"; zvuk[i] = "forehead";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2445; i++; id[i] = 2550; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "hair"; fonet[i] = "/heə/"; cesky[i] = "vlasy"; zvuk[i] = "hair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2446; i++; id[i] = 2551; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "hand"; fonet[i] = "/hænd/"; cesky[i] = "ruka"; zvuk[i] = "hand";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2447; i++; id[i] = 2552; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "head"; fonet[i] = "/hed/"; cesky[i] = "hlava"; zvuk[i] = "head";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2448; i++; id[i] = 2553; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "heart"; fonet[i] = "/hɑːt/"; cesky[i] = "srdce"; zvuk[i] = "heart";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2449; i++; id[i] = 2554; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "heel"; fonet[i] = "/hiːl/"; cesky[i] = "pata"; zvuk[i] = "heel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2450; i++; id[i] = 2555; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "kidney"; fonet[i] = "/ˈkɪdni/"; cesky[i] = "ledvina"; zvuk[i] = "kidney";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2451; i++; id[i] = 2556; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "knee"; fonet[i] = "/niː/"; cesky[i] = "koleno"; zvuk[i] = "knee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2452; i++; id[i] = 2557; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "leg"; fonet[i] = "/leg/"; cesky[i] = "noha"; zvuk[i] = "leg";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2453; i++; id[i] = 2558; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "lip"; fonet[i] = "/lɪp/"; cesky[i] = "ret"; zvuk[i] = "lip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2454; i++; id[i] = 2559; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "liver"; fonet[i] = "/ˈlɪvər/"; cesky[i] = "játra"; zvuk[i] = "liver";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2455; i++; id[i] = 2560; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "lungs"; fonet[i] = "/lʌŋz/"; cesky[i] = "plíce"; zvuk[i] = "lungs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2456; i++; id[i] = 2561; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "mouth"; fonet[i] = "/maʊθ/"; cesky[i] = "ústa"; zvuk[i] = "mouth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2457; i++; id[i] = 2562; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "neck"; fonet[i] = "/nek/"; cesky[i] = "krk"; zvuk[i] = "neck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2458; i++; id[i] = 2563; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "nose"; fonet[i] = "/nəʊz/"; cesky[i] = "nos"; zvuk[i] = "nose";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2459; i++; id[i] = 2564; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "palm"; fonet[i] = "/pɑːm/"; cesky[i] = "dlaň"; zvuk[i] = "palm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2460; i++; id[i] = 2565; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "shoulder"; fonet[i] = "/ˈʃəʊldə/"; cesky[i] = "rameno"; zvuk[i] = "shoulder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2461; i++; id[i] = 2566; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "skeleton"; fonet[i] = "/ˈskelətən/"; cesky[i] = "kostra"; zvuk[i] = "skeleton";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2462; i++; id[i] = 2567; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "skin"; fonet[i] = "/skɪn/"; cesky[i] = "kůže"; zvuk[i] = "skin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2463; i++; id[i] = 2568; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "stomach"; fonet[i] = "/ˈstʌmək/"; cesky[i] = "žaludek, břicho"; zvuk[i] = "stomach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2464; i++; id[i] = 2569; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "teeth"; fonet[i] = "/tiːθ/"; cesky[i] = "zuby"; zvuk[i] = "teeth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2465; i++; id[i] = 2570; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "thigh"; fonet[i] = "/θaɪ/"; cesky[i] = "stehno"; zvuk[i] = "thigh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2466; i++; id[i] = 2571; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "toe"; fonet[i] = "/təʊ/"; cesky[i] = "prst (u nohy)"; zvuk[i] = "toe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2467; i++; id[i] = 2572; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "tongue"; fonet[i] = "/tʌŋ/"; cesky[i] = "jazyk"; zvuk[i] = "tongue";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2468; i++; id[i] = 2573; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "tooth"; fonet[i] = "/tuːθ/"; cesky[i] = "zub"; zvuk[i] = "tooth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2469; i++; id[i] = 2574; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "veins"; fonet[i] = "/veɪnz/"; cesky[i] = "žíly"; zvuk[i] = "veins";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2470; i++; id[i] = 2575; xx = 1; idKurz[i] = 24; idLekce[i] = 74; ang[i] = "wrist"; fonet[i] = "/rɪst/"; cesky[i] = "zápěstí"; zvuk[i] = "wrist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2471; i++; id[i] = 2580; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "ache"; fonet[i] = "/eɪk/"; cesky[i] = "bolest"; zvuk[i] = "ache";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2472; i++; id[i] = 2581; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "allergy"; fonet[i] = "/ˈælədʒi/"; cesky[i] = "alergie"; zvuk[i] = "allergy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2473; i++; id[i] = 2582; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "ambulance"; fonet[i] = "/ˈæmbjələns/"; cesky[i] = "záchranka"; zvuk[i] = "ambulance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2474; i++; id[i] = 2583; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "antibiotics"; fonet[i] = "/ˌæntibaɪˈɒtɪk/"; cesky[i] = "antibiotika"; zvuk[i] = "antibiotics";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2475; i++; id[i] = 2584; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "appointment"; fonet[i] = "/əˈpɔɪntmənt/"; cesky[i] = "termín u lékaře"; zvuk[i] = "appointment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2476; i++; id[i] = 2585; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "blister"; fonet[i] = "/ˈblɪstə/"; cesky[i] = "puchýř"; zvuk[i] = "blister";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2477; i++; id[i] = 2586; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "bruise"; fonet[i] = "/bruːz/"; cesky[i] = "modřina"; zvuk[i] = "bruise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2478; i++; id[i] = 2587; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "cancer"; fonet[i] = "/ˈkænsə/"; cesky[i] = "rakovina"; zvuk[i] = "cancer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2479; i++; id[i] = 2588; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "cast"; fonet[i] = "/kɑːst/"; cesky[i] = "sádra"; zvuk[i] = "cast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2480; i++; id[i] = 2589; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "cough"; fonet[i] = "/kɒf/"; cesky[i] = "kašel"; zvuk[i] = "cough";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2481; i++; id[i] = 2590; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "crutches"; fonet[i] = "/ˈkrʌʧɪz/"; cesky[i] = "berle"; zvuk[i] = "crutches";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2482; i++; id[i] = 2591; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "C-section"; fonet[i] = "/ˈsiːˌsekʃən/"; cesky[i] = "císařský řez"; zvuk[i] = "c-section";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2483; i++; id[i] = 2592; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "dentist"; fonet[i] = "/ˈdentɪst/"; cesky[i] = "zubař"; zvuk[i] = "dentist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2484; i++; id[i] = 2593; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "diagnosis"; fonet[i] = "/ˌdaɪəɡˈnəʊsɪs/"; cesky[i] = "diagnóza"; zvuk[i] = "diagnosis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2485; i++; id[i] = 2594; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "dislocate"; fonet[i] = "/ˈdɪsləkeɪt/"; cesky[i] = "vymknout"; zvuk[i] = "dislocate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2486; i++; id[i] = 2595; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "doctor"; fonet[i] = "/ˈdɒktə/"; cesky[i] = "doktor"; zvuk[i] = "doctor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2487; i++; id[i] = 2596; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "feel"; fonet[i] = "/fiːl/"; cesky[i] = "cítit se"; zvuk[i] = "feel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2488; i++; id[i] = 2597; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "fever"; fonet[i] = "/ˈfiːvə/"; cesky[i] = "horečka"; zvuk[i] = "fever";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2489; i++; id[i] = 2598; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "flu"; fonet[i] = "/fluː/"; cesky[i] = "chřipka"; zvuk[i] = "flu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2490; i++; id[i] = 2599; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "general practitioner"; fonet[i] = "/ˌdʒenərəl ˈpræktɪs/"; cesky[i] = "obvodní lékař"; zvuk[i] = "general-practitioner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2491; i++; id[i] = 2600; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "get well"; fonet[i] = "/ɡet ˈwel/"; cesky[i] = "uzdravit se"; zvuk[i] = "get-well";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2492; i++; id[i] = 2601; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "GP"; fonet[i] = "/ˌdʒiː ˈpiː/"; cesky[i] = "obvodní lékař (zkratka)"; zvuk[i] = "gp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2493; i++; id[i] = 2602; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "headache"; fonet[i] = "/ˈhedeɪk/"; cesky[i] = "bolest hlavy"; zvuk[i] = "headache";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2494; i++; id[i] = 2603; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "health"; fonet[i] = "/helθ/"; cesky[i] = "zdraví"; zvuk[i] = "health";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2495; i++; id[i] = 2604; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "hospital"; fonet[i] = "/ˈhɒspɪtəl/"; cesky[i] = "nemocnince"; zvuk[i] = "hospital";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2496; i++; id[i] = 2605; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "hurt"; fonet[i] = "/hɜːt/"; cesky[i] = "bolet"; zvuk[i] = "hurt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2497; i++; id[i] = 2606; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "check-up"; fonet[i] = "/ˈtʃek ʌp/"; cesky[i] = "kontrola"; zvuk[i] = "check-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2498; i++; id[i] = 2607; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "chicken pox"; fonet[i] = "/ˈtʃɪkɪnpɒks/"; cesky[i] = "neštovice"; zvuk[i] = "chicken-pox";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2499; i++; id[i] = 2608; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "ill"; fonet[i] = "/ɪl/"; cesky[i] = "nemocný"; zvuk[i] = "ill";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2500; i++; id[i] = 2609; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "illness"; fonet[i] = "/ˈɪlnəs/"; cesky[i] = "nemoc"; zvuk[i] = "illness";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2501; i++; id[i] = 2610; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "infection"; fonet[i] = "/ɪnˈfekʃən/"; cesky[i] = "infekce"; zvuk[i] = "infection";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2502; i++; id[i] = 2611; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "injury"; fonet[i] = "/ˈɪndʒəri/"; cesky[i] = "zranění"; zvuk[i] = "injury";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2503; i++; id[i] = 2612; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "insurance"; fonet[i] = "/ɪnˈʃɔːrəns/"; cesky[i] = "pojištění"; zvuk[i] = "insurance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2504; i++; id[i] = 2613; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "long"; fonet[i] = "/lɒŋ/"; cesky[i] = "dlouhý, dlouze"; zvuk[i] = "long";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2505; i++; id[i] = 2614; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "maybe"; fonet[i] = "/ˈmeɪbi/"; cesky[i] = "možná"; zvuk[i] = "maybe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2506; i++; id[i] = 2615; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "medicine"; fonet[i] = "/ˈmedɪsən/"; cesky[i] = "lék"; zvuk[i] = "medicine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2507; i++; id[i] = 2616; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "nurse"; fonet[i] = "/nɜːs/"; cesky[i] = "zdravotní sestra"; zvuk[i] = "nurse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2508; i++; id[i] = 2617; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "operation"; fonet[i] = "/ˌɒpərˈeɪʃən/"; cesky[i] = "operace"; zvuk[i] = "operation";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2509; i++; id[i] = 2618; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "optician"; fonet[i] = "/ɒpˈtɪʃən/"; cesky[i] = "optik"; zvuk[i] = "optician";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2510; i++; id[i] = 2619; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "painkiller"; fonet[i] = "/ˈpeɪnˌkɪlər/"; cesky[i] = "lék proti bolesti"; zvuk[i] = "painkiller";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2511; i++; id[i] = 2620; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "painful"; fonet[i] = "/ˈpeɪnfəl/"; cesky[i] = "bolestivý"; zvuk[i] = "painful";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2512; i++; id[i] = 2621; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "patient"; fonet[i] = "/ˈpeɪʃənt/"; cesky[i] = "pacient"; zvuk[i] = "patient";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2513; i++; id[i] = 2622; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "pharmacy"; fonet[i] = "/ˈfɑːməsi/"; cesky[i] = "lékárna"; zvuk[i] = "pharmacy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2514; i++; id[i] = 2623; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "plaster"; fonet[i] = "/ˈplɑːstə/"; cesky[i] = "náplast"; zvuk[i] = "plaster";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2515; i++; id[i] = 2624; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "prescription"; fonet[i] = "/prɪˈskrɪpʃən/"; cesky[i] = "předpis"; zvuk[i] = "prescription";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2516; i++; id[i] = 2625; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "probably"; fonet[i] = "/ˈprɒbəbli/"; cesky[i] = "pravděpodobně"; zvuk[i] = "probably";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2517; i++; id[i] = 2626; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "sick"; fonet[i] = "/sɪk/"; cesky[i] = "špatně"; zvuk[i] = "sick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2518; i++; id[i] = 2627; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "sore throat"; fonet[i] = "/ˌsɔː ˈθrəʊt/"; cesky[i] = "bolest v krku"; zvuk[i] = "sore-throat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2519; i++; id[i] = 2628; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "stomach ache"; fonet[i] = "/ˈstʌmək ˌeɪk/"; cesky[i] = "bolest břicha"; zvuk[i] = "stomach-ache";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2520; i++; id[i] = 2629; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "surgeon"; fonet[i] = "/ˈsɜːdʒən/"; cesky[i] = "chirurg"; zvuk[i] = "surgeon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2521; i++; id[i] = 2630; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "time"; fonet[i] = "/taɪm/"; cesky[i] = "čas"; zvuk[i] = "time";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2522; i++; id[i] = 2631; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "wait"; fonet[i] = "/weɪt/"; cesky[i] = "čekat"; zvuk[i] = "weight2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2523; i++; id[i] = 2632; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "waiting room"; fonet[i] = "/ˈweɪtɪŋ ˌruːm/"; cesky[i] = "čekárna"; zvuk[i] = "waiting-room";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2524; i++; id[i] = 2633; xx = 1; idKurz[i] = 24; idLekce[i] = 75; ang[i] = "wrong"; fonet[i] = "/rɒŋ/"; cesky[i] = "špatný, špatně"; zvuk[i] = "wrong";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2525; i++; id[i] = 2634; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "accident"; fonet[i] = "/ˈæksɪdənt/"; cesky[i] = "nehoda"; zvuk[i] = "accident";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2526; i++; id[i] = 2635; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "ambulance"; fonet[i] = "/ˈæmbjələns/"; cesky[i] = "záchranka"; zvuk[i] = "ambulance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2527; i++; id[i] = 2636; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "bag"; fonet[i] = "/bæɡ/"; cesky[i] = "taška, batoh"; zvuk[i] = "bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2528; i++; id[i] = 2637; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "bleed"; fonet[i] = "/bliːd/"; cesky[i] = "krvácet"; zvuk[i] = "bleed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2529; i++; id[i] = 2638; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "broken"; fonet[i] = "/ˈbrəʊkən/"; cesky[i] = "zlomený"; zvuk[i] = "broken";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2530; i++; id[i] = 2639; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "burglar"; fonet[i] = "/ˈbɜːɡlə/"; cesky[i] = "bytový lupič"; zvuk[i] = "burglar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2531; i++; id[i] = 2640; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "burn"; fonet[i] = "/bɜːn/"; cesky[i] = "hořet"; zvuk[i] = "burn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2532; i++; id[i] = 2641; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "call"; fonet[i] = "/kɔːl/"; cesky[i] = "volat"; zvuk[i] = "call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2533; i++; id[i] = 2642; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "car crash"; fonet[i] = "/ˈkɑː kræʃ/"; cesky[i] = "dopravní nehoda"; zvuk[i] = "car-crash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2534; i++; id[i] = 2643; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "CPR"; fonet[i] = "/ˌsiː piːˈ ɑː/"; cesky[i] = "resuscitace"; zvuk[i] = "cpr";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2535; i++; id[i] = 2644; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "drown"; fonet[i] = "/draʊn/"; cesky[i] = "topit se, utopit se"; zvuk[i] = "drown";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2536; i++; id[i] = 2645; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "emergency"; fonet[i] = "/ɪˈmɜːdʒənsi/"; cesky[i] = "pohotovost"; zvuk[i] = "emergency";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2537; i++; id[i] = 2646; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "fire department"; fonet[i] = "/ˈfaɪə dɪˌpɑːtmənt/"; cesky[i] = "hasiči"; zvuk[i] = "fire-department";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2538; i++; id[i] = 2647; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "give birth"; fonet[i] = "/ɡɪv bɜːθ/"; cesky[i] = "rodit"; zvuk[i] = "give-birth";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2539; i++; id[i] = 2648; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "gun"; fonet[i] = "/ɡʌn/"; cesky[i] = "pistole"; zvuk[i] = "gun";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2540; i++; id[i] = 2649; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "heart attack"; fonet[i] = "/ˈhɑːt əˌtæk/"; cesky[i] = "infarkt"; zvuk[i] = "heart-attack";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2541; i++; id[i] = 2650; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "number"; fonet[i] = "/ˈnʌmbə/"; cesky[i] = "číslo"; zvuk[i] = "number";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2542; i++; id[i] = 2651; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "on fire"; fonet[i] = "/ɒn faɪə/"; cesky[i] = "hořící, v plamenech"; zvuk[i] = "on-fire";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2543; i++; id[i] = 2652; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "police"; fonet[i] = "/pəˈliːs/"; cesky[i] = "policie"; zvuk[i] = "police";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2544; i++; id[i] = 2653; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "safe"; fonet[i] = "/seɪf/"; cesky[i] = "bezpečný"; zvuk[i] = "safe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2545; i++; id[i] = 2654; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "smoke"; fonet[i] = "/sməʊk/"; cesky[i] = "kouř"; zvuk[i] = "smoke";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2546; i++; id[i] = 2655; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "stab"; fonet[i] = "/stæb/"; cesky[i] = "bodnout"; zvuk[i] = "stab";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2547; i++; id[i] = 2656; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "steal"; fonet[i] = "/stiːl/"; cesky[i] = "krást, ukrást"; zvuk[i] = "steel2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2548; i++; id[i] = 2657; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "suspicious"; fonet[i] = "/səˈspɪʃəs/"; cesky[i] = "podezřelý"; zvuk[i] = "suspicious";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2549; i++; id[i] = 2658; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "terrorist"; fonet[i] = "/ˈterərɪst/"; cesky[i] = "terorista"; zvuk[i] = "terrorist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2550; i++; id[i] = 2659; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "thief"; fonet[i] = "/θiːf/"; cesky[i] = "zloděj"; zvuk[i] = "thief";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2551; i++; id[i] = 2660; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "threaten"; fonet[i] = "/ˈθretən/"; cesky[i] = "hrozit, vyhrožovat"; zvuk[i] = "threaten2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2552; i++; id[i] = 2661; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "to be injured"; fonet[i] = "/tə biː ˈɪn.dʒəd/"; cesky[i] = "být zraněný"; zvuk[i] = "to-be-injured";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2553; i++; id[i] = 2662; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "unconscious"; fonet[i] = "/ʌnˈkɒnʃəs/"; cesky[i] = "v bezvědomí"; zvuk[i] = "unconscious";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2554; i++; id[i] = 2663; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "useful"; fonet[i] = "/ˈjuːsfəl/"; cesky[i] = "užitečný"; zvuk[i] = "useful";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2555; i++; id[i] = 2664; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "violent"; fonet[i] = "/ˈvaɪələnt/"; cesky[i] = "násilný"; zvuk[i] = "violent";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2556; i++; id[i] = 2665; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "weapon"; fonet[i] = "/ˈwepən/"; cesky[i] = "zbraň"; zvuk[i] = "weapon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2557; i++; id[i] = 2666; xx = 1; idKurz[i] = 24; idLekce[i] = 76; ang[i] = "wound"; fonet[i] = "/wuːnd/"; cesky[i] = "zranění, rána"; zvuk[i] = "wound";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2558; i++; id[i] = 2040; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "American"; fonet[i] = "/əˈmerɪkən/"; cesky[i] = "Američan, Američanka"; zvuk[i] = "american";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2559; i++; id[i] = 2041; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "another"; fonet[i] = "/əˈnʌðər/"; cesky[i] = "další"; zvuk[i] = "another";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2560; i++; id[i] = 2042; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Austria"; fonet[i] = "/ˈɒstriə/"; cesky[i] = "Rakousko"; zvuk[i] = "austria";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2561; i++; id[i] = 2043; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Austrian"; fonet[i] = "/ˈɒstriːən/"; cesky[i] = "Rakušan, Rakušanka"; zvuk[i] = "austrian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2562; i++; id[i] = 2044; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "because"; fonet[i] = "/bɪˈkɒz/"; cesky[i] = "protože"; zvuk[i] = "because";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2563; i++; id[i] = 2045; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Britain"; fonet[i] = "/ˈbrɪtən/"; cesky[i] = "Británie"; zvuk[i] = "britain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2564; i++; id[i] = 2046; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "British"; fonet[i] = "/ˈbrɪtɪʃ/"; cesky[i] = "Brit, Britka"; zvuk[i] = "british";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2565; i++; id[i] = 2047; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "but"; fonet[i] = "/bʌt/"; cesky[i] = "ale"; zvuk[i] = "but";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2566; i++; id[i] = 2048; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "China"; fonet[i] = "/ˈtʃaɪnə/"; cesky[i] = "Čína"; zvuk[i] = "china";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2567; i++; id[i] = 2049; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Chinese"; fonet[i] = "/tʃaɪˈniːz/"; cesky[i] = "Číňan, Číňanka"; zvuk[i] = "chinese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2568; i++; id[i] = 2050; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "country"; fonet[i] = "/ˈkʌntri/"; cesky[i] = "země"; zvuk[i] = "country";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2569; i++; id[i] = 2051; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Croatia"; fonet[i] = "/krəʊˈeɪʃə/"; cesky[i] = "Chrovatsko"; zvuk[i] = "croatia";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2570; i++; id[i] = 2052; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Croatian"; fonet[i] = "/krəʊˈeɪʃən/"; cesky[i] = "Chrovat, Chrovatka"; zvuk[i] = "croatian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2571; i++; id[i] = 2053; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Czech"; fonet[i] = "/tʃek/"; cesky[i] = "Čech/ška"; zvuk[i] = "czech";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2572; i++; id[i] = 2054; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "(the) Czech Republic"; fonet[i] = "/ˌtʃek rɪˈpʌblɪk/"; cesky[i] = "Česká republika"; zvuk[i] = "czech-republic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2573; i++; id[i] = 2055; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "difficult"; fonet[i] = "/ˈdɪfɪkəlt/"; cesky[i] = "obtížný, složitý"; zvuk[i] = "difficult";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2574; i++; id[i] = 2056; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "England"; fonet[i] = "/ˈɪŋɡlənd/"; cesky[i] = "Anglie"; zvuk[i] = "england";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2575; i++; id[i] = 2057; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "English"; fonet[i] = "/ˈɪŋɡlɪʃ/"; cesky[i] = "Angličan, Angličanka"; zvuk[i] = "english";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2576; i++; id[i] = 2058; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "favourite"; fonet[i] = "/ˈfeɪvərɪt/"; cesky[i] = "oblíbený"; zvuk[i] = "favourite";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2577; i++; id[i] = 2059; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "food"; fonet[i] = "/fuːd/"; cesky[i] = "jídlo"; zvuk[i] = "food";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2578; i++; id[i] = 2060; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "France"; fonet[i] = "/frɑːns/"; cesky[i] = "Francie"; zvuk[i] = "france";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2579; i++; id[i] = 2061; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "French"; fonet[i] = "/frentʃ/"; cesky[i] = "Franzouz, francouzka"; zvuk[i] = "french";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2580; i++; id[i] = 2062; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "friendly"; fonet[i] = "/ˈfrendli/"; cesky[i] = "přátelský"; zvuk[i] = "friendly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2581; i++; id[i] = 2063; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "German"; fonet[i] = "/ˈdʒɜːmən/"; cesky[i] = "Němec, Němka"; zvuk[i] = "german";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2582; i++; id[i] = 2064; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Germany"; fonet[i] = "/ˈdʒɜːməni/"; cesky[i] = "Německo"; zvuk[i] = "germany";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2583; i++; id[i] = 2065; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Greece"; fonet[i] = "/ɡriːs/"; cesky[i] = "Řecko"; zvuk[i] = "greece";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2584; i++; id[i] = 2066; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Greek"; fonet[i] = "/ɡriːk/"; cesky[i] = "Řek, Řekyně"; zvuk[i] = "greek";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2585; i++; id[i] = 2067; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Hungarian"; fonet[i] = "/hʌŋˈɡeəriən/"; cesky[i] = "Maďar, Maďarka"; zvuk[i] = "hungarian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2586; i++; id[i] = 2068; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Hungary"; fonet[i] = "/ˈhʌŋɡəri/"; cesky[i] = "Maďarsko"; zvuk[i] = "hungary";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2587; i++; id[i] = 2069; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Italian"; fonet[i] = "/ɪˈtæljən/"; cesky[i] = "Ital, Italka"; zvuk[i] = "italian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2588; i++; id[i] = 2070; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Italy"; fonet[i] = "/ˈɪtəli/"; cesky[i] = "Itálie"; zvuk[i] = "italy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2589; i++; id[i] = 2071; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Japan"; fonet[i] = "/dʒəˈpæn/"; cesky[i] = "Japonsko"; zvuk[i] = "japan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2590; i++; id[i] = 2072; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Japanese"; fonet[i] = "/ˌdʒæpənˈiːz/"; cesky[i] = "Japonec, Japonka"; zvuk[i] = "japanese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2591; i++; id[i] = 2073; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "kingdom"; fonet[i] = "/ˈkɪŋdəm/"; cesky[i] = "království"; zvuk[i] = "kingdom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2592; i++; id[i] = 2074; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "language"; fonet[i] = "/ˈlæŋɡwɪdʒ/"; cesky[i] = "jazyk"; zvuk[i] = "language";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2593; i++; id[i] = 2075; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "learn"; fonet[i] = "/ˈlɜːn/"; cesky[i] = "učit se"; zvuk[i] = "learn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2594; i++; id[i] = 2076; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "little"; fonet[i] = "/ˈlɪtəl/"; cesky[i] = "malý"; zvuk[i] = "little";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2595; i++; id[i] = 2077; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Mexican"; fonet[i] = "/ˈmeksɪkən/"; cesky[i] = "Mexičan, Mexičanka"; zvuk[i] = "mexican";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2596; i++; id[i] = 2078; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Mexico"; fonet[i] = "/ˈmeksɪkəʊ/"; cesky[i] = "Mexiko"; zvuk[i] = "mexico";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2597; i++; id[i] = 2079; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Poland"; fonet[i] = "/ˈpəʊlənd/"; cesky[i] = "Polsko"; zvuk[i] = "poland";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2598; i++; id[i] = 2080; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Polish"; fonet[i] = "/ˈpɒlɪʃ/"; cesky[i] = "Polák, Polka"; zvuk[i] = "polish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2599; i++; id[i] = 2081; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Portugal"; fonet[i] = "/ˈpɔːtʃəɡəl/"; cesky[i] = "Portugalsko"; zvuk[i] = "portugal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2600; i++; id[i] = 2082; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Portuguese"; fonet[i] = "/ˌpɔːtʃəˈɡiːz/"; cesky[i] = "Portugalec, Portugalka"; zvuk[i] = "portuguese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2601; i++; id[i] = 2083; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "republic"; fonet[i] = "/rɪˈpʌblɪk/"; cesky[i] = "republika"; zvuk[i] = "republic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2602; i++; id[i] = 2084; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Russia"; fonet[i] = "/ˈrʌʃə/"; cesky[i] = "Rusko"; zvuk[i] = "russia";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2603; i++; id[i] = 2085; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Russian"; fonet[i] = "/ˈrʌʃən/"; cesky[i] = "Rus, Ruska"; zvuk[i] = "russian";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2604; i++; id[i] = 2086; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Scotland"; fonet[i] = "/ˈskɒtlənd/"; cesky[i] = "Skotsko"; zvuk[i] = "scotland";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2605; i++; id[i] = 2087; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Scottish"; fonet[i] = "/ˈskɒtɪʃ/"; cesky[i] = "Skot, Skotka"; zvuk[i] = "scottish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2606; i++; id[i] = 2088; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Slovak"; fonet[i] = "/ˈsləʊvæk/"; cesky[i] = "Slovák, Slovenka"; zvuk[i] = "slovak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2607; i++; id[i] = 2089; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Slovakia"; fonet[i] = "/sləˈvækiə/"; cesky[i] = "Slovensko"; zvuk[i] = "slovakia";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2608; i++; id[i] = 2090; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Spain"; fonet[i] = "/speɪn/"; cesky[i] = "Španělsko"; zvuk[i] = "spain";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2609; i++; id[i] = 2091; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Spanish"; fonet[i] = "/ˈspænɪʃ/"; cesky[i] = "Španěl, Španělka"; zvuk[i] = "spanish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2610; i++; id[i] = 2092; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "speak"; fonet[i] = "/spiːk/"; cesky[i] = "mluvit"; zvuk[i] = "speak";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2611; i++; id[i] = 2093; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "state"; fonet[i] = "/steɪt/"; cesky[i] = "stát"; zvuk[i] = "state";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2612; i++; id[i] = 2094; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Sweden"; fonet[i] = "/ˈswiːdən/"; cesky[i] = "Švédsko"; zvuk[i] = "sweden";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2613; i++; id[i] = 2095; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Swedish"; fonet[i] = "/ˈswiːdɪʃ/"; cesky[i] = "Švéd, Švédka"; zvuk[i] = "swedish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2614; i++; id[i] = 2096; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Thai"; fonet[i] = "/taɪ/"; cesky[i] = "Thajec, Thajka"; zvuk[i] = "thai";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2615; i++; id[i] = 2097; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "Thailand"; fonet[i] = "/ˈtaɪlænd/"; cesky[i] = "Thajsko"; zvuk[i] = "thailand";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2616; i++; id[i] = 2098; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "think"; fonet[i] = "/θɪŋk/"; cesky[i] = "myslet si"; zvuk[i] = "think";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2617; i++; id[i] = 2099; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "(the) UK"; fonet[i] = "/ˌjuːˈkeɪ/"; cesky[i] = "Spojené království (zkratka)"; zvuk[i] = "uk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2618; i++; id[i] = 2100; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "(the) United Kingdom"; fonet[i] = "/jʊˌnaɪtɪd ˈkɪŋdəm/"; cesky[i] = "Spojené království"; zvuk[i] = "united-kingdom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2619; i++; id[i] = 2101; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "(the) United States of America"; fonet[i] = "/ˌjʊnaɪtɪd ˌsteɪts əv əˈmerɪkə/"; cesky[i] = "Spojené státy americké"; zvuk[i] = "united-states-of-america";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2620; i++; id[i] = 2102; xx = 1; idKurz[i] = 24; idLekce[i] = 77; ang[i] = "(the) USA"; fonet[i] = "/ˌjuːesˈeɪ/"; cesky[i] = "Spojené státy americké (zkratka)"; zvuk[i] = "usa";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2621; i++; id[i] = 1978; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "across"; fonet[i] = "/əˈkrɒs/"; cesky[i] = "přes"; zvuk[i] = "across";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2622; i++; id[i] = 1979; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "around"; fonet[i] = "/əˈraʊnd/"; cesky[i] = "okolo"; zvuk[i] = "around";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2623; i++; id[i] = 1980; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "behind"; fonet[i] = "/bɪˈhaɪnd/"; cesky[i] = "za"; zvuk[i] = "behind";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2624; i++; id[i] = 1981; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "between"; fonet[i] = "/bɪˈtwiːn/"; cesky[i] = "mezi"; zvuk[i] = "between";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2625; i++; id[i] = 1982; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "bridge"; fonet[i] = "/brɪdʒ/"; cesky[i] = "most"; zvuk[i] = "bridge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2626; i++; id[i] = 1983; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "cross"; fonet[i] = "/krɒs/"; cesky[i] = "přejít"; zvuk[i] = "cross";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2627; i++; id[i] = 1984; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "end"; fonet[i] = "/end/"; cesky[i] = "konec"; zvuk[i] = "end";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2628; i++; id[i] = 1985; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "far"; fonet[i] = "/fɑːr/"; cesky[i] = "daleko"; zvuk[i] = "far";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2629; i++; id[i] = 1986; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "first"; fonet[i] = "/ˈfɜːst/"; cesky[i] = "první"; zvuk[i] = "first";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2630; i++; id[i] = 1987; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "get"; fonet[i] = "/ɡet/"; cesky[i] = "dostat (se)"; zvuk[i] = "get";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2631; i++; id[i] = 1988; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "in front of"; fonet[i] = "/ɪn frʌnt ɒv/"; cesky[i] = "před"; zvuk[i] = "in-front-of";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2632; i++; id[i] = 1989; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "left"; fonet[i] = "/left/"; cesky[i] = "levá, vlevo"; zvuk[i] = "left";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2633; i++; id[i] = 1990; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "memorial"; fonet[i] = "/məˈmɔːriəl/"; cesky[i] = "památník"; zvuk[i] = "memorial";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2634; i++; id[i] = 1991; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "near"; fonet[i] = "/nɪər/"; cesky[i] = "blízko"; zvuk[i] = "near";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2635; i++; id[i] = 1992; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "next to"; fonet[i] = "/nekst tuː/"; cesky[i] = "vedle"; zvuk[i] = "next-to";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2636; i++; id[i] = 1993; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "opposite"; fonet[i] = "/ˈɒpəzɪt/"; cesky[i] = "naproti"; zvuk[i] = "opposite";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2637; i++; id[i] = 1994; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "palace"; fonet[i] = "/ˈpælɪs/"; cesky[i] = "palác"; zvuk[i] = "palace";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2638; i++; id[i] = 1995; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "past"; fonet[i] = "/pɑːst/"; cesky[i] = "podél"; zvuk[i] = "past";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2639; i++; id[i] = 1996; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "path"; fonet[i] = "/pɑːθ/"; cesky[i] = "cesta"; zvuk[i] = "path";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2640; i++; id[i] = 1997; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "place"; fonet[i] = "/pleɪs/"; cesky[i] = "místo"; zvuk[i] = "place";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2641; i++; id[i] = 1998; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "right"; fonet[i] = "/raɪt/"; cesky[i] = "vpravo, správně"; zvuk[i] = "right";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2642; i++; id[i] = 1999; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "river"; fonet[i] = "/ˈrɪvər/"; cesky[i] = "řeka"; zvuk[i] = "river";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2643; i++; id[i] = 2000; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "road"; fonet[i] = "/rəʊd/"; cesky[i] = "silnice"; zvuk[i] = "road";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2644; i++; id[i] = 2001; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "second"; fonet[i] = "/ˈsekənd/"; cesky[i] = "druhý"; zvuk[i] = "second";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2645; i++; id[i] = 2002; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "stop"; fonet[i] = "/stɒp/"; cesky[i] = "zastavit"; zvuk[i] = "stop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2646; i++; id[i] = 2003; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "straight on"; fonet[i] = "/streɪt ɒn/"; cesky[i] = "rovně"; zvuk[i] = "straight-on";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2647; i++; id[i] = 2004; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "take"; fonet[i] = "/teɪk/"; cesky[i] = "vzít"; zvuk[i] = "take";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2648; i++; id[i] = 2005; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "third"; fonet[i] = "/θɜːd/"; cesky[i] = "třetí"; zvuk[i] = "third";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2649; i++; id[i] = 2006; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "trip"; fonet[i] = "/trɪp/"; cesky[i] = "výlet"; zvuk[i] = "trip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2650; i++; id[i] = 2007; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "turn"; fonet[i] = "/tɜːn/"; cesky[i] = "zatočit"; zvuk[i] = "turn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2651; i++; id[i] = 2008; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "until"; fonet[i] = "/ənˈtɪl/"; cesky[i] = "do (kdy)"; zvuk[i] = "until";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2652; i++; id[i] = 2009; xx = 1; idKurz[i] = 24; idLekce[i] = 78; ang[i] = "walk"; fonet[i] = "/wɔːk/"; cesky[i] = "chodit, jít"; zvuk[i] = "walk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2653; i++; id[i] = 2667; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "airline"; fonet[i] = "/ˈeəlaɪn/"; cesky[i] = "aerolinie, letecká společnost"; zvuk[i] = "airline";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2654; i++; id[i] = 2668; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "airport"; fonet[i] = "/ˈeəpɔːt/"; cesky[i] = "letiště"; zvuk[i] = "airport";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2655; i++; id[i] = 2669; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "aeroplane"; fonet[i] = "/ˈeərəpleɪn/"; cesky[i] = "letadlo (další verze)"; zvuk[i] = "aeroplane";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2656; i++; id[i] = 2670; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "arrival"; fonet[i] = "/əˈraɪvəl/"; cesky[i] = "přílet"; zvuk[i] = "arrival";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2657; i++; id[i] = 2671; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "baggage claim"; fonet[i] = "/ˈbæɡɪdʒ kleɪm/"; cesky[i] = "výdej zavazadel"; zvuk[i] = "baggage-claim";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2658; i++; id[i] = 2672; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "board"; fonet[i] = "/bɔːd/"; cesky[i] = "nastoupit, nástup"; zvuk[i] = "board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2659; i++; id[i] = 2673; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "boarding pass"; fonet[i] = "/ˈbɔːdɪŋ ˌpɑːs/"; cesky[i] = "palubní jízdenka"; zvuk[i] = "boarding-pass";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2660; i++; id[i] = 2674; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "business class"; fonet[i] = "/ˈbɪznɪs ˌklɑːs/"; cesky[i] = "obchodní třída"; zvuk[i] = "business-class";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2661; i++; id[i] = 2675; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "cabin crew"; fonet[i] = "/ˈkæbɪn ˌkruː/"; cesky[i] = "posádka"; zvuk[i] = "cabin-crew";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2662; i++; id[i] = 2676; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "call"; fonet[i] = "/kɔːl/"; cesky[i] = "volat"; zvuk[i] = "call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2663; i++; id[i] = 2677; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "carry-on bag"; fonet[i] = "/ˈkæri-ɒn bæg/"; cesky[i] = "příruční zavazadlo"; zvuk[i] = "carry-on-bag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2664; i++; id[i] = 2678; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "cockpit"; fonet[i] = "/ˈkɒkpɪt/"; cesky[i] = "pilotní kabina"; zvuk[i] = "cockpit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2665; i++; id[i] = 2679; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "customs"; fonet[i] = "/ˈkʌstəmz/"; cesky[i] = "celnice"; zvuk[i] = "customs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2666; i++; id[i] = 2680; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "delay"; fonet[i] = "/dɪˈleɪ/"; cesky[i] = "zpoždění"; zvuk[i] = "delay";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2667; i++; id[i] = 2681; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "departure"; fonet[i] = "/dɪˈpɑːtʃə/"; cesky[i] = "odlet"; zvuk[i] = "departure";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2668; i++; id[i] = 2682; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "departure lounge"; fonet[i] = "/dɪˈpɑːtʃə ˌlaʊndʒ/"; cesky[i] = "odletová hala"; zvuk[i] = "departure-lounge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2669; i++; id[i] = 2683; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "duty-free shop"; fonet[i] = "/ˈdjuːtɪ ˈfriː ʃɒp/"; cesky[i] = "bezcelní obchod"; zvuk[i] = "duty-free-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2670; i++; id[i] = 2684; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "economy class"; fonet[i] = "/ɪˈkɒnəmi ˌklɑːs/"; cesky[i] = "turistická třída"; zvuk[i] = "economy-class";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2671; i++; id[i] = 2685; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "emergency exit"; fonet[i] = "/ɪˈmɜːʤənsi ˈeksɪt/"; cesky[i] = "únikový východ"; zvuk[i] = "emergency-exit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2672; i++; id[i] = 2686; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "flight"; fonet[i] = "/flaɪt/"; cesky[i] = "let"; zvuk[i] = "flight";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2673; i++; id[i] = 2687; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "fly"; fonet[i] = "/flaɪ/"; cesky[i] = "letět"; zvuk[i] = "fly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2674; i++; id[i] = 2688; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "gate"; fonet[i] = "/ɡeɪt/"; cesky[i] = "příchod k letadlům"; zvuk[i] = "gate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2675; i++; id[i] = 2689; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "check-in desk"; fonet[i] = "/ˈtʃek ɪn desk/"; cesky[i] = "odbavovací přepážka"; zvuk[i] = "check-in-desk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2676; i++; id[i] = 2690; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "jet lag"; fonet[i] = "/ˈdʒet ˌlæɡ/"; cesky[i] = "pásmová nemoc z časového posunu"; zvuk[i] = "jet-lag";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2677; i++; id[i] = 2691; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "land"; fonet[i] = "/lænd/"; cesky[i] = "přistát"; zvuk[i] = "land";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2678; i++; id[i] = 2692; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "life jacket"; fonet[i] = "/ˈlaɪf ˌdʒækɪt/"; cesky[i] = "záchranná vesta"; zvuk[i] = "life-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2679; i++; id[i] = 2693; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "luggage"; fonet[i] = "/ˈlʌɡɪdʒ/"; cesky[i] = "zavazadlo"; zvuk[i] = "luggage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2680; i++; id[i] = 2694; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "order"; fonet[i] = "/ˈɔː.də/"; cesky[i] = "objednat"; zvuk[i] = "order";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2681; i++; id[i] = 2695; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "overhead locker"; fonet[i] = "/ˈəʊvəhed ˈlɒkə/"; cesky[i] = "horní skříňka"; zvuk[i] = "overhead-locker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2682; i++; id[i] = 2696; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "oxygen mask"; fonet[i] = "/ˈɒksɪdʒən ˌmɑːsk/"; cesky[i] = "kyslíková maska"; zvuk[i] = "oxygen-mask";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2683; i++; id[i] = 2697; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "passport"; fonet[i] = "/ˈpɑːspɔːt/"; cesky[i] = "pas"; zvuk[i] = "passport";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2684; i++; id[i] = 2698; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "passport control"; fonet[i] = "/ˈpɑːspɔːt kənˈtrəʊl/"; cesky[i] = "pasová kontrola"; zvuk[i] = "passport-control";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2685; i++; id[i] = 2699; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "pilot"; fonet[i] = "/ˈpaɪlət/"; cesky[i] = "pilot"; zvuk[i] = "pilot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2686; i++; id[i] = 2700; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "plane"; fonet[i] = "/pleɪn/"; cesky[i] = "letadlo (kratší verze)"; zvuk[i] = "plane";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2687; i++; id[i] = 2701; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "seat"; fonet[i] = "/siːt/"; cesky[i] = "sedadlo"; zvuk[i] = "seat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2688; i++; id[i] = 2702; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "seatbelt"; fonet[i] = "/ˈsiːt ˌbelt/"; cesky[i] = "bezpečnostní pás"; zvuk[i] = "seatbelt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2689; i++; id[i] = 2703; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "security"; fonet[i] = "/sɪˈkjʊərəti/"; cesky[i] = "bezpečnostní rám"; zvuk[i] = "security";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2690; i++; id[i] = 2704; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "steward"; fonet[i] = "/ˈstjuːəd/"; cesky[i] = "stevard"; zvuk[i] = "steward";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2691; i++; id[i] = 2705; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "stewardess"; fonet[i] = "/ˈstjuːədes/"; cesky[i] = "letuška"; zvuk[i] = "stewardess";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2692; i++; id[i] = 2706; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "take"; fonet[i] = "/teɪk/"; cesky[i] = "vzít"; zvuk[i] = "take";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2693; i++; id[i] = 2707; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "take off"; fonet[i] = "/teɪk ɒf/"; cesky[i] = "vzlet"; zvuk[i] = "take-off";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2694; i++; id[i] = 2708; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "taxi"; fonet[i] = "/ˈtæksi/"; cesky[i] = "taxík"; zvuk[i] = "taxi2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2695; i++; id[i] = 2709; xx = 1; idKurz[i] = 24; idLekce[i] = 79; ang[i] = "turbulence"; fonet[i] = "/ˈtɜːbjələns/"; cesky[i] = "turbulence"; zvuk[i] = "turbulance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2696; i++; id[i] = 2710; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "air conditioner"; fonet[i] = "/ˈeə kənˌdɪʃənər/"; cesky[i] = "klimatizace"; zvuk[i] = "air-conditioner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2697; i++; id[i] = 2711; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "all-inclusive"; fonet[i] = "/ˌɔːl ɪnˈkluːsɪv/"; cesky[i] = "all-inclusive"; zvuk[i] = "all-inclusive";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2698; i++; id[i] = 2712; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "balcony"; fonet[i] = "/ˈbælkəni/"; cesky[i] = "balkón"; zvuk[i] = "balcony";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2699; i++; id[i] = 2713; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "bar"; fonet[i] = "/bɑːr/"; cesky[i] = "bar"; zvuk[i] = "bar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2700; i++; id[i] = 2714; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "beach"; fonet[i] = "/biːtʃ/"; cesky[i] = "pláž"; zvuk[i] = "beach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2701; i++; id[i] = 2715; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "bed and breakfast"; fonet[i] = "/ˌbed ən ˈbrekfəst/"; cesky[i] = "nocleh se snídaní"; zvuk[i] = "bed-and-breakfast";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2702; i++; id[i] = 2716; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "bed linen"; fonet[i] = "/ˈbed ˌlɪnɪn/"; cesky[i] = "povlečení"; zvuk[i] = "bed-linen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2703; i++; id[i] = 2717; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "board"; fonet[i] = "/bɔːd/"; cesky[i] = "stravování"; zvuk[i] = "board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2704; i++; id[i] = 2718; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "book"; fonet[i] = "/bʊk/"; cesky[i] = "rezervovat"; zvuk[i] = "book";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2705; i++; id[i] = 2719; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "by e-mail"; fonet[i] = "/baɪ iːmeɪl/"; cesky[i] = "e-mailem"; zvuk[i] = "by-e-mail";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2706; i++; id[i] = 2720; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "by phone"; fonet[i] = "/baɪ fəʊn/"; cesky[i] = "telefonem"; zvuk[i] = "by-phone";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2707; i++; id[i] = 2721; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "credit card"; fonet[i] = "/ˈkredɪt ˌkɑːd/"; cesky[i] = "creditní karta"; zvuk[i] = "credit-card";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2708; i++; id[i] = 2722; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "deposit"; fonet[i] = "/dɪˈpɒzɪt/"; cesky[i] = "záloha"; zvuk[i] = "deposit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2709; i++; id[i] = 2723; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "double bed"; fonet[i] = "/ˌdʌbəl ˈbed/"; cesky[i] = "dvojlůžko"; zvuk[i] = "double-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2710; i++; id[i] = 2724; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "expiration date"; fonet[i] = "/ˌekspəˈreɪʃən ˌdeɪt/"; cesky[i] = "den vypršení platnosti"; zvuk[i] = "expiration-date";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2711; i++; id[i] = 2725; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "extra bed"; fonet[i] = "/ˈekstrə bed/"; cesky[i] = "přistýlka"; zvuk[i] = "extra-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2712; i++; id[i] = 2726; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "find"; fonet[i] = "/faɪnd/"; cesky[i] = "najít"; zvuk[i] = "find";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2713; i++; id[i] = 2727; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "full board"; fonet[i] = "/ˌfʊl ˈbɔːd/"; cesky[i] = "plná penze"; zvuk[i] = "full-board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2714; i++; id[i] = 2728; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "hair dryer"; fonet[i] = "/ˈheər ˌdrɑɪər/"; cesky[i] = "fén"; zvuk[i] = "hairdryer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2715; i++; id[i] = 2729; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "half board"; fonet[i] = "/ˌha:f ˈbɔːd/"; cesky[i] = "polopenze"; zvuk[i] = "half-board";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2716; i++; id[i] = 2730; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "heating"; fonet[i] = "/ˈhiːtɪŋ/"; cesky[i] = "topení"; zvuk[i] = "heating";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2717; i++; id[i] = 2731; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "hostel"; fonet[i] = "/ˈhɒstəl/"; cesky[i] = "noclehárna, ubytvona"; zvuk[i] = "hostel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2718; i++; id[i] = 2732; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "hotel"; fonet[i] = "/həʊˈtel/"; cesky[i] = "hotel"; zvuk[i] = "hotel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2719; i++; id[i] = 2733; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "check in"; fonet[i] = "/ʧek ɪn/"; cesky[i] = "přihlášení (na hotel)"; zvuk[i] = "check-in";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2720; i++; id[i] = 2734; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "check out"; fonet[i] = "/ʧek aʊt/"; cesky[i] = "odhlášení (z hotelu)"; zvuk[i] = "check-out";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2721; i++; id[i] = 2735; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "key"; fonet[i] = "/kiː/"; cesky[i] = "klíč"; zvuk[i] = "key";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2722; i++; id[i] = 2736; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "maid"; fonet[i] = "/meɪd/"; cesky[i] = "pokojská"; zvuk[i] = "maid";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2723; i++; id[i] = 2737; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "motel"; fonet[i] = "/məʊˈtel/"; cesky[i] = "motel"; zvuk[i] = "motel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2724; i++; id[i] = 2738; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "open"; fonet[i] = "/ˈəʊpən/"; cesky[i] = "otevřený"; zvuk[i] = "open";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2725; i++; id[i] = 2739; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "overlook"; fonet[i] = "/ˌəʊvəˈlʊk/"; cesky[i] = "mít vyhlídku na"; zvuk[i] = "overlook";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2726; i++; id[i] = 2740; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "reception"; fonet[i] = "/rɪˈsepʃən/"; cesky[i] = "recepce"; zvuk[i] = "reception";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2727; i++; id[i] = 2741; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "receptionist"; fonet[i] = "/rɪˈsepʃənɪst/"; cesky[i] = "recepční"; zvuk[i] = "receptionist";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2728; i++; id[i] = 2742; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "room service"; fonet[i] = "/ˈruːm ˌsɜːvɪs/"; cesky[i] = "pokojová služba"; zvuk[i] = "room-service";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2729; i++; id[i] = 2743; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "sea"; fonet[i] = "/siː/"; cesky[i] = "moře"; zvuk[i] = "sea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2730; i++; id[i] = 2744; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "single bed"; fonet[i] = "/ˌsɪŋɡəl ˈbed/"; cesky[i] = "jednolůžko"; zvuk[i] = "single-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2731; i++; id[i] = 2745; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "smoke-free"; fonet[i] = "/ˌsməʊk ˈfriː/"; cesky[i] = "nekuřácký"; zvuk[i] = "smoke-free";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2732; i++; id[i] = 2746; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "staff"; fonet[i] = "/stɑːf/"; cesky[i] = "personál"; zvuk[i] = "staff";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2733; i++; id[i] = 2747; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "swimming pool"; fonet[i] = "/ˈswɪmɪŋ ˌpuːl/"; cesky[i] = "bazén"; zvuk[i] = "swimming-pool";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2734; i++; id[i] = 2748; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "telephone"; fonet[i] = "/ˈtelɪfəʊn/"; cesky[i] = "telefon"; zvuk[i] = "telephone";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2735; i++; id[i] = 2749; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "towel"; fonet[i] = "/taʊəl/"; cesky[i] = "ručník"; zvuk[i] = "towel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2736; i++; id[i] = 2750; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "twin bed"; fonet[i] = "/ˌtwɪn ˈbed/"; cesky[i] = "dvě samostatná lůžka"; zvuk[i] = "twin-bed";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2737; i++; id[i] = 2751; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "vacancy"; fonet[i] = "/ˈveɪkənsi/"; cesky[i] = "volné místo"; zvuk[i] = "vacancy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2738; i++; id[i] = 2752; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "view"; fonet[i] = "/vjuː/"; cesky[i] = "výhled"; zvuk[i] = "view";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2739; i++; id[i] = 2753; xx = 1; idKurz[i] = 24; idLekce[i] = 80; ang[i] = "wake-up call"; fonet[i] = "/ˈweɪk ʌp ˌkɔːl/"; cesky[i] = "buzení telefonem"; zvuk[i] = "wake-up-call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2740; i++; id[i] = 2754; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "bikini"; fonet[i] = "/bɪˈkiːni/"; cesky[i] = "bikiny"; zvuk[i] = "bikini";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2741; i++; id[i] = 2755; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "cap"; fonet[i] = "/kæp/"; cesky[i] = "kšiltovku"; zvuk[i] = "cap";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2742; i++; id[i] = 2756; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "dress"; fonet[i] = "/dres/"; cesky[i] = "šaty"; zvuk[i] = "dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2743; i++; id[i] = 2757; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "flip-flops"; fonet[i] = "/ˈflɪpflɒp/"; cesky[i] = "žabky"; zvuk[i] = "flip-flops";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2744; i++; id[i] = 2758; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "hat"; fonet[i] = "/hæt/"; cesky[i] = "klobouk"; zvuk[i] = "hat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2745; i++; id[i] = 2759; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "sandals"; fonet[i] = "/ˈsændəl/"; cesky[i] = "sandále"; zvuk[i] = "sandals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2746; i++; id[i] = 2760; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "shoes"; fonet[i] = "/ʃuːs/"; cesky[i] = "boty"; zvuk[i] = "shoes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2747; i++; id[i] = 2761; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "shorts"; fonet[i] = "/ʃɔːt/"; cesky[i] = "kraťasy"; zvuk[i] = "shorts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2748; i++; id[i] = 2762; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "skirt"; fonet[i] = "/skɜːt/"; cesky[i] = "sukně"; zvuk[i] = "skirt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2749; i++; id[i] = 2763; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "sunglasses"; fonet[i] = "/ˈsʌŋɡlɑːsɪz/"; cesky[i] = "sluneční brýle"; zvuk[i] = "sunglasses";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2750; i++; id[i] = 2764; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "swimming trunks"; fonet[i] = "/ˈswɪmɪŋ ˌtrʌŋks/"; cesky[i] = "koupací šortky"; zvuk[i] = "swimming-trunks";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2751; i++; id[i] = 2765; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "swimsuit"; fonet[i] = "/ˈswɪmsuːt/"; cesky[i] = "plavky"; zvuk[i] = "swimsuit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2752; i++; id[i] = 2766; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "tank top"; fonet[i] = "/ˈtæŋk ˌtɒp/"; cesky[i] = "tílko"; zvuk[i] = "tank-top";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2753; i++; id[i] = 2767; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "t-shirt"; fonet[i] = "/ˈtiːʃɜːt/"; cesky[i] = "tričko"; zvuk[i] = "t-shirt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2754; i++; id[i] = 2768; xx = 1; idKurz[i] = 24; idLekce[i] = 81; ang[i] = "wear"; fonet[i] = "/weə/"; cesky[i] = "nosit"; zvuk[i] = "wear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2755; i++; id[i] = 2769; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "boots"; fonet[i] = "/buːts/"; cesky[i] = "boty"; zvuk[i] = "boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2756; i++; id[i] = 2770; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "coat"; fonet[i] = "/kəʊt/"; cesky[i] = "kabát"; zvuk[i] = "coat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2757; i++; id[i] = 2771; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "gloves"; fonet[i] = "/ɡlʌvz/"; cesky[i] = "rukavice"; zvuk[i] = "gloves";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2758; i++; id[i] = 2772; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "high boots"; fonet[i] = "/haɪ buːts/"; cesky[i] = "kozačky"; zvuk[i] = "high-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2759; i++; id[i] = 2773; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "hiking boots"; fonet[i] = "/ˈhaɪkɪŋ buːts/"; cesky[i] = "pohorky"; zvuk[i] = "hiking-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2760; i++; id[i] = 2774; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "jumper"; fonet[i] = "/ˈdʒʌmpə/"; cesky[i] = "mikina"; zvuk[i] = "jumper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2761; i++; id[i] = 2775; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "long johns"; fonet[i] = "/ˈlɒŋ ˌdʒɒnz/"; cesky[i] = "podvlíkačky"; zvuk[i] = "long-johns";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2762; i++; id[i] = 2776; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "puffer jacket"; fonet[i] = "/ˈpʌfə ˈʤækɪt/"; cesky[i] = "péřová bunda"; zvuk[i] = "puffer-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2763; i++; id[i] = 2777; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "scarf"; fonet[i] = "/skɑːf/"; cesky[i] = "šála"; zvuk[i] = "scarf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2764; i++; id[i] = 2778; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "snow boots"; fonet[i] = "/snəʊ buːts/"; cesky[i] = "sněhule"; zvuk[i] = "snow-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2765; i++; id[i] = 2779; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "socks"; fonet[i] = "/sɒks/"; cesky[i] = "ponožky"; zvuk[i] = "socks";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2766; i++; id[i] = 2780; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "thermal underwear"; fonet[i] = "/ˌθɜːməl ˈʌndəweə/"; cesky[i] = "termo prádlo"; zvuk[i] = "thermal-underwear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2767; i++; id[i] = 2781; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "tights"; fonet[i] = "/taɪts/"; cesky[i] = "punčocháče"; zvuk[i] = "tights";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2768; i++; id[i] = 2782; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "trousers"; fonet[i] = "/ˈtraʊzəz/"; cesky[i] = "kalhoty"; zvuk[i] = "trousers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2769; i++; id[i] = 2783; xx = 1; idKurz[i] = 24; idLekce[i] = 82; ang[i] = "woolly hat"; fonet[i] = "/ˈwʊli hæt/"; cesky[i] = "vlněná čepice"; zvuk[i] = "woolly-hat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2770; i++; id[i] = 2784; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "boxers"; fonet[i] = "/ˈbɒksəz/"; cesky[i] = "boxerky"; zvuk[i] = "boxers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2771; i++; id[i] = 2785; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "bra"; fonet[i] = "/brɑː/"; cesky[i] = "podprsenka"; zvuk[i] = "bra";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2772; i++; id[i] = 2786; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "cardigan"; fonet[i] = "/ˈkɑːdɪɡən/"; cesky[i] = "vestička, světřík"; zvuk[i] = "cardigan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2773; i++; id[i] = 2787; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "casual clothes"; fonet[i] = "/ˈkæʒuəl kləʊðz/"; cesky[i] = "volnočasové oblečení"; zvuk[i] = "casual-clothes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2774; i++; id[i] = 2788; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "denim jacket"; fonet[i] = "/ˈden.ɪm ˈdʒækɪt/"; cesky[i] = "džínová bunda"; zvuk[i] = "denim-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2775; i++; id[i] = 2789; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "dressing gown"; fonet[i] = "/ˈdresɪŋ ˌɡaʊn/"; cesky[i] = "župan"; zvuk[i] = "dressing-gown";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2776; i++; id[i] = 2790; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "jacket"; fonet[i] = "/ˈdʒækɪt/"; cesky[i] = "bunda"; zvuk[i] = "jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2777; i++; id[i] = 2791; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "jeans"; fonet[i] = "/dʒiːnz/"; cesky[i] = "džíny"; zvuk[i] = "jeans";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2778; i++; id[i] = 2792; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "knickers"; fonet[i] = "/ˈnɪkəz/"; cesky[i] = "kalhotky"; zvuk[i] = "knickers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2779; i++; id[i] = 2793; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "leather jacket"; fonet[i] = "/ˈleðə ˈdʒækɪt/"; cesky[i] = "kožená bunda"; zvuk[i] = "leather-jacket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2780; i++; id[i] = 2794; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "leggings"; fonet[i] = "/ˈleɡɪŋz/"; cesky[i] = "legíny"; zvuk[i] = "leggings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2781; i++; id[i] = 2795; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "nightie"; fonet[i] = "/ˈnaɪti/"; cesky[i] = "dámská košile"; zvuk[i] = "nightie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2782; i++; id[i] = 2796; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "panties"; fonet[i] = "/ˈpæntiz/"; cesky[i] = "kalhotky"; zvuk[i] = "panties";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2783; i++; id[i] = 2797; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "pants"; fonet[i] = "/pænts/"; cesky[i] = "slipy"; zvuk[i] = "pants";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2784; i++; id[i] = 2798; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "pyjamas"; fonet[i] = "/pɪˈdʒɑːməz/"; cesky[i] = "požamo"; zvuk[i] = "pyjamas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2785; i++; id[i] = 2799; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "slippers"; fonet[i] = "/ˈslɪpəz/"; cesky[i] = "bačkory"; zvuk[i] = "slippers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2786; i++; id[i] = 2800; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "sweater"; fonet[i] = "/ˈswetə/"; cesky[i] = "svetr"; zvuk[i] = "sweater";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2787; i++; id[i] = 2801; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "sweatpants"; fonet[i] = "/ˈswetpænts/"; cesky[i] = "tepláky"; zvuk[i] = "sweatpants";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2788; i++; id[i] = 2802; xx = 1; idKurz[i] = 24; idLekce[i] = 83; ang[i] = "underwear"; fonet[i] = "/ˈʌndəweə/"; cesky[i] = "spodní prádlo"; zvuk[i] = "underwear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2789; i++; id[i] = 2803; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "belt"; fonet[i] = "/belt/"; cesky[i] = "pásek"; zvuk[i] = "belt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2790; i++; id[i] = 2804; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "black tie"; fonet[i] = "/ˌblæk ˈtaɪ/"; cesky[i] = "společenské oblečení"; zvuk[i] = "black-tie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2791; i++; id[i] = 2805; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "bow-tie"; fonet[i] = "/ˌbəʊ ˈtaɪ/"; cesky[i] = "motýlek"; zvuk[i] = "bow-tie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2792; i++; id[i] = 2806; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "bride"; fonet[i] = "/braɪd/"; cesky[i] = "nevěsta"; zvuk[i] = "bride";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2793; i++; id[i] = 2807; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "dress code"; fonet[i] = "/ˈdres ˌkəʊd/"; cesky[i] = "předepsané oblečení"; zvuk[i] = "dress-code";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2794; i++; id[i] = 2808; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "formal clothes"; fonet[i] = "/ˈfɔːməl kləʊðz/"; cesky[i] = "společenské oblečení"; zvuk[i] = "formal-clothes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2795; i++; id[i] = 2809; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "handkerchief"; fonet[i] = "/ˈhæŋkətʃiːf/"; cesky[i] = "kapeník"; zvuk[i] = "handkerchief";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2796; i++; id[i] = 2810; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "long dress"; fonet[i] = "/lɒŋ dres/"; cesky[i] = "dlouhé šaty"; zvuk[i] = "long-dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2797; i++; id[i] = 2811; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "shame"; fonet[i] = "/ʃeɪm/"; cesky[i] = "ostuda, škoda"; zvuk[i] = "shame";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2798; i++; id[i] = 2812; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "shirt"; fonet[i] = "/ʃɜːt/"; cesky[i] = "košile"; zvuk[i] = "shirt";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2799; i++; id[i] = 2813; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "short dress"; fonet[i] = "/ʃɔːt dres/"; cesky[i] = "krátké šaty"; zvuk[i] = "short-dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2800; i++; id[i] = 2814; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "smart"; fonet[i] = "/smɑːt/"; cesky[i] = "chytrý, elegantní"; zvuk[i] = "smart";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2801; i++; id[i] = 2815; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "smart-casual"; fonet[i] = "/smɑːt ˈkæʒ.u.əl/"; cesky[i] = "neformálně-elegantní oblečení"; zvuk[i] = "smart-casual";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2802; i++; id[i] = 2816; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "suit"; fonet[i] = "/suːt/"; cesky[i] = "oblek"; zvuk[i] = "suit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2803; i++; id[i] = 2817; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "tie"; fonet[i] = "/taɪ/"; cesky[i] = "kravata"; zvuk[i] = "tie";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2804; i++; id[i] = 2818; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "waistcoat"; fonet[i] = "/ˈweɪskəʊt/"; cesky[i] = "vesta od obleku"; zvuk[i] = "waistcoat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2805; i++; id[i] = 2819; xx = 1; idKurz[i] = 24; idLekce[i] = 84; ang[i] = "wedding dress"; fonet[i] = "/ˈwedɪŋ dres/"; cesky[i] = "svatební šaty"; zvuk[i] = "wedding-dress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2806; i++; id[i] = 2820; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "animal"; fonet[i] = "/ˈænɪməl/"; cesky[i] = "zvíře"; zvuk[i] = "animal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2807; i++; id[i] = 2821; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "cage"; fonet[i] = "/keɪdʒ/"; cesky[i] = "klec"; zvuk[i] = "cage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2808; i++; id[i] = 2822; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "cat"; fonet[i] = "/kæt/"; cesky[i] = "kočka"; zvuk[i] = "cat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2809; i++; id[i] = 2823; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "claws"; fonet[i] = "/klɔːz/"; cesky[i] = "drápy"; zvuk[i] = "claws";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2810; i++; id[i] = 2824; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "collar"; fonet[i] = "/ˈkɒlə/"; cesky[i] = "obojek"; zvuk[i] = "collar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2811; i++; id[i] = 2825; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "dog"; fonet[i] = "/dɒɡ/"; cesky[i] = "pes"; zvuk[i] = "dog";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2812; i++; id[i] = 2826; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "ferret"; fonet[i] = "/ˈferɪt/"; cesky[i] = "fretka"; zvuk[i] = "ferret";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2813; i++; id[i] = 2827; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "fish"; fonet[i] = "/fɪʃ/"; cesky[i] = "ryba"; zvuk[i] = "fish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2814; i++; id[i] = 2828; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "fur"; fonet[i] = "/fɜː/"; cesky[i] = "srst"; zvuk[i] = "fur";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2815; i++; id[i] = 2829; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "goldfish"; fonet[i] = "/ˈɡəʊldfɪʃ/"; cesky[i] = "zlatá ryba"; zvuk[i] = "goldfish";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2816; i++; id[i] = 2830; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "guinea pig"; fonet[i] = "/ˈɡɪni ˌpɪɡ/"; cesky[i] = "morče"; zvuk[i] = "guinea-pig";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2817; i++; id[i] = 2831; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "hamster"; fonet[i] = "/ˈhæmstə/"; cesky[i] = "křeček"; zvuk[i] = "hamster";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2818; i++; id[i] = 2832; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "hedgehog"; fonet[i] = "/ˈhedʒhɒɡ/"; cesky[i] = "ježek"; zvuk[i] = "hedgehog";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2819; i++; id[i] = 2833; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "kitten"; fonet[i] = "/ˈkɪtən/"; cesky[i] = "kotě"; zvuk[i] = "kitten";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2820; i++; id[i] = 2834; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "leash"; fonet[i] = "/liːʃ/"; cesky[i] = "vodítko"; zvuk[i] = "leash";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2821; i++; id[i] = 2835; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "muzzle"; fonet[i] = "/ˈmʌzəl/"; cesky[i] = "náhubek, čumák"; zvuk[i] = "muzzle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2822; i++; id[i] = 2836; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "pet"; fonet[i] = "/pet/"; cesky[i] = "domácí zvíře"; zvuk[i] = "pet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2823; i++; id[i] = 2837; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "puppy"; fonet[i] = "/ˈpʌpi/"; cesky[i] = "štěně"; zvuk[i] = "puppy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2824; i++; id[i] = 2838; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "rabbit"; fonet[i] = "/ˈræbɪt/"; cesky[i] = "králík"; zvuk[i] = "rabbit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2825; i++; id[i] = 2839; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "rat"; fonet[i] = "/ræt/"; cesky[i] = "krysa"; zvuk[i] = "rat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2826; i++; id[i] = 2840; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "tank"; fonet[i] = "/tæŋk/"; cesky[i] = "akvárium"; zvuk[i] = "tank";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2827; i++; id[i] = 2841; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "walk"; fonet[i] = "/wɔːk/"; cesky[i] = "venčení"; zvuk[i] = "walk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2828; i++; id[i] = 2842; xx = 1; idKurz[i] = 24; idLekce[i] = 85; ang[i] = "whisker"; fonet[i] = "/ˈwɪskər/"; cesky[i] = "vousy, vousky, kníry"; zvuk[i] = "whisker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2829; i++; id[i] = 2843; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "bird"; fonet[i] = "/bɜːd/"; cesky[i] = "pták"; zvuk[i] = "bird";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2830; i++; id[i] = 2844; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "calf"; fonet[i] = "/kɑːf/"; cesky[i] = "tele"; zvuk[i] = "calf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2831; i++; id[i] = 2845; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "cockerel"; fonet[i] = "/ˈkɒkərəl/ "; cesky[i] = "kohout"; zvuk[i] = "cockerel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2832; i++; id[i] = 2846; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "cow"; fonet[i] = "/kaʊ/"; cesky[i] = "kráva"; zvuk[i] = "cow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2833; i++; id[i] = 2847; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "donkey"; fonet[i] = "/ˈdɒŋki/"; cesky[i] = "osel"; zvuk[i] = "donkey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2834; i++; id[i] = 2848; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "duck"; fonet[i] = "/dʌk/"; cesky[i] = "kachna"; zvuk[i] = "duck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2835; i++; id[i] = 2849; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "farm"; fonet[i] = "/fɑːm/"; cesky[i] = "farma"; zvuk[i] = "farm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2836; i++; id[i] = 2850; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "farm animals"; fonet[i] = "/fɑːm ˈænɪməls/"; cesky[i] = "hospodářská zvířata"; zvuk[i] = "farm-animals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2837; i++; id[i] = 2851; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "geese"; fonet[i] = "/ɡiːs/"; cesky[i] = "husy"; zvuk[i] = "geese";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2838; i++; id[i] = 2852; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "goat"; fonet[i] = "/ɡəʊt/"; cesky[i] = "koza"; zvuk[i] = "goat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2839; i++; id[i] = 2853; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "goose"; fonet[i] = "/ɡuːs/"; cesky[i] = "husa"; zvuk[i] = "goose";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2840; i++; id[i] = 2854; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "hen"; fonet[i] = "/hen/"; cesky[i] = "slepice"; zvuk[i] = "hen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2841; i++; id[i] = 2855; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "henhouse"; fonet[i] = "/ˈhɛnhaʊs/"; cesky[i] = "kurník"; zvuk[i] = "henhouse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2842; i++; id[i] = 2856; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "horse"; fonet[i] = "/hɔːs/"; cesky[i] = "kůň"; zvuk[i] = "horse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2843; i++; id[i] = 2857; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "chicken"; fonet[i] = "/ˈtʃɪkɪn/"; cesky[i] = "kuře"; zvuk[i] = "chicken";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2844; i++; id[i] = 2858; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "kid"; fonet[i] = "/kɪd/"; cesky[i] = "kůzle"; zvuk[i] = "kid";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2845; i++; id[i] = 2859; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "lamb"; fonet[i] = "/læm/"; cesky[i] = "jehně"; zvuk[i] = "lamb";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2846; i++; id[i] = 2860; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "pig"; fonet[i] = "/pɪɡ/"; cesky[i] = "prase"; zvuk[i] = "pig";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2847; i++; id[i] = 2861; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "piglet"; fonet[i] = "/ˈpɪɡlət/"; cesky[i] = "sele"; zvuk[i] = "piglet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2848; i++; id[i] = 2862; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "sheep"; fonet[i] = "/ʃiːp/"; cesky[i] = "ovce"; zvuk[i] = "sheep";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2849; i++; id[i] = 2863; xx = 1; idKurz[i] = 24; idLekce[i] = 86; ang[i] = "stables"; fonet[i] = "/ˈsteɪbəlz/"; cesky[i] = "stáje"; zvuk[i] = "stables";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2850; i++; id[i] = 2864; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "annoying"; fonet[i] = "/əˈnɔɪɪŋ/"; cesky[i] = "nepříjemné, otravné"; zvuk[i] = "annoying";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2851; i++; id[i] = 2865; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "ant"; fonet[i] = "/ænt/"; cesky[i] = "mravenec"; zvuk[i] = "ant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2852; i++; id[i] = 2866; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "bee"; fonet[i] = "/biː/"; cesky[i] = "včela"; zvuk[i] = "bee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2853; i++; id[i] = 2867; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "beetle"; fonet[i] = "/ˈbiːtəl/"; cesky[i] = "brouk (s tvrdým krunýřem)"; zvuk[i] = "beetle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2854; i++; id[i] = 2868; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "bumblebee"; fonet[i] = "/ˈbʌmbəlbiː/"; cesky[i] = "čmelák"; zvuk[i] = "bumblebee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2855; i++; id[i] = 2869; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "butterfly"; fonet[i] = "/ˈbʌtəflaɪ/"; cesky[i] = "motýl"; zvuk[i] = "butterfly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2856; i++; id[i] = 2870; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "caterpillar"; fonet[i] = "/ˈkætəpɪlə/"; cesky[i] = "housenka"; zvuk[i] = "caterpillar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2857; i++; id[i] = 2871; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "cockroach"; fonet[i] = "/ˈkɒkrəʊtʃ/"; cesky[i] = "šváb"; zvuk[i] = "cockroach";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2858; i++; id[i] = 2872; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "crawling"; fonet[i] = "/krɔːl/"; cesky[i] = "lezoucí, plazící"; zvuk[i] = "crawling";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2859; i++; id[i] = 2873; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "earthworm"; fonet[i] = "/ˈɜːθwɜːm/"; cesky[i] = "žížala"; zvuk[i] = "earthworm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2860; i++; id[i] = 2874; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "firefly"; fonet[i] = "/ˈfaɪəflaɪ/"; cesky[i] = "světluška"; zvuk[i] = "firefly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2861; i++; id[i] = 2875; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "fly"; fonet[i] = "/flaɪ/"; cesky[i] = "moucha"; zvuk[i] = "fly";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2862; i++; id[i] = 2876; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "flying"; fonet[i] = "/ˈflaɪɪŋ/"; cesky[i] = "létavé"; zvuk[i] = "flying";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2863; i++; id[i] = 2877; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "insects"; fonet[i] = "/ˈɪnsekt/"; cesky[i] = "hmyz, brouci"; zvuk[i] = "insects";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2864; i++; id[i] = 2878; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "ladybird"; fonet[i] = "/ˈleɪdibɜːd/"; cesky[i] = "beruška"; zvuk[i] = "ladybird";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2865; i++; id[i] = 2879; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "mosquito"; fonet[i] = "/məˈskiːtəʊ/"; cesky[i] = "komár"; zvuk[i] = "mosquito";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2866; i++; id[i] = 2880; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "spider"; fonet[i] = "/ˈspaɪdər/"; cesky[i] = "pavouk"; zvuk[i] = "spider";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2867; i++; id[i] = 2881; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "tick"; fonet[i] = "/tɪk/"; cesky[i] = "klíště"; zvuk[i] = "tick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2868; i++; id[i] = 2882; xx = 1; idKurz[i] = 24; idLekce[i] = 87; ang[i] = "wasp"; fonet[i] = "/wɒsp/"; cesky[i] = "vosa"; zvuk[i] = "wasp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2869; i++; id[i] = 2883; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "bear"; fonet[i] = "/beə/"; cesky[i] = "medvěd"; zvuk[i] = "bear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2870; i++; id[i] = 2884; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "birds"; fonet[i] = "/bɜːds/"; cesky[i] = "ptáci"; zvuk[i] = "birds";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2871; i++; id[i] = 2885; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "crocodile"; fonet[i] = "/ˈkrɒkədaɪl/"; cesky[i] = "krokodýl"; zvuk[i] = "crocodile";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2872; i++; id[i] = 2886; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "elephant"; fonet[i] = "/ˈelɪfənt/"; cesky[i] = "slon"; zvuk[i] = "elephant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2873; i++; id[i] = 2887; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "emu"; fonet[i] = "/ˈiːmjuː/"; cesky[i] = "emu"; zvuk[i] = "emu";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2874; i++; id[i] = 2888; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "exotic animals"; fonet[i] = "/ɪɡˈzɒtɪk ˈæn.ɪ.məls/"; cesky[i] = "exotická zvířata"; zvuk[i] = "exotic-animals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2875; i++; id[i] = 2889; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "flamingo"; fonet[i] = "/fləˈmɪŋɡəʊ/"; cesky[i] = "plaměňák"; zvuk[i] = "flamingo";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2876; i++; id[i] = 2890; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "giraffe"; fonet[i] = "/dʒɪˈrɑːf/"; cesky[i] = "žirafa"; zvuk[i] = "giraffe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2877; i++; id[i] = 2891; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "gorilla"; fonet[i] = "/ɡəˈrɪlə/"; cesky[i] = "gorila"; zvuk[i] = "gorilla";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2878; i++; id[i] = 2892; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "hippo"; fonet[i] = "/ˈhɪpəʊ/"; cesky[i] = "hroch"; zvuk[i] = "hippo";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2879; i++; id[i] = 2893; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "cheetah"; fonet[i] = "/ˈtʃiːtə/"; cesky[i] = "gepard"; zvuk[i] = "cheetah";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2880; i++; id[i] = 2894; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "chimpanzee"; fonet[i] = "/ˌtʃɪmpænˈziː/"; cesky[i] = "šimpanz"; zvuk[i] = "chimpanzee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2881; i++; id[i] = 2895; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "lion"; fonet[i] = "/ˈlaɪən/"; cesky[i] = "lev"; zvuk[i] = "lion";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2882; i++; id[i] = 2896; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "lizard"; fonet[i] = "/ˈlɪzəd/"; cesky[i] = "ještěrka"; zvuk[i] = "lizard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2883; i++; id[i] = 2897; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "llama"; fonet[i] = "/ˈlɑːmə/"; cesky[i] = "lama"; zvuk[i] = "llama";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2884; i++; id[i] = 2898; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "mammals"; fonet[i] = "/ˈmæməls/"; cesky[i] = "savci"; zvuk[i] = "mammals";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2885; i++; id[i] = 2899; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "monkey"; fonet[i] = "/ˈmʌŋki/"; cesky[i] = "opice"; zvuk[i] = "monkey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2886; i++; id[i] = 2900; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "ostrich"; fonet[i] = "/ˈɒstrɪtʃ/"; cesky[i] = "pštros"; zvuk[i] = "ostrich";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2887; i++; id[i] = 2901; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "panda"; fonet[i] = "/ˈpændə/"; cesky[i] = "panda"; zvuk[i] = "panda";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2888; i++; id[i] = 2902; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "penguin"; fonet[i] = "/ˈpeŋɡwɪn/"; cesky[i] = "tučňák"; zvuk[i] = "penguin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2889; i++; id[i] = 2903; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "reptiles"; fonet[i] = "/ˈreptaɪls/"; cesky[i] = "plazi"; zvuk[i] = "reptiles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2890; i++; id[i] = 2904; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "rhino"; fonet[i] = "/ˈraɪnəʊ/"; cesky[i] = "nosorožec"; zvuk[i] = "rhino";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2891; i++; id[i] = 2905; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "snake"; fonet[i] = "/sneɪk/"; cesky[i] = "had"; zvuk[i] = "snake";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2892; i++; id[i] = 2906; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "tiger"; fonet[i] = "/ˈtaɪɡə/"; cesky[i] = "tygr"; zvuk[i] = "tiger";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2893; i++; id[i] = 2907; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "tortoise"; fonet[i] = "/ˈtɔːtəs/"; cesky[i] = "suchozemská želva"; zvuk[i] = "tortoise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2894; i++; id[i] = 2908; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "turtle"; fonet[i] = "/ˈtɜːtəl/"; cesky[i] = "želva"; zvuk[i] = "turtle";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2895; i++; id[i] = 2909; xx = 1; idKurz[i] = 24; idLekce[i] = 88; ang[i] = "zebra"; fonet[i] = "/ˈzebrə/"; cesky[i] = "zebra"; zvuk[i] = "zebra";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2896; i++; id[i] = 2910; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "adverts"; fonet[i] = "/ˈædvɜːts/"; cesky[i] = "reklamy"; zvuk[i] = "adverts";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2897; i++; id[i] = 2911; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "classical music"; fonet[i] = "/ˈklæsɪkəl ˈmju:zɪk/"; cesky[i] = "klasická hudba"; zvuk[i] = "classical-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2898; i++; id[i] = 2912; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "country music"; fonet[i] = "/ˈkʌntri ˌmjuːzɪk/"; cesky[i] = "country hudba"; zvuk[i] = "country-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2899; i++; id[i] = 2913; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "crime series"; fonet[i] = "/kraɪm ˈsɪəriːz/"; cesky[i] = "kriminálka"; zvuk[i] = "crime-series";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2900; i++; id[i] = 2914; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "drama series"; fonet[i] = "/ˈdrɑːmə ˈsɪəriːz/"; cesky[i] = "dramtické seriály"; zvuk[i] = "drama-series";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2901; i++; id[i] = 2915; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "entertainment"; fonet[i] = "/entəˈteɪnmənt/"; cesky[i] = "zábavní pořad"; zvuk[i] = "entertainment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2902; i++; id[i] = 2916; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "films"; fonet[i] = "/fɪlm/"; cesky[i] = "filmy"; zvuk[i] = "films";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2903; i++; id[i] = 2917; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "game show"; fonet[i] = "/ˈɡeɪm ˌʃəʊ/"; cesky[i] = "televizní soutěž"; zvuk[i] = "gameshow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2904; i++; id[i] = 2918; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "change"; fonet[i] = "/tʃeɪndʒ/"; cesky[i] = "změnit, přepnout"; zvuk[i] = "change";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2905; i++; id[i] = 2919; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "channel"; fonet[i] = "/ˈtʃænəl/"; cesky[i] = "televizní kanál"; zvuk[i] = "channel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2906; i++; id[i] = 2920; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "listen"; fonet[i] = "/ˈlɪsən/"; cesky[i] = "poslouhat"; zvuk[i] = "listen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2907; i++; id[i] = 2921; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "listen to the radio"; fonet[i] = "/ˈlɪsən tuː ðə ˈreɪdiəʊ/"; cesky[i] = "poslouchat rádio"; zvuk[i] = "listen-to-the-radio";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2908; i++; id[i] = 2922; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "music"; fonet[i] = "/ˈmjuːzɪk/"; cesky[i] = "hudba"; zvuk[i] = "music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2909; i++; id[i] = 2923; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "news"; fonet[i] = "/njuːz/"; cesky[i] = "zprávy"; zvuk[i] = "news";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2910; i++; id[i] = 2924; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "pop music"; fonet[i] = "/ˌpɒp ˈmjuːzɪk/"; cesky[i] = "popová hudba"; zvuk[i] = "pop-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2911; i++; id[i] = 2925; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "presenter"; fonet[i] = "/prɪˈzentə/"; cesky[i] = "moderátor"; zvuk[i] = "presenter";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2912; i++; id[i] = 2926; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "radio"; fonet[i] = "/ˈreɪdiəʊ/"; cesky[i] = "rádio"; zvuk[i] = "radio";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2913; i++; id[i] = 2927; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "radio station"; fonet[i] = "/ˈreɪdɪəʊ ˈsteɪʃən/"; cesky[i] = "rádiová stanice"; zvuk[i] = "radio-station";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2914; i++; id[i] = 2928; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "reality tv"; fonet[i] = "/riˈælɪti tiːˌviː/"; cesky[i] = "reality show"; zvuk[i] = "reality-tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2915; i++; id[i] = 2929; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "rock music"; fonet[i] = "/rɒk ˈmjuːzɪk/"; cesky[i] = "roková hudba"; zvuk[i] = "rock-music";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2916; i++; id[i] = 2930; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "sitcom"; fonet[i] = "/ˈsɪtkɒm/"; cesky[i] = "situáční komedie"; zvuk[i] = "sitcom";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2917; i++; id[i] = 2931; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "soap opera"; fonet[i] = "/ˈsəʊp ˌɒpərə/"; cesky[i] = "telenovela"; zvuk[i] = "soap-opera";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2918; i++; id[i] = 2932; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "switch off"; fonet[i] = "/swɪtʃ off/"; cesky[i] = "vypnout"; zvuk[i] = "switch-off";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2919; i++; id[i] = 2933; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "switch on"; fonet[i] = "/swɪtʃ on/"; cesky[i] = "zapnout"; zvuk[i] = "switch-on";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2920; i++; id[i] = 2934; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "talk show"; fonet[i] = "/ˈtɔːk ˌʃəʊ/"; cesky[i] = "talk show"; zvuk[i] = "talk-show";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2921; i++; id[i] = 2935; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "television"; fonet[i] = "/ˈtelɪvɪʒən/"; cesky[i] = "televize"; zvuk[i] = "television";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2922; i++; id[i] = 2936; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "tv"; fonet[i] = "/ˌtiːˈviː/"; cesky[i] = "televize (zkráceně)"; zvuk[i] = "tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2923; i++; id[i] = 2937; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "tv programme"; fonet[i] = "/ˌtiːˈviː ˈprəʊɡræm/"; cesky[i] = "televizní program"; zvuk[i] = "tv-programme";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2924; i++; id[i] = 2938; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "tv series"; fonet[i] = "/ˌtiːˈviː ˈsɪəriːz/"; cesky[i] = "seriály"; zvuk[i] = "tv-series";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2925; i++; id[i] = 2939; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "watch"; fonet[i] = "/wɒʧ/"; cesky[i] = "koukat, sledovat, dívat se"; zvuk[i] = "watch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2926; i++; id[i] = 2940; xx = 1; idKurz[i] = 24; idLekce[i] = 89; ang[i] = "watch the tv"; fonet[i] = "/wɒʧ ðə ˌtiːˈviː/"; cesky[i] = "koukat na televizi"; zvuk[i] = "watch-the-tv";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2927; i++; id[i] = 2941; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "act"; fonet[i] = "/ækt/"; cesky[i] = "dějství"; zvuk[i] = "act";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2928; i++; id[i] = 2942; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "action"; fonet[i] = "/ˈækʃən/"; cesky[i] = "akční"; zvuk[i] = "action";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2929; i++; id[i] = 2943; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "action thriller"; fonet[i] = "/ˈækʃən ˈθrɪlə/"; cesky[i] = "akční detektivka"; zvuk[i] = "action-thriller";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2930; i++; id[i] = 2944; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "actor"; fonet[i] = "/ˈæktə/"; cesky[i] = "herec"; zvuk[i] = "actor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2931; i++; id[i] = 2945; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "actress"; fonet[i] = "/ˈæktrəs/"; cesky[i] = "herečka"; zvuk[i] = "actress";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2932; i++; id[i] = 2946; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "audience"; fonet[i] = "/ˈɔːdiəns/"; cesky[i] = "diváci"; zvuk[i] = "audience";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2933; i++; id[i] = 2947; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "auditorium"; fonet[i] = "/ˌɔːdɪˈtɔːriəm/"; cesky[i] = "hlediště"; zvuk[i] = "auditorium";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2934; i++; id[i] = 2948; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "ballet"; fonet[i] = "/ˈbæleɪ/"; cesky[i] = "balet"; zvuk[i] = "ballet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2935; i++; id[i] = 2949; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "buy a ticket"; fonet[i] = "/baɪ ə ˈtɪkɪt/"; cesky[i] = "koupit lístek"; zvuk[i] = "buy-a-ticket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2936; i++; id[i] = 2950; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "canvas"; fonet[i] = "/ˈkænvəs/"; cesky[i] = "plátno"; zvuk[i] = "canvas";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2937; i++; id[i] = 2951; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "cinema"; fonet[i] = "/ˈsɪnəmə/"; cesky[i] = "kino"; zvuk[i] = "cinema";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2938; i++; id[i] = 2952; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "comedy"; fonet[i] = "/ˈkɒmədi/"; cesky[i] = "komedie"; zvuk[i] = "comedy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2939; i++; id[i] = 2953; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "genre"; fonet[i] = "/ˈʒɑ̃ːrə/"; cesky[i] = "žánr"; zvuk[i] = "genre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2940; i++; id[i] = 2954; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "intermission"; fonet[i] = "/ˌɪntəˈmɪʃən/"; cesky[i] = "přestávka"; zvuk[i] = "intermission";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2941; i++; id[i] = 2955; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "musical"; fonet[i] = "/ˈmjuːzɪkəl/"; cesky[i] = "muzikál"; zvuk[i] = "musical";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2942; i++; id[i] = 2956; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "national"; fonet[i] = "/ˈnæʃənəl/"; cesky[i] = "národní"; zvuk[i] = "national";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2943; i++; id[i] = 2957; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "popcorn"; fonet[i] = "/ˈpɒpkɔːn/"; cesky[i] = "popcorn"; zvuk[i] = "popcorn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2944; i++; id[i] = 2958; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "production"; fonet[i] = "/prəˈdʌkʃən/"; cesky[i] = "produkce, výroba, dílo"; zvuk[i] = "production";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2945; i++; id[i] = 2959; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "programme"; fonet[i] = "/ˈprəʊɡræm/"; cesky[i] = "program"; zvuk[i] = "programme";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2946; i++; id[i] = 2960; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "romantic"; fonet[i] = "/rəʊˈmæntɪk/"; cesky[i] = "romantické"; zvuk[i] = "romantic";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2947; i++; id[i] = 2961; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "romantic comedy"; fonet[i] = "/rəʊˈmæntɪk ˈkɒmədi/"; cesky[i] = "romantická komedie"; zvuk[i] = "romantic-comedy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2948; i++; id[i] = 2962; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "row"; fonet[i] = "/rəʊ/"; cesky[i] = "řada"; zvuk[i] = "row";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2949; i++; id[i] = 2963; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "screen"; fonet[i] = "/skriːn/"; cesky[i] = "obrazovka"; zvuk[i] = "screen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2950; i++; id[i] = 2964; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "seat"; fonet[i] = "/siːt/"; cesky[i] = "sedadlo"; zvuk[i] = "seat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2951; i++; id[i] = 2965; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "speakers"; fonet[i] = "/ˈspiːkəz/"; cesky[i] = "reproduktory"; zvuk[i] = "speakers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2952; i++; id[i] = 2966; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "stage"; fonet[i] = "/steɪdʒ/"; cesky[i] = "jeviště"; zvuk[i] = "stage";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2953; i++; id[i] = 2967; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "theatre"; fonet[i] = "/ˈθɪətə/"; cesky[i] = "divadlo"; zvuk[i] = "theatre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2954; i++; id[i] = 2968; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "theatre play"; fonet[i] = "/ˈθɪətə pleɪ/"; cesky[i] = "divadelní hra"; zvuk[i] = "theatreplay2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2955; i++; id[i] = 2969; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "thriller"; fonet[i] = "/ˈθrɪlə/"; cesky[i] = "detektivka"; zvuk[i] = "thriller";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2956; i++; id[i] = 2970; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "tragedy"; fonet[i] = "/ˈtrædʒədi/"; cesky[i] = "tragédie"; zvuk[i] = "tragedy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2957; i++; id[i] = 2971; xx = 1; idKurz[i] = 24; idLekce[i] = 90; ang[i] = "usherette"; fonet[i] = "/ˌʌʃəˈret/"; cesky[i] = "uvaděčka"; zvuk[i] = "usherette";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2958; i++; id[i] = 2972; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "admission fee"; fonet[i] = "/ədˈmɪʃən fiː/"; cesky[i] = "vstupní poplatek"; zvuk[i] = "admission-fee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2959; i++; id[i] = 2973; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "archeological museum"; fonet[i] = "/ˌɑːkɪəˈlɒʤɪkəl mjuːˈzɪəm/"; cesky[i] = "archeologické muzeum"; zvuk[i] = "archeological-museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2960; i++; id[i] = 2974; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "art gallery"; fonet[i] = "/ˈɑːt ˌɡæləri/"; cesky[i] = "galerie výtvarného umění"; zvuk[i] = "art-gallery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2961; i++; id[i] = 2975; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "artefact"; fonet[i] = "/ˈɑːtəfækt/"; cesky[i] = "artefakty"; zvuk[i] = "artefact";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2962; i++; id[i] = 2976; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "audio-guide"; fonet[i] = "/ˈɔːdɪˌəʊ gaɪd/"; cesky[i] = "zvukového průvodce"; zvuk[i] = "audio-guide";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2963; i++; id[i] = 2977; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "café"; fonet[i] = "/ˈkæfeɪ/"; cesky[i] = "kavárna"; zvuk[i] = "cafe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2964; i++; id[i] = 2978; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "city museum"; fonet[i] = "/ˈsɪti mjuːˈzɪəm/"; cesky[i] = "městské muzeum"; zvuk[i] = "city-museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2965; i++; id[i] = 2979; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "collection"; fonet[i] = "/kəˈlekʃən/"; cesky[i] = "sbírky"; zvuk[i] = "collection";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2966; i++; id[i] = 2980; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "culture"; fonet[i] = "/ˈkʌltʃə/"; cesky[i] = "kulturní"; zvuk[i] = "culture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2967; i++; id[i] = 2981; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "curator"; fonet[i] = "/kjʊˈreɪtə/"; cesky[i] = "kurátor"; zvuk[i] = "curator";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2968; i++; id[i] = 2982; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "donation"; fonet[i] = "/dəʊˈneɪʃən/"; cesky[i] = "příspěvek"; zvuk[i] = "donation";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2969; i++; id[i] = 2983; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "entrance"; fonet[i] = "/ˈɛntrəns/"; cesky[i] = "vstupné"; zvuk[i] = "entrance";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2970; i++; id[i] = 2984; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "exhibition"; fonet[i] = "/ˌeksɪˈbɪʃən/"; cesky[i] = "výstava"; zvuk[i] = "exhibition";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2971; i++; id[i] = 2985; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "fossils"; fonet[i] = "/ˈfɒsəls/"; cesky[i] = "fosílie"; zvuk[i] = "fossils";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2972; i++; id[i] = 2986; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "gallery"; fonet[i] = "/ˈɡæləri/"; cesky[i] = "galerie"; zvuk[i] = "gallery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2973; i++; id[i] = 2987; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "gift shop"; fonet[i] = "/ˈɡɪft ˌʃɒp/"; cesky[i] = "dárkový obchod"; zvuk[i] = "gift-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2974; i++; id[i] = 2988; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "guide"; fonet[i] = "/ˈgaɪd/"; cesky[i] = "průvodce"; zvuk[i] = "guide";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2975; i++; id[i] = 2989; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "museum"; fonet[i] = "/mjuːˈziːəm/"; cesky[i] = "muzeum"; zvuk[i] = "museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2976; i++; id[i] = 2990; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "natural history museum"; fonet[i] = "/ˈnæʧrəl ˈhɪstəri mjuːˈzɪəm/"; cesky[i] = "přírodovědecké muzeum"; zvuk[i] = "natural-history-museum";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2977; i++; id[i] = 2991; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "on display"; fonet[i] = "/on dɪˈspleɪ/"; cesky[i] = "vystavené"; zvuk[i] = "on-display";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2978; i++; id[i] = 2992; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "paintings"; fonet[i] = "/ˈpeɪntɪŋ/"; cesky[i] = "obrazy"; zvuk[i] = "paintings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2979; i++; id[i] = 2993; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "pay"; fonet[i] = "/peɪ/"; cesky[i] = "platit"; zvuk[i] = "pay";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2980; i++; id[i] = 2994; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "sculpture"; fonet[i] = "/ˈskʌlptʃə/"; cesky[i] = "socha"; zvuk[i] = "sculpture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2981; i++; id[i] = 2995; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "souvenir"; fonet[i] = "/ˌsuːvənˈɪə/"; cesky[i] = "suvenýr"; zvuk[i] = "souvenir";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2982; i++; id[i] = 2996; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "take photographs"; fonet[i] = "/teɪk ˈfəʊtəgrɑːfs/"; cesky[i] = "fotit"; zvuk[i] = "take-photographs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2983; i++; id[i] = 2997; xx = 1; idKurz[i] = 24; idLekce[i] = 91; ang[i] = "tours"; fonet[i] = "/tʊəz/"; cesky[i] = "prohlídka"; zvuk[i] = "tours";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2984; i++; id[i] = 2998; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "bluebells"; fonet[i] = "/ˈbluːbelz/"; cesky[i] = "zvonky"; zvuk[i] = "bluebells";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2985; i++; id[i] = 2999; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "bouquet"; fonet[i] = "/buˈkeɪ/"; cesky[i] = "kytici"; zvuk[i] = "bouquet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2986; i++; id[i] = 3000; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "cactus"; fonet[i] = "/ˈkæktəs/"; cesky[i] = "kaktus"; zvuk[i] = "cactus";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2987; i++; id[i] = 3001; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "colourful"; fonet[i] = "/ˈkʌləfəl/"; cesky[i] = "barevné"; zvuk[i] = "colourful";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2988; i++; id[i] = 3002; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "coniferous"; fonet[i] = "/ˈkɒnɪfə/"; cesky[i] = "jehličnany"; zvuk[i] = "coniferous";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2989; i++; id[i] = 3003; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "daffodils"; fonet[i] = "/ˈdæfədɪl/"; cesky[i] = "narcisy"; zvuk[i] = "daffodils";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2990; i++; id[i] = 3004; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "daisy"; fonet[i] = "/ˈdeɪzi/"; cesky[i] = "sedmikráska"; zvuk[i] = "daisy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2991; i++; id[i] = 3005; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "deciduous"; fonet[i] = "/dɪˈsɪdʒuəs/"; cesky[i] = "listnaté stromy"; zvuk[i] = "deciduous";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2992; i++; id[i] = 3006; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "field"; fonet[i] = "/fiːld/"; cesky[i] = "louka"; zvuk[i] = "field";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2993; i++; id[i] = 3007; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "fir tree"; fonet[i] = "/ˈfɜː triː/"; cesky[i] = "jedle"; zvuk[i] = "fir-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2994; i++; id[i] = 3008; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "flower shop"; fonet[i] = "/flaʊə ʃɒp/"; cesky[i] = "květinářství"; zvuk[i] = "flower-shop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2995; i++; id[i] = 3009; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "flowers"; fonet[i] = "/flaʊəs/"; cesky[i] = "květiny"; zvuk[i] = "flowers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2996; i++; id[i] = 3010; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "forest"; fonet[i] = "/ˈfɒrɪst/"; cesky[i] = "les"; zvuk[i] = "forest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2997; i++; id[i] = 3011; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "herbs"; fonet[i] = "/hɜːbz/"; cesky[i] = "bylinky"; zvuk[i] = "herbs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2998; i++; id[i] = 3012; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "leaves"; fonet[i] = "/liːvz/"; cesky[i] = "listy"; zvuk[i] = "leaves";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 2999; i++; id[i] = 3013; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "maple tree"; fonet[i] = "/ˈmeɪpəl triː/"; cesky[i] = "javor"; zvuk[i] = "maple-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3000; i++; id[i] = 3014; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "moss"; fonet[i] = "/mɒs/"; cesky[i] = "mech"; zvuk[i] = "moss";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3001; i++; id[i] = 3015; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "oak tree"; fonet[i] = "/əʊk triː/"; cesky[i] = "dub"; zvuk[i] = "oak-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3002; i++; id[i] = 3016; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "pine tree"; fonet[i] = "/paɪn triː/"; cesky[i] = "borovice"; zvuk[i] = "pine-tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3003; i++; id[i] = 3017; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "plants"; fonet[i] = "/plɑːnt/"; cesky[i] = "rostliny"; zvuk[i] = "plants";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3004; i++; id[i] = 3018; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "tree"; fonet[i] = "/triː/"; cesky[i] = "strom"; zvuk[i] = "tree";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3005; i++; id[i] = 3019; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "tulips"; fonet[i] = "/ˈtʃuːlɪp/"; cesky[i] = "tulipány"; zvuk[i] = "tulips";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3006; i++; id[i] = 3020; xx = 1; idKurz[i] = 24; idLekce[i] = 92; ang[i] = "woods"; fonet[i] = "/wʊdz/"; cesky[i] = "lesík"; zvuk[i] = "woods";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3007; i++; id[i] = 3021; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "bulbs"; fonet[i] = "/bʌlb/"; cesky[i] = "sazeničky, cibulka"; zvuk[i] = "bulbs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3008; i++; id[i] = 3022; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "cut"; fonet[i] = "/kʌt/"; cesky[i] = "sekat"; zvuk[i] = "cut";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3009; i++; id[i] = 3023; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "dig"; fonet[i] = "/dɪg/"; cesky[i] = "kopat"; zvuk[i] = "dig";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3010; i++; id[i] = 3024; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "do gardening"; fonet[i] = "/duː ˈgɑːdnɪŋ/"; cesky[i] = "zahradničit"; zvuk[i] = "do-gardening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3011; i++; id[i] = 3025; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "flowers"; fonet[i] = "/ˈflaʊəz/"; cesky[i] = "květiny"; zvuk[i] = "flowers";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3012; i++; id[i] = 3026; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "garden"; fonet[i] = "/ˈgɑːdn/"; cesky[i] = "zahrada"; zvuk[i] = "garden";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3013; i++; id[i] = 3027; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "gardening"; fonet[i] = "/ˈgɑːdnɪŋ/"; cesky[i] = "práce na zahradě, zahradničení"; zvuk[i] = "gardening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3014; i++; id[i] = 3028; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "grass"; fonet[i] = "/grɑːs/"; cesky[i] = "tráva"; zvuk[i] = "grass";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3015; i++; id[i] = 3029; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "hedge"; fonet[i] = "/hɛʤ/"; cesky[i] = "živý plot"; zvuk[i] = "hedge";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3016; i++; id[i] = 3030; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "hedge trimmer"; fonet[i] = "/hɛʤ ˈtrɪmə/"; cesky[i] = "nůžky na plot"; zvuk[i] = "hedge-trimmer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3017; i++; id[i] = 3031; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "hose"; fonet[i] = "/həʊz/"; cesky[i] = "hadice"; zvuk[i] = "hose";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3018; i++; id[i] = 3032; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "chainsaw"; fonet[i] = "/ˈʧeɪnsɔː/"; cesky[i] = "motorová pila"; zvuk[i] = "chainsaw";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3019; i++; id[i] = 3033; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "lawn"; fonet[i] = "/lɔːn/"; cesky[i] = "trávník"; zvuk[i] = "lawn";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3020; i++; id[i] = 3034; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "lawnmower"; fonet[i] = "/ˈlɔːnˌməʊə/"; cesky[i] = "sekačka na trávu"; zvuk[i] = "lawnmower";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3021; i++; id[i] = 3035; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "mow"; fonet[i] = "/məʊ/"; cesky[i] = "sekat, kosit, žnout"; zvuk[i] = "mow";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3022; i++; id[i] = 3036; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "plant"; fonet[i] = "/plɑːnt/"; cesky[i] = "rostlina"; zvuk[i] = "plant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3023; i++; id[i] = 3037; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "rake"; fonet[i] = "/reɪk/"; cesky[i] = "hrabat, hrábě"; zvuk[i] = "rake2";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3024; i++; id[i] = 3038; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "saw"; fonet[i] = "/sɔː/"; cesky[i] = "pila, řezat"; zvuk[i] = "saw";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3025; i++; id[i] = 3039; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "soil"; fonet[i] = "/sɔɪl/"; cesky[i] = "hlína"; zvuk[i] = "soil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3026; i++; id[i] = 3040; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "spade"; fonet[i] = "/speɪd/"; cesky[i] = "rýč"; zvuk[i] = "spade";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3027; i++; id[i] = 3041; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "trowel"; fonet[i] = "/ˈtraʊəl/"; cesky[i] = "lopatka"; zvuk[i] = "trowel";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3028; i++; id[i] = 3042; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "water"; fonet[i] = "/ˈwɔːtə/"; cesky[i] = "zalévat"; zvuk[i] = "water";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3029; i++; id[i] = 3043; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "watering can"; fonet[i] = "/ˈwɔːtərɪŋ kæn/"; cesky[i] = "konev"; zvuk[i] = "watering-can";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3030; i++; id[i] = 3044; xx = 1; idKurz[i] = 24; idLekce[i] = 93; ang[i] = "wood"; fonet[i] = "/wʊd/"; cesky[i] = "dřevo"; zvuk[i] = "wood";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3031; i++; id[i] = 3045; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "arena"; fonet[i] = "/əˈriːnə/"; cesky[i] = "aréna"; zvuk[i] = "arena";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3032; i++; id[i] = 3046; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "ball"; fonet[i] = "/bɔːl/"; cesky[i] = "míč"; zvuk[i] = "ball";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3033; i++; id[i] = 3047; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "dribble"; fonet[i] = "/ˈdrɪbl/"; cesky[i] = "driblovat"; zvuk[i] = "dribble";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3034; i++; id[i] = 3048; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "basket"; fonet[i] = "/ˈbɑːskɪt/"; cesky[i] = "košík"; zvuk[i] = "basket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3035; i++; id[i] = 3049; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "basketball"; fonet[i] = "/ˈbɑːskɪtˌbɔːl/"; cesky[i] = "basketball"; zvuk[i] = "basketball";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3036; i++; id[i] = 3050; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "bounce"; fonet[i] = "/baʊns/"; cesky[i] = "skákat, odskočit"; zvuk[i] = "bounce";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3037; i++; id[i] = 3051; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "court"; fonet[i] = "/kɔːt/"; cesky[i] = "hřiště"; zvuk[i] = "court";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3038; i++; id[i] = 3052; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "cricket"; fonet[i] = "/ˈkrɪkɪt/"; cesky[i] = "kriket"; zvuk[i] = "cricket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3039; i++; id[i] = 3053; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "football"; fonet[i] = "/ˈfʊtbɔːl/"; cesky[i] = "fotbal"; zvuk[i] = "football";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3040; i++; id[i] = 3054; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "goal"; fonet[i] = "/gəʊl/"; cesky[i] = "fotbalová branka"; zvuk[i] = "goal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3041; i++; id[i] = 3055; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "goalkeeper"; fonet[i] = "/ˈgəʊlˌkiːpə/"; cesky[i] = "brankář"; zvuk[i] = "goalkeeper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3042; i++; id[i] = 3056; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "hit"; fonet[i] = "/hɪt/"; cesky[i] = "udeřit, trefit"; zvuk[i] = "hit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3043; i++; id[i] = 3057; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "ice rink"; fonet[i] = "/aɪs rɪŋk/"; cesky[i] = "kluziště"; zvuk[i] = "ice-rink";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3044; i++; id[i] = 3058; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "ice-hockey"; fonet[i] = "/ˈaɪsˌhɒki/"; cesky[i] = "lední hokej"; zvuk[i] = "ice-hockey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3045; i++; id[i] = 3059; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "ice-hockey stick"; fonet[i] = "/ˈaɪsˌhɒki stɪk/"; cesky[i] = "hokejka"; zvuk[i] = "ice-hockey-stick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3046; i++; id[i] = 3060; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "kick"; fonet[i] = "/kɪk/"; cesky[i] = "kop"; zvuk[i] = "kick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3047; i++; id[i] = 3061; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "match"; fonet[i] = "/mæʧ/"; cesky[i] = "zápas"; zvuk[i] = "match";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3048; i++; id[i] = 3062; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "pitch"; fonet[i] = "/pɪʧ/"; cesky[i] = "stoupání"; zvuk[i] = "pitch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3049; i++; id[i] = 3063; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "player"; fonet[i] = "/ˈpleɪə/"; cesky[i] = "hráč"; zvuk[i] = "player";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3050; i++; id[i] = 3064; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "puck"; fonet[i] = "/pʌk/"; cesky[i] = "puk"; zvuk[i] = "puck";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3051; i++; id[i] = 3065; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "rugby"; fonet[i] = "/ˈrʌgbi/"; cesky[i] = "ragby"; zvuk[i] = "rugby";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3052; i++; id[i] = 3066; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "season ticket"; fonet[i] = "/ˈsiːzn ˈtɪkɪt/"; cesky[i] = "permanentka"; zvuk[i] = "season-ticket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3053; i++; id[i] = 3067; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "skate"; fonet[i] = "/skeɪt/"; cesky[i] = "bruslit"; zvuk[i] = "skate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3054; i++; id[i] = 3068; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "stadium"; fonet[i] = "/ˈsteɪdjəm/"; cesky[i] = "stadión"; zvuk[i] = "stadium";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3055; i++; id[i] = 3069; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "team sports"; fonet[i] = "/tiːm spɔːts/"; cesky[i] = "kolektivní sporty"; zvuk[i] = "team-sports";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3056; i++; id[i] = 3070; xx = 1; idKurz[i] = 24; idLekce[i] = 94; ang[i] = "ticket"; fonet[i] = "/ˈtɪkɪt/"; cesky[i] = "lístek, vstupenka"; zvuk[i] = "ticket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3057; i++; id[i] = 3071; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "biathlon"; fonet[i] = "/baɪˈæθlən/"; cesky[i] = "biatlon"; zvuk[i] = "biathlon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3058; i++; id[i] = 3072; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "carabiner"; fonet[i] = "/ˈkærəbɪnə/"; cesky[i] = "karabina"; zvuk[i] = "carabiner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3059; i++; id[i] = 3073; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "club"; fonet[i] = "/klʌb/"; cesky[i] = "hůl"; zvuk[i] = "club";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3060; i++; id[i] = 3074; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "course"; fonet[i] = "/kɔːs/"; cesky[i] = "hřiště"; zvuk[i] = "course";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3061; i++; id[i] = 3075; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "court"; fonet[i] = "/kɔːt/"; cesky[i] = "kurt"; zvuk[i] = "court";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3062; i++; id[i] = 3076; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "cross-country skiing"; fonet[i] = "/ˈkrɒsˈkʌntri ˈskiːɪŋ /"; cesky[i] = "běh na lyžích"; zvuk[i] = "cross-country-skiing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3063; i++; id[i] = 3077; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "equipment"; fonet[i] = "/ɪˈkwɪpmənt/"; cesky[i] = "vybavení"; zvuk[i] = "equipment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3064; i++; id[i] = 3078; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "golf"; fonet[i] = "/gɒlf/"; cesky[i] = "golf"; zvuk[i] = "golf";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3065; i++; id[i] = 3079; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "helmet"; fonet[i] = "/ˈhelmɪt/"; cesky[i] = "helma"; zvuk[i] = "helmet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3066; i++; id[i] = 3080; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "hit"; fonet[i] = "/hɪt/"; cesky[i] = "udeřit"; zvuk[i] = "hit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3067; i++; id[i] = 3081; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "ball"; fonet[i] = "/bɔːl/"; cesky[i] = "míč"; zvuk[i] = "ball";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3068; i++; id[i] = 3082; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "hole"; fonet[i] = "/həʊl/"; cesky[i] = "jamka"; zvuk[i] = "hole";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3069; i++; id[i] = 3083; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "chairlift"; fonet[i] = "/ˈtʃeəlɪft/"; cesky[i] = "sedačková lanovka"; zvuk[i] = "chairlift";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3070; i++; id[i] = 3084; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "chalk"; fonet[i] = "/ʧɔːk/"; cesky[i] = "křída"; zvuk[i] = "chalk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3071; i++; id[i] = 3085; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "individual sports"; fonet[i] = "/ˌɪndɪˈvɪdjʊəl spɔːts/"; cesky[i] = "individuální sporty"; zvuk[i] = "individual-sports";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3072; i++; id[i] = 3086; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "lend"; fonet[i] = "/lend/"; cesky[i] = "půjčit"; zvuk[i] = "lend";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3073; i++; id[i] = 3087; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "net"; fonet[i] = "/net/"; cesky[i] = "síť"; zvuk[i] = "net";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3074; i++; id[i] = 3088; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "racket"; fonet[i] = "/ˈrækɪt/"; cesky[i] = "raketa"; zvuk[i] = "racket";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3075; i++; id[i] = 3089; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "rock climbing"; fonet[i] = "/rɒk ˈklaɪmɪŋ/"; cesky[i] = "horolezectví"; zvuk[i] = "rock-climbing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3076; i++; id[i] = 3090; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "rock-climbing wall"; fonet[i] = "/rɒk-ˈklaɪmɪŋ wɔːl/"; cesky[i] = "horolezecká stěna"; zvuk[i] = "rock-climbing-wall";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3077; i++; id[i] = 3091; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "rope"; fonet[i] = "/rəʊp/"; cesky[i] = "lano"; zvuk[i] = "rope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3078; i++; id[i] = 3092; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "shooting"; fonet[i] = "/ˈʃuːtɪŋ/"; cesky[i] = "střílení"; zvuk[i] = "shooting";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3079; i++; id[i] = 3093; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "shot"; fonet[i] = "/ʃɒt/"; cesky[i] = "úder"; zvuk[i] = "shot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3080; i++; id[i] = 3094; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "ski"; fonet[i] = "/skiː/"; cesky[i] = "lyže"; zvuk[i] = "ski";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3081; i++; id[i] = 3095; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "ski boots"; fonet[i] = "/skiː buːts/"; cesky[i] = "lyžařské boty"; zvuk[i] = "ski-boots";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3082; i++; id[i] = 3096; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "ski poles"; fonet[i] = "/skiː pəʊlz/"; cesky[i] = "lyžařské hůlky"; zvuk[i] = "ski-poles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3083; i++; id[i] = 3097; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "skiing"; fonet[i] = "/ˈskiːɪŋ/"; cesky[i] = "lyžování"; zvuk[i] = "skiing";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3084; i++; id[i] = 3098; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "slope"; fonet[i] = "/sləʊp/"; cesky[i] = "sjezdovka"; zvuk[i] = "slope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3085; i++; id[i] = 3099; xx = 1; idKurz[i] = 24; idLekce[i] = 95; ang[i] = "tennis"; fonet[i] = "/ˈtenɪs/"; cesky[i] = "tenis"; zvuk[i] = "tennis";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3086; i++; id[i] = 3100; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "aerobics"; fonet[i] = "/eəˈrəʊbɪks/"; cesky[i] = "aerobik"; zvuk[i] = "aerobics";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3087; i++; id[i] = 3101; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "bench"; fonet[i] = "/benʧ/"; cesky[i] = "lavice"; zvuk[i] = "bench";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3088; i++; id[i] = 3102; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "exercise"; fonet[i] = "/ˈeksəsaɪzɪz/"; cesky[i] = "cvičení, cvičit"; zvuk[i] = "exercise";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3089; i++; id[i] = 3103; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "build"; fonet[i] = "/bɪld/"; cesky[i] = "stavět, vytvořit"; zvuk[i] = "build";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3090; i++; id[i] = 3104; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "muscles"; fonet[i] = "/ˈmʌslz/"; cesky[i] = "svaly"; zvuk[i] = "muscles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3091; i++; id[i] = 3105; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "do stretches"; fonet[i] = "/duː ˈstreʧɪz/"; cesky[i] = "protáhnout se"; zvuk[i] = "do-stretches";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3092; i++; id[i] = 3106; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "fitness"; fonet[i] = "/ˈfɪtnəs/"; cesky[i] = "kondice"; zvuk[i] = "fitness";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3093; i++; id[i] = 3107; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "fitness centre"; fonet[i] = "/ˈfɪtnɪs ˈsɛntə/"; cesky[i] = "fitness centrum"; zvuk[i] = "fitness-centre";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3094; i++; id[i] = 3108; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "gym"; fonet[i] = "/ʤɪm/"; cesky[i] = "tělocvična"; zvuk[i] = "gym";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3095; i++; id[i] = 3109; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "jump"; fonet[i] = "/ʤʌmp/"; cesky[i] = "skok"; zvuk[i] = "jump";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3096; i++; id[i] = 3110; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "lift"; fonet[i] = "/lɪft/"; cesky[i] = "zvedat"; zvuk[i] = "lift";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3097; i++; id[i] = 3111; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "membership"; fonet[i] = "/ˈmembəʃɪp/"; cesky[i] = "členství"; zvuk[i] = "membership";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3098; i++; id[i] = 3112; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "press-ups"; fonet[i] = "/pres-ʌps/"; cesky[i] = "kliky"; zvuk[i] = "press-ups";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3099; i++; id[i] = 3113; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "row"; fonet[i] = "/rəʊ/"; cesky[i] = "veslovat"; zvuk[i] = "row";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3100; i++; id[i] = 3114; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "rowing machine"; fonet[i] = "/ˈrəʊɪŋ məˈʃiːn/"; cesky[i] = "veslovací trenažér"; zvuk[i] = "rowing-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3101; i++; id[i] = 3115; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "run"; fonet[i] = "/rʌn/"; cesky[i] = "běh"; zvuk[i] = "run";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3102; i++; id[i] = 3116; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "sit-ups"; fonet[i] = "/sɪt-ʌps/"; cesky[i] = "sedy-lehy"; zvuk[i] = "sit-ups";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3103; i++; id[i] = 3117; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "squats"; fonet[i] = "/skwɒts/"; cesky[i] = "dřepy"; zvuk[i] = "squats";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3104; i++; id[i] = 3118; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "trampoline"; fonet[i] = "/ˈtræmpəliːn/"; cesky[i] = "trampolína"; zvuk[i] = "trampoline";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3105; i++; id[i] = 3119; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "treadmill"; fonet[i] = "/ˈtredmɪl/"; cesky[i] = "běžecký pás"; zvuk[i] = "treadmill";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3106; i++; id[i] = 3120; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "warm-up"; fonet[i] = "/wɔːm-ʌp/"; cesky[i] = "zahřát se"; zvuk[i] = "warm-up";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3107; i++; id[i] = 3121; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "weights"; fonet[i] = "/weɪts/"; cesky[i] = "závaží"; zvuk[i] = "weights";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3108; i++; id[i] = 3122; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "workout"; fonet[i] = "/ˈwɜːkaʊt/"; cesky[i] = "cvičení"; zvuk[i] = "workout";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3109; i++; id[i] = 3123; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "yoga"; fonet[i] = "/ˈjəʊgə/"; cesky[i] = "jóga"; zvuk[i] = "yoga";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3110; i++; id[i] = 3124; xx = 1; idKurz[i] = 24; idLekce[i] = 96; ang[i] = "yoga mat"; fonet[i] = "/ˈjəʊgə mæt/"; cesky[i] = "podložka na jógu"; zvuk[i] = "yoga-mat";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3111; i++; id[i] = 3125; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "bin"; fonet[i] = "/bɪn/"; cesky[i] = "odpadkový koš"; zvuk[i] = "bin";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3112; i++; id[i] = 3126; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "briefcase"; fonet[i] = "/ˈbri:fkeɪs/"; cesky[i] = "aktovka"; zvuk[i] = "briefcase";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3113; i++; id[i] = 3127; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "calendar"; fonet[i] = "/ˈkæləndə/"; cesky[i] = "kalendář"; zvuk[i] = "calendar";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3114; i++; id[i] = 3128; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "clipboard"; fonet[i] = "/ˈklɪpbɔːd/"; cesky[i] = "nástěnka"; zvuk[i] = "clipboard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3115; i++; id[i] = 3129; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "coffee machine"; fonet[i] = "/ˈkɒfi məˌʃiːn/"; cesky[i] = "kávovar"; zvuk[i] = "coffee-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3116; i++; id[i] = 3130; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "computer"; fonet[i] = "/kəmˈpjuːtə/"; cesky[i] = "počitač"; zvuk[i] = "computer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3117; i++; id[i] = 3131; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "desk"; fonet[i] = "/desk/"; cesky[i] = "psací stůl"; zvuk[i] = "desk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3118; i++; id[i] = 3132; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "desk lamp"; fonet[i] = "/desk læmp/"; cesky[i] = "stolní lampa"; zvuk[i] = "desk-lamp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3119; i++; id[i] = 3133; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "envelope"; fonet[i] = "/ˈenvələʊp/"; cesky[i] = "obálka"; zvuk[i] = "envelope";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3120; i++; id[i] = 3134; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "equipment"; fonet[i] = "/ɪˈkwɪpmənt/"; cesky[i] = "vybavení"; zvuk[i] = "equipment";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3121; i++; id[i] = 3135; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "fan"; fonet[i] = "/fæn/"; cesky[i] = "větrák"; zvuk[i] = "fan";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3122; i++; id[i] = 3136; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "fax machine"; fonet[i] = "/fæks məˈʃiːn/"; cesky[i] = "fax"; zvuk[i] = "fax-machine";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3123; i++; id[i] = 3137; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "filling cabinet"; fonet[i] = "/ˈfaɪlɪŋ ˌkæbɪnət/"; cesky[i] = "kartotéka"; zvuk[i] = "filling-cabinet";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3124; i++; id[i] = 3138; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "fire alarm"; fonet[i] = "/ˈfaɪər əˌlɑːm/"; cesky[i] = "požární alarm"; zvuk[i] = "fire-alarm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3125; i++; id[i] = 3139; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "fire extinguisher"; fonet[i] = "/ˈfaɪər ɪkˌstɪŋɡwɪʃə/"; cesky[i] = "hasící přístroj"; zvuk[i] = "fire-extinguisher";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3126; i++; id[i] = 3140; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "first aid kit"; fonet[i] = "/ˌfɜːst ˈeɪd kɪt/"; cesky[i] = "lékárnička první pomoci"; zvuk[i] = "first-aid-kit";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3127; i++; id[i] = 3141; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "folder"; fonet[i] = "/ˈfəʊldə/"; cesky[i] = "složka"; zvuk[i] = "folder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3128; i++; id[i] = 3142; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "furniture"; fonet[i] = "/ˈfɜːnɪtʃə/"; cesky[i] = "nábytek"; zvuk[i] = "furniture";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3129; i++; id[i] = 3143; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "hole punch"; fonet[i] = "/ˈhəʊl ˌpʌntʃ/"; cesky[i] = "děrovačka"; zvuk[i] = "hole-punch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3130; i++; id[i] = 3144; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "chair"; fonet[i] = "/tʃeə/"; cesky[i] = "židle"; zvuk[i] = "chair";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3131; i++; id[i] = 3145; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "keyboard"; fonet[i] = "/ˈkiːbɔːd/"; cesky[i] = "klávesnice"; zvuk[i] = "keyboard";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3132; i++; id[i] = 3146; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "laptop"; fonet[i] = "/ˈlæptɒp/"; cesky[i] = "notebook"; zvuk[i] = "laptop";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3133; i++; id[i] = 3147; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "light switch"; fonet[i] = "/laɪt swɪtʃ/"; cesky[i] = "vypínač"; zvuk[i] = "light-switch";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3134; i++; id[i] = 3148; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "memory"; fonet[i] = "/ˈmeməri/"; cesky[i] = "paměť"; zvuk[i] = "memory";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3135; i++; id[i] = 3149; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "monitor"; fonet[i] = "/ˈmɒnɪtə/"; cesky[i] = "monitor"; zvuk[i] = "monitor";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3136; i++; id[i] = 3150; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "mouse"; fonet[i] = "/maʊs/"; cesky[i] = "myš"; zvuk[i] = "mouse";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3137; i++; id[i] = 3151; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "notepad"; fonet[i] = "/ˈnəʊtpæd/"; cesky[i] = "poznámkový blok"; zvuk[i] = "notepad";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3138; i++; id[i] = 3152; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "office"; fonet[i] = "/ˈɒfɪs/"; cesky[i] = "kancelář"; zvuk[i] = "office";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3139; i++; id[i] = 3153; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "other"; fonet[i] = "/ˈʌðə/"; cesky[i] = "další"; zvuk[i] = "other";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3140; i++; id[i] = 3154; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "paper"; fonet[i] = "/ˈpeɪpə/"; cesky[i] = "papír"; zvuk[i] = "paper";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3141; i++; id[i] = 3155; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "paper clip"; fonet[i] = "/ˈpeɪpə ˌklɪp/"; cesky[i] = "kancelářská svorka"; zvuk[i] = "paper-clip";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3142; i++; id[i] = 3156; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "pen"; fonet[i] = "/pen/"; cesky[i] = "tužka"; zvuk[i] = "pen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3143; i++; id[i] = 3157; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "pencil"; fonet[i] = "/ˈpensəl/"; cesky[i] = "propiska"; zvuk[i] = "pencil";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3144; i++; id[i] = 3158; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "pencil sharpener"; fonet[i] = "/ˈpensəl ˌʃɑːpənər/"; cesky[i] = "ořezávátko"; zvuk[i] = "pencil-sharpener";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3145; i++; id[i] = 3159; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "photocopier"; fonet[i] = "/ˈfəʊtəʊˌkɒpiə/"; cesky[i] = "kopírka"; zvuk[i] = "photocopier";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3146; i++; id[i] = 3160; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "post-it notes"; fonet[i] = "/ˈpəʊst ɪt ˌnəʊts/"; cesky[i] = "lepící poznámkový bloček"; zvuk[i] = "post-it-notes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3147; i++; id[i] = 3161; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "printer"; fonet[i] = "/ˈprɪntə/"; cesky[i] = "tiskárna"; zvuk[i] = "printer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3148; i++; id[i] = 3162; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "rubber stamp"; fonet[i] = "/ˌrʌbə ˈstæmp/"; cesky[i] = "razítko"; zvuk[i] = "rubber-stamp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3149; i++; id[i] = 3163; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "ruler"; fonet[i] = "/ˈruːlə/"; cesky[i] = "pravítko"; zvuk[i] = "ruler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3150; i++; id[i] = 3164; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "safe"; fonet[i] = "/seɪf/"; cesky[i] = "trezor"; zvuk[i] = "safe";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3151; i++; id[i] = 3165; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "safety"; fonet[i] = "/ˈseɪfti/"; cesky[i] = "bezpečnost"; zvuk[i] = "safety";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3152; i++; id[i] = 3166; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "scanner"; fonet[i] = "/ˈskænə/"; cesky[i] = "skener"; zvuk[i] = "scanner";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3153; i++; id[i] = 3167; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "scissors"; fonet[i] = "/ˈsɪz.əz/"; cesky[i] = "nůžky"; zvuk[i] = "scissors";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3154; i++; id[i] = 3168; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "sellotape"; fonet[i] = "/ˈseləteɪp/"; cesky[i] = "lepící páska"; zvuk[i] = "sellotape";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3155; i++; id[i] = 3169; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "shredder"; fonet[i] = "/ˈʃredə/"; cesky[i] = "skartovačka"; zvuk[i] = "shredder";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3156; i++; id[i] = 3170; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "smoke alarm"; fonet[i] = "/sməʊk əˈlɑːm/"; cesky[i] = "kouřový alarm"; zvuk[i] = "smoke-alarm";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3157; i++; id[i] = 3171; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "stapler"; fonet[i] = "/ˈsteɪplə/"; cesky[i] = "sešívačka"; zvuk[i] = "stapler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3158; i++; id[i] = 3172; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "stationery"; fonet[i] = "/ˈsteɪʃənəri/"; cesky[i] = "kancelářské potřeby"; zvuk[i] = "stationery";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3159; i++; id[i] = 3173; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "telephone"; fonet[i] = "/ˈtelɪfəʊn/"; cesky[i] = "telefon"; zvuk[i] = "telephone";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3160; i++; id[i] = 3174; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "USB stick"; fonet[i] = "/ˌjuː esˈbiː stɪk/"; cesky[i] = "USB disk"; zvuk[i] = "USB-stick";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3161; i++; id[i] = 3175; xx = 0; idKurz[i] = 24; idLekce[i] = 111; ang[i] = "water cooler"; fonet[i] = "/ˈwɔːtə ˌkuːlər/"; cesky[i] = "voda"; zvuk[i] = "water-cooler";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3162; i++; id[i] = 3176; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "collaborate"; fonet[i] = "/kəˈlæbəreɪt/"; cesky[i] = "spolupracovat"; zvuk[i] = "collaborate";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3163; i++; id[i] = 3177; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "conference call"; fonet[i] = "/ˈkɒnfərəns ˌkɔːl/"; cesky[i] = "konferenční hovor"; zvuk[i] = "conference-call";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3164; i++; id[i] = 3178; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "customer care"; fonet[i] = "/ˈkʌstəmə keə/"; cesky[i] = "péče o zákazníky"; zvuk[i] = "customer-care";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3165; i++; id[i] = 3179; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "director"; fonet[i] = "/daɪˈrektə/"; cesky[i] = "ředitel"; zvuk[i] = "director";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3166; i++; id[i] = 3180; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "employee"; fonet[i] = "/ɪmˈplɔɪiː/"; cesky[i] = "zaměstnanec"; zvuk[i] = "employee";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3167; i++; id[i] = 3181; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "executive assistant"; fonet[i] = "/ɪɡˈzekjətɪv əˈsɪstənt/"; cesky[i] = "výkonný asistent"; zvuk[i] = "executive-assistant";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3168; i++; id[i] = 3182; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "guest"; fonet[i] = "/ɡest/"; cesky[i] = "host"; zvuk[i] = "guest";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3169; i++; id[i] = 3183; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "human resources"; fonet[i] = "/ˌhjuːmən rɪˈzɔːsɪz/"; cesky[i] = "lidské zdroje"; zvuk[i] = "human-resources";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3170; i++; id[i] = 3184; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "chief business officer"; fonet[i] = "/ˌtʃiːf ˈbɪznɪs ˈɒfɪsər/"; cesky[i] = "Obchodní ředitel"; zvuk[i] = "chief-business-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3171; i++; id[i] = 3185; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "chief executive officer"; fonet[i] = "/ˌtʃiːf ɪɡˌzekjʊtɪv ˈɒfɪsər/"; cesky[i] = "Výkonný ředitel"; zvuk[i] = "chief-executive-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3172; i++; id[i] = 3186; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "chief financial officer"; fonet[i] = "/ˌtʃiːf faɪˈnænʃəl ˈɒfɪsər/"; cesky[i] = "Finanční ředitel"; zvuk[i] = "chief-financial-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3173; i++; id[i] = 3187; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "chief information officer"; fonet[i] = "/ˌtʃiːf ˌɪnfəˈmeɪʃən ˈɒfɪsər/"; cesky[i] = "Ředitel informačních systémů"; zvuk[i] = "chief-information-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3174; i++; id[i] = 3188; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "chief operations officer"; fonet[i] = "/ˌtʃiːf ˌɒpərˈeɪʃənz ˈɒfɪsər/"; cesky[i] = "Provozní ředitel"; zvuk[i] = "chief-operations-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3175; i++; id[i] = 3189; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "chief technology officer"; fonet[i] = "/ˌtʃiːf tekˈnɒləʒi ˈɒfɪsər/"; cesky[i] = "Technický ředitel"; zvuk[i] = "chief-technology-officer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3176; i++; id[i] = 3190; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "idea"; fonet[i] = "/aɪˈdɪə/"; cesky[i] = "nápad"; zvuk[i] = "idea";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3177; i++; id[i] = 3191; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "manager"; fonet[i] = "/ˈmænɪdʒər/"; cesky[i] = "manažer"; zvuk[i] = "manager";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3178; i++; id[i] = 3192; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "meeting"; fonet[i] = "/ˈmiːtɪŋ/"; cesky[i] = "jednání"; zvuk[i] = "meeting";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3179; i++; id[i] = 3193; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "minute taker"; fonet[i] = "/ˈmɪnɪt ˈteɪkə/"; cesky[i] = "zapisovatel"; zvuk[i] = "minute-taker";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3180; i++; id[i] = 3194; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "minutes"; fonet[i] = "/ˈmɪnəts/"; cesky[i] = "poznámky"; zvuk[i] = "minutes";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3181; i++; id[i] = 3195; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "public relations"; fonet[i] = "/ˌpʌblɪk rɪˈleɪʃənz/"; cesky[i] = "vztahy s veřejností"; zvuk[i] = "public-relations";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3182; i++; id[i] = 3196; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "sales"; fonet[i] = "/seɪlz/"; cesky[i] = "obchod"; zvuk[i] = "sales";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3183; i++; id[i] = 3197; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "team leader"; fonet[i] = "/tiːm ˈliːdə/"; cesky[i] = "týmový vedoucí"; zvuk[i] = "team-leader";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3184; i++; id[i] = 3198; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "type"; fonet[i] = "/taɪp/"; cesky[i] = "typ"; zvuk[i] = "type";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3185; i++; id[i] = 3199; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "vote"; fonet[i] = "/vəʊt/"; cesky[i] = "hlasovat"; zvuk[i] = "vote";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3186; i++; id[i] = 3200; xx = 0; idKurz[i] = 24; idLekce[i] = 112; ang[i] = "wrap up the meeting"; fonet[i] = "/ræp ʌp ðə ˈmiːtɪŋ/"; cesky[i] = "ukončit meeting"; zvuk[i] = "wrap-up-the-meeting";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3187; i++; id[i] = 3201; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "answer"; fonet[i] = "/ˈɑːnsə/"; cesky[i] = "odpověď"; zvuk[i] = "answer";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3188; i++; id[i] = 3202; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "ask"; fonet[i] = "/ɑːsk/"; cesky[i] = "zeptat se"; zvuk[i] = "ask";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3189; i++; id[i] = 3203; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "communication"; fonet[i] = "/kəˌmjuːnɪˈkeɪʃən/"; cesky[i] = "komunikace"; zvuk[i] = "communication";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3190; i++; id[i] = 3204; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "formal"; fonet[i] = "/ˈfɔːməl/"; cesky[i] = "formální"; zvuk[i] = "formal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3191; i++; id[i] = 3205; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "good afternoon"; fonet[i] = "/ˌɡʊd ˌɑːftəˈnuːn/"; cesky[i] = "dobré odpoledne"; zvuk[i] = "good-afternoon";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3192; i++; id[i] = 3206; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "good evening"; fonet[i] = "/ˌɡʊd ˈiːvnɪŋ/"; cesky[i] = "dobrý večer"; zvuk[i] = "good-evening";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3193; i++; id[i] = 3207; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "good morning"; fonet[i] = "/ˌɡʊd ˈmɔːnɪŋ/"; cesky[i] = "dobré ráno"; zvuk[i] = "good-morning";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3194; i++; id[i] = 3208; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "goodbye"; fonet[i] = "/ɡʊdˈbaɪ/"; cesky[i] = "nashledanou"; zvuk[i] = "goodbye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3195; i++; id[i] = 3209; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "greetings"; fonet[i] = "/ˈɡriːtɪŋz/"; cesky[i] = "pozdravení"; zvuk[i] = "greetings";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3196; i++; id[i] = 3210; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "hear"; fonet[i] = "/hɪə/"; cesky[i] = "slyšet"; zvuk[i] = "hear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3197; i++; id[i] = 3211; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "job"; fonet[i] = "/dʒɒb/"; cesky[i] = "práce"; zvuk[i] = "job";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3198; i++; id[i] = 3212; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "job vacancy"; fonet[i] = "/dʒɒb ˈveɪkənsi/"; cesky[i] = "volné pracovní místo"; zvuk[i] = "job-vacancy";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3199; i++; id[i] = 3213; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "listen"; fonet[i] = "/ˈlɪsən/"; cesky[i] = "poslouchat"; zvuk[i] = "listen";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3200; i++; id[i] = 3214; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "miss"; fonet[i] = "/mɪs/"; cesky[i] = "slečna (zkratka)"; zvuk[i] = "miss";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3201; i++; id[i] = 3215; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "mister"; fonet[i] = "/ˈmɪstə/"; cesky[i] = "muž"; zvuk[i] = "mister";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3202; i++; id[i] = 3216; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "Mrs"; fonet[i] = "/ˈmɪsɪz/"; cesky[i] = "vdaná žena (zkratka)"; zvuk[i] = "Mrs";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3203; i++; id[i] = 3217; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "Ms"; fonet[i] = "/mɪz/"; cesky[i] = "žena (nevíme stav - zkratka)"; zvuk[i] = "Ms";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3204; i++; id[i] = 3218; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "oral"; fonet[i] = "/ˈɔːrəl/"; cesky[i] = "ústní"; zvuk[i] = "oral";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3205; i++; id[i] = 3219; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "write"; fonet[i] = "/raɪt/"; cesky[i] = "psát"; zvuk[i] = "write";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3206; i++; id[i] = 3220; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "question"; fonet[i] = "/ˈkwestʃən/"; cesky[i] = "otázka"; zvuk[i] = "question";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3207; i++; id[i] = 3221; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "read"; fonet[i] = "/riːd/"; cesky[i] = "číst"; zvuk[i] = "read";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3208; i++; id[i] = 3222; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "saying goodbye"; fonet[i] = "/ˈseɪɪŋ ɡʊdˈbaɪ/"; cesky[i] = "rozloučení"; zvuk[i] = "saying-goodbye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3209; i++; id[i] = 3223; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "see"; fonet[i] = "/siː/"; cesky[i] = "vidět"; zvuk[i] = "see";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3210; i++; id[i] = 3224; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "titles"; fonet[i] = "/ˈtaɪtəlz/"; cesky[i] = "oslovení"; zvuk[i] = "titles";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3211; i++; id[i] = 3225; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "website"; fonet[i] = "/ˈwebsaɪt/"; cesky[i] = "internetová stránka"; zvuk[i] = "website";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3212; i++; id[i] = 3226; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "yours faithfully"; fonet[i] = "/jɔːz ˈfeɪθfəli/"; cesky[i] = "s úctou (neznámý adresát)"; zvuk[i] = "yours-faithfully";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3213; i++; id[i] = 3227; xx = 0; idKurz[i] = 24; idLekce[i] = 113; ang[i] = "yours sincerely"; fonet[i] = "/jɔːz sɪnˈsɪəli/"; cesky[i] = "s úctou (známý adresát)"; zvuk[i] = "yours-sincerely";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3214; i++; id[i] = 3228; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "a lot"; fonet[i] = "/ə lɒt/"; cesky[i] = "hodně"; zvuk[i] = "a-lot";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3215; i++; id[i] = 3229; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "asap"; fonet[i] = "/ˌeɪ es eɪˈpiː/"; cesky[i] = "co nejdříve (zkratka)"; zvuk[i] = "asap";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3216; i++; id[i] = 3230; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "brb"; fonet[i] = "/bi: a: bi:/"; cesky[i] = "budu hned zpět (zkratka)"; zvuk[i] = "brb";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3217; i++; id[i] = 3231; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "btw"; fonet[i] = "/biː tiː ˈdʌbljuː/"; cesky[i] = "mimochodem (zkratka)"; zvuk[i] = "btw";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3218; i++; id[i] = 3232; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "bye"; fonet[i] = "/baɪ/"; cesky[i] = "ahoj (rozloučení)"; zvuk[i] = "bye";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3219; i++; id[i] = 3233; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "dear"; fonet[i] = "/dɪə/"; cesky[i] = "milá/ý"; zvuk[i] = "dear";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3220; i++; id[i] = 3234; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "e.g."; fonet[i] = "/iːˈdʒiː/"; cesky[i] = "například (zkratka)"; zvuk[i] = "e.g.";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3221; i++; id[i] = 3235; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "etc."; fonet[i] = "/ɪt ˈsɛtrə/"; cesky[i] = "a tak dále (zkratka)"; zvuk[i] = "etc.";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3222; i++; id[i] = 3236; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "fyi"; fonet[i] = "/ef waɪ aɪ/"; cesky[i] = "pro vaši informaci (zkratka)"; zvuk[i] = "fyi";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3223; i++; id[i] = 3237; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "hello"; fonet[i] = "/heˈləʊ/"; cesky[i] = "ahoj (pozdravení)"; zvuk[i] = "hello";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3224; i++; id[i] = 3238; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "hey"; fonet[i] = "/heɪ/"; cesky[i] = "čus (pozdravení)"; zvuk[i] = "hey";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3225; i++; id[i] = 3239; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "hi"; fonet[i] = "/haɪ/"; cesky[i] = "čau (pozdravení)"; zvuk[i] = "hi";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3226; i++; id[i] = 3240; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "how are you"; fonet[i] = "/haʊ ɑː juː/"; cesky[i] = "jak se máš"; zvuk[i] = "how-are-you";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3227; i++; id[i] = 3241; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "how is it going"; fonet[i] = "/haʊ ɪz ɪt ˈduːɪŋ/"; cesky[i] = "jak to jde"; zvuk[i] = "how-is-it-going";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3228; i++; id[i] = 3242; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "i.e."; fonet[i] = "/ˌaɪ ˈiː/"; cesky[i] = "to je (zkratka)"; zvuk[i] = "i.e.";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3229; i++; id[i] = 3243; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "idk"; fonet[i] = "/aɪ diː keɪ/"; cesky[i] = "nevím"; zvuk[i] = "idk";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3230; i++; id[i] = 3244; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "informal"; fonet[i] = "/ɪnˈfɔːməl/"; cesky[i] = "neformální"; zvuk[i] = "informal";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3231; i++; id[i] = 3245; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "later"; fonet[i] = "/ˈleɪtə/"; cesky[i] = "později"; zvuk[i] = "later";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3232; i++; id[i] = 3246; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "rsvp"; fonet[i] = "/ˌɑː res viːˈpiː/"; cesky[i] = "odpovězte prosím (zkratka)"; zvuk[i] = "rsvp";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3233; i++; id[i] = 3247; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "see you later"; fonet[i] = "/siː juː ˈleɪtə/"; cesky[i] = "uvidíme se později"; zvuk[i] = "see-you-later";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3234; i++; id[i] = 3248; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "tbh"; fonet[i] = "/tiː biː eɪʧ/"; cesky[i] = "abych byl/a upřímný/á (zkratka)"; zvuk[i] = "tbh";//0000-00-00 00:00:00000000-00-00 00:00:001
        j = 3235; i++; id[i] = 3249; xx = 0; idKurz[i] = 24; idLekce[i] = 114; ang[i] = "thanks"; fonet[i] = "/θæŋks/"; cesky[i] = "děkuji (zkráceně)"; zvuk[i] = "thanks";//0000-00-00 00:00:00000000-00-00 00:00:001



        i = -1;
        i++; kurzID[i] = 17; lekceID[i] = 1; startID[i] = 0; endID[i] = 84;
        i++; kurzID[i] = 17; lekceID[i] = 2; startID[i] = 84; endID[i] = 113;
        i++; kurzID[i] = 17; lekceID[i] = 3; startID[i] = 113; endID[i] = 212;
        i++; kurzID[i] = 17; lekceID[i] = 4; startID[i] = 212; endID[i] = 250;
        i++; kurzID[i] = 17; lekceID[i] = 5; startID[i] = 250; endID[i] = 284;
        i++; kurzID[i] = 17; lekceID[i] = 6; startID[i] = 284; endID[i] = 314;
        i++; kurzID[i] = 17; lekceID[i] = 7; startID[i] = 314; endID[i] = 363;
        i++; kurzID[i] = 17; lekceID[i] = 8; startID[i] = 363; endID[i] = 385;
        i++; kurzID[i] = 17; lekceID[i] = 9; startID[i] = 385; endID[i] = 399;
        i++; kurzID[i] = 17; lekceID[i] = 10; startID[i] = 399; endID[i] = 526;
        i++; kurzID[i] = 17; lekceID[i] = 11; startID[i] = 526; endID[i] = 562;
        i++; kurzID[i] = 17; lekceID[i] = 12; startID[i] = 562; endID[i] = 614;
        i++; kurzID[i] = 17; lekceID[i] = 13; startID[i] = 614; endID[i] = 647;
        i++; kurzID[i] = 17; lekceID[i] = 14; startID[i] = 647; endID[i] = 692;
        i++; kurzID[i] = 17; lekceID[i] = 15; startID[i] = 692; endID[i] = 746;
        i++; kurzID[i] = 17; lekceID[i] = 16; startID[i] = 746; endID[i] = 779;
        i++; kurzID[i] = 17; lekceID[i] = 17; startID[i] = 779; endID[i] = 842;
        i++; kurzID[i] = 17; lekceID[i] = 18; startID[i] = 842; endID[i] = 874;
        i++; kurzID[i] = 17; lekceID[i] = 19; startID[i] = 874; endID[i] = 917;
        i++; kurzID[i] = 17; lekceID[i] = 20; startID[i] = 917; endID[i] = 961;
        i++; kurzID[i] = 17; lekceID[i] = 21; startID[i] = 961; endID[i] = 976;
        i++; kurzID[i] = 17; lekceID[i] = 22; startID[i] = 976; endID[i] = 991;
        i++; kurzID[i] = 17; lekceID[i] = 23; startID[i] = 991; endID[i] = 1010;
        i++; kurzID[i] = 17; lekceID[i] = 24; startID[i] = 1010; endID[i] = 1027;
        i++; kurzID[i] = 17; lekceID[i] = 25; startID[i] = 1027; endID[i] = 1050;
        i++; kurzID[i] = 17; lekceID[i] = 26; startID[i] = 1050; endID[i] = 1071;
        i++; kurzID[i] = 17; lekceID[i] = 27; startID[i] = 1071; endID[i] = 1090;
        i++; kurzID[i] = 17; lekceID[i] = 28; startID[i] = 1090; endID[i] = 1117;
        i++; kurzID[i] = 17; lekceID[i] = 29; startID[i] = 1117; endID[i] = 1148;
        i++; kurzID[i] = 17; lekceID[i] = 30; startID[i] = 1148; endID[i] = 1179;
        i++; kurzID[i] = 17; lekceID[i] = 31; startID[i] = 1179; endID[i] = 1205;
        i++; kurzID[i] = 17; lekceID[i] = 32; startID[i] = 1205; endID[i] = 1228;
        i++; kurzID[i] = 17; lekceID[i] = 33; startID[i] = 1228; endID[i] = 1252;
        i++; kurzID[i] = 17; lekceID[i] = 34; startID[i] = 1252; endID[i] = 1278;
        i++; kurzID[i] = 17; lekceID[i] = 35; startID[i] = 1278; endID[i] = 1307;
        i++; kurzID[i] = 17; lekceID[i] = 36; startID[i] = 1307; endID[i] = 1332;
        i++; kurzID[i] = 17; lekceID[i] = 51; startID[i] = 1332; endID[i] = 1383;
        i++; kurzID[i] = 17; lekceID[i] = 52; startID[i] = 1383; endID[i] = 1408;
        i++; kurzID[i] = 17; lekceID[i] = 53; startID[i] = 1408; endID[i] = 1435;
        i++; kurzID[i] = 17; lekceID[i] = 54; startID[i] = 1435; endID[i] = 1457;
        i++; kurzID[i] = 21; lekceID[i] = 37; startID[i] = 1457; endID[i] = 1541;
        i++; kurzID[i] = 21; lekceID[i] = 38; startID[i] = 1541; endID[i] = 1570;
        i++; kurzID[i] = 24; lekceID[i] = 39; startID[i] = 1570; endID[i] = 1603;
        i++; kurzID[i] = 24; lekceID[i] = 40; startID[i] = 1603; endID[i] = 1619;
        i++; kurzID[i] = 24; lekceID[i] = 41; startID[i] = 1619; endID[i] = 1639;
        i++; kurzID[i] = 24; lekceID[i] = 42; startID[i] = 1639; endID[i] = 1657;
        i++; kurzID[i] = 24; lekceID[i] = 43; startID[i] = 1657; endID[i] = 1672;
        i++; kurzID[i] = 24; lekceID[i] = 44; startID[i] = 1672; endID[i] = 1687;
        i++; kurzID[i] = 24; lekceID[i] = 45; startID[i] = 1687; endID[i] = 1702;
        i++; kurzID[i] = 24; lekceID[i] = 46; startID[i] = 1702; endID[i] = 1717;
        i++; kurzID[i] = 24; lekceID[i] = 47; startID[i] = 1717; endID[i] = 1732;
        i++; kurzID[i] = 24; lekceID[i] = 48; startID[i] = 1732; endID[i] = 1747;
        i++; kurzID[i] = 24; lekceID[i] = 49; startID[i] = 1747; endID[i] = 1762;
        i++; kurzID[i] = 24; lekceID[i] = 50; startID[i] = 1762; endID[i] = 1778;
        i++; kurzID[i] = 24; lekceID[i] = 61; startID[i] = 1778; endID[i] = 1862;
        i++; kurzID[i] = 24; lekceID[i] = 62; startID[i] = 1862; endID[i] = 1891;
        i++; kurzID[i] = 24; lekceID[i] = 63; startID[i] = 1891; endID[i] = 1990;
        i++; kurzID[i] = 24; lekceID[i] = 64; startID[i] = 1990; endID[i] = 2028;
        i++; kurzID[i] = 24; lekceID[i] = 65; startID[i] = 2028; endID[i] = 2062;
        i++; kurzID[i] = 24; lekceID[i] = 66; startID[i] = 2062; endID[i] = 2092;
        i++; kurzID[i] = 24; lekceID[i] = 67; startID[i] = 2092; endID[i] = 2141;
        i++; kurzID[i] = 24; lekceID[i] = 68; startID[i] = 2141; endID[i] = 2163;
        i++; kurzID[i] = 24; lekceID[i] = 69; startID[i] = 2163; endID[i] = 2177;
        i++; kurzID[i] = 24; lekceID[i] = 70; startID[i] = 2177; endID[i] = 2304;
        i++; kurzID[i] = 24; lekceID[i] = 71; startID[i] = 2304; endID[i] = 2340;
        i++; kurzID[i] = 24; lekceID[i] = 72; startID[i] = 2340; endID[i] = 2392;
        i++; kurzID[i] = 24; lekceID[i] = 73; startID[i] = 2392; endID[i] = 2425;
        i++; kurzID[i] = 24; lekceID[i] = 74; startID[i] = 2425; endID[i] = 2470;
        i++; kurzID[i] = 24; lekceID[i] = 75; startID[i] = 2470; endID[i] = 2524;
        i++; kurzID[i] = 24; lekceID[i] = 76; startID[i] = 2524; endID[i] = 2557;
        i++; kurzID[i] = 24; lekceID[i] = 77; startID[i] = 2557; endID[i] = 2620;
        i++; kurzID[i] = 24; lekceID[i] = 78; startID[i] = 2620; endID[i] = 2652;
        i++; kurzID[i] = 24; lekceID[i] = 79; startID[i] = 2652; endID[i] = 2695;
        i++; kurzID[i] = 24; lekceID[i] = 80; startID[i] = 2695; endID[i] = 2739;
        i++; kurzID[i] = 24; lekceID[i] = 81; startID[i] = 2739; endID[i] = 2754;
        i++; kurzID[i] = 24; lekceID[i] = 82; startID[i] = 2754; endID[i] = 2769;
        i++; kurzID[i] = 24; lekceID[i] = 83; startID[i] = 2769; endID[i] = 2788;
        i++; kurzID[i] = 24; lekceID[i] = 84; startID[i] = 2788; endID[i] = 2805;
        i++; kurzID[i] = 24; lekceID[i] = 85; startID[i] = 2805; endID[i] = 2828;
        i++; kurzID[i] = 24; lekceID[i] = 86; startID[i] = 2828; endID[i] = 2849;
        i++; kurzID[i] = 24; lekceID[i] = 87; startID[i] = 2849; endID[i] = 2868;
        i++; kurzID[i] = 24; lekceID[i] = 88; startID[i] = 2868; endID[i] = 2895;
        i++; kurzID[i] = 24; lekceID[i] = 89; startID[i] = 2895; endID[i] = 2926;
        i++; kurzID[i] = 24; lekceID[i] = 90; startID[i] = 2926; endID[i] = 2957;
        i++; kurzID[i] = 24; lekceID[i] = 91; startID[i] = 2957; endID[i] = 2983;
        i++; kurzID[i] = 24; lekceID[i] = 92; startID[i] = 2983; endID[i] = 3006;
        i++; kurzID[i] = 24; lekceID[i] = 93; startID[i] = 3006; endID[i] = 3030;
        i++; kurzID[i] = 24; lekceID[i] = 94; startID[i] = 3030; endID[i] = 3056;
        i++; kurzID[i] = 24; lekceID[i] = 95; startID[i] = 3056; endID[i] = 3085;
        i++; kurzID[i] = 24; lekceID[i] = 96; startID[i] = 3085; endID[i] = 3110;
        i++; kurzID[i] = 24; lekceID[i] = 111; startID[i] = 3110; endID[i] = 3161;
        i++; kurzID[i] = 24; lekceID[i] = 112; startID[i] = 3161; endID[i] = 3186;
        i++; kurzID[i] = 24; lekceID[i] = 113; startID[i] = 3186; endID[i] = 3213;
        i++; kurzID[i] = 24; lekceID[i] = 114; startID[i] = 3213; endID[i] = 3235;

        for (int ii = 0; ii < endID.Length; ii++)
        {
            endID[ii] = endID[ii] + 1;
        }


        finished = true;
        Debug.Log("***************************************    "+finished);
        int lastval = 0;
        string ss = "";
        for (int jj = 0; jj < zaznamu;  jj++)
        {
            if (idLekce[jj] != lastval)
            {
        //        Debug.Log(idKurz[jj] + " // " + idLekce[jj] + " // start od: " + jj);
        //        ss = ss + "ddddd" + idKurz[jj] + " // " + idLekce[jj] + " // start od: " + jj;
        //        lastval = idLekce[jj];
            }
        }
        Debug.Log(ss);
    }

    //--------------------------------------------------

    public int aktLekce = 0;
    public int currentLine = 0;
    public int citac = 0;
    public int citacOK = 0;
    public int citacKO = 0;
    public AudioSource aus;

    public void resetVals()
    {
        citac = 0;
        citacOK = 0;
        citacKO = 0;
    }

    public void setLekce(int _i = 0)
    {
        aktLekce = _i;
        resetVals();

        DictManager.In.txNadpis.text = DictManager.In.txBtns[_i].text;

        currDictData.In.copyData(startID[aktLekce], endID[aktLekce] - 1);

    }

    public void nextID()
    {
        setCurrentID();
    }




    public void setCurrentID()
    {
        DictManager.In.txEng.text = "";
        DictManager.In.txFonetic.text = "";


        currDictData.In.poradi++;
        currentLine = currDictData.In.poradi;


        if (currentLine == currDictData.In.pocet)
        {
            currentLine = 0;
            currDictData.In.poradi = 0;
        } 

        DictManager.In.progresStatus.text = (currentLine + 1).ToString() + "/" + (currDictData.In.pocet - 0).ToString();

        //Debug.Log(currentLine);
        DictManager.In.txCze.text = getCorrectCZ();
        DictManager.In.setInitBtn();

        //currDictData.In.copyData(int _od, int _do)
        DictManager.In.progressBar.value = ((1f / (float)currDictData.In.pocet) * currentLine);

        Save.In.setWordVisStatus(currDictData.In.id[currDictData.In.poradi]);
        currDictData.In.navstiveno[currDictData.In.poradi] = 1;

        if (currDictData.In.pocetNavstivenychSlov() == currDictData.In.id.Length && AppManager.In.appStatus == AppManager.STATUS.FULL)
        {
            Debug.Log("**************  obarvit");
            Save.In.setBtnStatusDic(aktLekce, 2);
        }


    }
    public string getCorrectENG()
    {
        return currDictData.In.ang[currentLine];
    }
    public string getCorrectCZ()
    {
        return currDictData.In.cesky[currentLine];
    }
    public string getCorrectFonet()
    {
        return currDictData.In.fonet[currentLine];
    }
    public void playCorrect()
    {
        AudioClip vv = Resources.Load(currDictData.In.zvuk[currentLine]) as AudioClip;
        aus.PlayOneShot(vv);
        //if (vv == null && dd.zvuk[citac] != "")
        //{
        //    Debug.Log(citac + " XXX // " + dd.zvuk[citac]);
        //} 
    }

    public void porovnat(int nn = 0)
    {

        if (nn == 0) return;

        DictManager.In.txEng2.enabled = false;

        Debug.Log(DictManager.In.txEng.text + "//" + getCorrectENG());
        citac++;

        //string s1 = Encoding.UTF8.GetString(Encoding.ASCII.GetBytes(DictManager.In.txEng.text));
        //string s2 = Encoding.UTF8.GetString(Encoding.ASCII.GetBytes(getCorrectENG()));
        string s1 = DictManager.In.txEng.text;
        string s2 = getCorrectENG();

        Debug.Log(s1.Length);
        Debug.Log(s2.Length);

        s1 = s1.Replace("\n", System.String.Empty);
        s1 = s1.Replace("\r", System.String.Empty);
        s1 = s1.Replace("\t", System.String.Empty);



        s1 = s1.ToLower();
        s2 = s2.ToLower();

        s1 = s1.Replace(".", "");
        s2 = s2.Replace(".", "");

        if (s1.Length > s2.Length)
        {
            //s1 = s1.TrimEnd();


            string text = s1;
            string[] characters = new string[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                characters[i] = System.Convert.ToString(text[i]);
                Debug.Log(characters[i]);
            }
            string vystup = "";
            for (int i = 0; i < characters.Length-1; i++)
            {
                vystup = vystup + characters[i];
                //characters[i] = System.Convert.ToString(text[i]);
                //Debug.Log(characters[i]);
            }
            s1 = vystup;
        }
        
        /*
        Debug.Log("----------------");
        Debug.Log(s1.Length);
        Debug.Log(s2.Length);
        Debug.Log(s1);
        Debug.Log(s2);
        Debug.Log("//" + s1 +"//" + s2 + "//");
        Debug.Log("//" + s1.Length + "//" + s2.Length + "//");
        */

        /*
        string text = s1;
        string[] characters = new string[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            characters[i] = System.Convert.ToString(text[i]);
            Debug.Log(characters[i]);
        }
        */




        Debug.Log("----------------");
        
        if (s1 == s2)
        {
            citacOK++;
            DictManager.In.odpovedOK.SetActive(true);
            DictManager.In.reproduktor.SetActive(true);
            currDictData.In.spravneOdpoveti[currentLine] = 1;
            Save.In.setWordStatus(currDictData.In.id[currentLine]);
             
        }
        else
        {
            citacKO++;
            DictManager.In.txEng.text = getCorrectENG();
            DictManager.In.txEng2.text = getCorrectENG();
            DictManager.In.odpovedKO.SetActive(true);
            DictManager.In.reproduktor.SetActive(true);
            currDictData.In.spravneOdpoveti[currentLine] = 0;

        }

        DictManager.In.txFonetic.text = getCorrectFonet(); 

        //Debug.Log(getCorrectFonet());
        playCorrect();

        DictManager.In.setFinBtn();
        //citacOK = 0;
        //citacKO = 0;
        //DictManager.In.progresStatus.text = currDictData.In.pocetSpravnychOdp().ToString() + "/" + currDictData.In.pocet.ToString();
        //if (currDictData.In.pocetSpravnychOdp() == currDictData.In.pocet && AppManager.In.appStatus == AppManager.STATUS.FULL)
        //{
        //    Save.In.setBtnStatusDic(aktLekce, 2);
        //}
        DictManager.In.odpovedOK2.SetActive(false);
    }

    public void heplID()
    {
        DictManager.In.txEng.text = getCorrectENG();
        DictManager.In.txEng2.text = getCorrectENG();
        Debug.Log(getCorrectFonet());
        playCorrect();
        citac++;
        citacKO++;
        DictManager.In.setFinBtn();
        DictManager.In.reproduktor.SetActive(true);
        DictManager.In.txFonetic.text = getCorrectFonet();
    }



    /*
        i++; id[i] = 3234; idKurz[i] = 24; idLekce[i] = 114; 
        ang[i] = "thanks"; 
        fonet[i] = "/θæŋks/"; 
        cesky[i] = "děkuji(zkráceně)"; 
        zvuk[i] = "thanks";
        //0000-00-0000:00:00000000-00-0000:00:001

    */

}
