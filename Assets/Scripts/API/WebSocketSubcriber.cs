using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using StompHelper;
using WebSocketSharp;
using System;

// https://github.com/sta/websocket-sharp/pull/22 zasto dodajemo token kao cookieu Handshake
// https://github.com/huhuhong/websocket-csharp-net-stomp-client
// https://github.com/sta/websocket-sharp/issues/224 kako da proverimo konekcoju u unitiju!!!!

public class WebSocketSubcriber<R>
{
    private String channelName;
    private Action<R> onMessageAction;
    private Action<Exception> onErrorAction;
    private Action onConnectedAction;

    public WebSocket ws;
    StompMessageSerializer serializer = new StompMessageSerializer();

    public WebSocketSubcriber(String channelName, Action onConnectedAction, Action<R> onMessageAction, Action<Exception> onErrorAction)
    {

        this.channelName = channelName;
        this.onMessageAction = onMessageAction;
        this.onErrorAction = onErrorAction;
        this.onConnectedAction = onConnectedAction;

        Init();

    }

    public void Disconnect()
    {
        LogStomp("Trying to disconnect");
        ws.Close();
        //ws.
        
    }

    private void Init()
    {

        ws = new WebSocket(ApiSettings.getWebSocketPath());

        ws.OnOpen += ws_OnOpen;
        ws.OnMessage += ws_OnMessage;
        ws.OnClose += ws_OnClose;
        ws.OnError += ws_OnError;

        ws.SetCookie(new WebSocketSharp.Net.Cookie("Bearer", PlayerPreferences.GetToken()));
        ws.Connect();

    }

    private void ws_OnOpen(object sender, EventArgs e)
    {
        LogStomp(" ws_OnOpen says: " + e.ToString());
        ConnectStomp();
    }

    private void ConnectStomp()
    {
        var connect = new StompMessage(StompFrame.CONNECT);
        connect["accept-version"] = "1.2";
        connect["host"] = "";
        connect.Headers.Add("id_token",  PlayerPreferences.GetToken());
        // first number Zero mean client not able to send Heartbeat, 
        //Second number mean Server will sending heartbeat to client instead
        connect["heart-beat"] = "0,10000";
        ws.Send(serializer.Serialize(connect));
        
    }

    void ws_OnMessage(object sender, MessageEventArgs e)
    {
  
      
        StompMessage msg = serializer.Deserialize(e.Data);

        
        if (msg.Command == StompFrame.CONNECTED)
        {
            LogStomp(e.Data);
            LogStomp("STOMP CONNECTED");
            if (onConnectedAction != null) onConnectedAction.Invoke();
            SubscribeStomp();
        }
        else if (msg.Command == StompFrame.MESSAGE)
        {
            LogStomp(e.Data);
            try
            {
                if (typeof(R) == typeof(String) || typeof(R) == typeof(string))
                {

                    R response = (R)Convert.ChangeType(msg.Body, typeof(R));
                    onMessageAction.Invoke(response);
                }
                
                else
                {
                    R response = JsonConvert.DeserializeObject<R>(msg.Body);
                    onMessageAction.Invoke(response);
                }
            }
            catch (Exception ex)
            {
                if (onErrorAction != null)
                {
                    onErrorAction.Invoke(ex);
                }
            }

        }
    }

    private void ws_OnClose(object sender, CloseEventArgs e)
    {
       
    }

    private void LogStomp(string data)
    {

    }


    private void SubscribeStomp()
    {
        var sub = new StompMessage(StompFrame.SUBSCRIBE);
        //unique Key per subscription
        sub["id"] = "sub-0";
        sub["destination"] = channelName;
        ws.Send(serializer.Serialize(sub));

    }

    private void ws_OnError(object sender, ErrorEventArgs e)
    {
        try
        {
            LogStomp(DateTime.Now.ToString() + " ws_OnError says: " + e.Message.ToString() + (e.Exception == null ? " " : ", inner exception: " + e.Exception.Message));
        }
        catch (Exception ex)
        { }
        if (onErrorAction!=null) onErrorAction.Invoke(e.Exception);

    }



}
