using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Newtonsoft.Json;
using UnityEngine.SceneManagement;
using System.Net.NetworkInformation;

public class GameController2 : MonoBehaviour
{
    public ApiClient apiClient;

    public static object Lock = new object();

    public bool disconnectWebSocketOnFocusLost = false;

    private TableObjects to;
    private TableCommon tc;
   
    public JoinTableSequence joinTableSequence;
    public PlayerCounterLoop playerCounterLoop;
    public InfoMessageLoop infoMessageLoop;
    public PlayerActionSequence playerActionSequence;
    public DisplayGameDataSequence displayGameData;
    public BetButtonsController betButtonController;
    public PlayersChangeHandler playersChangeHandler;

    public TransitionToStartGame transitionToStartGame;//desava se na pocetku stanja Preflop
    public TransitionToPreflop transitionToPreflop;
    public TransitionToFlop transitionToFlop;
    public TransitionToTurn transitionToTurn;
    public TransitionToRiver transitionToRiver;
    public TransitionToShowndown transitionToShowndown;
    public TransitionToShowWinners transitionToShowWinners;
    public TransitionToShowWinnersLate transitionToShowWinnersLate;
    public TransitionToShowWinnersTwice transitionToShowWinnersTwice;
    public TransitionToShowWinnersTwiceLate transitionToShowWinnersTwiceLate;
    public TransitionToEndGame transitionToEndGame;

    private ReconnectController2 reconnectController2;

    public GameObject dialogError;
    public Text textErrorMessage;

    public TableSizeHandler tableSizeHandler;

    public GameObject resetButton;

    public ChatController chatController;

    public GameObject menuPanel;

    public Pot pot;
    public ClearTable clearTable;

    public DialogYesNo dialogYesNo;

    public DialogPineappleDiscardCard dialogPineappleDiscardCard;

    public DialogOnceOrTwice dialogOnceOrTwice;

    public Boolean gameInitiated = false;
    public bool criticalError = false;

    public GameObject dialogBuyInGo;
    public Button buttonBuyIn;
    public Slider buyInSlider;
    public Text buyInSliderMin;
    public Text buyInSliderMax;
    public Text buyInSliderBalance;
    public GameObject sliderPanel;
    public GameObject returningPanel;
    public Text returningPlayerText;
    public Text buyInText;
    public Button buttonShowAddChipsDialog;
    public GameObject dialogAddChips;
    public Button buttonAddChips;
    public Slider addChipsSlider;
    public Text addChipsSliderMin;
    public Text addChipsSliderMax;
    public Text addChipsSliderBalance;
    public GameObject addChipsSliderPanel;
    public GameObject addChipsDisabledMessagePanel;
    public Text addChipsText;

    public JackpotController jackpotController;

    public Button menuButtonLeave;
    public Button menuButtonSitOut;

    private PlayerData myPlayerGLobal = null;

    private decimal userBalanceTemp = 0;

    //sluzi za rekonekciju  na WebSockete prilikom gubitka fokusa aplikacije
    private bool startFinished = false;
    private bool hasEnoughBuyInFunds;

    private string channelNameTableEvents = "/topic/tables/{tableUuid}/events";
    private string channelNameChat = "/topic/tables/{tableUuid}/chat";


    private Queue<String> playerActionsQueue = new Queue<string>(16); //cuvamo uuid svih akcija, da ne bi neki okinuli dva puta
    private int queueSize = 1000;

    private GameObject canvasMultiple;
    public MTablesController mTablesController;

    private int canvasMultipleSortOrder = 2;

    private void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        
        joinTableSequence = gameObject.GetComponent<JoinTableSequence>();
        playerCounterLoop = gameObject.GetComponent<PlayerCounterLoop>();
        clearTable = gameObject.GetComponent<ClearTable>();

        infoMessageLoop = gameObject.GetComponent<InfoMessageLoop>();
        playerActionSequence = gameObject.GetComponent<PlayerActionSequence>();
        displayGameData = gameObject.GetComponent<DisplayGameDataSequence>();
        betButtonController = gameObject.GetComponent<BetButtonsController>();
        pot = gameObject.GetComponent<Pot>();

        transitionToStartGame = gameObject.GetComponent<TransitionToStartGame>();
        transitionToPreflop = gameObject.GetComponent<TransitionToPreflop>();
        transitionToFlop = gameObject.GetComponent<TransitionToFlop>();
        transitionToTurn = gameObject.GetComponent<TransitionToTurn>();
        transitionToRiver = gameObject.GetComponent<TransitionToRiver>();
        transitionToShowndown = gameObject.GetComponent<TransitionToShowndown>();
        transitionToShowWinners = gameObject.GetComponent<TransitionToShowWinners>();
        transitionToShowWinnersLate = gameObject.GetComponent<TransitionToShowWinnersLate>();


        transitionToShowWinnersTwice = gameObject.GetComponent<TransitionToShowWinnersTwice>();
        transitionToShowWinnersTwiceLate = gameObject.GetComponent<TransitionToShowWinnersTwiceLate>();

        transitionToEndGame = GetComponent<TransitionToEndGame>();

        reconnectController2 = GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2).GetComponent<ReconnectController2>();

        tableSizeHandler = GetComponent<TableSizeHandler>();

        playersChangeHandler = gameObject.GetComponent<PlayersChangeHandler>();

        buttonShowAddChipsDialog.interactable = false;

        Screen.sleepTimeout = 60;

    }


    void SetTableSize()
    {
        Table currentTable = PlayerPreferences.GetCurrentTable();
        if (currentTable != null && currentTable.MaxPlayers == 9)
        {
            tableSizeHandler.Set(9);
        }
        else if (currentTable != null && currentTable.MaxPlayers == 6)
        {
            tableSizeHandler.Set(6);
        }
        else
        {
            tableSizeHandler.Set(5);
        }

    }

    void Start()
    {

        Scenes.currentScene = Scenes.SCENE_GAME;


        SetTableSize();


        //resetuj sve objeket za pocetak
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            tableSeat.Set(TableSeatState.NO_PLAYER, null);
           
        }

        betButtonController.InactivateAllBetButtons();

        SubscribeToWebSockets();

        Debug.Log("START");

        apiClient.JoinTable(getTableUuid(), null, getTableEntryCode(), OnJoinTable, OnJoinTableError);

        startFinished = true;

        canvasMultiple = GameObject.FindGameObjectsWithTag("CanvasMultiple")[0];

        canvasMultiple.GetComponent<Canvas>().sortingOrder = canvasMultipleSortOrder;

        canvasMultiple.SetActive(true);

        mTablesController = canvasMultiple.GetComponentsInChildren<MTablesController>()[0];


    }

    private void OnJoinTableError(string error)
    {
        //evo je samo ako je promenjena sifra stola
        if (error == "Not allowed")
        {
            clearTable.Perform();
            HandleError(error);
        }
    }

    private DateTime stateDate = DateTime.Now;

   
    #region "Core game flow"

    //poruka koja stize preko Web socketa. Ako stizu po redu prikazujemo animacije. Ako preskocimo neku onda menjamo logiku
    private void HandleServerMessage(TableGameActionResult actionResult)
    {
        lock (Lock)
        {

            try
            {

                //ako je zakljucan sto i promenjen je lcUUID izadji u meni scenu
                if (actionResult.TableLocked)
                {
                    String currentLcUuid = PlayerPreferences.GetLockedUuidForTableUUID(actionResult.TableUuid);
                    if (currentLcUuid == null) currentLcUuid = "";
                    if (actionResult.LockedChangeUuid != null && actionResult.LockedChangeUuid != currentLcUuid)
                    {
                        //izadji u lobi!!!!!
                        TryDisconnectWebSockets();
                        HideMenu();
                        PlayerPreferences.SetCurrentTable(null);
                        SceneManager.LoadScene(Scenes.SCENE_LOBBY);
                    }
                }

                reconnectController2.ReportGameControllerConnected();

                if (IsCurrentActiveTable(actionResult.TableUuid) == false)
                {
                    //promenio se sto
                    return;
                }

                if (criticalError && !gameInitiated)
                {
                    HandleError("Cannot access server");
                    Debug.LogError("Cannot process server message due to critical error or game not initialized");
                    return;
                }

                GameResult gameResultGameStateCounter = tc.GetGameResultByType(actionResult, GameResultType.GAME_STATE_COUNTER);
                TableGameStatus state = tc.GetGameStatus(actionResult);


                if (to.lastGameState != state)
                {
                    // Debug.Log("PRELAZIM IZ " + to.lastGameState + " U " + state + ", trajanje: " + (DateTime.Now - this.stateDate).TotalMilliseconds);
                    this.stateDate = DateTime.Now;


                }

                int gameStateCounter = Int32.Parse(gameResultGameStateCounter.Value);

                 

                //check for server rest

                if (gameStateCounter <= to.lastGameStateCounter)
                {

                    if (gameStateCounter == 1)
                    {
                        //desio se reset
                        to.currentTableGameUuid = actionResult.TableUuid;
                        TableGameStatus stateReset = tc.GetGameStatus(actionResult);
                        List<PlayerData> playersDataReset = tc.GetPlayersData(actionResult);
                        List<PlayerData> noFundsPlayersDataReset = tc.GetNoFundsPlayersData(actionResult);
                        PlayerData myPlayerDataReset = tc.FindMyPlayerData(playersDataReset, noFundsPlayersDataReset);
                        StopAllCoroutinesInAllAscripts();
                        clearTable.Perform();
                        dialogAddChips.SetActive(false);
                        displayGameData.Perform(this, stateReset, actionResult, playersDataReset, myPlayerDataReset, false);
                        HandleChatAndMenuState();
                        return;
                    }

                    //Debug.Log("Game state counter error. Last game state couunter: " + to.lastGameStateCounter + ", received coutner: " + gameStateCounter);
                    return;
                }

                //skupi podatke iz stanja
                to.currentTableGameUuid = actionResult.TableUuid;

                List<PlayerData> playersData = tc.GetPlayersData(actionResult);
                List<PlayerData> noFundsPlayersData = tc.GetNoFundsPlayersData(actionResult);
                PlayerData myPlayerData = tc.FindMyPlayerData(playersData, noFundsPlayersData);

                if (myPlayerData != null)
                {
                    mTablesController.VerifyActiveFromGameController(actionResult.TableUuid);
                }

                myPlayerGLobal = myPlayerData;

                if (gameStateCounter == (to.lastGameStateCounter + 1))
                {
                    //desired case, we are receiving messages on time
                    PerformStateTransition(state, actionResult, playersData, myPlayerData);

                    to.lastGameState = state;
                    to.lastGameStateCounter = Int32.Parse(gameResultGameStateCounter.Value);
                    to.lastActionResult = actionResult;
                }
                else
                {
                    //nesto nije dobro, prikazi ponovo stanje igre, ta metoda ce na kraju povecati countera
                    Debug.LogError("Game state change omitted, last game state couunter: " + to.lastGameStateCounter + ", received coutner: " + gameStateCounter + ", caling displayState"); ;
                    StopAllCoroutinesInAllAscripts();
                    dialogAddChips.SetActive(false);
                    clearTable.Perform();
                    displayGameData.Perform(this, state, actionResult, playersData, myPlayerData, false);
                    HandleChatAndMenuState();
                }

            }
            catch (Exception ex)
            {
                Debug.LogError("Error in HandleServerMessage: " + ex.Message);
                ErrorReport errorReport = new ErrorReport( "Error in HandleServerMessage: " + ex.Message, ex.StackTrace);
                apiClient.SendErrorReport(errorReport);
            }


        }


    }


    private void PerformStateTransition(TableGameStatus newState, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        //signal for cards, no other info
        GameResult signalForCards = tc.GetGameResultByType(actionResult, GameResultType.SIGNAL_FOR_CARDS); //
        if (myPlayerData != null && myPlayerData.Role != PlayerGameRole.NO_FUNDS && signalForCards != null && Boolean.Parse(signalForCards.Value) == true)
        {
            apiClient.GetMyCards(getTableUuid(), null, OnGetMyCardsFromSignal);
        }

        GameResult secondCommunityCard = tc.GetGameResultByType(actionResult, GameResultType.SECOND_COMMUNITY_CARD);
   
        //ako je bila neka akcija igraca prikazi je
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.PreviousActivePlayer && playerData.Action != PlayerGameActionType.NOT_DEFINED)
            {
                //ako se vec nalazi u queue, ignorisi je
                if (playerData.ActionUuid!=null && playerData.ActionUuid != "" && playerActionsQueue.Contains(playerData.ActionUuid)   && playerData.Action!=PlayerGameActionType.FOLD)
                {
                   // Debug.Log("DUPLA AKCIJA " + playerData.Action +  " PRESKACEM");
                    continue;
                }

                if (playerData.ActionUuid != null && playerData.ActionUuid != "")
                {
                    playerActionsQueue.Enqueue(playerData.ActionUuid);
                }

                if (playerActionsQueue.Count > queueSize)
                {
                    playerActionsQueue.Dequeue();
                }


                playerActionSequence.Perform(newState, playerData, playersData, myPlayerData);
            }
        }

        //proveri da li treba da odbaci kartu za pineapple
         MyCards myCards = PlayerCardsCache.GetMyCardsFromCache(actionResult, myPlayerData, newState);

        if (myPlayerData != null && myPlayerData.Role != PlayerGameRole.NO_FUNDS && newState == TableGameStatus.FLOP && isPineapple(actionResult) && myCards != null && myCards.cards != null && myCards.cards.Count == 3)
        {
            if (myPlayerData.IsActivePlayer && dialogPineappleDiscardCard.gameObject.activeSelf == false)
            {
                GameResult gameResult = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_ACTIONS);
                string playerActions = "no game result";
                if (gameResult != null)
                {
                    playerActions = gameResult.Value;
                }


                dialogPineappleDiscardCard.Show(actionResult, myPlayerData, newState, delegate () { OnDialogPineappleCardDiscarded(); });

            }
        }

        //proveri da li treba da se zatvori Pineapple dijalog
        if (dialogPineappleDiscardCard.gameObject.activeSelf == true)
        {
            if (newState != TableGameStatus.FLOP && isPineapple(actionResult) && (myPlayerData == null || myPlayerData.IsActivePlayer == false))
            {
                dialogPineappleDiscardCard.Hide();
            }
            else if (newState == TableGameStatus.WAITING_FOR_PLAYERS || newState == TableGameStatus.SHOWDOWN || newState == TableGameStatus.SHOW_WINNERS || newState== TableGameStatus.END_GAME)
            {
                //u principu treba za sva stanja koja nisu flop!!!!
                dialogPineappleDiscardCard.Hide();
            }
        }


        if (dialogAddChips.activeSelf)
        {
            //ako mu je otvoren dialog a doslo je do promene stanja
            SetAddChipsDialogValues(false);
        }

        PlayerData myPlayerLeftTemp = tc.FindMyPlayerData(tc.GetLeftPlayersData(actionResult), null);
        SetShowAddChipsButtonState(newState, myPlayerData, myPlayerLeftTemp);

        //odbaci kartu za ostale igrace
        if (isPineapple(actionResult) && (newState == TableGameStatus.FLOP || newState == TableGameStatus.TURN || newState == TableGameStatus.RIVER || newState == TableGameStatus.SHOWDOWN || newState == TableGameStatus.SHOW_WINNERS))
        {
            foreach (PlayerData playerData in playersData)
            {
                if (playerData != myPlayerData && playerData.HasDiscardedCard)
                {
                    TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);
                    int nrHiddenCardsShown = tableSeat.GetNrHiddenCardsShown();
                    if (nrHiddenCardsShown == 3)
                    {
                        tableSeat.DiscardThirdHiddenCardForPineapple();
                    }

                }
            }
        }


        foreach (PlayerData newPlayer in tc.GetNewPlayersData(actionResult))
        {

            User currentUser = PlayerPreferences.GetUser();
            tc.ShowNewPlayer(newPlayer);

            //ako je novi player myPlayer skloni sit here
            if (newPlayer.Login == currentUser.Login)
            {

                foreach (TableSeat tableSeat in to.tableSeats)
                {
                    if (tableSeat.state == TableSeatState.SIT_HERE || tableSeat.imageSitHereGo.activeSelf == true)
                    {
                        tableSeat.Set(TableSeatState.NO_PLAYER, null);
                    }
                }
            }
        }

        //proveri da li je dijalog Wait prikazan a ja sam u igri koja je pocela
        if ((newState == TableGameStatus.START_GAME || newState == TableGameStatus.PREFLOP) && dialogYesNo.gameObject.activeSelf && myPlayerData != null)
        {
            dialogYesNo.ClosePanel();
        }

        if (dialogOnceOrTwice.gameObject.activeSelf && newState != TableGameStatus.ALL_IN_DIALOG)
        {
            dialogOnceOrTwice.Hide();
        }

        //proveri da li je usao i izasao
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            if (tableSeat.state == TableSeatState.NEW_PLAYER)
            {
                String playerLogin = tableSeat.playerData.Login;
                bool myPlayerTableSeat = false;

                User currentUser = PlayerPreferences.GetUser();

                if (playerLogin == currentUser.Login)
                {
                    myPlayerTableSeat = true;
                }

                bool found = false;
                foreach (PlayerData newPlayer in tc.GetNewPlayersData(actionResult))
                {
                    if (newPlayer.Login == playerLogin)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {

                    //izbaci novog igraca i oslobodi mesto
                    if (myPlayerData != null)
                    {
                        //    Debug.Log("CASE NO PLAYER 1 !!!!");
                        tableSeat.Set(TableSeatState.NO_PLAYER, null);
                    }
                    else
                    {

                        //slucaj kada nije kliknuo na BuyIn dijalog na vreme
                        if (myPlayerTableSeat && dialogBuyInGo.activeSelf == true)
                        {
                            tableSeat.Set(TableSeatState.SIT_HERE, null);
                            dialogBuyInGo.SetActive(false);

                            foreach (TableSeat tableSeat2 in to.tableSeats)
                            {
                                if (tableSeat2.state == TableSeatState.NO_PLAYER)
                                {
                                    tableSeat2.Set(TableSeatState.SIT_HERE, null);
                                }
                            }
                            return;
                        }


                        PlayerData myPlayerNewPlayer = tc.FindMyPlayerData(tc.GetNewPlayersData(actionResult), null);
                        PlayerData myPlayerLeft = tc.FindMyPlayerData(tc.GetLeftPlayersData(actionResult), null);


                        if (myPlayerNewPlayer != null || myPlayerLeft != null)
                        {

                            tableSeat.Set(TableSeatState.NO_PLAYER, null);
                        }
                        else
                        {
                            tableSeat.Set(TableSeatState.SIT_HERE, null);
                        }
                    }

                }

            }

        }

        foreach (PlayerData leftPlayerData in tc.GetLeftPlayersData(actionResult))
        {
            TableSeat tableSeatLeft = tc.FindPlayerTableSeat(leftPlayerData, playersData);

            if (tableSeatLeft.state != TableSeatState.PLAYER_LEFT)
            {
                if (tableSeatLeft.playerData == null)
                {
                    tableSeatLeft.playerData = leftPlayerData;
                  
                }
                tableSeatLeft.Set(TableSeatState.PLAYER_LEFT, tableSeatLeft.playerData);
            }
        }

        //prikazi igrace bez para
        foreach (PlayerData noFundsPlayerData in tc.GetNoFundsPlayersData(actionResult))
        {
            TableSeat tableSeatLeft = tc.FindPlayerTableSeat(noFundsPlayerData, playersData);

            if (tableSeatLeft.state != TableSeatState.NO_FUNDS_PLAYER)
            {
                //Debug.Log("Stigao player no data, stanje: " + newState + "playerData login: " + noFundsPlayerData.Login + ", avatar id: " + noFundsPlayerData.AvatarId);
                tableSeatLeft.Set(TableSeatState.NO_FUNDS_PLAYER, noFundsPlayerData);
            }
        }


        //ako je mesto zauzeto u igri, a tog igraca nema nigde medju podacima, obrisi to mesto -> stavi NoPlayer
        {
            foreach (TableSeat tableSeat in to.tableSeats)
            {
                if (tableSeat.state != TableSeatState.SIT_HERE && tableSeat.state != TableSeatState.NO_PLAYER)
                {
                    if (tableSeat.playerData == null)
                    {
                        tableSeat.Set(TableSeatState.NO_PLAYER, null);
                    }
                    else
                    {
                        bool found = false;
                        foreach (PlayerData playerData in playersData)
                        {
                            if (playerData.Login == tableSeat.playerData.Login)
                            {
                                found = true;
                                break;
                            }
                        }
                        if (!found)
                        {
                            foreach (PlayerData playerData in tc.GetNewPlayersData(actionResult))
                            {
                                if (playerData.Login == tableSeat.playerData.Login)
                                {
                                    found = true;
                                    break;
                                }
                            }
                        }

                        if (!found)
                        {
                            foreach (PlayerData playerData in tc.GetLeftPlayersData(actionResult))
                            {
                                if (playerData.Login == tableSeat.playerData.Login)
                                {
                                    found = true;
                                    break;
                                }
                            }
                        }
                        if (!found)
                        {
                            foreach (PlayerData playerData in tc.GetNoFundsPlayersData(actionResult))
                            {
                                if (playerData.Login == tableSeat.playerData.Login)
                                {
                                    found = true;
                                    break;
                                }
                            }
                        }

                        if (!found)
                        {
                            tableSeat.Set(TableSeatState.NO_PLAYER, null);
                        }

                    }
                }
            }

        }

        //update loops
        playersChangeHandler.Perform(newState, actionResult, playersData, myPlayerData);
        playerCounterLoop.Perform(newState, actionResult, playersData);
        infoMessageLoop.Perform(newState, actionResult, playersData, myPlayerData);

        //Handle button values
        betButtonController.Perform(this, newState, actionResult, playersData, myPlayerData);

        //handle players Change (join, leave, inactive)
        if (newState != to.lastGameState)
        {
            switch (newState)
            {

                case TableGameStatus.WAITING_FOR_PLAYERS:
                    //nista se ne desava ovde
                    break;
                case TableGameStatus.START_GAME:
                    //prikazi nove igrace koji su se mozda ukljucili u igru
                    transitionToStartGame.Perform(this, newState, actionResult, playersData, myPlayerData);

                    // transitionToPreflop.Perform(newState, actionResult, playersData, myPlayerData, myCards);
                    break;
                case TableGameStatus.PREFLOP:
                    //prikazi nove igrace koji su se mozda ukljucili u igru
                    transitionToPreflop.Perform(newState, actionResult, playersData, myPlayerData);
                    break;
                case TableGameStatus.FLOP:
                    //pokupi uloge i prikazi tri community karte
                    transitionToFlop.Perform(newState, actionResult, playersData, myPlayerData);
                    break;
                case TableGameStatus.TURN:
                    //pokupi uloge i prikazi tri community karte
                    transitionToTurn.Perform(newState, actionResult, playersData, myPlayerData);
                    break;
                case TableGameStatus.RIVER:
                    //pokupi uloge i prikazi tri community karte
                    transitionToRiver.Perform(newState, actionResult, playersData, myPlayerData);
                    break;
                case TableGameStatus.SHOWDOWN:
                    transitionToShowndown.Perform(actionResult, playersData, myPlayerData);
                    break;
                case TableGameStatus.SHOW_WINNERS:
                    transitionToShowWinners.Perform(newState, actionResult, playersData, myPlayerData);
                    break;
                case TableGameStatus.END_GAME:
                    transitionToEndGame.Perform(newState, actionResult, playersData, myPlayerData);
                    break;
                case TableGameStatus.ALL_IN_DIALOG:
                    foreach (PlayerData playerData in playersData)
                    {
                        if (myPlayerData!=null && playerData.Action!= PlayerGameActionType.FOLD && playerData == myPlayerData && playerData.HasAskedForDouble == false)
                        {
                            dialogOnceOrTwice.Show(actionResult, PlayerPreferences.GetCurrentTable().Uuid);
                            break;
                        }
                    }
                    break;
            }
        }

        HandleChatAndMenuState();

    }

    #endregion

    #region "Helpers"

    public void HandleError(String errorMessage)
    {
        if (errorMessage.ToLower().Contains("connect"))
            return;
        textErrorMessage.text = errorMessage;
        dialogError.SetActive(true);
    }

    public void HideErrorDialog()
    {
        dialogError.SetActive(false);
    }


    void HandleChatAndMenuState()
    {

        TableSeat myPlayerSeat = tc.GetTableSeatByPlayerUuid(PlayerPreferences.GetUser().Uuid);
        if (myPlayerSeat == null)
        {
            chatController.SetSendMessageState(false);
        }
        else
        {
            chatController.SetSendMessageState(true);
        }


        if (myPlayerSeat == null || myPlayerSeat.textPlayerLeftGo.activeSelf)
        {
            menuButtonLeave.interactable = false;
            menuButtonSitOut.interactable = false;
        }
        else
        {
            menuButtonLeave.interactable = true;
            menuButtonSitOut.interactable = true;
        }
    }

    public void SendChatMessage(string message, Action<String> onError)
    {
        apiClient.SendChatMessage(message, getTableUuid(), HandleError);
    }

    private String GetChannelNameForTableEvents()
    {
        return this.channelNameTableEvents.Replace("{tableUuid}", getTableUuid());
    }

    private String GetChannelNameForChat()
    {
        return this.channelNameChat.Replace("{tableUuid}", getTableUuid());
    }

    private String getTableUuid()
    {
        return PlayerPreferences.GetCurrentTable().Uuid;
    }

    private String getTableEntryCode()
    {
        return PlayerPreferences.GetEntryCodeForTableUUID(getTableUuid());
    }

    void SubscribeToWebSockets()
    {
        apiClient.SubscribeToTableEvents(GetChannelNameForTableEvents(), OnWebSocketConnected, HandleServerMessage, null);
        apiClient.SubscribeToChats(GetChannelNameForChat(), chatController.textUserChat, chatController.OnChatMessageRecived, null);
    }

    void OnWebSocketConnected()
    {
         reconnectController2.ReportGameControllerConnected();
    }

    void OnApplicationFocus(bool focus)
    {

        //prilikom starta nemoj da ulazis ovde!!!
        if (!startFinished)
            return;

        if (disconnectWebSocketOnFocusLost == false)
            return;


        if (focus)
        {
            Reconnect(true);
        }
        else
        {
            apiClient.DisconnectWebSocket();
        }

    }


    public void ForceClearChatClouds()
    {
        //hide chat clouds
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            try
            {
                tableSeat.chatCloud.ForceHide();
            }
            catch (Exception ex) { }
        }
    }

    public void Reconnect(bool reconnectMTables)
    {

        if (reconnectMTables) mTablesController.Reconnect();

        //prijavi se na web socket ponovo
        SubscribeToWebSockets();
        //apiClient.Subscribe(getTableChannelName(), HandleServerMessage, OnSubscribeError);

        //dohvati podatke sa servera
        apiClient.JoinTable(getTableUuid(), null, getTableEntryCode(), OnResume, OnReconnectError);

    }

    private void OnReconnectError(string error)
    {
        Debug.Log("Inside on reconnect error!");
        //ovo je smao za slucaj kada se promeni sifra stola
        if (error == "Not allowed")
        {
            clearTable.Perform();
            HandleError(error);
        }
    }

    void OnResume(TableGameActionResult actionResult)
    {
        lock (Lock)
        {

            try
            {
                // Debug.Log("On resume, state: ");
                //ovde proveri i state coutner ako je isto stanje nista ne radi

                List<PlayerData> playersData = tc.GetPlayersData(actionResult);
                List<PlayerData> noFundsPlayersData = tc.GetNoFundsPlayersData(actionResult);
                PlayerData myPlayer = tc.FindMyPlayerData(playersData, noFundsPlayersData);
                TableGameStatus state = tc.GetGameStatus(actionResult);

                //igor dodao  15 jan
                GameResult gameResultGameStateCounter = tc.GetGameResultByType(actionResult, GameResultType.GAME_STATE_COUNTER);
                to.lastGameStateCounter = Int32.Parse(gameResultGameStateCounter.Value);

                ForceClearChatClouds();

                if (to.tableSeats.Length != actionResult.MaxPlayers)
                {
                    SetTableSize();
                }

                if (myPlayer != null)
                {
                    mTablesController.SetActiveIconFromGameController(PlayerPreferences.GetCurrentTable());
                }

                StopAllCoroutinesInAllAscripts();

                clearTable.Perform();
                displayGameData.Perform(this, state, actionResult, playersData, myPlayer, false);

                if (myPlayer != null && myPlayer.Role != PlayerGameRole.NO_FUNDS && state != TableGameStatus.WAITING_FOR_PLAYERS)
                {

                    MyCards myCards = PlayerCardsCache.GetMyCardsFromCache(actionResult, myPlayer, state);

                    if (myCards != null)
                    {
                        ProcessGameReenterWhenCardsAreAvailable(actionResult, myCards);
                    }
                    else
                    {

                        //nema karata, pozovi server
                        apiClient.GetMyCards(getTableUuid(), null, OnGetMyCardsFromGameReenter);
                    }
                }

                HandleChatAndMenuState();
                GameResult gameResultChatLogs = tc.GetGameResultByType(actionResult, GameResultType.GAME_CHAT_JSON);
                if (gameResultChatLogs != null)
                {
                    try
                    {
                     //   Debug.Log("chat logs: " + gameResultChatLogs.Value);
                        List<ChatMessage> chatMessages = JsonConvert.DeserializeObject<List<ChatMessage>>(gameResultChatLogs.Value);
                        chatController.DisplayMessagesOnTableEnter(chatMessages);

                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("cannot extract table actions/caht messages");
                    }
 
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error in OnResume: " + ex.Message);
                ErrorReport errorReport = new ErrorReport("Error in HandleServerMessage: " + ex.Message, ex.StackTrace);
                apiClient.SendErrorReport(errorReport);
            }


        }

    }


    public void OnSubscribeError(String errorMessage)
    {    
        criticalError = true;
        HandleError(errorMessage);
    }

    public void OnJoinTable(TableGameActionResult actionResult)
    {

        lock (Lock)
        {
            try
            {


                List<PlayerData> playersData = tc.GetPlayersData(actionResult);
                List<PlayerData> noFundsPlayersData = tc.GetNoFundsPlayersData(actionResult);
                PlayerData myPlayer = tc.FindMyPlayerData(playersData, noFundsPlayersData);
                TableGameStatus state = tc.GetGameStatus(actionResult);

                //igor dodao 15 jan
                GameResult gameResultGameStateCounter = tc.GetGameResultByType(actionResult, GameResultType.GAME_STATE_COUNTER);
                to.lastGameStateCounter = Int32.Parse(gameResultGameStateCounter.Value);
            

                if (to.tableSeats.Length != actionResult.MaxPlayers)
                {
                    SetTableSize();
                }


                if (myPlayer != null)
                {
                    mTablesController.SetActiveIconFromGameController(PlayerPreferences.GetCurrentTable());
                }

                //ovaj ce postavili last table state
                displayGameData.Perform(this, state, actionResult, playersData, myPlayer, true);


                if (myPlayer != null && myPlayer.Role != PlayerGameRole.NO_FUNDS && state != TableGameStatus.WAITING_FOR_PLAYERS)
                {
                    MyCards myCards = PlayerCardsCache.GetMyCardsFromCache(actionResult, myPlayer, state);

                    if (myCards != null)
                    {
                        ProcessGameReenterWhenCardsAreAvailable(actionResult, myCards);
                    }
                    else
                    {

                        apiClient.GetMyCards(getTableUuid(), null, OnGetMyCardsFromGameReenter);
                    }
                }

                HandleChatAndMenuState();

                GameResult gameResultChatLogs = tc.GetGameResultByType(actionResult, GameResultType.GAME_CHAT_JSON);
                if (gameResultChatLogs != null)
                {
                    try
                    {
                  
                        List<ChatMessage> chatMessages = JsonConvert.DeserializeObject<List<ChatMessage>>(gameResultChatLogs.Value);
                        chatController.DisplayMessagesOnTableEnter(chatMessages);

                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("cannot extract table actions/caht messages");
                    }

                }
            } 
            catch (Exception ex)
            {
                Debug.LogError("Error in OnJoinTable: " + ex.Message);
                ErrorReport errorReport = new ErrorReport("Error in HandleServerMessage: " + ex.Message, ex.StackTrace);
                apiClient.SendErrorReport(errorReport);
            }
    }

    }

    public void StopAllCoroutinesInAllAscripts()
    {
        
        playerActionSequence.StopAllCoroutines();    //chipovi se pomeraju u ugnjezdenom skriptu                                             
        transitionToStartGame.StopAllCoroutines();//desava se na pocetku stanja Preflop
        transitionToPreflop.StopAllCoroutines();
        transitionToFlop.StopAllCoroutines();
        transitionToTurn.StopAllCoroutines();
        transitionToRiver.StopAllCoroutines();
        transitionToShowndown.StopAllCoroutines();
        transitionToShowWinners.StopAllCoroutines();
        transitionToShowWinnersLate.StopAllCoroutines();
        transitionToShowWinnersTwice.StopAllCoroutines();
        transitionToShowWinnersTwiceLate.StopAllCoroutines();


        foreach (TableSeat tableSeat in to.tableSeats)
        {
            tableSeat.StopAllCoroutines();
        }

    }

    public int RountTo10(int value)
    {
        return ((int)(value / 10)) * 10;
    }

    #endregion

    #region "Set Here & Buy-In"

    public void SitHere(int tableIndex)
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);

        selectedSeatNumber = tc.NormalizeIndex(tc.maxPlayers + tableIndex - to.tableRotation);
        apiClient.ReserveSeat(selectedSeatNumber, getTableUuid(), null, OnReservedSeat, HandleError);

    }

    public void OnReservedSeat(TableGameActionResult actionResult)
    {
        mTablesController.SetActiveIconFromGameController(PlayerPreferences.GetCurrentTable());
     
        Table currentTable = PlayerPreferences.GetCurrentTable();
        apiClient.GetBuyInValues(currentTable.Uuid, null, OnGetBuyInValues, HandleError);
        HandleChatAndMenuState();

    }


    public void OnGetBuyInValues(BuyInValues biv)
    {

        buyInSliderBalance.text = biv.UserBalance.ToString("0.######");

        hasEnoughBuyInFunds = true;

        //1 user balance 0, nista ne proveravaj samo zabrani
        if (biv.UserBalance == 0)
        {
            hasEnoughBuyInFunds = false;
            SetBuyInDialogForFixedValue("Not enough funds", 0);
        }

        //2 -mora da vrati pare na sto, ali nema dovoljno para. prikazi returning panel ali zarani click
        else if (biv.AmountForReturn > 0 && biv.UserBalance < biv.AmountForReturn)
        {
            hasEnoughBuyInFunds = false;
            SetBuyInDialogForFixedValue("Not enough funds to continue session", biv.AmountForReturn);
        }
        //3 mora da vrati pare na sto, i ima para.

        //3a ako je amount for return vece od maxa za table onda stavi fiksnu vrednost
        else if (biv.AmountForReturn > 0 && biv.UserBalance >= biv.AmountForReturn && biv.AmountForReturn>= biv.TableMaxBuyIn)
        {
            hasEnoughBuyInFunds = true;
            SetBuyInDialogForFixedValue("Return to the game", biv.AmountForReturn);
        }
        //3b ima amount for return, ali je manji od maksa, dozvoli mu onda i vrednost do maksa
        else if (biv.AmountForReturn > 0 && biv.UserBalance >= biv.AmountForReturn && biv.AmountForReturn < biv.TableMaxBuyIn)
        {
            hasEnoughBuyInFunds = true;
            SetBuyInDialogForSlider(biv.AmountForReturn, biv.TableMaxBuyIn);
        }

        //slucajevi kad se ne vraca na sto, vec se gleda njegov balans u odnosu na min i max vrednosti stola
        //4-ima nesto para, ali manje od minimuma, ogranici slider i samo to moze da vrati
        else if (biv.AmountForReturn == 0 && biv.UserBalance < biv.TableMinBuyIn)
        {
            hasEnoughBuyInFunds = false;
            SetBuyInDialogForFixedValue("Not enough funds", biv.UserBalance);
        }
        //5-ima vise od minimuma ali manje od maximuma ogranici gornju vrednost slidera
        else if (biv.AmountForReturn == 0 && biv.UserBalance >= biv.TableMinBuyIn && biv.UserBalance < biv.TableMaxBuyIn)
        {
            hasEnoughBuyInFunds = true;
            SetBuyInDialogForSlider(biv.TableMinBuyIn, biv.UserBalance);
        }
        else
        //6-ima vise para od maksimuma, sve normalno
        {
            hasEnoughBuyInFunds = true;
            SetBuyInDialogForSlider(biv.TableMinBuyIn, biv.TableMaxBuyIn);
        }

        dialogBuyInGo.SetActive(true);
    }

    public void SetBuyInDialogForFixedValue(string message, decimal amount)
    {
        returningPlayerText.text = message;
        returningPlayerText.color = hasEnoughBuyInFunds ?  Color.white : Color.red;

        buyInText.text = amount.ToString("0.######");

        sliderPanel.SetActive(false);
        returningPanel.SetActive(true);
    }

    public void SetBuyInDialogForSlider(decimal minValue, decimal maxValue)
    {
        returningPlayerText.text = "";

        buyInSlider.minValue = (float) minValue;
        buyInSlider.maxValue = (float) maxValue;

        buyInSlider.value = buyInSlider.minValue;

        buyInSliderMin.text = minValue.ToString("0.######");
        buyInSliderMax.text = maxValue.ToString("0.######");

        buyInText.text = buyInSlider.value.ToString("0.######"); // RountTo10((int)buyInSlider.value).ToString();

        sliderPanel.SetActive(true);
        returningPanel.SetActive(false);
    }

    int selectedSeatNumber = 0;

    public void BuyInClicked()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        dialogBuyInGo.SetActive(false);

        decimal buyInValue = decimal.Parse(buyInText.text);
  
        if (hasEnoughBuyInFunds)
        {
            apiClient.JoinGame(selectedSeatNumber, buyInValue, getTableUuid(), null, OnJoinGame, HandleError);
        }

    }

    private void OnJoinGame(TableGameActionResult actionResult)
    {

        List<PlayerData> playersData = tc.GetPlayersData(actionResult);
        List<PlayerData> noFundsPlayersData = tc.GetNoFundsPlayersData(actionResult);
        PlayerData myPlayer = tc.FindMyPlayerData(playersData, noFundsPlayersData);

        myPlayerGLobal = myPlayer;

        TableGameStatus state = tc.GetGameStatus(actionResult);

        bool displayDialog = false;
        if (state == TableGameStatus.WAITING_FOR_PLAYERS && playersData.Count > 2)
        {
            displayDialog = true;
        }
        else if (state != TableGameStatus.WAITING_FOR_PLAYERS && playersData.Count > 1)
        {
            displayDialog = true;
        }

        if (displayDialog)
        {
            dialogYesNo.Show("JOIN GAME", "PAY " + actionResult.BigBlind.ToString() + " TO JOIN GAME OR WAIT FOR BIG BLIND?",
                delegate ()
                {
                    apiClient.PayToPlayNext(getTableUuid(), null);
                }, null, "PAY", "WAIT");
        }

        HandleChatAndMenuState();

        return;

    }


    public void OnBuyInSliderValueChanged()
    {
//        Debug.Log("slider min: " + buyInSlider.minValue + ", max: " + buyInSlider.maxValue + ",val: " + buyInSlider.value);
        if (buyInSlider.value == buyInSlider.minValue || buyInSlider.value == buyInSlider.maxValue)
        {
            buyInText.text = buyInSlider.value.ToString("0.######");
        }
        else
        {
            buyInText.text = RountTo10((int)buyInSlider.value).ToString();
        }
    }

    #endregion

    #region "Pineapple specific"


    public bool isPineapple(TableGameActionResult actionResult)
    {
        return actionResult.GameID == 3;//   PlayerPreferences.GetCurrentTable().GameId == 3;
    }

    public void OnDialogPineappleCardDiscarded()
    {
        int discardedCardIndex = dialogPineappleDiscardCard.selectedCardIndex;

        int cardId = Int32.Parse( dialogPineappleDiscardCard.selectedCardSpriteName.Replace("Card",""));

        // int discardedCardId =     to.myCards.cards[discardedCardIndex].Id;

        apiClient.PineappleDiscardCard(getTableUuid(), cardId, OnPineappleCardDiscardSuccess, HandleError);
        // apiClient.PineappleDiscardCard(getTableUuid(), discardedCardId, OnPineappleCardDiscardSuccess, HandleError);
        //prvo sakri kartu ovde, a kad stigne sa servera odgovor proveri ponovo da je server tu izabrao


    }

    private void OnPineappleCardDiscardSuccess(TableGameActionResult actionResult)
    {

  
        MyCards myCards = ExtractCardsAndAddToCache(actionResult);


        //obavesti ikonu da nema jedne karte

        mTablesController.SetCardsFromGameControllerSignal(actionResult.TableUuid, myCards.cards);
        if (IsCurrentActiveTable(actionResult.TableUuid) == false)
        {
            return;
        }

        TableSeat tableSeat = tc.FindMyPlayerTableSeat();
        if (tableSeat != null)
        {
            tableSeat.MarkPineappleDiscarderCard(myCards);
        }
    }

    #endregion

    #region "Menu"

    public void ShowMenu()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        menuPanel.SetActive(true);
        StopCoroutine(HideMenuAfterTime());
        StartCoroutine(HideMenuAfterTime());
    }

    IEnumerator HideMenuAfterTime()
    {
        yield return new WaitForSeconds(5);
        if (menuPanel.activeSelf)
        {
            HideMenu();
        }
    }

    public void HideMenu()
    {
        menuPanel.SetActive(false);
    }

    public void LeaveGame()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        apiClient.LeaveGame(getTableUuid(), null);

        TryDisconnectWebSockets();

        HideMenu();
        PlayerPreferences.SetCurrentTable(null);
        SceneManager.LoadScene(Scenes.SCENE_LOBBY);
    }


    void TryDisconnectWebSockets()
    {
        try
        {
            apiClient.webSocketForTableEvents.Disconnect();
        }
        catch (Exception ex) { Debug.LogError("cannot disconnect table events: " + ex.Message); }
        
        try
        {
            apiClient.webSocketForChat.Disconnect();
        }
        catch (Exception ex) { Debug.LogError("cannot disconnect chat events: " + ex.Message); }
        
    }

    public void SitOut()
    {
        Debug.Log("ZOVEM SIT OUT!!!");
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        apiClient.LeaveGame(getTableUuid(), null);
        HideMenu();
        
    }

    public void GoToLobby()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        TryDisconnectWebSockets();
        PlayerPreferences.SetCurrentTable(null);
        SceneManager.LoadScene(Scenes.SCENE_LOBBY);
    }

    #endregion

    #region "Get my cards signal"

    /// <summary>
    /// normalni slucaj, kada igramo igru, server je poslao signal da uzmemo svoje karte
    /// </summary>
    /// <param name="actionResult"></param>
    private void OnGetMyCardsFromSignal(TableGameActionResult actionResult)
    {
        MyCards myCards = ExtractCardsAndAddToCache(actionResult);

    }

    private MyCards ExtractCardsAndAddToCache(TableGameActionResult actionResult)
    {

        List<PlayerData> playersDate = tc.GetPlayersData(actionResult);
        PlayerData myPlayerData = tc.FindMyPlayerData(playersDate, null);

        if (myPlayerData == null)
        {
            return null;
        }


        List<Card> cards = new List<Card>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.PLAYER_CARD)
            {
                Card card = Card.getById(Int32.Parse(gameResult.Value));
                cards.Add(card);
            }
        }

        if (cards.Count < 2)
        {
            return null;

        }
        MyCards myCards = new MyCards(actionResult.TableUuid, actionResult.GameUuid, MyCardsOrigin.SIGNAL, cards);

        PlayerCardsCache.AddToMyCards(actionResult, myPlayerData, myCards);

        return myCards;

    }


    public Boolean IsCurrentActiveTable(string tableUuid)
    {
        if (PlayerPreferences.GetCurrentTable() != null && PlayerPreferences.GetCurrentTable().Uuid == tableUuid)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OnGetMyCardsFromGameReenter(TableGameActionResult actionResult)
    {
        MyCards myCards = ExtractCardsAndAddToCache(actionResult);

        if (myCards != null)
        {
            ProcessGameReenterWhenCardsAreAvailable(actionResult, myCards);

        }

       

    }
        //vratio sam se u igri, i nasao svoje karte u kesu (ili su stigle ponovnim pozivom)
    private void ProcessGameReenterWhenCardsAreAvailable(TableGameActionResult actionResult, MyCards myCards)
    {
       
        if (IsCurrentActiveTable(actionResult.TableUuid) == false)
        {
            //promenio se sto
            return;
        }

        //Debug.Log("STIGLE KARTE SA SERVERA ON REENTER!!!");

        //PROVERI STA JE OVO I ZASTO!!!!
        mTablesController.SetCardsFromGameControllerSignal(actionResult.TableUuid, myCards.cards);

        if (actionResult.TableUuid == to.currentTableGameUuid)
        {
           
                TableSeat myTableSeat = to.tableSeats[to.tableSeats.Length - 1];

                if (isPineapple(actionResult))
                {
                    //za pineapple stizu u pocetku 3 karte a kasnije dve

                    //prva karta
                    myTableSeat.myPlayerOpenCardsGos[0].SetActive(true);
                    myTableSeat.myPlayerOpenCardsImages[0].sprite = to.allCards[myCards.cards[0].Id];

                    //druga karta
                    myTableSeat.myPlayerOpenCardsGos[1].SetActive(true);
                    myTableSeat.myPlayerOpenCardsImages[1].sprite = to.allCards[myCards.cards[1].Id];


                  
                    if (myCards.cards.Count > 2)
                    {
                        //treca karta ako je stigla prikazi je,
                        myTableSeat.myPlayerOpenCardsImages[2].sprite = to.allCards[myCards.cards[2].Id];
                        myTableSeat.myPlayerOpenCardsGos[2].SetActive(true);
                    }

                    TableGameStatus state = tc.GetGameStatus(actionResult);

                    List<PlayerData> playersData = tc.GetPlayersData(actionResult);
                    List<PlayerData> noFundsPlayersData = tc.GetNoFundsPlayersData(actionResult);
                    PlayerData myPlayerData = tc.FindMyPlayerData(playersData, noFundsPlayersData);
                   // Debug.Log("OnGetMyCardsFromGameReenter 6 ");
                    if (myPlayerData != null && state == TableGameStatus.FLOP && isPineapple(actionResult) && myCards != null && myCards.cards != null && myCards.cards.Count == 3)
                    {
                        if (myPlayerData.IsActivePlayer && dialogPineappleDiscardCard.gameObject.activeSelf == false)
                        {
                            //vidi ako je ostalo bar jos 2 sekunde da prikaze
                            GameResult gameResultTimeLeft = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_TIME_LEFT);
                            if (gameResultTimeLeft != null)
                            {
                                int serverValue = int.Parse(gameResultTimeLeft.Value);
                                float remainingTimeInSeconds = serverValue / 1000f;

                                if (remainingTimeInSeconds > 2)
                                {
                                    dialogPineappleDiscardCard.Show(actionResult, myPlayerData, state, delegate () {

                                        GameController2 gameController2 = GetComponent<GameController2>();
                                        gameController2.OnDialogPineappleCardDiscarded();
                                    });
                                }

                            }

                        }
                    }

                }

                else
                {
                  
                    //za texas holdem i omahu sve karte stizu sa servera
                    for (int i = 0; i < myCards.cards.Count; i++)
                    {
                        myTableSeat.myPlayerOpenCardsGos[i].SetActive(true);
                        myTableSeat.myPlayerOpenCardsImages[i].sprite = to.allCards[myCards.cards[i].Id];
                    }
                }

        }

    }


    #endregion

    #region "Add chips"

    public void SetShowAddChipsButtonState(TableGameStatus state, PlayerData myPlayerData, PlayerData myPlayerLeftData)
    {

       
        //proveri da li dugme AddChips treba da bude ukljuceno
        //ako je vec poslao request serer ce to vratiti u playerData

        if (myPlayerData == null || myPlayerLeftData!=null || myPlayerData.HasSentAddChipsRequest || !CanAddChipsBasedOnCurrentUserFunds() )
        {
         
            buttonShowAddChipsDialog.interactable = false;
        }
        else
        {
         
            if (state == TableGameStatus.WAITING_FOR_PLAYERS)
            {
                if (myPlayerData!=null && myPlayerData.Amount == 0)
                {
 
                    buttonShowAddChipsDialog.interactable = true;
                }
                else
                {
         
                    buttonShowAddChipsDialog.interactable = false;
                }

            }
            else
            {
  
                buttonShowAddChipsDialog.interactable = true;
            }
        }
    }

    IEnumerator HideAddChipsAfterTime()
    {

       
        yield return new WaitForSeconds(10);
        if (dialogAddChips.activeSelf)
        {

            dialogAddChips.SetActive(false);
        }
    }

    public void ShowAddChips()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        if (myPlayerGLobal != null)
        {
            apiClient.GetUserData(OnGetUserDataSuccess, HandleError);
           
        }
       
    }


    Coroutine hideAddShipsCor;

    public void OnGetUserDataSuccess(User user)
    {
        userBalanceTemp = user.Balance;
        if (hideAddShipsCor!=null)
            StopCoroutine(hideAddShipsCor);
        hideAddShipsCor = StartCoroutine(HideAddChipsAfterTime());
        ShowDialogAddChips();
    }

    // ako je min-max od 100 do 10000. Ako ima 900 onda ne moze da dodaje. Minimum 100 moze da doda
    public bool CanAddChipsBasedOnCurrentUserFunds()
    {

        if (myPlayerGLobal == null)
        {
          
            return false;

        }

        Table table = PlayerPreferences.GetCurrentTable();

        decimal currentPlayerAmount = myPlayerGLobal.Amount + myPlayerGLobal.GameBetAmount;

        //ako ima vise od max amount ne sme da dodaje
        if (currentPlayerAmount > table.MaxBuyIn)
        {
          
            return false;
        }
        
        return true;
    }

    public void ShowDialogAddChips()
    {

        SetAddChipsDialogValues(true);
        dialogAddChips.SetActive(true);
    }


    //ako je poziv dosao sa add chips button onda je sve ok, ali ako je dosao od kontrolera jer je izmenjeno stanje, onda ispravi vrednosti
    public void SetAddChipsDialogValues(bool callFromAddChipsButton)
    {
        float prevSliderValue = addChipsSlider.value;
       
        //ako je vec dosao ovde canAdd bi trebalo uvek da bude true. Ali za svaki slucaj ostavljamo ovo
        bool canAdd = CanAddChipsBasedOnCurrentUserFunds();
        addChipsSliderBalance.text = userBalanceTemp.ToString("0.######");

        if (canAdd == false || userBalanceTemp == 0)
        {
            addChipsSliderPanel.SetActive(false);
            addChipsDisabledMessagePanel.SetActive(true);

            addChipsText.text = "0";
            buttonAddChips.interactable = false;

        }
        else
        {

            Table table = PlayerPreferences.GetCurrentTable();

            decimal currentPlayerAmount = myPlayerGLobal.Amount + myPlayerGLobal.GameBetAmount;
           
            decimal maxAdd = table.MaxBuyIn - currentPlayerAmount;

            //1 - user balance je 0, pokriveno gore
            //2 - user balance manji od min

            if (userBalanceTemp < maxAdd)
            {
                //vece od min ali manje od max
                maxAdd = (int)userBalanceTemp;
            }

            //dok on klikne stanje njegovih poena se promenilo
            //ako mu je sada dozvoljeno vise, ignorisi, da ga ne bi zeznula animacija
            //ako mu je sada dozvoljeno manje, onda smanji vrednost


            if (callFromAddChipsButton == false)
            {
                if ((float)maxAdd >  addChipsSlider.maxValue)
                {
                    maxAdd = (decimal)(Math.Round(addChipsSlider.maxValue, 2)); 
                }
            }

            addChipsSliderPanel.SetActive(true);
            addChipsDisabledMessagePanel.SetActive(false);

            addChipsSlider.minValue = 0;
            addChipsSlider.maxValue = (float)maxAdd;

            string newTextValue = GetAddChipsTextValueForSliderValue(0, (float)maxAdd, prevSliderValue);

            if (dialogAddChips.activeSelf && (addChipsText.text == newTextValue) && prevSliderValue > addChipsSlider.minValue && prevSliderValue <= addChipsSlider.maxValue)
            {
                
                //ne diraj ga, vec je otvoren
            }
            else
            {
                addChipsSlider.value = addChipsSlider.minValue;
                addChipsText.text = GetAddChipsTextValueForSliderValue();//  addChipsSlider.value.ToString("0.######");
            }

            addChipsSliderMin.text = "0";
            addChipsSliderMax.text = maxAdd.ToString("0.######");

            buttonAddChips.interactable = true;
        }
    }

    public void AddChipsClicked()
    {
     
        decimal addChipsValue = decimal.Parse(addChipsText.text);

        if (addChipsValue == 0)
        {
            return;
        }

        tc.PlaySound(SoundClip.BUTTON_CLICK);
        dialogAddChips.SetActive(false);

        apiClient.AddChips(addChipsValue, getTableUuid(), null, OnAddChipsSuccess, HandleError);
       

    }

    private void OnAddChipsSuccess(StringResponse obj)
    {
        buttonShowAddChipsDialog.interactable = false;
      
        Debug.Log("Add chips success");
    }


    //kada ga dugme pozove
    public void CloseAddChips()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        dialogAddChips.SetActive(false);
    }

    public void OnAddChipsSliderValueChanged()
    {
        addChipsText.text = GetAddChipsTextValueForSliderValue();
        
    }


    public string GetAddChipsTextValueForSliderValue()
    {
        if (addChipsSlider.value == addChipsSlider.minValue || addChipsSlider.value == addChipsSlider.maxValue)
        {
            return addChipsSlider.value.ToString("0.######");
        }
        else
        {
            float sliderRange = addChipsSlider.maxValue - addChipsSlider.minValue;
            if (sliderRange > 100)
            {
                return RountTo10((int)addChipsSlider.value).ToString();
            }
            else
            {
                return ((int)(addChipsSlider.value)).ToString();
            }
        }
    }

    public string GetAddChipsTextValueForSliderValue(float minValue, float maxValue, float value)
    {
        if (value == minValue || value == maxValue)
        {
            return value.ToString("0.######");
        }
        else
        {
            float sliderRange = maxValue - minValue;
            if (sliderRange > 100)
            {
                return RountTo10((int)value).ToString();
            }
            else
            {
                return ((int)(value)).ToString();
            }
        }
    }

    #endregion


}
