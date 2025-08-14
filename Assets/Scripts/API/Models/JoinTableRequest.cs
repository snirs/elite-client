using System;
using Newtonsoft.Json;

[Serializable]
public class JoinTableRequest : DefaultUserRequest
{
    [JsonProperty("entryCode", NullValueHandling = NullValueHandling.Ignore)]
    public String EntryCode { get; set; }

    public JoinTableRequest(string entryCode, string tableUuid, string gameUuid) : base(tableUuid, gameUuid)
    {
        this.EntryCode = entryCode;
    }
}
