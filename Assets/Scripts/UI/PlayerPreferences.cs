using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPreferences : MonoBehaviour
{

    private static string KEY_USER_TOKEN = "user_token";

    private static string KEY_DEVICE_ID = "device_id";

    public static object Lock = new object();

    private static AppMode appMode = AppMode.NORMAL;

    private static Table currentTable;

    private static User currentUser;

    private static Dictionary<string, AutoAction> dictAutoActions = new Dictionary<string, AutoAction>();

    //spisak entri kodova
    private static Dictionary<string, string> dictEntryCodesByTableUuid = new Dictionary<string, string>();

    //svaki sto meja locked uuid kada mu se promeni stanje locekd. na osnovu ovoga izbacujemo igrace sa stola ako je uuid promenjen
    private static Dictionary<string, string> dictLockUuidsByTableUuid = new Dictionary<string, string>();

    public static void SetCurrentUser(User user)
    {
        lock (Lock)
        {
            currentUser = user;
        }

    }

    public static void SetAppMode(AppMode newMode)
    {
        appMode = newMode;
    }

    public static AppMode GetAppMode()
    {
        return appMode;
    }

    //podesava se u lobiju za stolove okij imaju katanac
    public static void SetEntryCodeForTableUUID(string entryCode, string tableUuid)
    {
        Debug.Log("Postavljam entry code za sto: " + tableUuid.Substring(0, 8) + ", entry code: " + entryCode);
        dictEntryCodesByTableUuid[tableUuid] = entryCode;
      
    }

    public static string GetEntryCodeForTableUUID(string tableUuid)
    {
        if (dictEntryCodesByTableUuid.ContainsKey(tableUuid))
            return dictEntryCodesByTableUuid[tableUuid];
        else return null;
    }

    //dodaje deafault akciju u dict
    public static void AddAutoAction(AutoAction autoAction)
    {
       // Debug.Log("Player preferences AddAutoAction ");
        dictAutoActions[autoAction.tableUuid] = autoAction;
    }

    public static AutoAction GetAutoActionForTable (string tableUuid)
    {
        if (dictAutoActions.ContainsKey(tableUuid))
        {
            return dictAutoActions[tableUuid];
        }
        else
        {
            return null;
        }
    }

    public static void RemoveAutoActionForTable(string tableUuid)
    {
      
        if (dictAutoActions.ContainsKey(tableUuid))
        {
             dictAutoActions.Remove(tableUuid);
        }
        
    }


    //podesava se u lobiju za stolove okij imaju katanac
    public static void SetLockedUuidForTableUUID(string lcUuid, string tableUuid)
    {

        dictLockUuidsByTableUuid[tableUuid] = lcUuid;
     
    }

    public static string GetLockedUuidForTableUUID(string tableUuid)
    {
        if (dictLockUuidsByTableUuid.ContainsKey(tableUuid))
            return dictLockUuidsByTableUuid[tableUuid];
        else return null;
    }


    public static string GetDeviceId()
    {
        if (PlayerPrefs.HasKey(KEY_DEVICE_ID) == false)
        {
            string deviceId = System.Guid.NewGuid().ToString();
            PlayerPrefs.SetString(KEY_DEVICE_ID, deviceId);
        }
        return PlayerPrefs.GetString(KEY_DEVICE_ID);
    }


    public static void SaveToken(string value)
    {
        PlayerPrefs.SetString(KEY_USER_TOKEN,value);
    }

    public static void ClearToken()
    {
        PlayerPrefs.DeleteKey(KEY_USER_TOKEN);
    }


    public static bool HasToken()
    {
        if (PlayerPrefs.HasKey(KEY_USER_TOKEN))
            return true;

        
        return false;
    }

    public static void SetCurrentTable(Table table)
    {
        lock (Lock)
        {
            currentTable = table;
        }

    }

    public static Table GetCurrentTable()
    {

        return currentTable;

    }

    public static User GetUser()
    {
        return currentUser;

    }


    public static string LoadToken()
    {
        return PlayerPrefs.GetString(KEY_USER_TOKEN);

    }

    public static string GetToken()
    {
        return PlayerPrefs.GetString(KEY_USER_TOKEN);
    }


}
