using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResetTable : ExecuteOnMainThread
{

    public InputField inputUsername;
    public InputField inputPassword;
    public InputField inputTableUuid;


    public void ResetTableClick()
    {
        string username = inputUsername.text;
        string password = inputPassword.text;
        Token token = API.GetInstance().Authenticate(username, password, PlayerPreferences.GetDeviceId(), null);
        if (token != null && token.id != null)
        {

            PlayerPreferences.SaveToken(token.id);
            string tableUuid = inputTableUuid.text;
            DefaultUserRequest request = new DefaultUserRequest(tableUuid, null);
            ResetService.Instance.ResetTable(this, request,
                (message) =>
                {
                    Execute(() =>
                    {
                        Debug.Log("RESET RESPONSE: " + message);

                    });
                }
                ,
                (error) =>
                {
                    Execute(() =>
                    {
                        Debug.LogError("RESET ERROR: " + error);
                    });
                }
            );
        }
            
    }
 
}
