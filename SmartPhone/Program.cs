ISmartPhone hpWulan = new IPhone(); 

FotoGrafer fotografer = new FotoGrafer();
fotografer.kerja(hpWulan);

hpWulan = new Samsung();
fotografer.kerja(hpWulan);

interface ISmartPhone
{
    public void AmbilFoto();
}

class IPhone : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengakatifkan sensor kamera premium...*cekrek!*");
    }
}

class Samsung : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan fitur Beauty....*cekerek!*");
    }
}

class FotoGrafer
{
    public void kerja(ISmartPhone hp)
    {
        hp.AmbilFoto();
    }
}



