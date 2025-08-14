using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TransitionToFlop : TransitionBase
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


        //animate 3 community cards
        int index = 0;
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.COMMUNITY_CARD)
            {               
                Card card = Card.getById(Int32.Parse(gameResult.Value));

                StartCoroutine( tc.ShowCommunityCardWithAnimation(card, index, false));

                if (index == 2)
                {
                    break;
                }

                index++;

            }
        }
        tc.PlaySound(SoundClip.FLIP_CARD);

        yield return null;
    }

}
