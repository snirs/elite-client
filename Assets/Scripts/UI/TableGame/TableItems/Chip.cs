using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Chip : MovableTableItem
{
    public Sprite sprite1;
    public Sprite sprite5;
    public Sprite sprite10;
    public Sprite sprite20;
    public Sprite sprite25;
    public Sprite sprite50;
    public Sprite sprite100;

    public Text text;

    public Image[] images; //8 kom

    public decimal value = 0;

    public int chipCount = 0;

    public RectTransform testPoint;

    public float moveTime = 30;

    private List<Sprite> spriteList = new List<Sprite>(); // Reusable list to prevent memory allocation

    //public void MoveTest()
    //{
    //    Move(testPoint, moveTime, true);
    //}

    public void SetValueAfterTime(decimal value, float time)
    {
        StartCoroutine(SetValueWithDelay(value, time));
    }

    public new void Move(RectTransform endPosition, float seconds, bool fade, bool destroy, TableCommon tc)
    {
        if (tc != null)
        {
            tc.PlayRandomChipSound();
        }
        base.Move(endPosition, seconds, fade, destroy, tc);
    }
    IEnumerator SetValueWithDelay(decimal value, float time)
    {
        yield return new WaitForSeconds(time);
        SetValue(value);
    }

    public void SetValue(decimal value)
    {
        spriteList.Clear(); // Clear and reuse the existing list
        this.chipCount = 0;
        this.value = value;

        int hundreds = ((int)value) / 100;
        int modulo = ((int)value) % 100;
        this.chipCount += hundreds;
        AddToList(sprite100, hundreds, spriteList);

        int fifties = modulo / 50;
        modulo = modulo % 50;
        this.chipCount += fifties;
        AddToList(sprite50, fifties, spriteList);

        int twentyfifths = modulo / 25;
        modulo = modulo % 25;
        this.chipCount += twentyfifths;
        AddToList(sprite25, twentyfifths, spriteList);

        int twenties = modulo / 20;
        modulo = modulo % 20;
        this.chipCount += twenties;
        AddToList(sprite20, twenties, spriteList);

        int tens = modulo / 10;
        modulo = modulo % 10;
        this.chipCount += tens;
        AddToList(sprite10, tens, spriteList);

        int fives = modulo / 5;
        modulo = modulo % 5;
        this.chipCount += fives;
        AddToList(sprite5, fives, spriteList);

        int singles = modulo;
        this.chipCount += singles;
        AddToList(sprite1, singles, spriteList);

        this.text.text = value.ToString("0.######");
        if (value<1 && spriteList.Count == 0)
        {
            AddToList(sprite1, 1, spriteList);
        }

        DrawSprites(spriteList);
    }

    private void DrawSprites(List<Sprite> list)
    {
        int min = Math.Min(images.Length, list.Count);
        int j = 0;

        foreach(Image image in images)
        {
            image.gameObject.SetActive(false);
        }

        for (int i = min-1; i>=0; i--)
        {
            images[i].sprite = list[j++];
            images[i].gameObject.SetActive(true);
        }
    }


    public void MoveFadeAndDestroySelf(RectTransform endPosition, float seconds)
    {

    }

    public void Reset()
    {
        foreach (Image image in images)
        {
            image.gameObject.SetActive(false);
        }

    }

    public void AddToList(Sprite sprite, int count, List<Sprite> list)
    {
        for (int i=0; i < count; i++)
        {
            list.Add(sprite);
        }
    }


}
