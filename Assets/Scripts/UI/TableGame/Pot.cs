using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pot : MonoBehaviour
{
    private TableGameActionResult actionResult;

    private List<PlayerData> playersData;

    private PlayerData myPlayerData;

    private TableObjects to;

    private TableCommon tc;

    public List<Chip> potChips;

    public RectTransform potPositionSingle;

    public RectTransform potPositionMultiple;

    public RectTransform girlRt; //girl objekat, zakacen za svog parenta

    public RectTransform jackpotRt; //jackpot objekat zakacen za svog parenta

    public RectTransform girlRelativePosition;//pozicija devojke kada bi bila zakacena za pot parenta, sluzi da im saljemo cipove bez menjana parenta i Z-ordera

    public RectTransform jackpotRelativePosition;//pozicija jackpota kada bi bio zakacen za pot parenta, sluzi da im saljemo cipove bez menjana parenta i Z-ordera


    public GameObject potParent;

    public float animationTime = 0.45f;

    //VAZNO, POT IMA DRUGAJI TAG OD CHIP GROUP, INACE CE GA RESET OBRISATI

    public void Awake()
    {
      
        to = gameObject.GetComponent<TableObjects>();

    
        tc = gameObject.GetComponent<TableCommon>();


        foreach (Chip potChip in potChips)
        if (potChip != null)
        {
            if (potChip.canvasGroup == null)
            {
                    potChip.canvasGroup = potChip.GetComponent<CanvasGroup>();
            }

            potChip.canvasGroup.alpha = 0;
        }


        Transform originalParent = jackpotRelativePosition.transform.parent;

        //fix da postavimo relativni polozaj dzekpota u odnosu na pot
        //vazno SetParent(..,true) ce zadrzati polozaj objekta na ekranu, ako samo dodelimo .parent = to se nece desiti!!!
        //zapamtimo originalnog parenta, dodelimo ga dzekpotu, postovimo na centar dzekpota i onda vratimo nazad
        jackpotRelativePosition.transform.SetParent(jackpotRt.transform, true);
        jackpotRelativePosition.anchoredPosition = new Vector2(0, 0);
        jackpotRelativePosition.SetParent(originalParent, true);



    }

    public void Collect(TableGameActionResult actionResult, List<PlayerData> playersData, PlayerData myPlayerData, bool reduceCommision)
    {
        this.actionResult = actionResult;
        this.playersData = playersData;
        this.myPlayerData = myPlayerData;

        StartCoroutine(CollectInternal(reduceCommision));

    }


    public void SetValue(decimal value, int potIndex)
    {

        if (value == 0)
        {
            potChips[potIndex].canvasGroup.alpha = 0;
        }
        else
        {
            potChips[potIndex].canvasGroup.alpha = 1;
        }
        potChips[potIndex].SetValue(value);

    }

    public bool UncollectedChipsOnTableExist()
    {
        foreach (TableSeat tableSeat in to.tableSeats)
        {
            List<GameObject> uncollectedChips = tc.FindChildGameObjectInWithTag(tableSeat.transform, "ChipGroup");
            if (uncollectedChips.Count>0)
            {
                return true;
            }

        }
        return false;
    }

    IEnumerator CollectInternal(bool reduceCommision)
    {

        List<PotValue> potValues = tc.GetPotValues(actionResult);

        SetZeroPotPosition(potValues, true);

        bool collectPerformed = false;



        bool didReturn = ReturnChipsToPlayers(potValues);

        if (didReturn)
        {
            yield return new WaitForSeconds(0.5f);
        }
  

        foreach (TableSeat tableSeat in to.tableSeats)
        {
            List<GameObject> uncollectedChips = tc.FindChildGameObjectInWithTag(tableSeat.transform, "ChipGroup");

            foreach (GameObject chipGo in uncollectedChips )
            {
                Chip chip = chipGo.GetComponent<Chip>();
               // Debug.Log("Uncollected chip, value: " + chip.value);
                chip.transform.parent = potParent.transform;
                float time = Random.Range(0.3f, 0.5f);
                
                chip.Move(potPositionSingle, time, true, true, tc); 
                collectPerformed = true;
            }

        }

        if (collectPerformed)
        {
            //pauza samo ako je bilo cipova
            yield return new WaitForSeconds(animationTime);
        }

        foreach (PotValue potValue in potValues )
        {
            decimal value = potValue.Value;
            if (reduceCommision)
            {
                value = potValue.Value - potValue.Commission;

                if (potValue.JackpotCommission > 0)
                {
                    
                    SendToDestination(jackpotRelativePosition, 0.7f, potValue.Index, potValue.JackpotCommission);
                    yield return new WaitForSeconds(0.1f);
                }

                if (potValue.HouseCommission > 0)
                {
                    SendToDestination(girlRelativePosition, 0.5f, potValue.Index, potValue.HouseCommission);
                    yield return new WaitForSeconds(0.1f);
                }

            }

            this.SetValue(value, potValue.Index);
        }

        yield return null;

    }


    //ako je neko uradio Raise, i niko ga nije pratio, vrati mu tu sumu koju niko nije pratio, zato sto se od nje ne uzimo komisija
    //server je to vec lepo izracunao, samo napravi animaciju da se vidi
    private bool ReturnChipsToPlayers(List<PotValue> potValues)
    {

        //prvi scucaj kada su na stolu samo big blind i small blind, onda ignorisi, ima samo jedan pot
        if (potValues.Count == 1 && potValues[0].Value == (actionResult.SmallBlind + actionResult.BigBlind))
        {
       
            return false;
        }

        //fix max round bet amount
        decimal maxRoundBetAmount = 0;
        int count = 0;
        foreach (PlayerData playerData in playersData)
        {
         //   Debug.Log("Player round bet amount: " + playerData.RoundBetAmount);
            if (playerData.RoundBetAmount < maxRoundBetAmount)
                continue;
            else if (playerData.RoundBetAmount == maxRoundBetAmount)
            {
                count++;
            }
            else if (playerData.RoundBetAmount > maxRoundBetAmount)
            {
                maxRoundBetAmount = playerData.RoundBetAmount;
                count = 1;
            }
        }

        if (maxRoundBetAmount>0 && count==1)
        {
            //nadji drugu najvecu vrednost
            decimal secondNighestBetAmount = 0;
            foreach (PlayerData playerData in playersData)
            {
                if (playerData.RoundBetAmount < maxRoundBetAmount && playerData.RoundBetAmount > secondNighestBetAmount)
                    secondNighestBetAmount = playerData.RoundBetAmount;
            }


            decimal valueToReturn = maxRoundBetAmount - secondNighestBetAmount;
            //nadji taj cip i skini mu taj deo. Ako ostane 0 unisti cip
            foreach (TableSeat tableSeat in to.tableSeats)
            {
                List<GameObject> uncollectedChips = tc.FindChildGameObjectInWithTag(tableSeat.transform, "ChipGroup");

                foreach (GameObject chipGo in uncollectedChips)
                {
                    Chip chip = chipGo.GetComponent<Chip>();

                    if (chip.value == maxRoundBetAmount)
                    {
                      
                        RectTransform destination = tableSeat.transform.Find("ChipPoint1").gameObject.GetComponent<RectTransform>();
                      
                        if (maxRoundBetAmount == valueToReturn)
                        {
                   
                            chip.Move(destination, 0.3f, true, true, tc);
                        }

                        else if (maxRoundBetAmount > valueToReturn)
                        {
                      
                            //napravi novi cip i posalji deo igracu, a originalnom smanji vrdnost
                            GameObject potPartGo = Instantiate(to.chipPrefab, Vector3.zero, Quaternion.identity, chip.transform.parent);
                            Chip potPart = potPartGo.GetComponent<Chip>();
                            potPart.SetValue(valueToReturn);
                            potPart.SetPosition(chip.GetComponent<RectTransform>());

                            //posalji ga winnery
                            potPart.Move(destination, 0.3f, true, true, tc); ;

                            chip.SetValue(maxRoundBetAmount - valueToReturn);
                        }


                        //OVDE MU DODAJ BALANS!!!
                        //
                        //vrati mu pare u labelu
                        try
                        {
                            decimal currentPlayerAmount = decimal.Parse(tableSeat.textPlayerRemainingMoney.text);
                            decimal newValue = currentPlayerAmount + valueToReturn;
                            tableSeat.UpdatePlayerRemainingMoney(newValue);


                        }catch {
                            Debug.LogError("cannot set player amount after chips are returned to him");
                        }

                        return true;


                    }
               
                }

            }

        }

        return false;


    }

    public void SetZeroPotPosition(List<PotValue> potValues, bool animate)
    {
        if (potValues.Count>1)
        {

            Vector2 targetPosition = potPositionMultiple.anchoredPosition;
            if (potChips[0].GetComponent<RectTransform>().anchoredPosition != targetPosition && potChips[0].value>0)
            {
                if (animate)
                {
                    potChips[0].Move(potPositionMultiple, 0.3f, false, false, tc);
                }
                else
                {
                    potChips[0].GetComponent<RectTransform>().anchoredPosition = potPositionMultiple.anchoredPosition;
                }
            }
            else
            {
                potChips[0].GetComponent<RectTransform>().anchoredPosition = potPositionMultiple.anchoredPosition;
            }

        
        }
        else
        {
            potChips[0].GetComponent<RectTransform>().anchoredPosition = potPositionSingle.anchoredPosition;
        }
    }
   

    //na kraju igre saljemo pobeniku sve ili deo (all in?)
    public void SendAllToPlayer(TableSeat winnerGo, int potIndex)
    {

        RectTransform destination = winnerGo.transform.Find("ChipPoint1").gameObject.GetComponent<RectTransform>();

        //ako ima zaostalih cipova na stolu, posalji ih winneru
        foreach (TableSeat tableSeat in to.tableSeats)
        {

            List<GameObject> uncollectedChips = tc.FindChildGameObjectInWithTag(tableSeat.transform, "ChipGroup");

            foreach (GameObject chipGo in uncollectedChips)
            {
                Chip chip = chipGo.GetComponent<Chip>();
                chip.transform.parent = winnerGo.transform;

                chip.Move(destination, 0.3f, true, true, tc);
            }

        }

        //sakri pot a napravi novi i posalji ga
        Chip potChip = potChips[potIndex];

        if (potChip.value>0 || potChip.canvasGroup.alpha==1)

        {

            //napravi novi cip
            GameObject potPartGo = Instantiate(to.chipPrefab, Vector3.zero, Quaternion.identity, potParent.transform);
            Chip potPart = potPartGo.GetComponent<Chip>();
            potPart.SetValue(potChip.value);
            potPart.SetPosition(this.potChips[potIndex].GetComponent<RectTransform>() );

            //posalji ga winnery
            potPart.transform.parent = winnerGo.transform;

            potPart.Move(destination, 0.3f, true, true, tc);

            this.SetValue(0, potIndex);
        }
        
    }

    //za slanje devojci ili u jackpot
    public void SendToDestination(RectTransform destination, float time, int potIndex, decimal value)
    {


        GameObject potPartGo = Instantiate(to.chipPrefab, Vector3.zero, Quaternion.identity, potParent.transform);
        Chip potPart = potPartGo.GetComponent<Chip>();
        potPart.SetValue(value);
        potPart.SetPosition(this.potChips[potIndex].GetComponent<RectTransform>());

        potPart.Move(destination, time, true, true, tc); ;

    }

    public IEnumerator SendFromJackpotToPlayer( TableSeat jackPotWinnerSeat,  decimal value)
    {

        int nrChips = 5;
        int amountPart = (int)(value / nrChips);

        for (int i = 0; i < nrChips; i++)
        {

            GameObject potPartGo = Instantiate(to.chipPrefab, Vector3.zero, Quaternion.identity, potParent.transform);
            Chip potPart = potPartGo.GetComponent<Chip>();
            potPart.SetValue(amountPart);
            potPart.SetPosition(jackpotRelativePosition);

            RectTransform destination = jackPotWinnerSeat.transform.Find("ChipPoint1").gameObject.GetComponent<RectTransform>();

            potPart.transform.parent = jackPotWinnerSeat.transform;

            potPart.Move(destination, 0.7f, true, true, tc);
            yield return new WaitForSeconds(0.2f);
        }

    }

    public void SendToPlayer(TableSeat winnerGo, int potIndex, decimal value, decimal newPotValue)
    {

        RectTransform destination = winnerGo.transform.Find("ChipPoint1").gameObject.GetComponent<RectTransform>();
        //napravi novi cip
        GameObject potPartGo = Instantiate(to.chipPrefab, Vector3.zero, Quaternion.identity, potParent.transform);
        Chip potPart = potPartGo.GetComponent<Chip>();
        potPart.SetValue(value);
        potPart.SetPosition(this.potChips[potIndex].GetComponent<RectTransform>());

        //posalji ga winnery
        potPart.transform.parent = winnerGo.transform;

        potPart.Move(destination, 0.3f, true, true, tc); ;

        this.SetValue(newPotValue, potIndex);

    }

    public void Clear()
    {
        potChips[0].GetComponent<RectTransform>().anchoredPosition = potPositionSingle.anchoredPosition;
        for (int i=0; i<potChips.Count; i++)
        {
            this.SetValue(0, i);
        } 

    }

}
