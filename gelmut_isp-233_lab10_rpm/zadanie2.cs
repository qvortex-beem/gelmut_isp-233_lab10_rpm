namespace gelmut_isp_233_lab10_rpm
{
    class zadanie2
    {
        static void Main(string[] args)
        {
            character[] arr = [
                new character("орк", new Peshcom()),
                new character("тролль", new Peshcom()),
                new character("пегас", new Polet_Hodba()),
                new character("эльф", new Cheater()),
                new character("вампир", new Polet_Hodba()),
                new character("гарпия", new Polet())];

            foreach (character c in arr) 
            {
                Console.WriteLine(c.type);
                c.Move();
                Console.WriteLine("----------");
            }
           
        }

        interface IMovable { void Move(); }

        class Peshcom : IMovable
        {
            public void Move()
            {
                Console.WriteLine("иду пешком, что делать, если магии не знаю, а природа обделила (((");
            }
        }

        class Polet : IMovable
        {
            public void Move()
            {
                Console.WriteLine("расправляю крылья и лечу");
            }
        }

        class Polet_Hodba : IMovable
        {
            public void Move() 
            {
                Console.WriteLine("Могу и пойти и полететь, повезло повезло");
            }
        }

        class Cheater : IMovable
        {
            public void Move()
            {
                Console.WriteLine("Кастую телекинез для полета хехехе");
            }
        }

        class character
        {
            public string type { get; set; }
            public IMovable movable { get; set; }
            public character(String type, IMovable move)
            {
                this.type = type;
                this.movable = move;
            }
            public void Move()
            {
                movable.Move();
            }
        }
    }
}
