using TerminalSolution.Classes;
using TerminalSolution.Classes.TW14Classes;
using TerminalSolution.Classes.TW16Classes;
using TerminalSolution.Classes.TW1Classes;

namespace TerminalSolution
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Практическая работа №1");
            Console.WriteLine("Введите номер задания от 1 до 30:");

            int taskNumber = Convert.ToInt32(Console.ReadLine());
            
            /*switch (taskNumber)
            {
                case 1:
                    var calculator = new TW16Calculator41();
                    Console.WriteLine(calculator.ProcessFile());
                    break;

                case 2:
                    TW1Calculator2 calculator2 = new TW1Calculator2(); 
                    Console.WriteLine(calculator2.CalculateA(calculator2.InputArray()));
                    break;

                case 3:
                    TW1Calculator3 calculator3 = new TW1Calculator3(); 
                    Console.WriteLine(calculator3.CalculateA(calculator3.InputArray()));
                    break;

                case 4:
                    TW1Calculator4 calculator4 = new TW1Calculator4(); 
                    Console.WriteLine(calculator4.CalculateA(calculator4.InputArray()));
                    break;

                case 5:
                    TW1Calculator5 calculator5 = new TW1Calculator5(); 
                    Console.WriteLine(calculator5.CalculateA(calculator5.InputArray()));
                    break;

                case 6:
                    TW1Calculator6 calculator6 = new TW1Calculator6(); 
                    Console.WriteLine(calculator6.CalculateA(calculator6.InputArray()));
                    break;

                case 7:
                    TW1Calculator7 calculator7 = new TW1Calculator7(); 
                    Console.WriteLine(calculator7.CalculateA(calculator7.InputArray()));
                    break;

                case 8:
                    TW1Calculator8 calculator8 = new TW1Calculator8(); 
                    Console.WriteLine(calculator8.CalculateA(calculator8.InputArray()));
                    break;

                case 9:
                    TW1Calculator9 calculator9 = new TW1Calculator9();
                    Console.WriteLine(calculator9.CalculateA(calculator9.InputArray()));
                    break;

                case 10:
                    TW1Calculator10 calculator10 = new TW1Calculator10();
                    Console.WriteLine(calculator10.CalculateA(calculator10.InputArray()));
                    break;

                case 11:
                    TW1Calculator11 calculator11 = new TW1Calculator11();
                    Console.WriteLine(calculator11.CalculateA(calculator11.InputArray()));
                    break;

                case 12:
                    TW1Calculator12 calculator12 = new TW1Calculator12();
                    Console.WriteLine(calculator12.CalculateA(calculator12.InputArray()));
                    break;

                case 13:
                    TW1Calculator13 calculator13 = new TW1Calculator13();
                    Console.WriteLine(calculator13.CalculateA(calculator13.InputArray()));
                    break;

                case 14:
                    TW1Calculator14 calculator14 = new TW1Calculator14();
                    Console.WriteLine(calculator14.CalculateA(calculator14.InputArray()));
                    break;

                case 15:
                    TW1Calculator15 calculator15 = new TW1Calculator15();
                    Console.WriteLine(calculator15.CalculateA(calculator15.InputArray()));
                    break;

                case 16:
                    TW1Calculator16 calculator16 = new TW1Calculator16();
                    Console.WriteLine(calculator16.CalculateA(calculator16.InputArray()));
                    break;

                case 17:
                    TW1Calculator17 calculator17 = new TW1Calculator17();
                    Console.WriteLine(calculator17.CalculateA(calculator17.InputArray()));
                    break;

                case 18:
                    TW1Calculator18 calculator18 = new TW1Calculator18();
                    Console.WriteLine(calculator18.CalculateA(calculator18.InputArray()));
                    break;

                case 19:
                    TW1Calculator19 calculator19 = new TW1Calculator19();
                    Console.WriteLine(calculator19.CalculateA(calculator19.InputArray()));
                    break;

                case 20:
                    TW1Calculator20 calculator20 = new TW1Calculator20();
                    Console.WriteLine(calculator20.CalculateA(calculator20.InputArray()));
                    break;

                case 21:
                    TW1Calculator21 calculator21 = new TW1Calculator21();
                    Console.WriteLine(calculator21.CalculateA(calculator21.InputArray()));
                    break;

                case 22:
                    TW1Calculator22 calculator22 = new TW1Calculator22();
                    Console.WriteLine(calculator22.CalculateA(calculator22.InputArray()));
                    break;

                case 23:
                    TW1Calculator23 calculator23 = new TW1Calculator23();
                    Console.WriteLine(calculator23.CalculateA(calculator23.InputArray()));
                    break;

                case 24:
                    TW1Calculator24 calculator24 = new TW1Calculator24();
                    Console.WriteLine(calculator24.CalculateA(calculator24.InputArray()));
                    break;

                case 25:
                    TW1Calculator25 calculator25 = new TW1Calculator25();
                    Console.WriteLine(calculator25.CalculateA(calculator25.InputArray()));
                    break;

                case 26:
                    TW1Calculator26 calculator26 = new TW1Calculator26();
                    Console.WriteLine(calculator26.CalculateA(calculator26.InputArray()));
                    break;

                case 27:
                    TW1Calculator27 calculator27 = new TW1Calculator27();
                    Console.WriteLine(calculator27.CalculateA(calculator27.InputArray()));
                    break;

                case 28:
                    TW1Calculator28 calculator28 = new TW1Calculator28();
                    Console.WriteLine(calculator28.CalculateA(calculator28.InputArray()));
                    break;

                case 29:
                    TW1Calculator29 calculator29 = new TW1Calculator29();
                    Console.WriteLine(calculator29.CalculateA(calculator29.InputArray()));
                    break;

                case 30:
                    TW1Calculator30 calculator30 = new TW1Calculator30();
                    Console.WriteLine(calculator30.CalculateA(calculator30.InputArray()));
                    break;

                default:
                    Console.WriteLine("Неверный номер задания.");
                    break;
            }*/
        }
    }
}

/*using TerminalSolution.Classes;

namespace TerminalSolution
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Практическая работа №11");
            Console.WriteLine("Введите номер задания от 1 до 30:");

            int taskNumber = Convert.ToInt32(Console.ReadLine());

            switch (taskNumber)
            {
                case 1:
                    Calculator1 calculator1 = new Calculator1();
                    Console.WriteLine(calculator1.CalculateA(calculator1.InputNumber()));


                    break;

                case 2:
                    Calculator2 calculator2 = new Calculator2();
                    Console.WriteLine(calculator2.CalculateA(calculator2.InputNumber()));
                    break;

                case 3:
                    Calculator3 calculator3 = new Calculator3();
                    Console.WriteLine(calculator3.CalculateA(calculator3.InputNumber()));
                    break;

                case 4:
                    Calculator4 calculator4 = new Calculator4();
                    Console.WriteLine(calculator4.CalculateA(calculator4.InputNumber()));
                    break;

                case 5:
                    Calculator5 calculator5 = new Calculator5();
                    Console.WriteLine(calculator5.CalculateA(calculator5.InputNumber()));
                    break;

                case 6:
                    Calculator6 calculator6 = new Calculator6();
                    Console.WriteLine(calculator6.CalculateA(calculator6.InputNumber()));
                    break;

                case 7:
                    Calculator7 calculator7 = new Calculator7();
                    Console.WriteLine(calculator7.CalculateA(calculator7.InputArray()));
                    break;

                case 8:
                    Calculator8 calculator8 = new Calculator8();
                    Console.WriteLine(calculator8.CalculateA(calculator8.InputArray()));
                    break;

                case 9:
                    Calculator9 calculator9 = new Calculator9();
                    Console.WriteLine(calculator9.CalculateA(calculator9.InputArray()));
                    break;

                case 10:
                    Calculator10 calculator10 = new Calculator10();
                    Console.WriteLine(calculator10.CalculateA(calculator10.InputArray().Item1, calculator10.InputArray().Item2));
                    break;

                case 11:
                    Calculator11 calculator11 = new(15);
                    Console.WriteLine(calculator11.Calculate(calculator11.InputArray()));
                    break;

                case 12:
                    Calculator12 calculator12 = new(15);
                    Console.WriteLine(calculator12.Calculate(calculator12.InputArray()));
                    break;

                case 13:
                    Calculator13 calculator13 = new(15);
                    Console.WriteLine(calculator13.Calculate(calculator13.InputArray()));
                    break;

                case 14:
                    Calculator14 calculator14 = new(17);
                    Console.WriteLine(calculator14.Calculate(calculator14.InputArray()));
                    break;

                case 15:
                    Calculator15 calculator15 = new(14);
                    Console.WriteLine(calculator15.Calculate(calculator15.InputArray()));
                    break;

                case 16:
                    Calculator16 calculator16 = new(12);
                    Console.WriteLine(calculator16.Calculate(calculator16.InputArray()));
                    break;

                case 17:
                    Calculator17 calculator17 = new(15);
                    Console.WriteLine(calculator17.Calculate(calculator17.InputArray()));
                    break;

                case 18:
                    Calculator18 calculator18 = new(12);
                    Console.WriteLine(calculator18.Calculate(calculator18.InputArray()));
                    break;

                case 19:
                    Calculator19 calculator19 = new(19);
                    Console.WriteLine(calculator19.Calculate(calculator19.InputArray()));
                    break;

                case 20:
                    Calculator20 calculator20 = new(16);
                    Console.WriteLine(calculator20.Calculate(calculator20.InputArray()));
                    break;

                case 21:
                    Calculator21 calculator21 = new();
                    Console.WriteLine(calculator21.CalculateA(calculator21.InputArray()));
                    break;

                case 22:
                    Calculator22 calculator22 = new();
                    Console.WriteLine(calculator22.CalculateA(calculator22.InputArray()));
                    break;

                case 23:
                    Calculator23 calculator23 = new();
                    Console.WriteLine(calculator23.CalculateA(calculator23.InputArray()));
                    break;

                case 24:
                    Calculator24 calculator24 = new();
                    Console.WriteLine(calculator24.CalculateA(calculator24.InputArray()));
                    break;

                case 25:
                    Calculator25 calculator25 = new();
                    Console.WriteLine(calculator25.CalculateA(calculator25.InputArray()));
                    break;

                case 26:
                    Calculator26 calculator26 = new();
                    Console.WriteLine(calculator26.CalculateA(calculator26.InputArray()));
                    break;

                case 27:
                    Calculator27 calculator27 = new();
                    Console.WriteLine(calculator27.CalculateA(calculator27.InputArray()));
                    break;

                case 28:
                    Calculator28 calculator28 = new();
                    Console.WriteLine(calculator28.CalculateA(calculator28.InputArray()));
                    break;

                case 29:
                    Calculator29 calculator29 = new();
                    Console.WriteLine(calculator29.CalculateA(calculator29.InputArray()));
                    break;

                case 30:
                    Calculator30 calculator30 = new();
                    Console.WriteLine(calculator30.CalculateA(calculator30.InputArray()));
                    break;

                default:
                    Console.WriteLine("Неверный номер задания.");
                    break;
            }
        }
    }
}*/