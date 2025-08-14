
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;
using System;
using System.Collections;

public class TableCommon: MonoBehaviour
{
    // Reusable lists to prevent memory allocation
    private List<PlayerData> reusablePlayerDataList = new List<PlayerData>();
    private List<PotValue> reusablePotValueList = new List<PotValue>();
    private List<PotWinners> reusablePotWinnersList = new List<PotWinners>();
    private List<PlayerData> reusableNewPlayerDataList = new List<PlayerData>();
    private List<PlayerData> reusableActivePlayerDataList = new List<PlayerData>();
    private List<PlayerData> reusableAllPlayerDataList = new List<PlayerData>();
    private List<PotWinners> reusableAllPotsWinnersList = new List<PotWinners>();
    private List<GameObject> reusableGameObjectList = new List<GameObject>();
    private List<Card> reusableCommunityCardsList = new List<Card>();
    
    // Reusable Vector3 objects to prevent memory allocation
    private Vector3 reusableVector3Zero = Vector3.zero;
    private Vector3 reusableVector3One = Vector3.one;
    private Vector3 reusableVector3Scale = new Vector3(1f, 1f, 1f);
    private Vector3 reusableVector3StartScale = new Vector3(0f, 0f, 0f);
    private Vector3 reusableVector3EndScale = new Vector3(1f, 1f, 1f);

    public int maxPlayers = 5;

    private TableObjects to;

    private TopMessage topMessage;

    public AudioManagerTable audioManager;

    public void Awake()
    {
        to = gameObject.GetComponent<TableObjects>();
        topMessage = gameObject.GetComponent<TopMessage>();
    }

    //ako je max 5, uvec vraca vrednost izmedju 0 i 5
    public int NormalizeIndex(int index)
    {
        return index % maxPlayers;
    }

    #region "Action result parsing methods"

    public List<PlayerData> GetPlayersData(TableGameActionResult actionResult)
    {
        reusablePlayerDataList.Clear();
        List<PlayerData> players = reusablePlayerDataList;
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.PLAYER_DATA)
            {
                PlayerData playerData = JsonConvert.DeserializeObject<PlayerData>(gameResult.Value);
                players.Add(playerData);
            }
        }
        return players;
    }

    public List<PotValue> GetPotValues(TableGameActionResult actionResult)
    {
        reusablePotValueList.Clear();
        List<PotValue> players = reusablePotValueList;
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.POT_VALUE)
            {
                PotValue potValue = JsonConvert.DeserializeObject<PotValue>(gameResult.Value);
                players.Add(potValue);
            }
        }
        return players;
    }

    public List<PotWinners> GetWinnersGameResults(TableGameActionResult actionResult)
    {
        reusablePotWinnersList.Clear();
        List<PotWinners> allPotsWinners = reusablePotWinnersList;
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.WINNER)
            {
                PotWinners potWinners = JsonConvert.DeserializeObject<PotWinners>(gameResult.Value);
                allPotsWinners.Add(potWinners);
            }
        }
        return allPotsWinners;
    }

    public PlayerData FindDealer(List<PlayerData> playersData)
    {
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.IsDealer)
                return playerData;
        }

        return null;
    }

    public PlayerData FindPlayerDataByRole(PlayerGameRole role, List<PlayerData> playersData)
    {
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.Role == role)
                return playerData;
        }

        return null;
    }


    public TableGameStatus GetGameStatus(TableGameActionResult actionResult)
    {
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.GAME_STATE)
            {
                TableGameStatus myStatus;
                Enum.TryParse(gameResult.Value, out myStatus);
                return myStatus;
            }
        }
        return TableGameStatus.UNKNOWN;

    }

    public TableSeat FindPlayerTableSeat(PlayerData playerData, List<PlayerData> playersData)
    {

        int tableIndex = GetTableIndexForSeatNumber(playerData.SeatNumber);

        return to.tableSeats[tableIndex];

    }


    public List<PlayerData> GetNewPlayersData(TableGameActionResult actionResult)
    {
        List< PlayerData > list  = new List<PlayerData>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.JOINED_PLAYER_DATA)
            {
                PlayerData newPlayer = JsonConvert.DeserializeObject<PlayerData>(gameResult.Value);
                list.Add(newPlayer);
            }
        }
        return list;
    }

    public List<PlayerData> GetLeftPlayersData(TableGameActionResult actionResult)
    {
        List<PlayerData> list = new List<PlayerData>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.LEFT_PLAYER_DATA)
            {
                PlayerData leftPlayerData = JsonConvert.DeserializeObject<PlayerData>(gameResult.Value);
                list.Add(leftPlayerData);
            }
        }
        return list;
    }

    public List<PlayerData> GetNoFundsPlayersData(TableGameActionResult actionResult)
    {
        List<PlayerData> list = new List<PlayerData>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.NO_FUNDS_PLAYER_DATA)
            {
                PlayerData leftPlayerData = JsonConvert.DeserializeObject<PlayerData>(gameResult.Value);
                list.Add(leftPlayerData);
            }
        }
        return list;
    }


    public PlayerData FindMyPlayerData(List<PlayerData> playersData, List<PlayerData> noFundsPlayersData)
    {

        string currentUserLogin = PlayerPreferences.GetUser().Login;

        foreach (PlayerData playerData in playersData)
        {
            if (playerData.Login == currentUserLogin)
            {

                return playerData;
            }
        }

        if (noFundsPlayersData != null)

        {
            foreach (PlayerData playerData in noFundsPlayersData)
            {
                if (playerData.Login == currentUserLogin)
                {

                    return playerData;
                }
            }
        }

        return null;
    }

    public GameResult GetGameResultByType(TableGameActionResult actionResult, GameResultType type)
    {
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == type)
            {
                return gameResult;
            }
        }
        return null;

    }

    public PlayerData GetActivePlayerData(List<PlayerData> playersData)
    {
        foreach (PlayerData playerData in playersData)
        {
            if (playerData.IsActivePlayer)
            {
                return playerData;
            }
        }

        return null;
    }

    #endregion


    #region "Common actions with table objects, used by different scripts "

    public void PlayerThrowChips(PlayerData playerData, List<PlayerData> players, decimal value)
    {
        TableSeat tableSeat = FindPlayerTableSeat(playerData, players);

        List<GameObject> existingChips = FindChildGameObjectInWithTag(tableSeat.transform, "ChipGroup");

        GameObject chipGO = Instantiate(to.chipPrefab, reusableVector3Zero, Quaternion.identity, tableSeat.transform);

  
        //na vrh list podobjekata da bude na dnu,ispod slike playera
        chipGO.transform.SetAsFirstSibling();

        Chip chipScript = chipGO.GetComponent<Chip>();

        RectTransform point1 = tableSeat.chipPoint1Go.GetComponent<RectTransform>();
        RectTransform point2 = tableSeat.chipPoint2Go.GetComponent<RectTransform>();// playerGO.transform.Find("ChipPoint2").gameObject.GetComponent<RectTransform>();

        chipScript.SetValue(value);
        chipScript.SetPosition(point1);

        if (existingChips.Count == 0 || value == playerData.RoundBetAmount)
        {
            //prvi cip, baci ga i ostavi da stoji
            chipScript.Move(point2, 0.2f, false, false, this);
        }
        else
        {

            chipScript.Move(point2, 0.2f, true, true, this);
            existingChips[0].GetComponent<Chip>().SetValueAfterTime(playerData.RoundBetAmount, 0.2f);
        }

    }

    public void PlayerObjectReset(int tableIndex  )
    {

        TableSeat tableSeat = to.tableSeats[tableIndex];
        tableSeat.Set(TableSeatState.NO_PLAYER, null);

        Transform chip = tableSeat.transform.Find("ChipGroup");
        if (chip != null) Destroy(chip.gameObject);

    }

   
    public void PlayerObjectShowNoPlayer(TableSeat tableSeat)
    {

        tableSeat.Set(TableSeatState.NO_PLAYER, null);

    }

    public void PlayerObjectShowNoPlayer(int tableIndex)
    {
        TableSeat tableSeat = to.tableSeats[tableIndex];
        tableSeat.Set(TableSeatState.NO_PLAYER, null);

    }

    public void PlayerObjectEnableSitHere(int tableIndex )
    {
        TableSeat tableSeat = to.tableSeats[tableIndex];
        tableSeat.Set(TableSeatState.SIT_HERE, null);


    }

    //first level only
    //https://answers.unity.com/questions/893966/how-to-find-child-with-tag.html 
    public  List<GameObject> FindChildGameObjectInWithTag(Transform parentTr, string tag)
    {
        List<GameObject> result = new List<GameObject>();
        //Transform t = parent.transform;

        for (int i = 0; i < parentTr.childCount; i++)
        {
            if (parentTr.GetChild(i).gameObject.tag == tag)
            {
                result.Add(parentTr.GetChild(i).gameObject);
            }

        }

        return result;

    }

    public void ShowNewPlayer(PlayerData playerData)
    {

        //ako je izasao iz igre i odmah se vratio, mozda jos stoji player left
        foreach (TableSeat otherSeat in to.tableSeats)
        {
            if (otherSeat.textPlayerName.text == playerData.Nickname)
            {
                otherSeat.Set(TableSeatState.NO_PLAYER, null);//  PlayerObjectShowNoPlayer(otherPlayerGo);
            }
        }

        int tableIndex = GetTableIndexForSeatNumber(playerData.SeatNumber);
        TableSeat tableSeat = to.tableSeats[tableIndex];
        tableSeat.Set(TableSeatState.NEW_PLAYER, playerData);
        
    }

    public void ShowLeftPlayer(PlayerData leftPlayer)
    {
        int tableIndex = GetTableIndexForSeatNumber(leftPlayer.SeatNumber);
        TableSeat tableSeat = to.tableSeats[tableIndex];
        tableSeat.Set(TableSeatState.PLAYER_LEFT, leftPlayer);
    }

    public void ShowNoFundPlayer(PlayerData noFundsPlayer)
    {
        int tableIndex = GetTableIndexForSeatNumber(noFundsPlayer.SeatNumber);
        TableSeat tableSeat = to.tableSeats[tableIndex];
        tableSeat.Set(TableSeatState.NO_FUNDS_PLAYER, noFundsPlayer);
    }

   
    public void PlayerObjectShowData(PlayerData playerData, List<PlayerData> players, PlayerData myPlayerData )
    {
        int tableIndex = GetTableIndexForSeatNumber(playerData.SeatNumber);


        TableSeat tableSeat = to.tableSeats[tableIndex];

        tableSeat.Set(TableSeatState.ACTIVE_PLAYER, playerData);

        if (playerData.Action == PlayerGameActionType.FOLD)
        {
            tableSeat.Set(TableSeatState.FOLD, playerData);
      
        }

    }

    public TableSeat GetTableSeatByPlayerUuid(string playerUuid)
    {
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            if (tableSeat.playerData!=null && tableSeat.playerData.Uuid == playerUuid)
            {
                return tableSeat;
            }
        }
        return null;
    }
    

    public void ShowFlag(GameObject playerGo, string country)
    {
        //initial solution single flag
        playerGo.transform.Find("ImageFlag").gameObject.SetActive(true);
    }

    public int GetTableIndexForSeatNumber(int seatNumber)
    {
        return NormalizeIndex(seatNumber + to.tableRotation);
    }

    #endregion


    public void DetermineRotation( PlayerData myPlayer)
    {
       
        if (myPlayer !=null)
        {
            DetermineInGameRotation(myPlayer);
        }else
        {
            DeterminePreGameRotation();
        }

    }

    private void DetermineInGameRotation(PlayerData myPlayerData)
    {
       
        // sn5 --> tr0
        // sn4 --> tr1
        // sn3 --> tr2
        // sn2 --> tr3
        // sn1 --> tr4
        // sn0 --> tr5

        if (myPlayerData == null)
        {
            DeterminePreGameRotation();
            return;
        }

       
        to.tableRotation = maxPlayers - myPlayerData.SeatNumber - 1;
 
    }

    private void DeterminePreGameRotation()
    {
        
        to.tableRotation = maxPlayers - 1;
 
    }


  
    public TableSeat FindMyPlayerTableSeat()
    {
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            if (tableSeat.isMyPlayerSeat)
                return tableSeat;
        }
        return null;
    }


    public void DisplayPlayers(TableGameActionResult actionResult, TableGameStatus state, List<PlayerData> playersData, PlayerData myPlayerData)
    {
        //mozda je myPlayer izasao iz partije, pa se sada nalazi u Left players listi
       

        List<PlayerData> newPlayers = GetNewPlayersData(actionResult);
        List<PlayerData> leftPlayers = GetLeftPlayersData(actionResult);
        List<PlayerData> noFundsPlayers = GetNoFundsPlayersData(actionResult);

        
        if (myPlayerData != null)
        {
            //slucaj 1, igra i aktivan je
            //lock all empty seats, no Sit Here icon, only No Player icon
            for (int i = 0; i < maxPlayers; i++)
            {
                PlayerObjectShowNoPlayer(i);
            }

            for (int i = 0; i < playersData.Count; i++)
            {
                PlayerObjectShowData(playersData[i], playersData, myPlayerData);

                //AKO JE MY PLAYER NO FUNDS BICE DOLE PRIKAZAN
            }
        }
        else
        {
            //slucaj2, myPlayer nije u igri, ali mozda je medju novim ili igracima koji su otisli 

            if (playersData.Count == 0 && newPlayers.Count==0 && leftPlayers.Count==0)
            {
                //nema nikoga, 
                for (int i = 0; i < maxPlayers - 1; i++)
                {
                    PlayerObjectShowNoPlayer(i);
                }

                PlayerObjectEnableSitHere(maxPlayers - 1);
            }

            else if (playersData.Count == maxPlayers)
            {

                to.tableRotation = 0;

                //nije bitna rotacije, sve stolice pune, sve ih nacrtaj
                for (int i = 0; i < maxPlayers; i++)
                {
                    PlayerObjectShowData(playersData[i], playersData, myPlayerData);
                }
            }

            else
            {

                PlayerData myPlayerNewPlayer = FindMyPlayerData(newPlayers, null);
                PlayerData myPlayerLeft = FindMyPlayerData(leftPlayers, null);

                DetermineRotation(myPlayerData);

                for (int i = 0; i < maxPlayers; i++)
                {
                    if (myPlayerNewPlayer!=null || myPlayerLeft!=null)
                    {
                        PlayerObjectShowNoPlayer(i);
                    }
                    else
                    {
                        PlayerObjectEnableSitHere(i);
                    }
                }

                for (int i = 0; i < playersData.Count; i++)
                {
                    PlayerObjectShowData(playersData[i], playersData, myPlayerData);
                }

            }
        }

        //prikazi nove igrace
        foreach(PlayerData newPlayer in newPlayers)
        {
            ShowNewPlayer(newPlayer);
        }

        //prikazi igrace koji su izasli
        foreach (PlayerData leftPlayer in leftPlayers)
        {
            ShowLeftPlayer(leftPlayer);
        }

        //prikazi igrace bez para, MOZDA JE OVED MOJ PLAYER
        foreach (PlayerData noFundPlayer in noFundsPlayers)
        {
            ShowNoFundPlayer(noFundPlayer);
        }


        //prikazi skrivene i otvorene karte
        //samo sa aktivne igrace (koji nisu myPlayer)

        foreach (PlayerData playerData in playersData)
        {
            if (myPlayerData == null || playerData.Uuid != myPlayerData.Uuid)
            {
                if (playerData.Hand != null && playerData.Hand.Length >= 2 )
                {
                    ShowOpenCards(playerData, playersData, false);
                }
                else
                {
                    
                    if (state != TableGameStatus.WAITING_FOR_PLAYERS)
                    {
                        TableSeat tableSeat = FindPlayerTableSeat(playerData, playersData);
                        switch(actionResult.GameID)
                        {
                            case (int)Game.TEXAS_HOLDEM:
                                tableSeat.SetShowHiddenCardsExternal(2);
                                break;

                            case (int)Game.OMAHA:
                                tableSeat.SetShowHiddenCardsExternal(4);
                                break;

                            case (int) Game.PINEAPPLE:
                                int nrCards = 2;
                                if (state == TableGameStatus.START_GAME || state == TableGameStatus.PREFLOP)
                                {
                                    if (playerData.HasDiscardedCard == false)
                                    {
                                        nrCards = 3;
                                    }
                                }
                                tableSeat.SetShowHiddenCardsExternal(nrCards);
                                break;
                        }

                    }
                }
           }
           
        }

    }

    public bool isPineapple()
    {
        return PlayerPreferences.GetCurrentTable().GameId == 3;
    }


    public void ShowOpenCards(PlayerData playerData, List<PlayerData> playersData, bool isMyPlayer)
    {
        TableSeat tableSeat = FindPlayerTableSeat(playerData, playersData);

        TableSeatState state;
        if (isMyPlayer)
        {
            state = TableSeatState.SHOW_OPEN_CARDS_MY_PLAYER;
        }
        else
        {
            state = TableSeatState.SHOW_OPEN_CARDS_OTHER_PLAYER;
        }
        

        tableSeat.Set(state, playerData);

    }

    public void ShowTopMessage(string white, string green)
    {
        topMessage.Show(white, green);
    }

    public void PlaySound(SoundClip soundClip)
    {
        audioManager.Play(soundClip);
    }

    public void PlayRandomChipSound()
    {
        audioManager.PlayRandomChipSound();
    }


    public String GetGreenText(string text)
    {
        return "<color=\"" + to.greenTextColor + "\">" + text + "</color>";   
    }

    public void SetInfoMessage(string text)
    {
        if (text!=null && text.Trim()!="")
        {
            to.textInfoMessage.text = text;
            to.infoMessageGo.SetActive(true);
        }
        else
        {
            to.textInfoMessage.text = "";
            to.infoMessageGo.SetActive(false);
        }
    }

    public String GetInfoMessage()
    {
        return to.textInfoMessage.text;
    }

    public IEnumerator ShowCommunityCardWithAnimation(Card card, int index, bool secondary)
    {

        Vector3 startScale = reusableVector3StartScale;
        Vector3 endScale = reusableVector3EndScale;


        Image cardImage;
        if (!secondary)
        {
            cardImage = to.CommunityCardsImages[index];
        }
        else
        {
            cardImage = to.SecondaryCommunityCardsImages[index];
        }

        cardImage.sprite = to.allCards[card.Id];
        cardImage.gameObject.SetActive(true);

        cardImage.transform.localScale = startScale;
        float animationTime = 0.3f;
        float elapsedTime = 0f;
        while (elapsedTime < animationTime)
        {
            cardImage.transform.localScale = Vector3.Lerp(startScale, endScale, (elapsedTime / animationTime));
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        cardImage.transform.localScale = endScale;
        yield return null;
    }

    public List<Card> GetCommunityCardsFromGameResults(TableGameActionResult actionResult)
    {
        List<Card> communityCards = new List<Card>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.COMMUNITY_CARD)
            {
                communityCards.Add(Card.getById(Int32.Parse(gameResult.Value)));
            }
        }
        return communityCards;
    }

    public List<Card> GetSecondCommunityCardsFromGameResults(TableGameActionResult actionResult)
    {
        List<Card> communityCards = new List<Card>();
        foreach (GameResult gameResult in actionResult.GameResults)
        {
            if (gameResult.Type == GameResultType.SECOND_COMMUNITY_CARD)
            {
                communityCards.Add(Card.getById(Int32.Parse(gameResult.Value)));
            }
        }
        return communityCards;
    }


    public int GetNumberOfCardsAtStartForGame(int gameid)
    {
        switch (gameid)
        {
            case (int) Game.TEXAS_HOLDEM: return 2;
            case (int) Game.OMAHA: return 4;
            case (int) Game.PINEAPPLE: return 3;
        }
        return 2;
    }

}
