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

public class MesinKopi
{
    private enum State
    {
        OFF,
        STANDBY,
        BREWING,
        MAINTENANCE
    }
    private State currentState;
    public MesinKopi()
    {
        currentState = State.OFF;
    }
    private void TransitionTo(State newState, string actionName)
    {
        if (isValidTransition(currentState, newState))
        {
            Console.WriteLine("Mesin " + currentState + " berubah menjadi " + newState);
            currentState = newState;
        }
        else
        {
            Console.WriteLine("Perubahan state tidak valid");
        }
    }

    private bool isValidTransition(State from, State to)
    {
        return (from == State.OFF && to == State.STANDBY) || (from == State.STANDBY && to == State.BREWING) ||
            (from == State.BREWING && to == State.STANDBY) || (from == State.STANDBY && to == State.MAINTENANCE) ||
            (from == State.MAINTENANCE && to == State.STANDBY) || (from == State.STANDBY && to == State.OFF);
    }
    public void TurnOn()
    {
        TransitionTo(State.STANDBY, "TurnOn");
    }
    public void startBrewing()
    {
        TransitionTo(State.BREWING, "StartBrewing");
    }
    public void FinishBrewing()
    {
        TransitionTo(State.STANDBY, "FinishBrewing");
    }
    public void EnterMaintenance()
    {
        TransitionTo(State.MAINTENANCE, "EnterMaintenance");
    }
    public void FinishMaintenance()
    {
        TransitionTo(State.STANDBY, "FinishMaintenance");
    }
    public void TurnOFF()
    {
        TransitionTo(State.OFF, "TurnOFF");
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

        Console.WriteLine();

        MesinKopi mesin = new MesinKopi();
        mesin.TurnOn();
        mesin.startBrewing();
        mesin.FinishBrewing();
        mesin.EnterMaintenance();
        mesin.FinishMaintenance();
        mesin.TurnOFF();
    }
}