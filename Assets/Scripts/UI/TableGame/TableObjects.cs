using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// Holds references to all scene game objects on one place.
/// All other scen script can use this instance to access objects
/// </summary>
///

public class TableObjects : MonoBehaviour
{

    //public Sprite[] avatars;

    public string currentTableGameUuid = "";
    public Int32 lastGameStateCounter = -1;
    public TableGameStatus lastGameState = TableGameStatus.UNKNOWN;
      public TableGameActionResult lastActionResult;

    public Color playerCounterGreen = new Color(0, 1, 0.01f);
    public Color playerCounterRed = Color.red;
    public Color playerCounterGlow = new Color(0.69f, 0.71f, 0.27f);

  
    //podesava ga GameController
    // 0 -> igrac sa indeksom 0 sa servera sedi na poziciji player0, myPlayer ima poslednji index 5 na stolu
    // 1 -> igrac sa indeksom 0 sa servera sedi na poziciji player1, myPlayer ima index 0 na stolu
    // 2 -> igrac sa indeksom 0 sa servera sedi na poziciji player2, myPlayer ima index 1 na stolu ...
    public int tableRotation = 0;
 
    public TableSeat[] tableSeats;

    public GameObject goCommunityCards; //pristupa mu ShowWinnersTwice i menja mu pozoaj i velicinu!!!! treba ga vratiti u Display

    public Image[] CommunityCardsImages;

    public Image[] SecondaryCommunityCardsImages;

    public GameObject[] communityCardsGlowGameObjects;

    public GameObject[] secondaryCommunityCardsGlowGameObjects;

    public Sprite[] allCards;

    public Sprite hiddenCardDeckSize;

    public GameObject chipPrefab;

    public DealerButton dealerButton;

    public GameObject goTextWinningHand; //pomera se u  ShowWinnersTwice i menja u polozaj, ispod se uzima originalna pozicija

    public Text textInfoMessage;

    public GameObject infoMessageGo;

    public Button buttonCall;

    public Button buttonFold;

    public Button buttonRaise;

    public Text CallText;

    public Text topTextGreen;

    public Text topTextWhite;

    public string greenTextColor = "#2bedb5";

    public string yellowTextColor = "#fffb2f"; //currency color u chatu

    public string brightBlueTextColor = "#03ffff"; //winner color u chatu

    public string redTextColor = "#ff0000"; //znak crvenih karata

    public string brightGreyColor = "#888888";//znak crnih karata u chatu

    public Vector3 goTextWinningMessageOriginalPosition; //uzima se na Startu, menja je ShowWinnersTwice i TwiceLate kada hoce da prikaze donji red

    public Vector3 goCommunityCardsOriginalPosition;//isto kao i ovo gore. Ovde se menja i Scale u ShowWinnersTwice (0.8 pocetno resenje)


    public void Start()
    {
        goTextWinningMessageOriginalPosition = goTextWinningHand.GetComponent<RectTransform>().anchoredPosition;
        goCommunityCardsOriginalPosition = goCommunityCards.GetComponent<RectTransform>().anchoredPosition; 

    }

}
