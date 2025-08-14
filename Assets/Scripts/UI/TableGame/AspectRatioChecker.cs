using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AspectRatioChecker : MonoBehaviour
{

    public GameObject tableImageGo;


    // Start is called before the first frame update
    void Start()
    {
        if (Screen.width/((float) Screen.height) <= 1.34)
        {

            //novo resenje
            tableImageGo.GetComponent<RectTransform>().localScale = new Vector3(0.84f, 0.84f, 0.84f);


        }

    }

}
