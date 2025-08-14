using UnityEngine.UI;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Dialog yes no.
/// Kako se koristi: 1) Dodati DialogYesNo prefab u sceni i iskljuciti ga
/// Dodati referencu skriptu koji ga poziva, ili ga pronaci u sceni pomocu FindObject
/// primer poziva:
/// dialogYesNo.Show("Test pitanje", "Da li volite Crvenu Zvezdu?", delegate() { odgovor.text = "Delija"; }, delegate() { odgovor.text = "Grobar"; });
/// </summary>
public class DialogYesNo : MonoBehaviour
{

	public Text question;
	public Text title;

	public Button yesButton;
	public Text yesButtonText;
	public Button noButton;
	public Text noButtonText;

	//public GameObject panelToHide;


	// Yes/No: A string, a Yes event, a No event and Cancel event
	public void Show(string title, string question, UnityAction yesEvent, UnityAction noEvent, string yesText, string noText)
	{

		this.title.text = title;
		this.question.text = question;

		
		gameObject.SetActive(true);

		yesButton.onClick.RemoveAllListeners();
		if (yesEvent != null)
		{
			yesButton.onClick.AddListener(yesEvent);
		}
		yesButton.onClick.AddListener(ClosePanel);

		noButton.onClick.RemoveAllListeners();
		if (noEvent != null)
			noButton.onClick.AddListener(noEvent);
		noButton.onClick.AddListener(ClosePanel);

		yesButtonText.text = yesText;
		yesButton.gameObject.SetActive(true);

		noButtonText.text = noText;
		noButton.gameObject.SetActive(true);

	}




	public void ClosePanel()
	{
	//	panelToHide.SetActive(true);

		gameObject.SetActive(false);
	}


}



