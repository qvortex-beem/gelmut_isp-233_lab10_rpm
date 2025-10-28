namespace gelmut_isp_233_lab10_rpm
{
    class zadanie1
    {
        //static void Main(string[] args)
        //{
        //    Car auto = new Car(4, "Volvo", new PetrolMove());
        //    auto.Move();
        //    auto.Movable = new ElectricMove();
        //    auto.Move();
        //    auto.Movable = new GasMove();
        //    auto.Move();
        //    Console.ReadLine();
        //}
    }
    interface IMovable
    { void Move(); }

    class PetrolMove : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Перемещение на бензине");
        }
    }
    class ElectricMove : IMovable
    {
        public void Move() 
        {
            Console.WriteLine("Перемещение на электричестве");
        }
    }

    class GasMove : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Перемещение на газу");
        }
    }

    class Car
    {
        protected int passengers; // кол-во пассажиров
        protected string model; // модель автомобиля

        public Car(int num, string model, IMovable mov)
        {
            this.passengers = num;
            this.model = model;
            Movable = mov;
        }
        public IMovable Movable { private get; set; }
        public void Move()
        {
            Movable.Move();
        }

    }
}
