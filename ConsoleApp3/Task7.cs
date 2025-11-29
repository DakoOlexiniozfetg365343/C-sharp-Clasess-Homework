public static class Task7
{
    public static void Run()
    {
        Tank tank1 = new Tank(100);
        Tank tank2 = new Tank(200, "Steel");
        Tank tank3 = new Tank(50, "Plastic", State.Empty);

        tank1.Fill(50);
        tank2.Fill(250);
        tank3.Fill(25);

        tank1.Empty(10);
        tank2.Empty(300);
        tank3.Empty(5);

        Console.WriteLine("Tank1: Volume={0}, CurrentAmount={1}, State={2}, Material={3}",
            tank1.Volume, tank1.CurrentAmount, tank1.CurrentState, tank1.Material);
        Console.WriteLine("Tank2: Volume={0}, CurrentAmount={1}, State={2}, Material={3}",
            tank2.Volume, tank2.CurrentAmount, tank2.CurrentState, tank2.Material);
        Console.WriteLine("Tank3: Volume={0}, CurrentAmount={1}, State={2}, Material={3}",
            tank3.Volume, tank3.CurrentAmount, tank3.CurrentState, tank3.Material);
    }

    public enum State
    {
        Empty,
        Full,
        None,
    }

    public class Tank
    {
        private double _volume;
        private double _currentAmount;
        
        public double Volume{
            get => _volume;

            set
            {
                if(value > 0) _volume = value;
                else Console.WriteLine("Volume must be greater than zero!");
            }
            
        }

        public double CurrentAmount
        {
            get => _currentAmount;

            private set
            {
                if(value < 0) _currentAmount = 0;
                if(value > Volume) _currentAmount = Volume;
                else _currentAmount = value;
            }
        }
        public string Material{get;set;}
        public State CurrentState{get;set;}
        
        
        public Tank(){}

        public Tank(double volume)
        {
            Volume = volume;
            CurrentState = State.None;
            Material = "No Material";
        }

        public Tank(double volume, string material)
        {
            Volume = volume;
            Material = material;
            CurrentState = State.None;
        }

        public Tank(double volume, string material, State state)
        {
            Volume = volume;
            Material = material;
            CurrentState = state;
        }

        public void Fill(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Amount must be positive!");
                return;
            }

            if (CurrentAmount + amount > Volume)
            {
                Console.WriteLine($"Cannot fill {amount}, only {Volume - CurrentAmount} units left.");
                CurrentAmount = Volume;
            }
            else
            {
                CurrentAmount += amount;
            }

            CurrentState = (CurrentAmount == Volume) ? State.Full : State.None;
        }

        public void Empty(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Amount must be positive!");
                return;
            }

            if (CurrentAmount - amount < 0)
            {
                Console.WriteLine($"Cannot remove {amount}, only {CurrentAmount} units left.");
                CurrentAmount = 0;
            }
            else
            {
                CurrentAmount -= amount;
            }

            CurrentState = (CurrentAmount == 0) ? State.Empty : State.None;
        }
        
    }
}