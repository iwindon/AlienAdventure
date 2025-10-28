// Alien Adventure Game
// Written by Ivan Windon
// October 28, 2025

using System;
using System.Text;
using System.Collections.Generic;

class Program
{
    record Choice(string Key, string Description, string NextSceneId);
    record Scene(string Id, string Text, List<Choice> Choices, bool IsEnding = false);

    static void Main()
    {
        // Ensure Console uses UTF-8 so emoji characters can be written
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var story = BuildStory();

        string current = "start";
        while (true)
        {
            Console.Clear();
            var scene = story[current];
            Console.WriteLine(scene.Text);
            Console.WriteLine();

            if (scene.IsEnding || scene.Choices == null || scene.Choices.Count == 0)
            {
                // ending scene
                Console.WriteLine("\nPress Enter to exit...");
                Console.ReadLine();
                return;
            }

            // show choices
            for (int i = 0; i < scene.Choices.Count; i++)
            {
                var c = scene.Choices[i];
                Console.WriteLine($"{c.Key}) {c.Description}");
            }

            Console.Write("\n> ");
            var input = (Console.ReadLine() ?? "").Trim().ToLower();

            // find matching choice by key (or by index number)
            Choice? selected = scene.Choices.Find(c => c.Key.ToLower() == input);
            if (selected == null)
            {
                // allow numeric selection by index (1..n)
                if (int.TryParse(input, out int idx) && idx >= 1 && idx <= scene.Choices.Count)
                    selected = scene.Choices[idx - 1];
            }

            if (selected == null)
            {
                Console.WriteLine("I didn't understand that. Press Enter to try again...");
                Console.ReadLine();
                continue;
            }

            current = selected.NextSceneId;
        }
    }

    static Dictionary<string, Scene> BuildStory()
    {
        string ascii = @"

                           \.   \.      __,-""-.__      ./   ./
                       \.   \`.  \`.-'"""" _,=""=._ """"`-.'/  .'/   ./
                        \`.  \_`-''      _,=""=._      ``-'_/  .'/
                         \ `-',-._   _.  _,=""=._  ,_   _.-,`-' /
                      \. /`,-',-._""""""  \ _,=""=._ /  """"""_.-,`-,'\ ./
                       \`-'  /    `-._  ""       ""  _.-'    \  `-'/
                       /)   (         \    ,-.    /         )   (
                    ,-'""     `-.       \  /   \  /       .-'     ""`-,
                  ,'_._         `-.____/ /  _  \ \____.-'         _._`,
                 /,'   `.                \_/ \_/                .'   `,\\
                /'       )                  _            Krogg (       `\\
                        /   _,-'""`-.  ,++|T|||T|++.  .-'""`-,_   \\
                       / ,-'        \/|`|`|`|'|'|'|\/        `-, \\
                      /,'             | | | | | | |             `,\\
                     /'               ` | | | | | '               `\\
                                        ` | | | '
                                          ` | '

         ";

        var dict = new Dictionary<string, Scene>(StringComparer.OrdinalIgnoreCase)
        {
            ["start"] = new Scene(
                "start",
                ascii + "\nWelcome to Alien Escape\nYour mission is to escape the space station alive.\n\nYou wake up to find yourself on a dark space station that has been boarded by a hostile alien.\nThe alarm klaxons are ringing through the ship, with an automated message repeating...\nALERT, ALERT: Abandon ship, intruder alert!\nYou need to find your way to the escape pod as fast as possible!\n\nYou head down the hallway and come to a junction, do you turn left or right?",
                new List<Choice>
                {
                    new Choice("left", "Turn left", "leftHall"),
                    new Choice("right", "Turn right", "rightDeath")
                }
            ),

            ["rightDeath"] = new Scene(
                "rightDeath",
                "You walk a short way down the hall when the Alien jumps out and kills you.\n💀 Game Over",
                new List<Choice>(),
                IsEnding: true
            ),

            ["leftHall"] = new Scene(
                "leftHall",
                "You walk down the cold dark hallway until you reach the elevator bay.\nDo you take the stairs or wait for the elevator?",
                new List<Choice>
                {
                    new Choice("stairs", "Take the stairs", "stairs"),
                    new Choice("wait", "Wait for the elevator", "elevatorDeath")
                }
            ),

            ["elevatorDeath"] = new Scene(
                "elevatorDeath",
                "While waiting for the slow elevator, the alien catches up to you and kills you.\n💀 Game Over",
                new List<Choice>(),
                IsEnding: true
            ),

            ["stairs"] = new Scene(
                "stairs",
                "You run up 30 flights of stairs, adrenaline pumping. You arrive at the escape pod deck and are confronted with 3 escape doors.\nWhich pod do you want?",
                new List<Choice>
                {
                    new Choice("1", "Pod 1", "pod1"),
                    new Choice("2", "Pod 2", "pod2"),
                    new Choice("3", "Pod 3", "pod3")
                }
            ),

            ["pod1"] = new Scene(
                "pod1",
                "You jump into POD 1, press the emergency launch button.\nThe POD bay doors close, and you are launched safely into space.\n🎉 Congratulations on making it off the space station alive!",
                new List<Choice>(),
                IsEnding: true
            ),

            ["pod2"] = new Scene(
                "pod2",
                "You jump into POD 2, press the emergency launch button, yet nothing happens!\nYou frantically press the button over and over when you hear the alien come up behind you.\n💀 Game Over",
                new List<Choice>(),
                IsEnding: true
            ),

            ["pod3"] = new Scene(
                "pod3",
                "You jump into POD 3, press the emergency launch button.\nThe launch system has a catastrophic malfunction and your POD is destroyed in a ball of plasma.\n💥 Game Over",
                new List<Choice>(),
                IsEnding: true
            ),
        };

        return dict;
    }
}