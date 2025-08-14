using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReconnectController2 : MonoBehaviour
{


    public GameObject background;
    public GameObject panelConnecting;

    public ApiClient apiClient;

    public bool serverPing = true; //da li server odgovara na ping, ne radimo nista posebno
    bool isConnected = true;
    bool mTablesControllerConnected = true;
    bool gameControllerConnectedOrNull = true;

    void Start()
    {
        background.SetActive(false);
        panelConnecting.SetActive(false);

    }

    public void StartReconnectCoroutines()
    {
        StartCoroutine(PingServer());
        StartCoroutine(ReconnectLoop());
    }

    public void ReportNonetworkExternal(String sender)
    {
        Debug.Log("Non network reported by: " + sender);
        serverPing = false;
    }
    

    int i = 0;
    IEnumerator PingServer()
    {
        yield return new WaitForSeconds(5);
        while (true)
        {
   
            if (Scenes.currentScene == Scenes.SCENE_LOBBY)
            {
                GameObject canvasLogin = GameObject.FindGameObjectWithTag(Tags.CANVAS_LOGIN);
                if (canvasLogin != null && canvasLogin.activeSelf)
                {
                    Debug.Log("LOGIN SHOWN");
                    yield return new WaitForSeconds(3);
                    continue;
                }
            }

            if (HasToken() && Lobby.loadCount > 0)
            {
                String tableUuid = "";
                if (i%3 == 0)
                {
                    if(PlayerPreferences.GetCurrentTable() !=null && PlayerPreferences.GetCurrentTable().Uuid!=null &&  PlayerPreferences.GetCurrentTable().Uuid != "")
                    {
                        tableUuid = PlayerPreferences.GetCurrentTable().Uuid;
                    }
                }

                apiClient.PingServer(tableUuid, null, onPingSuccess, onPingError);

                if (apiClient.webSocketForPersonal!=null && apiClient.webSocketForPersonal.ws!=null && apiClient.webSocketForPersonal.ws.IsAlive == false)
                {
                    serverPing = false;
                }

                yield return new WaitForSeconds(5);
                i++;
            }
            
        }
    }

    private void onPingSuccess(string response)
    {

        this.serverPing = true;
   
    }

    private void onPingError(string error)
    {
        this.serverPing = false;

    }

    private bool HasToken()
    {
        if (PlayerPreferences.GetToken() != null && PlayerPreferences.GetToken() != "")
            return true;

        else
            return false;
    }

    private DateTime lastReconnectAttempt = DateTime.Today.AddYears(-1);

    IEnumerator ReconnectLoop()
    {
        yield return new WaitForSeconds(5);

        while (true)
        {
            bool canvasLoginShown = false;
            if (Scenes.currentScene == Scenes.SCENE_LOBBY)
            {
                GameObject canvasLogin = GameObject.FindGameObjectWithTag(Tags.CANVAS_LOGIN);
                if (canvasLogin != null && canvasLogin.activeSelf)
                {
                    canvasLoginShown = true;
                    if (HasToken())
                        PlayerPreferences.ClearToken();
                }
            }

            if (canvasLoginShown && serverPing)

            {
                HideReconnectPanel();
            }

            else if (HasToken())
            {

                if ((isConnected && !serverPing) )// || (!serverPing && panelConnecting.activeSelf == false))
                {
                    ShowReconnectPanel();
                    isConnected = false;
                    mTablesControllerConnected = false;
                    gameControllerConnectedOrNull = false;
                    //kill web sockets here or bellow
                }
                else if (!isConnected && mTablesControllerConnected && gameControllerConnectedOrNull)
                {
                    HideReconnectPanel();
                    isConnected = true;

                }


                if (!isConnected && (DateTime.Now - lastReconnectAttempt).TotalSeconds > 5)
                {
                    Debug.Log("TRUING RECONNECT");
                    lastReconnectAttempt = DateTime.Now;
                    TryReconnect();
                }
            }
            else
            {
                if (panelConnecting.activeSelf)
                {
                    HideReconnectPanel();
                }
            }

            yield return new WaitForSeconds(2);
        }
    }

    public MTablesController FindMTablesControlle()
    {
         return GameObject.FindGameObjectWithTag(Tags.M_TABLES_CONTROLLER).GetComponent<MTablesController>();
    }

    private void TryReconnect()
    {
        FindMTablesControlle().Reconnect();
        if (Scenes.currentScene == Scenes.SCENE_GAME)
        {
            GameObject goGameController2 = GameObject.FindGameObjectWithTag(Tags.GAME_CONTROLLER);
            if (goGameController2 != null)
            {
                GameController2 gameController2 = goGameController2.GetComponent<GameController2>();
                gameController2.Reconnect(true);
            }
        }
    }

    public void ReportMTableControllerConnected()
    {
        //ovaj je uvek aktivan, a game controller samo u svojoj sceni
        mTablesControllerConnected = true;
        if (Scenes.currentScene == Scenes.SCENE_LOBBY)
        {
            gameControllerConnectedOrNull = true;
        }

    }

    public void ReportGameControllerConnected()
    {

        gameControllerConnectedOrNull = true;

    }


    private void ShowReconnectPanel()
    {
        panelConnecting.SetActive(true);
        background.SetActive(true);
    }

    private void HideReconnectPanel()
    {
        panelConnecting.SetActive(false);
        background.SetActive(false);
    }


}
