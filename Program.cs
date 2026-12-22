using System;
using System.Drawing;
using System.Windows.Forms;

public class ServisniNalog
{
    public int BrojNaloga { get; set; }
    public string Uredaj { get; set; }
    public string OpisKvara { get; set; }
}

public interface IIzvoznikNaloga
{
    string Formatiraj(ServisniNalog nalog);
}

public class TekstualniIzvoznik : IIzvoznikNaloga
{
    public string Formatiraj(ServisniNalog nalog)
    {
        return $"Nalog br.: {nalog.BrojNaloga}{Environment.NewLine}" +
               $"Uređaj: {nalog.Uredaj}{Environment.NewLine}" +
               $"Kvar: {nalog.OpisKvara}";
    }
}

public class CsvIzvoznik : IIzvoznikNaloga
{
    public string Formatiraj(ServisniNalog nalog)
    {
        return "BrojNaloga;Uredaj;OpisKvara" + Environment.NewLine +
               $"{nalog.BrojNaloga};{nalog.Uredaj};{nalog.OpisKvara}";
    }
}

public abstract class IzvozNaloga
{
    protected abstract IIzvoznikNaloga StvoriIzvoznik();

    public string Izvezi(ServisniNalog nalog)
    {
        if (nalog == null ||
            nalog.BrojNaloga <= 0 ||
            string.IsNullOrWhiteSpace(nalog.Uredaj) ||
            string.IsNullOrWhiteSpace(nalog.OpisKvara))
        {
            return "Pogreška: broj naloga mora biti pozitivan, a uređaj i opis kvara moraju biti upisani.";
        }

        IIzvoznikNaloga izvoznik = StvoriIzvoznik();
        return izvoznik.Formatiraj(nalog);
    }
}

public class TekstualniIzvozNaloga : IzvozNaloga
{
    protected override IIzvoznikNaloga StvoriIzvoznik()
    {
        return new TekstualniIzvoznik();
    }
}

public class CsvIzvozNaloga : IzvozNaloga
{
    protected override IIzvoznikNaloga StvoriIzvoznik()
    {
        return new CsvIzvoznik();
    }
}

public class NalogForma : Form
{
    private readonly TextBox unosBroja = new TextBox();
    private readonly TextBox unosUredaja = new TextBox();
    private readonly TextBox unosKvara = new TextBox();
    private readonly TextBox unosFormata = new TextBox();
    private readonly TextBox ispisRezultata = new TextBox();
    private readonly Button gumbIzvezi = new Button();

    public NalogForma(ServisniNalog pocetniNalog)
    {
        Text = "Izvoz naloga";
        ClientSize = new Size(430, 330);
        StartPosition = FormStartPosition.CenterScreen;

        KreirajPolje("Broj naloga:", unosBroja, 20);
        KreirajPolje("Uređaj:", unosUredaja, 55);
        KreirajPolje("Opis kvara:", unosKvara, 90);
        KreirajPolje("Format (1 - Tekst, 2 - CSV):", unosFormata, 125);

        gumbIzvezi.Text = "Izvezi";
        gumbIzvezi.SetBounds(165, 160, 100, 30);
        gumbIzvezi.Click += GumbIzvezi_Click;
        Controls.Add(gumbIzvezi);

        ispisRezultata.Multiline = true;
        ispisRezultata.ReadOnly = true;
        ispisRezultata.ScrollBars = ScrollBars.Vertical;
        ispisRezultata.SetBounds(20, 205, 390, 105);
        Controls.Add(ispisRezultata);

        unosBroja.Text = pocetniNalog.BrojNaloga.ToString();
        unosUredaja.Text = pocetniNalog.Uredaj;
        unosKvara.Text = pocetniNalog.OpisKvara;
    }

    private void KreirajPolje(string tekstOznake, TextBox okvir, int pozicijaY)
    {
        Label oznaka = new Label
        {
            Text = tekstOznake,
            Location = new Point(20, pozicijaY + 3),
            AutoSize = true
        };
        Controls.Add(oznaka);

        okvir.SetBounds(165, pozicijaY, 245, 23);
        Controls.Add(okvir);
    }

    private void GumbIzvezi_Click(object sender, EventArgs e)
    {
        IzvozNaloga izvoz;
        string odabir = unosFormata.Text.Trim();

        if (odabir == "1")
        {
            izvoz = new TekstualniIzvozNaloga();
        }
        else if (odabir == "2")
        {
            izvoz = new CsvIzvozNaloga();
        }
        else
        {
            ispisRezultata.Text = "Nepoznat odabir";
            return;
        }

        int.TryParse(unosBroja.Text, out int brojNaloga);

        ServisniNalog nalog = new ServisniNalog
        {
            BrojNaloga = brojNaloga,
            Uredaj = unosUredaja.Text,
            OpisKvara = unosKvara.Text
        };

        ispisRezultata.Text = izvoz.Izvezi(nalog);
    }
}

public static class Program
{
    [STAThread]
    public static void Main()
    {
        ServisniNalog probni = new ServisniNalog
        {
            BrojNaloga = 42,
            Uredaj = "Monitor Samsung",
            OpisKvara = "Treperi pozadinsko osvjetljenje"
        };

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new NalogForma(probni));
    }
}
