using Newtonsoft.Json;

public class Token {


	private string _id;

	private User _user;
	/// <summary>
	/// A unique and unpredictable security key (server creates this key for your login information -mostly username and password- and sends to you, so for other API calls you can use this key to identify your self)
	/// </summary>
	[JsonProperty("id_token", NullValueHandling = NullValueHandling.Ignore)]
	public string id
	{
		get { return _id; }
		set
		{
			_id = value;
		}
	}

	[JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
	public User User
	{
		get { return _user; }
		set
		{
			_user= value;
		}
	}

}
