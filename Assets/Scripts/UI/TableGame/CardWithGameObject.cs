using UnityEngine;

public class CardWithGameObject 
{
    public Card card;
    public GameObject gameObject;
    public GameObject gameObjectGlow;
    public bool showGlow;
    public bool showWhite;
    public bool showGrey;
    public bool selected = false;
    public bool isImportant = false; //ako je triling smao su 3 karte vazne, ostale su dodatak do 5 karata
    public bool isUserCard = false;
}

