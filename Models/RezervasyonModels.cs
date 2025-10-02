namespace trenapi;

public class Vagon
{
    public string Ad { get; set; } = string.Empty;
    public int Kapasite { get; set; }
    public int DoluKoltukAdet { get; set; }
}

public class Tren
{
    public string Ad { get; set; } = string.Empty;
    public List<Vagon> Vagonlar { get; set; } = new();
}

public class RezervasyonTalep
{
    public Tren Tren { get; set; } = new();
    public int RezervasyonYapilacakKisiSayisi { get; set; }
    public bool KisilerFarkliVagonlaraYerlestirilebilir { get; set; }
}

public class Yerlesim
{
    public string VagonAdi { get; set; } = string.Empty;
    public int KisiSayisi { get; set; }
}

public class RezervasyonSonuc
{
    public bool RezervasyonYapilabilir { get; set; }
    public List<Yerlesim> YerlesimAyrinti { get; set; } = new();
}
