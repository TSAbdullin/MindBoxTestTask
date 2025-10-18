public abstract class Character
{
    public int Power { get; set; } // поле сила 
    public int Magic { get; set; } // поле магия
    public int Health { get; protected set; } // поле здоровье

    public void TakeDamage(int damage) // метод для отнимания здоровья 
    {
        Health = Math.Max(0, Health - damage);
    }
}

public class Warrior : Character 
{
    public Warrior()
    {
        Power = 5;
        Magic = 0;
        Health = 100;
    }
}

public class Wizard : Character
{
    public Wizard()
    {
        Power = 1;
        Magic = 2;
        Health = 50;
    }
}

public abstract class Weapon
{
    public abstract int CalculateDamage(Character attacker); // метод для подсчета урона оружия с учетом персонажа, который будет его использовать
}

public class Sword : Weapon
{
    public override int CalculateDamage(Character attacker)
    {
        return attacker.Power * 3;
    }
}

public class MagicStaff : Weapon
{
    public override int CalculateDamage(Character attacker)
    {
        return attacker.Magic * 2 + 2;
    }
}

public class FoolRod : Weapon
{
    private static Random _random = new Random();

    public override int CalculateDamage(Character attacker)
    {
        if (attacker is Wizard)
        {
            if (_random.Next(0, 2) == 1)
            {
                int temp = attacker.Power;
                attacker.Power = attacker.Magic;
                attacker.Magic = temp;
            }
        }

        return _random.Next(0, 11);
    }
}

public class GameEngine
{
    public void InflictDamage(Character attacker, Character target, Weapon weapon)
    {
        if (attacker == null || target == null || weapon == null)
            throw new ArgumentNullException("Атакующий персонаж/цель/оружие не задано");

        if (target.Health <= 0)
        {
            Console.WriteLine("Противник уже повержен!");
            return;
        }

        int damage = weapon.CalculateDamage(attacker);
        target.TakeDamage(damage);

        Console.WriteLine($"{attacker.GetType().Name} наносит {damage} урона, с помощью {weapon.GetType().Name}. У цели осталось здоровья: {target.Health}");
    }
}

public class Program
{
    public static void Main()
    {
        var engine = new GameEngine();

        var warrior = new Warrior();
        var wizard = new Wizard();

        var sword = new Sword();
        var staff = new MagicStaff();
        var rod = new FoolRod();

        engine.InflictDamage(warrior, wizard, sword);
        engine.InflictDamage(wizard, warrior, staff);
        engine.InflictDamage(wizard, warrior, rod);
    }
}