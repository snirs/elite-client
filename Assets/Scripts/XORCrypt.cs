using System.Collections;
using System.Collections.Generic;
using System;

public class XORCrypt 
{
    public static String encrypt(String str, String key)
    {

        char[] output = new char[str.Length];
        for (int i = 0; i < str.Length; i++)
        {

            int o = (((int)(str[i])) ^ ((int)(key[i % (key.Length - 1)]))) + '0';  //'0' is 48 in integer value
            output[i] = (char)o;
        }
        return new String(output);
    }

    public static String decrypt(String input, String key)
    {

        String output = "";
        for (int i = 0; i < input.Length; i++)
        {
            int temp = (int)(input[i]);

            int resultInt = (temp - 48) ^ (int)key[i % (key.Length - 1)];
            char resultChar = (char)resultInt;
            output += (char)((temp - 48) ^ (int)key[i % (key.Length - 1)]);

        }
        return output;
    }
}


