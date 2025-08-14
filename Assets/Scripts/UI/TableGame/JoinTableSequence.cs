using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ulazimo na sto, mozda ima igraca, partija je mozda u toku, prikazi postojece igrace, stanje igre, odredi rotaciju za SitHere
/// Pro slobodno mesto u  igri, treba da bude prikazano dole levo, da bi sto manje rotirali prilikom ulaska u igru
/// </summary>
public class JoinTableSequence : MonoBehaviour
{
    private TableGameActionResult actionResult;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    TableGameStatus state;

    public void Awake()
    {

        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
    }

    public void Perform(TableGameStatus state, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;
        this.state = state;

        tc.DisplayPlayers(actionResult, state, playersData, myPlayerData);

    }



}
