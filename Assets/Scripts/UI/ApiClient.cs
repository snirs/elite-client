using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.SceneManagement;


public class ApiClient : ExecuteOnMainThread
{

    public static string BAD_REQUEST_MSG_PREFIX = "-brex-";

    //prvo mozda je handler null, onda nista nemoj da radis
    //ako je server posla -brex to je poruka koju hocemo da prikazemo.
    //ako je stiglo bilo sta drugo, prikazi default koji je definisan u metodama ispod
    public void InvokeCustomizedError(Action<String> onError, string serverMessage, string myDefaultMessage  )
    {
        if (onError == null) return;

        string messageForClient = myDefaultMessage;
        if (serverMessage!=null && serverMessage.ToLower().Contains(BAD_REQUEST_MSG_PREFIX))
        {
            messageForClient = serverMessage.Replace(BAD_REQUEST_MSG_PREFIX, "");
        }
        onError.Invoke(messageForClient);
    }



    public void GetActivePlayersCount(Action<ActivePlayers> onSuccess, Action<String> onError)
    {
        GameService.Instance.GetActivePlayersCount(this,
            (activePlayers) =>
            {
                Execute(() =>
                {
                    onSuccess(activePlayers);
                   
                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {

                    if (onError != null) onError.Invoke(error.Message);
                    Debug.LogError(error);
                });
            }

            );
    }


    public void SendChatMessage(string message, string tableUuid, Action<String> onError)
    {

        ChatMessageRequest chatMessageRequest = new ChatMessageRequest();
        chatMessageRequest.TableUuid = tableUuid;
        chatMessageRequest.message = message;

        GameService.Instance.SendChatMessage(this, chatMessageRequest, null,
            (error) =>
            {
                Execute(() =>
                {
                    InvokeCustomizedError(onError, error.Message, "Cannot send chat message");
                   
                });
            });

    }

    public void SendErrorReport(ErrorReport errorReport)
    {

        GameService.Instance.SendErrorReport(this, errorReport, null, null);
  
    }

    public void SendLogout(LoginRequest loginRequest)
    {

        GameService.Instance.SendLogout(this, loginRequest);

    }

    public void PingServer(string tableUuid, string gameUuid, Action<String> onSuccess, Action<String> onError)
    {
    
        GameService.Instance.Ping(this, new DefaultUserRequest(tableUuid, gameUuid),
            (stringResponse) =>
            {
                Execute(() =>
                {

                    onSuccess.Invoke(stringResponse.Value);

                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    onError.Invoke(error.Message);
                  
                });
            }

            );
    }

    




    public void PineappleDiscardCard(string tableUuid, int cardId, Action<TableGameActionResult> onSuccess, Action<String> onError)
    {
        CardDiscardRequest cardDiscardRequest = new CardDiscardRequest();
        cardDiscardRequest.TableUuid = tableUuid;
        cardDiscardRequest.CardId = cardId;

        GameService.Instance.DiscardCard(this, cardDiscardRequest,
        (actionResult) =>
        {
            Execute(() =>
            {
                onSuccess(actionResult);
            });
        }
            ,
           (error) =>
           {
               Execute(() =>
               {
                   InvokeCustomizedError(onError, error.Message, "Discard card error, please restart game");
               });
           }

            );
    }

    public void PayToPlayNext(string tableUuid, string gameUuid)
    {
        GameService.Instance.PayToPlay(this, new DefaultUserRequest(tableUuid, gameUuid),
            (actionResult) =>
            {
                Execute(() =>
                {

                  
                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    Debug.LogError(error);
                });
            }

            );
    }

    


    public void GetUserData(Action<User> onSuccess, Action<String> onError)
    {
        GameService.Instance.GetUserData(this,
            (user) =>
            {
                Execute(() =>
                {
                    onSuccess(user);

                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    InvokeCustomizedError(onError, error.Message, "Cannot connect to server");
                });
            }
        );
    }

    public void SendDoubleAllInRequest(DoubleAllInRequest request)
    {
        GameService.Instance.SendDoubleAllInDecision(this,request,null, null);
    }

    public void JoinGame(int seatNumber, decimal buyInValue, string tableUuid, string gameUuid, Action<TableGameActionResult> onSuccess, Action<String> onError)
    {

        GameService.Instance.JoinTableGame(this, new JoinGameRequest(seatNumber, buyInValue, tableUuid, gameUuid),
            (actionResult) =>
            {
                Execute(() =>
                {
                    
                    onSuccess(actionResult);
                   
                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    Debug.LogError("cannot join table game: " + error);
                    InvokeCustomizedError(onError, error.Message, "Cannot join table. Try again later");

                });
            }
        );
    }

    

    public void GetMyTables(Action<List<Table>> onSuccess, Action<String> onError)
    {

        GameService.Instance.GetMyTables(this,
            (list) =>
            {
                Execute(() =>
                {
                    onSuccess.Invoke(list);
                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    Debug.LogError("error");
                    onError.Invoke(error.Message);
                });
            }
        );
    }


    public void AddChips(decimal amount, string tableUuid, string gameUuid, Action<StringResponse> onSuccess, Action<String> onError)
    {

        JoinGameRequest addCoinsRequest = new JoinGameRequest(0, amount, tableUuid, null);
        GameService.Instance.AddChipsToTable(this, addCoinsRequest,
            (stringResponse) =>
            {
                Execute(() =>
                {
                    onSuccess(stringResponse);
             
                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    InvokeCustomizedError(onError, error.Message, "Cannot add chips");
                });
            }
        );
    }


    public void ReserveSeat(int seatNumber, string tableUuid, string gameUuid,  Action<TableGameActionResult> onSuccess, Action<String> onError)
    {

        GameService.Instance.ReserveSeat(this, new JoinGameRequest(seatNumber,0, tableUuid, gameUuid),
            (actionResult) =>
            {
                Execute(() =>
                {
                   
                    onSuccess(actionResult);
                   
                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    InvokeCustomizedError(onError, error.Message, "Cannot reserve seat");
                });
            }
        );
    }

    public void LeaveGame(string tableUuid, string gameUuid )
    {

        GameService.Instance.LeaveTableGame(this, new DefaultUserRequest(tableUuid, gameUuid),
            (actionResult) =>
            {
                Execute(() =>
                {

                });
            }
            ,
            null
        );
    }

    public void EntryCodeCheck(string tableUuid, string gameUuid, string entryCode, Action<EntryCodeWithLcUuid> onSuccess, Action<String> onError)
    {

        GameService.Instance.EntryCodeCheck(this, new JoinTableRequest(entryCode, tableUuid, gameUuid),
            (lcUuid) =>
            {
                Execute(() =>
                {
                    EntryCodeWithLcUuid eu = new EntryCodeWithLcUuid();
                    eu.entryCode = entryCode;
                    eu.lcUuid = lcUuid.Value;

                    onSuccess(eu);
                });
            },
            (error) =>
            {
                Execute(() =>
                {
                    Debug.LogError("entry code error: " + error);
                    InvokeCustomizedError(onError, error.Message, "Not allowed");
                });
            }
        );

    }


    public void JoinTable(string tableUuid, string gameUuid, string entryCode, Action<TableGameActionResult> onSuccess, Action<String> onError)
    {

        GameService.Instance.JoinTable(this, new JoinTableRequest(entryCode, tableUuid, gameUuid),
            (actionResult) =>
            {
                Execute(() =>
                {
                
                    onSuccess(actionResult);
                });
            },
            (error) =>
            {
                Execute(() =>
                {
                    Debug.LogError("cannot join table: " + error);
                    InvokeCustomizedError(onError, error.Message, "Cannot join table");
                });
            }
        );

    }




    public void GetTableStateForMTC(string tableUuid, string gameUuid, Action<TableGameActionResult> onSuccess, Action<String> onError)
    {

        GameService.Instance.GetTableStateForMTC(this, new DefaultUserRequest(tableUuid, gameUuid),
            (actionResult) =>
            {
                Execute(() =>
                {

                    onSuccess(actionResult);
                });
            },
            (error) =>
            {
                Execute(() =>
                {
                    Debug.LogError("cannot join table: " + error);
                    InvokeCustomizedError(onError, error.Message, "Cannot join table");
                });
            }
        );

    }


    public void GetBuyInValues(string tableUuid, string gameUuid, Action<BuyInValues> onSuccess, Action<String> onError)
    {

        GameService.Instance.GetTableBuyInValue(this, new DefaultUserRequest(tableUuid, gameUuid),
            (buyInValues) =>
            {
                Execute(() =>
                {

                    onSuccess(buyInValues);
                });
            },
            (error) =>
            {
                Execute(() =>
                {
                    InvokeCustomizedError(onError, error.Message, "Cannot fetch buy-in values from server");
                });
            }
        );

    }


    public void GetMyCards(string tableUuid, string gameUuid, Action<TableGameActionResult> onSuccess)
    {
        GameService.Instance.GetPlayerCards(this, new DefaultUserRequest(tableUuid, gameUuid),
            (actionResult) =>
            {
                Execute(() =>
                {
                    onSuccess(actionResult);

                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                   
                });
            }
        );
    }

    public WebSocketSubcriber<TableGameActionResult> webSocketForTableEvents;
    public WebSocketSubcriber<ChatMessage> webSocketForChat;
    public WebSocketSubcriber<TableGameActionResult> webSocketForPersonal;

    public void SubscribeToTableEvents(String channel, Action onConnectedAction, Action<TableGameActionResult> onReceivedMessage, Action<string> onError )
    {

        webSocketForTableEvents = GameService.Instance.SubscribeToTableGameEvents(channel,
            () =>
            {
                Execute(() =>
                {
                    onConnectedAction();

                });
            },
           (actionResult) =>
           {
               Execute(() =>
               {
                   onReceivedMessage(actionResult);

               });
           }
           ,
           (error) =>
           {
               Execute(() =>
               {
                   try
                   {
                       InvokeCustomizedError(onError, "web socket error" , "Cannot connect to server");
                   }
                   catch(Exception ex)
                   {
                       Debug.LogError("Cannot invoke customized error ex: " + ex.Message);
                   }
               });
           }
       );

    }

    public void SubscribeToChats(String channel, Text logText, Action<ChatMessage> onReceivedMessage, Action<String> onError)
    {

        webSocketForChat = GameService.Instance.SubscribeToChat(channel,
           (chatMessage) =>
           {
               Execute(() =>
               {
                   onReceivedMessage(chatMessage);

               });
           }
           ,
           (error) =>
           {
               Execute(() =>
               {
                   InvokeCustomizedError(onError, "web socket error", "Cannot connect to server");
               });
           }
       );

    }

    public void SubscribeToPersonal(String channel, Action onConnectedAction, Action<TableGameActionResult> onReceivedMessage, Action<String> onError)
    {

        webSocketForPersonal = GameService.Instance.SubscribeToPersonal(channel,

             () =>
             {
                 Execute(() =>
                 {
                     onConnectedAction();

                 });
             },
            (actionResult) =>
           {
               Execute(() =>
               {
                   onReceivedMessage(actionResult);

               });
           }
           ,
           (error) =>
           {
               Execute(() =>
               {
                   InvokeCustomizedError(onError, "web socket error", "Cannot connect to server");
               });
           }
       );

    }

    public void DisconnectWebSocket()
    {
        try
        {
            webSocketForTableEvents.Disconnect();
            webSocketForChat.Disconnect();
        }
        catch (Exception ex)
        {
            Debug.Log("Could not disconnect Web socket");
        }
    }


    public DateTime lastActionTime = DateTime.Now.AddDays(-1);

    public void PerformAction(UserAction userAction, Action<string> onSuccess, Action<String> onError)
    {

        lastActionTime = DateTime.Now;


        GameService.Instance.PerformTableGameAction(this, userAction,
            (actionResult) =>
            {
                Execute(() =>
                {
                    if (onSuccess != null)
                    {
                        onSuccess.Invoke("OK");
                    }
                    

                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    InvokeCustomizedError(onError, error.Message, "Cannot send user action to server");
                });
            }
        );
    }

    public void CreateNewUser(CreateNewUserRequest request, Action<StringResponse> onSuccess, Action<String> onError)
    {
        GameService.Instance.CreateNewUser(this, request,
            (stringResponse) =>
            {
                Execute(() =>
                {

                    onSuccess.Invoke(stringResponse);

                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    InvokeCustomizedError(onError, error.Message, "Cannot send user action to server");
                });
            }
        );
    }



}
