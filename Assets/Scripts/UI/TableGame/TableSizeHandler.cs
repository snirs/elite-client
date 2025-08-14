using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TableSizeHandler : MonoBehaviour
{


    public GameObject fivePlayerChairs;
    public GameObject sixPlayerChairs;
    public GameObject ninePlayerChairs;


    public GameObject fivePlayersParent;
    public GameObject sixPlayersParent;
    public GameObject ninePlayersParent;

    public GameObject[] fivePlayersGos;
    public GameObject[] sixPlayersGos;
    public GameObject[] ninePlayersGos;


    private TableObjects to;
    private TableCommon tc;

    public void Awake()
    {
        to = gameObject.GetComponent<TableObjects>();
        tc = gameObject.GetComponent<TableCommon>();
    }


    public void Set(int numberOfPlayers)
    {
        if (to.tableSeats != null  && to.tableSeats.Length == numberOfPlayers)
            return;


        tc.maxPlayers = numberOfPlayers;

        switch (numberOfPlayers)
        {
            case 5: to.tableSeats =
                    GetTableSeats(fivePlayersGos);
                    DisableAllParents();
                    DisableAllChairs();
                    fivePlayersParent.SetActive(true);
                    fivePlayerChairs.SetActive(true);
                    break;

            case 6:
                to.tableSeats =
                GetTableSeats(sixPlayersGos);
                DisableAllParents();
                DisableAllChairs();
                sixPlayersParent.SetActive(true);
                sixPlayerChairs.SetActive(true);
                break;

            case 9: to.tableSeats =
                    GetTableSeats(ninePlayersGos);
                    DisableAllParents();
                    DisableAllChairs();
                    ninePlayersParent.SetActive(true);
                    ninePlayerChairs.SetActive(true);
                    break;
        }
    }

    public void DisableAllParents()
    {
        fivePlayersParent.SetActive(false);
        sixPlayersParent.SetActive(false);
        ninePlayersParent.SetActive(false);
    }

    public void DisableAllChairs()
    {
        fivePlayerChairs.SetActive(false);
        sixPlayerChairs.SetActive(false);
        ninePlayerChairs.SetActive(false);
    }

    public TableSeat[] GetTableSeats(GameObject[] array)
    {
        TableSeat[] result = new TableSeat[array.Length];
        for (int i =0; i < array.Length; i++)
        
        {
            result[i] = array[i].GetComponent<TableSeat>();
        }
        return result;

    }
}
