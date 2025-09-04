using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ukazkova trida pro Singleton | 
/// Staci oddedit danou tridu od tridy Singleton s typovym parametrem stejnym jako je typ tridy.
/// </summary>
public class SingletonExampleClass : Singleton<SingletonExampleClass>
{
    /// <summary>
    /// Pote je dulezite nadefinovat promenou instance, ktera drzi referenci na jediny vytvoreny objekt tridy.
    /// </summary>
    public static SingletonExampleClass Instance
    {
        get { return ((SingletonExampleClass) instance); }
        set { instance = value; }
    }

    /// <summary>
    /// Ukazkova metoda singleton tridy | 
    /// Zavola se nasledujicim zpusobem: SingletonExampleClass.Instance.Show();
    /// </summary>
    public void Show()
    {
        Debug.LogError("Hey I am Singleton method!");
    }
}
