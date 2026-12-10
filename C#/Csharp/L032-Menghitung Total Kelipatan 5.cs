using System;

namespace Code_Practice{
    class L032_Menghitung_Total_Kelipatan_5{
        static void Main(string[] args){

            Console.Clear();

            while (true)
            {
                Console.Write("Masukkan batas angka : ");
                string Input_Batas_Angka = Console.ReadLine()!;
                
                if (int.TryParse(Input_Batas_Angka, out int Batas_Angka) && Batas_Angka > 0)
                {
                    while (true){
                    
                        Console.Write("Masukkan Angka kelipatan : ");
                        string Input_Kelipatan = Console.ReadLine()!;

                        if (int.TryParse(Input_Kelipatan, out int Kelipatan) && Kelipatan <= Batas_Angka && Kelipatan > 0)
                        {
                            Console.WriteLine($"\nBilangan kelipatan {Kelipatan} dengan batas kelipatan {Batas_Angka} :\n");
                    
                            int Jumlah_Kelipatan = 0;
                            int Total_Kelipatan = 0;

                            for (int i = 0; i <= Batas_Angka; i += Kelipatan)
                            {
                                if (i != 0)
                                {
                                    Console.WriteLine(i);
                                    Jumlah_Kelipatan ++;
                                    Total_Kelipatan += i;
                                }
                            }
                            Console.WriteLine($"\nJumlah bilangan kelipatan {Kelipatan} : {Jumlah_Kelipatan}");
                            Console.WriteLine($"Total bilangan kelipatan {Kelipatan} : {Total_Kelipatan}");
                            break;        
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine($"- Batas angka kelipatan anda : [{Batas_Angka}]");
                            Console.WriteLine("[Error] Anda harus memasukkan agka yang valid");
                        }
                    }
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
