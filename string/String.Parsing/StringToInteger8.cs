using System.Globalization;
using System.Net.Http.Headers;
using System.Reflection.PortableExecutable;
using System.Text;

// String to Integer (atoi) # 8 LeetCode
public class StringToInteger8
{
    public int MyAtoi(string s)
    {
        var str = GetTheStringNumber(s);
        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        System.Console.WriteLine(str);
        bool negtive = false;
        if (str.Length > 0)
        {
            if (str[0] == '-')
                negtive = true;
        }
        int result = 0;

        try
        {
            var strLength = str.Length;
            var startIdx = negtive ? 1 : 0;
            for (; startIdx < strLength; startIdx++)
            {
                int digit = GetDigit(str[startIdx]);

                if (digit != -1)
                {
                    if (str[startIdx] == '0' && result == 0)
                    {
                        continue;
                    }
                    int position = (int)Math.Pow(10, str.Length - startIdx - 1);

                    int value = checked(digit * position);

                    result = checked(result + value);
                }
                else
                {
                    return 0;
                }
            }

            result = checked(negtive ? result * -1 : result);
            int x = 2;
            return result;
        }
        catch (OverflowException ex)
        {
            
            if (negtive)
                return int.MinValue;
            else
                return int.MaxValue;
        }
    }

    public string GetTheStringNumber(string str)
    {
        string numberString = "";
        bool signEncountered = false;

        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] == '+' || str[i] == '-')
            {
                if (signEncountered || !string.IsNullOrEmpty(numberString))
                    break;

                signEncountered = true;

                if (str[i] == '-')
                    numberString += '-';

                continue;
            }
            else if (str[i] == ' ' && string.IsNullOrEmpty(numberString) && !signEncountered)
                continue;
            else if (str[i] == ' ')
                break;
             

            int digit = GetDigit(str[i]);
            if (digit != -1)
            {
                numberString += str[i];
            }
            else
            {
                return numberString;
            }
        }
        return numberString;
    }

    private int GetDigit(char i)
    {
        switch (i)
        {
            case '0':
                return 0;
            case '1':
                return 1;
            case '2':
                return 2;
            case '3':
                return 3;
            case '4':
                return 4;
            case '5':
                return 5;
            case '6':
                return 6;
            case '7':
                return 7;
            case '8':
                return 8;
            case '9':
                return 9;
            default:
                return -1;
        }
    }
}
