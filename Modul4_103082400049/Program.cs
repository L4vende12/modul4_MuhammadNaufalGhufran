class Program
{
    static void Main(string[] args)
    {
        KodeBuah kodeBuahObj = new KodeBuah();
        Console.WriteLine("--- Table-Driven: Kode Buah ---");
        Console.WriteLine("Kode Apel: " + kodeBuahObj.getKodeBuah("Apel"));
        Console.WriteLine("Kode Kurma: " + kodeBuahObj.getKodeBuah("Kurma"));
        Console.WriteLine();

        PosisiKarakterGame gameKarakter = new PosisiKarakterGame();
        Console.WriteLine("--- State-Based: Posisi Karakter ---");

        gameKarakter.RequestTransition(PosisiKarakterGame.Trigger.TombolW); 
        gameKarakter.RequestTransition(PosisiKarakterGame.Trigger.TombolX); 
        gameKarakter.RequestTransition(PosisiKarakterGame.Trigger.TombolS); 
    }
}