using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ukazkova trida pro vyhozeni eventu
/// </summary>
public class EventTriggerExample : MonoBehaviour
{
    void TriggerEvent()
    {
        // Event zavolame jednoduse pomoci funkce: Broadcast
        // Parametrem je nazev eventu
        EventManager.Broadcast("Test");

        // Stejne vyhozeni eventu pro vice parametru
        EventManager.Broadcast<float>("TestFloat1", 1.0f);
        EventManager.Broadcast<float, float, int>("TestFloatInt3", 1.0f, 2.0f, 5);
    }
}
