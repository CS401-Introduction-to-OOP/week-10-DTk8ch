using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Party party = new Party();
        EventLog log = new EventLog();

        FillParty(party);
        FillLog(log);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1 - show all characters");
            Console.WriteLine("2 - show active characters");
            Console.WriteLine("3 - show characters with low hp");
            Console.WriteLine("4 - show all events");
            Console.WriteLine("5 - show events by type");
            Console.WriteLine("6 - show last N events");
            Console.WriteLine("7 - linq on characters");
            Console.WriteLine("8 - linq on events");
            Console.WriteLine("0 - exit");
            Console.Write("Choose: ");

            string? cmd = Console.ReadLine();

            Console.WriteLine();

            if (cmd == "0")
            {
                break;
            }
            else if (cmd == "1")
            {
                Console.WriteLine("All characters:");
                foreach (var ch in party)
                {
                    Console.WriteLine(ch);
                }
            }
            else if (cmd == "2")
            {
                Console.WriteLine("Active characters:");
                foreach (var ch in party.GetActiveCharacters())
                {
                    Console.WriteLine(ch);
                }
            }
            else if (cmd == "3")
            {
                Console.Write("Enter hp limit: ");
                int hp = int.Parse(Console.ReadLine() ?? "0");

                Console.WriteLine("Characters with low hp:");
                foreach (var ch in party.GetLowHpCharacters(hp))
                {
                    Console.WriteLine(ch);
                }
            }
            else if (cmd == "4")
            {
                Console.WriteLine("All events:");
                foreach (var ev in log)
                {
                    Console.WriteLine(ev);
                }
            }
            else if (cmd == "5")
            {
                Console.WriteLine("Choose type: 0-Battle 1-Loot 2-Heal 3-LevelUp");
                int typeNum = int.Parse(Console.ReadLine() ?? "0");
                EventType type = (EventType)typeNum;

                Console.WriteLine("Events by type:");
                foreach (var ev in log.GetEventsByType(type))
                {
                    Console.WriteLine(ev);
                }
            }
            else if (cmd == "6")
            {
                Console.Write("How many last events: ");
                int n = int.Parse(Console.ReadLine() ?? "0");

                Console.WriteLine("Last events:");
                foreach (var ev in log.GetLastEvents(n))
                {
                    Console.WriteLine(ev);
                }
            }
            else if (cmd == "7")
            {
                Console.WriteLine("Characters with level > 3:");
                var highLevel = party.Where(x => x.Level > 3);
                foreach (var ch in highLevel)
                {
                    Console.WriteLine(ch);
                }

                Console.WriteLine();
                Console.WriteLine("Characters sorted by hp:");
                var sortedByHp = party.OrderBy(x => x.Health);
                foreach (var ch in sortedByHp)
                {
                    Console.WriteLine(ch);
                }

                Console.WriteLine();
                Console.WriteLine("Only names:");
                var names = party.Select(x => x.Name);
                foreach (var name in names)
                {
                    Console.WriteLine(name);
                }

                Console.WriteLine();
                Console.WriteLine("Count wounded:");
                Console.WriteLine(party.Count(x => x.Status == CharacterStatus.Wounded));

                Console.WriteLine();
                Console.WriteLine("Max gold:");
                Console.WriteLine(party.Max(x => x.Gold));

                Console.WriteLine();
                Console.WriteLine("Average level:");
                Console.WriteLine(party.Average(x => x.Level));

                Console.WriteLine();
                Console.WriteLine("Group by role:");
                var groups = party.GroupBy(x => x.Role);
                foreach (var group in groups)
                {
                    Console.WriteLine(group.Key + ":");
                    foreach (var ch in group)
                    {
                        Console.WriteLine("  " + ch.Name);
                    }
                }
            }
            else if (cmd == "8")
            {
                Console.WriteLine("Battle events only:");
                var battleEvents = log.Where(x => x.Type == EventType.Battle);
                foreach (var ev in battleEvents)
                {
                    Console.WriteLine(ev);
                }

                Console.WriteLine();
                Console.WriteLine("Event descriptions:");
                var texts = log.Select(x => x.Description);
                foreach (var t in texts)
                {
                    Console.WriteLine(t);
                }

                Console.WriteLine();
                Console.WriteLine("Total events:");
                Console.WriteLine(log.Count());

                Console.WriteLine();
                Console.WriteLine("Max turn number:");
                Console.WriteLine(log.Max(x => x.TurnNumber));
            }
            else
            {
                Console.WriteLine("Wrong command");
            }
        }
    }

    static void FillParty(Party party)
    {
        party.Add(new Character("Arthas", "Warrior", 5, 80, 120, CharacterStatus.Active));
        party.Add(new Character("Luna", "Mage", 4, 45, 200, CharacterStatus.Wounded));
        party.Add(new Character("Brom", "Tank", 6, 110, 70, CharacterStatus.Active));
        party.Add(new Character("Kira", "Archer", 3, 30, 150, CharacterStatus.Wounded));
        party.Add(new Character("Milo", "Healer", 2, 0, 90, CharacterStatus.Dead));
    }

    static void FillLog(EventLog log)
    {
        log.Add(new PartyEvent(1, "Party entered dungeon", EventType.Battle, -10));
        log.Add(new PartyEvent(2, "Found chest with gold", EventType.Loot, 50));
        log.Add(new PartyEvent(3, "Healer restored hp", EventType.Heal, 20));
        log.Add(new PartyEvent(4, "Warrior leveled up", EventType.LevelUp, 1));
        log.Add(new PartyEvent(5, "Archer got critical damage", EventType.Battle, -30));
    }
}
