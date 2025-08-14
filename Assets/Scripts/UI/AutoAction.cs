using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoAction 
{
    public string tableUuid;

    public string gameUuid;

    public PlayerGameActionType type; //check or fold

    public int playerServerActionCount; //koi je tekuci broj akcije za zadatog igraca. Ovo je da u slucaju rekonekcije ne preskocimo neku akciju

    public AutoAction(string tableUuid, string gameUuid, PlayerGameActionType type, int playerServerActionCount)
    {
        this.tableUuid = tableUuid;
        this.gameUuid = gameUuid;
        this.type = type;
        this.playerServerActionCount = playerServerActionCount;
    }
}
