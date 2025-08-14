using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;

using System.Collections.Generic;

public class GameService : BaseService
{

	WebSocketSubcriber<TableGameActionResult> webSocketSubcriber1;

	public static GameService _instance;

	public static GameService Instance
	{

		get
		{
			if (_instance == null)
			{
				_instance = new GameService();
			}

			return _instance;// new GameService(); }
		}
	}

	protected String GetToken()
    {
		return PlayerPreferences.GetToken();
    }
	public void GetUserData(MonoBehaviour monoBehavior, Action<User> success, Action<Exception> error)
	{
		Call<Empty, User>(monoBehavior, RequestType.GET, "user/self", null, success, error, GetToken());
	}


	public void GetActivePlayersCount(MonoBehaviour monoBehavior, Action<ActivePlayers> success, Action<Exception> error)
	{
		Call<Empty, ActivePlayers>(monoBehavior, RequestType.GET, "all-players", null, success, error, GetToken());
	}

	public void GetTableGameState(MonoBehaviour monoBehavior, Action<TableGameActionResult> success, Action<Exception> error)
    {
        Call<Empty, TableGameActionResult>(monoBehavior, RequestType.POST, "table-game-state", null, success, error, GetToken());
    }

	public void JoinTable(MonoBehaviour monoBehavior, JoinTableRequest request, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<JoinTableRequest, TableGameActionResult >(monoBehavior, RequestType.POST, "jointable", request, success, error, GetToken());
	}

	public void EntryCodeCheck(MonoBehaviour monoBehavior, JoinTableRequest request, Action<StringResponse> success, Action<Exception> error)
	{
		Call<JoinTableRequest, StringResponse>(monoBehavior, RequestType.POST, "entryCode", request, success, error, GetToken());
	}

	public void GetTableStateForMTC(MonoBehaviour monoBehavior, DefaultUserRequest request, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, TableGameActionResult>(monoBehavior, RequestType.POST, "mtc-get-table-state", request, success, error, GetToken());
	}

	public void GetTableBuyInValue(MonoBehaviour monoBehavior, DefaultUserRequest request, Action<BuyInValues> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, BuyInValues>(monoBehavior, RequestType.POST, "get-buy-in-values", request, success, error, GetToken());
	}

	public void JoinTableGame(MonoBehaviour monoBehavior, JoinGameRequest joinGameRequest, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<JoinGameRequest, TableGameActionResult>(monoBehavior, RequestType.POST, "joingame", joinGameRequest, success, error, GetToken());
	}

	public void AddChipsToTable(MonoBehaviour monoBehavior, JoinGameRequest addChipsRequest, Action<StringResponse> success, Action<Exception> error)
	{
		Call<JoinGameRequest, StringResponse>(monoBehavior, RequestType.POST, "add-chips-to-table", addChipsRequest, success, error, GetToken());
	}


	public void ReserveSeat(MonoBehaviour monoBehavior, JoinGameRequest joinGameRequest, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<JoinGameRequest, TableGameActionResult>(monoBehavior, RequestType.POST, "reserveseat", joinGameRequest, success, error, GetToken());
	}


	public void LeaveTableGame(MonoBehaviour monoBehavior, DefaultUserRequest request, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, TableGameActionResult>(monoBehavior, RequestType.POST, "leavegame", request, success, error, GetToken());
	}

	//FOR TEST ONLY
	public void Reset(MonoBehaviour monoBehavior, DefaultUserRequest request,  Action<StringResponse> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, StringResponse>(monoBehavior, RequestType.POST, "reset", request, success, error, GetToken());
	}

	public void SendChatMessage(MonoBehaviour monoBehavior, ChatMessageRequest request, Action<StringResponse> success, Action<Exception> error)
	{
		Call<ChatMessageRequest, StringResponse>(monoBehavior, RequestType.POST, "chat", request, success, error, GetToken());
	}

	public void SendErrorReport(MonoBehaviour monoBehavior, ErrorReport request, Action<StringResponse> success, Action<Exception> error)
	{
		Call<ErrorReport, StringResponse>(monoBehavior, RequestType.POST, "error-report", request, success, error, GetToken());
	}

	public void SendLogout(MonoBehaviour monoBehavior, LoginRequest request)
	{
		Call<LoginRequest, StringResponse>(monoBehavior, RequestType.POST, "logout", request, null, null, GetToken());
	}

	//ping ima manji timeout
	public void Ping(MonoBehaviour monoBehavior, DefaultUserRequest request, Action<StringResponse> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, StringResponse>(monoBehavior, RequestType.POST, "ping", request, success, error, GetToken(), 2000);
	}

	public void GetMyTables(MonoBehaviour monoBehavior, Action<List<Table>> success, Action<Exception> error)
	{
		Call<Empty, List<Table>>(monoBehavior, RequestType.POST, "my-active-tables", null, success, error, GetToken());
	}

	public void PayToPlay(MonoBehaviour monoBehavior, DefaultUserRequest request, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, TableGameActionResult>(monoBehavior, RequestType.POST, "pay-to-play-next", request, success, error, GetToken());
	}


	public void PerformTableGameAction(MonoBehaviour monoBehavior, UserAction userAction, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<UserAction, TableGameActionResult>(monoBehavior, RequestType.POST, "action", userAction, success, error, GetToken());
	}

	public void GetPlayerCards(MonoBehaviour monoBehavior, DefaultUserRequest request, Action<TableGameActionResult> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, TableGameActionResult>(monoBehavior, RequestType.POST, "getmycards", request, success, error, GetToken());
	}

	public void SendDoubleAllInDecision(MonoBehaviour monoBehavior, DoubleAllInRequest request, Action<StringResponse> success, Action<Exception> error)
	{
		Call<DoubleAllInRequest, StringResponse>(monoBehavior, RequestType.POST, "doubleallin", request, success, error, GetToken());
	}


	WebSocketSubcriber<TableGameActionResult> webSocketSubcriberForTableEvents;

	WebSocketSubcriber<ChatMessage> webSocketSubcriberForChats;

	WebSocketSubcriber<TableGameActionResult> webSocketSubcriberPersonal;

	public WebSocketSubcriber<TableGameActionResult> SubscribeToTableGameEvents(string channelName, Action onConnectedAction, Action<TableGameActionResult> onMessage, Action<Exception> onError)
	{
		if (webSocketSubcriberForTableEvents == null)
        {
			webSocketSubcriberForTableEvents = new WebSocketSubcriber<TableGameActionResult>(channelName, onConnectedAction, onMessage, onError);
		}
		else
        {
			webSocketSubcriberForTableEvents.Disconnect();
			//webSocketSubcriberPersonal.ws.Close();
			webSocketSubcriberForTableEvents = new WebSocketSubcriber<TableGameActionResult>(channelName, onConnectedAction, onMessage, onError);

		}

		return webSocketSubcriberForTableEvents;
	}

	public WebSocketSubcriber<ChatMessage> SubscribeToChat(string channelName, Action<ChatMessage> onMessage, Action<Exception> onError)
	{
		if (webSocketSubcriberForChats == null)
		{
			webSocketSubcriberForChats = new WebSocketSubcriber<ChatMessage>(channelName, null, onMessage, onError);
		}
		else
		{
			webSocketSubcriberForChats.Disconnect();
			//webSocketSubcriberPersonal.ws.Close();
			webSocketSubcriberForChats = new WebSocketSubcriber<ChatMessage>(channelName, null, onMessage, onError);

		}

		return webSocketSubcriberForChats;
	}

	public WebSocketSubcriber<TableGameActionResult> SubscribeToPersonal(string channelName, Action onConnectedAction, Action<TableGameActionResult> onMessage, Action<Exception> onError)
	{
		if (webSocketSubcriberPersonal == null)
		{
			webSocketSubcriberPersonal = new WebSocketSubcriber<TableGameActionResult>(channelName, onConnectedAction, onMessage, onError);
		}
		else
		{
			webSocketSubcriberPersonal.Disconnect();
			//webSocketSubcriberPersonal.ws.Close();
			webSocketSubcriberPersonal = new WebSocketSubcriber<TableGameActionResult>(channelName, onConnectedAction, onMessage, onError);

		}

		return webSocketSubcriberPersonal;
	}

	public void GetAllTables(MonoBehaviour monoBehavior,  Action<List<Table>> success, Action<Exception> error)
	{
		Call<Empty, List<Table>>(monoBehavior, RequestType.POST, "all-tables", null, success, error, GetToken());
	}

	public void DiscardCard(MonoBehaviour monoBehavior, CardDiscardRequest cardDiscardRequest, Action<TableGameActionResult> success, Action<Exception> error)
    {
		Call<CardDiscardRequest, TableGameActionResult>(monoBehavior, RequestType.POST, "discardcard", cardDiscardRequest, success, error, GetToken());
	}


	// specijala
	public void CreateNewUser(MonoBehaviour monoBehavior, CreateNewUserRequest request, Action<StringResponse> success, Action<Exception> error)
	{
		Call<CreateNewUserRequest, StringResponse>(monoBehavior, RequestType.POST, "create-user", request, success, error, "");
	}

	public void CheckServer(MonoBehaviour monoBehavior, ServerStatusRequest request, Action<ServerStatus> success, Action<Exception> error)
	{
		Call<ServerStatusRequest, ServerStatus>(monoBehavior, RequestType.POST, "check-server-status", request, success, error, "");
	}
}