using System;
using System.Collections.Generic;
using System.Text;
using System.IO;


namespace RWeb6.BO.LogData.LAS
{
    public class TokenReader
    {
        private StreamReader reader;
        public TokenReader(StreamReader reader)
        {
            this.reader = reader;
        }

        public TokenReader(string lasFilePath) : this(new StreamReader(lasFilePath)) { }


        private string getNextLine()
        {
            string str;
            do
            {
                if (reader.EndOfStream)
                    return null;

                str = reader.ReadLine();
            }
            while (String.IsNullOrEmpty(str.Trim()) || str[0] == '#');  //ignore blank line and comment

            return str;
        }

        private char peekNextLineFirstChar()
        {
            char c =(char) reader.Peek();
            while (c == '#')
            {
                reader.ReadLine();
                c = (char)reader.Peek();
            }

            return c;
        }

        public string[] GetSection()
        {
            if (reader.EndOfStream)
                return null;

            // go to the start of the section
            while (reader.Peek() != LasSection.SECTION_TITLE_INDICATOR)
                reader.ReadLine();

            List<string> data = new List<string>();

            bool firstLine = true;
            //TODO: efficiency?
            while (!reader.EndOfStream )
            {
                if (!firstLine && peekNextLineFirstChar() == LasSection.SECTION_TITLE_INDICATOR)
                    break;
                  
                data.Add(getNextLine());
                firstLine = false;
            }

            if (data.Count > 0)
                return data.ToArray();
            else
                return null;
        }

        public void Close()
        {
            reader.Close();
        }

    }
}
