using System.Runtime.ExceptionServices;

namespace Calulator;

class MathCal
{
    private int _firstnumber = 0;
   private  int _secondNumber = 0;
    public MathCal(int firstNumber, int secondNumber)
    {
        _firstnumber = firstNumber;
        _secondNumber = secondNumber;
    }
    public int getAdd
    {
        get{return _firstnumber+_secondNumber;}
       // set {_firstnumber = value; _secondNumber = value;}
    }
    public int getSub
    {
        get{return _firstnumber - _secondNumber;}
      //  set {_firstnumber = value; _secondNumber = value;}
    }
    public int getMulti
    {
        get{return _firstnumber * _secondNumber;}
      //  set {_firstnumber = value; _secondNumber = value;}
    }
    public int getDivide
    {
        get{
            if(_secondNumber == 0 || _firstnumber == 0 || _firstnumber < 0 || _secondNumber < 0)
            {
                System.Console.WriteLine("do not enter 0s");
                _firstnumber = 1;
                _secondNumber = 1;

                return _firstnumber / _secondNumber;
            }
            return _firstnumber / _secondNumber;
            }
       // set {_firstnumber = value; _secondNumber = value;}
    }

    
}