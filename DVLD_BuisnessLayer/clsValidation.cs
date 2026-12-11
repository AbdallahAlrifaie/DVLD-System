using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsValidation
    {

        

       public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email.Trim(), pattern, RegexOptions.IgnoreCase);
        }



        public static bool IsValidPhone(string phone)
            {
                 if (string.IsNullOrWhiteSpace(phone))
                    return false;

                    // يسمح بـ + في البداية (اختياريًا) ثم أرقام فقط، من 7 إلى 15 رقمًا
                    string pattern = @"^\+?\d{7,15}$";

                    return Regex.IsMatch(phone.Trim(), pattern);
            }


        public static bool IsValidInteger(string input)
        {
            return int.TryParse(input, out _);
        }





    }
}
