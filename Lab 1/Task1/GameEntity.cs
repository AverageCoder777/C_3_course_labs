public class GameEntity
{
    public string Name { get; set; }
    public int Health { get; set; }
    public bool CanTalk { get; set; }
    public bool CanAttack { get; set; }

    public GameEntity(string name, int health, bool canTalk, bool canAttack)
    {
        Name = name;
        Health = health;
        CanTalk = canTalk;
        CanAttack = canAttack;
    }

    public void Move()
    {
        Console.WriteLine($"{Name} is moving.");
    }

    public void Attack(GameEntity enemy)
    {
        if (CanAttack)
        {
            Console.WriteLine($"{Name} attacks {enemy.Name}!");
        }
        else
        {
            Console.WriteLine($"{Name} cannot attack.");
        }
    }

    public void Speak()
    {
        if (CanTalk)
        {
            Console.WriteLine($"{Name} says: Hello!");
        }
        else
        {
            Console.WriteLine($"{Name} cannot talk.");
        }
    }
}

public class Player : GameEntity
{
    public Player(string name) : base(name, 100, true, true) { }
}

public class Loader : GameEntity
{
    public Loader(string name) : base(name, 80, false, false) { }
}

public class Zombie : GameEntity
{
    public Zombie(string name) : base(name, 50, false, true) { }
}