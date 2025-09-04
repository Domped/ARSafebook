using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ukazkova trida pro pozorovatele
/// </summary>
public class EventListenerExample : MonoBehaviour
{
    void OnEnable()
    {
        // Pokud chceme zacit naslouchat eventu, pouzijeme funkci: AddListener
        // Parametry jsou nazev eventu a funkce jako callback
        EventManager.AddListener("Test", ExampleFunction);

        // Podobne muzeme naslouchat zprave s 1-3 parametry
        EventManager.AddListener<float>("TestFloat1", ExampleFunctionFloat);
        EventManager.AddListener<float, float, int>("TestFloatInt3", ExampleFunctionFloatInt3);
    }

    void OnDisable()
    {
        // Pokud chceme prestat naslouchat eventu, pouzijeme funkci: RemoveListener
        // Parametry jsou nazev eventu a dana funkce
        EventManager.RemoveListener("Test", ExampleFunction);

        // Podobne pro zpravy s parametry
        EventManager.RemoveListener<float>("TestFloat1", ExampleFunctionFloat);
        EventManager.RemoveListener<float, float, int>("TestFloatInt3", ExampleFunctionFloatInt3);
    }

    // Ukazkove callback funkce
    void ExampleFunction()
    {
        Debug.LogError("I am an example function!");
    }

    void ExampleFunctionFloat(float f)
    {
        Debug.LogError("I am an example function! And I got this float: " + f);
    }

    void ExampleFunctionFloatInt3(float f, float f2, int i)
    {
        Debug.LogError("I am an example function! And I got these floats and int: " + f + ", " + f2 + ", " + i);
    }
}
