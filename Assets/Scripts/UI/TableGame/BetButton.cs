using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BetButton : MonoBehaviour
{
    public Image buttonBackground;

    public Sprite enabledSprite;
    public Sprite disabledSprite;
    public Sprite autoCommandSprite;

    public Image icon;
    public Text text1;
    public Text text2;

    Color disabledTextColor = new Color (0.5f, 0.5f, 0.5f);
    Color autoCommandTextColor = new Color(0, 1, 0.01f);

    public enum BetButtonState
    {
        INNACTIVE,
        AUTO_COMMAND_OFF,
        AUTO_COMMAND_ON,
        ENABLED
       
        
    }

    public BetButtonState state = BetButtonState.ENABLED;

    public void SetState(BetButtonState newState)
    {
        this.state = newState;

        switch (newState)
        {
            case BetButtonState.ENABLED:
                buttonBackground.sprite = enabledSprite;
                icon.color = Color.white;
                text1.color = Color.white;
                text2.color = Color.white;

                break;
            case BetButtonState.INNACTIVE:
                buttonBackground.sprite = disabledSprite;
                icon.color = disabledTextColor;
                text1.color = disabledTextColor;
                text2.color = disabledTextColor;

                break;

            case BetButtonState.AUTO_COMMAND_OFF:
                buttonBackground.sprite = disabledSprite;
                icon.color = disabledTextColor;
                text1.color = disabledTextColor;
                text2.color = disabledTextColor;

                break;
            case BetButtonState.AUTO_COMMAND_ON:
                buttonBackground.sprite = autoCommandSprite;
                icon.color = autoCommandTextColor;
                text1.color = autoCommandTextColor;
                text2.color = autoCommandTextColor;
                break;
        }
    }


}
