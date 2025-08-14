using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class Lobby : ExecuteOnMainThread
{


   // public Sprite[] avatars;
    public Image avatarImage;

    public Image flagImage;

    public GameObject LoginCanvas;
    public GameObject LoginBackground;

    public GameObject SplashCanvas;

    public GameObject LobbyCanvas;
    public GameObject LobbyBackground;

    public GameObject TablesCanvas;

    public GameObject ErrorCanvas;

    public GameObject menuPanel;

    public Text textErrorMessage;

    public ApiClient apiClient;
 
    public Text TablesHeader;
    public GameObject TablesContentParent;
    public GameObject TableGridItemPrefab;

    public AudioManagerTable audioManagerTable;

    public Text textUserName;

    public Text textBalance;

    public int canvasMultipleSortOrder = 6;

    public Text playersCountText;

   // public Text activePlayersCountText;

    public TableListMode tableListMode = TableListMode.ALL;


    public GameObject goNoActiveTablesText;


    public DialogEntryCode dialogEntryCode;

    public Text splashErrorMessage;

    public GameObject goButtonCreateNewUser;


    private const int NORMAL_VERSION_CODE = 754129;

    public GameObject canvasDialogAward;

    private void Awake()
    {
        // Application.targetFrameRate = 60;
        Screen.sleepTimeout = 60;
    }

    public void HandleError(String errorMessage)
    {
        textErrorMessage.text = errorMessage;
        ErrorCanvas.SetActive(true);
    }

    public void HideErrorDialog()
    {
        ErrorCanvas.SetActive(false);
    }




    public static int loadCount = 0;

    // Start is called before the first frame update
    void Start()
    {
        //test
       // String enc = XORCrypt.encrypt("igor", "key");
       // String dec = XORCrypt.decrypt(enc, "key");

        PlayerPreferences.SetCurrentTable(null);
        Scenes.currentScene = Scenes.SCENE_LOBBY;

        playersCountText.text = "TOTAL PLAYERS:               ACTIVE PLAYERS:             PLAYING NOW:";

        GameObject canvasMultiple = GameObject.FindGameObjectsWithTag(Tags.CANVAS_MULTIPLE)[0];

        canvasMultiple.GetComponent<Canvas>().sortingOrder = canvasMultipleSortOrder;
        MTablesController mTablesController = canvasMultiple.GetComponentsInChildren<MTablesController>()[0];

        mTablesController.DeactivateAllIcons();

        StartLobby();

        loadCount++;

    }


    //kad startuje igru treba da se uloguje, ali kad se vrati u Lobi scenu iz glavne scene ne treba!!!
    void StartLobby()
    {
        //ovde gleda i loadCount
        string token = PlayerPreferences.LoadToken();
        goButtonCreateNewUser.SetActive(false);
        if (loadCount > 0 && token != null && token != "")
        {

            if (PlayerPreferences.GetAppMode() == AppMode.APPLE)
            {
                goButtonCreateNewUser.SetActive(true);
            }
            else
            {
                goButtonCreateNewUser.SetActive(false);
            }

            apiClient.GetUserData(OnGetUserDataSuccessReturnFromGame, OnStartError);
           // LoadTables();
        }
        else
        {

            PlayerPreferences.ClearToken();

            ServerStatusRequest request = new ServerStatusRequest();

            request.BuildNumber = Int32.Parse(GameVersion.iOS_BuildNumber);

            request.DateTime = DateTime.Now.ToString();
            request.Id = PlayerPreferences.GetDeviceId();


            splashErrorMessage.text = "";
            GameService.Instance.CheckServer(this, request,
                (response) =>
                {
                    Execute(() =>
                    {
                        if (response.version == NORMAL_VERSION_CODE)
                        {
                            PlayerPreferences.SetAppMode(AppMode.NORMAL);
                            goButtonCreateNewUser.SetActive(false);
                        }
                        else
                        {
                            PlayerPreferences.SetAppMode(AppMode.APPLE);
                            goButtonCreateNewUser.SetActive(true);
                        }

                        //ovde sakri ili prikazi dugem za create new user
                        StartCoroutine(ShowLoginafterTime());
                    });
                }
                ,
                (error) =>
                {
                    Execute(() =>
                    {
                        splashErrorMessage.text = "Cannot access server";
                    });
                }
            );

            
        }
    }

    void OnStartError(string error)
    {
        //ako nesto ne radi na samom startu prikazi mu login
        HideSplash();
        ShowLogin();
    }


    IEnumerator  ShowLoginafterTime()
    {
        yield return new WaitForSeconds(1);
        HideSplash();
        ShowLogin();

    }

    public void Exit()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        #if UNITY_EDITOR
            // Application.Quit() does not work in the editor so
            // UnityEditor.EditorApplication.isPlaying need to be set to false to end the game
            UnityEditor.EditorApplication.isPlaying = false;
        #else

             Application.Quit();
        #endif
    }
    public InputField inputUsername;
    public InputField inputPassword;
    public Text loginError;

    public void Login()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        loginError.gameObject.SetActive(false);

        try
        {
            string username = inputUsername.text;
            string password = inputPassword.text;

            if (username == "" || password == "")
            {
                loginError.text = "Please enter username and password";
                loginError.gameObject.SetActive(true);
                return;
            }

            Token token = API.GetInstance().Authenticate(username, password, PlayerPreferences.GetDeviceId(), null);
            if (token != null && token.id != null)
            {
               
                PlayerPreferences.SaveToken(token.id);

              
                apiClient.GetActivePlayersCount(OnActivePlayerCountSuccess, OnActivePlayersError);
                apiClient.GetUserData(OnGetUserDataSuccessAfterLogin, HandleError);

            }

        }
        catch (Exception ex)
        {
            loginError.text = ex.Message;// "LOGIN ERROR: " + ex.Message;
            loginError.gameObject.SetActive(true);
            PlayerPreferences.ClearToken();
            //Debug.LogError(" Login ERROR: " + ex.Message);
        }
        
    }

    private void OnActivePlayersError(string obj)
    {
        ReconnectController2 reconnectController2 = GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2).GetComponent<ReconnectController2>();
        reconnectController2.ReportNonetworkExternal("Lobby.OnActivePlayers");
    }

    public void ShowSplash()
    {
        SplashCanvas.SetActive(true);
 
    }

    public void HideSplash()
    {

        SplashCanvas.SetActive(false);
    }


    public void ShowLogin()
    {


       // GameObject canvasMultiple = GameObject.FindGameObjectsWithTag(Tags.CANVAS_MULTIPLE)[0];
       // MTablesController mTablesController = canvasMultiple.GetComponentsInChildren<MTablesController>()[0];
        
        //mTablesController.OnLogout();


        //ReconnectController2 reconnectController2 = GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2).GetComponent<ReconnectController2>();
        //reconnectController2
      
        LoginBackground.SetActive(true);
        LoginCanvas.SetActive(true);
    }

    public void HideLogin()
    {
        LoginBackground.SetActive(false);
        LoginCanvas.SetActive(false);
    }

    public void ShowLobby()
    {
        LobbyBackground.SetActive(true);
        LobbyCanvas.SetActive(true);
      //  GameObject canvasMultiple = GameObject.FindGameObjectsWithTag(Tags.CANVAS_MULTIPLE)[0];
      //  canvasMultiple.SetActive(true);
    }

    public void HideLobby()
    {
        LobbyBackground.SetActive(false);
        LobbyCanvas.SetActive(false);
     //   GameObject canvasMultiple = GameObject.FindGameObjectsWithTag(Tags.CANVAS_MULTIPLE)[0];
      //  canvasMultiple.SetActive(false);
    }


    public void ShowMenu()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        menuPanel.SetActive(true);
    }

    public void HideMenu()
    {
        menuPanel.SetActive(false);
    }

    public void Logout()
    {

        //ovo ce da potpise zahtev i doda device id
        LoginRequest loginRequest = new LoginRequest(PlayerPreferences.GetUser().Login, "", PlayerPreferences.GetDeviceId());
        apiClient.SendLogout(loginRequest);

        StopAllCoroutines();

        GameObject canvasMultiple = GameObject.FindGameObjectWithTag(Tags.CANVAS_MULTIPLE);

        if (canvasMultiple!=null)
        {
            MTablesController mTablesController = canvasMultiple.GetComponentsInChildren<MTablesController>()[0];

            mTablesController.StopAllCoroutines();
            mTablesController.OnLogout();
          //  mTablesController.apiClient.webSocketForPersonal.Disconnect();

        }



        GameObject goReconnectController2 = GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2);
        if (goReconnectController2 != null)
        {
            ReconnectController2 reconnectController2 = goReconnectController2.GetComponent<ReconnectController2>();
            reconnectController2.StopAllCoroutines();
        }






        PlayerPreferences.ClearToken();

        HideMenu();
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        inputUsername.text = "";
        inputPassword.text = "";

       // PlayerPreferences.ClearToken();

        HideTables();
       // HideMenu();
        HideLobby();
        ShowLogin();
        
        //LobbyPanel.SetActive(false);

        //LoginPanel.SetActive(true);
       
    }

    public Sprite GetSpriteForAvatarId(int avatarId)
    {
        
        return Resources.Load<Sprite>("Avatars/" + avatarId.ToString());

    }

    public Sprite GetFlagSpriteForCountryCode(string countryCode)
    {

        return Resources.Load<Sprite>("Flags/" + countryCode.ToUpper());

    }

    //na pocetku igre kada se logujemo, ili kada uradili logout pa se ponovo logujemo
    void OnGetUserDataSuccessAfterLogin(User user)
    {
        OnGetUserDataSuccess(user, true);
    }

    void OnGetUserDataSuccessReturnFromGame(User user)
    {
        OnGetUserDataSuccess(user, false);
    }


    void OnGetUserDataSuccess(User user, bool appStart)
    {


        PlayerPreferences.SetCurrentUser(user);

        if (PlayerPreferences.GetAppMode() == AppMode.APPLE && user.AwardAmount.HasValue  && user.AwardAmount.Value > 0)
        {
            //ako je dobio 100 daily, prvo prikazi iznos pre nagrade, pa onda dodaj sto kada zatvori award dialog
            decimal balanceBeforeAward = user.Balance - user.AwardAmount.Value;
            textBalance.text = balanceBeforeAward.ToString("0.##");
            ShowDialogAward();
        }
        else
        {
            textBalance.text = user.Balance.ToString("0.##");
        }

        textUserName.text = user.NickName;
       

        Sprite sprite = GetSpriteForAvatarId(user.AvatarId);//   GetSpriteForPlayer(LocalData.getInstance().userName);
        avatarImage.sprite = sprite;

        flagImage.sprite = GetFlagSpriteForCountryCode(user.Country);

        apiClient.GetActivePlayersCount(OnActivePlayerCountSuccess, OnActivePlayersError);

        //check app version
        if (CheckAppVersion(user.appVersionInfo) == false)
        {
            return;
        }

        LoadTables();

        HideLogin();
        HideSplash();
        ShowLobby();

        if (appStart)
        {
            //prvi put pokreni web sockete, ako se vratio u scenu iz Game Scene onda nemoj
            GameObject canvasMultiple = GameObject.FindGameObjectsWithTag(Tags.CANVAS_MULTIPLE)[0];
            MTablesController mTablesController = canvasMultiple.GetComponentsInChildren<MTablesController>()[0];
            mTablesController.Reconnect();

            ReconnectController2 reconnectController2 = GameObject.FindGameObjectWithTag(Tags.CANVAS_RECONNECT_2).GetComponent<ReconnectController2>();
            reconnectController2.StartReconnectCoroutines();
        }


        StopCoroutine(ActivePlayersCountService());
        StartCoroutine(ActivePlayersCountService());
    }

    private bool CheckAppVersion(AppVersionInfo appVersionInfo)
    {
        int appBuildNumber = 0;
        int serverMinBuildNumber;
        string serverMinVersionString = "";
        //vidi koja je verzija aplikacije

#if UNITY_IPHONE
         appBuildNumber = int.Parse(GameVersion.iOS_BuildNumber);
         serverMinBuildNumber = appVersionInfo.MinIosBuildNumber;
         serverMinVersionString = appVersionInfo.MinIosVersion;
#else
        appBuildNumber = int.Parse(GameVersion.Android_BuildNumber);
        serverMinBuildNumber = appVersionInfo.MinAndroidBuildNumber;
        serverMinVersionString = appVersionInfo.MinAndroidVersion;
#endif

        if (appBuildNumber < serverMinBuildNumber)
        {
            HandleError("Please update app to continue!");
            return false;
        }

        return true;

    }

    private bool HasToken()
    {
        if (PlayerPreferences.GetToken() != null && PlayerPreferences.GetToken() != "")
            return true;

        else
            return false;

    }


    int helper123 = 0;
    IEnumerator ActivePlayersCountService()
    {
        yield return new WaitForSeconds(4);
        while (true)
        {
            if (HasToken())
            {
                apiClient.GetActivePlayersCount(OnActivePlayerCountSuccess, OnActivePlayersError);
                if (helper123 % 3 ==0) LoadTables();
                helper123++;
                yield return new WaitForSeconds(5);
            }

         }
    }

    public String GetGreenText(string text)
    {
        return "<color=\"" + greenTextColor + "\">" + text + "</color>";
    }
    public string greenTextColor = "#2bedb5";

    private void OnActivePlayerCountSuccess(ActivePlayers activePlayers)
    {
        int total = activePlayers.TotalPlayersCount;
        int loggedIn = activePlayers.LoggedInUsers;
        int playing = activePlayers.ActivePlayersCount;

        // "TOTAL PLAYERS: 200, ACTIVE: 20, PLAYING NOW: 5";

        playersCountText.text = "TOTAL PLAYERS: " + total.ToString() + "            ACTIVE PLAYERS: "+ loggedIn.ToString() + "           PLAYING NOW: " + playing.ToString();

       // allPlayersCountText.text = "TOTAL PLAYERS: " +  GetGreenText( total.ToString()) + ", ACTIVE: " + GetGreenText( loggedIn.ToString()) + ", PLAYING NOW: " + GetGreenText( playing.ToString());
        //activePlayersCountText.text = "";

        //allPlayersCountText.text = "ALL PLAYERS: " + activePlayers.TotalPlayersCount.ToString();
        //activePlayersCountText.text = "ACTIVE PLAYERS: " + activePlayers.ActivePlayersCount.ToString();

    }


    List<Table> tables;

    void LoadTables()
    {
           
        GameService.Instance.GetAllTables(this,
            (list) =>
            {
                Execute(() =>
                {
                    this.tables = list;
                    if (TablesCanvas.activeSelf)
                    {
                        //mozda je nesto izmenjeno
                        FillAndShowTableGrid();
                    }
                });
            }
            ,
            (error) =>
            {
                Execute(() =>
                {
                    Debug.LogError("error");
                });
            }
        );
    }

    public void ShowOmahaTables()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        this.tableListMode = TableListMode.OMAHA;
        FillAndShowTableGrid();
    }

    public void ShowTexasTables()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        this.tableListMode = TableListMode.TEXAS;
        FillAndShowTableGrid();
    }


    public void ShowPinneapleTables()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        this.tableListMode = TableListMode.PINNEAPLE;
        FillAndShowTableGrid();
    }


    public void ShowAllActiveTables()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        this.tableListMode = TableListMode.ACTIVE;
        FillAndShowTableGrid();
    }

    public void HideTables()
    {
        audioManagerTable.Play(SoundClip.BUTTON_CLICK);
        TablesCanvas.SetActive(false);
    }

    public Table GetTableByUuid(string uuid)
    {
        foreach (Table table in tables)
        {
            if (table.Uuid == uuid)
            {
                return table;
            }

        }
        return null;
    }



    void FillAndShowTableGrid()
    {


        goNoActiveTablesText.SetActive(false);

        foreach (Transform child in TablesContentParent.transform)
        {
            GameObject.Destroy(child.gameObject);
        }

        int i = 1;
        int rowsCount = 0;

        foreach (Table table in this.tables)
        {
            if (tableListMode == TableListMode.TEXAS && table.GameId != 1)
                continue;
            if (tableListMode == TableListMode.OMAHA && table.GameId != 2)
                continue;
            if (tableListMode == TableListMode.PINNEAPLE && table.GameId != 3)
                continue;

            if (tableListMode == TableListMode.ACTIVE && table.ActivePlayers == 0)
                continue;

            rowsCount++;
            //GameObject prefab = Instantiate(TableGridItemPrefab, new Vector3(0, (i - 1) * -68, 0), Quaternion.identity, TablesContentParent.transform);
            GameObject prefab = Instantiate(TableGridItemPrefab, new Vector3(0, (i - 1) * -68, 0), Quaternion.identity);

            prefab.transform.SetParent(TablesContentParent.transform, false);

            TableGridItem tableGridItem = prefab.GetComponent<TableGridItem>();
            tableGridItem.Fill(table, i++, this);
        }

        if (tableListMode == TableListMode.ACTIVE && rowsCount == 0)
        {
            goNoActiveTablesText.SetActive(true);
        }
        else
        {
            goNoActiveTablesText.SetActive(false);
        }

        TablesContentParent.GetComponent<RectTransform>().sizeDelta  = new Vector2(0, 68* (i-1));

        if (tableListMode == TableListMode.TEXAS)
            TablesHeader.text = "TEXAS HOLDEM";
        else if (tableListMode == TableListMode.OMAHA)
            TablesHeader.text = "OMAHA";
        else if (tableListMode == TableListMode.PINNEAPLE)
            TablesHeader.text = "PINNEAPLE";
        else
            TablesHeader.text = "ACTIVE TABLES";

        HideMenu();
        TablesCanvas.SetActive(true);

    }



    
    //samo za apple
    public void ShowDialogAward()
    {
        canvasDialogAward.SetActive(true);
    }

    public decimal tempUserBalance;
    public void HideDialogAward()
    {
        //stavi pun iznos balansa
        textBalance.text = PlayerPreferences.GetUser().Balance.ToString("0.##");
        canvasDialogAward.SetActive(false);
    }
}
