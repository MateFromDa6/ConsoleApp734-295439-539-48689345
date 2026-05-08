using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp734ö295439ö539ö4868934539459ö3845ö
{
    public class FileManager
    {
        public static List<C_> readFile(string FileName)
        {
            List<C_> tags = new();

            try
            {
                foreach (var line in File.ReadAllLines(FileName, Encoding.UTF8))
                {

                    string[] parts = line.Split('<', '>');

                    var tag = "";
                    var extra = "";
                    string[] tagss = parts[1].Split(' ');
                    for (int i = 0; i < tagss.Length; i++)
                    {
                        if (i == 0)
                        {
                            tag = tagss[i];
                        }
                        else
                        {
                            extra += tagss[i] + " ";
                        }
                    }
                    tags.Add(new C_(tag, extra));

                }
            
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return tags;
        }
    }
}
