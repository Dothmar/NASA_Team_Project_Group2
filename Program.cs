using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

internal class Program
{
    public static void Main()
    {
        Dictionary<string, int> nasaRanking = new Dictionary<string, int>()
{
    { "Box of matches", 15 },
    { "Food concentrate", 4 },
    { "50 feet of nylon rope", 6 },
    { "Parachute silk", 8 },
    { "Portable heating unit", 13 },
    { "Two .45 caliber pistols", 11 },
    { "One case of dehydrated milk", 12 },
    { "Two 100 lb. tanks of oxygen", 1 },
    { "Stellar map", 3 },
    { "Self-inflating life raft", 9 },
    { "Magnetic compass", 14 },
    { "20 liters of water", 2 },
    { "Signal flares", 10 },
    { "First aid kit, including injection needle", 7 },
    { "Solar-powered FM receiver-transmitter", 5 }
        };

        {

            string filePath = @"C:\Users\Ben\Desktop\CCC\C#\NASA Project\NASA story and items.txt";
            string content = File.ReadAllText(filePath);
            Console.WriteLine(content);

            List<string> items = new List<string>()
            {

            "Box of matches",
            "Food concentrate",
            "50 feet of nylon rope",
            "Parachute silk",
            "Portable heating unit",
            "Two .45 caliber pistols",
            "One case of dehydrated milk",
            "Two 100 lb. tanks of oxygen",
            "Stellar map",
            "Self-inflating life raft",
            "Magnetic compass",
            "20 liters of water",
            "Signal flares",
            "First aid kit, including injection needle",
            "Solar-powered FM receiver-transmitter"
        };

            int itemCount = items.Count;
            Dictionary<string, int> userRanking = new Dictionary<string, int>();
            HashSet<int> usedNumbers = new HashSet<int>();

            Console.WriteLine("\nRank the following items from 1 (most important) to 15 (least important):\n");

            foreach (string item in items)
            {
                int rank;
                while (true)
                {
                    Console.Write($"{item}: ");
                    string input = Console.ReadLine();

                    // checking if input is valid number
                    if (!int.TryParse(input, out rank) || rank < 1 || rank > itemCount)
                    {
                        Console.WriteLine($"Invalid input. Enter a number between 1 and {itemCount}.");
                        continue;
                    }

                    // check if value is already used
                    if (usedNumbers.Contains(rank))
                    {
                        Console.WriteLine("You already used that number. Pick a different one.");
                        continue;
                    }

                    // storing input ranking
                    usedNumbers.Add(rank);
                    userRanking[item] = rank;
                    break; // move to next item
                }
            }

            Console.WriteLine("\nYour ranking VS NASA Rank");
            int totalDifference = 0;
            foreach (string item in items)
            {
                int userRank = userRanking[item];
                int nasaRank = nasaRanking[item];
                int difference = Math.Abs(userRank - nasaRank);
                totalDifference += difference;
            }
            Console.WriteLine($"\nYour final score is " + totalDifference);
            Console.WriteLine("The lower the total, the better your score.");
            Console.WriteLine("\nNASA Ranking Chart\r\n0 - 25 excellent\r\n26 - 32 good\r\n33 - 45 average\r\n46 - 55 fair\r\n56 - 70 poor-- suggests use of Earth-bound logic\r\n71 - 112 very poor – you’re one of the casualties of the space program!\r\n");
        }
    }
}