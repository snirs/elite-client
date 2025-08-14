using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCardsCache
{

    private static Dictionary<string, MyCards> dictHoldem = new Dictionary<string, MyCards>();
    private static Dictionary<string, MyCards> dictOmaha = new Dictionary<string, MyCards>();
    private static Dictionary<string, MyCards> dictPineapple3 = new Dictionary<string, MyCards>();
    private static Dictionary<string, MyCards> dictPineapple2 = new Dictionary<string, MyCards>();

    public static object Lock = new object();
    private static string currentCacheUserUuid = "";


    private static int counter = 0;

    public static void AddToMyCards(TableGameActionResult actionResult, PlayerData myPlayerData, MyCards myCards)
    {

        if (myCards.cards == null || myCards.cards.Count < 2)
            return ;

        lock (Lock)
        {

            //zameni korisnika ako treba
            User currentUser = PlayerPreferences.GetUser();
            if (currentCacheUserUuid == null || currentCacheUserUuid == "")
            {
                currentCacheUserUuid = currentUser.Uuid;
            }
            else if (currentUser.Uuid != currentCacheUserUuid)
            {
                ClearDictionaries();
                currentCacheUserUuid = currentUser.Uuid;
            }

            string key = GetKey(actionResult, currentUser);
            if (actionResult.GameID == 1)
            {
               
                if (dictHoldem.ContainsKey(key) == false)
                {
                    dictHoldem.Add(key, myCards);
                }
                
            }
            else if (actionResult.GameID == 2)
            {
                
                if (dictOmaha.ContainsKey(key) == false)
                {
                    dictOmaha.Add(key, myCards);
                }

            }
            else if (actionResult.GameID == 3)
            {
                if (myCards.cards.Count == 3)
                {
                  
                    if (dictPineapple3.ContainsKey(key) == false)
                    {
                        dictPineapple3.Add(key, myCards);
                    }
                }
                else if (myCards.cards.Count == 2)
                {
                   
                    if (dictPineapple2.ContainsKey(key) == false)
                    {
                        dictPineapple2.Add(key, myCards);
                    }
                }
            }
        }

    }

    public static String CardsToString(List<Card> cards)
    {
        String result = "";
        foreach (Card card in cards)
        {
            result += card.ToString() + ", ";
        }
        return result;
    }

    public static MyCards GetMyCardsFromCache(TableGameActionResult actionResult, PlayerData myPlayerData, TableGameStatus state)
    {
        counter++;
        lock (Lock)
        {
            User currentUser = PlayerPreferences.GetUser();
            if (currentCacheUserUuid==null || currentCacheUserUuid=="")
            {
                currentCacheUserUuid = currentUser.Uuid;
            }
            else if (currentUser.Uuid != currentCacheUserUuid)
            {
                ClearDictionaries();
                currentCacheUserUuid = currentUser.Uuid;

                return null;
            }

            if ( counter % 20 == 0)
            {
                CleanupAll();
            }

            Dictionary<string, MyCards> dict = GetDictionaryForActionResult(actionResult, myPlayerData, state);
            if (dict==null)
            {
                return null;
            }
            String key = GetKey(actionResult, currentUser);
            if (dict.ContainsKey(key))
            {
              
                return dict[key];

            }

            return null;

        }
    }

    private static void CleanupAll()
    {
        Cleanup(dictHoldem);
        Cleanup(dictOmaha);
        Cleanup(dictPineapple2);
        Cleanup(dictPineapple3);
    }

    private static void Cleanup(Dictionary<string, MyCards> dict)
    {


        DateTime old = DateTime.Now - TimeSpan.FromHours(1);
            List<String> keysToRemove = new List<String>();

        foreach (String key in dict.Keys)
        {
            if (dict[key].dateTime < old)
                keysToRemove.Add(key);
        }

        foreach (String keyToRemove in keysToRemove)
        {
            dict.Remove(keyToRemove);
        }
               
        
    }

   

    private static Dictionary<string, MyCards> GetDictionaryForActionResult(TableGameActionResult actionResult, PlayerData myPlayerData, TableGameStatus state)
    {
        if (state == TableGameStatus.WAITING_FOR_PLAYERS || state == TableGameStatus.UNKNOWN)
            return null;

        if (myPlayerData == null)
            return null;

        if (actionResult.GameID == 1)
            return dictHoldem;
        else if (actionResult.GameID == 2)
            return dictOmaha;
        else
        {
            //logika za Pineapple
            if (state == TableGameStatus.TURN || state == TableGameStatus.RIVER || state == TableGameStatus.SHOWDOWN || state == TableGameStatus.SHOW_WINNERS)
            {
                return dictPineapple2;
            }
            else if (state == TableGameStatus.START_GAME || state == TableGameStatus.PREFLOP)
            {
                return dictPineapple3;
            }
            else if (state == TableGameStatus.FLOP )
            {
                if (myPlayerData.HasDiscardedCard)
                    return dictPineapple2;
                else
                    return dictPineapple3;
            }
        }

        return null;
    }


    private static String GetKey(TableGameActionResult actionResult, User user)
    {
        String key = actionResult.GameID.ToString() + actionResult.GameUuid + user.Id.ToString();
        return key;
    }

    private static void ClearDictionaries()
    {
        dictHoldem.Clear();
        dictOmaha.Clear();
        dictPineapple3.Clear();
        dictPineapple2.Clear();
    }
}
