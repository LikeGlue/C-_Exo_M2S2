using static System.Net.Mime.MediaTypeNames;

Wizard wizard = new Wizard("Gandalf", 80);
Console.WriteLine(wizard);

Fighter fighter = new Fighter("Madmartigan", 150);
Console.WriteLine(fighter); 

Archer archer = new Archer("Robin Hood", 100);
Console.WriteLine(archer);

Console.WriteLine("\n");
Console.WriteLine("##################################");
Console.WriteLine("\n");

fighter.Attack(wizard,20);
Console.WriteLine("----------------------------------");
wizard.SpecialAttack("Fireball", fighter, 100);
Console.WriteLine("----------------------------------");
fighter.SpecialAttack("Cleave", wizard, 60);
fighter.SpecialAttack("Cleave", wizard, 60);

Console.WriteLine("\n");
Console.WriteLine("##################################");
Console.WriteLine("\n");

archer.Attack(fighter, 10);
Console.WriteLine("----------------------------------");
fighter.Attack(archer, 20);
Console.WriteLine("----------------------------------");
archer.SpecialAttack("Bull's eye", fighter, 60);
Console.Read();

class Character
{
    public string name { get; private set; }
    public int health { get; private set; }
    public Character(string name, int health)
    {
        this.name = name;
        this.health = health;
    }
    public override string ToString()
    {
        return $"{name} has {health} health points";
    }
    public void Attack(Character target, int damage)
    {
        Console.WriteLine($"{name} attacks {target.name}!");
        target.TakeDamage(target, damage);
        Console.WriteLine($"{target.name} takes {damage} damages and has {target.health} health left.");
        if (target.health <= 0)
        {
            Console.WriteLine($"{target.name} is dead");
        }
    }
    public void TakeDamage(Character target, int damage)
    {
        health -= damage;
        if (health < 0)
        {
            health = 0;
        }
    }
}
class Wizard : Character
{   
    public int mana { get; private set; }
    public string sAttack { get; private set; }
    public Wizard(string name, int health) : base(name, health)
    {
        this.mana = 100;
        this.sAttack = "Fireball";
    }

    public override string ToString()
    {
        return base.ToString() + $" and {mana} mana points.";
    }

    public void SpecialAttack(string sAttack, Character target, int damage)
    {
        this.sAttack = sAttack;
        if (mana >= 30)
        {
            mana -= 20;
            Console.WriteLine($"{name} activates {sAttack}");
            Console.WriteLine($"Il reste {mana} mana.");
            target.TakeDamage(target, damage);
            Console.WriteLine($"{target.name} takes {damage} damages and has {target.health} health left.");
            if (target.health <= 0)
            {
                Console.WriteLine($"{target.name} is dead");
            }
        }
        else
        {
            Console.WriteLine($"Il ne reste plus de mana pour lancer {sAttack}");
        }
    }
}

class Fighter : Character
{
    public int strength { get; private set; }
    public string sAttack { get; private set; }
    public Fighter(string name, int health) : base(name, health)
    {
        this.strength = 100;
    }

    public override string ToString()
    {
        return base.ToString() + $" and {strength} strength points.";
    }

    public void SpecialAttack(string sAttack, Character target, int damage)
    { 
        this.sAttack = sAttack;
        if (target.health > 0)
        { 
            Console.WriteLine($"{name} makes a {sAttack}");
            target.TakeDamage(target, damage);
            Console.WriteLine($"{target.name} takes {damage} damages and has {target.health} health left.");
        }
        else 
        {
            Console.WriteLine($"{target.name} is dead");
        }
    }
}

class Archer : Character
{
    public int dexterity { get; private set; }
    public string sAttack { get; private set; }
    public int arrows { get; private set; }

    public Archer(string name, int health) : base(name, health)
    {
        this.dexterity = 80;
        this.arrows = 3;
    }

    public override string ToString()
    {
        return base.ToString() + $" and {dexterity} dexterity points.";
    }

    public void SpecialAttack(string sAttack, Character target, int damage)
    {
        this.sAttack = sAttack;

        if (arrows >= 0)
        {
            
            Console.WriteLine($"{name} activates {sAttack}");
            target.TakeDamage(target, damage);
            Console.WriteLine($"{target.name} takes {damage} damages and has {target.health} health left.");
            if (target.health <= 0)
            {
                Console.WriteLine($"{target.name} is dead");
            }
        }
        else
        {
            Console.WriteLine($"No more arrows in quiver");
        }
    }
}