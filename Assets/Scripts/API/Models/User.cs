using Newtonsoft.Json;
using System;

[Serializable]
public class User{

	[JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
	private int _id;
	public int Id
	{
		get { return _id; }
		set
		{
			_id = value;
		}
	}	

	[JsonProperty("avatarId", NullValueHandling = NullValueHandling.Ignore)]
	private int _avatarId;
	public int AvatarId
	{
		get { return _avatarId; }
		set
		{
			_avatarId = value;
		}
	}	


	[JsonProperty("firstName", NullValueHandling = NullValueHandling.Ignore)]
	private string _firstName;
	public string FirstName
	{
		get { return _firstName; }
		set
		{
			_firstName = value;
		}
	}

	[JsonProperty("country", NullValueHandling = NullValueHandling.Ignore)]
	public string Country { get; set; }

	[JsonProperty("uuid", NullValueHandling = NullValueHandling.Ignore)]
	public string Uuid { get; set; }

	[JsonProperty("balance", NullValueHandling = NullValueHandling.Ignore)]
	public decimal Balance { get; set; }

	[JsonProperty("lastName", NullValueHandling = NullValueHandling.Ignore)]
	private string _lastName;
	public string LastName
	{
		get { return _lastName; }
		set
		{
			_lastName = value;
		}
	}	


	[JsonProperty("login", NullValueHandling = NullValueHandling.Ignore)]
	private string _login;
	public string Login
	{
		get { return _login; }
		set
		{
			_login = value;
		}
	}

	[JsonProperty("nickname", NullValueHandling = NullValueHandling.Ignore)]
	public String NickName { get; set; }

	override
	public string ToString()
	{
		return "id: " + Id + ", firstName: " + FirstName + ", login: " + Login;
	}


	[JsonProperty("appVersionInfo", NullValueHandling = NullValueHandling.Ignore)]
	public AppVersionInfo appVersionInfo { get; set; }

	//samo za apple 
	[JsonProperty("a", NullValueHandling = NullValueHandling.Ignore)]
	public int? AwardAmount { get; set; }

}
