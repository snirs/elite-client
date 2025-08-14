using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;


// minimalnu visinu oblacica kontrolise Sprite Editor Settings (Kada radis Slice)!!!1
public class ChatController : MonoBehaviour
{
    public Button buttonGameLog;
    public Button buttonUserChat;
    public GameObject goGameLog;
    public GameObject goUserChat;
    public Sprite spriteLeftButtonEnabled;
    public Sprite spriteRightButtonEnabled;
    public Sprite spriteLeftButtonDisabled;
    public Sprite spriteRightButtonDisabled;

    public Text textUserChat;
    public Text textGameLog;
    public Text placeholder;

    private Vector2 hiddenPosition = new Vector2(-555, 0);
    private Vector2 shownPosition = new Vector2(0, 0);

    public InputField inputText;

    float animationTime = 0.15f;

    private RectTransform rt;

    public GameController2 gameController2;

    public TableCommon tc;

    public TableObjects to;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        textUserChat.text = "";
        textGameLog.text = "";

    }


    public void SetSendMessageState(bool isEnabled)
    {
        if (isEnabled)
        {
            placeholder.text = "Tap here to chat...";
            inputText.interactable = true;
        }
        else
        {
            inputText.text = "";
            placeholder.text = "Join game to chat";
            inputText.interactable = false;
        }
    }

    public void OnChatMessageRecived(ChatMessage chatMessage)
    {
      
        switch (chatMessage.Type)
        {
            case ChatMessageType.PLAYER_MESSAGE:
                HandlePlayerChatMessage(chatMessage, true, true);
                break;
            case ChatMessageType.SYSTEM_MESSAGE:
                HandleSystemChatMessage(chatMessage, true);
                break;
        }
       
    }

   
    public void DisplayMessagesOnTableEnter(List<ChatMessage> messages)
    {
        textGameLog.text = "";
        textUserChat.text = "";
        foreach (ChatMessage chatMessage in messages)
        {
            if (chatMessage.Type == ChatMessageType.SYSTEM_MESSAGE)
            {
                HandleSystemChatMessage(chatMessage, false);
            }
            else
            {
                HandlePlayerChatMessage(chatMessage, false, false);
            }
        }
    }

    private void HandleSystemChatMessage(ChatMessage chatMessage, bool limitToNrLines)
    {
        String formattedMessage = FormatServerMessage(chatMessage.Message);

        String newText = textGameLog.text + formattedMessage + '\n';

        if (limitToNrLines)
        {
            String limited = LimitToNrLines(newText, 100);
            textGameLog.text = limited;
        }
        else
        {
            textGameLog.text = newText;
        }
    }

    private string FormatServerMessage(string message)
    {
        message = message.ToLower();   
        message = message.Replace("<user>", "<color=\"" + to.greenTextColor + "\">");
        message = message.Replace("</user>", "</color>");

        message = message.Replace("<currency>", "<color=\"" + to.yellowTextColor + "\">");
        message = message.Replace("</currency>", "</color>");

        message = message.Replace("<winner>", "<color=\"" + to.brightBlueTextColor + "\">");
        message = message.Replace("</winner>", "</color>");

        message = message.Replace("♥", "<color=\"" + to.redTextColor + "\">♥</color>");
        message = message.Replace("♦", "<color=\"" + to.redTextColor + "\">♦</color>");
        message = message.Replace("♣", "<color=\"" + to.brightGreyColor + "\">♣</color>");
        message = message.Replace("♠", "<color=\"" + to.brightGreyColor + "\">♠</color>");

        return message;

        
    }


    // https://stackoverflow.com/questions/28023682/how-do-i-remove-emoji-characters-from-a-string
    private void HandlePlayerChatMessage(ChatMessage chatMessage, bool limitToNrLimes, bool showCloud)
    {
        try
        {
            chatMessage.Message = Regex.Replace(chatMessage.Message, @"\p{Cs}", "");

            try
            {
                chatMessage.Message = ILManager.ReverseString(chatMessage.Message);
            }
            catch (Exception ex) { };

            String formattedMessage = tc.GetGreenText(chatMessage.UserNickname) + '\n' + chatMessage.Message + '\n';

            String newText = textUserChat.text + formattedMessage;

            if (limitToNrLimes)
            {
                String limited = LimitToNrLines(newText, 100);

                textUserChat.text = limited;

            }
            else
            {
                textUserChat.text = newText;
            }

            //samo za live poruke, kada ulazimo na sto, preskoci ovaj deo
            if (showCloud)
            {
                TableSeat tableSeat = tc.GetTableSeatByPlayerUuid(chatMessage.UserUuid);
                if (tableSeat != null)
                {
                    try
                    {

                        tableSeat.SetChatCloudMessage(chatMessage.Message);
                    }
                    catch (Exception ex) { }
                }
            }
        }
        catch (Exception ex) { }
    }

    public string LimitToNrLines(string value, int nrLines)
    {

        List<int> indices = AllIndexesOf("\n", value);
        if (indices.Count <= nrLines)
            return value;
        else
        {
            int startIndex = indices[indices.Count - nrLines - 1];
            String result = value.Substring(startIndex);
            return result;
        }

 
    }

    public static List<int> AllIndexesOf(string valueToFind, string stringToSearch)
    {
        if (String.IsNullOrEmpty(valueToFind))
            throw new ArgumentException("the string to find may not be empty", "value");
        List<int> indexes = new List<int>();
        for (int index = 0; ; index += valueToFind.Length)
        {
            index = stringToSearch.IndexOf(valueToFind, index);
            if (index == -1)
                return indexes;
            indexes.Add(index);
        }
    }

    public void GameLogClick()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        buttonGameLog.GetComponent<Image>().sprite = spriteLeftButtonEnabled;
        buttonUserChat.GetComponent<Image>().sprite = spriteRightButtonDisabled;

        goGameLog.SetActive(true);
        goUserChat.SetActive(false);
    }

    public void UserChatClick()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        buttonGameLog.GetComponent<Image>().sprite = spriteLeftButtonDisabled;
        buttonUserChat.GetComponent<Image>().sprite = spriteRightButtonEnabled;

        goGameLog.SetActive(false);
        goUserChat.SetActive(true);
    }

    public void SendMessageClick()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        SendChatMessage(inputText. text);
    }

    public void Show()
    {

        StopCoroutine(HideAnimation());
        StartCoroutine(ShowAnimation());
    }

    public void Hide()
    {
        StopCoroutine(ShowAnimation());
        StartCoroutine(HideAnimation());
    }



    IEnumerator ShowAnimation()
    {

        float elapsedTime = 0f;
        Vector2 startPosition = rt.anchoredPosition;
        while (elapsedTime < animationTime)
        {
            rt.anchoredPosition = Vector2.Lerp(startPosition, shownPosition, (elapsedTime / animationTime));
            elapsedTime += Time.fixedDeltaTime;
            yield return new WaitForEndOfFrame();
        }

        rt.anchoredPosition = shownPosition;

        yield return null;
    }

    IEnumerator HideAnimation()
    {
        float elapsedTime = 0f;
        Vector2 startPosition = rt.anchoredPosition;
        while (elapsedTime < animationTime)
        {
            rt.anchoredPosition = Vector2.Lerp(startPosition, hiddenPosition, (elapsedTime / animationTime));
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        rt.anchoredPosition = hiddenPosition;

        yield return null;

    }

    public void SendChatMessage(string message)
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        gameController2.SendChatMessage(message, gameController2.HandleError);

    }

    public void OnChatSendMessageError(Exception ex)
    {
        Debug.Log("chat send error: " + ex.Message);
    }
   
}
