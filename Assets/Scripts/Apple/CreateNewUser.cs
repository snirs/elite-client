using UnityEngine;
using UnityEngine.UI;

public class CreateNewUser : MonoBehaviour
{

    public Lobby lobby;

    public InputField textLogin;

    public InputField textPassword;

    public InputField textConfirmPassword;

    public Text textError;

    public GameObject loginPanel;

    public GameObject createNewUserPanel;


    public void Show()
    {
        textError.text = "";
        textLogin.text = "";
        textPassword.text = "";
        textConfirmPassword.text = "";


        createNewUserPanel.SetActive(true);
        loginPanel.SetActive(false);
        
    }

    CreateNewUserRequest request;
    public void CreateNewUserClick()
    {
        textError.text = "";
        if (textLogin.text.Length < 5)
        {
            textError.text = "Login needs to have at least 5 characters";
            return;
        }
        if (textPassword.text.Length < 6)
        {
            textError.text = "Password needs to have at least 6 characters";
            return;
        }
        if (textPassword.text != textConfirmPassword.text)
        {
            textError.text = "Password and Confirm password don't match!";
            return;
        }
        request = new CreateNewUserRequest();
        request.Login = textLogin.text;
        request.Password = textPassword.text;

        lobby.apiClient.CreateNewUser(request, OnCreateSuccess, OnCreateError);

    }

    private void OnCreateSuccess(StringResponse obj)
    {
        createNewUserPanel.SetActive(false);
        loginPanel.SetActive(true);
        lobby.inputUsername.text = request.Login;
        lobby.inputPassword.text = request.Password;
        lobby.Login();
    }

    private void OnCreateError(string message)
    {
        textError.text = message;
    }

    public void BackButtonClick()
    {
        createNewUserPanel.SetActive(false);
        loginPanel.SetActive(true);
    }
}
