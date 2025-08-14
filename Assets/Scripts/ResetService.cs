using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;

using System.Collections.Generic;

public class ResetService : GameService
{
	
	public static new ResetService Instance
	{

		get
		{
			if (_instance == null)
			{
				_instance = new ResetService();
			}

			return (ResetService)_instance;// new GameService(); }
		}
	}

	public void ResetTable(MonoBehaviour monoBehavior, DefaultUserRequest request, Action<StringResponse> success, Action<Exception> error)
	{
		Call<DefaultUserRequest, StringResponse>(monoBehavior, RequestType.POST, "abcabc-reset-casino-table-abcabc", request, success, error, GetToken());
	}
}
