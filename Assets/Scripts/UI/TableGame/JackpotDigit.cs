using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JackpotDigit : MonoBehaviour
{


    public enum DigitAnimationMode
    {
        NO_ANIMATION, //nema animacije
        FIXED_FOR_START, //od starta svaki tockic se animira do svoje cifre (0-9)
        INCREMENT_RUNNER, //prva cifra koja se vrti i pokrece prostale
        INCREMENT_FOLLOWER //druge, treca...pomeraju se za jedan
    }

    public RectTransform digitRt;
    public RectTransform rotationPointRt;
    public Image image;
    public Sprite[] digitSprites;
    public int digitIndex = 0;

    public DigitAnimationMode mode = DigitAnimationMode.FIXED_FOR_START;
  
    private int digitValue;
    public int desiredDigitValue;

    public int currentFullValue;

    public int desiredFullValue;

    public delegate void Notify(int digitIndex);

    public event Notify DigitIncrement; // eventvelike vrednosti inkrementa, kada su veliki ulozi za vrensot 200 multiplier je 8 npr.

    public float speedMutliplier = 1; //za 

   

    // Start is called before the first frame update
    void Start()
    {
        
        image.sprite = digitSprites[0];
        digitValue = 0;
        desiredDigitValue = 0;
    }

    public void SetValueAnimated(int newDigitValue, int  currentFullValue, int desiredFullValue, DigitAnimationMode mode, float speedMultiplier )
    {
  
        this.mode = mode;

     
        this.speedMutliplier = speedMultiplier;

        if (newDigitValue != digitValue)
        {
            desiredDigitValue = newDigitValue;
        }

        this.currentFullValue = currentFullValue;
        this.desiredFullValue = desiredFullValue;

    }

    public bool isDone()
    {
        if (mode == DigitAnimationMode.FIXED_FOR_START || mode == DigitAnimationMode.INCREMENT_FOLLOWER)
            return digitValue == desiredDigitValue && digitRt.localEulerAngles.x == 0;
        else
            return currentFullValue != desiredFullValue || digitRt.localEulerAngles.x != 0;
    }

 
    void Update()
    {
        if (mode == DigitAnimationMode.FIXED_FOR_START || mode == DigitAnimationMode.INCREMENT_FOLLOWER)
        {
            UpdateFixedAndFollowerStartMode();
        }
        else if (mode == DigitAnimationMode.INCREMENT_RUNNER)
        {
            UpdateIncrementMode();
        }
    }


    public void SetValueNoAnimation(int value)
    {
        this.mode = DigitAnimationMode.NO_ANIMATION;
        this.digitValue = value;
        image.sprite = digitSprites[digitValue];
        digitRt.localRotation = Quaternion.identity;
        digitRt.localPosition = Vector3.zero;

    }


    float GetAnimationSpeed()
    {
        if (mode == DigitAnimationMode.FIXED_FOR_START)
        {
            return -3500;
        }
        else
        {
            float result = -1750 * speedMutliplier;
            return result;// -3.5f;
        }

    }

    void UpdateIncrementMode()
    {
        //ovo je prva cifra koja se vrti i pokrece druge i obavestava
        if ( currentFullValue != desiredFullValue || digitRt.localEulerAngles.x != 0)
        {

            digitRt.RotateAround(rotationPointRt.position, digitRt.transform.TransformDirection(Vector3.left), GetAnimationSpeed() * Time.deltaTime);
            if (currentFullValue == desiredFullValue && digitRt.localEulerAngles.x > 0 && digitRt.localEulerAngles.x < 180)
            {
                digitRt.localRotation = Quaternion.identity;
                digitRt.localPosition = Vector3.zero;
  
                return;
            }

            //ovo je za slucaj de preskoci
            if ((currentFullValue - desiredFullValue) > 0 && (currentFullValue - desiredFullValue) < 10)
            {
                digitRt.localRotation = Quaternion.identity;
                digitRt.localPosition = Vector3.zero;
          
                Debug.Log("stop runner slucaj 2");
                //postavi dobru cifru na kraj
                currentFullValue = desiredFullValue;

                //vrati runner cifru na dobru vrednost
                SetRunnerDigit();

                return;
            }

            if (digitRt.localEulerAngles.y > 179 && digitRt.localEulerAngles.z > 179)
            {
                

                if ((currentFullValue - desiredFullValue) > 0 && (currentFullValue - desiredFullValue) < 10)
                {
                    Debug.Log("stop runner slucaj 3");
                    return;
                }

                currentFullValue += 1;
               
                SetRunnerDigit();
                
                digitRt.RotateAround(rotationPointRt.position, digitRt.transform.TransformDirection(Vector3.left), 180f);
            }
        }

       


    }

    public void SetRunnerDigit()
    {
        int[] digitValues = GetDigitsArray(currentFullValue);

        digitValue = digitValues.Length > digitIndex ? digitValues[digitIndex] : 0;


        if (digitValue == 10)
        {
            digitValue = 0;

        }
        image.sprite = digitSprites[digitValue];
    }

    void UpdateFixedAndFollowerStartMode()
    {
        if (desiredDigitValue != digitValue || digitRt.localEulerAngles.x != 0)
        {

            digitRt.RotateAround(rotationPointRt.position, digitRt.transform.TransformDirection(Vector3.left), GetAnimationSpeed() * Time.deltaTime);
            if (digitValue == desiredDigitValue && digitRt.localEulerAngles.x > 0 && digitRt.localEulerAngles.x < 180)
            {
                digitRt.localRotation = Quaternion.identity;
                digitRt.localPosition = Vector3.zero;
            }

            if (digitRt.localEulerAngles.y > 179 && digitRt.localEulerAngles.z > 179)
            {
                digitValue += 1;
                DigitIncrement?.Invoke(this.digitIndex);
                if (digitValue == 10)
                {

                    digitValue = 0;

                }
                image.sprite = digitSprites[digitValue];
                digitRt.RotateAround(rotationPointRt.position, digitRt.transform.TransformDirection(Vector3.left), 180f);
            }
        }
    }

    int[] GetDigitsArray(int num)
    {
        List<int> listOfInts = new List<int>();
        while (num > 0)
        {
            listOfInts.Add(num % 10);
            num = num / 10;
        }
        return listOfInts.ToArray();
    }
}
