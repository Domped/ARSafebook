using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// Ukazkova trida pro pouziti StateMachine
/// </summary>
public class StateMachineExampleClass : MonoBehaviour
{
    /// <summary>
    /// Nadefinujeme si stavy, ktere potrebujeme
    /// </summary>
    public enum States
	{
		Blue, 
		Green, 
		Red
	}

    /// <summary>
    /// Vytvorime promenou typu StateMachine, typovym parametrem jsou dane stavy
    /// </summary>
	private StateMachine<States> stateMachine;

	void Awake()
	{
        // Initializujeme v metode Awake
        // Pozor na predani vyctu States
        stateMachine = StateMachine<States>.Initialize(this);
	}

    // Initializace provede scan tridy ve ktere se nachazi a automaticky napoji metody na callbacky danych prechodu stavu
    // Konvence je nasledujici: JmenoStavu_Metoda

    // Metody mame: Enter, Exit, FixedUpdate, Update, LateUpdate, Finally
    // Primarne pouzivame Enter a Exit, ktere supluji vstup do stavu a vystup z nej

    // Ukazky automatickych callback metod

    // Metoda muze byt i typu coroutina, pokud treba potrebujeme zpozdeni
    IEnumerator Blue_Enter()
	{
		yield return new WaitForSeconds(1.0f);

        Debug.LogError("I am blue now!");
	}

    void Blue_Exit()
    {
        Debug.LogError("I am loosing my blue status!");
    }

    void Red_Enter()
	{
        Debug.LogError("I am red now!");
    }

	void Green_Enter()
	{
        Debug.LogError("I am green now!");
    }

    // Pokud chceme zmenit stav, udelame to nasledovne
    public void ChangeState()
    {
        stateMachine.ChangeState(States.Blue);
    }
}
