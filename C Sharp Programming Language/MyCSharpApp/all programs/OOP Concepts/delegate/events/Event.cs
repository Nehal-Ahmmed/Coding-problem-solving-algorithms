class Event
{
    //Step 1: The Publisher class(Switch)
    class Switch
    {
        //declaring event : works like a delegate
        public event Action Clicker;

        //invoking method: that will call the all listener(subscriber).
        public void OnClick()
        {
            Console.WriteLine("Switch Pressed. Now light state will change and buzzer will ring");

            //invoke (notify all of the subscriber that switch is clicked)
            //here , subscriber => all the methods whose reference is stored at the delegate
            Clicker?.Invoke();
        }
    }

    //step 2: Create Multiple Subscribers classes (Light , Buzzer)
    class Light
    {
        private bool _isOn = false;

        //method of work
        public void OnReactionToClick()
        {
            _isOn = !_isOn;
            string state = _isOn ? "ON" : "OFF";
            Console.WriteLine($"Light is {state}");
        }
    }
    class Buzzer
    {
        //method of work
        public void OnReactionToClick()
        {
            Console.WriteLine("Ting tong");
        }
    }
    public static void eVent()
    {
        // Create the publisher (the switch)
        Switch HallRoomSwitch = new Switch();

        // Create multiple subscribers
        Light lightKitchenRoom = new Light();
        Light LightHallRoom = new Light();
        Buzzer buzzer = new Buzzer();

        // Subscribe(binding) ALL of them to the same event!
        HallRoomSwitch.Clicker += lightKitchenRoom.OnReactionToClick;
        HallRoomSwitch.Clicker += LightHallRoom.OnReactionToClick;
        HallRoomSwitch.Clicker += buzzer.OnReactionToClick;

        //now flip the switch
        HallRoomSwitch.OnClick();

        //again flip the switch
        HallRoomSwitch.OnClick();

    }
}