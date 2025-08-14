using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RaisePanelNumberPad : MonoBehaviour
{

    public Button editButton;

    public Text editButtonAmountText;

    public RaisePanel2 raisePanel2;
    public GameObject numberPadPanelGo;

    public BetButtonsController betButtonsController;

    public Button buttonOk;

    public TableCommon tc;

    public PanelState state = PanelState.CLOSED; // 0-zatvoreno, 1-otvoreno


    public void EditButtonClick()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        if (state == PanelState.CLOSED)
            SetState(PanelState.OPEN);
        else
            SetState(PanelState.CLOSED);

    }

    // Start is called before the first frame update
    public void SetState(PanelState newState)
    {
        if (state == newState) return;

        if (newState == PanelState.OPEN)
        {
            raisePanel2.SetState(PanelState.CLOSED);
            editButtonAmountText.text = "";
            numberPadPanelGo.SetActive(true);
            buttonOk.interactable = false;

        }
        else
        {
            numberPadPanelGo.SetActive(false);
            buttonOk.interactable = false;
        }
        state = newState;

    }


    public void NumberClicked(int number)
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        if (number == 0 && editButtonAmountText.text == "") return;//no leading zeros
        if (editButtonAmountText.text.Length > 9) return;

        string newValue = editButtonAmountText.text + number.ToString();
        SetValue(newValue);

    }

    public void DeleteNumber()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        if (editButtonAmountText.text.Length>0)
        {
            string newValue = editButtonAmountText.text.Remove(editButtonAmountText.text.Length - 1);
            SetValue(newValue);
        }
         
    }

    //abs value ovde u pitanju
    private void SetValue(string newValue)
    {
        editButtonAmountText.text = newValue;
        bool validValue = false;
        if (newValue.Length == 0)
        {
            validValue = false;
        }
        else {
            int iValue = int.Parse(newValue);
            if (betButtonsController.TrySetRaiseDiffValueFromExternal(iValue))
            {
                validValue = true;
               
            }
            else
            {
                validValue = false;
            }
        }

        if (validValue)
        {
            buttonOk.interactable = true;
        }
        else
        {
            buttonOk.interactable = false;
        }
        
    }


    public void CloseButtonClick()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        SetState(PanelState.CLOSED);
    }

    public void ButtonOkClick()
    {
        betButtonsController.RaiseClicked();
    }
}
