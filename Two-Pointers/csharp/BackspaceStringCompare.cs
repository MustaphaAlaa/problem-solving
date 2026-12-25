// Leetcode 844 Backspace String Compare

using System.Net.Http.Headers;

namespace csharp;

public class BackspaceStringCompare
{
    public bool BackspaceCompare(string s, string t)
    {
        var sPos = s.Length - 1;
        var tPos = t.Length - 1;

        while (sPos >= 0 || tPos >= 0)
        {
            PassBackspace(s, ref sPos);
            PassBackspace(t, ref tPos);

            if (sPos < 0 || tPos < 0)
                return sPos < 0 && tPos < 0;

            if (s[sPos] != t[tPos])
                return false;

            sPos--;
            tPos--;
        }

        return true;
    }

    private void PassBackspace(string str, ref int pos)
    {
        var hash = 0;

        while (pos >= 0)
        {
            if (str[pos] == '#')
                hash++;
            else if (hash > 0)
                hash--;
            else
                break;
            pos--;
        }
    }
}