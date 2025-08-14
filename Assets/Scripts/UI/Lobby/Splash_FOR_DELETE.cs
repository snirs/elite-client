using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Splash// : MonoBehaviour
{

    public GameObject PokerTablePanel;
    public GameObject LoginPanel;
    public  ApiClient apiClient;
    // Start is called before the first frame update
   // void Start()
   // {
        //Debug.Log(" SPLASH!!!!  Start, loading saved local data");

        //// LocalData localdata = LocalData.getInstance();

        //string token = PlayerPreferences.LoadToken();

        //if (token != null && token!="")
        //{
        //   // Debug.Log("token found: " + localdata.token);
        //    apiClient.GetUserData(OnGetUserDataSuccess, null);

        //}
        //else
        //{
        //    OnTokenError();
        //}
 //   }



    //void OnTokenError()
    //{
    //    LoginPanel.SetActive(true);
    //    gameObject.SetActive(false);
    //}

    //void OnGetUserDataSuccess(User user)
    //{
    //    PlayerPreferences.SetCurrentUser(user);

    //    //LocalData.getInstance().avatarId = user.AvatarId;
    //    //LocalData.getInstance().userId = user.Id;
    //    //LocalData.getInstance().save();


    //    Debug.Log("User data received");
    //    Debug.Log("user id: " + user.Id);
    //    Debug.Log("first name: " + user.FirstName);

    //    PokerTablePanel.SetActive(true);
    //    gameObject.SetActive(false);
    //}
}
