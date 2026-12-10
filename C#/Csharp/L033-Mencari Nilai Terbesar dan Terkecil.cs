using System;

namespace Code_Practice{
    class L033_Mencari_Nilai_Terbesar_dan_Terkecil{
        static void Main(string[] args){
            
            Console.Clear();
            while (true)
            {
                Console.Write("Masukkan jumlah angka : ");
                string Input_Jumlah_angka = Console.ReadLine()!;

                if (int.TryParse(Input_Jumlah_angka, out int Jumlah_Angka) && Jumlah_Angka > 0)
                { 
                    int Angka = 0;
                    int Angka_Terbesar = 0;
                    int Angka_Terkecil = 0;

                    for (int i = 1; i <= Jumlah_Angka; i++)
                    {
                        while (true)
                        {
                            Console.Write($"Masukkan Angka ke-{i} : ");
                            string Input_Angka = Console.ReadLine()!;

                            if (int.TryParse(Input_Angka, out Angka))
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("[Error] Anda harus memasukkan angka yang valid!");
                            }
                        }
                        
                        if (i == 1)
                        {
                            Angka_Terbesar = Angka;
                            Angka_Terkecil = Angka;
                        }
                        else
                        {
                            if (Angka_Terbesar < Angka)
                            {
                                Angka_Terbesar = Angka;
                            }
                            if (Angka_Terkecil > Angka)
                            {
                                Angka_Terkecil = Angka;
                            }
                        }
                    }
                    Console.WriteLine($"\nNilai terbesar = {Angka_Terbesar}");
                    Console.WriteLine($"Nilai terkecil = {Angka_Terkecil}\n");
                    
                    break;
                }
                else
                {
                    Console.Clear();

                    Console.WriteLine("[Error] Anda harus memasukkan angka yang valid!");
                }
            }
            Console.WriteLine("[Info] Program Selesai!");
        }
    }
}
