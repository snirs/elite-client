using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class JackpotController : MonoBehaviour
{
    public GameObject machineGo;

    public GameObject parentGo;

    public JackpotDigit[] jackpotDigits;

    public AudioManagerTable audioManagerTable;

    public GameObject winnerMessageGo;

    public Text textWinnerMessage;

    public Text textWinnerAmount;

    public GameObject particlesGo;

    public decimal dValue = 0;

    public TableObjects to;

    public TableCommon tc;

    public Pot pot;

    private TableSeat winnerTableSeat;


    public void Start()
    {
     
    }

    //traje 5 sekundi
    IEnumerator AnimateWinner(TableSeat tableSeat, string winnerLogin)
    {

        winnerTableSeat = tableSeat;

       // Debug.Log("ANIMATING JACKPOT WINNER");

        //pusti zvuk
        audioManagerTable.Play(SoundClip.JACKPOT_WINNER);
        yield return new WaitForSeconds(0.4f);

        //kreni animaciju glow
        parentGo.GetComponent<Animator>().Play("JackPotAnimation");

 
        yield return new WaitForSeconds(1f);

        //prikazi poruku i osvetli pobednika
        textWinnerMessage.text = "JACKPOT " + tc.GetGreenText("WINNER") + " " + winnerLogin.ToUpper();

        textWinnerAmount.text = ((int)this.dValue).ToString();
        winnerMessageGo.SetActive(true);

        if (tableSeat!=null) tableSeat.imagePlayerGlowGo.SetActive(true);

        if (tableSeat != null) StartCoroutine( pot.SendFromJackpotToPlayer(tableSeat, dValue));

        yield return new WaitForSeconds(2f);

        if (tableSeat != null) tableSeat.winnerAnimationGo.SetActive(true);
    
        yield return new WaitForSeconds(0.2f);


        SetValueWithAnimation(0,  false);

        yield return new WaitForSeconds(1.4f);

        //pogasi sve!!!!

        Debug.Log("GASIM SVE");

        HideAllWinnerMEssages();
        

        yield return null;

    }

    public void HideAllWinnerMEssages()
    {
        if (winnerTableSeat!=null)  winnerTableSeat.winnerAnimationGo.SetActive(false);
        winnerMessageGo.SetActive(false);
        particlesGo.SetActive(false);
        if (winnerTableSeat != null) winnerTableSeat.imagePlayerGlowGo.SetActive(false);
    }

  
    public  void ShowWinner(TableSeat winnerTableSeat, string winnerNickname, decimal winAmmount)
    {

        SetValueNoAnimation(winAmmount);
        StartCoroutine(AnimateWinner(winnerTableSeat, winnerNickname));
    }

    public void IncrementValue(decimal dNewValue)
    {
        if (dValue == dNewValue) return;
        StopAndFinishAllAnimations();

        if (dNewValue > 100)
        {
            SetValueWithAnimation(dNewValue, true);
        }
        else

        {
            StartCoroutine(IncrementValueAnimated(dNewValue));
        }
    }    
    public void SetValueWithAnimation(decimal dNewValue,  bool stopCoroutines)
    {

  
        if (dValue == dNewValue) return;
        if (stopCoroutines) StopAndFinishAllAnimations();
        StartCoroutine(SetValueAnimated(dNewValue));

    }

    public void SetValueNoAnimation(decimal dNewValue)
    {

        this.dValue = dNewValue;
        StopAndFinishAllAnimations();
    }

    public void StopAndFinishAllAnimations()
    {

        audioManagerTable.StopLoop(SoundClip.JACKPOT_LOOP);
        StopAllCoroutines();
        HideAllWinnerMEssages();
        int iValue = (int)dValue;

        int[] digitsArray = GetDigitsArray(iValue);
        int digit0 = digitsArray.Length > 0 ? digitsArray[0] : 0;
        int digit1 = digitsArray.Length > 1 ? digitsArray[1] : 0;
        int digit2 = digitsArray.Length > 2 ? digitsArray[2] : 0;
        int digit3 = digitsArray.Length > 3 ? digitsArray[3] : 0;
        int digit4 = digitsArray.Length > 4 ? digitsArray[4] : 0;

        jackpotDigits[0].SetValueNoAnimation(digit0);
        jackpotDigits[1].SetValueNoAnimation(digit1);
        jackpotDigits[2].SetValueNoAnimation(digit2);
        jackpotDigits[3].SetValueNoAnimation(digit3);
        jackpotDigits[4].SetValueNoAnimation(digit4);

    }


    // https://stackoverflow.com/questions/4808612/how-to-split-a-number-into-individual-digits-in-c
    int[] GetDigitsArray(int num)
    {
        List<int> listOfInts = new List<int>();
        while (num > 0)
        {
            listOfInts.Add(num % 10);
            num = num / 10;
        }

        return listOfInts.ToArray();
    }

    IEnumerator SetValueAnimated(decimal dNewValue)
    {

        
        int iNewValue = (int)dNewValue;

        int iPrevValue = (int)dValue;
        this.dValue = iNewValue;
        int[] digitsArray = GetDigitsArray((int)dValue);

        yield return new WaitForSeconds(0.1f);
        audioManagerTable.Play(SoundClip.JACKPOT_LOOP);

        int digit0 = digitsArray.Length > 0 ? digitsArray[0] : 0;
        int digit1 = digitsArray.Length > 1 ? digitsArray[1] : 0;
        int digit2 = digitsArray.Length > 2 ? digitsArray[2] : 0;
        int digit3 = digitsArray.Length > 3 ? digitsArray[3] : 0;
        int digit4 = digitsArray.Length > 4 ? digitsArray[4] : 0;


        bool finished = false;

        jackpotDigits[0].SetValueAnimated(digit0, iPrevValue,  iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START,1);
        jackpotDigits[1].SetValueAnimated(99999, iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);
        jackpotDigits[2].SetValueAnimated(99999, iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);
        jackpotDigits[3].SetValueAnimated(99999, iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);
        jackpotDigits[4].SetValueAnimated(99999,iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);

        while (!finished)
        {
            if (jackpotDigits[0].isDone()) jackpotDigits[1].SetValueAnimated(digit1,iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);
            if (jackpotDigits[1].isDone()) jackpotDigits[2].SetValueAnimated(digit2,iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);
            if (jackpotDigits[2].isDone()) jackpotDigits[3].SetValueAnimated(digit3, iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);
            if (jackpotDigits[3].isDone()) jackpotDigits[4].SetValueAnimated(digit4, iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.FIXED_FOR_START, 1);
            if (jackpotDigits[4].isDone()) finished = true;

            yield return new WaitForSeconds(0.1f);
        }

        audioManagerTable.StopLoop(SoundClip.JACKPOT_LOOP);
        audioManagerTable.Play(SoundClip.JACKPOT_LOOP_FINISH);
        
      
        yield return null;
    }


    IEnumerator IncrementValueAnimated(decimal dNewValue)
    {
        audioManagerTable.Play(SoundClip.JACKPOT_LOOP);
        int iPrevValue = (int)dValue;
        int iNewValue = (int)dNewValue;
       
        int iCurrentRunnerValue = iPrevValue;

        dValue = dNewValue;

        float speedMultiplied = Mathf.Max(1f, (iNewValue - iPrevValue) * 0.04f);
        speedMultiplied = Mathf.Min(5, speedMultiplied);


        jackpotDigits[0].SetValueAnimated(0, iPrevValue, iNewValue, JackpotDigit.DigitAnimationMode.INCREMENT_RUNNER, speedMultiplied);

        while (iCurrentRunnerValue < iNewValue)
        {
           // Debug.Log("curr value: " + iCurrentRunnerValue);
            yield return new WaitForSeconds(0.1f);


            if (jackpotDigits[0].currentFullValue != iCurrentRunnerValue)
            {
                iCurrentRunnerValue = jackpotDigits[0].currentFullValue;

                int[] digitsArray = GetDigitsArray(jackpotDigits[0].currentFullValue);

                int digit1 = digitsArray.Length > 1 ? digitsArray[1] : 0;
                int digit2 = digitsArray.Length > 2 ? digitsArray[2] : 0;
                int digit3 = digitsArray.Length > 3 ? digitsArray[3] : 0;
                int digit4 = digitsArray.Length > 4 ? digitsArray[4] : 0;


                if (jackpotDigits[1].desiredDigitValue != digit1) jackpotDigits[1].SetValueAnimated(digit1, 0, 0, JackpotDigit.DigitAnimationMode.INCREMENT_FOLLOWER,1);
                if (jackpotDigits[2].desiredDigitValue != digit2) jackpotDigits[2].SetValueAnimated(digit2, 0, 0, JackpotDigit.DigitAnimationMode.INCREMENT_FOLLOWER,1);
                if (jackpotDigits[3].desiredDigitValue != digit3) jackpotDigits[3].SetValueAnimated(digit3, 0, 0, JackpotDigit.DigitAnimationMode.INCREMENT_FOLLOWER,1);
                if (jackpotDigits[4].desiredDigitValue != digit4) jackpotDigits[4].SetValueAnimated(digit4, 0, 0, JackpotDigit.DigitAnimationMode.INCREMENT_FOLLOWER,1);

            }

        }

        //zakucaj vrednost na kraju za svaki slucaj
        int[] ENDdigitsArray = GetDigitsArray(iNewValue);
        int ENDdigit0 = ENDdigitsArray.Length > 0 ? ENDdigitsArray[0] : 0;
        int ENDdigit1 = ENDdigitsArray.Length > 1 ? ENDdigitsArray[1] : 0;
        int ENDdigit2 = ENDdigitsArray.Length > 2 ? ENDdigitsArray[2] : 0;
        int ENDdigit3 = ENDdigitsArray.Length > 3 ? ENDdigitsArray[3] : 0;
        int ENDdigit4 = ENDdigitsArray.Length > 4 ? ENDdigitsArray[4] : 0;

        jackpotDigits[0].SetValueNoAnimation(ENDdigit0);
        jackpotDigits[1].SetValueNoAnimation(ENDdigit1);
        jackpotDigits[2].SetValueNoAnimation(ENDdigit2);
        jackpotDigits[3].SetValueNoAnimation(ENDdigit3);
        jackpotDigits[4].SetValueNoAnimation(ENDdigit4);

        audioManagerTable.StopLoop(SoundClip.JACKPOT_LOOP);
        yield return null;

    }


}
