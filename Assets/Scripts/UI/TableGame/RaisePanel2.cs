using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class RaisePanel2 : MonoBehaviour
{
    public GameObject raisePanel2Go;

    public Image arrowImage;

    public PanelState state = PanelState.CLOSED;

    public RaisePanelNumberPad raisePanelNumberPad;

    public BetButtonsController betButtonsController;

    public TableCommon tc;

    public Button buttonAllIn;

    public Button buttonFullPot;

    public Button buttonHalfPot;

    public Button buttonThreeQuartersPot;

    public Text textButtonAllIn;

    public Text textButtonFullPot;

    public Text textButtonHalfPot;

    public Text textButtonThreeQuartersPot;


    public void ShowButtonClick()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        if (state == PanelState.CLOSED)
            SetState(PanelState.OPEN);
        else
            SetState(PanelState.CLOSED);

    }

    public void CloseButtonClick()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        SetState(PanelState.CLOSED);
    }

    public void SetState(PanelState newState)
    {
        if (state == newState) return;

        if (newState == PanelState.OPEN)
        {

            raisePanelNumberPad.SetState(PanelState.CLOSED);
            raisePanel2Go.SetActive(true);
            arrowImage.GetComponent<RectTransform>().rotation = Quaternion.Euler(0f, 0f, 180f);
            SetButtonsState();

        }
        else
        {
            raisePanel2Go.SetActive(false);
            arrowImage.GetComponent<RectTransform>().rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        state = newState;

    }

    public void SetButtonsState()
    {
        decimal myAllInValueDiff = betButtonsController.GetAllInDiff();
        decimal totalPotValueDiff = betButtonsController.GetTotalPotValueDiff();
        decimal halfPotValueDiff = (totalPotValueDiff * 0.5M);
        decimal threeQuarterPotValueDiff = (totalPotValueDiff * 0.75M);


        Color disabledTextColor = new Color(0.5f, 0.5f, 0.5f);
        //fix all in
        if (betButtonsController.isAllowedRaiseValueDiff(myAllInValueDiff))
        {
            buttonAllIn.interactable = true;
            textButtonAllIn.color = Color.white;
        }
        else
        {
            buttonAllIn.interactable = false;
            textButtonAllIn.color = disabledTextColor;
        }


        //fix full pot
        if (betButtonsController.isAllowedRaiseValueDiff(totalPotValueDiff))
        {
            buttonFullPot.interactable = true;
            textButtonFullPot.color = Color.white;
        }
        else
        {
            buttonFullPot.interactable = false;
            textButtonFullPot.color = disabledTextColor;
        }

        //fix half pot
        if (betButtonsController.isAllowedRaiseValueDiff(halfPotValueDiff))
        {
            buttonHalfPot.interactable = true;
            textButtonHalfPot.color = Color.white;
        }
        else
        {
            buttonHalfPot.interactable = false;
            textButtonHalfPot.color = disabledTextColor;
        }

        //fix 3/4 pot
        if (betButtonsController.isAllowedRaiseValueDiff(threeQuarterPotValueDiff))
        {
            buttonThreeQuartersPot.interactable = true;
            textButtonThreeQuartersPot.color = Color.white;
        }
        else
        {
            buttonThreeQuartersPot.interactable = false;
            textButtonThreeQuartersPot.color = disabledTextColor;
        }

    }

    public void AllInButtonClicked()
    {
        decimal allInValueDiff = betButtonsController.GetAllInDiff();

        if (betButtonsController.TrySetRaiseDiffValueFromExternal(allInValueDiff))
        {
            
        }
        SetState(PanelState.CLOSED);

    }

    public void FullPotButtonClicked()
    {
        decimal totalPotValueDiff = betButtonsController.GetTotalPotValueDiff();

        if (betButtonsController.TrySetRaiseDiffValueFromExternal(totalPotValueDiff))
        {
            
        }
        SetState(PanelState.CLOSED);

    }

    public void HalfPotButtonClicked()
    {
        decimal totalPotValueDiff = betButtonsController.GetTotalPotValueDiff();
        int halfPotValueDiff = (int)(totalPotValueDiff * 0.5m);

        if (betButtonsController.TrySetRaiseDiffValueFromExternal(halfPotValueDiff))
        {
            
        }
        SetState(PanelState.CLOSED);

    }

    public void ThreeQuartersPotButtonClicked()
    {
        decimal totalPotValueDiff = betButtonsController.GetTotalPotValueDiff();
        int threeQuarterPotValueDiff = (int)(totalPotValueDiff * 0.75m);

        if (betButtonsController.TrySetRaiseDiffValueFromExternal(threeQuarterPotValueDiff))
        {
           
        }
        SetState(PanelState.CLOSED);

    }

   
}
