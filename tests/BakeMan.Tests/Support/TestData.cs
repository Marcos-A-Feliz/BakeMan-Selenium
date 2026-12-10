namespace BakeMan.Tests.Support;

public static class TestData
{
    public static string Today => DateTime.Today.ToString("yyyy-MM-dd");
    public static string Stamp() => DateTime.Now.ToString("HHmmssfff");
    public static string Unique(string prefix) => $"{prefix} {Stamp()}";
    // Nombre de exactamente 'length' caracteres, con sufijo unico al inicio.
    public static string OfLength(string prefix, int length, char fill = 'a')
        => (prefix + " " + Stamp()).PadRight(length, fill);
}
