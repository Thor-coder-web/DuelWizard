Console.WriteLine("Nama: Muhammad Thariq Hakim");


Wizard wizardA = new Wizard("Mak Lampir", 5);
Wizard wizardB = new Wizard("Nirmala", 10);

Console.WriteLine("Permainan dimulai....\n");
Console.WriteLine("Statistik Awal");
wizardA.showstats();
wizardB.showstats();

wizardA.attack(wizardB);
wizardB.attack(wizardA);
wizardA.attack(wizardB);

Console.WriteLine("Permainan selesai...\n");
Console.WriteLine("Statistik Akhir");
wizardA.showstats();
wizardB.showstats();

public class Wizard
{
    public string Name;
    public int Energy;
    public int Damage;

    public Wizard (string name, int damage )
    {
        Name = name;
        Energy = 100;
        Damage = damage;
    }

    public void showstats()
    {
        Console.WriteLine($"name: {Name}");
        Console.WriteLine($"energy: {Energy}\n");
    }

    public void attack(Wizard enemyobj)
    {
        enemyobj.Energy -= Damage;
    }
}
