namespace Italautomata;

internal class Cappuccino : Kave
{
    private bool tejszinhab;

    public bool Tejszinhab
    {
        get => tejszinhab;
        set => tejszinhab = value;
    }

    public int Ar
    {
        get => ar;
        set => ar = value;
    }

    public int Cukor1
    {
        get => cukor;
        set => cukor = value;
    }

    public Cappuccino(string nev, int ar, int cukor, string tej, bool tejszinhab) : base(nev, ar, cukor, tej) // kávé konstruktorát hívja
    {
        this.tejszinhab = tejszinhab;
    }

    public override string ToString()
    {
        return base.ToString() + (tejszinhab ? ", tejszínhabbal, színes cukorszórással" : ", tejszínhab nélkül");
    }
}