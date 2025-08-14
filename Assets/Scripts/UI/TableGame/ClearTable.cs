
using UnityEngine;
using UnityEngine.UI;


public class ClearTable : MonoBehaviour
{


    private TableObjects to;

    private TableCommon tc;

    public GameObject winningHandGo;

    private Pot pot;

    public DialogPineappleDiscardCard dialogPineappleDiscardCard;

    public DialogOnceOrTwice dialogOnceOrTwice;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        pot = gameObject.GetComponent<Pot>();
    }

    public void Perform()
    {
      

        foreach (TableSeat tableSeat in to.tableSeats)
        {
            tableSeat.Set(TableSeatState.NO_PLAYER, null);
        
        }


        pot.Clear();

        //clear any additional chip on table
        //pot ima drugaciji tag
        foreach (GameObject chipGroup in GameObject.FindGameObjectsWithTag("ChipGroup"))
        {
            Destroy(chipGroup);
        }

        //obrisi zaostale karte iz deljenja, za myPlayer ide poseban prefab instance sa ovim tagom
        foreach (GameObject chipGroup in GameObject.FindGameObjectsWithTag("HiddenCardForMyPlayer"))
        {
            Destroy(chipGroup);
        }

        HideCommunityCards();

        winningHandGo.SetActive(false);

        //ako je bilo open twice vrati na mesto community karte i text winning hand poruku
        to.goCommunityCards.GetComponent<RectTransform>().anchoredPosition = to.goCommunityCardsOriginalPosition;
        to.goCommunityCards.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
        to.goTextWinningHand.GetComponent<RectTransform>().anchoredPosition = to.goTextWinningMessageOriginalPosition;

        tc.SetInfoMessage("");

        dialogPineappleDiscardCard.Hide();

        dialogOnceOrTwice.Hide();
    }



    public void HideCommunityCards()
    {
        //hide community cards
        foreach (Image communityCard in to.CommunityCardsImages)
        {
            communityCard.gameObject.SetActive(false);
            communityCard.color = Color.white;

        }

        foreach (GameObject communityCardGlow in to.communityCardsGlowGameObjects)
        {
            communityCardGlow.SetActive(false);
        }


        //hide secondary
        foreach (Image secCommunityCard in to.SecondaryCommunityCardsImages)
        {
            secCommunityCard.gameObject.SetActive(false);
            secCommunityCard.color = Color.white;

        }

        foreach (GameObject secCommunityCardGlow in to.secondaryCommunityCardsGlowGameObjects)
        {
            secCommunityCardGlow.SetActive(false);
        }
    }

}
