using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//NE KORISTI SE, ZA SADA
public class TransitionToEndGame : TransitionBase
{

    public GameObject winningHandGo;

    public GameObject particlesGo;

    public void Perform(TableGameStatus tableGameStatus, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        SetValues(gameState, actionResult, playersData, myPlayerData);

        winningHandGo.SetActive(false);
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            tableSeat.Set(TableSeatState.END_GAME, tableSeat.playerData);
        }

        particlesGo.SetActive(false);

        pot.Clear();

        //clear any additional chip on table
        foreach (GameObject chipGroup in GameObject.FindGameObjectsWithTag("ChipGroup"))
        {
            Destroy(chipGroup);
        }


        foreach (GameObject communityCardGlow in to.communityCardsGlowGameObjects)
        {
            communityCardGlow.SetActive(false);
        }

        foreach (GameObject secCommunityCardGlow in to.secondaryCommunityCardsGlowGameObjects)
        {
            secCommunityCardGlow.SetActive(false);
        }

        //hide community cards
        foreach (Image communityCard in to.CommunityCardsImages)
        {
            communityCard.gameObject.SetActive(false);
            communityCard.color = new Color(1, 1, 1, 1f);

        }

        //hide secondary community cards
        foreach (Image secCommunityCard in to.SecondaryCommunityCardsImages)
        {
            secCommunityCard.gameObject.SetActive(false);
            secCommunityCard.color = new Color(1, 1, 1, 1f);

        }


    }
}



