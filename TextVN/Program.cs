namespace TextVN
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("You wake up in a dimly lit room. The air is thick with the scent of old books and dust. You see a door to your left and a window to your right.");
            Console.WriteLine("What do you do?");
            Console.WriteLine("1. Open the door");
            Console.WriteLine("2. Look out the window");

            string choice = Console.ReadLine();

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
            Console.WriteLine("You open the door and step into a long hallway. At the end of the hallway, a figure lurks in the distance. It hasn't noticed you yet.");
            Console.WriteLine("There are two doors on either side of the hallway, to your left and right. You can either choose to hide behind one of the doors or try to sneak past the figure.");
            Console.WriteLine("What do you do?");
            Console.WriteLine("1. Hide behind the left door");
            Console.WriteLine("2. Hide behind the right door");
            Console.WriteLine("3. Try to sneak past the figure");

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
            Console.WriteLine("You look out the window and see a vast forest. It's vastly large, and you can see the treetops swaying gently in the breeze. A shadowy figure stands among the trees, watching you.");
        }
        static void HideBehindLeftDoor()
        {
            Console.WriteLine("You quickly hide behind the left door. You hear the figure creep it's way past the door, it's footfalls loud and heavy. Eventually, it moves on, and you breathe a sigh of relief.");
        }
        static void HideBehindRightDoor()
        {
            Console.WriteLine("You quickly hide behind the right door. You hear the figure creep it's way to the door, it's heavy footfalls coming to a stop. You hold your breath, hoping it doesn't find you.");
        }

        static void SneakPastFigure()
        {
            Console.WriteLine("You decide to try to sneak past the figure. You move slowly and quietly, trying to avoid making any noise. However, as you get closer, the figure suddenly turns around and sees you. It lets out a terrifying scream and starts chasing you down the hallway.");
        }
    }

}
