using System;

class clsCalculator
{
    private int _Result = 0;
    private string _LastOp = "";

    private int _LastNumber = 0;

    private bool _NotZero(int Number)
    {
        return Number != 0;
    }

    public void Add(int Number)
    {
        _Result += Number; 
        _LastOp = "Adding";
        _LastNumber = Number;
    }

    public void Subtract(int Number)
    {
        _Result -= Number;
        _LastOp = "Subtracting";
        _LastNumber = Number;
    }

    public void Multiply(int Number)
    {
        _Result *= Number;
        _LastOp = "Multiplying";
        _LastNumber = Number;
    }

    public bool Divide(int Number)
    {
        bool Succeeded = true;

        if (!_NotZero(Number))
        {
            Number = 1; // you cant divide by one 
            Succeeded = false;
        }

        _LastOp = "Dividing";
        _LastNumber = Number;
        _Result /= Number;

        return Succeeded;
    }

    public void Clear()
    {
        _Result = 0;
        _LastOp = "Clearing";
        _LastNumber = 0;
    }

    public void PrintResult()
    {
        Console.WriteLine("result after {0} {1} is : {2}" , _LastOp , _LastNumber , _Result);
    }
}

internal class cProgram
{
    static void Main()
    {
        Console.Clear();

        clsCalculator C1 = new clsCalculator();

        C1.Clear();
        C1.PrintResult();

        C1.Add(11);
        C1.PrintResult();

        C1.Subtract(6);
        C1.PrintResult();
        
        C1.Multiply(6);
        C1.PrintResult();

        C1.Divide(0);
        C1.PrintResult();

        Console.ReadLine();
    }
}