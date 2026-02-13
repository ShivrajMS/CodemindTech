using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class HashTableAsg2
    {

        static void Main()
        {
            Hashtable ht=new Hashtable();

            ht.Add(1, "java");
            ht.Add(2, "cpp");
            ht.Add(3, "DotNet");
            ht.Add(4, "SalesForce");
            ht.Add(5, "Devops");
            ht.Add(6, "RHCSA");

            Console.WriteLine("HASHTABLE Elements");

            foreach(DictionaryEntry entry in ht)
            {
                Console.WriteLine(entry.Key + " : " +entry.Value);
            }

            ht[2] = "dotnet";

            ht.Remove(4);

            Console.WriteLine("Hashtable after modification ");

            foreach (DictionaryEntry entry in ht)
            {
                Console.WriteLine(entry.Key + " : " + entry.Value);
            }

        }
    }
}
