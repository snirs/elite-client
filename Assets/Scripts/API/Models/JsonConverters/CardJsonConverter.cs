using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System;
using Newtonsoft.Json.Linq;

public class CardJsonConverter : JsonConverter
{
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        var card = value as Card;
        
        writer.WriteValue(card.Id);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken obj = JToken.Load(reader);
        if (obj.Type == JTokenType.Null) return null;
        int cardId = (int)obj;//["Latitude"];
        return Card.getById(cardId);
     
    }

    public override bool CanRead
    {
        get { return true; }
    }

    public override bool CanConvert(Type objectType)
    {
        return true;// objectType == typeof(Card);
    }
}

//public class CardJsonConverter : JsonConverter<Card>
//{
//    public override bool CanConvert(Type objectType)
//    {
//        return typeof(Card).IsAssignableFrom(objectType);
//    }

//    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
//    {
//        JToken obj = JToken.Load(reader);
//        if (obj.Type == JTokenType.Null) return null;
//        double latitude = (double)obj["Latitude"];
//        double longitude = (double)obj["Longitude"];
//        return GeographyPoint.Create(latitude, longitude);
//    }

//    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
//    {
//        GeographyPoint point = (GeographyPoint)value;
//        JObject obj = new JObject(
//            new JProperty("Latitude", new JValue(point.Latitude)),
//            new JProperty("Longitude", new JValue(point.Longitude))
//        );
//        obj.WriteTo(writer);
//    }
//}

