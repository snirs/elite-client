using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;
using System;


public class TransitionToShowWinnersTwiceLate : MonoBehaviour
{

    private TableGameActionResult actionResult;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    public GameObject goTextWinningHand; //glavni objekat kojeg pomeramo u ovom resenju, kada prikazujemo donji red poruka ide iznad prvog reda

    public Text textWinningHand1;

    public Text textWinningHand2;

    public GameObject particlesGo;

    public Image[] winningCardsOnMessage;

    public GameObject textWinningHandGo;

    private Pot pot;

    private WinnerHandFinder winnerHandFinder;

    public JackpotController jackpotController;

    public ClearTable clearTable;

    private float textWinningHandYPositionForSecondRow1 = 44;// ovo je kada su iz oba reda karte prikazane//originalna pozicija u TableObjects

    private float textWinningHandYPositionForSecondRow2 = 118; //ovo je kada je ceo prvi red zatamnjen onda moze preko prvog reda

    private Vector3 textWinningHandPositionForSecondRow1;

    private Vector3 textWinningHandPositionForSecondRow2;

    public float timeLeftInSeconds;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        pot = gameObject.GetComponent<Pot>();
        clearTable = gameObject.GetComponent<ClearTable>();
        winnerHandFinder = gameObject.GetComponent<WinnerHandFinder>();

        textWinningHandPositionForSecondRow1 = new Vector3(to.goTextWinningMessageOriginalPosition.x, textWinningHandYPositionForSecondRow1, to.goTextWinningMessageOriginalPosition.z);
        textWinningHandPositionForSecondRow2 = new Vector3(to.goTextWinningMessageOriginalPosition.x, textWinningHandYPositionForSecondRow2, to.goTextWinningMessageOriginalPosition.z);

    }

    public void Perform(TableGameStatus state, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData, float timeLeftInSeconds)
    {
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;
        this.timeLeftInSeconds = timeLeftInSeconds;
        GetComponent<BetButtonsController>().ResetSlider();

        StartCoroutine(PerformInternal());

    }


    void LogWithTime(string message)
    {
        Debug.Log("SW " + (DateTime.Now - timeLog).TotalSeconds + " " + message);
    }

    private Card[] GetCommunityCards(TableGameActionResult actionResult)
    {
        Card[] cards = new Card[5];
        int i = 0;
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.COMMUNITY_CARD)
            {
                cards[i] = Card.getById(int.Parse(gameResult.Value));
                i++;

            }
        }
        return cards;
    }

    private Card[] GetSecondaryCommunityCards(TableGameActionResult actionResult)
    {
        Card[] cards = new Card[5];
        int i = 0;
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.SECOND_COMMUNITY_CARD)
            {
                cards[i] = Card.getById(int.Parse(gameResult.Value));
                i++;

            }
        }
        return cards;
    }

    DateTime timeLog = DateTime.Now;
    //traje 2 sekunde fiksno i 5.4 za svakog vinera (interno svaki je 5.3), na kraju ponekad zove jackpot animaciju koja traje 5? sekundi
    IEnumerator PerformInternal()
    {
        timeLog = DateTime.Now;
        List<PotValue> potValues = tc.GetPotValues(actionResult);

        foreach (PotValue potValue in potValues)
        {
            Debug.Log("Pot value: " + potValue.Index + ", value: " + potValue.Value + " , after commision: " + (potValue.Value - potValue.Commission));
        }

       
  

        // treba da ima dva seta pobednika, za prvi red karata i za drugi
        LogWithTime("start late");
        List<PotWinners> allPotsWithWinnerss = tc.GetWinnersGameResults(actionResult);
        List<PotWinners> firstRowWinners = new List<PotWinners>();
        List<PotWinners> secondRowWinners = new List<PotWinners>();
        foreach (PotWinners pw in allPotsWithWinnerss)
        {
            if (pw.SecondCommunityCards == false)
            {
                Debug.Log("first row pot " + pw.potIndex + " winners with value: " + pw.potValue);
                foreach (UuidWithHand uuidWithHand in pw.WinnersUuidWithHand)
                {
                    Debug.Log("  " + uuidWithHand.Uuid + ", hand ranking: " + uuidWithHand.HandRanking);
                }
                firstRowWinners.Add(pw);
            }
            else
            {
                Debug.Log("second row pot " + pw.potIndex + " winners with value: " + pw.potValue);
                foreach (UuidWithHand uuidWithHand in pw.WinnersUuidWithHand)
                {
                    Debug.Log("  " + uuidWithHand.Uuid + ", hand ranking: " + uuidWithHand.HandRanking);
                }
                secondRowWinners.Add(pw);
            }
        }

        //koliko je ostalo u potu para, nije bitno da li je prvi ili drugi red, ovo je za pot0, pot1 itd....
        decimal[] potRemainingValues = new decimal[potValues.Count];

        //jedan pot u prvom redu  moze da ima jednog pobednika, on dobija pola, u drugom redu moze da ima 2 pobednika, oni dobijaju po 25%
        decimal[] firstRowPotsWinningAmount = new decimal[potValues.Count];//koliko dobija svaki pobednik pota u prvom redu
        decimal[] secondRowPotsWinningAmount = new decimal[potValues.Count];//koliko dobija svaki pobednik pota u drugom redu

        int nrGameWinners = 0;
        foreach (PotWinners potWinners in allPotsWithWinnerss)
        {
            nrGameWinners += potWinners.WinnersUuidWithHand.Count;
        }

        //oduzmi vrednost komisije od svakog pota za pocetak
        foreach (PotValue potValue in potValues)
        {

            Debug.Log("postavljam vrednost pota " + potValue.Index + " na vrendost " + potValue.Value);
           // pot.SetValue(potValue.Value, potValue.Index);

            decimal potRemainingValue = potValue.Value - potValue.Commission;

            //prikazi vrednost pota bez komisije
            pot.SetValue(potRemainingValue, potValue.Index);

            potRemainingValues[potValue.Index] = potRemainingValue;
            decimal halfPotValue = potRemainingValue / 2;

            int countWinners = 0;

            //nadji koliko ima pobednika ovog pota u prvom redu
            foreach (PotWinners potWinners in firstRowWinners)
            {
                if (potWinners.potIndex == potValue.Index)
                {
                    countWinners += potWinners.WinnersUuidWithHand.Count;
                }
            }
            decimal potWinningAmountForFirstRow = halfPotValue / countWinners;
            firstRowPotsWinningAmount[potValue.Index] = potWinningAmountForFirstRow;


            //nadji koliko ima pobednika ovog pota u drugom redu
            countWinners = 0;
            foreach (PotWinners potWinners in secondRowWinners)
            {
                if (potWinners.potIndex == potValue.Index)
                {
                    countWinners += potWinners.WinnersUuidWithHand.Count;
                }
            }
            decimal potWinningAmountForSecondRow = halfPotValue / countWinners;
            secondRowPotsWinningAmount[potValue.Index] = potWinningAmountForSecondRow;
        }


        //pocetak kalkulacije za late
        GameResult jackpotWinnerGr = tc.GetGameResultByType(actionResult, GameResultType.JACKPOT_WINNER);
        bool hasJackpot = jackpotWinnerGr != null;
        float jackpotTime = hasJackpot ? 6 : 0;

        float delayForCleanup = 2; //dve sekunde na pocetku
        float totalServerTime = delayForCleanup + (nrGameWinners * 4.6f) + jackpotTime;

        float expiredTime = totalServerTime - timeLeftInSeconds;

        bool hasTimeForJackpotAnimation = hasJackpot && timeLeftInSeconds > 6.2f;

        int firstWinnerIndexToAnimate = 100;
        bool showWinnerNoAnimation = false;
        int winnerIndexNoAnimation = -1; //ako ima npr. 3 pobednika i imamo vremena za 3., onda drugog prikazi odmah
        float winnerNoAnimationDurationTime = 0; //koliko da bude prikazan prvi pobednik (ako je clerAtEnd da mozemo da ga sakrijemo
        float timeToAnimateWinners = 0;
        if (expiredTime < 2)
        {
            //ima vremena da animiramo sve
            firstWinnerIndexToAnimate = 0;
            showWinnerNoAnimation = false;
            //animationDelay = expiredTime;
        }
        else
        {
            timeToAnimateWinners = timeLeftInSeconds - jackpotTime;// - delayForCleanup;
            int nrWinnersToAnimate = (int)(timeLeftInSeconds / 4.6f);
            winnerIndexNoAnimation = nrGameWinners - nrWinnersToAnimate - 1;
            showWinnerNoAnimation = true;
            firstWinnerIndexToAnimate = winnerIndexNoAnimation + 1;
            winnerNoAnimationDurationTime = (float)(timeToAnimateWinners - nrWinnersToAnimate * 4.6);
        }

        decimal jackpotValueBeforeAward = 0;
        if (jackpotWinnerGr != null)
        {
            JackpotWinner jackpotWinner = JsonConvert.DeserializeObject<JackpotWinner>(jackpotWinnerGr.Value);
            jackpotValueBeforeAward = jackpotWinner.JackpotAmount;
        }
        else
        {
            jackpotValueBeforeAward = actionResult.JackpotPrize;
        }

        if (hasJackpot == false)
        {
            jackpotController.SetValueNoAnimation(jackpotValueBeforeAward);
        }
        else
        {
            if (hasTimeForJackpotAnimation)
            {
                //postavi vrednost omdha pa je animiraj na dnu
                jackpotController.SetValueNoAnimation(jackpotValueBeforeAward);
            }
            else
            {
                //stavi odmah na nulu
                jackpotController.SetValueNoAnimation(0);
            }
        }

        //prvo sacekaj dve sekunde da se prikaze poslednja akcija (fold, check itd)
        if (expiredTime < 2)
            yield return new WaitForSeconds(2 - expiredTime);


        //zatamni secondary cards
        foreach (Image secondaryCard in to.SecondaryCommunityCardsImages)
        {
            secondaryCard.color = (new Color(0.15f, 0.15f, 0.15f));
        }

        //za sve ukupno da znamo ko je poslednji
        int currentGameWinnerIndex = 0;

        //prvi red novo resenje
        foreach (PotWinners potWinners in firstRowWinners)
        {

            int potIndex = potWinners.potIndex;
            int nrPotWinners = potWinners.WinnersUuidWithHand.Count;

            foreach (UuidWithHand uuidWithHand in potWinners.WinnersUuidWithHand)
            {

                decimal dWinningAmount = firstRowPotsWinningAmount[potIndex];

                potRemainingValues[potIndex] -= dWinningAmount;

                int iWinningAmount = (int)dWinningAmount;
                int iRemainingPotValue = (int)potRemainingValues[potIndex];

                bool clearAtEnd = true;
                bool isSecondary = false;
                bool sendAll = false;


                LogWithTime("prolazim kroz pobednika nr. " + currentGameWinnerIndex + " u prvom redu, za pot " + potIndex + ", u potu ostalo " + potRemainingValues[potIndex]);
                
                if (showWinnerNoAnimation && currentGameWinnerIndex == winnerIndexNoAnimation)
                {
                    LogWithTime("prolazim pobednika BEZ ANIMACIJE nr. " + currentGameWinnerIndex + " u prvom redu, za pot " + potIndex + ", u potu ostalo " + potRemainingValues[potIndex]);

                    StartCoroutine(ShowSingleWinnerWithoutAnimation(uuidWithHand, potIndex, firstRowPotsWinningAmount[potIndex], potRemainingValues[potIndex], potWinners, clearAtEnd, isSecondary, sendAll, winnerNoAnimationDurationTime));
                    yield return new WaitForSeconds(winnerNoAnimationDurationTime);
                }
                else if (currentGameWinnerIndex >= firstWinnerIndexToAnimate)
                {
                    LogWithTime("prolazim pobednika SA ANIMACIJOM nr. " + currentGameWinnerIndex + " u prvom redu, za pot " + potIndex + ", u potu ostalo " + potRemainingValues[potIndex]);

                    StartCoroutine(ShowSingleWinner(uuidWithHand, potIndex, firstRowPotsWinningAmount[potIndex], potRemainingValues[potIndex], potWinners, clearAtEnd, isSecondary, sendAll));

                    yield return new WaitForSeconds(4.6f);
                }
                else
                {
                    Debug.Log("preskacem igraca za animaciju, postavljam vrednost pota " + potIndex + " na: " + potRemainingValues[potIndex]);
                    pot.SetValue(potRemainingValues[potIndex], potIndex);
                }

                currentGameWinnerIndex++;

            }
        }

        //vrati svetlost drugom redu, potamni prvi ali samo ako se ne koriste  u drugoj ruci
        //odtamni secondary cards
        foreach (Image secondaryCard in to.SecondaryCommunityCardsImages)
        {
            secondaryCard.color = (Color.white);
        }


        //uporedjujemo koje su iste iz prvog i drugog reda da znamo sta da zatamnimo
        Card[] primaryCommunityCards = GetCommunityCards(actionResult);
        Card[] secondaryCommunityCards = GetSecondaryCommunityCards(actionResult);

        int j = 0;
        foreach (Image primaryCard in to.CommunityCardsImages)
        {
            if (primaryCommunityCards[j] != secondaryCommunityCards[j])
            {
                primaryCard.color = (new Color(0.15f, 0.15f, 0.15f));
            }
            j++;
        }

        //pomeri text winner message
        if (primaryCommunityCards[0] != secondaryCommunityCards[0])
        {
            //ceo prvi red je zatamnjen, stavi preko prvog reda
            to.goTextWinningHand.GetComponent<RectTransform>().anchoredPosition = this.textWinningHandPositionForSecondRow1;
        }
        else
        {
            //stavi poruku iznad drugog reda
            to.goTextWinningHand.GetComponent<RectTransform>().anchoredPosition = this.textWinningHandPositionForSecondRow2;
        }


        //drugi red
        foreach (PotWinners potWinners in secondRowWinners)
        {

            int potIndex = potWinners.potIndex;
            int nrPotWinners = potWinners.WinnersUuidWithHand.Count;

            foreach (UuidWithHand uuidWithHand in potWinners.WinnersUuidWithHand)
            {
                decimal dWinningAmount = secondRowPotsWinningAmount[potIndex];

                potRemainingValues[potIndex] -= dWinningAmount;

                int iWinningAmount = (int)dWinningAmount;
                int iRemainingPotValue = (int)potRemainingValues[potIndex];
                //}

                bool clearAtEnd = false;
                bool isSecondary = true;
                bool sendAll = false;
                //ako je ovo poslednji dobitnik iz pota, posalji mu sve
                if (dWinningAmount > 0.5m && potRemainingValues[potIndex] < 0.1m)
                {
                    sendAll = true;
                }

                ////ako imamo jackpot pobednika obrisi na kraju da se ne bi preklapale animacije
                if ((currentGameWinnerIndex == nrGameWinners - 1) || (jackpotWinnerGr != null))
                {
                    clearAtEnd = true;
                }


               
                clearAtEnd = true;

                LogWithTime("prikazujem pobednika nr. " + currentGameWinnerIndex + " u drugom redu, za pot " + potIndex + ", u potu ostalo " + potRemainingValues[potIndex] + ", sendAll: " + sendAll + ", clearAtAnd: " + clearAtEnd);

               
                if (showWinnerNoAnimation && currentGameWinnerIndex == winnerIndexNoAnimation)
                {
                    LogWithTime("prolazim pobednika BEZ ANIMACIJE nr. " + currentGameWinnerIndex + " u prvom redu, za pot " + potIndex + ", u potu ostalo " + potRemainingValues[potIndex]);

                    StartCoroutine(ShowSingleWinnerWithoutAnimation(uuidWithHand, potIndex, firstRowPotsWinningAmount[potIndex], potRemainingValues[potIndex], potWinners, clearAtEnd, isSecondary, sendAll, winnerNoAnimationDurationTime));
                    yield return new WaitForSeconds(winnerNoAnimationDurationTime);
                }
                else if (currentGameWinnerIndex >= firstWinnerIndexToAnimate)
                {
                    LogWithTime("prolazim pobednika SA ANIMACIJOM nr. " + currentGameWinnerIndex + " u prvom redu, za pot " + potIndex + ", u potu ostalo " + potRemainingValues[potIndex]);

                    StartCoroutine(ShowSingleWinner(uuidWithHand, potIndex, firstRowPotsWinningAmount[potIndex], potRemainingValues[potIndex], potWinners, clearAtEnd, isSecondary, sendAll));

                    yield return new WaitForSeconds(4.6f);
                }
                else
                {
                    Debug.Log("preskacem igraca za animaciju, postavljam vrednost pota " + potIndex + " na: " + potRemainingValues[potIndex]);
                    pot.SetValue(potRemainingValues[potIndex], potIndex);
                }

                currentGameWinnerIndex++;
 

            }
        }


        Debug.Log("zavrsio twice");

        //proveri za jacpot winnere
        if (jackpotWinnerGr != null)
        {

            //sakri community karte
            clearTable.HideCommunityCards();

            JackpotWinner jackpotWinner = JsonConvert.DeserializeObject<JackpotWinner>(jackpotWinnerGr.Value);
            TableSeat tableSeat = tc.GetTableSeatByPlayerUuid(jackpotWinner.WinnerUuid);

            string winnerName = "";
            PlayerData winnerPlayerData = GetPlayerDataByUuid(jackpotWinner.WinnerUuid);
            if (winnerPlayerData != null)
            {
                winnerName = winnerPlayerData.Nickname;
            }

            jackpotController.ShowWinner(tableSeat, winnerName, jackpotWinner.JackpotAmount);
        }

        yield return null;

    }

    


    //na kraju se svi sakrivaju u glavnoj metodi
    //traje 0 sekundi
    void AnimateTextMessage(PlayerData playerData, PotWinners winners, CardWithGameObject[] winningHand)
    {
        foreach (Image card in winningCardsOnMessage)
        {
            card.gameObject.SetActive(false);
        }

        if (winners.Rank == Ranking.AUTO_WIN)
        {
            textWinningHand1.text = playerData.Nickname.ToUpper();
            textWinningHand2.text = "WINS";

        }
        else
        {
            int j = 0;
            for (int i = 0; i < winningHand.Length; i++)
            {
                if (winningHand[i].isImportant)
                {
                    winningCardsOnMessage[j].gameObject.SetActive(true);
                    winningCardsOnMessage[j].sprite = to.allCards[winningHand[i].card.Id];
                    j++;
                }
            }


            textWinningHand1.text = GetWinningHandText(winners, winningHand);
            textWinningHand2.text = playerData.Nickname.ToUpper() + " WINS";
        }

        particlesGo.SetActive(true);
        textWinningHandGo.SetActive(true);

    }


    //traje 0 sekundi
    void AnimateCards(PotWinners winners, TableSeat tableSeat, CardWithGameObject[] winningHand)
    {
        if (winners.Rank == Ranking.AUTO_WIN)
        {

        }
        else
        {
            //zatamni karte za sve ostale igrace
            foreach (TableSeat otherSeat in to.tableSeats)
            {
                if (otherSeat != tableSeat)
                {
                    otherSeat.SetOpenCardsColor(new Color(0.55f, 0.55f, 0.55f));
                }
            }

            foreach (CardWithGameObject result in winningHand)
            {
                if (result.showGlow)
                {
                    //za svaki slucaj, ako je karta sakrivaena iz bilo kog razloga prikaze je
                    result.gameObject.SetActive(true);
                    result.gameObjectGlow.SetActive(true);
                }
                else if (result.showGrey)
                {
                    result.gameObject.GetComponent<Image>().color = new Color(0.55f, 0.55f, 0.55f);
                }

            }

        }


      
    }

    //traje 4.5 sekunde
    IEnumerator AnimatePlayer(TableSeat tableSeat, PlayerData playerData, decimal potValue)
    {
        yield return new WaitForSeconds(1.2f);//sacekaj da mu posalju cipove

        tableSeat.winnerAnimationGo.SetActive(true);
        tableSeat.imagePlayerGlowGo.SetActive(true);

        yield return new WaitForSeconds(0.2f);

        decimal newSum = playerData.Amount + potValue;

        //izmeni mu sumu
        tableSeat.textPlayerRemainingMoney.text = newSum.ToString("0.######");

        yield return new WaitForSeconds(3.1f);


        tableSeat.winnerAnimationGo.SetActive(false);
    }

    //traje dve sekunde i cipovi nastavljaju da se animiraju
    IEnumerator AnimatePot(TableSeat tableSeat, decimal potValue, decimal remainingPotValue, bool sendAll, int potIndex)
    {
        yield return new WaitForSeconds(1.0f);

        //sredi pot koliko ide svakome

        if (sendAll)
        {
            pot.SendAllToPlayer(tableSeat, potIndex);
        }
        else
        {
            pot.SendToPlayer(tableSeat, potIndex, potValue, remainingPotValue);
        }
    }

    //traje 4.6 sekunde, ali poziva druge korutine
    IEnumerator ShowSingleWinner(UuidWithHand uuidWithHand, int potIndex, decimal potValue, decimal remainingPotValue, PotWinners winners, bool clearAtEnd, bool isSecondary, bool sendAll)
    {

        PlayerData playerData = GetPlayerDataByUuid(uuidWithHand.Uuid);
        TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);

        bool isMyPlayer = false;
        if (myPlayerData != null && myPlayerData == playerData)
        {
            isMyPlayer = true;
        }

        CardWithGameObject[] winningHandAll = null;
        CardWithGameObject[] winningHand5 = null;
        if (winners.Rank != Ranking.AUTO_WIN)
        {
            winningHandAll = winnerHandFinder.FindWinningCardsAll(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, isSecondary);
            winningHand5 = winnerHandFinder.FindWinningCards5(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, isSecondary);

        }

        //traje 0 sekundi
        AnimateTextMessage(playerData, winners, winningHand5);

        //traje 0 sekundi
        AnimateCards(winners, tableSeat, winningHandAll);

        //traje 4.5 sekunde
        StartCoroutine(AnimatePlayer(tableSeat, playerData, potValue));

        //traje 2 sekunde
        StartCoroutine(AnimatePot(tableSeat, potValue, remainingPotValue, sendAll, potIndex));

        yield return new WaitForSeconds(4.6f);


        if (clearAtEnd)
        {

            tableSeat.imagePlayerGlowGo.SetActive(false);
            particlesGo.SetActive(false);

            textWinningHandGo.SetActive(false);

            if (winningHandAll != null && winningHandAll.Length > 0)
            {
                foreach (CardWithGameObject result in winningHandAll)
                {
                    result.gameObjectGlow.SetActive(false);
                    result.gameObject.GetComponent<Image>().color = new Color(1f, 1f, 1f);
                }

            }

            //odtamni sve karte
            foreach (TableSeat otherSeat in to.tableSeats)
            {
                if (otherSeat != tableSeat)
                {

                    otherSeat.SetOpenCardsColor(new Color(1f, 1f, 1f));

                }
            }
        }


    }

    //traje 4.6 sekunde, ali poziva druge korutine
    IEnumerator ShowSingleWinnerWithoutAnimation(UuidWithHand uuidWithHand, int potIndex, decimal potValue, decimal remainingPotValue, PotWinners winners, bool clearAtEnd, bool isSecondary, bool sendAll, float duration)
    {

        PlayerData playerData = GetPlayerDataByUuid(uuidWithHand.Uuid);
        TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);

        bool isMyPlayer = false;
        if (myPlayerData != null && myPlayerData == playerData)
        {
            isMyPlayer = true;
        }

        CardWithGameObject[] winningHandAll = null;
        CardWithGameObject[] winningHand5 = null;
        if (winners.Rank != Ranking.AUTO_WIN)
        {
            winningHandAll = winnerHandFinder.FindWinningCardsAll(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, isSecondary);
            winningHand5 = winnerHandFinder.FindWinningCards5(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, isSecondary);

        }

        //traje 0 sekundi
        AnimateTextMessage(playerData, winners, winningHand5);

        //traje 0 sekundi
        AnimateCards(winners, tableSeat, winningHandAll);

        //umesto animate player
        tableSeat.imagePlayerGlowGo.SetActive(true);
        decimal newSum = playerData.Amount + potValue;
        //izmeni mu sumu
        tableSeat.textPlayerRemainingMoney.text = newSum.ToString("0.######");


        //sredi pot koliko ide svakome
        pot.SetValue(remainingPotValue, potIndex);

        Debug.Log("Duration for winner no animation is: " + duration);

        yield return new WaitForSeconds(duration);

        if (clearAtEnd)
        {
            Debug.Log("pokrecem clear at end");
            tableSeat.imagePlayerGlowGo.SetActive(false);
            particlesGo.SetActive(false);

            textWinningHandGo.SetActive(false);

            if (winningHandAll != null && winningHandAll.Length > 0)
            {
                foreach (CardWithGameObject result in winningHandAll)
                {
                    result.gameObjectGlow.SetActive(false);
                    result.gameObject.GetComponent<Image>().color = new Color(1f, 1f, 1f);
                }

            }

            //odtamni sve karte
            foreach (TableSeat otherSeat in to.tableSeats)
            {
                if (otherSeat != tableSeat)
                {

                    otherSeat.SetOpenCardsColor(new Color(1f, 1f, 1f));

                }
            }
        }


    }



    private String GetWinningHandText(PotWinners winner, CardWithGameObject[] cards)
    {

        switch (winner.Rank)
        {
            case Ranking.AUTO_WIN: return "WINNER";
            case Ranking.FLUSH: return "FLUSH";

            case Ranking.FULL_HOUSE: return "FULL HOUSE ";
            case Ranking.HIGH_CARD: return "HIGH CARD ";
            case Ranking.PAIR: return "PAIR ";
            case Ranking.QUADS: return "FOUR OF A KIND ";
            case Ranking.STRAIGHT: return "STRAIGHT";

            case Ranking.STRAIGHT_FLUSH:

                String text = "STRAIGHT FLUSH ";
                String r1 = CardRank.GetByName(winner.HighCardsRanks[0]).Symbol.ToUpper();
                if (r1 == "A")
                    text = "ROYAL FLUSH ";
                return text;

            case Ranking.TRIPS: return "THREE OF A KIND ";
            case Ranking.TWO_PAIRS: return "TWO PAIRS ";
            default: return "WINNER";

        }
    }

    private PlayerData GetPlayerDataByUuid(string uuid)
    {
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.Uuid == uuid)
                return playerData;
        }

        return null;

    }


}
