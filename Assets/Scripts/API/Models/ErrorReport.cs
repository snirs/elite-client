using System;
using Newtonsoft.Json;

[Serializable]
public class ErrorReport
{
    [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
    public String Message { get; set; }

    [JsonProperty("stackTrace", NullValueHandling = NullValueHandling.Ignore)]
    public String StackTrace;

    public ErrorReport(string message, string stackTrace) {
        this.Message = message;
        this.StackTrace = stackTrace;
    }

}
