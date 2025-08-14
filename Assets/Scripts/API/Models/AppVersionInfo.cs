using System;
using Newtonsoft.Json;

[Serializable]
public class AppVersionInfo 
{
    [JsonProperty("minAndroidBuildNumber", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 MinAndroidBuildNumber { get; set; }

    [JsonProperty("minIosBuildNumber", NullValueHandling = NullValueHandling.Ignore)]
    public Int32 MinIosBuildNumber;

    [JsonProperty("minAndroidVersion", NullValueHandling = NullValueHandling.Ignore)]
    public String MinAndroidVersion { get; set; }

    [JsonProperty("minIosVersion", NullValueHandling = NullValueHandling.Ignore)]
    public String MinIosVersion;

}






