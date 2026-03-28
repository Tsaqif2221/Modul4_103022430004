class KodePaket
{
    private static readonly Dictionary<string, string> data = new Dictionary<string, string>()
    {
        { "Basic" , "P201"},
        { "Standard" , "P202"},
        { "Premium" , "P203"},
        { "Unlimited" , "P204"},
        { "Gaming" , "P205"},
        { "Streaming" , "P206"},
        { "Family" , "P207"},
        { "Business" , "P208"},
        { "Student" , "P209"},
        { "Traveler" , "P210"},
    };
    public string getKodePaket(string paket)
    {
        if(data.TryGetValue(paket, out string kodePaket))
        {
            return kodePaket;
        }
        return "Paket tidak ditemukan";
    }
}

class MainClass
{
    static void Main(String[] args)
    {
        KodePaket KodePaket = new KodePaket();
        string[] daftarPaket = { "Basic", "Standard", "Premium", "Unlimited", "Gaming" , "Streaming",
        "Family", "Business", "Student", "Traveler"};
        Console.WriteLine("nama paket " + " kode paket");
        foreach(string paket in daftarPaket)
        {
            string hasil = KodePaket.getKodePaket(paket);
            Console.WriteLine(paket + " - " + hasil);
        }
    }
}