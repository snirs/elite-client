using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCounterLoop : MonoBehaviour
{

    public class CounterItems
    {
        public TableSeat tableSeat;
        public Image image;
        public PlayerData playerData;

        public CounterItems(TableSeat tableSeat, PlayerData playerData)
        {
            this.tableSeat = tableSeat;
            this.image = this.tableSeat.imagePlayerCounter;
            this.playerData = playerData;
        }
    }

    float speed = 0;

    public static float CLIENT_MAX_TIME = 30; //30 ovo vreme za svaku akciju dolazi sa servera ali ako ne dodje koristi ovu


    //koliko procenata slike da prikazemo, jedanko procentu vremena.
    //posto animiramo poslednju cetvrtinu tekucu vrednost cuvamo u ovoj promenljivoj
    public float desiredFillAmount = 0f; 
    private void Start()
    {

        SetSpeed(CLIENT_MAX_TIME);
    }


    private void SetSpeed(float totalTimeInSeconds)
    {
       
        speed = 1 / totalTimeInSeconds;
    }


    public bool isPineapple()
    {
        return PlayerPreferences.GetCurrentTable().GameId == 3;
    }

    private TableObjects to;

    private TableCommon tc;

    private TableGameStatus state;

    private string tableUuid = "";

    public List<CounterItems> activeCounters = new List<CounterItems>();

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
    }

    public void Perform(TableGameStatus state, TableGameActionResult actionResult, List<PlayerData> playersData)
    {
        this.state = state;
        SetAllTableSeatsCounterFilltoZero();

        //da li je promenjen sto!!!
        bool tableUuidChanged = (actionResult.TableUuid != tableUuid);

        this.tableUuid = actionResult.TableUuid;


        if (this.state == TableGameStatus.ALL_IN_DIALOG)
        {

            GameResult grGameStateTimeLeft = tc.GetGameResultByType(actionResult, GameResultType.GAME_STATE_TIME_LEFT);
            int serverValue = int.Parse(grGameStateTimeLeft.Value);
            float remainingTimeInSeconds = serverValue / 1000f;

            activeCounters.Clear();

            //dodaj countere svima koji nisu odgovorili jos
            foreach (PlayerData playerData in playersData)
            {
                if (playerData.Action!= PlayerGameActionType.FOLD && playerData.HasAskedForDouble == false)
                {
                    TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);

                    if (tableSeat != null)
                    {
                        activeCounters.Add(new CounterItems(tableSeat, playerData));

                    }
                }
            }
            SetSpeed(CLIENT_MAX_TIME);//30 sek za ovu akciju
            //postavi mi counter koliko je jos ostalo
            SetFillForRemainingTime(remainingTimeInSeconds, CLIENT_MAX_TIME);

        }

        else
        {

            if (activeCounters.Count > 1)
                activeCounters.Clear();

            GameResult gameResultTimeLeft = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_TIME_LEFT);
            PlayerData activePlayerData = tc.GetActivePlayerData(playersData);

            //moguce je da nema aktivnog igraca
            if (gameResultTimeLeft == null || activePlayerData == null)
            {

                SetAllTableSeatsCounterFilltoZero();
                desiredFillAmount = 0;
                activeCounters.Clear();

            }
            else
            {
                //imamo aktivnog igraca, a nismo u double all in dijalogu
                if (tableUuidChanged || activeCounters.Count == 0 || (activeCounters.Count == 1 && activePlayerData.Uuid != activeCounters[0].playerData.Uuid))
                {
                    //replace images

                    desiredFillAmount = 0;
                    SetAllTableSeatsCounterFilltoZero();
                    activeCounters.Clear();

                    TableSeat tableSeat = tc.FindPlayerTableSeat(activePlayerData, playersData);

                    if (tableSeat != null)
                    {
                        activeCounters.Add(new CounterItems(tableSeat, activePlayerData));

                    }
                }

                //pogledaj sa servera koliko je ukupno vreme za potez, default 30 za sve, osim za pineaple FLOP kada se dijalog pojavljuje, tada je 20
                GameResult totalPlayerMoveTime = tc.GetGameResultByType(actionResult, GameResultType.TOTAL_PLAYER_MOVE_TIME);
                float maxTime = 30f;
                if (totalPlayerMoveTime != null)
                {
                    float serverMaxTime = int.Parse(totalPlayerMoveTime.Value) / 1000f;
                    maxTime = serverMaxTime;
                    SetSpeed(serverMaxTime);//vreme dolazi u milisekundama
                                            //  Debug.Log("SERVER ACTION TIME: " + serverMaxTime);
                }
                else
                {
                    maxTime = CLIENT_MAX_TIME;

                }

                SetSpeed(maxTime);

                //vreme stize u milisekundama
                int serverValue = int.Parse(gameResultTimeLeft.Value);
                float remainingTimeInSeconds = serverValue / 1000f;
                SetFillForRemainingTime(remainingTimeInSeconds, maxTime);
                //   Debug.Log("PLAYER COUNTER LOOP. rem. time: " + remainingTimeInSeconds + ", max time: " + maxTime + ", speed: " + speed + ", fill amount: " + currentImage.fillAmount);
            }
        }
        

    }
    private void SetAllTableSeatsCounterFilltoZero()
    {
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            tableSeat.imagePlayerCounter.fillAmount = 0;
        }
    }

    private void SetFillAmountToAllCurrentImages(float fillAmount)
    {
        foreach (CounterItems counterItem in activeCounters)
        {
            counterItem.image.fillAmount = fillAmount;
        }
    }

    private void SetFillForRemainingTime(float remainingTime, float maxTime)
    {

//        Debug.Log("counter postavljam fill za remaining time: " + remainingTime + ", max time: " + maxTime);
        float passedTime = maxTime - remainingTime;
        if (passedTime < 0)
            passedTime = 0;
        desiredFillAmount = passedTime * speed;
        foreach (CounterItems counterItem in activeCounters)
        {
            if (counterItem.image != null)
            {
                
                SetImageFillForDesiredFillAmount(counterItem);

            }
        }

    }

    private void SetImageFillForDesiredFillAmount(CounterItems counterItems)
    {
        bool myPlayer = false;
        if (counterItems .playerData!= null && counterItems.playerData.Uuid == PlayerPreferences.GetUser().Uuid)
        {
            myPlayer = true;
        }

        if (desiredFillAmount < 0.8f || myPlayer==false)
        {
            counterItems.image.fillAmount = desiredFillAmount;
        }
        else
        {
            bool blinkState = GetBlinkStateForLastQuartal();
            if (blinkState)
                counterItems.image.fillAmount = desiredFillAmount;
            else
                counterItems.image.fillAmount = 0;
        }

    }


    void FixedUpdate()
    {
       

        desiredFillAmount += Time.fixedDeltaTime * speed;

        foreach (CounterItems counterItems in activeCounters)
        {
               
            SetImageFillForDesiredFillAmount(counterItems);

        }
    }


    //sihnronizovana animacija za countere kada su u zadnjih 25 posto.
    //da bi bilo sihnronizovani 
    public static bool GetBlinkStateForLastQuartal()
    {
        if (DateTime.Now.Millisecond < 400)
            return false;
        return true;
    }
}
