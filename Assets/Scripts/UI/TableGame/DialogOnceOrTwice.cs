using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DialogOnceOrTwice : MonoBehaviour
{


    public ApiClient apiClient;

    public TableCommon tc;

    Coroutine closeMeCor;

    private string tableUuid;


    public  GameObject mainGameObject;


    public void Show(TableGameActionResult actionResult,  string tableUuid)
    {

       
        this.tableUuid = tableUuid;

        mainGameObject.SetActive(true);

        try
        {
            float remainingTimeInSeconds = 29;
            GameResult grTimeLeft = tc.GetGameResultByType(actionResult, GameResultType.GAME_STATE_TIME_LEFT);
            if (grTimeLeft!=null)
            {
                int serverValue = int.Parse(grTimeLeft.Value);
                remainingTimeInSeconds = serverValue / 1000f;
            }


            //oduzmi delic sekunde
            float closeAfter = remainingTimeInSeconds - 0.8f;
            if (closeAfter < 0) closeAfter = 0.1f;
            {
                if (closeMeCor != null) StopCoroutine(closeMeCor);
                closeMeCor = StartCoroutine(CloseMeAfterTime(closeAfter));
            }

        }
        catch (System.Exception ex)
        {
            Debug.LogError("nisam uspeo da postavim timer za dialog Discard Card " + ex.Message);
        }

    }

    IEnumerator CloseMeAfterTime(float time)
    {

        yield return new WaitForSeconds(time);
        SendUserAction(false);
        Hide();
        yield return null;
    }

    public bool IsOpen()
    {
        return mainGameObject.activeSelf;
    }

    public void Hide()
    {
        this.StopAllCoroutines();
        mainGameObject.SetActive(false);
    }

    public void SendUserAction(bool doubleAllIn)
    {
        DoubleAllInRequest doubleAllInRequest = new DoubleAllInRequest();
        doubleAllInRequest.TableUuid = this.tableUuid;
        doubleAllInRequest.DoubleAllIn = doubleAllIn;
        apiClient.SendDoubleAllInRequest(doubleAllInRequest);

        GameObject canvasMultiple = GameObject.FindGameObjectsWithTag("CanvasMultiple")[0];//.GetComponent<MTablesController>();
        MTablesController mTablesController = canvasMultiple.GetComponentsInChildren<MTablesController>()[0];
        mTablesController.HideCounterOnLocalUserAction(PlayerPreferences.GetCurrentTable().Uuid);

    }

    public void OnceClicked()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        SendUserAction(false);
        Hide();
    }

    public void TwiceClicked()
    {
        tc.PlaySound(SoundClip.BUTTON_CLICK);
        SendUserAction(true);
        Hide();
    }
}
