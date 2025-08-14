using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TopMessage : MonoBehaviour
{
    public Text textWhite;
    public Text textGreen;

    public string currentStringWhite;
    public string currentStringGreen;

    public Color greenColor;
    public Color whiteColor;

    public float elapsed = 0;
    private float fadeSpeed = 8f;

    public void Show(string white, string green)
    {

        textWhite.text = white;
        textGreen.text = green;

        greenColor.a = 1;
        whiteColor.a = 1;
        textGreen.color = greenColor;
        textWhite.color = whiteColor;

        elapsed = 0f;

    }

    float newAlpha;
    private void FixedUpdate()
    {
        if (greenColor.a > 0)
        {
            if (elapsed > 2)
            {
                newAlpha = greenColor.a - fadeSpeed * Time.fixedDeltaTime;
                if (newAlpha < 0) newAlpha = 0;

                greenColor.a = newAlpha;
                whiteColor.a = newAlpha;

                textGreen.color = greenColor;
                textWhite.color = whiteColor;
               
            }
            elapsed += Time.fixedDeltaTime;
        }
       
    }

}
