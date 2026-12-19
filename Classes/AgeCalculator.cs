using System;
using System.Globalization;

namespace FDPSS06
{
    internal static class AgeCalculator
    {
        internal static int Calculate(string birthDate, DateTime today)
        {
            DateTime parsedDate;
            if (!DateTime.TryParseExact(birthDate, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                throw new FormatException("Enter a valid birth date as ddMMyyyy.");
            }

            if (parsedDate.Date > today.Date)
            {
                throw new ArgumentOutOfRangeException("birthDate", "Birth date cannot be in the future.");
            }

            int age = today.Year - parsedDate.Year;
            if (parsedDate.Date > today.Date.AddYears(-age)) age--;
            return age;
        }
    }
}
