using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

using UnityEngine.UI;

public class TransitionToShowndown : MonoBehaviour
{
    private TableGameActionResult actionResult;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    private Pot pot;

    public static Vector3 communityCardsScaleForTwice = new Vector3(0.8f, 0.8f, 0.8f);//originalnai scale = 1

    public static float communityCardsYPositionForTwice = 38;//originalna pozicija u TableObjects

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        pot = gameObject.GetComponent<Pot>();
    }

    public void Perform(TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;
        GetComponent<BetButtonsController>().ResetSlider();
        StartCoroutine(PerformInternal());

    }


    IEnumerator PerformInternal()
    {

        //collect pot
        pot.Collect(actionResult, playersData, myPlayerData, false);
        yield return new WaitForSeconds(1.0f);

        List<Card> communityCards = tc.GetCommunityCardsFromGameResults(actionResult);

        List<Card> secondaryCC = tc.GetSecondCommunityCardsFromGameResults(actionResult);


        if (secondaryCC!=null && secondaryCC.Count>0)
        {
            //smanji i pomeri community karte na gore ako imamo dva reda za twice
            StartCoroutine(AnimateCommunityCardsToUpperPosition());
        }

        //animiraj flop ako karte nisu izbacene, sve odjednom
        if (!to.CommunityCardsImages[0].gameObject.activeSelf || !to.CommunityCardsImages[1].gameObject.activeSelf || !to.CommunityCardsImages[2].gameObject.activeSelf)
        {
            if (!to.CommunityCardsImages[0].gameObject.activeSelf) StartCoroutine(tc.ShowCommunityCardWithAnimation(communityCards[0], 0, false));
            if (!to.CommunityCardsImages[1].gameObject.activeSelf) StartCoroutine(tc.ShowCommunityCardWithAnimation(communityCards[1], 1, false));
            if (!to.CommunityCardsImages[2].gameObject.activeSelf) StartCoroutine(tc.ShowCommunityCardWithAnimation(communityCards[2], 2, false));
            tc.PlaySound(SoundClip.FLIP_CARD);
            yield return new WaitForSeconds(1.0f);

        }

        //animiraj turn
        if (!to.CommunityCardsImages[3].gameObject.activeSelf)
        {
            StartCoroutine(tc.ShowCommunityCardWithAnimation(communityCards[3], 3, false));
            tc.PlaySound(SoundClip.FLIP_CARD);
            yield return new WaitForSeconds(1.0f);
        }

        //animiraj river
        if (!to.CommunityCardsImages[4].gameObject.activeSelf)
        {
            StartCoroutine(tc.ShowCommunityCardWithAnimation(communityCards[4], 4, false));
            tc.PlaySound(SoundClip.FLIP_CARD);

            if (secondaryCC != null && secondaryCC.Count > 0)
            {
                //ako ima twice all in onda samo pola sekunde, pa ces ispod jos pola
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                //standardno sekunda
                yield return new WaitForSeconds(1.0f);
            }
        }

        if (secondaryCC!=null && secondaryCC.Count>0)
        {
            for (int i=0; i<5; i++)
            {
                //animiraj samo ako nije ista kao i karta iz prvog reda
                if (secondaryCC[i] == (communityCards[i]))
                {
                    continue;
                }

                StartCoroutine(tc.ShowCommunityCardWithAnimation(secondaryCC[i], i, true));
                tc.PlaySound(SoundClip.FLIP_CARD);
                yield return new WaitForSeconds(0.3f);
            }

            yield return new WaitForSeconds(0.5f);
        }

        //sakri skrivene karte i prikazi otvorene
        foreach (PlayerData playerData in playersData)
        {
            //preskoci za mog igraca
            if (playerData == myPlayerData)
                continue;

            if (playerData.Action == PlayerGameActionType.FOLD)
                continue;


            yield return new WaitForSeconds(0.2f);

            TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);

            tableSeat.SetHideHiddenCards();
           
            for (int i = 0; i < playerData.Hand.Length; i++)
            {
                tc.PlaySound(SoundClip.FLIP_CARD);
                tableSeat.openCardsImages[i].sprite = to.allCards[playerData.Hand[i].Id];
                StartCoroutine(ShowOpenCardWithAnimation(tableSeat.openCardsGos[i]));
                yield return new WaitForSeconds(0.2f);
            }



        }

            
        yield return null;
    }

    IEnumerator AnimateCommunityCardsToUpperPosition()
    {
        Vector3 startPosition = to.goCommunityCardsOriginalPosition;
        Vector3 endPosition = new Vector3(startPosition.x, communityCardsYPositionForTwice, startPosition.z);
        Vector3 startScale = new Vector3(1, 1, 1);
        float animationTime = 0.5f;
        float elapsedTime = 0f;
        RectTransform rt = to.goCommunityCards.GetComponent<RectTransform>();

        while (elapsedTime < animationTime)
        {
            rt.localScale = Vector3.Lerp(startScale, TransitionToShowndown.communityCardsScaleForTwice, (elapsedTime / animationTime));
            rt.anchoredPosition = Vector3.Lerp(startPosition, endPosition, (elapsedTime / animationTime));
            elapsedTime += Time.fixedDeltaTime;
            yield return new WaitForEndOfFrame();
        }

        rt.anchoredPosition = endPosition;
        rt.localScale = TransitionToShowndown.communityCardsScaleForTwice;

        yield return null;
    }

    public IEnumerator ShowOpenCardWithAnimation(GameObject cardGo)
    {
        Vector3 startScale = new Vector3(0f, 0f, 0f);
        Vector3 endScale = new Vector3(1f, 1f, 1f);
        cardGo.SetActive(true);
        cardGo.transform.localScale = startScale;
        float animationTime = 0.3f;
        float elapsedTime = 0f;
        while (elapsedTime < animationTime)
        {
            cardGo.transform.localScale = Vector3.Lerp(startScale, endScale, (elapsedTime / animationTime));
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        cardGo.transform.localScale = endScale;
        yield return null;
    }
}
