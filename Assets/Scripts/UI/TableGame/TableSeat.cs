using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TableSeat : MonoBehaviour
{

    public PlayerData playerData;

    public GameObject imageSilhouetteGo;
    public Image imageSilhouette;

    public GameObject imageChair;
    public GameObject imageSitHereGo;

    public GameObject imagePlayerCounterGo;
    public Image imagePlayerCounter;

    public GameObject imageFlagGo;
    public Image imageFlag;

    public GameObject hiddenCardsGo;
    public GameObject[] hiddenCardsGos;
    public Image[] hiddenCardsImages;
    public RectTransform[] hiddenCardsRectTransforms;
    public Vector2[] hiddenCardsAnchoredPositions;
  
    public GameObject winnerAnimationGo;
  
    public GameObject openCardsGo;
    public GameObject myPlayerOpenCardsGo;

    public GameObject[] openCardsGos;
    public Image[] openCardsImages;
    public GameObject[] openCardsGlowGos;

    public GameObject[] myPlayerOpenCardsGos;
    public Image[] myPlayerOpenCardsImages;
    public GameObject[] myPlayerOpenCardsGlowGos;

    //for my Player
    public GameObject hiddenCardBigPrefab;

    public GameObject dealer;

    public ChatCloud chatCloud;

    public GameObject imagePlayerGlowGo;

    public GameObject textPlayerNameGo;
    public Text textPlayerName;
    public GameObject textPlayerRemainingMoneyGo;
    public Text textPlayerRemainingMoney;

    public GameObject textFoldGo;
    public GameObject textNewPlayerGo;
    public GameObject textPlayerLeftGo;

    public GameObject chipPoint1Go;
    public GameObject chipPoint2Go;

    public RectTransform dealerButtonPosition;

    public TableObjects to;

    public TableCommon tc;

    public TableSeatState state;

    private Color disabedColor  = new Color(0.44f, 0.44f, 0.44f);

    private const int MAX_CARDS = 4; //ima 4 karte, holdem i pineapple koriste manje

    public bool isMyPlayerSeat = false; //ovo se odnosi na donje meste, to ne znaci da myPlayersedi tu

    public void Awake()
    {
       
        String name = this.gameObject.name;
        String parent = transform.parent.gameObject.name;

        imageSilhouetteGo = transform.Find("ImageSilhouette").gameObject;
        imageSilhouette = imageSilhouetteGo.GetComponent<Image>();

        imageSitHereGo = transform.Find("ImageSitHere").gameObject;

        imagePlayerGlowGo = transform.Find("ImagePlayerGlow").gameObject;

        hiddenCardsGo = transform.Find("HiddenCards").gameObject;  //uvek vidljiv

        hiddenCardsGos  = new GameObject[MAX_CARDS];
        hiddenCardsImages = new Image[MAX_CARDS];
        hiddenCardsAnchoredPositions = new Vector2[MAX_CARDS];
        hiddenCardsRectTransforms = new RectTransform[MAX_CARDS];

        for (int i =0; i< MAX_CARDS; i++)
        {
            hiddenCardsGos[i] = hiddenCardsGo.transform.Find("HiddenCard" + (i+1).ToString()).gameObject;
            hiddenCardsImages[i] = hiddenCardsGos[i].GetComponent<Image>();
            hiddenCardsRectTransforms[i] = hiddenCardsGos[i].GetComponent<RectTransform>();
            hiddenCardsAnchoredPositions[i] = hiddenCardsGos[i].GetComponent<RectTransform>().anchoredPosition;
        }

        //nadji standardne otvorene karte (kada myPlayer nije na tom mestu)
        Table currentTable = PlayerPreferences.GetCurrentTable();
        openCardsGo = transform.Find("OpenCards").gameObject;

        openCardsGos = new GameObject[MAX_CARDS];
        openCardsGlowGos = new GameObject[MAX_CARDS];
        openCardsImages = new Image[MAX_CARDS];

        for (int i = 0; i < MAX_CARDS; i++)
        {
            openCardsGos[i] = openCardsGo.transform.Find("OpenCard" + (i + 1).ToString()).gameObject;
            openCardsImages[i] = openCardsGos[i].GetComponent<Image>();

            openCardsGlowGos[i] = openCardsGo.transform.Find("OpenCard" + (i + 1).ToString() + "Glow").gameObject;
            
        }

        Transform myPlayerOpenCardsTr = transform.Find("OpenCardsMyPlayer");
        if (myPlayerOpenCardsTr != null)
        {
            //ovo ne znaci da je player stvarno tu
            isMyPlayerSeat = true;

            //nadji uvecane otvorene karte
            myPlayerOpenCardsGo = myPlayerOpenCardsTr.gameObject;

            myPlayerOpenCardsGos = new GameObject[MAX_CARDS];
            myPlayerOpenCardsGlowGos = new GameObject[MAX_CARDS];
            myPlayerOpenCardsImages = new Image[MAX_CARDS];

            for (int i = 0; i < MAX_CARDS; i++)
            {
                myPlayerOpenCardsGos[i] = myPlayerOpenCardsGo.transform.Find("OpenCard" + (i + 1).ToString()).gameObject;
                myPlayerOpenCardsImages[i] = myPlayerOpenCardsGos[i].GetComponent<Image>();
                myPlayerOpenCardsGlowGos[i] = myPlayerOpenCardsGo.transform.Find("OpenCard" + (i + 1).ToString() + "Glow").gameObject;

            }

        }


        imagePlayerCounterGo = transform.Find("ImagePlayerCounter").gameObject;
        imagePlayerCounter = imagePlayerCounterGo.GetComponent<Image>();

        imageFlagGo = transform.Find("ImageFlag").gameObject;
        imageFlag = imageFlagGo.GetComponent<Image>();

        textPlayerRemainingMoneyGo = transform.Find("TextRemainingMoney").gameObject;
        textPlayerRemainingMoney = textPlayerRemainingMoneyGo.transform.Find("Text") .GetComponent<Text>();

        textPlayerNameGo = transform.Find("TextPlayerName").gameObject;
        textPlayerName = textPlayerNameGo.GetComponent<Text>();

        textFoldGo = transform.Find("TextFold").gameObject;
        textPlayerLeftGo = transform.Find("TextLeft").gameObject;
        textNewPlayerGo = transform.Find("TextNewPlayer").gameObject;

        chipPoint1Go = transform.Find("ChipPoint1").gameObject;
        chipPoint2Go = transform.Find("ChipPoint2").gameObject;

        winnerAnimationGo = transform.Find("WinnerAnimation").gameObject;

        dealerButtonPosition = transform.Find("DealerButtonPosition").gameObject.GetComponent<RectTransform>();

        chatCloud = transform.Find("ChatCloud").gameObject.GetComponent<ChatCloud>();

        Set(TableSeatState.NO_PLAYER, null);



    }

    //ako je aplikacij eprekinuta u trenutku animacije, zatvrene karte nisu stigle na svoje originalno mesto (prebacene su kod dilera pa odatle na staro mesto)
    //vrati ih na originlano mesto
    public void ResetAnimatedObjects()
    {

        for (int i = 0; i < 4; i++)
        {
           hiddenCardsRectTransforms[i].anchoredPosition = hiddenCardsAnchoredPositions[i];
            hiddenCardsRectTransforms[i].parent = hiddenCardsGo.transform;
            hiddenCardsRectTransforms[i].localScale = Vector3.one;
            hiddenCardsRectTransforms[i].rotation = Quaternion.identity;
            hiddenCardsGos[i].GetComponent<CanvasGroup>().alpha = 1;
        }

        for (int i =0; i< openCardsImages.Length; i++)
        {
            openCardsImages[i].transform.localScale = Vector3.one;
        }
       

        if (myPlayerOpenCardsGos != null)
        {
            for (int i = 0; i < myPlayerOpenCardsGos.Length; i++)
            {
                myPlayerOpenCardsGos[i].transform.localScale = Vector3.one;
            }
        }
    }

    public void SetChatCloudMessage(string message)
    {
        chatCloud.SetMessage(message);
    }

    public void UpdatePlayerRemainingMoney(decimal amount)
    {
        textPlayerRemainingMoney.text = amount.ToString("0.##");
    }

    public int GetNrHiddenCardsShown()
    {
        int i = 0;
        foreach (GameObject hiddenCard in hiddenCardsGos)
        {
            if (hiddenCard.activeSelf) i++;
        }
        return i;
    }

    public void DiscardThirdHiddenCardForPineapple()
    {
        StartCoroutine(AnimateHiddenDiscardCarBackToDealer());
    }

    public void MarkPineappleDiscarderCard(MyCards myCards)
    {
        //prodji kroz sve tri otvorene karte
        for (int i=0; i<3; i++)
        {
            Image image = myPlayerOpenCardsImages[i];
            GameObject go = myPlayerOpenCardsGos[i];

            bool enableThisCard = false;
            for (int j=0; j< myCards.cards.Count; j++)
            {
                int cardId = myCards.cards[j].Id;
                if (image.sprite == to.allCards[cardId])
                {
                    enableThisCard = true;
                    break;
                }
            }

            if (enableThisCard)
            {
                image.color = Color.white;
            }
            else
            {
                StartCoroutine(AnimateMyPlayerDiscardCarBackToDealer(image, go,i));
                break;
            }
            
        }

    }



    IEnumerator AnimateMyPlayerDiscardCarBackToDealer(Image image, GameObject go, int index)
    {

        go.SetActive(false);
        GameObject newHiddenCardBig = Instantiate(hiddenCardBigPrefab, new Vector3(0, 0, 0), Quaternion.identity, myPlayerOpenCardsGo.transform);

        newHiddenCardBig.SetActive(true);
        newHiddenCardBig.GetComponent<RectTransform>().anchoredPosition = go.GetComponent<RectTransform>().anchoredPosition;

        newHiddenCardBig.transform.parent = dealer.transform;

        Vector2 startPosition = newHiddenCardBig.GetComponent<RectTransform>().anchoredPosition;
        Vector2 endPosition = new Vector2(0,0);

        Vector3 startScaleVector = new Vector3(1f, 1f, 1f);
        Vector3 endScale = new Vector3(0.2f, 0.2f, 0.2f);
        float elapsedTime = 0;
        float cardAnimationTime = 0.5f;
        CanvasGroup canvasGroup = newHiddenCardBig.GetComponent<CanvasGroup>();

        while (elapsedTime < cardAnimationTime)
        {
            newHiddenCardBig.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(startPosition, endPosition, (elapsedTime / cardAnimationTime));
            newHiddenCardBig.GetComponent<RectTransform>().localScale = Vector3.Lerp(startScaleVector, endScale, (elapsedTime / cardAnimationTime));

            float rotation = Mathf.Lerp(0, 120, elapsedTime / cardAnimationTime);

            newHiddenCardBig.GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, rotation);// = Quaternion.Euler   // Quaternion.Lerp(startRotation, endRotation, (elapsedTime / animationTime));

            canvasGroup.alpha = Mathf.Lerp(1f, 0.1f, elapsedTime / cardAnimationTime);
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        GameObject.Destroy(newHiddenCardBig);


        //sad postavi prve dve karte vidljive a trecu skloni
        if (index == 0)
        {
            myPlayerOpenCardsImages[0].sprite = myPlayerOpenCardsImages[1].sprite;
            myPlayerOpenCardsImages[1].sprite = myPlayerOpenCardsImages[2].sprite;

            myPlayerOpenCardsGos[0].SetActive(true);
            myPlayerOpenCardsGos[1].SetActive(true);
            myPlayerOpenCardsGos[2].SetActive(false);
        }
        else if(index == 1)
        {
            myPlayerOpenCardsImages[1].sprite = myPlayerOpenCardsImages[2].sprite;

            myPlayerOpenCardsGos[0].SetActive(true);
            myPlayerOpenCardsGos[1].SetActive(true);
            myPlayerOpenCardsGos[2].SetActive(false);
        }
        else
        {
            myPlayerOpenCardsGos[2].SetActive(false);
        }


        yield return null;
    }


    IEnumerator AnimateHiddenDiscardCarBackToDealer()
    {
        GameObject original = hiddenCardsGos[2];

        GameObject hiddenCardClone = Instantiate(original, new Vector3(0, 0, 0), Quaternion.identity, hiddenCardsGos[2].transform.parent);

        hiddenCardClone.GetComponent<RectTransform>().anchoredPosition = original.GetComponent<RectTransform>().anchoredPosition;
        original.SetActive(false);

        hiddenCardClone.SetActive(true);
 
        hiddenCardClone.transform.parent = dealer.transform;

        Vector2 startPosition = hiddenCardClone.GetComponent<RectTransform>().anchoredPosition;
        Vector2 endPosition = new Vector2(0, 0);

        Vector3 startScaleVector = new Vector3(1f, 1f, 1f);
        Vector3 endScale = new Vector3(0.2f, 0.2f, 0.2f);
        float elapsedTime = 0;
        float cardAnimationTime = 0.5f;
        CanvasGroup canvasGroup = hiddenCardClone.GetComponent<CanvasGroup>();

        while (elapsedTime < cardAnimationTime)
        {
            hiddenCardClone.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(startPosition, endPosition, (elapsedTime / cardAnimationTime));
            hiddenCardClone.GetComponent<RectTransform>().localScale = Vector3.Lerp(startScaleVector, endScale, (elapsedTime / cardAnimationTime));

            float rotation = Mathf.Lerp(0, 120, elapsedTime / cardAnimationTime);

            hiddenCardClone.GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, rotation);// = Quaternion.Euler   // Quaternion.Lerp(startRotation, endRotation, (elapsedTime / animationTime));

            canvasGroup.alpha = Mathf.Lerp(1f, 0.1f, elapsedTime / cardAnimationTime);
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        GameObject.Destroy(hiddenCardClone);

        yield return null;
    }

    public void Set(TableSeatState state, PlayerData playerData)
    {
        
        this.state = state;
        this.playerData = playerData;

        switch (state)
        {
            case TableSeatState.ACTIVE_PLAYER:
                SetActivePlayer();
                break;
            case TableSeatState.ACTIVE_PLAYER_START_GAME:
                SetActivePlayerStartGame();
                break;
            case TableSeatState.NEW_PLAYER:
                SetNewPlayer();
                break;
            case TableSeatState.NO_PLAYER:
                SetNoPlayer();
                break;
            case TableSeatState.PLAYER_LEFT:
                SetPlayerLeft();
                break;
            case TableSeatState.NO_FUNDS_PLAYER:
                SetNoFundsPlayer();
                break;
            case TableSeatState.SIT_HERE:
                SetSitHere();
                break;
            case TableSeatState.FOLD:
                SetFold();
                break;
   
            case TableSeatState.SHOW_OPEN_CARDS_MY_PLAYER:
                SetShowOpenCards(true);
                break;
            case TableSeatState.SHOW_OPEN_CARDS_OTHER_PLAYER:
                SetShowOpenCards(false);
                break;
            case TableSeatState.END_GAME:
                SetEndGame();
                break;

        }
    }

    public void SetOpenCardsColor(Color color)
    {
        for (int i = 0; i < MAX_CARDS; i++)
        {
            openCardsImages[i].color = color;
        }

        if (myPlayerOpenCardsGo != null)
        {
            for (int i = 0; i < MAX_CARDS; i++)
            {

                myPlayerOpenCardsImages[i].color = color;
            }
        }
    }

    private void HideAllCards()
    {
        for (int i = 0; i < MAX_CARDS; i++)
        {
            hiddenCardsGos[i].SetActive(false);
        }


        for (int i = 0; i < MAX_CARDS; i++)
        {
            openCardsGos[i].SetActive(false);
            openCardsGlowGos[i].SetActive(false);
            openCardsImages[i].color = new Color(1f, 1f, 1f);
        }

        if (myPlayerOpenCardsGo != null)
        {
            for (int i = 0; i < MAX_CARDS; i++)
            {
                myPlayerOpenCardsGos[i].SetActive(false);
                myPlayerOpenCardsGlowGos[i].SetActive(false);
                myPlayerOpenCardsImages[i].color = new Color(1f, 1f, 1f);
            }
        }
    }


    private void SetEndGame()
    {

       
        HideAllCards();

        imageSilhouette.color = new Color(1, 1, 1, 1f);

        imagePlayerGlowGo.SetActive(false);

        textFoldGo.SetActive(false);

        imagePlayerCounter.fillAmount = 0;
   
    }

    public bool isPineapple()
    {
        return PlayerPreferences.GetCurrentTable().GameId == 3;
    }

    //ovo zove pineapple kad udjes u pola igre
    public void SetShowHiddenCardsExternal(int nrCards)
    {
        for (int i = 0; i < nrCards; i++)
        {
            hiddenCardsGos[i].SetActive(true);
        }
    }

    public void SetHideHiddenCards()
    {

        for (int i = 0; i < 4; i++)
        {
            hiddenCardsGos[i].SetActive(false);
        }

        
    }

    private void SetShowOpenCards(bool isMyPlayer)
    {
        for (int i = 0; i < 4; i++)
        {
            hiddenCardsGos[i].SetActive(false);
        }


        if (isMyPlayer)
        {
           
            for (int i = 0; i < playerData.Hand.Length; i++)
            {
                myPlayerOpenCardsImages[i].sprite = to.allCards[playerData.Hand[i].Id];
                myPlayerOpenCardsGos[i].SetActive(true);
               
            }
        }
        else
        {

            for (int i = 0; i < playerData.Hand.Length; i++)
            {
                openCardsImages[i].sprite = to.allCards[playerData.Hand[i].Id];
                openCardsGos[i].SetActive(true);

            }
        }


    }

    private void SetActivePlayerStartGame()
    {
        SetActivePlayer();
        decimal startSum = playerData.Amount + playerData.RoundBetAmount;
        textPlayerRemainingMoney.text = startSum.ToString("0.######");
    }

    private void SetActivePlayer()
    {
     
        imageChair.SetActive(false);

        imagePlayerGlowGo.SetActive(false);

        imageSilhouetteGo.SetActive(true);
        imageSilhouette.sprite = GetSpriteForPlayerData(playerData);
        imageSilhouette.color = new Color(1, 1, 1, 1);

        imageFlagGo.SetActive(true);
        imageFlag.sprite = GetFlagSpriteForPlayerData(playerData);
        imageFlag.color = new Color(1, 1, 1, 1);

        imageSitHereGo.SetActive(false);

        textPlayerRemainingMoneyGo.SetActive(true);
        textPlayerRemainingMoney.text = playerData.Amount.ToString("0.######");

        textPlayerNameGo.SetActive(true);
        textPlayerName.text = playerData.Nickname;

    }

    public Sprite GetSpriteForPlayerData(PlayerData playerData)
    {
        int avatarId = playerData.AvatarId;
        return Resources.Load<Sprite>("Avatars/" + avatarId.ToString());

    }

    public Sprite GetFlagSpriteForPlayerData(PlayerData playerData)
    {
        string country = playerData.Country;
        return Resources.Load<Sprite>("Flags/" + country.ToUpper());

    }

    private void SetPlayerLeft()
    {
        if (this.playerData == null)
        {
            Set(TableSeatState.NO_PLAYER, null);
            return;
        }
        imageSilhouetteGo.SetActive(true);
        imageSilhouette.sprite = GetSpriteForPlayerData(playerData);
        imageSilhouette.color = new Color(1, 1, 1, 0.2f);

        imageFlagGo.SetActive(true);
        imageFlag.sprite = GetFlagSpriteForPlayerData(playerData);
        imageFlag.color = new Color(1, 1, 1, 0.2f);


        imagePlayerGlowGo.SetActive(false);

        imageChair.SetActive(false);

        imageSitHereGo.SetActive(false);

        textPlayerRemainingMoneyGo.gameObject.SetActive(true);
        textPlayerRemainingMoney.text = playerData.Amount.ToString("0.######");


        textPlayerNameGo.SetActive(true);
        textPlayerName.text = playerData.Nickname;

        textNewPlayerGo.SetActive(false);
        textPlayerLeftGo.SetActive(true);
        textFoldGo.SetActive(false);

        for (int i = 0; i < 4; i++)
        {
            hiddenCardsImages[i].color = disabedColor;
        }

        for (int i = 0; i < MAX_CARDS; i++)
        {

            openCardsImages[i].color = disabedColor;
        }

        if (myPlayerOpenCardsGo != null)
        {
            for (int i = 0; i < MAX_CARDS; i++)
            {
                myPlayerOpenCardsImages[i].color = disabedColor;
            }
        }

        imagePlayerCounter.fillAmount = 0;        
    }

    private void SetNoFundsPlayer()
    {
        HideAllCards();

        imageSilhouetteGo.SetActive(true);
        imageSilhouette.sprite = GetSpriteForPlayerData(playerData);
        imageSilhouette.color = new Color(1, 1, 1, 0.2f);

        imageFlagGo.SetActive(true);
        imageFlag.sprite = GetFlagSpriteForPlayerData(playerData);
        imageFlag.color = new Color(1, 1, 1, 0.2f);


        imagePlayerGlowGo.SetActive(false);

        imageChair.SetActive(false);
        imageSitHereGo.SetActive(false);

        textPlayerRemainingMoneyGo.gameObject.SetActive(true);
        textPlayerRemainingMoney.text = "0";


        textPlayerNameGo.SetActive(true);
        textPlayerName.text = playerData.Nickname;

        textNewPlayerGo.SetActive(false);
        textPlayerLeftGo.SetActive(false);
        textFoldGo.SetActive(false);


        for (int i = 0; i < 4; i++)
        {
            hiddenCardsImages[i].color = disabedColor;
        }


        for (int i = 0; i < MAX_CARDS; i++)
        {

            openCardsImages[i].color = disabedColor;
        }

        if (myPlayerOpenCardsGo != null)
        {
            for (int i = 0; i < MAX_CARDS; i++)
            {
                myPlayerOpenCardsImages[i].color = disabedColor;
            }
        }

        imagePlayerCounter.fillAmount = 0;

    }

    

    private void SetNewPlayer()
    {

        imageSilhouetteGo.SetActive(true);
        imageSilhouette.sprite = GetSpriteForPlayerData(playerData);
        imageSilhouette.color = new Color(1, 1, 1, 0.2f);

        imageFlagGo.SetActive(true);
        imageFlag.sprite = GetFlagSpriteForPlayerData(playerData);
        imageFlag.color = new Color(1, 1, 1, 0.2f);


        imagePlayerGlowGo.SetActive(false);

        imageChair.gameObject.SetActive(false);
        imageSitHereGo.gameObject.SetActive(false);

        textPlayerRemainingMoneyGo.SetActive(true);
        textPlayerRemainingMoney.text = playerData.Amount.ToString("0.######");

        textPlayerNameGo.SetActive(true);
        textPlayerName.text = playerData.Nickname;

        if (playerData.Type != PlayerType.RETURNING_NO_FUNDS)
        {
            textNewPlayerGo.SetActive(true);
        }

        textPlayerLeftGo.SetActive(false);
     
    }

    private void SetFold()
    {
        textFoldGo.SetActive(true);
        imageSilhouette.color = new Color(1, 1, 1, 0.2f);
        imagePlayerGlowGo.SetActive(false);

        for (int i = 0; i < 4; i++)
        {
            hiddenCardsImages[i].color = disabedColor;
        }

        for (int i = 0; i < MAX_CARDS; i++)
        {

            openCardsImages[i].color = disabedColor;
        }

        if (myPlayerOpenCardsGo != null)
        {
            for (int i = 0; i < MAX_CARDS; i++)
            {
                myPlayerOpenCardsImages[i].color = disabedColor;
            }
        }

    }

    private void SetNoPlayer()
    {
        imageSilhouetteGo.SetActive(false);
        imageSilhouette.color = new Color(1, 1, 1, 1);
        imagePlayerGlowGo.SetActive(false);

        imageChair.gameObject.SetActive(true);
        imageSitHereGo.SetActive(false);

        for (int i = 0; i < 4; i++)
        {
            hiddenCardsGos[i].SetActive(false);
        }

        //reset color ako je bilo fold
        for (int i = 0; i < 4; i++)
        {
            hiddenCardsImages[i].color = Color.white;
        }

        //open cards uvek visible, to je kontejner objekat


        for (int i = 0; i < MAX_CARDS; i++)
        {
            openCardsGos[i].SetActive(false);
            openCardsGlowGos[i].SetActive(false);
            openCardsImages[i].color = new Color(1f, 1f, 1f);
        }

        if (myPlayerOpenCardsGo != null)
        {
            for (int i = 0; i < MAX_CARDS; i++)
            {
                myPlayerOpenCardsGos[i].SetActive(false);
                myPlayerOpenCardsGlowGos[i].SetActive(false);
                myPlayerOpenCardsImages[i].color = new Color(1f, 1f, 1f);
            }
        }

        imagePlayerCounter.fillAmount = 0;

        imageFlagGo.SetActive(false);

        textPlayerRemainingMoneyGo.SetActive(false);
        textPlayerRemainingMoney.text = "";

        textPlayerNameGo.SetActive(false);
        textPlayerName.text = "";

        textFoldGo.SetActive(false);

        textNewPlayerGo.SetActive(false);
        textPlayerLeftGo.SetActive(false);

        winnerAnimationGo.SetActive(false);

    }

    private void SetSitHere()
    {
        SetNoPlayer();
        imageChair.gameObject.SetActive(true);
        imageSitHereGo.SetActive(true);
       
    }

}
