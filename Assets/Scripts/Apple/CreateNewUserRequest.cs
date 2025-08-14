using System;
using Newtonsoft.Json;

[Serializable]
public class CreateNewUserRequest 
{
    [JsonProperty("login", NullValueHandling = NullValueHandling.Ignore)]
    public string Login { get; set; }

    [JsonProperty("password", NullValueHandling = NullValueHandling.Ignore)]
    public string Password { get; set; }
}
