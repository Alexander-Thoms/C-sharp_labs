namespace Calulator;

class Program
{
    static void Main(string[] args)
    {
        int number;
        int numberTwo;
        Boolean looper = true;
        while(looper){

        System.Console.WriteLine("1) add");
        System.Console.WriteLine("2) subtract");
        System.Console.WriteLine("3) multiply");
        System.Console.WriteLine("4) devide");
        System.Console.WriteLine("5) exit");
        string choices = Console.ReadLine();

        if(choices == "1")
            {
                System.Console.WriteLine("enter your first number");
                number = Convert.ToInt32(Console.ReadLine());
                System.Console.WriteLine("please enter a second number");
                numberTwo = Convert.ToInt32(Console.ReadLine());
                MathCal MathCal = new MathCal(number, numberTwo);
                System.Console.WriteLine(MathCal.getAdd);
               // looper = false;
            }
            if(choices == "2")
            {
                System.Console.WriteLine("enter your first number");
                number = Convert.ToInt32(Console.ReadLine());
                System.Console.WriteLine("please enter a second number");
                numberTwo = Convert.ToInt32(Console.ReadLine());
                MathCal mathCal = new MathCal(number, numberTwo);
                System.Console.WriteLine(mathCal.getSub);
                //looper = false;
            }
        if(choices == "3")
            {
                System.Console.WriteLine("enter your first number");
                number = Convert.ToInt32(Console.ReadLine());
                System.Console.WriteLine("enter your second number");
                numberTwo = Convert.ToInt32(Console.ReadLine());
                MathCal mathCal = new MathCal(number, numberTwo);
                System.Console.WriteLine(mathCal.getMulti);
            }
        if(choices == "4")
            {
                System.Console.WriteLine("enter your first number");
                
                number = Convert.ToInt32(Console.ReadLine());
                System.Console.WriteLine("enter  your second number");
                numberTwo = Convert.ToInt32(Console.ReadLine());
                MathCal mathCal = new MathCal(number, numberTwo);
                System.Console.WriteLine(mathCal.getDivide);
            }

        if(choices == "5")
            {
                System.Console.WriteLine("goodbye!");
                looper = false;
            }
        
        
        //System.Console.WriteLine(mathCal.getAdding);
        }
        
    }
}
