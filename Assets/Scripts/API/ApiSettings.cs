public class ApiSettings  {

 
	// public static string serverUrl = "localhost:8080";
	
	//trenutna verzija - LOCAL DEVELOPMENT
	public static string serverUrl = "localhost:8080";



	public static string getApiPath()
	{
		
		return @"http://" + serverUrl + "/api/";

	}

	public static string getWebSocketPath()	
	{

		return @"ws://" + serverUrl + "/my-ws-direct";
	}



}
