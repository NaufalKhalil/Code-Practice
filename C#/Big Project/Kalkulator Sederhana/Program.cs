using System;
using System.ComponentModel.DataAnnotations;
using System.Configuration.Assemblies;

class Tools
{
    public static double Function_Input_Angka(string Pesan)
    {
        string Pesan_Error = "";
        while (true)
        {
            Console.Write($"{Pesan_Error}{Pesan, -30} : ");
            string Input_Angka = Console.ReadLine()!;

            if (double.TryParse(Input_Angka, out double Angka))
            {
                Console.Clear();
                return Angka;
            }
            Console.Clear();
            Pesan_Error = ("\n[Error] Anda harus memasukkan angka yang valid!\n");
        }
    }
    public static string Function_Input_Operator(string Pesan)
    {
        string Pesan_Error = "";
        while (true)
        {
            Console.Write($"{Pesan_Error}{Pesan, -30} : ");
            string Input_Operator = Console.ReadLine()!;

            switch (Input_Operator)
            {
                case "+" :  Console.Clear(); return Input_Operator;
                case "-" :  Console.Clear(); return Input_Operator;
                case "*" :  Console.Clear(); return Input_Operator;
                case "/" :  Console.Clear(); return Input_Operator;
                case "%" :  Console.Clear(); return Input_Operator;
                case "^" :  Console.Clear(); return Input_Operator;
                default  :  Console.Clear();
                            Pesan_Error = ("[Error] Operator anda tidak valid!\n");
                            break;
            }
        }
    }

    public static double Function_Menghitung(double Angka_Pertama, string Operator, double Angka_Kedua)
    {
        return Operator switch
        {
            "+" => Angka_Pertama + Angka_Kedua,
            "-" => Angka_Pertama - Angka_Kedua,
            "*" => Angka_Pertama * Angka_Kedua,
            "/" => Angka_Pertama / Angka_Kedua,
            "%" => Angka_Pertama % Angka_Kedua,
            "^" => Math.Pow(Angka_Pertama, Angka_Kedua),
            _   => throw new ArgumentException("Operator tidak valid")
        };
    }
}
class Program_Main
{
    static void Main(string[] args)
    {
        string Keluar_Aplikasi = "N";
        while (Keluar_Aplikasi == "N"){
            double Angka_Pertama = Tools.Function_Input_Angka("> Masukkan angka pertama");
            Console.WriteLine($"{"- Angka pertama anda", -30} : {Angka_Pertama}");

            string Operator = Tools.Function_Input_Operator("> Masukkan Operator anda\n( + - * / % ^ )");
            Console.WriteLine($"{"- Angka pertama anda", -30} : {Angka_Pertama}");
            Console.WriteLine($"{"- Operator anda", -30} : {Operator}");

            double Angka_Kedua = Tools.Function_Input_Angka("> Masukkan angka kedua");
            Console.WriteLine($"{"- Angka pertama anda", -30} : {Angka_Pertama}");
            Console.WriteLine($"{"- Operator anda", -30} : {Operator}");
            Console.WriteLine($"{"- Angka kedua anda", -30} : {Angka_Kedua}");

            double Hasil = Tools.Function_Menghitung(Angka_Pertama, Operator, Angka_Kedua);

            Console.WriteLine($"\n> Hasil dari : {Angka_Pertama} {Operator} {Angka_Kedua} = {Hasil}\n");

            while (true){
                Console.Write($"{"> Keluar Aplikasi? [Y/N]", -30} : ");
                Keluar_Aplikasi = Console.ReadLine()!.ToUpper();
                if (Keluar_Aplikasi != "Y" && Keluar_Aplikasi != "N")
                {
                    Console.WriteLine("[Error] Anda harus masukkan perintah yang valid!");
                }
                else
                {
                    Console.Clear();
                    break;
                }
            }
        }
        Console.Write("[Info] Program Selesai!"); //10 soal : 70 menit (boleh tidak berurut) : flowchat, procedure, praktek 70 menit 
    }
}