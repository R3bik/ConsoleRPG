Console.WriteLine("So you are finally awake!\nWhat is your name tarnish? ->");
//Player Stats
string playerName = "Player";//for now im hard coding it because i dont want  to type name everytime


Player player= new Player();

player.Name = "Rebik";
player.Health = 65;
player.Attack = 40;
player.Mana = 10;
player.Defense = 7;
player.Gold = 35;
player.XP = 0;
player.Level = 1;
player.HealthPotions = 1;

void ShowPlayerStats(Player player)
{
    Console.WriteLine($"Name: {player.Name}");
Console.WriteLine($"Health: {player.Health}");
Console.WriteLine($"Mana: {player.Mana}");         
Console.WriteLine($"Attack: {player.Attack}");
Console.WriteLine($"Defense: {player.Defense}");
Console.WriteLine($"Gold: {player.Gold}");
Console.WriteLine($"XP: {player.XP}");
Console.WriteLine($"Level: {player.Level}");
Console.WriteLine($"Health Potions: {player.HealthPotions}");
}

int HealPlayer(int currentHealth, int healAmount)
{
    return currentHealth + healAmount;
}

int ReadNumberInput()
{
 
    
    while(true)
    {
        string input = Console.ReadLine() ?? "";

    if (int.TryParse(input, out int result))
    {
      return result;

        }
        else
        {
            
    Console.WriteLine("Invalid input. Please enter a valid number.");
        }


    }
   
  
}

Console.WriteLine($"Hmmm... You are not from here are you {player.Name}?");
Console.WriteLine("==============Player Stats==================");
ShowPlayerStats(player);
Console.WriteLine("============================================");

Console.WriteLine("You dont look so good, here take this potion, it will heal you up a bit."); 
Console.WriteLine("Take the potion? Choose 1 or 2");
Console.WriteLine("1. Take the potion");
Console.WriteLine("2. Dont take the potion");
int playerChoice = ReadNumberInput();
if(playerChoice == 1)
{
    player.HealthPotions--;
   Console.WriteLine("You drank the potion....");
Console.WriteLine("==============Updated==================");
player.Health = HealPlayer(player.Health, 25);
ShowPlayerStats(player);
}
else if(playerChoice == 2)
{
    
   Console.WriteLine("You decided to not take the potion, you are a brave one.");
   ShowPlayerStats(player);
  
}
else
{
    Console.WriteLine("You have entered an invalid choice");
}


bool isRunning = true;
while (isRunning)
{
    Console.WriteLine("=====Main Menu=====");
    Console.WriteLine("1. Show Player Stats");
    Console.WriteLine("2. Exit Game");
    Console.WriteLine("Enter your choice: ");
    // int choice = int.TryParse(Console.ReadLine(), out int choice);
  
 int choice = ReadNumberInput();
    switch (choice)
    {
        case 1:
            ShowPlayerStats(player);
            break;
        case 2:
            isRunning = false;
            Console.WriteLine("Farewell, Tarnished...");
            break;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}