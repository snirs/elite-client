using System;
using Newtonsoft.Json;

[Serializable]
public class LoginRequest
{

    private class InternalLogin
    {
        public string username;
        public string dateTime;
        public string did;

        public InternalLogin(string username, string dateTime, string did)
        {
            this.username = username;
            this.dateTime = dateTime;
            this.did = did;
        }
    }


    [JsonProperty("username", NullValueHandling = NullValueHandling.Ignore)]
    public string username { get; set; }

    [JsonProperty("password", NullValueHandling = NullValueHandling.Ignore)]
    public string password { get; set; }

    [JsonProperty("rememberMe", NullValueHandling = NullValueHandling.Ignore)]
    public bool rememberMe { get; set; }

    [JsonProperty("did", NullValueHandling = NullValueHandling.Ignore)]
    public string did { get; set; }

    [JsonProperty("xid", NullValueHandling = NullValueHandling.Ignore)]
    public string xid { get; set; }

    [JsonProperty("dateTime", NullValueHandling = NullValueHandling.Ignore)]
    public string dateTime { get; set; }

    public LoginRequest(string username, string password, string did)
    {
        this.username = username;
        this.password = password;
        this.did = did;
        this.dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        InternalLogin internalLogin = new InternalLogin(username, dateTime, did);
        string serailized = Newtonsoft.Json.JsonConvert.SerializeObject(internalLogin);
        this.xid = XORCrypt.encrypt(serailized, username +""+"1"+"");
    }
}
