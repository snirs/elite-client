using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DialogEntryCode : MonoBehaviour
{


    public ApiClient apiClient;

//    private string tableUuid;

    public GameObject mainGameObject;

    public Text textErrorMessage;

    public InputField inputField;

    public Button button;

    public Table table;

    public void Show(Table table)
    {

        button.interactable = true;

        //this.tableUuid = tableUuid;
        this.table = table;

        mainGameObject.SetActive(true);
        textErrorMessage.text = "";
    }


    public void Hide()
    {
        this.StopAllCoroutines();
        mainGameObject.SetActive(false);
    }

    public void ButtonOkClick()
    {

        textErrorMessage.text = "";
        if (inputField.text.Trim() == "")
        {
            textErrorMessage.text = "You need to enter code";
            return;
        }

        button.interactable = false;
        apiClient.EntryCodeCheck(this.table.Uuid, null, inputField.text, OnSucess, OnError);
    }

    

    private void OnSucess(EntryCodeWithLcUuid eu)
    {

        GameObject audioManagerGo = GameObject.Find("AudioManager");
        if (audioManagerGo != null)
        {
            AudioManagerTable audioManagerTable = audioManagerGo.GetComponent<AudioManagerTable>();
            audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        }
        PlayerPreferences.SetEntryCodeForTableUUID(eu.entryCode, this.table.Uuid);
        PlayerPreferences.SetLockedUuidForTableUUID(eu.lcUuid, this.table.Uuid);

        PlayerPreferences.SetCurrentTable(table);
        SceneManager.LoadScene(Scenes.SCENE_GAME);
    }

    private void OnError(string error)
    {
        button.interactable = true;
        textErrorMessage.text = error;
    }

   
}
