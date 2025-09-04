using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T _instance;
    protected static Singleton<T> instance
    {
        get
        {
            if (!_instance)
            {
                T[] managers = GameObject.FindObjectsOfType(typeof(T)) as T[];
                if (managers != null)
                {
                    if (managers.Length == 1)
                    {
                        _instance = managers[0];
                        return _instance;
                    }
                    else if (managers.Length > 1)
                    {
                        Debug.LogError("You	have more than one " + typeof(T).Name +
                            " in the scene. You only need 1, it is a singleton!");

                        for (int i = 0; i < managers.Length; ++i)
                        {
                            T manager = managers[i];
                            Destroy(manager.gameObject);
                        }
                    }
                }

                GameObject go = new GameObject("(S)" + typeof(T).Name, typeof(T));
                _instance = go.GetComponent<T>();
            }
            return _instance;
        }
        set
        {
            _instance = value as T;
        }
    }
}