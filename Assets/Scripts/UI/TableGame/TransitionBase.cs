using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  class TransitionBase : MonoBehaviour
{

    protected TableGameStatus gameState;

    protected TableGameActionResult actionResult;

    protected List<PlayerData> playersData;

    protected PlayerData myPlayerData;

    protected TableObjects to;

    protected TableCommon tc;

    protected Pot pot;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
        pot = gameObject.GetComponent<Pot>();

    }

    protected void SetValues(TableGameStatus gameState, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        this.gameState = gameState;
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;

    }

}
