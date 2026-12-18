Console.WriteLine("Hello, World!");

//int attendance = 78;

//if (attendance >= 75)
//{
//    Console.WriteLine("Eligible for exam");
//}
//else
//{
//    Console.WriteLine("Attendance shortage");
//}

//Ternary shorthand.................................................................
//string status = (attendance >= 75) ? "Pass" : "Detained";

//Console.WriteLine("You are " + status);


// string InterPolation...............................................................
//var name = "ayush";
//var num = 90;

//Console.WriteLine($"Hello {name}");
//Console.WriteLine($" 20 + {num}");



// For Loop............................................................................
//for(int i = 1; i <= 3; i++)
//{
//    Console.WriteLine($"Attempt{i}");
//}



//while Loop .........................................................................

//var battery = 10;
//while (battery > 0)
//{
//    Console.WriteLine($"Your Battery percentage is {battery}");
//    battery--;
//}


//foreach.................................................................................
//string[] squards = { "Quantum Compilers", "Stark Stack", "Binary Marvels", "Vibranium Core" };

//foreach (string squard in squards)
//{
//    Console.WriteLine(squard);
//}



//Console I/O .............................................................................
Console.Write("Enter your name:");
string? name = Console.ReadLine();

Console.Write("Enter your birth year:");
int.TryParse(Console.ReadLine(), out int birthYear);

//string Interpolation ($"")
Console.WriteLine($"Hi {name} ,you are roughly {2026 - birthYear} years old");

