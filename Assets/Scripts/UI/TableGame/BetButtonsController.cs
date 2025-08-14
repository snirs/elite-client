using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;


//ako je call call vrednost 100, a min raise 20, to znaci da ce na dugmetu da pise Raise 120, a saljemo serveru 20
//120 nazivamo AbsValue, a 20 AboveCallValue
//postoje dva dodatna kontrolera za Raise popupe, oni rade nezavisno ali na kraju pokusavaju preko ovog skripta da postave vrednost Raise dugmeta

//vazno, moramo iz koda da dodajemo listenere za slider, zato sto moramo povremeno da ih ukljucujemo i iskljucujemo
//unity ne dozvoljava da se skinu listeneri dodati iz Inspektora


public class BetButtonsController : MonoBehaviour
{
    public ApiClient apiClient;

    private TableObjects to;
    private TableCommon tc;

    private TableGameStatus gameState;
    private PlayerData myPlayerData;
    private List<PlayerData> playersData;
    private TableGameActionResult actionResult;


    public BetButton betButtonFold;
    public BetButton betButtonCall;
    public BetButton betButtonRaise;

    public Button buttonCall;

    public Button buttonRaise;
    public Button buttonFold;

    public Text textButtonCallTitle;
    public Text textButtonCallAmount;

    public Text textButtonRaiseTitle;
    public Text textButtonRaiseAmount;

    public Text textButtonFoldX;


    public Slider sliderRaise;
    public Button buttonPlus;
    public Button buttonMinus;

    public Button buttonPencil;
    public Button buttonArrow;

    public DialogPineappleDiscardCard dialogPineappleDiscardCard;

    private int bigBlind = 0;
    private int smallBlind = 0;

    private decimal callValueAbs;  //call vrednost, posle svake promene stanja, treba pozvati Perform
    private decimal callValueDiff; //razlika izmedju onog sta je na stolu i call vrednosti. Ako je call 3 a igrac nije izbacio nista ova vrednost je 3, ako ima jedan cip na stolu onda je 3-1=2 itd.

    private decimal minRaiseAc; //isto i ove na dole
    private decimal minRaiseAbs;
    private decimal minRaiseDiff; //ovo je razlika od ulozenog do potpne raise value

    private decimal maxRaiseAc; //isto i ove na dole
    private decimal maxRaiseAbs;
    private decimal maxRaiseDiff;

    //maximum
    private decimal myAllInAbs;
    private decimal myAllInAc;
    private decimal myAllInDiff;

    decimal currentRaiseAbs;
    decimal currentRaiseAc;
    decimal currentRaiseDiff;

    GameController2 parentGameController;


    public RaisePanelNumberPad raisePanelNumberPad;
    public RaisePanel2 raisePanel2;


    private MTablesController mTablesController;

    int sliderMaxValue = 100;// uzima se podesavanje iz scene, ne mora da bude 100!!!!

    private String getTableUuid()
    {
        return PlayerPreferences.GetCurrentTable().Uuid; 
    }

    public void Awake()
    {
        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();


    }

    public void Start()
    {
       

        //vazno, moramo iz koda da dodajemo listenere, zato sto moramo povremeno da ih ukljucujemo i iskljucujemo
        //unity ne dozvoljava da se skinu listeneri dodati iz Inspektora
        sliderRaise.onValueChanged.RemoveAllListeners();
        sliderRaise.onValueChanged.AddListener(OnSliderValueChanged);

        GameObject canvasMultiple = GameObject.FindGameObjectsWithTag("CanvasMultiple")[0];
        mTablesController = canvasMultiple.GetComponentsInChildren<MTablesController>()[0];

        betButtonFold.SetState(BetButton.BetButtonState.INNACTIVE);
        betButtonCall.SetState(BetButton.BetButtonState.INNACTIVE);
        betButtonRaise.SetState(BetButton.BetButtonState.INNACTIVE);

    }


    public decimal GetTotalPotValue_Ac_FOR_DELETE()
    {
        return decimal.Parse(tc.GetGameResultByType(actionResult, GameResultType.TOTAL_POT_VALUE).Value) + (callValueAbs - myPlayerData.RoundBetAmount);
    }

    public decimal GetTotalPotValueDiff()
    {
        decimal totalPot = decimal.Parse(tc.GetGameResultByType(actionResult, GameResultType.TOTAL_POT_VALUE).Value);
        return totalPot + (callValueAbs - myPlayerData.RoundBetAmount);
    }

    public decimal GetAllInAc_FOR_DELETE()
    {
        return myAllInAc;
    }

    public decimal GetAllInDiff()
    {
        return myAllInDiff;
    }

    public float GetRemainingServerTimeLeftInSeconds(TableGameActionResult actionResult)
    {
        GameResult gameResultTimeLeft = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_TIME_LEFT);
        if (gameResultTimeLeft != null)
        {
            int serverValue = int.Parse(gameResultTimeLeft.Value);
            float remainingTimeInSeconds = serverValue / 1000f;
            return remainingTimeInSeconds;
        }
        else
        {
            return 14;
        }
    }

    public double GetLocalRemainingTimeInSeconds()
    {
        double result = (aproximateEndTime - DateTime.Now).TotalSeconds;
     
        return result;
    }


    DateTime startTime; //kada su prikazani dogmici, da znamo koliko je jos ostalo do kraja akcije, pre svega  za dialog once or twice
    DateTime aproximateEndTime;

    public void Perform(GameController2 gameController2, TableGameStatus gameState, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayer)
    {
        

        startTime = DateTime.Now;
        float remainingTime = GetRemainingServerTimeLeftInSeconds(actionResult);
        
        aproximateEndTime = startTime.AddSeconds(remainingTime);

        parentGameController = gameController2;
        GameResult activeActionsGameResult = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_ACTIONS);
        string activeActions = "";
        if (activeActionsGameResult != null)
        {
            activeActions = activeActionsGameResult.Value;
           
        }


        this.bigBlind = actionResult.BigBlind;
        this.smallBlind = actionResult.SmallBlind;
        this.myPlayerData = myPlayer;
        this.playersData = playersData;
        this.actionResult = actionResult;
        this.gameState = gameState;


        //prvo sve dugmice stavi na inactive
        InactivateAllBetButtons();


        ////vazno, moramo iz koda da dodajemo listenere, zato sto moramo povremeno da ih ukljucujemo i iskljucujemo
        ////unity ne dozvoljava da se skinu listeneri dodati iz Inspektora
        ///

        if (myPlayer != null)
        {
            //ukljuci toggle za auto akciju ako je vec bilo postavljeno za ovu partiju
            SetAutoActionStateForTable(actionResult, gameState, myPlayerData);
        }

        if (myPlayerData != null && myPlayerData.IsActivePlayer)
        {
            bool autoActionSent = CheckPerformAutoAction(actionResult, myPlayer, true, this, apiClient, mTablesController);
            if (autoActionSent)
            {
                return;
            }

        }

        CalculateCallValue();
        CalculcateRaiseValues(activeActions);
        SetFoldButtonValue();
        SetCallButtonValue();
        SetRaiseButtonValue();
        SetButtonsActiveState(activeActionsGameResult);

    }

    #region "Call and Raise calculation"

    private void CalculateCallValue()
    {
        //ako moj igrac ne igra
        if (myPlayerData == null)
        {
            callValueAbs = GetDefaultCallValue();
            callValueDiff = callValueAbs;
            return;
        }


        //ako igra jos nije pocela vrati default vrednost
        if (gameState == TableGameStatus.START_GAME || gameState == TableGameStatus.WAITING_FOR_PLAYERS)
        {

            callValueAbs = GetDefaultCallValue();
            callValueDiff = callValueAbs;
            return;

        }
        //igra je pocela, i moj igrac je u igri
        //call vrednost je vec trenutnom najvecem ulogu.
        //ako moj igrac nema para, onda mu stavi koliko mu je preostalo


        decimal maxBet = GetMaxRoundBetAmount(playersData);

        callValueAbs = Math.Min(myPlayerData.Amount + myPlayerData.RoundBetAmount, maxBet);
        callValueDiff = callValueAbs - myPlayerData.RoundBetAmount;
    }

    private decimal GetMaxRoundBetAmount(List<PlayerData> playersData)
    {
        decimal maxBet = 0;
        foreach (PlayerData playerData in playersData)
        {
            if (playerData != myPlayerData && playerData.RoundBetAmount > maxBet)
            {
                maxBet = playerData.RoundBetAmount;
            }
        }
        return maxBet;
    }

    private void CalculcateRaiseValues(string activeActions)
    {
        CalculateMinMaxRaiseValues(activeActions);
        CalculateCurrentRaiseValues();
    }

    private decimal GetMyPotsOnTable()
    {
        return myPlayerData == null ? 0 : myPlayerData.RoundBetAmount;
    }

    bool specialCase2 = false;

    //raise zavisi od pozicije klizaca, prethodne raise vrednosti i prostalog novca igraca
    private void CalculateMinMaxRaiseValues(string activeActions)
    {

        specialCase2 = false;
        //ako moj igrac ne igra 
        if (myPlayerData == null || (gameState == TableGameStatus.START_GAME || gameState == TableGameStatus.WAITING_FOR_PLAYERS))
        {
            minRaiseAc = GetDefaultAcRaiseValue();
            minRaiseAbs = minRaiseAc + callValueAbs;


            myAllInAbs = minRaiseAbs;
            myAllInAc = minRaiseAc;


            maxRaiseAc = myAllInAc;
            maxRaiseAbs = myAllInAbs;


        }
        else
        {
            //minimum allowed on server
            decimal minAllowedAcRaise = GetMinAllowedAcRaiseValue();
            decimal minAllowedAbsRaise = minAllowedAcRaise + callValueAbs;


            //ako igrac ima dovoljno para, postavi ove vrednosti, ako nema stavi na 0;
            //sve moje pare na stolu i u ruci
            decimal myAbsMoney = myPlayerData.Amount + myPlayerData.RoundBetAmount;
            decimal othersAllInAbsMoney = GetAllInMaxAbsForOtherPlayers();//ne racunajuci mene

            //specijalan slucaj, igrac nema dovoljno za Raise (da duplira prethodni raise ali moze da radi all-in
            if (activeActions.Contains("ALL_IN") && !activeActions.Contains("RAISE"))
            {
                Debug.Log("SPECIJALAN SLUCAJ, MOGU SAMO DA RADIM ALL-IN");
                if (myAbsMoney <= othersAllInAbsMoney && myAbsMoney < minAllowedAbsRaise)
                {
                    //imam manje od prvog sledeceg ali nedovoljno za min raise
                    myAllInAbs = myPlayerData.Amount + myPlayerData.RoundBetAmount;
                    myAllInAc = myAllInAbs - callValueAbs;

                    minRaiseAc = myAllInAc;
                    minRaiseAbs = myAllInAbs;

                    maxRaiseAbs = myAllInAbs;
                    maxRaiseAc = myAllInAc;
                }
                else if (myAbsMoney < minAllowedAbsRaise && myAbsMoney > othersAllInAbsMoney)
                {
                    Debug.Log("SPECIJALNI SLUCAJ 2!!!");
                    //imam manje od min raise, ali vise od onog sto drugi mogu da prate, postavi na njihovu vrednost
                    myAllInAbs = othersAllInAbsMoney;
                    myAllInAc = myAllInAbs - callValueAbs;

                    minRaiseAc = myAllInAc;
                    minRaiseAbs = myAllInAbs;

                    maxRaiseAbs = myAllInAbs;
                    maxRaiseAc = myAllInAc;
                    specialCase2 = true; //nemoj da pises all in na dugmetu
                }

            }
            else if (activeActions.Contains("RAISE") && othersAllInAbsMoney < minAllowedAbsRaise)
            {
                //niko od preostalih igraca (obicno jedan) nema para da ispravi min raise. Onda postavi min vrednost prema njima
                //npr. prethodni raise je bio 10, sad bi trebalo 20, ali prostali igrac moze samo 7 da odgovori
                minRaiseAbs = othersAllInAbsMoney;
                minRaiseAc = minAllowedAbsRaise - callValueAbs;

                myAllInAbs = myPlayerData.Amount + myPlayerData.RoundBetAmount;
                myAllInAc = myAllInAbs - callValueAbs;

                maxRaiseAbs = Math.Min(myAllInAbs, othersAllInAbsMoney);
                maxRaiseAc = maxRaiseAbs - callValueAbs;

            }

            else if (myAbsMoney < minAllowedAbsRaise || othersAllInAbsMoney < minAllowedAbsRaise)
            {
                //nemam para za raise, a serve rnije dopustio da idem all-in stavi sve na nulu
                minRaiseAc = 0;
                minRaiseAbs = 0;
                myAllInAbs = 0;
                myAllInAc = 0;
                maxRaiseAbs = 0;
                maxRaiseAc = 0;
            }
            else
            {
                //ima para, uzmi ove vrednosti za min
                minRaiseAc = minAllowedAcRaise;
                minRaiseAbs = minAllowedAbsRaise;
                myAllInAbs = myPlayerData.Amount + myPlayerData.RoundBetAmount;
                myAllInAc = myAllInAbs - callValueAbs;

                maxRaiseAbs = Math.Min(myAllInAbs, othersAllInAbsMoney);
                maxRaiseAc = maxRaiseAbs - callValueAbs;
            }

        }

        minRaiseDiff = minRaiseAbs - GetMyPotsOnTable();
        myAllInDiff = myAllInAbs - GetMyPotsOnTable();
        maxRaiseDiff = maxRaiseAbs - GetMyPotsOnTable();


        sliderRaise.minValue = (float)minRaiseDiff;
        sliderRaise.maxValue = (float)maxRaiseDiff;
        sliderRaise.value = sliderRaise.minValue;

    }

    //najvise koliko drugi igraci mogu da prate
    public decimal GetAllInMaxAbsForOtherPlayers()
    {
        decimal maxAbs = 0;
        foreach (PlayerData playerData in this.playersData)
        {
            if (playerData == myPlayerData)
                continue;

            if (playerData.Action == PlayerGameActionType.FOLD)
                continue;

            decimal playerMaxAbs = playerData.Amount + playerData.RoundBetAmount;
            if (playerMaxAbs > maxAbs)
            {
                maxAbs = playerMaxAbs;
            }

        }

        return maxAbs;
    }

    void CalculateCurrentRaiseValues()
    {

        if (minRaiseAc == 0 || maxRaiseAbs == 0)
        {
            //sve na nuli, nemoj nista da prikazujes
            currentRaiseAbs = 0;
            currentRaiseAc = 0;

        }
        else
        {

            if (sliderRaise.value == sliderRaise.maxValue)
            {
                //nemoj da zaokruzujes, idemo na All-In
                currentRaiseAbs = maxRaiseAbs;//   allInAbs
            }
            else if (sliderRaise.value == sliderRaise.minValue)
            {
                currentRaiseAbs = minRaiseAbs;
            }
            else
            {
                int rounded = RountToSmallBlind((int)sliderRaise.value, smallBlind);
                //currentRaiseAbs =  RountToSmallBlind((int)sliderRaise.value, smallBlind);   
                if (rounded > minRaiseAbs)
                {
                    currentRaiseAbs = rounded;
                }
            }

            currentRaiseAc = currentRaiseAbs - callValueAbs;

        }

        currentRaiseDiff = currentRaiseAbs - GetMyPotsOnTable();

    }

    public int RountToSmallBlind(int value, int smallBlind)
    {
        return ((int)(value / smallBlind)) * smallBlind;
    }

    private int GetDefaultCallValue()
    {
        return bigBlind;
    }

    private int GetDefaultAcRaiseValue()
    {
        return (bigBlind * 2);
    }

    //koliko je minimalno koliko server dopusta
    //mozda igrac nema toliko
    public decimal GetMinAllowedAcRaiseValue()
    {
        GameResult minRaiseValueGr = tc.GetGameResultByType(actionResult, GameResultType.MIN_RAISE_VALUE);
        decimal minRaiseValue = bigBlind;
        if (minRaiseValueGr != null)
        {
            try
            {
                minRaiseValue = decimal.Parse(minRaiseValueGr.Value);
            }
            catch (Exception ex)
            {
                throw new Exception("GetMinAllowedAcRaiseValue cannot parse MIN_RAISE_VALUE server string value: " + minRaiseValueGr.Value + "!", ex);
            }
        }
        
        return minRaiseValue;
    }

    #endregion

    private void SetButtonsActiveState(GameResult activeActionsGameResult)
    {
        if (myPlayerData != null && myPlayerData.IsActivePlayer)
        {

            if (activeActionsGameResult != null)
            {

#if UNITY_EDITOR

#elif UNITY_STANDALONE_OSX

#else
                Handheld.Vibrate();
#endif
                string activeButtons = activeActionsGameResult.Value;

                

                //CHECK
                if (activeButtons.Contains("CHECK"))
                {

                    betButtonCall.SetState(BetButton.BetButtonState.ENABLED);
                   
                }
                else
                {
                    if (activeButtons.Contains("CALL") && callValueAbs > 0)
                    {
                        betButtonCall.SetState(BetButton.BetButtonState.ENABLED);
                       

                    }
                   
                }

                //RAISE
                if ((activeButtons.Contains("RAISE") || activeButtons.Contains("ALL_IN")) && currentRaiseAc > 0)
                {
                    betButtonRaise.SetState(BetButton.BetButtonState.ENABLED);
                  
                }
                


                //FOLD
                if (activeButtons.Contains("FOLD"))
                {
                    betButtonFold.SetState(BetButton.BetButtonState.ENABLED);
                }
                
            }
       
        }
       

        //na kraju slider neka se ponasa kao i raise dugme
        bool buttonsActive = betButtonRaise.state == BetButton.BetButtonState.ENABLED;
        buttonMinus.interactable = buttonsActive;
        buttonPlus.interactable = buttonsActive;
        sliderRaise.interactable = buttonsActive;
        buttonArrow.interactable = buttonsActive;
        buttonPencil.interactable = buttonsActive;

    }


    private void SetCallButtonValue()
    {
        if (myPlayerData == null)
        {
            // Debug.Log("slucaj 0, my player ne igra partiju");
            textButtonCallTitle.text = "CALL";
            textButtonCallAmount.text = "";
            return;
        }

        //promena 1.maj 2021. ovo dole resenje nije gledalo koji igrac je na potezu. Tako da ako je za protivnika Call, dugme se za naseg igraca postavi na call
        //novo resenje se ponasa isto ako je nas igrac active player, a ako nije, gleda round bet amount za njega i druge pa po tome,

        if (MyPlayerCanCall(actionResult, myPlayerData)) {
            textButtonCallTitle.text = "CALL";
            if (callValueDiff > 0)
            {
                textButtonCallAmount.text = callValueDiff.ToString("0.######");
            }
            else
            {
                textButtonCallAmount.text = "";
            }
        }
        else
        {
            textButtonCallTitle.text = "CHECK";
            textButtonCallAmount.text = "";
        }

        
    }

    private Boolean MyPlayerCanCheck(TableGameActionResult actionResult, PlayerData myPlayer)
    {
        if (myPlayer == null)
        {
            return false; //ovo nije dobro, jer onda ne moze ni call
        }

        if (myPlayer.IsActivePlayer)
        {
            //ako je aktivan slusamo sta server kaze:
            GameResult gameResult = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_ACTIONS);
            if (gameResult != null && gameResult.Value.ToUpper().Contains("CHECK"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            //ako nije aktivan uporedjujemo koliki je njegov bet naspram drugih betova
            decimal maxBet = GetMaxRoundBetAmount(playersData);
            if (myPlayerData.RoundBetAmount >= maxBet)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    private Boolean MyPlayerCanCall(TableGameActionResult actionResult, PlayerData myPlayer)
    {
        if (myPlayer == null)
        {
            return false; //ovo nije dobro, jer onda ne moze ni call
        }

        if (myPlayer.IsActivePlayer)
        {
            //ako je aktivan slusamo sta server kaze:
            GameResult gameResult = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_ACTIONS);
            if (gameResult != null && gameResult.Value.ToUpper().Contains("CALL"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            //ako nije aktivan uporedjujemo koliki je njegov bet naspram drugih betova
            decimal maxBet = GetMaxRoundBetAmount(playersData);
            if (myPlayerData.RoundBetAmount < maxBet)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    private void SetRaiseButtonValue()
    {
        if (myPlayerData == null)
        {

            textButtonRaiseTitle.text = "RAISE";
            textButtonRaiseAmount.text = "";
            sliderRaise.value = sliderRaise.minValue;

            return;
        }

        //sredi amount prvo
        if (currentRaiseAbs > 0)
        {
            textButtonRaiseAmount.text = currentRaiseDiff.ToString("0.######");
        }
        else
        {
            textButtonRaiseAmount.text = "";
        }
        //sredi naslov
        // if (currentRaiseAc > 0 && currentRaiseAc > minRaiseAc && currentRaiseAc == myAllInAc)
        if (myPlayerData.IsActivePlayer && currentRaiseAc > 0 && currentRaiseAc == myAllInAc && !specialCase2)
        {
            textButtonRaiseTitle.text = "ALL IN";
        }
        else
        {
            textButtonRaiseTitle.text = "RAISE";
        }
    }

    private void SetFoldButtonValue()
    {
        if (myPlayerData == null)
        {
            textButtonFoldX.text = "";
            return;
        }

        textButtonFoldX.text = "X";
    }

    
    public void InactivateAllBetButtons()
    {
        betButtonFold.SetState(BetButton.BetButtonState.INNACTIVE);
        betButtonCall.SetState(BetButton.BetButtonState.INNACTIVE);
        betButtonRaise.SetState(BetButton.BetButtonState.INNACTIVE);
    }


    public void ResetSlider()
    {
        sliderRaise.value = sliderRaise.minValue;
    }

    public void OnSliderValueChanged(float value)
    {
        CloseRaisePanels();
        CalculateCurrentRaiseValues();
        SetRaiseButtonValue();

    }

    public void PlusButtonClicked()
    {
        CloseRaisePanels();
        tc.PlaySound(SoundClip.BUTTON_CLICK);

        if (sliderRaise.value < sliderRaise.maxValue)
        {
            float newValue = sliderRaise.value + smallBlind;
            if (newValue > sliderRaise.maxValue)
                newValue = sliderRaise.maxValue;
            sliderRaise.value = newValue;
        }

    }

    public void MinusButtonClicked()
    {
        CloseRaisePanels();
        tc.PlaySound(SoundClip.BUTTON_CLICK);

        if (sliderRaise.value > sliderRaise.minValue)
        {
            float newValue = sliderRaise.value - smallBlind;
            if (newValue < sliderRaise.minValue)
                newValue = sliderRaise.minValue;
            sliderRaise.value = newValue;
        }

    }

    public void CallCheckClicked()
    {
        if (DoubleClick()) return;

        if (betButtonCall.state == BetButton.BetButtonState.AUTO_COMMAND_OFF && MyPlayerCanCheck(this.actionResult, this.myPlayerData))
        {

            if (myPlayerData != null)
            {
                betButtonCall.SetState(BetButton.BetButtonState.AUTO_COMMAND_ON);

                if (betButtonFold.state == BetButton.BetButtonState.AUTO_COMMAND_ON)
                {
                    betButtonFold.SetState(BetButton.BetButtonState.AUTO_COMMAND_OFF);
                }

                AutoAction autoAction = new AutoAction(this.actionResult.TableUuid, this.actionResult.GameUuid, PlayerGameActionType.CHECK, myPlayerData.ActionCount);
                PlayerPreferences.AddAutoAction(autoAction);
                return;

            }

        }

        if (betButtonCall.state == BetButton.BetButtonState.AUTO_COMMAND_ON)
        {
            betButtonCall.SetState(BetButton.BetButtonState.AUTO_COMMAND_OFF);
            PlayerPreferences.RemoveAutoActionForTable(getTableUuid());
            return;
        }

        if (betButtonCall.state == BetButton.BetButtonState.ENABLED)
        {

            PerformCallCheckClick();

        }
    }

    private void PerformCallCheckClick()
    {
        mTablesController.HideCounterOnLocalUserAction(getTableUuid());
        InactivateAllBetButtons();
        CloseRaisePanels();


        if (textButtonCallTitle.text == "CALL")
        {
            tc.PlaySound(SoundClip.BUTTON_CLICK);
            apiClient.PerformAction(new UserAction(PlayerGameActionType.CALL, getTableUuid(), null), null, null);
        }
        else if (to.CallText.text == "CHECK")
            apiClient.PerformAction(new UserAction(PlayerGameActionType.CHECK, getTableUuid(), null), null, null);
    }

    //ako greskom korisnik dva puta klikne dugme
    private Boolean DoubleClick()
    {
        TimeSpan span = DateTime.Now - apiClient.lastActionTime;
        int ms = (int)span.TotalMilliseconds;

        if (ms < 250)
        {
            Debug.LogError("Double click! Ignoring action");
            return true;
        }

        return false;
    }

    public void RaiseClicked()
    {
        if (betButtonRaise.state == BetButton.BetButtonState.ENABLED)
        {


            if (DoubleClick()) return;
            mTablesController.HideCounterOnLocalUserAction(getTableUuid());
            InactivateAllBetButtons();
            CloseRaisePanels();
            tc.PlaySound(SoundClip.BUTTON_CLICK);

            UserAction userAction = new UserAction(PlayerGameActionType.RAISE, currentRaiseAc, getTableUuid(), null);


            apiClient.PerformAction(userAction, null, parentGameController.HandleError);
        }

    }

    public void FoldClicked()
    {
        if (DoubleClick()) return;


        if (betButtonFold.state == BetButton.BetButtonState.AUTO_COMMAND_OFF)
        {
            if (myPlayerData != null)
            {
                betButtonFold.SetState(BetButton.BetButtonState.AUTO_COMMAND_ON);

                if (betButtonCall.state == BetButton.BetButtonState.AUTO_COMMAND_ON)
                {
                    betButtonCall.SetState(BetButton.BetButtonState.AUTO_COMMAND_OFF);
                }

                AutoAction autoAction = new AutoAction(this.actionResult.TableUuid, this.actionResult.GameUuid, PlayerGameActionType.FOLD, myPlayerData.ActionCount);
                PlayerPreferences.AddAutoAction(autoAction);
                return;

            }

        }

        if (betButtonFold.state == BetButton.BetButtonState.AUTO_COMMAND_ON)
        {
            betButtonFold.SetState(BetButton.BetButtonState.AUTO_COMMAND_OFF);
            PlayerPreferences.RemoveAutoActionForTable(getTableUuid());
            return;
        }

        if (betButtonFold.state == BetButton.BetButtonState.ENABLED)
        {
            PerformFoldAction();

        }
    }

    //ali klikom na dugme ili auto akcije unapred postavljena
    private void PerformFoldAction()
    {
        mTablesController.HideCounterOnLocalUserAction(getTableUuid());
        if (dialogPineappleDiscardCard.IsOpen())
        {
            //  Debug.Log("Zatvaram iz Folda!!!");
            dialogPineappleDiscardCard.Hide();

        }
        InactivateAllBetButtons();
        CloseRaisePanels();
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        apiClient.PerformAction(new UserAction(PlayerGameActionType.FOLD, getTableUuid(), null), null, null);

    }


    //da li igrac ima para da ovoliko podigne
    public bool isAllowedRaiseValueDiff(decimal valueDiff)
    {

        if (valueDiff >= minRaiseDiff && valueDiff <= maxRaiseDiff)
            return true;
        else
            return false;
    }


    public bool TrySetRaiseDiffValueFromExternal(decimal extValueDiff)
    {
        if (extValueDiff >= minRaiseDiff && extValueDiff <= maxRaiseDiff)
        {

            currentRaiseDiff = extValueDiff;
            currentRaiseAbs = extValueDiff + GetMyPotsOnTable();
            currentRaiseAc = currentRaiseAbs - callValueAbs;

            sliderRaise.onValueChanged.RemoveAllListeners();
            sliderRaise.value = (float)currentRaiseDiff;// currentRaiseAbs
            sliderRaise.onValueChanged.AddListener(OnSliderValueChanged);

            SetRaiseButtonValue();

            return true;
        }
        else
        {

            if (extValueDiff > maxRaiseDiff)
            {
                //preterao je, stavi maksimalnu vrednost
                currentRaiseDiff = maxRaiseDiff;
                currentRaiseAbs = maxRaiseAbs;
                currentRaiseAc = maxRaiseAc;


                sliderRaise.onValueChanged.RemoveAllListeners();
                sliderRaise.value = (float)currentRaiseDiff;// currentRaiseAbs
                sliderRaise.onValueChanged.AddListener(OnSliderValueChanged);

                SetRaiseButtonValue();

                return false;

            }

            else
            {

                currentRaiseAbs = minRaiseAbs;
                currentRaiseAc = minRaiseAc;
                currentRaiseDiff = currentRaiseAbs - GetMyPotsOnTable();

                sliderRaise.onValueChanged.RemoveAllListeners();
                sliderRaise.value = (float)currentRaiseDiff;// currentRaiseAbs
                sliderRaise.onValueChanged.AddListener(OnSliderValueChanged);

                SetRaiseButtonValue();

                return false;
            }

        }
    }

    //kada hocu raise za full pot i slicno
    public bool TrySetValueFromExternalAc_FOR_DELETE(decimal valueAc)
    {
        return TrySetValueFromExternalAbs_FOR_DELETE(callValueAbs + valueAc);
    }

    //ovu funkciju pozivaju eksterni paneli, number pad i raisePanel2
    public bool TrySetValueFromExternalAbs_FOR_DELETE(decimal valueAbs)
    {
        if (valueAbs >= minRaiseAbs && valueAbs <= maxRaiseAbs)
        {

            currentRaiseAbs = valueAbs;
            currentRaiseAc = currentRaiseAbs - callValueAbs;
            currentRaiseDiff = currentRaiseAbs - GetMyPotsOnTable();

            sliderRaise.onValueChanged.RemoveAllListeners();
            sliderRaise.value = (float)currentRaiseDiff;// currentRaiseAbs
            sliderRaise.onValueChanged.AddListener(OnSliderValueChanged);

            SetRaiseButtonValue();

            return true;
        }
        else
        {

            if (valueAbs > maxRaiseAbs)
            {
                //preterao je, stavi maksimalnu vrednost
                currentRaiseAbs = maxRaiseAbs;
                currentRaiseAc = maxRaiseAc;
                currentRaiseDiff = currentRaiseAbs - GetMyPotsOnTable();

                sliderRaise.onValueChanged.RemoveAllListeners();
                sliderRaise.value = (float)currentRaiseDiff;// currentRaiseAbs
                sliderRaise.onValueChanged.AddListener(OnSliderValueChanged);

                SetRaiseButtonValue();

                return false;

            }

            else
            {

                currentRaiseAbs = minRaiseAbs;
                currentRaiseAc = minRaiseAc;
                currentRaiseDiff = currentRaiseAbs - GetMyPotsOnTable();

                sliderRaise.onValueChanged.RemoveAllListeners();
                sliderRaise.value = (float)currentRaiseDiff;// currentRaiseAbs
                sliderRaise.onValueChanged.AddListener(OnSliderValueChanged);

                SetRaiseButtonValue();

                return false;
            }

        }

    }

    void CloseRaisePanels()
    {
        raisePanelNumberPad.SetState(PanelState.CLOSED);
        raisePanel2.SetState(PanelState.CLOSED);
    }



    #region "Auto actions"

    
    public Boolean CanSetAutoAction(TableGameStatus state, PlayerData myPlayerData)
    {
        if (myPlayerData == null)
            return false;

        if (state == TableGameStatus.WAITING_FOR_PLAYERS
            || state == TableGameStatus.UNKNOWN
            || state == TableGameStatus.SHOWDOWN
            || state == TableGameStatus.SHOW_WINNERS
            || state == TableGameStatus.END_GAME)
        {
            return false;
        }

        return true;

    }

   
    //kada dodjemo na sto, ukoliko je korisnik vec izabrao akciju, da ponovo podesimo stanje toggle kontrola
    public void SetAutoActionStateForTable(TableGameActionResult actionResult, TableGameStatus state, PlayerData myPlayerData)
    {
        // Add null safety checks
        if (actionResult == null || myPlayerData == null)
        {
            Debug.LogWarning("SetAutoActionStateForTable: actionResult or myPlayerData is null");
            return;
        }

        if (string.IsNullOrEmpty(actionResult.TableUuid))
        {
            Debug.LogWarning("SetAutoActionStateForTable: TableUuid is null or empty");
            return;
        }

        //ukljuci toggle za auto akciju ako je vec bilo postavljeno za ovu partiju
        if (MyPlayerCanCheck(actionResult, myPlayerData) == false)
        {
            betButtonCall.SetState(BetButton.BetButtonState.INNACTIVE);
        }

        Debug.Log("ponovo podesavam vrednost toggle dugmica 2");

        AutoAction autoAction = PlayerPreferences.GetAutoActionForTable(actionResult.TableUuid);
        if (autoAction == null)
        {
            Debug.Log("SetAutoActionStateForTable: No auto action found for table " + actionResult.TableUuid);
            return;
        }

        if (autoAction.gameUuid != actionResult.GameUuid)
        {
            Debug.Log("nije ista game uuid");
            //nije ista igra, obrisi auto akciju
            PlayerPreferences.RemoveAutoActionForTable(actionResult.TableUuid);
            return;
        }
        
        //ista je igra nadji player action count;
        if (autoAction.playerServerActionCount != myPlayerData.ActionCount)
        {
            //bio je verovatno gubitak konekcije, count se ne poklapa, ignorisi
            PlayerPreferences.RemoveAutoActionForTable(actionResult.TableUuid);
            return;
        }

        //ako ima auto akciju check, ali moze da uradi call!!! ukloni akciju
        if (autoAction.type == PlayerGameActionType.CHECK && MyPlayerCanCheck(actionResult, myPlayerData) == false)
        {
            Debug.Log("sklanjam auto akciju jer nema opcije Check");
            PlayerPreferences.RemoveAutoActionForTable(actionResult.TableUuid);
            return;
        }

        Debug.Log("3a");

        //ok, sad vrati izabrano dugme
        if (autoAction.type == PlayerGameActionType.FOLD)
        {
            betButtonFold.SetState(BetButton.BetButtonState.AUTO_COMMAND_ON);
        }
        else if (autoAction.type == PlayerGameActionType.CHECK && MyPlayerCanCheck(actionResult, myPlayerData))
        {
            betButtonCall.SetState(BetButton.BetButtonState.AUTO_COMMAND_ON);
        }
        Debug.Log("3b");
    }

    //ovo se okida u trenutku kada igrac postaje aktivan, i okida akciju ako treba
    //vidi da li ima auto akcija zadata za sto,
    //proveri da li je ista partija u pitanju, i da je action counter na istom broju (da nije bio reconnect)
    //vraca true ako je poslata akcija na server

    public static Boolean CheckPerformAutoAction(TableGameActionResult actionResult, PlayerData myPlayerData, bool isActiveTable, BetButtonsController betButtonsController, ApiClient apiClient, MTablesController mTablesController)
    {
        // Add null safety checks
        if (actionResult == null || myPlayerData == null)
        {
            Debug.LogWarning("CheckPerformAutoAction: actionResult or myPlayerData is null");
            return false;
        }

        if (string.IsNullOrEmpty(actionResult.TableUuid))
        {
            Debug.LogWarning("CheckPerformAutoAction: TableUuid is null or empty");
            return false;
        }
     
        AutoAction autoAction = PlayerPreferences.GetAutoActionForTable(actionResult.TableUuid);
        if (autoAction == null)
        {
            Debug.Log("Auto action je null");
            return false;
        }
        Debug.Log("Auto action nije null");

        //odmah ukloni akciju iz dicta, imamo ovde referencu na nju
        PlayerPreferences.RemoveAutoActionForTable(actionResult.TableUuid);

        if (autoAction.gameUuid != actionResult.GameUuid)
        {
            Debug.Log("Nije ista igraaa ignorisem");
            //nije ista igra, ignorisi
            return false;
        }
        //ista je igra nadji player action count;
        
        if (autoAction.playerServerActionCount != myPlayerData.ActionCount )
        {
            Debug.Log("Nije isti server count ignorisem");
            //bio je verovatno gubitak konekcije, count se ne poklapa, ignorisi
            return false;
        }

        //sad mozes da uradis akciju
        string tableUuid = autoAction.tableUuid;
     
        if (autoAction.type == PlayerGameActionType.FOLD)
        {
            //uradi FOLD
            Debug.Log("Check/Perform action -> Radim FOLD");

            if (isActiveTable)
            {
                //ako je aktivan sto u pitanju, uradi disable dugmica i posalji akciju na server
               
               // betButtonsController.FoldClicked();
                betButtonsController.PerformFoldAction();
                return true;
            }
            else
            {
                //ako je akcija za neki drugi sto, samo posalji akciju na server
                apiClient.PerformAction(new UserAction(PlayerGameActionType.FOLD, actionResult.TableUuid, null),
                    (response) => {
                        Debug.Log("ODIGRAO AUTO ACTION, DOBIO ODGOVOR SA SERVERA, ZA TALBE UUID: " + tableUuid);
                        mTablesController.HideCounterOnLocalUserAction(tableUuid);
                    }
                    , null);
                return true;
            }
        }
        else if (autoAction.type == PlayerGameActionType.CHECK)
        {
            //proveri da li moze CHECK, ako moze uradi check
            string activeActions = "";
            GameResult activeActionsGameResult = null;
            
            if (actionResult.GameResults != null)
            {
                foreach (GameResult gameResult in actionResult.GameResults)
                {
                    if (gameResult.Type == GameResultType.ACTIVE_PLAYER_ACTIONS)
                    {
                        activeActionsGameResult = gameResult;
                        break;
                    }
                }
            }

            if (activeActionsGameResult != null)
            {
                activeActions = activeActionsGameResult.Value;

                if (activeActions.ToUpper().Contains("CHECK"))
                {
                    Debug.Log("Check/Perform action -> Radim CHECK");
                    //ispunjeni uslovi za CHECK

                    if (isActiveTable)
                    {
                        //ako je aktivan sto u pitanju, uradi disable dugmica i posalji akciju na server
                        //betButtonsController.CallCheckClicked();
                        betButtonsController.PerformCallCheckClick();
                        return true;
                    }
                    else
                    {
                        //ako je akcija za neki drugi sto, samo posalji akciju na server
                        apiClient.PerformAction(new UserAction(PlayerGameActionType.CHECK, actionResult.TableUuid, null),
                            (response) => {
                                Debug.Log("ODIGRAO AUTO ACTION, DOBIO ODGOVOR SA SERVERA, ZA TALBE UUID: " + tableUuid);
                                mTablesController.HideCounterOnLocalUserAction(tableUuid);
                            }
                            , null);
                        return true;
                    }
                }
            }
        }
        
        return false;
    }

    #endregion

}