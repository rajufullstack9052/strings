using System;
class StringsDemo
{
    static void Main()
    {
        // Base string word for all examples
        string name = "Digital Marketing";
        Console.WriteLine("Original: [" + name + "]");
        Console.WriteLine("-----------------------------------");

        // Length
        int uName1 = name.Length;
        Console.WriteLine(uName1);
        Console.WriteLine("-----------------------------------");

        // ToUpper / ToLower
        string uname2 = name.ToUpper();
        Console.WriteLine(uname2);

        string uname3 = name.ToLower();
        Console.WriteLine(uname3);
        Console.WriteLine("-----------------------------------");

        string name1 = "     Digital Marketing     ";

        // Trim(), TrimStart(), TrimEnd()
        string uname4 = name1.Trim();
        Console.WriteLine("Original Trim: [" + uname4 + "]");

        string uname5 = name1.TrimStart();
        Console.WriteLine("After TrimStart: [" + uname5 + "]");

        string uname6 = name1.TrimEnd();
        Console.WriteLine("After TrimEnd(): [" + uname6 + "]");
        Console.WriteLine("-----------------------------------");

        // Substring
        string uname7 = name.Substring(7);
        Console.WriteLine(uname7);

        string uname8 = name.Substring(0, 8);
        Console.WriteLine(uname8);

        string uname9 = name.Substring(6, 8);
        Console.WriteLine(uname9);

        string uname10 = name.Substring(name.Length - 6);
        Console.WriteLine(uname10);

        string uname11 = name.Substring(0, 7).ToUpper();
        Console.WriteLine(uname11);

        string uname12 = name.Substring(0, 7).Replace("Digital", "Online") + name.Substring(7);
        Console.WriteLine(uname12);
        Console.WriteLine("-----------------------------------");

        // Contains
        Console.WriteLine(name.Contains("Digital"));
        Console.WriteLine(name.Contains("online"));
        Console.WriteLine(name.Contains("Marketing"));
        Console.WriteLine(name.Contains("marketing"));
        Console.WriteLine("-----------------------------------");

        // StartsWith() & EndsWith()
        Console.WriteLine(name.StartsWith("Digital"));
        Console.WriteLine(name.EndsWith("Marketing"));
        Console.WriteLine("-----------------------------------");

        // Replace()
        string uname19 = name.Replace("Marketing", "Development");
        Console.WriteLine(uname19);
        Console.WriteLine("-----------------------------------");

        // Split()
        string sentence = "Digital Marketing Is Powerful";
        string[] words = sentence.Split(' ');

        Console.WriteLine("Split by space:");
        foreach (string w in words)
        Console.WriteLine(w);

        string data = "C#,Java,Python,HTML";
        string[] langs = data.Split(',');
        Console.WriteLine("\n Split by comma:");
        foreach (string lang in langs)
        Console.WriteLine(lang);

        string mixed = "C#|Java;Python,HTML";
        char[] separators = { '|', ';', ',' };
        string[] techs = mixed.Split(separators);
        Console.WriteLine("\n Split by multiple separators:");
        foreach (string t in techs)
        Console.WriteLine(t);

        string text = "Digital,,Marketing,,SEO";
        string[] parts = text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine("\n Split and remove empty entries:");
        foreach (string p in parts)
        Console.WriteLine(p);
        Console.WriteLine("-----------------------------------");

        // Join()
        string[] fruits = { "Apple", "Banana", "Cherry" };
        Console.WriteLine(string.Join(" - ", fruits));

        string[] fruits1 = { "HP", "Lenovo", "Dell" };
        Console.WriteLine(string.Join(" , ", fruits1));
        Console.WriteLine("-----------------------------------");

        // IndexOf() / LastIndexOf()
        Console.WriteLine(name.IndexOf("a"));
        Console.WriteLine(name.LastIndexOf("M"));
        Console.WriteLine("-----------------------------------");

        // Equals()
        string customname = "Email Newsletters";
        string name2 = "email newletters";
        string name3 = "Email Newsletters";
        Console.WriteLine(customname.Equals(name2));
        Console.WriteLine(customname.Equals(name3));
        Console.WriteLine("-----------------------------------");

        // Concat()
        string first = "User Interface";
        string second = "Development(UI)";
        Console.WriteLine(string.Concat(first, " ", second));
        Console.WriteLine("-----------------------------------");

        // String Interpolation
        string sentance = "Nagaraju";
        int age = 25;
        Console.WriteLine($"My name is {sentance} and I am {age} years old.");
        Console.WriteLine("-----------------------------------");

        // Format()
        string msg = string.Format("Hello {0}, welcome to {1}", "Raju", "C#");
        Console.WriteLine(msg);
        Console.WriteLine("-----------------------------------");

        // Compare()
        Console.WriteLine(string.Compare("Naga", "Raju"));
        Console.WriteLine(string.Compare("Developer", "Developer"));
        Console.WriteLine("-----------------------------------");
    }
}