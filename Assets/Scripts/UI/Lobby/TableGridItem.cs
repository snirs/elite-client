using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TableGridItem : MonoBehaviour
{
    public Text orderNr;
    public Text game;
    public Text tableName;
    public Text blinds;
    public Text playersCount;

    public Text buyInText;

    public Image chipIcon;
    public Image chip2Icon;
    public Image chip3Icon;

    public Image peopleIcon;

    public Color activeColor = Color.white;
    public Color inactiveColor = Color.gray;

    public GameObject lockIcon;

    Lobby parent;

    private Table table;

    public void Fill(Table table, int orderNr, Lobby parent)
    {
        this.parent = parent;
        this.table = table;
        this.orderNr.text = orderNr.ToString() + ".";
        this.game.text = table.Game;
        this.blinds.text = table.SmallBlind + "-" + table.BigBlind;
        this.playersCount.text = table.ActivePlayers + "/" + table.MaxPlayers;
        this.buyInText.text = table.MinBuyIn + "-" + table.MaxBuyIn;

        if (table.Locked)
        {
            lockIcon.SetActive(true);
        }
        else
        {
            lockIcon.SetActive(false);
        }

        if (table.Active == true)
        {
            this.tableName.text = table.Name;

            this.tableName.color = activeColor;
            this.orderNr.color = activeColor;
            this.game.color = activeColor;
            this.blinds.color = activeColor;
            this.playersCount.color = activeColor;
            this.buyInText.color = activeColor;
            this.chipIcon.color = activeColor;
            this.chip2Icon.color = activeColor;
            this.chip3Icon.color = activeColor;
            this.peopleIcon.color = activeColor;
        }
        else
        {
            this.tableName.text = table.Name + "(Inactive)";

            this.tableName.color = inactiveColor;
            this.orderNr.color = inactiveColor;
            this.game.color = inactiveColor;
            this.blinds.color = inactiveColor;
            this.playersCount.color = inactiveColor;
            this.buyInText.color = inactiveColor;
            this.chipIcon.color = inactiveColor;
            this.chip2Icon.color = inactiveColor;
            this.chip3Icon.color = inactiveColor;
            this.peopleIcon.color = inactiveColor;


        }

        InvokeRepeating("RefreshPlayersCount", 5, 4);

    }

    void RefreshPlayersCount()
    {

        Table newVersion = parent.GetTableByUuid(table.Uuid);
        if (newVersion!=null)
        {
            this.table = newVersion;    
            this.playersCount.text = table.ActivePlayers + "/" + table.MaxPlayers;
        }
           
     }
    

    public void GoToTable()
    {
        if (table.Active)
        {
            if (table.Locked)
            {
                //dialog ima isti deo koda ispod
                parent.dialogEntryCode.Show(this.table);
                return;
            }

            GameObject audioManagerGo = GameObject.Find("AudioManager");
            if (audioManagerGo != null)
            {
                AudioManagerTable audioManagerTable = audioManagerGo.GetComponent<AudioManagerTable>();
                audioManagerTable.Play(SoundClip.BUTTON_CLICK);
            }
            PlayerPreferences.SetCurrentTable(table);
            PlayerPreferences.SetLockedUuidForTableUUID(table.LockedChangeUuid, table.Uuid);
            SceneManager.LoadScene( Scenes.SCENE_GAME);
            
        }
    }

}
