using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoMessageLoop : MonoBehaviour
{
    private TableObjects to;
    private TableCommon tc;

    public void Awake()
    {
        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
    }

    public void Perform(TableGameStatus gameState, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayer)
    {

        //prvo sredi once or twice
        if (gameState == TableGameStatus.ALL_IN_DIALOG || tc.GetInfoMessage().ToLower().Contains("twice"))
        {
            if (gameState == TableGameStatus.ALL_IN_DIALOG)
            {
                tc.SetInfoMessage(tc.GetGreenText("OPEN") + " ONCE " + tc.GetGreenText("OR") + " TWICE?");
                return;
            }
            else
            {
                tc.SetInfoMessage("");
            }
        }

        if (gameState == TableGameStatus.WAITING_FOR_PLAYERS && (playersData == null || playersData.Count<2))
        {


            tc.SetInfoMessage(tc.GetGreenText("WAITING") + " FOR PLAYERS");

            if (playersData == null || playersData.Count == 0)
                tc.ShowTopMessage("No", "players");
            else if (playersData.Count == 1)
                tc.ShowTopMessage("1", "player");
            else
                tc.ShowTopMessage(playersData.Count.ToString(), "players");
        }
        else if (gameState == TableGameStatus.START_GAME)
        {
            tc.SetInfoMessage(tc.GetGreenText("STARTING") + " GAME");
        }
        else if (myPlayer!=null && myPlayer.IsActivePlayer &&
            ( gameState == TableGameStatus.PREFLOP ||
            gameState == TableGameStatus.FLOP ||
            gameState == TableGameStatus.TURN ||
            gameState == TableGameStatus.RIVER 
            ))
        {

            GameResult gameResult = tc.GetGameResultByType(actionResult, GameResultType.ACTIVE_PLAYER_ACTIONS);


            if (gameResult!=null)
            {
              
                string activeButtons = gameResult.Value;
                if (activeButtons.Contains("CALL"))
                {

                    tc.SetInfoMessage("CALL " + tc.GetGreenText("OR") + " RAISE");
                }
                if (activeButtons.Contains("CHECK"))
                {
                    tc.SetInfoMessage("CHECK " + tc.GetGreenText("OR") + " RAISE");
                }
            }

        }

        else 
        {
            tc.SetInfoMessage("");

        }

    }

}
