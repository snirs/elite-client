using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Util : MonoBehaviour
{
    //https://answers.unity.com/questions/1224315/is-it-possible-to-perform-a-true-null-check.html
    //Uniti overrajduje == operator za null, mora ovako da se proveri da li je skript inicijalozovan

    public static bool IsNullNull(MonoBehaviour obj)
    {
        if (Object.ReferenceEquals(obj, null))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
