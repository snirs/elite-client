using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovableTableItem : MonoBehaviour
{

    private RectTransform rt;

    public CanvasGroup canvasGroup;

    private bool isMoveRunning = false;

    private IEnumerator moveCoroutine;

    public RectTransform destination;   
    
    private void Awake()
    {
        rt = gameObject.GetComponent<RectTransform>();
        canvasGroup = gameObject.GetComponent<CanvasGroup>();
    }


    public void SetPosition(RectTransform rtPosition)
    {
        if (isMoveRunning)
        {
            StopCoroutine(moveCoroutine);
        }
        rt = gameObject.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(rtPosition.anchoredPosition.x, rtPosition.anchoredPosition.y);
    }




    public void Move(RectTransform endPosition, float seconds, bool fade, bool destroy, TableCommon tc)
    {
        
        destination = endPosition;
        if (isMoveRunning)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = MoveInternal(endPosition, seconds, fade, destroy);
        isMoveRunning = true;
        StartCoroutine(moveCoroutine);
    }

    float fadeStart = 0.8f; // na koliko procenata da pocne nestaje

    public bool isMoving()
    {
        return isMoveRunning;
    }

    private IEnumerator MoveInternal(RectTransform endPositionRt, float seconds, bool fade, bool destroy)
    {
        isMoveRunning = true;
        float elapsedTime = 0;
        Vector2 startingPos = rt.anchoredPosition;
        Vector2 endPosition = endPositionRt.anchoredPosition;

        while (elapsedTime < seconds)
        {


            rt.anchoredPosition = Vector2.Lerp(startingPos, endPosition, (elapsedTime / seconds));

            if (fade)
            {
                //samo zadnjih 20 posto, nestani
               
                float currentPercent = elapsedTime / seconds;
                float alpha = 1f;
                if (currentPercent> fadeStart)
                {
                    alpha = 1 - (currentPercent - fadeStart) / (1 - fadeStart);
                }
                canvasGroup.alpha = alpha;
                
            }

            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        rt.anchoredPosition = endPosition;
        yield return null;
        isMoveRunning = false;
        if (destroy)
        {
            Destroy(gameObject);//,0.1f); // 

        }
    }
}
