using Newtonsoft.Json;
using System;

[Serializable]
public class DefaultUserRequest 
{
    [JsonProperty("tableUuid", NullValueHandling = NullValueHandling.Ignore)]
    public String TableUuid { get; set; }

    [JsonProperty("gameUuid", NullValueHandling = NullValueHandling.Ignore)]
    public String GameUuid { get; set; }

    public DefaultUserRequest(string tableUuid, string gameUuid)
    {
        TableUuid = tableUuid;
        if (gameUuid == null)
            gameUuid = "empty";
        GameUuid = gameUuid;
    }

    public DefaultUserRequest()
    {
    }


}
