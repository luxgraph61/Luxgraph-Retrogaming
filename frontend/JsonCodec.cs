using System.Text.Json;
public class JsonCodec {
 public int MaxJsonLength;
 readonly JsonSerializerOptions options=new JsonSerializerOptions{IncludeFields=true};
 public string Serialize(object value){return JsonSerializer.Serialize(value,value.GetType(),options);}
 public T Deserialize<T>(string json){return JsonSerializer.Deserialize<T>(json,options);}
}
