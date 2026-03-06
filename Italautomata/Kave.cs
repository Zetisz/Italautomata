namespace Italautomata;

internal class Kave : ForroItal
{
    private string tej;

    public string Tej
    {
        get => tej;
        set => tej = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Kave(string nev, int ar, int cukor, string tej) : base(nev, ar, cukor)
    {
        this.tej = tej;
    }
    
    public override void Aremeles()
    {
        this.ar = (int)(this.ar + this.ar * 0.20);
    }
    
    public override string ToString()
    {
        return $"{base.ToString()}, {this.tej}";
    }
}