var notes = new List<string>();

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Wisdom Notes ===");
    Console.WriteLine("1. Add note");
    Console.WriteLine("2. Show notes");
    Console.WriteLine("3. Exit");
    Console.WriteLine();

    Console.Write("Choose: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter note: ");

            var note = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(note))
            {
                notes.Add(note);
                Console.WriteLine("Note saved.");
            }

            break;

        case "2":
            Console.WriteLine();

            if (notes.Count == 0)
            {
                Console.WriteLine("No notes yet.");
            }
            else
            {
                Console.WriteLine("Your notes:");

                foreach (var item in notes)
                {
                    Console.WriteLine($"- {item}");
                }
            }

            break;

        case "3":
            return;

        default:
            Console.WriteLine("Unknown option.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Press Enter...");
    Console.ReadLine();
}
