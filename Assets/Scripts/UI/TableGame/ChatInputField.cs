using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;

// https://answers.unity.com/questions/1325291/how-to-call-a-function-when-mobile-keyboard-is-don.html
public class ChatInputField : MonoBehaviour
{
    private TouchScreenKeyboard keyboard;

    InputField inputField;

    public ChatController chatController;

    void Start()
    {

        inputField = GetComponent<InputField>();
 
    }
   


    private void Update()
    {
       
   
        if (inputField.touchScreenKeyboard!=null && inputField.touchScreenKeyboard.status == TouchScreenKeyboard.Status.Done)
        {

            SendChatMessage();
        }
    }

    
    void SendChatMessage()
    {
         if (inputField.text != null && inputField.text.Length > 0)
         {
            string message = inputField.text;
            StartCoroutine(SendMessageAfterTime(message));

            inputField.text = "";
         }

    }


    //iz nekog razloga nece da prima povratnu poruku kada saljem direktno iz end edit eventa. To se desava samo na telefonu
    IEnumerator SendMessageAfterTime(string message)
    {
        yield return new WaitForSeconds(0.1f);
       // chatController.textGameLog.text += "\nkorutina\n";
        chatController.SendChatMessage(message);
        yield return null;
    }
}
