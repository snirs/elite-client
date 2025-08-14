using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Pocetak partije, podeli karte, prikazi imena igraca, izbaci pocetne cipove itd..
/// To se desava na pocetku PREFLOP stanja, start game je samo labela!!!
/// </summary>
/// 
public class TransitionToPreflop : TransitionBase
{

    public  void Perform(TableGameStatus tableGameStatus, TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        SetValues(gameState, actionResult, playersData, myPlayerData);
   
    }


    private float cardDelay = 0.1f;

}
