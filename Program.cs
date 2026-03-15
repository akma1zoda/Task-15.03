// class TASk
// class TASk
// class TASk

//Task 1

// using LS_3;

// for (; ; )
// {
//     System.Console.Write("Enter first number: ");
//     double a = Convert.ToDouble(Console.ReadLine());
//     System.Console.Write("Enter second number: ");
//     double b = Convert.ToDouble(Console.ReadLine());
//     var calculator = new Calculator(a, b);
//     System.Console.Write("( +  - * / ) => ");
//     char c = Convert.ToChar(Console.ReadLine());

//     switch (c)
//     {
//         case '+':
//             System.Console.WriteLine(calculator.Sum());
//             break;
//         case '-':
//             System.Console.WriteLine(calculator.Subtract());
//             break;
//         case '*':
//             System.Console.WriteLine(calculator.Multiplication());
//             break;
//         case '/':
//             System.Console.WriteLine(calculator.Division());
//             break;
//     }
// }

//TASK 2
// using LS_3;

// User[] users = new User[5];

// users[0] = new User("Yayo","Okurbonov"  ,"sherow","000");
// users[1] = new User("Yayo1","Okurbonov1","sherow1","001");
// users[2] = new User("Yayo2","Okurbonov2","sherow2","002");
// users[3] = new User("Yayo3","Okurbonov3","sherow3","003");
// users[4] = new User("Yayo4","Okurbonov4","sherow4","004");

// while (true)
// {
//     System.Console.Write("Enter your username: ");
//     string UserName = Console.ReadLine();
//     System.Console.Write("Enter your password: ");
//     string password = Console.ReadLine();
//     foreach(var i in users)
//     {
//         i.Login(UserName,password);
//     }
// }

// //TASK 3

// using LS_3;

// var student = new Student(1,"Ardasher",18,4.5);
// student.GetInfo();
// if(student.IsExcellentStudent() == true)
// {
//     System.Console.WriteLine("Excellent Student");
// }
// else
// {
//     System.Console.WriteLine("NOt Excellent Student");
// }

//Home TASK 
//Home TASK 
//Home TASK 

//TASK 1

// using LS_3;

// var book = new Book("Агар ҷавонӣ медонист…","Башир Усмон",2015);
// book.GetInfo();
// System.Console.WriteLine(book.IsPublishedRecently());

//TAsk 2

// using LS_3;

// var circle = new Circle();
// double a = Convert.ToDouble(Console.ReadLine());
// circle.SetRadius(a);

// System.Console.WriteLine("Radius: "+circle.GetRadius());
// System.Console.WriteLine("Area: "+circle.GetArea());
// System.Console.WriteLine("Diametr: "+circle.GetDiameter());
// System.Console.WriteLine("Circumference: "+circle.GetCircumference());

//TASK 3

// using LS_3;

// Date date = new Date();
// date.SetDate(11,06,2007);
// System.Console.WriteLine("Day: "+ date.GetDay());
// System.Console.WriteLine("Month: "+ date.GetMonth());
// System.Console.WriteLine("Year: "+ date.GetYear());
// System.Console.WriteLine(date.ToString());

//TAsk 4

// using LS_3;

// // Пример использования класса BankAccount
// BankAccount account = new BankAccount(1001, 5000.0m,"John Doe");

// // Внесение и снятие средств, заморозка и разморозка счета
// account.Deposit(1000.00m);
// account.Withdraw(200.00m);

// account.FreezeAccount();
// account.Deposit(500.00m); // Не должно выполниться из-за замороженного счета

// account.UnfreezeAccount();
// account.Deposit(500.00m); // Должно выполниться после разморозки счета

// account.GetBalance();
