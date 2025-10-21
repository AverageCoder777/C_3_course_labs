using System;

public abstract class GameEntity
{
}

public abstract class Character : GameEntity
{
    public int Health { get; protected set; }

    public virtual string Name => GetType().Name;

    protected Character(int health)
    {
        Health = health;
    }

    public virtual void Move()
    {
        Console.WriteLine($"{Name} is moving.");
    }

    protected void DoAttack(Character attacker, Character enemy)
    {
        Console.WriteLine($"{attacker.Name} attacks {enemy.Name}!");
    }
}

public abstract class TalkableCharacter : Character
{
    private readonly string _name;

    public override string Name => _name;

    protected TalkableCharacter(string name, int health) : base(health)
    {
        _name = name;
    }

    public virtual void Speak()
    {
        Console.WriteLine($"{Name} says: Hello!");
    }
}

public abstract class AttackingCharacter : Character
{
    protected AttackingCharacter(int health) : base(health) { }

    public virtual void Attack(Character enemy)
    {
        DoAttack(this, enemy);
    }
}

// Player должен и говорить, и атаковать.
// Нельзя унаследоваться одновременно от TalkableCharacter и AttackingCharacter в C#,
// поэтому выбираем TalkableCharacter и переиспользуем DoAttack для реализации Attack.
public class Player : TalkableCharacter
{
    public Player(string name) : base(name, 100) { }

    public void Attack(Character enemy)
    {
        // использует защищённый DoAttack из Character (наследуется через TalkableCharacter, так как DoAttack стоит protected)
        DoAttack(this, enemy);
    }
}

// Loader говорит, но не атакует
public class Loader : TalkableCharacter
{
    public Loader(string name) : base(name, 80) { }
}

// Zombie атакует, но не говорит
public class Zombie : AttackingCharacter
{
    // Для зомби имя будет по умолчанию GetType().Name (т.к. он не Talkable)
    public Zombie() : base(50) { }
}