using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasReconnect : MonoBehaviour
{
    private static CanvasReconnect instance;

    // Start is called before the first frame update
    void Awake()
    {

        DontDestroyOnLoad(this.gameObject);

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

}
