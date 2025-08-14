using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Newtonsoft.Json;


public class ApiDummy : ExecuteOnMainThread
{

    //public InputField inputUsername;
    //public InputField inputPassword;
    //public InputField inputBetAmount;
    //public InputField inputChannelName;
    //public InputField inputServerUrl;
    //public Text log;
    //public string splitLine = "-------------------------------";

    //public Button buttonRaise;
    //public Button buttonCall;
    //public Button buttonBet;
    //public Button buttonCheck;
    //public Button buttonFold;

    //public Text textMyCards;

    //public Text textCommunityCards;

    //public List<Card> myCards;

    //private String webSocketGameChannel = "/topic/table15/events";

    //public void Start()
    //{


    //    if (PlayerPrefs.HasKey("username"))
    //    {
    //        inputUsername.text = PlayerPrefs.GetString("username");
    //    }
    //    if (PlayerPrefs.HasKey("password"))
    //    {
    //        inputPassword.text = PlayerPrefs.GetString("password");
    //    }

    //    if (PlayerPrefs.HasKey("server"))
    //    {
    //        ApiSettings.serverUrl = PlayerPrefs.GetString("server");
    //    }




    //    Log("Start, loading saved local data");
    //    LocalData localdata = LocalData.getInstance();
    //    if (localdata.token != null)
    //    {
    //        Log("token found: " + localdata.token);
    //    }

    //    inputServerUrl.text = ApiSettings.serverUrl;

    //    DisableActionButtons();
    // //   Subscribe();
    //  //  StartCoroutine("CheckServer");
    //}


    //public void SetServerUrl()
    //{
    //    try
    //    {
    //        Disconnect();
    //    }
    //    catch (Exception ex) { }

    //    ApiSettings.serverUrl = inputServerUrl.text;
    //    PlayerPrefs.SetString("server", ApiSettings.serverUrl);
    //   // Subscribe();
    //}


    //IEnumerator CheckServer()
    //{

    //    //  if ((DateTime.Now - lastHandledActionResultTime).TotalSeconds < 3)
    //    //return;

    //    while (true)
    //    {
    //        GameService.Instance.GetTableGameState(this,
    //            (actionResult) =>
    //            {
    //                Execute(() =>
    //                {
    //                    Debug.Log("Periodic server check");

    //                    if (lastActionResult != null && CompareActionResults(actionResult, lastActionResult) == false)
    //                    {
    //                        Log("WEB SOCKET POZIV JE PROPUSTEN, SERVER IMA NOVO STANJE. NASTAVLJAMO");
    //                        ProcessActionResult(actionResult);
    //                        HandleServerMessage(actionResult);
    //                    }

    //                });
    //            }
    //            ,
    //            (error) =>
    //            {
    //                Execute(() =>
    //                {
    //                    Log("Perform Action error");
    //                    LogError(error);
    //                });
    //            }
    //        );

    //        yield return new WaitForSeconds(7);
    //    }
    //}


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

    //public void Disconnect()
    //{
    //    Log(splitLine);

    //    Log("Disconnectiong Web socket...");
    //    try
    //    {
    //        webSocket.Disconnect();
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //}


    //public void Login()
    //{
    //    Log(splitLine);

    //    Log("Calling Login");
    //    try
    //    {
    //        string username = inputUsername.text;
    //        string password = inputPassword.text;

    //        Token token = API.GetInstance().Authenticate(username, password, null);
    //        if (token != null && token.id != null)
    //        {

    //            Log("primio odgovor sa servera");

    //            LocalData.getInstance().userName = username;
    //            //VAZNO!!!!1 Postavljamo fb Token na null, da znamo da se ulogovao pomocu svog username-a i passworda
    //            LocalData.getInstance().fbAuthToken = null;
    //            LocalData.getInstance().token = token.id;

    //            Log("hocu da pozoem sav");
    //            LocalData.getInstance().save();

    //            Log("posle save");
    //            String log = "logged user: " + LocalData.getInstance().userName + "\nfb login: " + (LocalData.getInstance().fbAuthToken != null) + "\nauth token: " + LocalData.getInstance().token;
    //            Log(log);

    //            PlayerPrefs.SetString("username", username);
    //            PlayerPrefs.SetString("password", password);

    //            //ASINHRONO, NAKON LOGOVANJA< POZIVAJU SE PODACI ZA USERA GDE STIZE I AVATAR, TO SE DESAVA POSLE DONJEG KODA!!!!
    //            GetUserData();

    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        LogError(ex);
    //    }
    //}


    //public void GetUserData()
    //{
    //    Log(splitLine);

    //    Log("Calling Get user data...");
    //    GameService.Instance.GetUser(this,
    //        (user) =>
    //        {
    //            Execute(() =>
    //            {

    //                LocalData.getInstance().avatarId = user.AvatarId;
    //                LocalData.getInstance().userId = user.Id;
    //                LocalData.getInstance().uuid = user.Uuid;
    //                Log("trying to save local data");
    //                LocalData.getInstance().save();
    //                Log("User data received");
    //                Log("user id: " + user.Id);
    //                Log("user uuid: " + user.Uuid);
    //                Log("first name: " + user.FirstName);
    //            });
    //        }
    //        ,
    //        (error) =>
    //        {
    //            Execute(() =>
    //            {
    //                LogError(error);
    //            });
    //        }
    //    );
    //}


    //private void ProcessActionResult(TableGameActionResult actionResult)
    //{
    //    Log(splitLine);

    //    Log("Action result received, id: " + actionResult.Id + ", time: " + actionResult.Time);

    //    if (actionResult.GameResults == null)
    //        Log("Game results is null ");
    //    else
    //    {
    //        Log("Game results count: " + actionResult.GameResults.Count);
    //        foreach (GameResult gameResult in actionResult.GameResults)
    //        {
    //            String logText = "";
    //            if (gameResult.Type == GameResultType.PLAYER_DATA)
    //            {
    //                PlayerData playerData = JsonConvert.DeserializeObject<PlayerData>(gameResult.Value);
    //                logText = playerData.Login.ToUpper() + " " + playerData.IsActivePlayer.ToString().ToUpper() + " ";
    //            }

    //            logText += " Game Result type: " + gameResult.Type.ToString() + ", value: " + gameResult.Value;

    //            Log(logText);
                

    //        }
    //    }
    //}

    //public void GetTableGameState()
    //{
    //    Log(splitLine);

    //    Log("Calling Get Table Game State...");
    //    GameService.Instance.GetTableGameState(this,
    //        (tableGame) =>
    //        {
    //            Execute(() =>
    //            {
    //                Log("(HTTP) Table Game state received ");
    //                Log(tableGame.ToString());
    //            });
    //        },
    //        (error) =>
    //        {
    //            Execute(() =>
    //            {
    //                Log("Get Table Game State error");
    //                LogError(error);
    //            });
    //        }
    //    );
    //}

  //  public void JoinGame()
  //  {
  //      Log(splitLine);

  //      Log("Calling Join game...");
 
  //      GameService.Instance.JoinTableGame(this, new JoinGameRequest(4,100),
  //          (actionResult) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Join game response received");
  //                  ProcessActionResult(actionResult);


  //                  //try
  //                  //{
  //                  //    Disconnect();
  //                  //}
  //                  //catch (Exception ex) { }
  //                  foreach (GameResult gameResult in actionResult.GameResults)
  //                  {

  //                      if (gameResult.Type == GameResultType.GAME_CHANNEL)
  //                      {
  //                          webSocketGameChannel = gameResult.Value;
  //                          // Subscribe();
  //                          break;
  //                      }
  //                  }


  //              });
  //          }
  //          ,
  //          (error) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Join game error");
  //                  LogError(error);
  //              });
  //          }
  //      );
  //  }

  //  public void LeaveGame()
  //  {
  //      Log(splitLine);

  //      Log("Calling Leave game...");
  //      Disconnect();


  //      GameService.Instance.LeaveTableGame(this,
  //          (actionResult) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Leave game response received");
  //                  ProcessActionResult(actionResult);

  //              });
  //          }
  //          ,
  //          (error) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Leave game error");
  //                  LogError(error);
  //              });
  //          }
  //      );
  //  }


  //  public void DisableActionButtons()
  //  {
  //      buttonCall.interactable = false;
  //      buttonFold.interactable = false;
  //      buttonRaise.interactable = false;
  //      buttonBet.interactable = false;
  //      buttonCheck.interactable = false;
  //  }

  //  public void Reset()
  //  {
  //      GameService.Instance.Reset(this,
  //          (text) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Reset response: " + text.Value);


  //              });
  //          }
  //          ,
  //          (error) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Reset game error");
  //                  LogError(error);
  //              });
  //          }
  //      );
  //  }


  //  public void GetMyCards()
  //  {
  //      Log(splitLine);

  //      Log("Calling Get My Card game...");
  //      UserAction userAction = new UserAction();

  //      GameService.Instance.GetPlayerCards(this,
  //          (actionResult) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Get My Cards response received");
  //                  ProcessActionResult(actionResult);

  //                  myCards = new List<Card>();

  //                  textMyCards.text = "My cards: ";
  //                  foreach (GameResult gameResult in actionResult.GameResults)
  //                  {
  //                      if (gameResult.Type == GameResultType.PLAYER_CARD)
  //                      {

  //                          Card card = Card.getById(Int32.Parse(gameResult.Value));
  //                          myCards.Add(card);

  //                          textMyCards.text += ", " + card.ToString();


  //                      }
  //                  }



  //              });
  //          }
  //          ,
  //          (error) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Get My Cards error");
  //                  LogError(error);
  //              });
  //          }
  //      );
  //  }



  //  public void Call()
  //  {
  //      PerformAction(new UserAction(PlayerGameActionType.CALL));

  //  }

  //  public void Raise()
  //  {
  //      PerformAction(new UserAction(PlayerGameActionType.RAISE, 10));
  //  }

  //  public void Fold()
  //  {
  //      PerformAction(new UserAction(PlayerGameActionType.FOLD));
  //  }

  //  public void Check()
  //  {
  //      PerformAction(new UserAction(PlayerGameActionType.CHECK));
  //  }

  //  //public void Bet()
  //  //{
  //  //    PerformAction(new UserAction(PlayerGameActionType.BET));
  //  //}



  //  private void PerformAction(UserAction userAction)
  //  {
  //      Log(splitLine);

  //      Log("Calling Perform Action ...");


  //      GameService.Instance.PerformTableGameAction(this, userAction,
  //          (actionResult) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Perform Action game response received");
  //                  ProcessActionResult(actionResult);

  //              });
  //          }
  //          ,
  //          (error) =>
  //          {
  //              Execute(() =>
  //              {
  //                  Log("Perform Action error");
  //                  LogError(error);
  //              });
  //          }
  //      );
  //  }


  //  // WebSocketSubcriber<TableGameActionResult> webSocket;
  //  WebSocketSubcriber<TableGameActionResult> webSocket;

  //  public void Subscribe()
  //  {
  //      Log(splitLine);

  //      Log("Calling Subscribe ...");

  //      // string channelName = inputChannelName.text;
  //      webSocket = GameService.Instance.SubscribeToTableGameEvents(webSocketGameChannel,
  //         (actionResult) =>
  //         {
  //             Execute(() =>
  //             {
  //                 Log(splitLine);
  //                 Log("(WebSocket) Table Event message received ");
  //                 ProcessActionResult(actionResult);

  //                 HandleServerMessage(actionResult);

  //             });
  //         }
  //         ,
  //         (error) =>
  //         {
  //             Execute(() =>
  //             {
  //                 Log("Perform Action error");
  //                 LogError(error);
  //             });
  //         }
  //     );

  //  }

  ////  DateTime lastHandledActionResultTime = DateTime.Now.AddDays(-1);
  //  int lastActionResultCharCount = 0;
  //  TableGameActionResult lastActionResult;

  //  private Boolean CompareActionResults(TableGameActionResult ar1, TableGameActionResult ar2)
  //  {
  //      if (ar1.GameResults == null && ar2.GameResults != null)
  //          return false;
  //      if (ar1.GameResults != null && ar2.GameResults == null)
  //          return false;
  //      if (ar1.GameResults.Count != ar2.GameResults.Count)
  //          return false;

  //      for (int i  =0; i< ar1.GameResults.Count; i++)
  //      {
  //          var type = ar1.GameResults[i].Type;

  //          if (type == GameResultType.ACTIVE_PLAYER_TIME_LEFT)
  //              continue;

  //          if (ar1.GameResults[i].Type != ar2.GameResults[i].Type)
  //              return false;

  //          if (ar1.GameResults[i].Value != ar2.GameResults[i].Value)
  //              return false;
  //      }

  //      return true;
  //  }

  //  private void HandleServerMessage(TableGameActionResult actionResult)
  //  {

  //      if (lastActionResult != null && CompareActionResults(lastActionResult, actionResult) == true)
  //      {
  //          //OVO JE VEC OBRADJENO
  //          return;

  //      }
  //      lastActionResult = actionResult;

  //      // lastHandledActionResultTime = DateTime.Now;
  //      //lastActionResultHash = actionResult.GetHashCode();
  //      //lastActionResultCharCount = JsonSerializer. actionResult
  //      //lastAc

  //      TableGameStatus state = getGameStatus(actionResult);

  //      if (state == TableGameStatus.WAITING_FOR_PLAYERS)
  //      {
  //          if (myCards.Count > 0)
  //          {
  //              textMyCards.text = "My cards: ";
  //              textCommunityCards.text = "Community cards: ";
                
  //          }
  //      }

  //      GameResult signalForCards = GetGameResultByType(actionResult, GameResultType.SIGNAL_FOR_CARDS); //

  //      if (signalForCards != null && Boolean.Parse(signalForCards.Value) == true)
  //      {
  //          GetMyCards();
  //      }

  //      if (state == TableGameStatus.PREFLOP && (myCards == null || myCards.Count == 0))
  //      {
  //          GetMyCards();
  //      }

  //      if (state == TableGameStatus.PREFLOP || state == TableGameStatus.FLOP || state == TableGameStatus.RIVER || state == TableGameStatus.TURN)
  //      {


  //          GameResult gameResultCC = GetGameResultByType(actionResult, GameResultType.COMMUNITY_CARD);
  //          if (gameResultCC !=null)
  //          {
  //              myCards = new List<Card>();

  //              textCommunityCards.text = "Community cards: ";
  //              foreach (GameResult gameResult in actionResult.GameResults)
  //              {
  //                  if (gameResult.Type == GameResultType.COMMUNITY_CARD)
  //                  {

  //                      Card card = Card.getById(Int32.Parse(gameResult.Value));
  //                      textCommunityCards.text += ", " + card.ToString();


  //                  }
  //              }


  //          }

  //          List<PlayerData> players = GetPlayers(actionResult);
  //          PlayerData myPlayerData = FindMyPlayerData(players);
  //          if (myPlayerData.IsActivePlayer)
  //          {
  //              GameResult gameResult = GetGameResultByType( actionResult, GameResultType.ACTIVE_PLAYER_ACTIONS);
  //              String activeButtons = gameResult.Value;

  //              //BET
  //              if (activeButtons.Contains("BET")){
  //                  buttonBet.interactable = true;
  //              }
  //              else
  //              {
  //                  buttonBet.interactable = false;
  //              }

  //              //CALL
  //              if (activeButtons.Contains("CALL"))
  //              {
  //                  buttonCall.interactable = true;
  //              }
  //              else
  //              {
  //                  buttonCall.interactable = false;
  //              }

  //              //CHECK
  //              if (activeButtons.Contains("CHECK"))
  //              {
  //                  buttonCheck.interactable = true;
  //              }
  //              else
  //              {
  //                  buttonCheck.interactable = false;
  //              }

  //              //RAISE
  //              if (activeButtons.Contains("RAISE"))
  //              {
  //                  buttonRaise.interactable = true;
  //              }
  //              else
  //              {
  //                  buttonRaise.interactable = false;
  //              }

  //              //FOLD
  //              if (activeButtons.Contains("FOLD"))
  //              {
  //                  buttonFold.interactable = true;
  //              }
  //              else
  //              {
  //                  buttonFold.interactable = false;
  //              }


  //          }
  //          else
  //          {
  //              DisableActionButtons();
  //          }          

  //      }
  //  }


    



  //  #region ActionResultHelpers

    

  //  private TableGameStatus getGameStatus(TableGameActionResult actionResult)
  //  {
  //      foreach (GameResult gameResult in actionResult.GameResults)
  //      {
  //          if (gameResult.Type == GameResultType.GAME_STATE)
  //          {
  //              TableGameStatus myStatus;
  //              Enum.TryParse(gameResult.Value, out myStatus);
  //              return myStatus;
  //          }
  //      }
  //      return TableGameStatus.UNKNOWN;
        

  //  }

  //  private PlayerData FindMyPlayerData(List<PlayerData> players)
  //  {
  //      foreach (PlayerData playerData in players)
  //      {
  //          if (playerData.Uuid == LocalData.getInstance().uuid)
  //              return playerData;
  //      }
  //      return null;
  //  }

  //  private GameResult GetGameResultByType(TableGameActionResult actionResult, GameResultType type)
  //  {
  //      foreach (GameResult gameResult in actionResult.GameResults)
  //      {
  //          if (gameResult.Type == type)
  //          {
  //              return gameResult;
  //          }
  //      }
  //      return null;

  //  }

  //  private List<PlayerData> GetPlayers(TableGameActionResult actionResult)
  //  {

  //      List<PlayerData> players = new List<PlayerData>();
  //      foreach (GameResult gameResult in actionResult.GameResults)
  //      {
  //          if (gameResult.Type == GameResultType.PLAYER_DATA)
  //          {
  //              PlayerData playerData = JsonConvert.DeserializeObject<PlayerData>(gameResult.Value);
  //              players.Add(playerData);
  //          }
  //      }
  //      return players;
  //  }
    

  //  #endregion



}
