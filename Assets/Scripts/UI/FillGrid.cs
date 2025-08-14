using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class FillGrid : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        var gridLayout = GetComponent<GridLayoutGroup>();
        var rectTrans = GetComponent<RectTransform>();
        float cellSizeWidth = 630 * Screen.width / Screen.height * 0.7f; // rectTrans.rect.width;
        gridLayout.cellSize = new Vector2(cellSizeWidth, gridLayout.cellSize.y);
        rectTrans.sizeDelta = new Vector2(rectTrans.sizeDelta.x, 16 * gridLayout.cellSize.y + 15);
       
    }
}
