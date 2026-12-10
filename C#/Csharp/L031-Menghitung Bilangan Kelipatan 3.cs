using System;

namespace Code_Practice{
    class L031_Menghitung_Bilangan_Kelipatan_3{
        static void Main(string[] args){

            Console.Clear();

            while (true)
            {
                Console.Write("Masukkan batas angka : ");
                string Input_Batas_Angka = Console.ReadLine()!;
                
                if (int.TryParse(Input_Batas_Angka, out int Batas_Angka))
                {
                    Console.WriteLine("\nBilangan kelipatan 3 :\n");
                    
                    int Jumlah_Kelipatan = 0;

                    for (int i = 0; i <= Batas_Angka; i += 3)
                    {
                        if (i != 0)
                        {
                            Console.WriteLine(i);
                            Jumlah_Kelipatan ++;
                        }
                    }
                    Console.WriteLine($"\nJumlah bilangan kelipatan 3 : {Jumlah_Kelipatan}");
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("[Error] Anda harus memasukkan agka yang valid");
                }
            }

        }
    }
}
