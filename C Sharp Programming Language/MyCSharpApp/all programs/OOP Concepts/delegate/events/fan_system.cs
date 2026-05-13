using System;

class Fan_system
{
    class Switch
    {
        //event
        public event Action Clicker;
        //invoking function
        public void onClick()
        {
            Clicker?.Invoke();
        }
    }


    public static bool _kitchenFanState = false;
    public static bool _drawingFanState = false;
    public static bool _WashFanState = false;
    public static void kitchenFan()
    {
        _kitchenFanState = !_kitchenFanState;
        Console.WriteLine($"Kitchen fan is {(_kitchenFanState ? "ON" : "Off")}");
    }
    public static void _drawingFan()
    {
        _drawingFanState = !_drawingFanState;
        Console.WriteLine($"Kitchen fan is {(_drawingFanState ? "ON" : "Off")}");
    }
    public static void WashFan()
    {
        _WashFanState = !_WashFanState;
        Console.WriteLine($"Kitchen fan is {(_WashFanState ? "ON" : "Off")}");
    }

    public static void main()
    {
        Switch flip = new Switch();

        flip.Clicker += kitchenFan;
        flip.Clicker += WashFan;
        flip.Clicker += _drawingFan;

        flip.onClick();

        flip.onClick();
    }
}