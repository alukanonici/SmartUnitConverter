string pilihan, ulang;
decimal hasil;

decimal KonversiSuhu(decimal celcius)
{
    return 1.8m * celcius + 32;
}

decimal K_Jarak(decimal km)
{
    return km * 0.62m;
}

decimal K_MataUang(decimal idr, decimal rate = 16000)
{
    return idr / rate;
}

while (true)
{
    Console.Clear();

    Console.WriteLine("Smart Unit Converter");
    Console.WriteLine("\n[1] Konversi Celcius To Fahrenheit");
    Console.WriteLine("[2] Konversi Kilometer - Miles");
    Console.WriteLine("[3] Konversi IDR To USD");
    Console.WriteLine("[4] Exit");
    Console.Write("\nPilih Nomor: ");
    pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Masukkan Suhu Celcius: ");
        decimal celcius = decimal.Parse(Console.ReadLine());

        hasil = KonversiSuhu(celcius);
        Console.WriteLine($"Hasil: {hasil} F");
    }
    else if (pilihan == "2")
    {
        Console.Write("Masukkan Kilometer: ");
        decimal km = decimal.Parse(Console.ReadLine());

        hasil = K_Jarak(km);
        Console.WriteLine($"Hasil: {hasil} Miles");
    }
    else if (pilihan == "3")
    {
        Console.Write("Masukkan IDR: ");
        decimal idr = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Nilai rate saat ini RP 16000. Tekan 'Y + Enter' jika ingin mengubah rate: ");
        pilihan = Console.ReadLine();
        if (pilihan.ToUpper() == "Y")
        {
            Console.Write("Rate yang diinginkan: Rp ");
            decimal rate = decimal.Parse(Console.ReadLine());

            hasil = K_MataUang(idr, rate);
        }
        else
        {
            hasil = K_MataUang(idr);
        }


        hasil = K_MataUang(idr);
        Console.WriteLine($"Hasil: {hasil} USD");
    }
    else if (pilihan == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Pilihan Tidak Valid");
    }
    Console.WriteLine("\nTekan tombol 'Enter' untuk melanjutkan");
    Console.ReadLine();
}