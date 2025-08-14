using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Net.NetworkInformation;
using System;


//kad websocket radi, sve radi
public class ReconnectController : MonoBehaviour
{


    public Text logText;

    public GameObject background;
    public GameObject panelConnecting;

    public ApiClient apiClient;
    public GameController2 gameController2;

    public bool webSocketActive = true;  //da li imamo konekciju sa web socketom, treba da uradimo disconnect i connect ponovo cim dodje
    public bool serverPing = true; //da li server odgovara na ping, ne radimo nista posebno
    public bool networkActive = true; //Unity baca event na svaku promenu stanja mreze

    public Text textReconnecting;
    public void Start()
    {
        background.SetActive(false);
        panelConnecting.SetActive(false);
        StartNetworkStateListener();
        StartCoroutine(PingServer());
        StartCoroutine(WebSocketChecker());
        StartCoroutine(ReconnectLoop());

    }


    IEnumerator PingServer()
    {
        yield return new WaitForSeconds(5);
        while(true)
        {
            apiClient.PingServer(PlayerPreferences.GetCurrentTable().Uuid, null, onPingSuccess, onPingError);
            yield return new WaitForSeconds(10);
        }
    }


    IEnumerator WebSocketChecker()
    {
        yield return new WaitForSeconds(4);
        
    }

    public void StartNetworkStateListener()
    {
        NetworkChange.NetworkAvailabilityChanged += (sender, args) =>
        {
            //na svaku promenu stanja mreze moramo reconnect, jer we WebSocket verovatno pukao

            bool wasConnected = isConnected();
            networkActive = args.IsAvailable;

            if ( args.IsAvailable == false)
            {
                ReportDisconnected();
            }
            Log("Network change detected");


        };
    }


    private void Log(String message)
    {
     //   logText.text += LimitToNrLines(message + "\n", 17);

    }

    //kad Websocket radi, sve radi, resetuj sve
    public void WebSocketConnected()
    {

        Log("Web socket connected");
        bool wasActive = isConnected();

        if (!wasActive)
        {
            networkActive = true;
            serverPing = true;
            webSocketActive = true;
            ReportConnected();
        }
        if (panelConnecting.activeSelf) panelConnecting.SetActive(false);
        if (background.activeSelf) background.SetActive(false);

    }


    private void onPingSuccess(string response)
    {
        //ako ping radi, nista ne menjamo, 
        this.serverPing = true;
        Log("ping success");
    }

    private void onPingError(string error)
    {
        //ako ping ne radi a bilo je aktivno prijavi disconnected da probamo reconnect
        bool reportDisconnected = false;
        if (isConnected()) reportDisconnected = true;
        this.serverPing = false;
        Log("ping error");

        if (reportDisconnected) ReportDisconnected();
    }

    //ovo je poslednje sto znamo
    private bool isConnected()
    {
        return networkActive && webSocketActive && serverPing;
    }

    private void ReportConnected()
    {
        if (panelConnecting.activeSelf)
        {
            panelConnecting.SetActive(false);
            background.SetActive(false);
        }
    }


    private void ReportDisconnected()
    {
        if (panelConnecting.activeSelf == false)
        {
            panelConnecting.SetActive(true);
            background.SetActive(true);
        }

        if ((DateTime.Now - lastReconnectAttempt).TotalSeconds > 5)
        {
            Log("calling try reconnect from RepostDisconnected");
            StopCoroutine(TryReconnect());
            StartCoroutine(TryReconnect());
        }

    }

    private DateTime lastReconnectAttempt = DateTime.Today.AddYears(-1);

    IEnumerator  TryReconnect()
    {
        lastReconnectAttempt = DateTime.Now;
        //sacekaj jednu sekundu
        yield return new WaitForSeconds(1);
        Log("Trying reconnect");
        gameController2.Reconnect(true);
    }

    IEnumerator ReconnectLoop()
    {
        yield return new WaitForSeconds(5);

        while (true)
        {

            if (isConnected() == false)
            {
                if (panelConnecting.activeSelf == false)
                {
                    panelConnecting.SetActive(true);
                    background.SetActive(true);
                }
                if ((DateTime.Now - lastReconnectAttempt).TotalSeconds > 5)
                {
                    Log("calling try reconnect from ReconnectLoop");
                    StartCoroutine(TryReconnect());

                }

                UpdateText();
            }
            yield return new WaitForSeconds(1);
        }
    }

    public void UpdateText()
    {
        if (textReconnecting.text == "RECONNECTING.") textReconnecting.text = "RECONNECTING..";
        else if (textReconnecting.text == "RECONNECTING..") textReconnecting.text = "RECONNECTING...";
        else if (textReconnecting.text == "RECONNECTING...") textReconnecting.text = "RECONNECTING.";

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
}
