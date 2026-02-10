using System;
using System.IO;

namespace EshkaBooster
{
    public class Logger
    {
        public Logger()
        {
        }

        public static void Output(string text, string tag = "~")
        {
            File.AppendAllText("eshka.log", String.Concat(new String[] { "[", tag, "] ", text, "\r\n" }));
        }
    }
}