//man bayad barnameyi benevisam ke ye adade mah vared beshe va fasle sal ro be ma bede.
Console.Clear();
Console.Write("number: ");
Console.BackgroundColor = ConsoleColor.DarkGreen;
var number = Convert.ToInt32(Console.ReadLine());
if (number >= 1 && number <= 3)
{ Console.WriteLine("spring"); }
else if (number >= 4 && number <= 6)
{ Console.WriteLine("summer"); }
else if (number >= 7 && number <= 9)
{ Console.WriteLine("autumn"); }
else if (number >= 10 && number <= 12)
{ Console.WriteLine("winter"); }
else
{ Console.WriteLine("error"); }
Console.BackgroundColor=ConsoleColor.Gray;
