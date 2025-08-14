using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using System;
using System.Security.Authentication;

public class API  {

	private static API instance = null;

	//private static Token token;

	// Simple logging that works without Unity dependencies
	private void Log(string message) {
		#if UNITY_EDITOR || UNITY_STANDALONE
		Debug.Log(message);
		#else
		Console.WriteLine(message);
		#endif
	}

	public static API GetInstance() {
		if(instance == null){
			instance = new API();
		}
		return instance;
	}

	public enum ExecuteType{
		GET,
		POST,
		DELETE,
		PUT
	}

	public static string BAD_REQUEST_MSG_PREFIX = "-brex-";

	public Token Authenticate(string username, string password, string deviceId, string fbAuthToken)
	{
		try 
		{
			
//			Debug.Log("Starting authentication");
			HttpWebRequest request;

			LoginRequest loginRequest = new LoginRequest(username, password, deviceId);

			String body;
			if (fbAuthToken==null) {
				request =   (HttpWebRequest)WebRequest.Create(ApiSettings.getApiPath() + "authenticate");
				body = JsonConvert.SerializeObject(loginRequest);//     "{\"password\": \""+password+"\", \"rememberMe\": true, \"username\": \""+ username +"\"}";
			}

			else {
				request =   (HttpWebRequest)WebRequest.Create(ApiSettings.getApiPath() + "authenticate/facebook");
				body = fbAuthToken;
			}
			 
			request.Method = "POST";
			request.Timeout = 10000;

			var encoding = new System.Text.UTF8Encoding();
			var bytes = encoding.GetBytes(body);
			request.ContentType = "application/json";
 			request.ContentLength = bytes.Length;

			request.GetRequestStream().Write(bytes, 0, bytes.Length);

			var response = request.GetResponse();

			using (var reader = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8))
			{
				string responseString = reader.ReadToEnd();
				//just trying to convert response to my helper empty dto, so i can understand if any error happened:)
				Token token = JsonConvert.DeserializeObject<Token>(responseString);
				//Debug.Log("response string: " + responseString);
				//Debug.Log("token id: " + token.id);
				return token;
		}

		}
		catch (System.Exception ex){
			Log("Authentication exception: " + ex.Message);
			//isto kao i HandleException
			if (ex is WebException)
			{
				WebException webex = (WebException)ex;

				if (webex.Response == null)
				{
					throw new Exception("Cannot access server");
				}

				if (webex.Response.Headers[ERROR_HEADER] != null)
				{
					//ovo je custom odgovor stigao sa servera, na ovom najnizem nivou necemo da gledamo sadrzaj poruke, ali to mozemo na sledecem
					string messageForClient = webex.Response.Headers[ERROR_HEADER];

					if (messageForClient != null && messageForClient.ToLower().Contains(BAD_REQUEST_MSG_PREFIX))
					{
						messageForClient = messageForClient.Replace(BAD_REQUEST_MSG_PREFIX, "");
					}
					else
					{
						messageForClient = "Authentication exception";
					}
					throw new Exception(messageForClient);
				}
				else
                {
					throw ex;
                }

			}
			else
            {
				throw ex;
            }

			//throw new AuthenticationException("Authentication exception", ex);
		}

	}

	private HttpWebRequest CreateRequest(RequestType type, string url, string token, int timeout)
	{
		var request =   (HttpWebRequest)WebRequest.Create(url);
		switch(type)
		{
			case RequestType.GET: request.Method = "GET"; break;
			case RequestType.POST: request.Method = "POST"; break;
			case RequestType.DELETE:  request.Method = "DELETE"; break;	
			case RequestType.PUT:  request.Method = "PUT"; break;	
		}
		request.Timeout = timeout;
		request.Headers.Add("Authorization","Bearer "+ token);
		request.ContentType = "application/json";

		return request;
	}

	public R Execute<P, R>(RequestType requestType, String url, P entity, string token, int timeout)
	{
		if (requestType == RequestType.GET)
			return ExecuteGet<R>(url, true, token, timeout);
		else if (requestType == RequestType.PUT)
			return ExecutePut<P,R>(url,entity,true,  token, timeout);
		else if (requestType == RequestType.POST)
				return ExecutePost<P,R>(url,entity,true, token, timeout);
		else if (requestType == RequestType.DELETE)
			return ExecuteDelete<R>(url,true, token, timeout);
		else
			return default(R);

	}
		
	private T ExecuteGet<T>(String url, bool auth, string token, int timeout) 
	{

		if (token == null || token == "")
        {
			throw new AuthenticationException("You have to login");

		}
		try {
			var request = CreateRequest(RequestType.GET,url, token, timeout);
			var response = (HttpWebResponse)  request.GetResponse();
			var statusCode = response.StatusCode;
		//	Log("response code: " + statusCode.ToString());
			var reader = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8);
			String responseString =  reader.ReadToEnd();
//			Log("response string: " + responseString);

			switch(statusCode)
			{
				case HttpStatusCode.OK:
					try {
					T t = JsonConvert.DeserializeObject<T>(responseString);
					return t;
					}
					catch (Exception ex) 
					{
						throw new Exception("Something went wrong", ex);
						//throw new Exception("Cannot deserialize json object: " + responseString, ex);
					}

				case HttpStatusCode.BadRequest: //mozda istekao token?
					try {
						
						var errorObject = new { error = "" };
						var errorJsonObject = JsonConvert.DeserializeAnonymousType(responseString, errorObject);
						if (errorJsonObject.error != null && errorJsonObject.error == "invalid_grant" && auth)
						{
							throw new Exception("You have to login");
							//Authenticate();
							//return ExecuteGet<T>(url,false);
						}

					}
					catch (Exception ex)
					{
						throw new Exception("Something went wrong", ex);
						//throw new Exception ("400 Error trying to re-authenticate", ex);
					}
					break;


				default:
					throw new Exception(statusCode.ToString() + " " + responseString);
				}

			}
		catch (Exception ex)
		{
			HandleException(ex);
		}

		return default(T);

	}
	/// <summary>
	/// Executes the post.
	/// </summary>
	/// <returns>The post.</returns>
	/// <param name="url">URL.</param>
	/// <param name="auth">If set to <c>true</c> auth.</param>
	/// <typeparam name="R">Response type param.</typeparam>
	/// <typeparam name="P">Post object type param</typeparam>
	/// 
	private R ExecutePut<P,R>(String url, P entity, bool auth, string token, int timeout) 
	{
		if (token == null || token == "")
		{
			throw new AuthenticationException("You have to login");

		}
		try {
			var request = CreateRequest(RequestType.PUT,url, token, timeout);

			var dataToSend = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(entity));
			request.ContentLength = dataToSend.Length;
			request.GetRequestStream().Write(dataToSend, 0, dataToSend.Length);

			var response = (HttpWebResponse)  request.GetResponse();
			var statusCode = response.StatusCode;
			Log("response code: " + statusCode.ToString());
			var reader = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8);
			String responseString =  reader.ReadToEnd();
			Log("response string: " + responseString);

			switch(statusCode)
			{
				case HttpStatusCode.OK:
					try {
						R r = JsonConvert.DeserializeObject<R>(responseString);
						return r;
					}
					catch (Exception ex) 
					{
						throw new Exception("Something went wrong", ex);
						//	throw new Exception("Cannot deserialize json object: " + responseString, ex);
					}

				case HttpStatusCode.BadRequest: //mozda istekao token?
					try {

						var errorObject = new { error = "" };
						var errorJsonObject = JsonConvert.DeserializeAnonymousType(responseString, errorObject);
						if (errorJsonObject.error != null && errorJsonObject.error == "invalid_grant" && auth)
						{
							throw new Exception("You have to login");
							//Authenticate();
							//return ExecutePut<P,R>(url,entity, false);
						}

					}
					catch (Exception ex)
					{
						throw new Exception("Something went wrong", ex);
						//throw new Exception ("400 Error trying to re-authenticate", ex);
					}
					break;


				default:
					throw new Exception("Something went wrong");
					//throw new Exception(statusCode.ToString() + " " + responseString);
			}

		}
		catch (Exception ex)
		{
			HandleException(ex);
		}

		return default(R);

	}



	private R ExecutePost<P,R>(String url, P entity, bool auth, string token, int timeout) 
	{
		if((token is null || token == "") && !url.Contains("register") && !url.Contains("check") && !url.Contains("create"))
		{
			throw new AuthenticationException("You have to login");
		
		}
		try {
			var request = CreateRequest(RequestType.POST,url, token, timeout);

			var serialized = JsonConvert.SerializeObject(entity);
			var dataToSend = Encoding.UTF8.GetBytes(serialized);
			//var dataToSend = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(entity));
			request.ContentLength = dataToSend.Length;
			request.GetRequestStream().Write(dataToSend, 0, dataToSend.Length);

			var response = (HttpWebResponse)  request.GetResponse();
			var statusCode = response.StatusCode;
//			Debug.Log("response code: " + statusCode.ToString());
			var reader = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8);
			String responseString =  reader.ReadToEnd();
	//		Debug.Log("response string: " + responseString);

			switch(statusCode)
			{
				case HttpStatusCode.OK:
					try {
						if (responseString == "" || (typeof(R) == typeof(Empty)))
							return default(R);
						R r = JsonConvert.DeserializeObject<R>(responseString);
						return r;
					}
					catch (Exception ex) 
					{
						throw new Exception("Something went wrong", ex);
						//throw new Exception("Cannot deserialize json object: " + responseString, ex);
					}
				case HttpStatusCode.Created:
					{
						if (responseString == "" || (typeof(R) == typeof(Empty)))
							return default(R);
						R r = JsonConvert.DeserializeObject<R>(responseString);
						return r;
					}

				case HttpStatusCode.BadRequest: //mozda istekao token?
					try {

						var errorObject = new { error = "" };
						var errorJsonObject = JsonConvert.DeserializeAnonymousType(responseString, errorObject);
						if (errorJsonObject.error != null && errorJsonObject.error == "invalid_grant" && auth)
						{
							throw new Exception("You have to login");
				
						}

					}
					catch (Exception ex)
					{
						throw new Exception("Something went wrong", ex);
						//throw new Exception ("400 Error trying to re-authenticate", ex);
					}
					break;


				default:
					throw new Exception("Something went wrong");
					//throw new Exception(statusCode.ToString() + " " + responseString);
			}

		}
		//catch (WebException ex)
		//{
		//	using (var stream = ex.Response.GetResponseStream())
		//	using (var reader = new System.IO.StreamReader(stream))
		//	{
		//		String result = reader.ReadToEnd();
		//		Debug.Log("ERROR MESSAGE: " + result);
		//		HandleException(ex);
		//		Console.WriteLine();
		//	}
		//}

		catch (Exception ex)
		{
			HandleException(ex);
		}

		return default(R);

	}

	private T ExecuteDelete<T>(String url, bool auth, string token, int timeout) 
	{
		//ne koristi se
		
		if (token == null || token == "")
		{
			throw new AuthenticationException("You have to login");

		}
		try {
			var request = CreateRequest(RequestType.DELETE,url, token, timeout);
			var response = (HttpWebResponse)  request.GetResponse();
			var statusCode = response.StatusCode;
			Log("response code: " + statusCode.ToString());
			var reader = new System.IO.StreamReader(response.GetResponseStream(), Encoding.UTF8);
			String responseString =  reader.ReadToEnd();
			Log("response string: " + responseString);

			switch(statusCode)
			{
				case HttpStatusCode.OK:
					try {
						T t = JsonConvert.DeserializeObject<T>(responseString);
						return t;
					}
					catch (Exception ex) 
					{
						throw new Exception("Something went wrong", ex);
						//throw new Exception("Cannot deserialize json object: " + responseString, ex);
					}

				case HttpStatusCode.BadRequest: //mozda istekao token?
					try {

						var errorObject = new { error = "" };
						var errorJsonObject = JsonConvert.DeserializeAnonymousType(responseString, errorObject);
						if (errorJsonObject.error != null && errorJsonObject.error == "invalid_grant" && auth)
						{
							throw new Exception("You have to login");
							//Authenticate();
							//return ExecuteGet<T>(url,false);
						}

					}
					catch (Exception ex)
					{
						throw new Exception("Something went wrong", ex);
						//throw new Exception ("400 Error trying to re-authenticate", ex);
					}
					break;


				default:
					throw new Exception("Something went wrong");
					//throw new Exception(statusCode.ToString() + " " + responseString);
			}

		}
		catch (Exception ex)
		{
			HandleException(ex);
		}

		return default(T);

	}


	private const string ERROR_HEADER = "X-elitePokerApp-error";

	public void HandleException(Exception ex)
    {
		if (ex is WebException)
		{
			WebException webex = (WebException)ex;

            if (webex.Response == null)
            {
				throw new Exception("Cannot access server");
            }

			if (webex.Response.Headers[ERROR_HEADER] != null)
			{
                //ovo je custom odgovor stigao sa servera, na ovom najnizem nivou necemo da gledamo sadrzaj poruke, ali to mozemo na sledecem
				throw new Exception(webex.Response.Headers[ERROR_HEADER]);
			}

		}

		throw ex;

	}



    // PROVERA HEADERA
	//		catch (WebException webex)
	//		{
	//			for(int i = 0; i < webex.Response.Headers.Count; ++i)
	//			{
	//				string header = webex.Response.Headers.GetKey(i);
	//				foreach(string value in webex.Response.Headers.GetValues(i))
	//				{
	//					Debug.Log("header: " + header + ", value: " + value);
	//				}
	//			}
	//		}

}



