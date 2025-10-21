using System;

namespace GodClassGame
{
    class Program
    {
        static void Main(string[] args)
        {
            GameEntity player = new GameEntity("Hero", 100, true, true);
            GameEntity loader = new GameEntity("Loader", 80, false, false);
            GameEntity zombie = new GameEntity("Zombie", 50, false, true);

            player.Speak();
            player.Move();
            player.Attack(zombie);

            loader.Speak();
            loader.Move();

            zombie.Speak();
            zombie.Move();
            zombie.Attack(player);
        }
    }
}