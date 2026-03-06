namespace Italautomata;

internal class ForroItal
{
    public string Nev
    {
        get => nev;
        set => nev = value ?? throw new ArgumentNullException(nameof(value));
    }

    public int Mennyiseg
    {
        get => ar;
        set => ar = value;
    }

    public int Cukor
    {
        get => cukor;
    }

    public ForroItal(string nev, int ar, int cukor)
    {
        this.nev = nev;
        this.ar = ar;
        this.cukor = cukor;
    }

    private string nev;
    protected int ar; // nem csak ebben az osztályban, hanem a leszármazott osztályokban is
    protected int cukor;

    public void Aremeles(int osszeg)
    {
        this.ar += osszeg;
    }

    public virtual void Aremeles() // többi is lássa
    {
        this.ar = (int)(this.ar + this.ar * 0.1);
    }
    public override string ToString()
    {
        return $"{this.nev}, {this.ar} Ft, {this.cukor} cukorral";
    }
}