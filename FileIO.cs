using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeNumbers
{
    internal class FileIO
    {
        public static bool WriteToFile(string filename, string text, bool append = true)
        {
            bool result = false;
            try
            {
                using (StreamWriter sw = new StreamWriter(filename, append))
                {
                    sw.WriteLine(text);
                }
                result = true;
            }
            catch
            {

            }
            return result;
        }

        public static bool OverwriteFile(string filename, string text)
        {
            return WriteToFile(filename, text, false);
        }

        public static string ReadFromFile(string filename)
        {
            try
            {
                if (File.Exists(filename))
                    return File.ReadAllText(filename);
                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}