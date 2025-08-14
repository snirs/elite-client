using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class ChatCloud : MonoBehaviour
{
    public Text textMessage;

    public GameObject goImageWithText;

    public IEnumerator coroutine;

    private float activePeriod = 3;

    public void Start()
    {
        goImageWithText.SetActive(false);
    }
    public void SetMessage(string message)
    {
        
        StopAllCoroutines();
        StartCoroutine(SetMessageInternal(message));

    }

    DateTime startCloud = DateTime.Now.AddYears(-1);

    IEnumerator SetMessageInternal(string message)
    {
        if (goImageWithText.activeSelf)
        {
            goImageWithText.SetActive(false);
            yield return new WaitForSeconds(0.1f);
        }
        startCloud = DateTime.Now;

        textMessage.text = message;
        goImageWithText.SetActive(true);

        yield return new WaitForSeconds(activePeriod);
        goImageWithText.SetActive(false);

        yield return null;

    }

    //kada menja sto
    public void ForceHide()
    {
        StopAllCoroutines();
        goImageWithText.SetActive(false);

    }


    public void FixedUpdate()
    {
        if (goImageWithText.activeSelf && (DateTime.Now - startCloud).TotalSeconds> (activePeriod + 1))
        {
            goImageWithText.SetActive(false);
            
        }
    }



}
