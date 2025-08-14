using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;
using System;


public class TransitionToShowWinners : MonoBehaviour
{
    private TableGameActionResult actionResult;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    public Text textWinningHand1;

    public Text textWinningHand2;

    public GameObject particlesGo;

    public Image[] winningCardsOnMessage;

    public GameObject textWinningHandGo;

    private Pot pot;

    private WinnerHandFinder winnerHandFinder;

    public JackpotController jackpotController;

    public TransitionToShowWinnersTwice transitionToShowWinnersTwice;

    public ClearTable clearTable;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        pot = gameObject.GetComponent<Pot>();
        clearTable = gameObject.GetComponent<ClearTable>();
        winnerHandFinder = gameObject.GetComponent<WinnerHandFinder>();
        transitionToShowWinnersTwice = GetComponent<TransitionToShowWinnersTwice>();
    }

    public void Perform(TableGameStatus state, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;
        GetComponent<BetButtonsController>().ResetSlider();


        //secondary je specijalan slucaj gde stuze dve grupe winnera za isti pot!!!!
        List<Card> secondaryCC = tc.GetSecondCommunityCardsFromGameResults(actionResult);
        bool hasSecondary = secondaryCC != null && secondaryCC.Count > 4;
        if (hasSecondary)
            transitionToShowWinnersTwice.Perform(state, actionResult, playersData, myPlayerData);
        else
            StartCoroutine(PerformInternal());

    }


    private PotValue GetPotValueForIndex(List<PotValue> potValues, int index)
    {
        foreach (PotValue potValue in potValues)
        {
            if (potValue.Index == index)
                return potValue;
        }
        return null;
    }


    void LogWithTime(string message)
    {
//        Debug.Log("SW " + (DateTime.Now - timeLog).TotalMilliseconds + " " + message);
    }

    DateTime timeLog = DateTime.Now;
    //traje 2 sekunde fiksno i 5.4 za svakog vinera (interno svaki je 5.3), na kraju ponekad zove jackpot animaciju koja traje 5? sekundi
    IEnumerator PerformInternal()
    {

        timeLog = DateTime.Now;
        LogWithTime("Start");
        bool uncollectedChipsOnTable = pot.UncollectedChipsOnTableExist();

        //moze da ime vise potova
        List<PotValue> potValues = tc.GetPotValues(actionResult);

        //svaki pot moze da ima vise pobednika
        List<PotWinners> allPotsWithWinners = tc.GetWinnersGameResults(actionResult);

        //ukupan broj pobednika
        int nrGameWinners = 0;
        foreach (PotWinners potWinners in allPotsWithWinners)
        {
            nrGameWinners += potWinners.WinnersUuidWithHand.Count;
        }

        //server je oduzeo proviziju i vratio umanjenu vrednost pota
        //collect ce postaviti novu vrednost, sa ili bez animacija
        pot.Collect(actionResult, playersData, myPlayerData, true);


        //ako imamo jackpot vinera, jackpot je vec stigao sa vrednosu 0, onda uzmi vrednost iz nagrade
        GameResult jackpotWinnerGr = tc.GetGameResultByType(actionResult, GameResultType.JACKPOT_WINNER);
        if (jackpotWinnerGr != null)
        {
            JackpotWinner jackpotWinner = JsonConvert.DeserializeObject<JackpotWinner>(jackpotWinnerGr.Value);
            jackpotController.IncrementValue(jackpotWinner.JackpotAmount);
        }
        else
        {
            jackpotController.IncrementValue(actionResult.JackpotPrize);

        }

        //prvo sacekaj dve sekunde da se prikaze poslednja akcija (fold, check itd)
        yield return new WaitForSeconds(2);
        LogWithTime("Sacekiali 2 sekunde da se prikaze poslaenjd akcija");


        int i = 0;

       
        int potWinnerIndex = 0;
        foreach (PotWinners potWinners in allPotsWithWinners)
        {

            PotValue potValue = GetPotValueForIndex(potValues, potWinners.potIndex);

            //ovo ne sme da se desi
            if (potValue == null) continue;

            decimal totalPotValueAfterCommision = potValue.Value - potValue.Commission;

            decimal remainingPotValueFloat = totalPotValueAfterCommision;

            int nrPotWinners = potWinners.WinnersUuidWithHand.Count;

            foreach (UuidWithHand uuidWithHand in potWinners.WinnersUuidWithHand)
            {
                //ako ima samo jedan pobednik, nemoj da brises nista, neka se obrise u EndGame
                bool clearAtEnd = false;

                //ako imamo jackpot pobednika obrisi na kraju da se ne bi preklapale animacije
                if (i < nrGameWinners - 1 || (jackpotWinnerGr!=null))
                {
                    clearAtEnd = true;
                }

                decimal winningAmount = 0;
                int remainingPotValue = 0;
                if (nrPotWinners == 1)
                {
                    winningAmount = potWinners.potValue;
                    remainingPotValueFloat = 0;
                }
                else
                {
                    decimal winningAmountFloat = (potWinners.potValue / potWinners.WinnersUuidWithHand.Count);
                    remainingPotValueFloat -= winningAmountFloat;

                    winningAmount = (int)winningAmountFloat;
                    remainingPotValue = (int)remainingPotValueFloat;
                }


                StartCoroutine(ShowSingleWinner(uuidWithHand, potValue.Index, winningAmount, remainingPotValue, potWinners, clearAtEnd, nrPotWinners));

                yield return new WaitForSeconds(4.6f);
                i++;
                
            }

            potWinnerIndex++;
        }

        LogWithTime("END WINNERS, BEFORE JACKPOT");

        //proveri za jacpot winnere
        if (jackpotWinnerGr != null)
        {

            //sakri community karte
            clearTable.HideCommunityCards();

            JackpotWinner jackpotWinner = JsonConvert.DeserializeObject<JackpotWinner>(jackpotWinnerGr.Value);
            TableSeat tableSeat = tc.GetTableSeatByPlayerUuid(jackpotWinner.WinnerUuid);

            string winnerName = "";
            PlayerData winnerPlayerData = GetPlayerDataByUuid(jackpotWinner.WinnerUuid);
            if (winnerPlayerData!=null)
            {
                winnerName = winnerPlayerData.Nickname;
            }

            jackpotController.ShowWinner(tableSeat, winnerName, jackpotWinner.JackpotAmount);
            LogWithTime("END JACKPOT");
        }


        LogWithTime("END");
        yield return null;

    }

    //na kraju se svi sakrivaju u glavnoj metodi
    //traje 0 sekundi
    void AnimateTextMessage( PlayerData playerData, TableSeat tableSeat, PotWinners winners, CardWithGameObject[] winningHand)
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
    void AnimateCards(PotWinners winners, PlayerData playerData, Boolean isMyPlayer, TableSeat tableSeat, CardWithGameObject[] winningHand)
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
        LogWithTime("START ANIMATE PLAYER");
        yield return new WaitForSeconds(1.2f);//sacekaj da mu posalju cipove

        tableSeat.winnerAnimationGo.SetActive(true);
        tableSeat.imagePlayerGlowGo.SetActive(true);

        yield return new WaitForSeconds(0.2f);

        decimal newSum = playerData.Amount + potValue;

        //izmeni mu sumu
        tableSeat.textPlayerRemainingMoney.text = newSum.ToString("0.######");

        yield return new WaitForSeconds(3.1f);

  
        tableSeat.winnerAnimationGo.SetActive(false);
        LogWithTime("END ANIMATE PLAYER");
    }

    //traje dve sekunde i cipovi nastavljaju da se animiraju
    IEnumerator AnimatePot(int nrPotWinners, TableSeat tableSeat, int potIndex, decimal potValue, decimal remainingPotValue)
    {
        LogWithTime("START ANIMATE POT");
        yield return new WaitForSeconds(1.0f);

        //sredi pot koliko ide svakome

        if (nrPotWinners == 1)
        {
            pot.SendAllToPlayer(tableSeat, potIndex);
        }
        else
        {
            pot.SendToPlayer(tableSeat, potIndex, potValue, remainingPotValue);
        }
        LogWithTime("START SHOW SINGEL WINNER");
    }

    //traje 4.6 sekunde, ali poziva druge korutine
    IEnumerator ShowSingleWinner(UuidWithHand uuidWithHand, int potIndex, decimal potValue, decimal remainingPotValue, PotWinners winners, bool clearAtEnd, int nrPotWinners)
    {
        LogWithTime("START SHOW SINGEL WINNER");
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
            winningHandAll = winnerHandFinder.FindWinningCardsAll(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, false);
            winningHand5 = winnerHandFinder.FindWinningCards5(actionResult, playersData, playerData, winners, uuidWithHand, isMyPlayer, false);

        }

        //traje 0 sekundi
        AnimateTextMessage( playerData,  tableSeat,  winners,  winningHand5);

        //traje 0 sekundi
        AnimateCards( winners,  playerData,  isMyPlayer,  tableSeat, winningHandAll);

        //traje 4.5 sekunde
        StartCoroutine(AnimatePlayer(tableSeat, playerData, potValue));

        //traje 2 sekunde
        StartCoroutine(AnimatePot( nrPotWinners,  tableSeat, potIndex, potValue,  remainingPotValue));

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

        LogWithTime("END SHOW SINGLE WINNER");


    }



    private String GetWinningHandText(PotWinners winner, CardWithGameObject[] cards)
    {

        switch (winner.Rank)
        {
            case Ranking.AUTO_WIN: return "WINNER";
            case Ranking.FLUSH: return "FLUSH";
                
            case Ranking.FULL_HOUSE: return "FULL HOUSE ";
            case Ranking.HIGH_CARD: return"HIGH CARD ";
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
