namespace TextVN
{
    using System;
    using System.Threading;

    internal class Program
    {
        static void TypeText(string text, int delay = 20)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }
        static void Main()
        {
            TypeText("You wake up in a dimly lit room. The air is thick with the scent of old books and dust. As your eyes clear up, you realize that the room you are in a library.");
            Console.WriteLine();
            TypeText("Quite the library it was. Or, used to be... Maybe. It looks like a tornado had some fun trashing the place. Books were tossed everywhere, some open and some not, crumbled paper strewn all over the floor...");
            Console.WriteLine();
            TypeText("But the filthy state of the library should not be your main focus. Escape needs to be your highest priority. Who knows what else can be roaming around searching for you?");
            Console.WriteLine();
            TypeText("In front of you is a door, assumingly the only entrance and exit to the library. However, there's a window in the corner of the room that is the perfect height to look out of.");
            TypeText("Make a decision.");
            Console.WriteLine();
            TypeText("1. Open the door"); // This leads to the OpenDoor() method
            TypeText("2. Look out the window"); // This leads to the LookOutWindow() method

            string choice = Console.ReadLine(); // Player must enter a number for the choice they want to make. This value is a string, subtly implying that some other choices may be available that are not given to them.

            if (choice == "1")
            {
                OpenDoor();
            }
            else if (choice == "2")
            {
                LookOutWindow();
            }
            else
            {
                Console.WriteLine("WRONG. Try again.");
            }
            Console.ReadLine();
        }

        static void OpenDoor()
        {
            TypeText("You open the door and step into a long hallway. At the end of the hallway, a figure lurks in the distance. It hasn't noticed you yet.");
            TypeText("There are two doors on either side of the hallway, to your left and right. You can either choose to hide behind one of the doors or try to sneak past the figure.");
            TypeText("What do you do?");
            TypeText("1. Hide behind the left door"); // This leads to the HideBehindLeftDoor() method
            TypeText("2. Hide behind the right door"); // This leads to the HideBehindRightDoor() method
            TypeText("3. Try to sneak past the figure"); // This leads to the SneakPastFigure() method

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                HideBehindLeftDoor();
            }
            else if (choice == "2")
            {
                HideBehindRightDoor();
            }
            else if (choice == "3")
            {
                SneakPastFigure();
            }
            else
            {
                Console.WriteLine("WRONG. Try again.");
            }
            Console.ReadLine();
        }

        static void LookOutWindow()
        {
            TypeText("You look out the window and see a vast forest. It's vastly large, and you can see the treetops swaying gently in the breeze. A shadowy figure stands among the trees, watching you.");
            TypeText("You look for any escape routes, but the window is too small to climb through. You have no choice but to go back to the door and open it, hoping to find a way out through wherever it leads.");
            TypeText("You open the door and step into a long hallway. At the end of the hallway, a figure lurks in the distance. It hasn't noticed you yet.");
            TypeText("There are two doors on either side of the hallway, to your left and right. You can either choose to hide behind one of the doors or try to sneak past the figure.");
            TypeText("What do you do?");
            TypeText("1. Hide behind the left door"); // This leads to the HideBehindLeftDoor() method
            TypeText("2. Hide behind the right door"); // This leads to the HideBehindRightDoor() method
            TypeText("3. Try to sneak past the figure"); // This leads to the SneakPastFigure() method

            string choice = Console.ReadLine();
            if (choice == "1")
            {
                HideBehindLeftDoor();
            }
            else if (choice == "2")
            {
                HideBehindRightDoor();
            }
            else if (choice == "3")
            {
                SneakPastFigure();
            }
            else
            {
                Console.WriteLine("WRONG. Try again.");
            }
        }
        static void HideBehindLeftDoor()
        {
            TypeText("You quickly hide behind the left door. You hear the figure creep it's way past the door, it's footfalls loud and heavy. Eventually, it moves on, and you breathe a sigh of relief.");
            TypeText("You take a look around the room you are hiding in. It's small and empty, with only a single table in the center. On the table is a rusty key. Do you take the key?");
            TypeText("1. Take the key"); // This leads to the TakeKey() method
            TypeText("2. Leave the key"); // This leads to the LeaveKey() method

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                TakeKey();
            }
            else if (choice == "2")
            {
                LeaveKey();
            }
            else
            {
                Console.WriteLine("WRONG. Try again.");
            }
        }
        static void HideBehindRightDoor()
        {
            TypeText("You quickly hide behind the right door. You hear the figure creep it's way to the door, it's heavy footfalls coming to a stop. You hold your breath, hoping it doesn't find you.");
            TypeText("...After a moment of silence, the figure moves on, and you breathe a sigh of relief. Taking a look around the room you are hiding in, you see that it's small and empty, with only a single table in the center. On the table is a torn notebook, the cover is tattered and worn, but you can make out some of the words on the pages. It seems to be a journal of someone who was trapped in this place before you. Do you read the notebook?");
            TypeText("1. Read the notebook"); // This leads to the ReadNotebook() method
            TypeText("2. Leave the notebook"); // This leads to the LeaveNotebook() method

            string choice = Console.ReadLine();
            if (choice == "1")
            {
                ReadNotebook();
            }
            else if (choice == "2")
            {
                LeaveNotebook();
            }
            else
            {
                Console.WriteLine("WRONG. Try again.");
            }
        }
        
        static void SneakPastFigure()
        {
            TypeText("You decide to try to sneak past the figure. You move slowly and quietly, trying to avoid making any noise. However, as you get closer, the figure suddenly turns around and sees you. It lets out a terrifying scream and starts chasing you down the hallway.");
            TypeText("...Before you realize what's happening, you find yourself cornered at the end of the hallway rather quickly, with the figure closing in on you. You have no choice but to fight back, but the figure is too strong and you are quickly overpowered. You feel a sharp pain in your chest as the figure delivers a fatal blow, and everything goes black.");
            Console.WriteLine("GAME OVER.");
            Console.WriteLine("TIP: Try leaving the key on the table instead of taking it.");
        }

        static void TakeKey()
        {
            TypeText("You decide to take the key. As you pick it up, you feel a strange energy coursing through your body. You have a sudden realization that this key might be important for your escape. You slowly open the door you came in from and step back into the hallway, the figure who was there was now gone. However, the other door that you could have entered was now gone as well.");
            TypeText("At the end of the hallway, where the figure was standing, it was protecting a large, ornate door. The door has no doorknob, with intricate carvings covering its surface. You have no idea what the symbols on the door mean.");
            TypeText("...But as you stand there, trying to search the depths of your mind for any clues, you have a second thought come by in your head. Maybe the key could have been used to open the large door at the end of the hallway. You quickly turn around and see the shadowy figure from before, standing there, watching you. It does not move, but you can feel its gaze piercing through you.");
            TypeText("...Before you realize what's happening, you find yourself cornered at the end of the hallway rather quickly, with the figure closing in on you. You have no choice but to fight back, but the figure is too strong and you are quickly overpowered. You feel a sharp pain in your chest as the figure delivers a fatal blow, and everything goes black.");
            Console.WriteLine("GAME OVER.");
            Console.WriteLine("TIP: The key was not important. Try leaving it on the table instead.");
        }

        static void LeaveKey()
        {
            TypeText("You decide to leave the key on the table. You slowly open the door you came in from and step back into the hallway, the figure who was there was now gone. However, the other door that you could have entered was now wide open.");
            TypeText("...But at the end of the hallway, where the figure was standing, it had been protecting a large, ornate door. The door has no doorknob, with intricate carvings covering its surface. You have no idea what the symbols on the door mean.");
            TypeText("You have a decision to make. Approach the large door, or explore the open door before you.");
        }

        static void ReadNotebook()
        {
            TypeText("You decide to read the notebook. As you slowly flip through the pages, you come across a passage that catches your attention. It describes three strange symbols that you've never seen before, and it mentions that these symbols are the key to escaping this place. You keep reading and find a sketch of the symbols, along with a note that says 'The symbols are the key to your escape. I hope this will save yourself from the creature's prison.'");
            TypeText("After reading through the notebook, you feel a sense of hope. You now have a clue to help you escape this place. You slowly open the door you came in from and step back into the hallway, the figure who was there was now gone. However, the other door that you could have entered was now gone.");
            TypeText("At the end of the hallway, where the figure was standing, it was protecting a large, ornate door. The door has no doorknob, with intricate carvings covering its surface.");
            TypeText("You realize that these were the symbols that were described in the notebook. You take a closer look at the door and notice that there are three small indentations in the shape of the symbols. You audibly recite the names of the symbols in order 'The Eye, The Key, The Door'");
            TypeText("...As you say the last symbol, the door begins to shake and rumble. The carvings on the door start to glow with a bright light, and you can feel a powerful energy emanating from it. Suddenly, the door bursts open, revealing a blinding light on the other side. You step through the door and find yourself outside, in a beautiful meadow filled with flowers and sunshine. You have escaped the creature's prison.");
        }

        static void LeaveNotebook()
        {
            TypeText("You decide to leave the torn notebook on the table. It seemed like even if you read it, it wouldn't have given you any useful information. You slowly open the door you came in from and step back into the hallway, the figure who was there was now gone. However, the other door that you could have entered was now gone.");
            TypeText("At the end of the hallway, where the figure was standing, it had been protecting a large, ornate door. The door has no doorknob, with intricate carvings covering its surface. You have no idea what the symbols on the door mean.");
            TypeText("...But as you stand there, trying to search the depths of your mind for any clues, you have a second thought come by in your head. Maybe the notebook could have given you some useful information. You quickly turn around and see the shadowy figure from before, standing there, watching you. It does not move, but you can feel its gaze piercing through you.");
            TypeText("...Before you realize what's happening, you find yourself cornered at the end of the hallway rather quickly, with the figure closing in on you. You have no choice but to fight back, but the figure is too strong and you are quickly overpowered. You feel a sharp pain in your chest as the figure delivers a fatal blow, and everything goes black.");
            Console.WriteLine("GAME OVER.");
            Console.WriteLine("TIP: The notebook was important. Try reading it to gain some useful information about the symbols on the door.");
        }
    }
}
