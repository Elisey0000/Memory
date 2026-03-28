using System.Security.Cryptography;

string[] words = {"Apple", "Banana", "Cherry", "Pear", "Peach", "Plum", "Pineapple", "Watermelon", "Melon", "Lemon"};
Console.WriteLine("Добро пожаловать в игру «Мемори»");
Console.WriteLine("Вам нужно запоминать слова на экране и вводить их в верном порядке");
Console.Write("Какое количество слов вы хотите запомнить? ");
int quantity;
while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 1 || quantity > words.Length)
{
    Console.WriteLine($"Введите число от 1 до {words.Length}:");
}
Random random = new Random();
for (int i = words.Length - 1; i > 0; i--)
{
    int j = random.Next(i + 1);
    string temp = words[i];
    words[i] = words[j];
    words[j] = temp;
}
string[] selectWords = new string[quantity];
Array.Copy(words, selectWords, quantity);
Console.WriteLine("Игра начнётся через 3 секунды...");
Thread.Sleep(3000);
foreach (string word in selectWords)
{
    Console.WriteLine(word);
    Thread.Sleep(2000);
}
Console.Clear();
Console.WriteLine("Напишите слова в првавильном порядке c большой буквы!");
string[] PlayerWords = new string[quantity];
for (int i = 0; i < quantity; i++)
{
    Console.Write($"Введите слово {i+1}: ");
    PlayerWords[i] = Console.ReadLine();
}
int score = 0;
for (int i = 0; i < quantity; i++)
    {
    if (PlayerWords[i] == selectWords[i])
    {
        score++;
    }
    }
Console.WriteLine($"Вы правильно вспомнили {score} из {quantity} слов");
Console.WriteLine($"Ваши очки {score*10}");
if (score == quantity)
{
    Console.WriteLine("Вы правильно вспомнили все слова!");
}
else
{
    Console.WriteLine("Старайтесь лучше, вы вспомнили не все слова");
}