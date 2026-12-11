using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_BuisnessLayer
{
    public class clsGlobal
    {
       public static clsUsers CurrentUser;

        public static bool SaveCredentialInTxtfile(string UserName, string Password)
        {
            string path = @"C:\Users\ASUS\Desktop\DVLD_Project\LoginInfo.txt";

            try
            {
                File.WriteAllText(path, UserName + "#//#" + Password);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static bool GetStoredCredential(ref string UserName, ref string Password)
        {
            string path = @"C:\Users\ASUS\Desktop\DVLD_Project\LoginInfo.txt";

            if (!File.Exists(path))
                return false;

            try
            {
                string[] parts = File.ReadAllText(path).Split(new[] { "#//#" }, StringSplitOptions.None);

                if (parts.Length != 2)
                    return false;

                UserName = parts[0];
                Password = parts[1];
                return true;
            }
            catch
            {
                return false;
            }
        }





    }
}
