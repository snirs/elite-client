using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;


public class ApiTest : ExecuteOnMainThread
{



   // public InputField inputUsername;
   // public InputField inputPassword;
   // public InputField inputBetAmount;
   // public Dropdown cbActionType;
   // public InputField inputChannelName;
   // public TMPro.TMP_InputField log;
   // public string splitLine = "-------------------------------";


   // public void Start()
   // {
   //     Log("Start, loading saved local data");
   //     LocalData localdata = LocalData.getInstance();
   //     if (localdata.token!=null)
   //     {
   //         Log("token found: " + localdata.token);
   //     }
   // }
   // public void Login()
   // {
   //     Log(splitLine);

   //     Log("Calling Login");
   //     try
   //     {
   //         string username = inputUsername.text;
   //         string password = inputPassword.text;

   //         Token token = API.GetInstance().Authenticate(username, password, null);
   //         if (token != null && token.id != null)
   //         {

   //             LocalData.getInstance().userName = username;
   //             //VAZNO!!!!1 Postavljamo fb Token na null, da znamo da se ulogovao pomocu svog username-a i passworda
   //             LocalData.getInstance().fbAuthToken = null;
   //             LocalData.getInstance().token = token.id;
   //             LocalData.getInstance().save();

   //             String log = "logged user: " + LocalData.getInstance().userName + "\nfb login: " + (LocalData.getInstance().fbAuthToken != null) + "\nauth token: " + LocalData.getInstance().token;
   //             Log(log);

   //             //ASINHRONO, NAKON LOGOVANJA< POZIVAJU SE PODACI ZA USERA GDE STIZE I AVATAR, TO SE DESAVA POSLE DONJEG KODA!!!!
   //             GetUserData();

   //         }

   //     }
   //     catch (Exception ex)
   //     {
   //         LogError(ex);
   //     }
   // }



   // public void GetUserData()
   // {
   //     Log(splitLine);

   //     Log("Calling Get user data...");
   //     GameService.Instance.GetUser(this,
   //         (user) =>
   //         {
   //             Execute(() =>
   //             {

   //                 LocalData.getInstance().avatarId = user.AvatarId;
   //                 LocalData.getInstance().userId = user.Id;
   //                 LocalData.getInstance().save();
   //                 Log("User data received");
   //                 Log("user id: " + user.Id);
   //                 Log("first name: " + user.FirstName);
   //             });
   //         }
   //         ,
   //         (error) =>
   //         {
   //             Execute(() =>
   //             {
   //                 LogError(error);
   //             });
   //         }
   //     );
   // }


   // private void ProcessActionResult(TableGameActionResult actionResult)
   // {
   //     Log(splitLine);

   //     Log("Action result received, id: " + actionResult.Id + ", time: " + actionResult.Time);

   //     if (actionResult.GameResults == null)
   //         Log("Game results is null ");
   //     else
   //     {
   //         Log("Game results count: " + actionResult.GameResults.Count);
   //         foreach (GameResult gameResult in actionResult.GameResults)
   //         {
   //             Log(" Game Result type: " + gameResult.Type.ToString() + ", value: " + gameResult.Value);

   //         }
   //     }
   // }

   // //public void GetTableGameState()
   // //{
   // //    Log(splitLine);

   // //    Log("Calling Get Table Game State...");
   // //    GameService.Instance.GetTableGameState(this,
   // //        (tableGame) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("(HTTP) Table Game state received ");
   // //                Log(tableGame.ToString());
   // //            });
   // //        },
   // //        (error) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Get Table Game State error");
   // //                LogError(error);
   // //            });
   // //        }
   // //    );
   // //}

   // //public void JoinGame()
   // //{
   // //    Log(splitLine);

   // //    Log("Calling Join game...");
  
   // //    GameService.Instance.JoinTableGame(this, new JoinGameRequest(4,100),
   // //        (actionResult) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Join game response received");
   // //                ProcessActionResult(actionResult);

   // //            });
   // //        }
   // //        ,
   // //        (error) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Join game error");
   // //                LogError(error);
   // //            });
   // //        }
   // //    );
   // //}

   // //public void LeaveGame()
   // //{
   // //    Log(splitLine);

   // //    Log("Calling Leave game...");
    

   // //    GameService.Instance.LeaveTableGame(this,
   // //        (actionResult) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Leave game response received");
   // //                ProcessActionResult(actionResult);

   // //            });
   // //        }
   // //        ,
   // //        (error) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Join game error");
   // //                LogError(error);
   // //            });
   // //        }
   // //    );
   // //}

   // //public void GetMyCards()
   // //{
   // //    Log(splitLine);

   // //    Log("Calling Get My Card game...");
   // //   // UserAction userAction = new UserAction();

   // //    GameService.Instance.GetPlayerCards(this,
   // //        (actionResult) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Get My Cards response received");
   // //                ProcessActionResult(actionResult);

   // //            });
   // //        }
   // //        ,
   // //        (error) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Get My Cards error");
   // //                LogError(error);
   // //            });
   // //        }
   // //    );
   // //}

   // //public void PerformAction()
   // //{
   // //    Log(splitLine);

   // //    Log("Calling Perform Action ...");
   // //    UserAction userAction = new UserAction();
   // //    userAction.BetAmount = Int32.Parse(inputBetAmount.text);
   // //    userAction.CurrentRoundAction = (PlayerGameActionType) cbActionType.value;

   // //    GameService.Instance.PerformTableGameAction(this, userAction,
   // //        (actionResult) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Perform Action game response received");
   // //                ProcessActionResult(actionResult);

   // //            });
   // //        }
   // //        ,
   // //        (error) =>
   // //        {
   // //            Execute(() =>
   // //            {
   // //                Log("Perform Action error");
   // //                LogError(error);
   // //            });
   // //        }
   // //    );
   // //}


   //// WebSocketSubcriber<TableGameActionResult> webSocket;
   // //WebSocketSubcriber<TableGameActionResult> webSocket;

   // //public void Subscribe()
   // //{
   // //    Log(splitLine);

   // //    Log("Calling Subscribe ...");

   // //    string channelName= inputChannelName.text;
   // //    webSocket = GameService.Instance.SubscribeToTableGameEvents(channelName,
   // //       (actionResult) =>
   // //       {
   // //           Execute(() =>
   // //           {
   // //               Log(splitLine);
   // //               Log("(WebSocket) Table Event message received ");
   // //               ProcessActionResult(actionResult);

   // //           });
   // //       }
   // //       ,
   // //       (error) =>
   // //       {
   // //           Execute(() =>
   // //           {
   // //               Log("Perform Action error");
   // //               LogError(error);
   // //           });
   // //       }
   // //   );


   // //    //webSocket = GameService.Instance.SubscribeToTableGameEvents(channelName,
   // //    //    (tableGame) =>
   // //    //    {
   // //    //        Execute(() =>
   // //    //        {
   // //    //            Log(splitLine);
   // //    //            Log("(WebSocket) Table Event message received ");
   // //    //            Log(tableGame.ToString());

   // //    //        });
   // //    //    }
   // //    //    ,
   // //    //    (error) =>
   // //    //    {
   // //    //        Execute(() =>
   // //    //        {
   // //    //            Log("Perform Action error");
   // //    //            LogError(error);
   // //    //        });
   // //    //    }
   // //    //);
   // //}

   // //public void Disconnect()
   // //{
   // //    Log(splitLine);

   // //    Log("Disconnectiong Web socket...");

   // //    webSocket.Disconnect();
   // //}

    //public void Clear()
    //{
    //    log.text = "";
    //}

    //void LogError(Exception ex)
    //{
    //    Log("ERROR: " + ex.Message);
    //}

    //void Log(string message)
    //{
    //    log.text += message + Environment.NewLine;
    //}

}
