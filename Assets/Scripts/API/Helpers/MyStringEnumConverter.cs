using Newtonsoft.Json.Converters;

//ovo je da bi radilo na iPhonu, bez toga bace neki exception zato sto Unity prilikom pakovanja ne ubaci sav kod iz klase StringEnumConverter
public class MyStringEnumConverter : StringEnumConverter
{

}
