using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TransitionToTurn : TransitionBase
{

    public void Perform(TableGameStatus tableGameStatus, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        SetValues(gameState, actionResult, playersData, myPlayerData);
        GetComponent<BetButtonsController>().ResetSlider();
        StartCoroutine(Animate());

    }

    IEnumerator Animate()
    {

        //collect pot
        pot.Collect(actionResult, playersData, myPlayerData, false);

        yield return new WaitForSeconds(0.2f);


        //animate 4th community cards
        int index = 0;
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.COMMUNITY_CARD)
            {
              

                if (index == 3)
                { 
                    Card card = Card.getById(Int32.Parse(gameResult.Value));
                    StartCoroutine(tc.ShowCommunityCardWithAnimation(card, index, false));
                    tc.PlaySound(SoundClip.FLIP_CARD);
                    yield return new WaitForSeconds(0.5f);

                    break;
                }

                index++;

            }
        }

        yield return null;
    }

}