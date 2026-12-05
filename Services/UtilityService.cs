using System.ComponentModel.DataAnnotations;

public static class UtilityService
{
    public static bool IsValidInput(string input, string allowedcharacters)
    {
        if(string.IsNullOrWhiteSpace(input))
        return false;

        return input.All(c=>char.IsLetterOrDigit(c) || allowedcharacters.Contains(c));
    }

      public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return new EmailAddressAttribute().IsValid(email);
    }
}