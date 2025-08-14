using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


//igrac baca karte na sto (Fold) ili baca cipove
public class PlayerActionSequence : MonoBehaviour
{

    private PlayerData playerData;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    private TableGameStatus state;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
    }

    public void Perform(TableGameStatus state, PlayerData playerData, List<PlayerData> playersData, PlayerData myPlayerData)
    {

        this.playerData = playerData;
        this.playersData = playersData;
        this.state = state;

        PerformInternal();
    }

    void PerformInternal()
    {

        if (state == TableGameStatus.SHOWDOWN || state == TableGameStatus.SHOW_WINNERS || state == TableGameStatus.END_GAME)
        {
            return;
        }

        tc.ShowTopMessage(playerData.Nickname, playerData.Action.ToString().Replace("_"," ").ToLower());

        if (
            (playerData.Action == PlayerGameActionType.CALL ||
            playerData.Action == PlayerGameActionType.RAISE ||
            playerData.Action == PlayerGameActionType.ALL_IN ||
            playerData.Action == PlayerGameActionType.CHECK)

            
        )
        {
            decimal amount = playerData.ActionAmount;
            if (amount > 0)
            {
                tc.PlayerThrowChips(playerData, playersData, amount);


                //umanji mu sumu
                tc.PlayerObjectShowData(playerData, playersData, myPlayerData);
            }

            if (playerData.Action == PlayerGameActionType.CHECK)
            {
                tc.PlaySound(SoundClip.CHECK);
            }
        }

        if (playerData.Action == PlayerGameActionType.FOLD)
        {
            TableSeat tableSeat = tc.FindPlayerTableSeat(playerData, playersData);
            tableSeat.Set(TableSeatState.FOLD, playerData);


        }


    }
}
