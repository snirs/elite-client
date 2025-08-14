using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using Newtonsoft.Json;
using System.Threading;


/// <summary>
/// Base service for all API calls
/// </summary>
public abstract class BaseService
{

	private static int DEFAULT_TIMEOUT = 10000;
	/// <summary>
	/// Web service API call
	/// </summary>
	/// <param name="monoBehavior">Mono behavior</param>
	/// <param name="requestType">HTTP Request type.</param>
	/// <param name="path">Relative Web service Path</param>
	/// <param name="entity">POST Entity, use Empty if calling HTTP GET </param>
	/// <param name="success">Success action.</param>
	/// <param name="error">Error action.</param>
	/// <typeparam name="P">Object type that we send to server-POST</typeparam>
	/// <typeparam name="R">Response type</typeparam>
	protected void Call<P,R>(MonoBehaviour monoBehavior, RequestType requestType, string path, P entity, Action<R> success, Action<Exception> error, string token)
	{
		Thread call = new Thread(()=>WebCallForThread(requestType,path,entity,success,error, token, DEFAULT_TIMEOUT));
		call.Start();
	}

	//ovo je ako hocemo sam da definisemo timout npr za ping
	protected void Call<P, R>(MonoBehaviour monoBehavior, RequestType requestType, string path, P entity, Action<R> success, Action<Exception> error, string token, int timeout)
	{
		Thread call = new Thread(() => WebCallForThread(requestType, path, entity, success, error, token, timeout));
		call.Start();
	}


	void WebCallForThread<P,R>(	RequestType requestType,	string path, P entity,  Action<R> success, Action<Exception> error, string token, int timeout) 
	{
		try
		{
			
			R response = API.GetInstance().Execute<P, R>(requestType, ApiSettings.getApiPath() + path, entity, token, timeout);

			if (success != null)
			{
				success.Invoke(response);
			}
		}
		catch (Exception ex) //a webcall exception occured or your service returned an error
		{
			if (error != null)
			{
				error.Invoke(ex);
			}
		}
	}
		
}
