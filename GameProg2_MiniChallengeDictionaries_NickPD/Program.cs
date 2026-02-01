using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_MiniChallengeDictionaries_NickPD
{
    internal class Program
    {
        static Dictionary<string, int> monsterHealths = new Dictionary<string, int>()
        {
            {"zombie", 3 },
            {"skeleton", 6 },
            {"fish", 1 },
            {"ender dragon", 200 },
            {"enderman", 10 }
        };
        static void Main(string[] args)
        {
            if(monsterHealths.ContainsKey("warden"))
            {
                Console.WriteLine("Tried to add a monster that already exists!");
            }
            else
            {
                monsterHealths.Add("warden", 1000);
            }
            // this checks if monsterHealths, our Dictionary,
            // has the "key", (the first half of the dictionary), "zombie"

            if (monsterHealths.ContainsKey("zombie"))
            {
                // this checks monsterHealths "zombie" and gives us the definition of a zombie
                // or the value, the value here is "3", int zombieHp = 3

                int zombieHp = monsterHealths["zombie"];
                Console.WriteLine(zombieHp);
            }

            var keys = new List<string>(monsterHealths.Keys);
            var values = new List<int>(monsterHealths.Values);

            foreach (var key in monsterHealths.Keys.ToList())
            {
                // I thought you would have to do this to the values by
                // writing [value] or [values]. But key does exactly that.
                // I need to remember that changes to keys affect the values too.

                monsterHealths[key] += 10 ;
            }

            // .Keys gives you the strings part. var key will also be strings
            foreach (var key in monsterHealths.Keys)
            {
                // 
                Console.WriteLine($"{key}: {monsterHealths[key]}");
            }
        }
    }
}

//foreach (var kvp in basketballPlayers.Keys.ToList())
//{
//    basketballPlayers[kvp] += "s";
//}



//We can use other types for the key and value:

//Dictionary<string, bool> stringsAndBools = new Dictionary<string, bool>();
//Dictionary<int, float> intsAndFloats = new Dictionary<int, float>();

//Dictionaries are good if you need to look things up quickly (it is very efficient to look up values in a dictionary). They are good for keeping counts of things! 

//The most common methods you will use with dictionaries (HINT, HINT!!!!!!) are: 
//myDictionary.Add(key, value)
//myDictionary.Remove(key)
//myDictionary.Clear()
//myDictionary.ContainsKey(key)
//myDictionary.ContainsValue(value)