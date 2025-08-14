using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TransitionToStartGame : TransitionBase
{

    public RectTransform dealingStartPosition;
    public Transform dealingStartPositionParent;
    public GameObject hiddenCardBigPrefab;

    public GameController2 gameController;

    public bool isWorking = false; //da znamo da li funkcija jos radi zato sto karte igraca dolaze sa servera malo kasnije
    //ako ne stignu na vreme, druga funkcija ce ih iscrtati

    public TableGameStatus state;

    public void Perform(GameController2 gameController, TableGameStatus state, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        isWorking = true;

        this.state = state;

        this.gameController = gameController;

        SetValues(state, actionResult, playersData, myPlayerData);

        GetComponent<BetButtonsController>().ResetSlider();
      
        StartCoroutine(PerformInternal());
        
    }

    //sa serera su nam vec poslate umanjene sume igraca. Ako je imao 1000, i small blind mu je 5, server je opslao da ima 995
    //ovde vracamo tu sumu, pa je posle animacije korigujemo


    float cardDelay = 0.25f;

    IEnumerator PerformInternal()
    {
        //obrisi sto
        ClearTable clearTable = gameObject.GetComponent<ClearTable>();
        clearTable.Perform();

        tc.DetermineRotation(myPlayerData);

        //ispisi igrace (sume su malo promenjene u odnosu na server)
        //sad je prilika da se novi igraci prikazu
        DisplayPlayers();

        //prikazi poruku
        tc.ShowTopMessage("shuffling", "deck");
        tc.PlaySound(SoundClip.SHUFFLE);

        yield return new WaitForSeconds(2.2f);

        //prikazi poruku
        tc.ShowTopMessage("dealing", "cards");


        //pomeri dealer button
        MoveDealerButton();
        yield return new WaitForSeconds(0.25f);

        //nadji kome prvo delis karte (small bling)
        int dealerIndex = 0;
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.IsDealer)
                break;

            dealerIndex++;
        }

        //deal all cards one by one
        int nrCards = tc.GetNumberOfCardsAtStartForGame(actionResult.GameID);

        MyCards myCards = PlayerCardsCache.GetMyCardsFromCache(actionResult, myPlayerData, state);

        for (int i = 0; i < nrCards; i++)
        {
            for (int j = 0; j < playersData.Count; j++)
            {
                //pomeri tako da prvi bude igrac posle dilera
                //ako ima 4 igraca, diler je na indkesu 1, prvi igra indeks 2
                int index = (dealerIndex + j + 1) % playersData.Count;

                PlayerData playerData = playersData[index];

                TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);

                if (myPlayerData == null || myPlayerData != playerData)
                {

                    AnimateHiddenCard(tableSeat, nrCards - 1 - i);

                }
                else
                {

                    StartCoroutine(AnimateMyPlayerCard(tableSeat, i, myCards));
                    yield return new WaitForSeconds(cardDelay);

                }
            }
        }

        //izbaci cipove na sto
        StartCoroutine(ThrowChips());


        isWorking = false;
        yield return null;

    }
    void DisplayPlayers()
    {

        //ako myPlayer igra igru, prikazi ostale pozicije kao NoPlayer
        //ako myPlayer ne igra omoguci mu sitHere
        if (myPlayerData != null)
        {
            foreach (TableSeat tableSeat in to.tableSeats)
            {
                tableSeat.Set(TableSeatState.NO_PLAYER, null);
            }
        }
        else
        {

            foreach (TableSeat tableSeat in to.tableSeats)
            {
                tableSeat.Set(TableSeatState.SIT_HERE, null);
            }

        }

        foreach (PlayerData playerData in playersData)
        {
            ////VAZNO, procitaj iznad, suma je drugacija nego u stanju ACTIVE_PLAYER
            TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);
            tableSeat.Set(TableSeatState.ACTIVE_PLAYER_START_GAME, playerData);

        }

        if (myPlayerData!=null && myPlayerData.Role == PlayerGameRole.NO_FUNDS)
        {
            ///vec je postavljeno u kontroleru ali hajde i ovde
            TableSeat tableSeat = tc.FindMyPlayerTableSeat();
            tableSeat.Set(TableSeatState.NO_FUNDS_PLAYER, myPlayerData);
        }

    }

    IEnumerator AnimateMyPlayerCard(TableSeat myTableSeat, int index, MyCards myCards)
    {

        if (myCards == null)
            yield return null;

        if (myCards.cards.Count < (index - 1))
            yield return null;

        //find open card
        Image openCard;

        openCard = myTableSeat.myPlayerOpenCardsImages[index];
        
        //find end position
        RectTransform endPosition = openCard.rectTransform;

        //create disposable hiddenCard;
        GameObject newHiddenCardBig = Instantiate(hiddenCardBigPrefab, new Vector3(0, 0, 0), Quaternion.identity, dealingStartPositionParent);


        //set start position
        newHiddenCardBig.GetComponent<RectTransform>().anchoredPosition = dealingStartPosition.anchoredPosition;

        //change parent
        newHiddenCardBig.transform.SetParent(myTableSeat.openCardsGo.transform, true);


        newHiddenCardBig.GetComponent<RectTransform>().pivot = openCard.rectTransform.pivot;

        //postavi kao prvi child da bi bila ispod otvorene karte
        newHiddenCardBig.transform.SetAsFirstSibling();

        //animacija
        StartCoroutine(AnimateCard(newHiddenCardBig.GetComponent<RectTransform>(), endPosition.anchoredPosition, 0.7f, 1f));

        //sacekaj animate open card here
        yield return new WaitForSeconds(cardAnimationTime);

        StartCoroutine(ShowMyPlayerOpenCardWithAnimation(myTableSeat, myCards.cards[index].Id, index));

        //sacekaj da iscrta otvorenu kartu (0.3f)
        yield return new WaitForSeconds(0.5f);

        //unisti hiddenCard
        Destroy(newHiddenCardBig, 0.2f);

        yield return null;

    }

    public IEnumerator ShowMyPlayerOpenCardWithAnimation(TableSeat myTableSeat, int cardId, int cardIndex)
    {
        Vector3 startScale = new Vector3(0f, 0f, 0f);
        Vector3 endScale = new Vector3(1f, 1f, 1f);
        myTableSeat.myPlayerOpenCardsGos[cardIndex].SetActive(true);
        myTableSeat.myPlayerOpenCardsImages[cardIndex].sprite = to.allCards[cardId];


        myTableSeat.myPlayerOpenCardsGos[cardIndex].transform.localScale = startScale;
        float animationTime = 0.3f;
        float elapsedTime = 0f;
        while (elapsedTime < animationTime)
        {
            myTableSeat.myPlayerOpenCardsGos[cardIndex].transform.localScale = Vector3.Lerp(startScale, endScale, (elapsedTime / animationTime));
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        myTableSeat.myPlayerOpenCardsGos[cardIndex].transform.localScale = endScale;
        yield return null;
    }

   

    void AnimateHiddenCard(TableSeat tableSeat, int cardIndex)
    {
        //find small hidden card 
        RectTransform hiddenCardSmall = tableSeat.hiddenCardsGos[cardIndex].GetComponent<RectTransform>();

        //find start position;
        hiddenCardSmall.transform.SetParent(dealingStartPosition, true);


        hiddenCardSmall.anchoredPosition = dealingStartPosition.anchoredPosition;
        hiddenCardSmall.transform.SetParent(tableSeat.hiddenCardsGo.transform, true);

        //find end position
        Vector2 hiddenCardSmallDestination = tableSeat.hiddenCardsAnchoredPositions[cardIndex];   //tableSeat.hiddenCardsGo.transform.Find("HiddenCardSmallPosition").gameObject.GetComponent<RectTransform>();

        StartCoroutine(AnimateCard(hiddenCardSmall, hiddenCardSmallDestination, 1, 1));
    }

   
    private float cardAnimationTime = 0.4f;

    IEnumerator AnimateCard(RectTransform hiddenCard, Vector2 destination, float startScale, float _endScale)
    {

        tc.PlaySound(SoundClip.DEAL_CARD);
        hiddenCard.gameObject.SetActive(true);

        Vector2 startPosition = hiddenCard.anchoredPosition;
        Vector2 endPosition = destination;

        Vector3 startScaleVector = new Vector3(startScale, startScale, startScale);
        Vector3 endScale = new Vector3(_endScale, _endScale, _endScale);

        float startRotation = 120;

        float elapsedTime = 0;


        CanvasGroup canvasGroup = hiddenCard.GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0.1f;
        while (elapsedTime < cardAnimationTime)
        {
            hiddenCard.anchoredPosition = Vector2.Lerp(startPosition, endPosition, (elapsedTime / cardAnimationTime));
            if (startScale != 1)
            {
                hiddenCard.localScale = Vector3.Lerp(startScaleVector, endScale, (elapsedTime / cardAnimationTime));
            }
            float rotation = Mathf.Lerp(startRotation, 0, elapsedTime / cardAnimationTime);

            hiddenCard.localEulerAngles = new Vector3(0, 0, rotation);// = Quaternion.Euler   // Quaternion.Lerp(startRotation, endRotation, (elapsedTime / animationTime));

            canvasGroup.alpha = Mathf.Lerp(0.1f, 1f, elapsedTime / cardAnimationTime);

            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        hiddenCard.anchoredPosition = endPosition;
        hiddenCard.localScale = endScale;
        hiddenCard.localEulerAngles = new Vector3(0, 0, 0);


        yield return null;
    }

    private void MoveDealerButton()
    {
        PlayerData dealer = tc.FindDealer(playersData);
        TableSeat tableSeat = tc.FindPlayerTableSeat(dealer, playersData);
        RectTransform dealerButtonNextPosition = tableSeat.dealerButtonPosition;
       
        to.dealerButton.transform.SetParent(tableSeat.transform, true);

        to.dealerButton.Move(dealerButtonNextPosition, 0.4f, false, false, null);
    }

    IEnumerator ThrowChips()
    {
        //throw small blind chips
        PlayerData smallBlindPD = tc.FindPlayerDataByRole(PlayerGameRole.SMALL_BLIND, playersData);
        tc.PlayerThrowChips(smallBlindPD, playersData, actionResult.SmallBlind);
        TableSeat tableSeat  = tc.FindPlayerTableSeat(smallBlindPD, playersData);
        tableSeat.textPlayerRemainingMoney.text = smallBlindPD.Amount.ToString("0.######");
     
        //throw big blind chips
        yield return new WaitForSeconds(0.4f);
        PlayerData bigBlindPD = tc.FindPlayerDataByRole(PlayerGameRole.BIG_BLIND, playersData);
        tc.PlayerThrowChips(bigBlindPD, playersData, actionResult.BigBlind);

        tableSeat = tc.FindPlayerTableSeat(bigBlindPD, playersData);
        tableSeat.textPlayerRemainingMoney.text = bigBlindPD.Amount.ToString("0.######");

       
        yield return new WaitForSeconds(0.2f);
        //cipovi novih igraca
        foreach (PlayerData playerData in playersData)
        {
            if (playerData != smallBlindPD && playerData != bigBlindPD)
            {
                if (playerData.RoundBetAmount > 0)
                {
                    //novi igrac, placa ulazak
                    tc.PlayerThrowChips(playerData, playersData, playerData.RoundBetAmount);


                    tableSeat = tc.FindPlayerTableSeat(playerData, playersData);
                    tableSeat.textPlayerRemainingMoney.text = playerData.Amount.ToString("0.######");
                    yield return new WaitForSeconds(0.2f);
                }
            }
        }
    }
}