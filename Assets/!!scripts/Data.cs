using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;



public class Data : Singleton<Data>
{


    //------------------------------------------------------------------
    public static Data Instance
    {
        get { return ((Data)instance); }
        set { instance = value; }
    }

    public static Data In
    {
        get { return ((Data)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------


    public bool pausaVzdy = false;

    public float currentTrackLength = 0;
    public bool trackIsPlaying = false;

    public int currentTrack = 0;

    public string[] fileListCZ;
    public string[] fileListEng;

    public TextAsset[] txFileCZ;
    public TextAsset[] txFileENG;

    public AudioClip[] audioList;


    public TextMeshProUGUI[] txFileBTN; 

    public AudioSource aSource;

    public TextMeshProUGUI tx1;
    public TextMeshProUGUI tx2;
    public TextMeshProUGUI tx1B;
    public TextMeshProUGUI tx2B;
    /*
    public TextMeshPro tx1;
    public TextMeshPro tx2;
    public TextMeshPro tx1B;
    public TextMeshPro tx2B;
    */
    public TeleType tt1;
    public TeleType tt2;
    public TeleType tt1B;
    public TeleType tt2B;


    public float[] bublina_StartTime;
    public float[] bublina_EndTime;
    public int[] bublina_who;
    public string[] bublina_text;

    public float[] bublina_StartTimeB;
    public float[] bublina_EndTimeB;
    public int[] bublina_whoB;
    public string[] bublina_textB;
    public Image[] btnImage;
    public Image[] btnImageDCT;
    public Sprite normalButton;
    public Sprite markedButton;
    public Sprite playeddButton;
    public Sprite lockedButton;
    public SwitchBtn btnLang1;
    public SwitchBtn btnLang2;
    public SwitchBtn btnPauseMode;

    public TextMeshProUGUI hetaderText;

    public GameObject rederGO1;
    public GameObject rederGO2;

    public Slider volumeSlider;
    // Use this for initialization



    public Slider trackStatusSlider1;
    public Slider trackStatusSlider2;

    public Button buttonSetting;
    public Color btmMenuNormal;
    public Color btmMenuPresed;

    public Animator slideSceen;
    public GameObject slideSceenGo;

    public GameObject backButton;
    public GameObject backButtonDemo;

    public int DemoLekce1 = 0;
    public int DemoLekce2 = 1;

    public string linkTo4ENG = "";
    public string linkTo4ENG2 = "";
    public string linkTo4ENGtoBuy = "";
    public string linkTo4ENGtoBuyButton = "";
    public string loginLink = "";


    public string linkToGetValidity = "";

    public TMP_InputField ti1Name;
    public TMP_InputField ti2PW;

    public GameObject loged;
    public GameObject notLoged;
    public TMP_InputField logedUserName;

    public GameObject autorizaceNeprobehla;
    public GameObject autorizaceProbiha;
    public GameObject autorizaceProbiha2;
    public TextMeshProUGUI autorizaceProbihaTx;

    public Animator animatorMenu;
    public Animator animatorNewMenu;
    public Animator animatorLogin;
    public Animator animatorSettings;
    public Animator animatorZvAndTit;
    public Animator animatorPlayScreen;
    public Animator animatorSlideScreen;
    public Animator animatorDemoMenu;

    public Animator animatorMenu2;
    public Animator animatorDict;

    public Animator animatorSoundNotif;

    public Animator animatorConfirmDelete;
    public Animator animatorInAppPurchase;


    public GameObject SoundNotif;

    public GameObject helpWin;

    public Pause pause;

    public GameObject butnDictBack;
    public GameObject butnDictBackDEMO;

    public TextMeshProUGUI txSettingsName;

    public Color enabledButtonColor;
    public Color disabledButtonColor;
    public Image resetButtonScript;
    public Button resetButtonButtonScript;


    void Start () {


        
    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
