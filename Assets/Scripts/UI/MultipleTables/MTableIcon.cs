using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MTableIcon : MonoBehaviour
{
    public Sprite spriteTable;

    public Image glow;
    public Image outline;
    public Image tableImage;
    public Image[] cards4;
    public Image[] cards3;

 //   public Text stateText;
    public int index;

    public Text textTableName;

    float desiredFillAmount;

    public bool isSelected = false;
    //  public string tableUuid;
    //  public string tableName;
    //  public int gameId;

    public Table table;

    public Card[] myCards;
    public MTableState state;
    public bool active;

    public String uuid = "";

    private Color colorPlayingSelected = new Color(0, 0.67f, 0.41f);   // new Color(0.54f, 0.78f, 0.58f);
    private Color colorPlayingDeselected = new Color(0, 0.38f, 0.23f);//   new Color(0.3f, 0.43f, 0.33f);
    private Color colorEmptySelected = Color.white;
    private Color colorEmptyDeselected = new Color(0.7f, 0.7f, 0.7f);
    private Color colorCardDeselected = new Color(0.55f, 0.55f, 0.55f);
    private Color colorCounterSelected = Color.white;//   new Color(0, 1, 0.098f);
    private Color colorCounterDeselected = new Color(0.8f, 0.8f, 0.8f);// new Color(0.003f, 0.66f, 0.0067f);
    private Color colorWinnerGlowSelected = new Color(0f, 1f, 1f);
    private Color colorWinnerGlowDeselected = new Color(0f, 0.71f, 0.71f);

    private MTablesController mTablesController;

    private Boolean counterOn = false;
    private float counterSpeed = 0.1f;

    public Button button;

    public void Start()
    {

        this.uuid = System.Guid.NewGuid().ToString();
        button = tableImage.GetComponent<Button>();

        SetStatus(MTableState.EMPTY, null, 0, 0);

    }

    public void IconClick()
    {

       // Debug.Log("ICON CLICK");
        if (this.state == MTableState.EMPTY || this.table == null || table.Uuid == null || this.table.Uuid == "")
        {
            return;
        }

        if (PlayerPreferences.GetCurrentTable()!=null && PlayerPreferences.GetCurrentTable().Uuid == this.table.Uuid)
        {
            return;
        }

        

        button.interactable = false;

        mTablesController.DisableForPeriod();

        StartCoroutine(EnableButtonAfterTime());

        //Table currentTable = new Table();
        //currentTable.Uuid = this.tableUuid;
        //currentTable.Name = this.tableName;
        //currentTable.GameId = this.gameId;

        //      Table currentTable = Table.PartialFromActionResult(actionResult);

        if (Scenes.currentScene == Scenes.SCENE_GAME)
        {
            GameController2 gameController2 = GameObject.FindGameObjectWithTag(Tags.GAME_CONTROLLER).GetComponent<GameController2>();
            gameController2.StopAllCoroutinesInAllAscripts();
        }

        PlayerPreferences.SetCurrentTable(this.table);

        AudioManagerTable audioManagerTable = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManagerTable>();

        this.mTablesController.SetActiveIcon(this);

        if (Scenes.currentScene == Scenes.SCENE_GAME)
        {

            audioManagerTable.Play(SoundClip.BUTTON_CLICK);
            GameController2 gameController2 = GameObject.FindGameObjectWithTag(Tags.GAME_CONTROLLER).GetComponent<GameController2>();
            gameController2.Reconnect(false);//nemoj samog sebe da zoves
        }
        else
        {
            SceneManager.LoadScene(Scenes.SCENE_GAME);
        }

    }

    IEnumerator EnableButtonAfterTime()
    {
        yield return new WaitForSeconds(1f);
        button.interactable = true;
    }

    private float glowActiveTime = 0;

    private float hideGlowAfterTime = 10; //sakti posle deset sekundi ako predje u stanje Waiting for players


    public void FixedUpdate()
    {

        if (this.table == null && (tableImage.color == this.colorPlayingSelected || tableImage.color == this.colorPlayingDeselected))
        {
            if (isSelected)
            {
                tableImage.color = colorEmptySelected;
            }
            else
            {
                tableImage.color = colorEmptyDeselected;
            }
        }

        if (glow.gameObject.activeSelf)
        {
            glowActiveTime += Time.fixedDeltaTime;
            if (glowActiveTime > 10)
            {
                glow.gameObject.SetActive(false);
            }
        }
        if(counterOn)
        {
           // float newFill = outline.fillAmount += Time.fixedDeltaTime * counterSpeed;

            desiredFillAmount += Time.fixedDeltaTime * counterSpeed;

            if (desiredFillAmount >= 1)
            {
                desiredFillAmount = 0;
                outline.fillAmount = desiredFillAmount;
                counterOn = false;
            }
            else
            {
                if (desiredFillAmount < 0.8)
                {
                    outline.fillAmount = desiredFillAmount;
                }
                else
                {
                    bool blinkState =  PlayerCounterLoop.GetBlinkStateForLastQuartal();
                    if (blinkState)
                        outline.fillAmount = desiredFillAmount;
                    else
                        outline.fillAmount = 0;
                }

                 
            }
        }

    }

    public void SetController(MTablesController controller)
    {
        this.mTablesController = controller;
    }

    public void SetTableAndGame(Table table)
    {
     //   Debug.Log(" ICON Index " + index + " Set table and game. table uuid: " + table.Uuid );

     //   this.tableUuid = tableUuid;
      //  this.gameId = gameId;
     //   this.tableName = tableName;

        this.table = table;
        if (this.table == null)
        {
            SetEmpty();
            textTableName.text = "";

        }
        textTableName.text = table.Name.Replace("Pineapple", "Pineap");
        

    }

    public void SetStatus(MTableState newState, List<Card> cards, float remainingTimeInSeconds, float totalMoveTimeInSeconds)
    {

        if (newState!= MTableState.EMPTY && this.table == null)
        {
            this.state = MTableState.EMPTY;
            Debug.LogError("trying to set state to icon without table ");
            SetEmpty();
            return;
        }

        this.state = newState;
        //this.stateText.text = newState.ToString();

     //   Debug.Log(" ICON Index " + index + " Set state: " + newState);
        switch (newState)
        {
            case MTableState.EMPTY: SetEmpty(); break;
            case MTableState.CARDS: SetCards(cards); break;
       //     case MTableState.NO_CARDS: SetNoCards(); break;
            case MTableState.NEW_GAME: SetNewGame(); break;
            case MTableState.COUNTER: SetCounter(remainingTimeInSeconds, totalMoveTimeInSeconds); break;
            case MTableState.NO_COUNTER: SetNoCounter(); break;
            case MTableState.WINNER: SetWinner(); break;
        }
    }

    //private void SetNoCards()
    //{
    //    HideCards();
    //}

    private void SetNoCounter()
    {
        HideOutline();
    }

    public void SetSelected(bool selected)
    {
        this.isSelected = selected;
        if (isSelected)
        {
            if (state == MTableState.EMPTY)
                tableImage.color = colorEmptySelected;
            else
                tableImage.color = colorPlayingSelected;

            glow.color = colorWinnerGlowSelected;
            outline.color = colorCounterSelected;
            EnableCards();
        }
        else
        {
            if (state == MTableState.EMPTY)
                tableImage.color = colorEmptyDeselected;
            else
                tableImage.color = colorPlayingDeselected;

            glow.color = colorWinnerGlowDeselected;
            outline.color = colorCounterDeselected;
            DisableCards();
        }
    }

    public void ShowTableName()
    {
        textTableName.gameObject.SetActive(true);
    }

    public void HideTableName()
    {
        textTableName.gameObject.SetActive(false);
    }

    public void EnableCards()
    {
        foreach (Image card in cards3)
        {
            card.color = Color.white;
        }

        foreach (Image card in cards4)
        {
            card.color = Color.white;
        }
    }

    public void DisableCards()
    {
        foreach (Image card in cards3)
        {
            card.color = colorCardDeselected;
        }

        foreach (Image card in cards4)
        {
            card.color = colorCardDeselected;
        }
    }

    private void SetWinner()
    {
        glowActiveTime = 0;
        HideOutline();
        glow.gameObject.SetActive(true);
    }

    private void SetNewGame()
    {
        string objectName = gameObject.name;
        if (isSelected)
            tableImage.color = colorPlayingSelected;
        else
            tableImage.color = colorPlayingDeselected;
        ShowTableName();
        HideOutline();
        HideWinnerGlow();
        HideCards();
    }

    private void SetCounter(float remainingTimeInSeconds, float totalMoveTimeInSeconds)
    {
        counterSpeed = 1 / totalMoveTimeInSeconds;
        SetFillForRemainingTime(remainingTimeInSeconds, totalMoveTimeInSeconds);
        counterOn = true;
     //   Debug.Log("MICON TIMER. rem. time: " + remainingTimeInSeconds + ", max time: " + totalMoveTimeInSeconds + ", speed: " + counterSpeed + ", fill amount: " + outline.fillAmount);
    }

    private void SetFillForRemainingTime(float remainingTime, float maxTime)
    {
        float passedTime = maxTime - remainingTime;
        desiredFillAmount = passedTime * counterSpeed;
        outline.fillAmount = desiredFillAmount;
        

    }

    private void SetCards(List<Card> cards)
    {
        HideTableName();
        if (cards == null || cards.Count ==0)
        {
            HideCards();
            return;
        }
        if (cards.Count == 2) Show2Cards(cards);
        else if (cards.Count == 3) Show3Cards(cards);
        else if (cards.Count == 4) Show4Cards(cards);
    }

    private void SetEmpty()
    {
        table = null;
       // tableUuid = "";
       // gameId = 0;
        if (isSelected)
            tableImage.color = colorEmptySelected;
        else
            tableImage.color = colorEmptyDeselected;
        textTableName.text = "";
        HideCards();
        HideOutline();
        HideWinnerGlow();
    }

    public Boolean IsEmptyColor()
    {
        return tableImage.color == colorEmptySelected || tableImage.color == colorEmptyDeselected;
    }

    void HideWinnerGlow()
    {
        glowActiveTime = 0;
        glow.gameObject.SetActive(false);
    }

    void HideOutline()
    {
        counterOn = false;
        desiredFillAmount = 0;
        outline.fillAmount = desiredFillAmount;
    }

    public void HideCards()
    {
//        Debug.Log("Call to Hide icon cards");
        foreach (Image card in cards3)
        {
            card.gameObject.SetActive(false);   
        }

        foreach (Image card in cards4)
        {
            card.gameObject.SetActive(false);
        }

    }

    void Show2Cards(List<Card> cards)
    {
        HideCards();
        cards4[1].sprite = mTablesController.allCards[cards[0].Id];
        cards4[1].gameObject.SetActive(true);
        cards4[2].sprite = mTablesController.allCards[cards[1].Id];
        cards4[2].gameObject.SetActive(true);

    }

    void Show3Cards(List<Card> cards)
    {
        HideCards();
        cards3[0].sprite = mTablesController.allCards[cards[0].Id];
        cards3[0].gameObject.SetActive(true);
        cards3[1].sprite = mTablesController.allCards[cards[1].Id];
        cards3[1].gameObject.SetActive(true);
        cards3[2].sprite = mTablesController.allCards[cards[2].Id];
        cards3[2].gameObject.SetActive(true);
    }

    void Show4Cards(List<Card> cards)
    {
        HideCards();
        cards4[0].sprite = mTablesController.allCards[cards[0].Id];
        cards4[0].gameObject.SetActive(true);
        cards4[1].sprite = mTablesController.allCards[cards[1].Id];
        cards4[1].gameObject.SetActive(true);
        cards4[2].sprite = mTablesController.allCards[cards[2].Id];
        cards4[2].gameObject.SetActive(true);
        cards4[3].sprite = mTablesController.allCards[cards[3].Id];
        cards4[3].gameObject.SetActive(true);
    }

}
