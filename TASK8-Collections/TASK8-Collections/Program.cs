using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASK8_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.WriteLine("Dear professor , member of legendery trio , tell me which task do you want to check?");
                int input = Convert.ToInt32(Console.ReadLine());
                switch(input){
                    case 1:
                        TASK_I();
                        break;
                    case 2:
                        TASK_II();
                        break;
                    case 3:
                        TASK_III();
                        break;
                    default:
                        Console.WriteLine("Sorry invlaid number");
                        break;
                }
            }
        }
        static void TASK_III(){
            Queue<string> clients = new Queue<string>();
            Stack<string> history = new Stack<string>();
            while (true)
            {
                Console.WriteLine("What do you want to do?\n1. Add client to queue\n2. Serve next client\n3. Show current queue\n4. Show service history\n5. Undo last service\n6. Show number of waiting clients\n0. Exit program");
                try
                {
                    int input = Convert.ToInt32(Console.ReadLine());
                    switch(input)
                    {
                        case 0:
                            Console.WriteLine("Bye I hope you are satisfied by my homework!");
                            return;
                        case 1:
                            Console.WriteLine("Please enter client's name");
                            string name = Console.ReadLine();
                            clients.Enqueue(name);
                            Console.WriteLine($"{name} was added to queue");
                            break;
                        case 2:
                            if (clients.Count > 0)
                            {
                                string client = clients.Dequeue();
                                history.Push(client);
                                Console.WriteLine($"Client {client} was served!");
                            }
                            else
                            {
                                Console.WriteLine("Queue is empty, nobody to serve.");
                            }
                            break;
                        case 3:
                            if (clients.Count == 0)
                            {
                                Console.WriteLine("Queue is empty.");
                            }
                            else
                            {
                                foreach (string client in clients)
                                {
                                    Console.WriteLine(client);
                                }
                            }
                            break;
                        case 4:
                            if (history.Count == 0)
                            {
                                Console.WriteLine("History is empty.");
                            }
                            else
                            {
                                foreach (string client in history)
                                {
                                    Console.WriteLine(client);
                                }
                            }
                            break;
                        case 5:
                            if (history.Count > 0)
                            {
                                string lastClient = history.Pop();
                                clients.Enqueue(lastClient);
                                Console.WriteLine($"Service for {lastClient} was undone. Client returned to queue.");
                            }
                            else
                            {
                                Console.WriteLine("Nothing to undo.");
                            }
                            break;
                        case 6:
                            Console.WriteLine($"Waiting clients: {clients.Count}");
                            break;
                    }
                }
                catch
                {
                    Console.WriteLine("Sorry that is not a number");
                }
            }
        }
        static void TASK_II()
        {
            Dictionary<string, string> contacts = new Dictionary<string, string>();
            while (true)
            {

                Console.WriteLine("What do you want to do?\n1. Add contact\n2. Delete contact\n3. Find contact by name\n4. Change contact's number\n5. Show all contacts\n0. Exit programm");
                
                try
                {
                    int input = Convert.ToInt32(Console.ReadLine());
                    switch(input)
                    {
                        case 0:
                            Console.WriteLine("Bye!");
                            return;
                        case 1:
                            Console.WriteLine("Please enter contact's data\nName:");
                            string name = Console.ReadLine();
                            Console.WriteLine("Phone number:");
                            string number = Console.ReadLine();
                            contacts.Add(name, number);
                            Console.WriteLine($"Success on adding {name} to contacts list");
                            break;
                        case 2:
                            Console.WriteLine("Please enter contact's data\nNamer:");
                            string name2 = Console.ReadLine();
                            if(contacts.Remove(name2))
                            {
                                Console.WriteLine("Succesfull delete of contact from list");
                            }
                            else
                            {
                                Console.WriteLine("Contact was not found");
                            }
                            break;
                        case 3:
                            Console.WriteLine("Please enter contact's name");
                            string name3 = Console.ReadLine();
                            contacts.TryGetValue(name3, out string number3);
                            if(number3 == null)
                            {
                                Console.WriteLine("Contact not found");
                            }
                            else
                            {
                                Console.WriteLine($"Contact {name3} with number {number3} is in contacts list");
                            }
                            break;
                        case 4:
                            Console.WriteLine("Please enter contact's data\n Name");
                            string name4 = Console.ReadLine();
                            Console.WriteLine("Enter NEW number for contact");
                            string number4 = Console.ReadLine();
                            try
                            {
                                contacts.TryGetValue(name4, out string exist);
                                contacts.Remove(name4);
                                if (exist == null){
                                    Console.WriteLine("Contat was not found , it was added");
                                }
                                else
                                {
                                    Console.WriteLine("Contact was renamed");
                                }
                                contacts.Add(name4, number4);
                            }
                            catch
                            {
                                Console.WriteLine("Contact was not found");
                            }
                            
                            break;
                        case 5:
                            if (contacts.Count == 0)
                            {
                                Console.WriteLine("Список контактов пуст.");
                            }
                            foreach (var contact in contacts)
                            {
                                Console.WriteLine($"{contact.Key}: {contact.Value}");
                            }
                            break;
                        default:
                            Console.WriteLine("Invalid input");
                            break;
                    }
                }
                catch
                {
                    Console.WriteLine("Sorry but that is no a number");
                }
            }
        }
        static void TASK_I(){
            Console.WriteLine("Hello and welcome to the TASK_I\nHere you will need to enter 10 numbers");
            List<int> list = new List<int>();
            while(true)
            {
                if(list.Count == 10)
                {
                    break;
                }
                try{
                    int input = Convert.ToInt32(Console.ReadLine());
                    list.Add(input);
                }
                catch{
                    Console.WriteLine("Sorry but this is not a number");
                }
            }
            Console.Write("First list");
            foreach(int n in list)
            {
                Console.Write(" " + n);
            }
            Console.WriteLine($"\nMax: {list.Max()}");
            Console.WriteLine($"Min: {list.Min()}");
            Console.WriteLine($"Average: {(float)list.Sum() / list.Count()}");
            list.RemoveAll(x => x % 2 ==0);
            list.Sort();
            Console.Write("Result");
            foreach (int n in list)
            {
                Console.Write(" " + n);
            }
        }
    }
}
