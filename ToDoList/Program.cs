// See https://aka.ms/new-console-template for more information

/* This is a simple TODO App.
 * I have implemented the following features:
 * Methods to see all TODOs, add a TODO and to remove a TODO.
 * */

List<string> todos = new List<string>();



Console.WriteLine("Hello!");

MainMenu();

string userInput = Console.ReadLine().ToUpper();


while (userInput != "E")
{
    switch (userInput)
    {
        case "S":
            SeeAllTodos();
            break;

        case "A":
            AddTodo();
            break;

        case "R":
            RemoveTodo();
            break;

        default:
            Console.WriteLine("Incorrect input");
            break;

    }
    MainMenu();

    userInput = Console.ReadLine().ToUpper();
}


void MainMenu()
{
    Console.WriteLine();
    Console.WriteLine("What do you want to do today?");
    Console.WriteLine("[S]ee all TODOs");
    Console.WriteLine("[A]dd a TODO");
    Console.WriteLine("[R]emove a TODO");
    Console.WriteLine("[E]xit program");
}

void SeeAllTodos()
{
    if (todos.Count == 0)
    {
        ShowNoTodosMessage();
        return;
    }

    Console.WriteLine("TODO List:");
    for (int i = 0; i < todos.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {todos[i]}");
    }
}

void AddTodo()
{
    string description;
    do
    {
        Console.WriteLine("Enter the TODO description:");
        description = Console.ReadLine();
    }
    while (!isDescriptionValid(description));

    todos.Add(description);
    Console.WriteLine("TODO successfully added: " + description);
}

void RemoveTodo()
{

    if (todos.Count == 0)
    {
        ShowNoTodosMessage();
    }
    else
    {
        bool isRemoved = false;

        while (!isRemoved)
        {
            Console.WriteLine("Select the index of the TODO you want to remove:");

            // Prints the tasks with their index. example: 1. Buy Apples 2. Buy Milk etc.
            for (int i = 0; i < todos.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {todos[i]}");
            }

            string inputString = Console.ReadLine();
            int indexToRemove;
            bool isIndexValid = int.TryParse(inputString, out indexToRemove);

            if (string.IsNullOrWhiteSpace(inputString))
            {
                Console.WriteLine("Selected index cannot be empty.");
            }

            else if (!isIndexValid || indexToRemove <= 0 || indexToRemove > todos.Count)
            {
                Console.WriteLine("The given index is not valid.");
            }
            else
            {
                string removedTodo = todos[indexToRemove - 1];
                todos.RemoveAt(indexToRemove - 1);
                Console.WriteLine("TODO removed: " + removedTodo);
                isRemoved = true;
            }
        }
    }

}

bool isDescriptionValid(string description)
{
    if (string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("The description cannot be empty.");
        return false;
    }
    if (todos.Contains(description))
    {
        Console.WriteLine("The description must be unique.");
        return false;
    }
    return true;
}

void ShowNoTodosMessage()
{
    Console.WriteLine("No TODOs have been added yet.");
}

