namespace Italautomata;

internal class Tea : ForroItal
{
    private bool citrommal;

    public bool Citrommal
    {
        get => citrommal;
        set => citrommal = value;
    }

    public Tea(string nev, int ar, int cukor, bool citrommal) : base(nev, ar, cukor) // meghívom az ősosztály konstruktorát, és átadom neki az adattagjait
    {
        this.citrommal = citrommal;
    }

    public override void Aremeles()
    {
        this.ar = (int)(this.ar + this.ar * 0.15);
    }

    public override string ToString()
    {
        return base.ToString() + (this.citrommal ? ", citrommal" : ", citrom nélkül");
    }
}