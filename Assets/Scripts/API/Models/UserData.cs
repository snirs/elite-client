using System;
using Newtonsoft.Json;

[Serializable]
public class UserData 
{
    [JsonProperty("uuid", NullValueHandling = NullValueHandling.Ignore)]
    public String Uuid { get; set; }

    [JsonProperty("amount", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 Amount;

    [JsonProperty("avatar_id", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 AvatarId { get; set; }

    [JsonProperty("nickname", NullValueHandling = NullValueHandling.Ignore)]
    public String NickName { get; set; }
}
