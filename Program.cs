Console.Clear();

Console.WriteLine("<-- Velocidade média -->");
Console.WriteLine();
Console.Write("Distância percorrida(m)..: ");
string m = Console.ReadLine();
Console.Write("Tempo gasto(s)..: ");
string t = Console.ReadLine();

decimal metros = Convert.ToDecimal(m);
decimal tempo = Convert.ToDecimal(t);
decimal vm = metros / tempo;
Console.WriteLine();
Console.WriteLine("Velocidade média..: " + Math.Round(vm, 1) + " m/s");