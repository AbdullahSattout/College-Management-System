using System.Text.RegularExpressions;

namespace CMS.StaticClasses
{
    /// <summary>
    /// ﬂ·«” ”«ﬂ‰ ·· √ﬂœ „‰ «·»Ì«‰« 
    /// </summary>
    public static class Validator
    {
        // Õﬁ· ”«ﬂ‰ ·· Õﬁﬁ „‰ ’Õ… «·»—Ìœ «·«·ﬂ —Ê‰Ì
        private static readonly Regex EmailRegex = new Regex(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled);

        // Õﬁ· ”«ﬂ‰ ·· Õﬁﬁ „‰ ’Õ… —ﬁ„ «·Â« ›
        private static readonly Regex PhoneRegex = new Regex(
            @"^\+?[\d\s\-\(\)]{10,}$",
            RegexOptions.Compiled);

        // Œ«’Ì… ”«ﬂ‰… ·Õ”«» ⁄œœ ⁄„·Ì«  «· Õﬁﬁ «· Ì  „  ‰›Ì–Â«
        public static int TotalValidations { get; private set; }

        // ÿ—ﬁ ”«ﬂ‰… ·· Õﬁﬁ «·»Ì«‰« 
        public static bool IsValidEmail(string email)
        {
            TotalValidations++;
            return !string.IsNullOrEmpty(email) && EmailRegex.IsMatch(email);
        }

        public static bool IsValidPhone(string phone)
        {
            TotalValidations++;
            return !string.IsNullOrEmpty(phone) && PhoneRegex.IsMatch(phone);
        }

    public static bool IsValidGPA(double gpa)
    {
        TotalValidations++;
        return gpa >= 0.0 && gpa <= 4.0;
    }


        public static string GetValidationStatistics()
        {
            return $"Total Validations Performed: {TotalValidations}";
        }
    }
}
