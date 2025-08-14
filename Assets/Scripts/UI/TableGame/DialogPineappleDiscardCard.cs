using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class DialogPineappleDiscardCard : MonoBehaviour
{


    public TableObjects to;

    public TableCommon tc;

    public GameObject[] cards;

    public bool cardSelected = false;

    public float enabledColorRGB = 1;

    private float disabledColorGBR = 0.3f;

    public int selectedCardIndex;
    public string selectedCardSpriteName;

    public UnityAction selectedAction;

    public void DiscardCard(int index)
    {
        if (cardSelected)
            return;
       
        cardSelected = true;
        selectedCardIndex = index;
        selectedCardSpriteName = cards[index].GetComponent<Image>().sprite.name;
        selectedAction.Invoke();
        StartCoroutine(DarkenCard());

    }

    

    public void Show(TableGameActionResult actionResult, PlayerData myPlayerData, TableGameStatus state, UnityAction selectedAction)
    {
  //      Debug.Log("SHOT DIALOG DISCARD");
        selectedCardIndex = -1;
        cardSelected = false;

        MyCards myCards = PlayerCardsCache.GetMyCardsFromCache(actionResult, myPlayerData, state);
        if (myCards != null && myCards.cards.Count == 3)
        {
            for (int i = 0; i < 3; i++)
            {
                int cardId = myCards.cards[i].Id;
                cards[i].GetComponent<Image>().color = Color.white;
                cards[i].GetComponent<Image>().sprite = to.allCards[cardId];
            }

            this.selectedAction = selectedAction;


            gameObject.SetActive(true);

            try
            {

                GameResult gameResultTimeLeft = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_TIME_LEFT);
                if (gameResultTimeLeft != null)
                {
                    int serverValue = int.Parse(gameResultTimeLeft.Value);
                    float remainingTimeInSeconds = serverValue / 1000f;

                    //                Debug.Log("REMAINING TIME LEFT FOR DIALOG: " + remainingTimeInSeconds);
                    //oduzmi delic sekunde
                    float closeAfter = remainingTimeInSeconds - 0.8f;
                    if (closeAfter < 0) closeAfter = 0.1f;
                    {
                        if (closeMeCor != null) StopCoroutine(closeMeCor);
                        closeMeCor = StartCoroutine(CloseMeAfterTime(closeAfter));
                    }
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError("nisam uspeo da postavim timer za dialog Discard Card");
            }
        }

    }

    Coroutine closeMeCor;

    IEnumerator CloseMeAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        Hide();
        yield return null;
    }

    public bool IsOpen()
    {
        return gameObject.activeSelf;
    }

    public void Hide()
    {
        this.StopAllCoroutines();
        gameObject.SetActive(false);
    }

    private float animationTime = 0.2f;
    IEnumerator DarkenCard()
    {
        float elapsed = 0f;
        float currentColorRGB = enabledColorRGB;

        Image image = cards[selectedCardIndex].GetComponent<Image>();

        while (elapsed <= animationTime)

        {

            currentColorRGB = Mathf.Lerp(enabledColorRGB, disabledColorGBR, elapsed / animationTime);
            image.color = new Color(currentColorRGB, currentColorRGB, currentColorRGB);
            elapsed += Time.deltaTime;
            yield return new WaitForEndOfFrame();

        }

        yield return new WaitForSeconds(0.2f);
        gameObject.SetActive(false);

    }
    
}
