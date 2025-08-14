using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;
using System.Net.NetworkInformation;

public class MTablesController : MonoBehaviour
{

    public ApiClient apiClient;

    private string channelName = "/user/queue/personal";

    public Sprite[] allCards;

    public Text logText;

    public MTableIcon[] tableIcons;

   // public List<Table> myTables;

    public String uuid = "";


    public GameObject goPanelOverIcons;

    //public ReconnectController2 reconnectController2;

    public const string MY_ACTION_STATE_YOU_JOINED = "YOU_JOINED";
    public const string MY_ACTION_STATE_NEW_GAME = "NEW_GAME";
    public const string MY_ACTION_STATE_YOUR_TURN = "YOUR_TURN";
    public const string MY_ACTION_STATE_YOU_WON = "YOU_WON";
    public const string MY_ACTION_STATE_YOU_LEFT = "YOU_LEFT";
    public const string MY_ACTION_STATE_NEW_CARDS = "NEW_CARDS";
    public const string MY_ACTION_STATE_END_GAME = "END_GAME";
    public const string MY_ACTION_STATE_DOUBLE_ALL_IN_DIALOG = "DOUBLE_DIALOG";


    bool startFinished = false;
    public void Start()
    {

        this.uuid = System.Guid.NewGuid().ToString();

        goPanelOverIcons.SetActive(false);

        foreach (MTableIcon tableIcon in tableIcons)
        {
            tableIcon.SetController(this);
        }

        //treba lobi da ga pokrene
        // Reconnect();

        startFinished = true;
    }


    public void LogTables()
    {
        //Debug.Log("*****************************");
        //int i = 0;
        //foreach (MTableIcon tableIcon in tableIcons)
        //{
        //    Debug.Log(i + " state: " + tableIcon.state + ", table: " + (tableIcon.table == null ? "null" : tableIcon.table.Uuid));
        //    i++;
        //}

        //Debug.Log("*****************************");
    }


    public void DisableForPeriod()
    {
        StopCoroutine(DisableForPeriodInternal());
        StartCoroutine(DisableForPeriodInternal());
    }

    IEnumerator DisableForPeriodInternal()
    {
        goPanelOverIcons.SetActive(true);
        yield return new WaitForSeconds(0.8f);
        goPanelOverIcons.SetActive(false);
    }

    private void HandleServerMessage(TableGameActionResult actionResult)
    {
        // Debug.Log("PERSONAL message for table: " + actionResult.TableUuid );
        //if (actionResult.TableUuid == null || actionResult.TableUuid == "")
        //{
        //    Debug.LogError("HandleServerMessage table uuid is null in action result!!!!!");
        //}

        ReconnectController2 reconnectController2 =  GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2).GetComponent<ReconnectController2>();
        reconnectController2.ReportMTableControllerConnected();

        GameResult gameResult = GetGameResultByType(actionResult, GameResultType.MY_ACTION_STATE);
        if (gameResult != null)
        {
           // Debug.Log("PERSONAL MESSAGE: " + gameResult.Value);
            String value = gameResult.Value;
            if (value == MY_ACTION_STATE_YOU_JOINED) HandleTableJoined(actionResult);
            else if (value == MY_ACTION_STATE_NEW_GAME) HandleNewGame(actionResult);
            else if (value == MY_ACTION_STATE_YOUR_TURN) HandleYourTurn(actionResult);
            else if (value == MY_ACTION_STATE_YOU_WON) HandleYouWon(actionResult);
            else if (value == MY_ACTION_STATE_YOU_LEFT) HandleYouLeft(actionResult);
            else if (value == MY_ACTION_STATE_NEW_CARDS) StartCoroutine( HandleNewCards(actionResult));
            else if (value == MY_ACTION_STATE_END_GAME) HandleEndGame(actionResult);
            else if (value == MY_ACTION_STATE_DOUBLE_ALL_IN_DIALOG) HandleDoubleAllInDialog(actionResult);

        }

        LogTables();

    }

    private void HandleDoubleAllInDialog(TableGameActionResult actionResult)
    {
        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, true);

        if (tableIcon != null)
        {
            SetTableDataFromActionResult(actionResult, tableIcon);
            TableGameStatus state = GetGameStatus(actionResult);
            List<PlayerData> playersData = GetActivePlayersData(actionResult);
            PlayerData myPlayerData = FindMyPlayerActiveData(playersData);
            if (state == TableGameStatus.ALL_IN_DIALOG && myPlayerData!=null && myPlayerData.Action != PlayerGameActionType.FOLD && myPlayerData.HasAskedForDouble == false)
            {
                GameResult gameResultTimeLeft = GetGameResultByType(actionResult, GameResultType.GAME_STATE_TIME_LEFT);
                int serverValue = int.Parse(gameResultTimeLeft.Value);
                float remainingTimeInSeconds = serverValue / 1000f;
                float totalTimeInSeconds = PlayerCounterLoop.CLIENT_MAX_TIME;
                tableIcon.SetStatus(MTableState.COUNTER, null, remainingTimeInSeconds, totalTimeInSeconds);
            }
          

        }
    }

    void OnApplicationFocus(bool focus)
    {

   
        if (!startFinished)
            return;

        if (focus && HasToken())
        {
            Reconnect();
        }
        else
        {
            if (apiClient.webSocketForPersonal != null)
            {
                apiClient.webSocketForPersonal.Disconnect();
            }
        }

    }

    private bool HasToken()
    {
        // bool canvasLoginShown = false;
        if (Scenes.currentScene == Scenes.SCENE_LOBBY)
        {
            GameObject canvasLogin = GameObject.FindGameObjectWithTag(Tags.CANVAS_LOGIN);
            if (canvasLogin != null && canvasLogin.activeSelf)
            {
                return false;
            }
        }
        if (PlayerPreferences.GetToken() != null && PlayerPreferences.GetToken() != "")
            return true;

        else
            return false;

    }


    public void OnLogout()
    {

        foreach (MTableIcon tableIcon in tableIcons)
        {
            tableIcon.SetStatus(MTableState.EMPTY, null, 0,0);
        }
        try
        {
            if (apiClient.webSocketForPersonal != null)
                apiClient.webSocketForPersonal.Disconnect();
        }
        catch (Exception ex) { Debug.LogError("cannot disconnect chat: " + ex.Message); }
       
    }

    //ovo je kada pocinjemo igru, ili kada je ponovno uspostavljena konekcija
    //dovlacimo sve stolove sa server i za za svaki pokusavamo da utvrdimo tekuce stanje
    public void Reconnect()
    {
        
        if (HasToken())
        {
            //Debug.Log("RECONNECTING MUTLIPLE TABLES");
            lastGetMyTablesTime = DateTime.Now;
            apiClient.GetMyTables(OnGetMyTablesSuccess, OnGetMyTablesError);
            apiClient.SubscribeToPersonal(channelName, onConnectedAction,  HandleServerMessage, OnError);

            StopCoroutine(GetMyTablesLoop());
            StartCoroutine(GetMyTablesLoop());
        }
    }


    public DateTime lastGetMyTablesTime = DateTime.Now.AddDays(-2);

    //int loopCounter = 0;
    //IEnumerator GetMyTablesLoop()
    //{
    //    while (true)
    //    {

    //        yield return new WaitForSeconds(4);
    //        if ((DateTime.Now - lastGetMyTablesTime).TotalSeconds > 4)
    //        {
    //            lastGetMyTablesTime = DateTime.Now;

    //            Debug.Log("Zovem mtc loop za sve tabele");
    //            apiClient.GetMyTables(OnGetMyTablesSuccess, OnGetMyTablesError);

    //        }

    //        loopCounter++;

    //    }


    //}

    int loopCounter = 0;
    IEnumerator GetMyTablesLoop()
    {
        while (true)
        {

            yield return new WaitForSeconds(5);
            if ((DateTime.Now - lastGetMyTablesTime).TotalSeconds > 10)
            {
                lastGetMyTablesTime = DateTime.Now;

                if (loopCounter % 3 == 0)
                {
                    apiClient.GetMyTables(OnGetMyTablesSuccess, OnGetMyTablesError);
                }
                else
                {
                    apiClient.GetMyTables(OnGetMyTablesCheck, OnGetMyTablesError);
                }
            }

            loopCounter++;

        }


    }

    private void onConnectedAction()
    {
        try
        {
            ReconnectController2 reconnectController2 = GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2).GetComponent<ReconnectController2>();

            reconnectController2.ReportMTableControllerConnected();
        }
        catch (Exception ex) { }
    }

    private void Log(TableGameActionResult actionResult)
    {
        //Debug.Log("PERS MESSAGE: " + actionResult.TableName);
    }

    public void SetActiveIcon(MTableIcon activeIcon)
    {
        foreach (MTableIcon tableIcon in tableIcons)
        {
            if (tableIcon != activeIcon)
            {
                tableIcon.SetSelected(false);
            }
        }

        activeIcon.SetSelected(true);
    }

    public void SetActiveIconFromGameController(Table table)
    {
        MTableIcon tableIcon = FindTableIconForTableUuid(table.Uuid, true);
        if (tableIcon!=null)
        {
            tableIcon.SetTableAndGame(table);
            if (tableIcon.IsEmptyColor())
            {
                tableIcon.SetStatus(MTableState.NEW_GAME, null, 0, 0);
            }
                
            SetActiveIcon(tableIcon);
        }
    }

    //za lobby
    public void DeactivateAllIcons()
    {
        foreach (MTableIcon tableIcon in tableIcons)
        { 
            tableIcon.SetSelected(false);
            
        }
    }

  

    private void HandleEndGame(TableGameActionResult actionResult)
    {
        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, false);
        if (tableIcon != null)
        {
            tableIcon.SetStatus(MTableState.NEW_GAME, null, 0, 0);
        }
    }

    private IEnumerator HandleNewCards(TableGameActionResult actionResult)
    {
        //sacekaj pola sekunde mozda je dobio karte u glavnoj sceni
        yield return new WaitForSeconds(0.5f);

        TableGameStatus state = GetGameStatus(actionResult);
        List<PlayerData> playersData = GetActivePlayersData(actionResult);
        PlayerData myPlayerData = FindMyPlayerActiveData(playersData);

        MyCards myCards = PlayerCardsCache.GetMyCardsFromCache(actionResult, myPlayerData, state);

        if (myCards == null)
        {
            apiClient.GetMyCards(actionResult.TableUuid, actionResult.GameUuid, OnGetMyCardsSuccess);
        }
        else
        {
            StartCoroutine(SetMyCardsWithDelay(actionResult, myCards, true, 3f));

        }

        yield return null;
       
    }

    private void OnGetMyCardsSuccess(TableGameActionResult actionResult)
    {
        List<Card> cards = new List<Card>();// MyCards(actionResult.TableUuid, MyCardsOrigin.SIGNAL)

        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.PLAYER_CARD)
            {
                Card card = Card.getById(Int32.Parse(gameResult.Value));
                cards.Add(card);
            }
        }

        MyCards myCards = new MyCards(actionResult.TableUuid, actionResult.GameUuid, MyCardsOrigin.MTCONTROLLER_SIGNAL, cards);

        if (cards.Count >= 2)
        {
            TableGameStatus state = GetGameStatus(actionResult);
            List<PlayerData> playersData = GetActivePlayersData(actionResult);
            PlayerData myPlayerData = FindMyPlayerActiveData(playersData);

          
            PlayerCardsCache.AddToMyCards(actionResult, myPlayerData, myCards);

            StartCoroutine(SetMyCardsWithDelay(actionResult, myCards, true, 3.4f));
        }

        
    }

    private void OnGetMyCardsFromReenterSuccess(TableGameActionResult actionResult)
    {

        List<Card> cards = new List<Card>();// MyCards(actionResult.TableUuid, MyCardsOrigin.SIGNAL)

        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.PLAYER_CARD)
            {
                Card card = Card.getById(Int32.Parse(gameResult.Value));
                cards.Add(card);
            }
        }

        MyCards myCards = new MyCards(actionResult.TableUuid, actionResult.GameUuid, MyCardsOrigin.MTCONTROLLER_SIGNAL, cards);

        if (cards.Count >= 2)
        {
            TableGameStatus state = GetGameStatus(actionResult);
            List<PlayerData> playersData = GetActivePlayersData(actionResult);
            PlayerData myPlayerData = FindMyPlayerActiveData(playersData);


            PlayerCardsCache.AddToMyCards(actionResult, myPlayerData, myCards);

            // Debug.Log("CASE 2b  OK");
            StartCoroutine(SetMyCardsWithDelay(actionResult, myCards, false, 0.6f));
        }

      
    }



    IEnumerator SetMyCardsWithDelay(TableGameActionResult actionResult, MyCards myCards, bool fromSignal, float delay)
    {
        //ako je fromSignal i stnaje je StartGame to se onda animira na ekranu, sacekaj npr. 3 sekunde

        //if (fromSignal)
        //{
        //    TableGameStatus state = GetGameStatus(actionResult);
        //    if (state == TableGameStatus.START_GAME)
        //    {
        //        yield return new WaitForSeconds(3.4f);
        //    }

        //}

        yield return new WaitForSeconds(delay);

        //List<Card> cards = new List<Card>();// MyCards(actionResult.TableUuid, MyCardsOrigin.SIGNAL)

        //foreach (GameResult gameResult in actionResult.GameResults)
        //{
        //    if (gameResult.Type == GameResultType.PLAYER_CARD)
        //    {
        //        Card card = Card.getById(Int32.Parse(gameResult.Value));
        //        cards.Add(card);
        //    }
        //}

        //MyCards myCards = new MyCards(actionResult.TableUuid, actionResult.GameUuid, origin, cards);

        if (myCards.cards.Count >= 2)
        {
            //TableGameStatus state = GetGameStatus(actionResult);
            //List<PlayerData> playersData = GetActivePlayersData(actionResult);
            //PlayerData myPlayerData = FindMyPlayerActiveData(playersData);

            MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, false);
            if (tableIcon != null && tableIcon.table != null)
            {
                tableIcon.SetStatus(MTableState.CARDS, myCards.cards, 0, 0);
            }

           // PlayerCardsCache.AddToMyCards(actionResult, myPlayerData, myCards);
        }
        yield return null;
    }


    public void HideCounterOnLocalUserAction(String tableUuid)
    {
        MTableIcon tableIcon = FindTableIconForTableUuid(tableUuid, true);
        if (tableIcon != null)
        {
            tableIcon.SetStatus(MTableState.NO_COUNTER, null, 0, 0);
        }
    }

    private void HandleYouLeft(TableGameActionResult actionResult)
    {
        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, true);
        if (tableIcon != null)
        {
            tableIcon.SetStatus(MTableState.EMPTY, null, 0, 0);
        }
    }

    private void SetTableDataFromActionResult(TableGameActionResult actionResult, MTableIcon tableIcon)
    {
        Table table = Table.PartialFromActionResult(actionResult);
        tableIcon.SetTableAndGame(table);
    }


    private void HandleYouWon(TableGameActionResult actionResult)
    {
        StartCoroutine(SetWinnerWithDelay(actionResult, true));
    }

    IEnumerator SetWinnerWithDelay(TableGameActionResult actionResult, bool fromSignal)
    {
        if (fromSignal)
        {
          
             yield return new WaitForSeconds(2.4f);
        }

        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, false);
        if (tableIcon != null)
        {
            SetTableDataFromActionResult(actionResult, tableIcon);
            tableIcon.SetStatus(MTableState.WINNER, null, 0, 0);
        }
        yield return null;

    }

    private void HandleYourTurn(TableGameActionResult actionResult)
    {

       // Debug.Log("YOUR TURN, TABLE: " + actionResult.TableUuid);
        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, false);
        if (tableIcon != null)
        {

            TableGameStatus state = GetGameStatus(actionResult);
            if (state == TableGameStatus.START_GAME
                || state == TableGameStatus.PREFLOP
                || state == TableGameStatus.FLOP
                 || state == TableGameStatus.TURN
                 || state == TableGameStatus.RIVER)

            {

                GameResult grStartTime = GetGameResultByType(actionResult, GameResultType.GAME_STATE_START_TIME);
                GameResult grTimeLeft = GetGameResultByType(actionResult, GameResultType.GAME_STATE_TIME_LEFT);
                GameResult grActiveTimeLeft = GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_TIME_LEFT);
                GameResult grTotalPlayerMoveTime = GetGameResultByType(actionResult, GameResultType.TOTAL_PLAYER_MOVE_TIME);

                //Debug.Log("counter signal");
                //Debug.Log("GAME_STATE_START_TIME: " + (grStartTime == null ? "null" : grStartTime.Value));
                //Debug.Log("GAME_STATE_TIME_LEFT: " + (grTimeLeft == null ? "null" : grTimeLeft.Value));
                //Debug.Log("ACTIVE_PLAYER_TIME_LEFT: " + (grActiveTimeLeft == null ? "null" : grActiveTimeLeft.Value));
                //Debug.Log("TOTAL_PLAYER_MOVE_TIME: " + (grTotalPlayerMoveTime == null ? "null" : grTotalPlayerMoveTime.Value));



                //  Debug.Log("left time: " + (grTimeLeft == null ? "null" : grTimeLeft.Value));
                // Debug.Log("total move time: " + (totalPlayerMoveTime == null ? "null" : totalPlayerMoveTime.Value));


                if (grActiveTimeLeft != null && grTotalPlayerMoveTime != null)
                {

                    int serverValue = int.Parse(grActiveTimeLeft.Value);
                    float remainingTimeInSeconds = serverValue / 1000f;
                    float totalTimeInSeconds = int.Parse(grTotalPlayerMoveTime.Value) / 1000f;

                    SetTableDataFromActionResult(actionResult, tableIcon);
                    tableIcon.SetStatus(MTableState.COUNTER, null, remainingTimeInSeconds, totalTimeInSeconds);

                    //ako je ovo stiglo za sto koji nije trenutno aktivan, opali auto akciju ako je ima
                    Table activeTable = PlayerPreferences.GetCurrentTable();

                    //ako je u lobiju ili na drugom stolu
                    if (activeTable == null || activeTable.Uuid != actionResult.TableUuid)
                    {
                        //ako nije isti sto, bet kontroller je i dalje tu pa ga iskoristi za poziv
                        List<PlayerData> playersData = GetActivePlayersData(actionResult);
                        PlayerData myPlayerData = FindMyPlayerActiveData(playersData);
                        if (myPlayerData != null && myPlayerData.IsActivePlayer)
                        {
                            
                            BetButtonsController.CheckPerformAutoAction(actionResult, myPlayerData, false, null, apiClient, this);
                        }
                    }
                    
                }

            }
        }
    }

    private void HandleNewGame(TableGameActionResult actionResult)
    {
        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, true);
        if (tableIcon != null)
        {

            SetTableDataFromActionResult(actionResult, tableIcon);

//            Debug.Log("mtcontroler: " + this.uuid + " setting new game to icon: " + tableIcon.gameObject.name + ", which is in state: " + tableIcon.isSelected);
            tableIcon.SetStatus(MTableState.NEW_GAME, null, 0, 0);

            
        }
    }

    private void HandleTableJoined(TableGameActionResult actionResult)
    {
        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, true);

      //  Debug.Log("mtcontroler: " + this.uuid + " setting new game to icon: " + tableIcon.gameObject.name + ", uuid: " + tableIcon.uuid +  " which is in state: " + tableIcon.isSelected);

        if (tableIcon != null)
        {
            SetTableDataFromActionResult(actionResult, tableIcon);
            tableIcon.SetStatus(MTableState.NEW_GAME, null, 0, 0);
        }

    }

    private void OnGetMyTablesError(string error)
    {
        Debug.LogError("cannot fetch my tables: " + error);
    }

    private void OnGetMyTablesCheck(List<Table> list)
    {
      //  myTables = list;

       // IGOR OVDE!!!!

        ////ako neka ikona nije u stanju empty, a njen table uuid se ne nalazi u mojoj novoj listi, stavi je na empty
        //foreach (MTableIcon tableIcon in tableIcons)
        //{
        //    if (tableIcon.state != MTableState.EMPTY)
        //    {
        //        if (tableIcon.table != null && TablesContainUuid(list, tableIcon.table.Uuid) == false)
        //        {
        //            tableIcon.SetStatus(MTableState.EMPTY, null, 0, 0);
        //        }

        //    }
        //}


        //ako neka ikona nije u stanju empty, a njen table uuid se ne nalazi u mojoj novoj listi, stavi je na empty
        foreach (MTableIcon tableIcon in tableIcons)
        {
    
            if (tableIcon.table == null || TablesContainUuid(list, tableIcon.table.Uuid) == false)
            {
                tableIcon.SetStatus(MTableState.EMPTY, null, 0, 0);
            }

        }



    }

    //desava se na samom pocetku, kada udjemo u igru
    //ovo je za rekonekt, kada je bio prekid pa hocemo da vidimo sa servera sta se desava
    private void OnGetMyTablesSuccess(List<Table> list)
    {
      //  myTables = list;

        ClearUnusedIcons(list);

        foreach (Table table in list)
        {
            try
            {
                if (Scenes.currentScene == Scenes.SCENE_GAME && PlayerPreferences.GetCurrentTable().Uuid == table.Uuid)
                {
                    continue;
                }
            }
            catch (Exception ex) { }

            apiClient.GetTableStateForMTC(table.Uuid, null, OnGetTableStateFromServer, OnError);
        }
    }

    public void VerifyActiveFromGameController(String gcTableUuid)
    {
        
        //game controller nam javlja da je njegov sto aktivan, ako ga nemamo u listi resetuj sve
        //if (myTables == null)
        //{
        //    Debug.Log("VerifyActiveFromGameController Reconnect 0: " + gcTableUuid);
        //    Reconnect();
        //    return;
        //}
        //bool tableFound = false;
        //foreach (Table table in myTables)
        //{
        //    if (table.Uuid == gcTableUuid)
        //    {
        //        tableFound = true;
        //        break;
        //    }
        //}
        //if (!tableFound)
        //{
        //    Debug.Log("VerifyActiveFromGameController Reconnect 1: " + gcTableUuid);
        //    Reconnect();
        //    return;
        //}

        //vidi da li je sa ikonom sve u redu
        bool iconFound = false;
        MTableIcon gcTableIcon = null;
        foreach (MTableIcon tableIcon in tableIcons)
        {

            if (tableIcon.table!=null && tableIcon.table.Uuid == gcTableUuid)
            {
                iconFound = true;
                gcTableIcon = tableIcon;
                break;

            }
        }

        if (!iconFound)
        {
            Debug.Log("VerifyActiveFromGameController Reconnect 2");
            Reconnect();
            return;
        }

        if (gcTableIcon!=null && gcTableIcon.IsEmptyColor())
        {
            Debug.Log("VerifyActiveFromGameController Reconnect 3");
            Reconnect();
            return;
        }

    }

    private void ClearUnusedIcons(List<Table> list)
    {
        //ako neka ikona nije u stanju empty, a njen table uuid se ne nalazi u mojoj novoj listi, stavi je na empty
        foreach (MTableIcon tableIcon in tableIcons)
        {
          //  if (tableIcon.state != MTableState.EMPTY )
           // {
                if (tableIcon.table ==null || TablesContainUuid(list, tableIcon.table.Uuid) == false)
                {
                    tableIcon.SetStatus(MTableState.EMPTY, null, 0,0);
                }

           // }
        }


        //IGOR ZAKOMENTARISAO 8 JAN
      //  foreach (Table table in list)
      //  {
            //MTableIcon tableIcon = FindTableIconForTableUuid(table.Uuid, true);

            //if (tableIcon.table.Uuid != table.U)
            //tableIcon.SetTableAndGame(table);
            //tableIcon.SetStatus(MTableState.NEW_GAME, null, 0, 0);

     //   }

    }

    //ako vec neka ikona, ima ovaj uuid, vrati tu, da ne menja mesto
    //ako nema vrati prvu slobodnu
    //ako su sve zauzete, onda je neka greska, imamo 5 aktivnih stolova, ili neki nismo na vreme oslobodili
    private MTableIcon FindTableIconForTableUuid(String tableUuid, bool returnEmpty)
    {

        if (tableUuid == null || tableUuid  == "")
        {
            Debug.LogError("TABLE UUID IS NULL");

        }

       //Debug.Log("Finding table icon for tableUuid: " + tableUuid);

        int i = 0;
        if (tableUuid != null && tableUuid != "")
        {
            foreach (MTableIcon tableIcon in tableIcons)
            {
                String iconTableUuid = "";
                if (tableIcon.table != null)
                {
                    iconTableUuid = tableIcon.table.Uuid;
                }

                //  Debug.Log("Testing icon " + i + ", table uuid : " + iconTableUuid);
                if (tableIcon.table != null && tableIcon.table.Uuid == tableUuid)
                {//
                 //                Debug.Log("found icon at position " + i);
                    return tableIcon;
                }
                i++;
            }

        }

        if (returnEmpty == false)
            return null;

      //  Debug.Log("Didnt find icon, fetching first empty");
        //vrati prvu slobodnu
        i = 0;
        foreach (MTableIcon tableIcon in tableIcons)
        {
          //  Debug.Log("icon " + i + " state is: " + tableIcon.state);
            if (tableIcon.state == MTableState.EMPTY || tableIcon.table == null)
            {
              //  Debug.Log("found first  empty icon at position: " + i);
                return tableIcon;

            }
        }

        //ovo ne sme da se desi
        // Debug.LogError("5 active tables!!!!!");
        return null;// tableIcons[0];

    }


    private Boolean TablesContainUuid(List<Table> list, String uuid)
    {
        foreach(Table table in list)
        {
            if (table.Uuid == uuid) return true;
        }

        return false;

    }

   


    private void OnError(string error)
    {
        Debug.LogError("PERSONAL Web socket errror: " + error);
        ReconnectController2 reconnectController2 = GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2).GetComponent<ReconnectController2>();
        reconnectController2.ReportNonetworkExternal("MTablesController.OnError");

    }

    private GameResult GetGameResultByType(TableGameActionResult actionResult, GameResultType type)
    {
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == type)
            {
                return gameResult;
            }
        }
        return null;

    }

    public TableGameStatus GetGameStatus(TableGameActionResult actionResult)
    {
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.GAME_STATE)
            {
                TableGameStatus myStatus;
                Enum.TryParse(gameResult.Value, out myStatus);
                return myStatus;
            }
        }
        return TableGameStatus.UNKNOWN;

    }




    public Boolean IsMyMove(TableGameActionResult actionResult, PlayerData myPlayerData)
    {


        GameResult activeActionsGameResult = GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_ACTIONS);

        if (myPlayerData!=null && myPlayerData.IsActivePlayer && activeActionsGameResult!=null && activeActionsGameResult.Value != "")
        {
            return true;
        }

        return false;
    }

    //samo aktivni plejeri
    public List<PlayerData> GetActivePlayersData(TableGameActionResult actionResult)
    {

        List<PlayerData> players = new List<PlayerData>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.PLAYER_DATA)
            {
                PlayerData playerData = JsonConvert.DeserializeObject<PlayerData>(gameResult.Value);
                players.Add(playerData);
            }
        }
        return players;
    }

    //interesuje nas samo ako igra igru
    public PlayerData FindMyPlayerActiveData(List<PlayerData> playersData)
    {

        string currentUserLogin = PlayerPreferences.GetUser().Login;

        foreach (PlayerData playerData in playersData)
        {
            if (playerData.Login == currentUserLogin)
            {

                return playerData;
            }
        }

        return null;
    }

    //stiglo detaljno stanje stola sa servera,
    //ovo se desava prilikom prve konekcije ili prilikom rekonekta
    private void OnGetTableStateFromServer(TableGameActionResult actionResult)
    {

        TableGameStatus state = GetGameStatus(actionResult);
        List<PlayerData> playersData = GetActivePlayersData(actionResult);
        PlayerData myPlayerData = FindMyPlayerActiveData(playersData);

        //if (myPlayerData == null)
        //    return;

        //nadji ikonu
        MTableIcon tableIcon = FindTableIconForTableUuid(actionResult.TableUuid, true);
        if (tableIcon == null)
            return;

        SetTableDataFromActionResult(actionResult, tableIcon);

        //ako nema zelenu pozadinu, postavi joj zelenu pozadinu sa imenom igre
        if (tableIcon.IsEmptyColor())
            tableIcon.SetStatus(MTableState.NEW_GAME, null, 0, 0);

        //prvo ako je stanje END_GAME ili WAITING_FOR_PLAYERS new radi nista
        if (state == TableGameStatus.END_GAME
            || state == TableGameStatus.WAITING_FOR_PLAYERS
            || state == TableGameStatus.UNKNOWN)
        {
          //  Debug.Log("CASE 1 ");
            return;

        }

        //ako nisam novi igrac ili onaj bez para
        if (myPlayerData!=null && myPlayerData.Role != PlayerGameRole.NEW_PLAYER && myPlayerData.Role != PlayerGameRole.NO_FUNDS)
        {
            //zatrazi moje karte
            if (state != TableGameStatus.WAITING_FOR_PLAYERS)
            {

                bool shouldFetchCardsFromServer = true;


                MyCards myCards = PlayerCardsCache.GetMyCardsFromCache(actionResult, myPlayerData, state);

                if (myCards != null)
                {
                    shouldFetchCardsFromServer = false;
                }

                //ovde napravi samo ako nije vec u toj igri
                if (Scenes.currentScene == Scenes.SCENE_GAME)
                {
                    if (PlayerPreferences.GetCurrentTable() != null)
                    {
                        String currentTableUuid = PlayerPreferences.GetCurrentTable().Uuid;
                        if (currentTableUuid != null && currentTableUuid != actionResult.TableUuid)
                        {

                            if (myCards != null)
                            {
                                //  Debug.Log("SETTING CARDS FOR ACTIVE TABLE ON TABLE REJOINED ");
                                SetCardsForActiveTable(currentTableUuid, tableIcon, myCards.cards);

                            }

                        }

                    }
                }

                // Debug.Log("CASE 2 OK ");
                if (shouldFetchCardsFromServer)
                {
                    apiClient.GetMyCards(actionResult.TableUuid, null, OnGetMyCardsFromReenterSuccess);
                }
            }

            //ako sam ja na potezu napravi timer
            if ((state == TableGameStatus.START_GAME
                    || state == TableGameStatus.PREFLOP
                    || state == TableGameStatus.FLOP
                     || state == TableGameStatus.TURN
                     || state == TableGameStatus.RIVER)
                 && IsMyMove(actionResult, myPlayerData))

            {
                GameResult gameResultTimeLeft = GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_TIME_LEFT);
                GameResult totalPlayerMoveTime = GetGameResultByType(actionResult, GameResultType.TOTAL_PLAYER_MOVE_TIME);
                if (gameResultTimeLeft != null && totalPlayerMoveTime != null)
                {
                    // Debug.Log("CASE 3  OK ");
                    int serverValue = int.Parse(gameResultTimeLeft.Value);
                    float remainingTimeInSeconds = serverValue / 1000f;
                    float totalTimeInSeconds = int.Parse(totalPlayerMoveTime.Value) / 1000f;

                    //   SetTableDataFromActionResult(actionResult, tableIcon);
                    tableIcon.SetStatus(MTableState.COUNTER, null, remainingTimeInSeconds, totalTimeInSeconds);

                }
            }

            if (state == TableGameStatus.ALL_IN_DIALOG && myPlayerData.Action!= PlayerGameActionType.FOLD && myPlayerData.HasAskedForDouble == false)
            {
                GameResult gameResultTimeLeft = GetGameResultByType(actionResult, GameResultType.GAME_STATE_TIME_LEFT);                    
                int serverValue = int.Parse(gameResultTimeLeft.Value);
                float remainingTimeInSeconds = serverValue / 1000f;
                float totalTimeInSeconds = PlayerCounterLoop.CLIENT_MAX_TIME;
                tableIcon.SetStatus(MTableState.COUNTER, null, remainingTimeInSeconds, totalTimeInSeconds);

            }

            //ako sam winner prikazi glow odmah
            if (state == TableGameStatus.SHOW_WINNERS)
            {
                bool iAmWinner = false;
                List<PotWinners> allPotWinners = GetWinnersGameResults(actionResult);
                foreach (PotWinners potWinners in allPotWinners)
                {
                    foreach (UuidWithHand uuidWithHand in potWinners.WinnersUuidWithHand)
                    {
                        if (uuidWithHand.Uuid == PlayerPreferences.GetUser().Uuid)
                        {
                            iAmWinner = true;
                            break;
                        }
                    }
                    if (iAmWinner) break;

                }

                if (iAmWinner)
                {
                    //  Debug.Log("CASE 4 ");
                    tableIcon.SetStatus(MTableState.WINNER, null, 0, 0);
                }
            }
        }

    }

    public void SetCardsFromGameControllerSignal(String tableUuid, List<Card> cards)
    {
        
       // Debug.Log("SETTING CARDS FROM GAME CONTROLLER SIGNAL");
        MTableIcon tableIcon = FindTableIconForTableUuid(tableUuid, false);
        if (tableIcon != null)
        {
            SetCardsForActiveTable(tableUuid, tableIcon, cards);
        }
    }

    private void SetCardsForActiveTable(String tableUuid, MTableIcon tableIcon, List<Card> cards)
    {
        if (cards == null || cards.Count == 0)
        {
            tableIcon.HideCards();
        }
        else
        {
            tableIcon.SetStatus(MTableState.CARDS, cards, 0, 0);
        }
    }

    public List<PotWinners> GetWinnersGameResults(TableGameActionResult actionResult)
    {

        List<PotWinners> allPotsWinners = new List<PotWinners>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.WINNER)
            {
                PotWinners potWinners = JsonConvert.DeserializeObject<PotWinners>(gameResult.Value);
                allPotsWinners.Add(potWinners);
            }
        }
        return allPotsWinners;
    }

}
