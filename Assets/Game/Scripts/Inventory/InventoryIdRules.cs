using System;

public static class InventoryIdRules
{
    public static bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 96)
            return false;

        bool hasSeparator = false;
        bool previousWasSeparator = true;

        for (int i = 0; i < value.Length; i++)
        {
            char character = value[i];
            bool isLetter = character >= 'a' && character <= 'z';
            bool isDigit = character >= '0' && character <= '9';
            bool isSeparator = character == '.' || character == '_';

            if (!isLetter && !isDigit && !isSeparator)
                return false;

            if (isSeparator)
            {
                if (previousWasSeparator)
                    return false;

                hasSeparator = true;
            }

            previousWasSeparator = isSeparator;
        }

        return hasSeparator && !previousWasSeparator;
    }
}
