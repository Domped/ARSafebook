using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System;


public class Login : Singleton<Login>
{

    //------------------------------------------------------------------
    public static Login Instance
    {
        get { return ((Login)instance); }
        set { instance = value; }
    }

    public static Login In
    {
        get { return ((Login)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------
    string dots = "";
    public void tryToLogin()
    {
        StartCoroutine("LoginProcess");
        Data.In.autorizaceNeprobehla.SetActive(false);
        Data.In.autorizaceProbiha.SetActive(true);
        Data.In.autorizaceProbiha2.SetActive(true);

        CancelInvoke("doDots");
        dots = "";
        Data.In.autorizaceProbihaTx.text = dots;
        InvokeRepeating("doDots", 0.0f, 0.3f);

    }
    void doDots()
    {
        dots = dots + ".";
        Data.In.autorizaceProbihaTx.text = dots;
    }




    public string user;
    public string pw;

    public IEnumerator LoginProcess()
    {
        WWWForm wwwForm = new WWWForm();
        user    = Data.In.ti1Name.text;
        pw      = Data.In.ti2PW.text;
        wwwForm.AddField("username", user);
        wwwForm.AddField("password", pw);


        

        // Create a download object
        WWW download = new WWW(Data.In.loginLink, wwwForm);
        
        // Wait until the download is done
        yield return download;

        Debug.Log(download.error);
        Debug.Log(download.text);

        //string[] values = download.text.Split(new char[] { '\n' });

        //Data.In.ti1Name.text = download.text;

        string[] values = download.text.Split(';');


        if (values[0].ToLower() == "ok")
        {
            Invoke ("LoginOK", 2f);
            
            Debug.Log("************************************************  ok");
            AppManager.In.loginDONE_OK(user, pw);
            /*
            Data.In.autorizaceNeprobehla.SetActive(false);
            Data.In.autorizaceProbiha.SetActive(false);
            Data.In.autorizaceProbiha2.SetActive(false);
            */
            CancelInvoke("doDots");

            Data.In.animatorLogin.Play("SlideLeft");
            //Data.In.animatorMenu.Play("SlideLeft_Menu");
            Data.In.animatorNewMenu.Play("SlideLeft_NewMenu");
            //AppManager.In.setWinBUTTONS();
            AppManager.In.startAppFull();

                     Data.In.resetButtonScript.color = Data.In.enabledButtonColor;
            Data.In.resetButtonButtonScript.enabled = true;
        }
        else
        {
            Debug.Log("************************************************  KO ******");
            AppManager.In.loginDONE_KO();

            Data.In.autorizaceNeprobehla.SetActive(true);
            Invoke("resetWarning", 2f);
            Data.In.autorizaceProbiha.SetActive(false);
            Data.In.autorizaceProbiha2.SetActive(false);
            AppManager.In.setWinLOGIN();
            AppManager.In.setAppDemo();
            CancelInvoke("doDots");
        }

        /*
        foreach (string value in values)
        {
            if (String.IsNullOrEmpty(value.Trim()))
            {
                continue;
            }
            string[] variable = value.Split(new char[] { '=' });

            Debug.Log("PHP data: " + variable[0].Trim() + " = " + variable[1].Trim());
        }
        */
    }



        void resetWarning()
        {
            Data.In.autorizaceNeprobehla.SetActive(false);
        }




    void LoginOK()
    {
        Debug.Log("************************************************  ok");
        //AppManager.In.loginDONE_OK(user, pw);
        Data.In.autorizaceNeprobehla.SetActive(false);
        Data.In.autorizaceProbiha.SetActive(false);
        Data.In.autorizaceProbiha2.SetActive(false);

        //CancelInvoke("doDots");

        //Data.In.animatorLogin.Play("SlideLeft");
        //Data.In.animatorMenu.Play("SlideLeft_Menu");
        //Data.In.animatorNewMenu.Play("SlideLeft_NewMenu");
        AppManager.In.setWinBUTTONS();
        //AppManager.In.startAppFull();
    }










}



/*

 <?php
$ValueA = $_POST ["ValueA"];
$ValueB = $_POST ["ValueB"];
 
$ResultA = $ValueA * $ValueB;
$ResultB = $ValueA + $ValueB;
 
echo ("ResultA = $ResultA\n");
echo ("ResultB = $ResultB\n");
?>

https://forum.unity.com/threads/tutorial-unity-and-php-login-script-simple-but-useful.24721/page-4


 */










