using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class PlayersChangeHandler : MonoBehaviour
{
    private TableObjects to;
    private TableCommon tc;

    public void Awake()
    {
        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
    }

    //proveravamo da li se promenio broj igraca
    public void Perform(TableGameStatus gameState, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        if (gameState == TableGameStatus.WAITING_FOR_PLAYERS)
        {
            tc.DisplayPlayers(actionResult, gameState, playersData, myPlayerData);
        }
    }
}

   
