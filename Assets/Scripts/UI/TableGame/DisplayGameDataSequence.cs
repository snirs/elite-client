using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Prikazujemo bez animacije, trenutno stanje igre
/// Treba da se desi u dva slucaja:
/// 1) Start game, mozda se neki novi igrac prikljucio, a onaj na cekanju vise nije tu
/// 2) Kad udejmo u pola igre, prikazi tekuce stanje, bez animacija
/// </summary>
public class DisplayGameDataSequence : MonoBehaviour
{
    private TableGameActionResult actionResult;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    private Pot pot;

    private PlayerCounterLoop playerCounterLoop;

    private InfoMessageLoop infoMessageLoop;

    private TableGameStatus state;

    public DialogPineappleDiscardCard dialogPineappleDiscardCard;

    public DialogOnceOrTwice dialogOnceOrTwice;

    private GameController2 parentGameConctroller;

    public JackpotController jackpotController;

    public TransitionToShowWinnersLate transitionToShowWinnersLate;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        pot = gameObject.GetComponent<Pot>();
        playerCounterLoop = gameObject.GetComponent<PlayerCounterLoop>();
        infoMessageLoop = gameObject.GetComponent<InfoMessageLoop>();
        transitionToShowWinnersLate = gameObject.GetComponent<TransitionToShowWinnersLate>();
    }

    public void Perform(GameController2 gameController2, TableGameStatus state,  TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData, bool animateJackpot)
    {
        this.parentGameConctroller = gameController2;
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;
        this.state = state;


        GameResult gameResultGameStateCounter = tc.GetGameResultByType(actionResult, GameResultType.GAME_STATE_COUNTER);
        

        ChooseRotation();

        tc.DisplayPlayers(actionResult,state, playersData, myPlayerData);

        SetDealerButtonPosition();


        //ako idemo u show winners ne prikazuj cipove
        bool displayChips = state != TableGameStatus.SHOW_WINNERS;

        if (displayChips)
        {
            DisplayChips();
        }

        DisplayPot();

        ResetAndDisplayCommunityCards();

        ResetAnimatedCardsPositions();

        DisplayInfoMessage();

        SetJackpot(actionResult, animateJackpot);

        SetActivePlayer();

        CheckAddChips(state);

        CheckOnceOrTwice(actionResult, state, playersData, myPlayerData);

        DisplayWinners(actionResult);

        to.currentTableGameUuid = actionResult.TableUuid;
        to.lastGameState = state;
        to.lastGameStateCounter = Int32.Parse( gameResultGameStateCounter.Value);
        to.lastActionResult = actionResult;

    }

    private void CheckOnceOrTwice(TableGameActionResult actionResult, TableGameStatus state, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        if (state == TableGameStatus.ALL_IN_DIALOG)
        {
            foreach (PlayerData playerData in playersData)
            {
                if (myPlayerData != null && playerData.Action != PlayerGameActionType.FOLD && playerData == myPlayerData && playerData.HasAskedForDouble == false)
                {
                    dialogOnceOrTwice.Show(actionResult, PlayerPreferences.GetCurrentTable().Uuid);
                    break;

                }
            }
        }
    }

    private void DisplayWinners(TableGameActionResult actionResult)
    {
        if (state == TableGameStatus.SHOW_WINNERS)
        {
            float timeLeftInSeconds = 0;
            GameResult gTimeLeft = tc.GetGameResultByType(actionResult, GameResultType.GAME_STATE_TIME_LEFT);

            if (gTimeLeft!=null)
            {
                timeLeftInSeconds = float.Parse(gTimeLeft.Value) / 1000;
            }

            if (timeLeftInSeconds> 0.3)
            {
                transitionToShowWinnersLate.Perform(state, actionResult, playersData, myPlayerData, timeLeftInSeconds);
            }
          
        }

    }

    private void ResetAnimatedCardsPositions()
    {
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            tableSeat.ResetAnimatedObjects();
        }
    }

    private void SetJackpot(TableGameActionResult actionResult, bool animateJackpot)
    {
//        Debug.Log("PODESAVAM VREDNOST JACKPOTA: " + actionResult.JackpotPrize);
        if (animateJackpot)
            jackpotController.SetValueWithAnimation(actionResult.JackpotPrize, true);
        else
            jackpotController.SetValueNoAnimation(actionResult.JackpotPrize);
    }

    public bool isPineapple()
    {
        return PlayerPreferences.GetCurrentTable().GameId == 3;
    }


    public void CheckAddChips(TableGameStatus state)
    {
        if (parentGameConctroller.dialogAddChips.activeSelf)
        {
            parentGameConctroller.dialogAddChips.SetActive(false);
        }

        PlayerData myPlayerLeftTemp = tc.FindMyPlayerData(tc.GetLeftPlayersData(actionResult), null);
        parentGameConctroller.SetShowAddChipsButtonState(state, myPlayerData, myPlayerLeftTemp);
    }


    
    private void SetActivePlayer()
    {

        BetButtonsController betButtonsController = GetComponent<BetButtonsController>();
        betButtonsController.Perform(parentGameConctroller, this.state, actionResult, playersData, myPlayerData);

        playerCounterLoop.activeCounters.Clear();// = null;
        playerCounterLoop.Perform(state, actionResult, playersData);
        
    }

    private void ChooseRotation()
    {

        tc.DetermineRotation( myPlayerData);

    }

    private void DisplayPot()
    {

        List<PotValue> potValues = tc.GetPotValues(actionResult);
        pot.SetZeroPotPosition(potValues, false);

        int i = 0;
        if (state == TableGameStatus.SHOW_WINNERS || state == TableGameStatus.END_GAME || state == TableGameStatus.PREFLOP)
        {
            pot.Clear();
        }
        else if (state == TableGameStatus.SHOWDOWN)
        {
            i = 0;
            foreach (PotValue potValue in potValues)
            {
               
                //prikazi punu vrednost pota
                pot.SetValue(potValue.Value, potValue.Index);
               
                i++;
            }

        }
        else
        {
            i = 0;
            foreach (PotValue potValue in potValues)
            {
           
                //prikazi pot round value
                pot.SetValue(potValue.RoundValue, potValue.Index);
             
                i++;
            }
        }

    }


    private void DisplayInfoMessage()
    {
        
        infoMessageLoop.Perform(state, actionResult, playersData, myPlayerData);
    }

    private void ResetAndDisplayCommunityCards()
    {

        for (int i =0; i<to.CommunityCardsImages.Length; i++)
        {
            to.CommunityCardsImages[i].transform.localScale = Vector3.one;
        }

        for (int i = 0; i < to.SecondaryCommunityCardsImages.Length; i++)
        {
            to.SecondaryCommunityCardsImages[i].transform.localScale = Vector3.one;
        }

        GameResult gameResultCC = tc.GetGameResultByType(actionResult, GameResultType.COMMUNITY_CARD);
        if (gameResultCC != null)
        {

            int cardIndex = 0;
            foreach (GameResult gameResult in actionResult.GameResults)
            {
                if (gameResult.Type == GameResultType.COMMUNITY_CARD)
                {

                    Card card = Card.getById(Int32.Parse(gameResult.Value));
                    // show community card on table
                    to.CommunityCardsImages[cardIndex].sprite = to.allCards[card.Id];
                    to.CommunityCardsImages[cardIndex].gameObject.SetActive(true);

                    cardIndex++;
                }
            }
        }



        GameResult gameResultSecCC = tc.GetGameResultByType(actionResult, GameResultType.SECOND_COMMUNITY_CARD);


        if (gameResultSecCC != null)
        {
            //ima drugi red, nadji karte
            List<Card> communityCards = tc.GetCommunityCardsFromGameResults(actionResult);
            List<Card> secondaryCC = tc.GetSecondCommunityCardsFromGameResults(actionResult);

            //smanji i podigni prvi red
            RectTransform rt = to.goCommunityCards.GetComponent<RectTransform>();
            Vector3 startPosition = to.goCommunityCardsOriginalPosition;
            Vector3 endPosition = new Vector3(startPosition.x, TransitionToShowndown.communityCardsYPositionForTwice, startPosition.z);
            rt.anchoredPosition = endPosition;
            rt.localScale = TransitionToShowndown.communityCardsScaleForTwice;


            Debug.Log("Secondary community cards: " + gameResultSecCC.Value);
            int cardIndex = 0;
            foreach (GameResult gameResult in actionResult.GameResults)
            {
                if (gameResult.Type == GameResultType.SECOND_COMMUNITY_CARD)
                {
                    //animiraj samo ako nije ista kao i karta iz prvog reda
                    if (secondaryCC[cardIndex] != (communityCards[cardIndex]))
                    {

                        Card card = Card.getById(Int32.Parse(gameResult.Value));
                        // show community card on table
                        to.SecondaryCommunityCardsImages[cardIndex].sprite = to.allCards[card.Id];
                        to.SecondaryCommunityCardsImages[cardIndex].gameObject.SetActive(true);
                    }

                    cardIndex++;
                }
            }
        }
    }

    private void DisplayChips()
    {
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.RoundBetAmount>0 )
            {
                TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);

                RectTransform position = tableSeat.chipPoint2Go.GetComponent<RectTransform>();

                GameObject chipGo = Instantiate(to.chipPrefab, new Vector3(0, 0, 0), Quaternion.identity, tableSeat.transform);
                chipGo.name = "ChipGroup";
                chipGo.transform.SetAsFirstSibling();

                Chip chip = chipGo.GetComponent<Chip>();
                
                chip.SetPosition(position);
                chip.SetValue(playerData.RoundBetAmount);
            }

        
        }
    }

    private void SetDealerButtonPosition()
    {
        PlayerData dealer = tc.FindDealer(playersData);
        if (dealer != null)
        {
            TableSeat tableSeat = tc.FindPlayerTableSeat(dealer, playersData);
            RectTransform dealerButtonPosition = tableSeat.dealerButtonPosition;// playerGO.transform.Find("DealerButtonPosition").gameObject.GetComponent<RectTransform>();

            //change dealer button parent
            to.dealerButton.transform.parent = tableSeat.transform;//   playerGO.transform;
            to.dealerButton.SetPosition(dealerButtonPosition);
        }

       
    }

   
}

    