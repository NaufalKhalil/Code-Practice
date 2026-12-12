using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemPenjualanBarang
{
    // =====================================================================
    // MODEL DATA
    // =====================================================================
    class Pembeli
    {
        public string IdPembeli { get; set; } = string.Empty;
        public string NamaPembeli { get; set; } = string.Empty;
        public string NoTelepon { get; set; } = string.Empty;
        public string Alamat { get; set; } = string.Empty;
    }

    class Penjualan
    {
        public string NoFaktur { get; set; } = string.Empty;
        public string IdPembeli { get; set; } = string.Empty;
        public string NamaPembeli { get; set; } = string.Empty;
        public string KodeBarang { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public int JumlahBeli { get; set; }
        public double HargaSatuan { get; set; }
        public double Diskon { get; set; }
        public double TotalBayar { get; set; }
    }

    // =====================================================================
    // PROGRAM UTAMA
    // =====================================================================
    class Program
    {
        // Konstanta garis pemisah tampilan
        private static readonly string GarisDouble = new string('=', 65);
        private static readonly string GarisSingle = new string('-', 65);

        // Penyimpanan data sementara selama aplikasi berjalan
        static List<Pembeli> daftarPembeli = new List<Pembeli>();
        static List<Penjualan> daftarPenjualan = new List<Penjualan>();

        static void Main(string[] args)
        {
            Console.Title = "Sistem Informasi Penjualan Barang";

            // Login (perulangan WHILE + percabangan IF-ELSE)
            if (!FungsiLogin())
            {
                Console.WriteLine("\n[AKSES DITOLAK] Anda gagal login sebanyak 3 kali. Program ditutup.");
                return;
            }

            // Menu utama (perulangan DO-WHILE + SWITCH-CASE)
            ProsedurMenuUtama();
        }

        // =================================================================
        // PROSEDUR PEMBANTU: Header & Jeda Layar
        // =================================================================
        static void ProsedurTampilHeader(string judulHalaman)
        {
            Console.Clear();
            Console.WriteLine(GarisDouble);
            Console.WriteLine($" {judulHalaman}");
            Console.WriteLine(GarisDouble);
        }

        static void ProsedurJedaLayar()
        {
            Console.Write("\nTekan tombol [ENTER] untuk melanjutkan...");
            Console.ReadLine();
        }

        // =================================================================
        // LOGIN (Perulangan WHILE & Percabangan IF-ELSE)
        // =================================================================
        static bool FungsiLogin()
        {
            const int batasPercobaan = 3;
            int percobaan = 0;
            bool berhasilLogin = false;

            while (percobaan < batasPercobaan && !berhasilLogin)
            {
                ProsedurTampilHeader("LOGIN SISTEM INFORMASI PENJUALAN BARANG");
                Console.WriteLine($"Percobaan Login ke-{percobaan + 1} dari {batasPercobaan}");
                Console.WriteLine("(Akun Default -> Username: kasir | Password: 123)\n");

                Console.Write("Username : ");
                string username = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Password : ");
                string password = Console.ReadLine()?.Trim() ?? "";

                if (username == "kasir" && password == "123")
                {
                    Console.WriteLine("\n[SUKSES] Login berhasil! Selamat bertugas.");
                    berhasilLogin = true;
                    ProsedurJedaLayar();
                }
                else
                {
                    percobaan++;
                    Console.WriteLine($"\n[GAGAL] Username atau Password salah! Sisa percobaan: {batasPercobaan - percobaan}");

                    if (percobaan < batasPercobaan)
                    {
                        ProsedurJedaLayar();
                    }
                }
            }

            return berhasilLogin;
        }

        // =================================================================
        // MENU UTAMA (Perulangan DO-WHILE & SWITCH-CASE)
        // =================================================================
        static void ProsedurMenuUtama()
        {
            int pilihanMenu;

            do
            {
                ProsedurTampilHeader("MENU UTAMA - SISTEM INFORMASI PENJUALAN BARANG");
                Console.WriteLine("1. Input Data Pembeli");
                Console.WriteLine("2. Input Data Penjualan (3 Transaksi Barang oleh Pembeli)");
                Console.WriteLine("3. Laporan Data Pembeli & Rekap Penjualan Barang");
                Console.WriteLine("0. Keluar dari Aplikasi");
                Console.WriteLine(GarisDouble);
                Console.Write("Masukkan Pilihan Menu [0-3] : ");

                if (!int.TryParse(Console.ReadLine(), out pilihanMenu))
                {
                    pilihanMenu = -1;
                }

                switch (pilihanMenu)
                {
                    case 1:
                        ProsedurInputDataPembeli();
                        break;
                    case 2:
                        ProsedurInputDataPenjualan();
                        break;
                    case 3:
                        ProsedurTampilkanLaporan();
                        break;
                    case 0:
                        Console.WriteLine("\nTerima kasih telah menggunakan Sistem Informasi Penjualan Barang.");
                        break;
                    default:
                        Console.WriteLine("\n[!] Pilihan tidak valid! Silakan masukkan angka 0 sampai 3.");
                        ProsedurJedaLayar();
                        break;
                }
            } while (pilihanMenu != 0);
        }

        // =================================================================
        // INPUT DATA PEMBELI (Percabangan IF-ELSE)
        // =================================================================
        static void ProsedurInputDataPembeli()
        {
            ProsedurTampilHeader("INPUT DATA PEMBELI");

            Console.Write("Masukkan ID Pembeli (Contoh: P01) : ");
            string id = Console.ReadLine()?.Trim().ToUpper() ?? "";

            Console.Write("Masukkan Nama Lengkap Pembeli     : ");
            string nama = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Masukkan Nomor Telepon            : ");
            string telp = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Masukkan Alamat Pembeli           : ");
            string alamat = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(nama))
            {
                Console.WriteLine("\n[!] ID Pembeli dan Nama Pembeli wajib diisi!");
            }
            else if (daftarPembeli.Any(p => p.IdPembeli == id))
            {
                Console.WriteLine($"\n[!] ID Pembeli '{id}' sudah terdaftar! Gunakan ID lain.");
            }
            else
            {
                daftarPembeli.Add(new Pembeli
                {
                    IdPembeli = id,
                    NamaPembeli = nama,
                    NoTelepon = telp,
                    Alamat = alamat
                });
                Console.WriteLine($"\n[SUKSES] Data pembeli '{nama}' ({id}) berhasil disimpan!");
            }

            ProsedurJedaLayar();
        }

        // =================================================================
        // PROSEDUR PEMBANTU: Katalog Barang
        // =================================================================
        static void ProsedurTampilKatalog()
        {
            Console.WriteLine(GarisSingle);
            Console.WriteLine("Daftar Katalog Barang Toko:");
            Console.WriteLine("  [BRG01] Laptop Asus Vivobook 14  - Rp 7.500.000");
            Console.WriteLine("  [BRG02] Monitor LED 24 Inch      - Rp 1.850.000");
            Console.WriteLine("  [BRG03] Keyboard Mechanical RGB  - Rp 650.000");
            Console.WriteLine("  [BRG04] Mouse Wireless Silent    - Rp 250.000");
            Console.WriteLine("  [BRG05] Flashdisk USB 64GB       - Rp 120.000");
            Console.WriteLine(GarisSingle);
        }

        // =================================================================
        // INPUT DATA PENJUALAN (Perulangan FOR, SWITCH-CASE & IF-ELSE)
        // =================================================================
        static void ProsedurInputDataPenjualan()
        {
            ProsedurTampilHeader("INPUT DATA PENJUALAN (3 DATA BARANG OLEH PEMBELI)");

            if (daftarPembeli.Count == 0)
            {
                Console.WriteLine("[!] Belum ada data pembeli yang terdaftar.");
                Console.WriteLine("    Silakan pilih Menu 1 untuk menginput data pembeli terlebih dahulu.");
                ProsedurJedaLayar();
                return;
            }

            Console.WriteLine("Daftar Pembeli Terdaftar:");
            for (int i = 0; i < daftarPembeli.Count; i++)
            {
                var p = daftarPembeli[i];
                Console.WriteLine($"  {i + 1}. [{p.IdPembeli}] {p.NamaPembeli} - Telp: {p.NoTelepon}");
            }

            Console.Write("\nMasukkan ID Pembeli yang bertransaksi : ");
            string cariId = Console.ReadLine()?.Trim().ToUpper() ?? "";

            Pembeli? pembeliAktif = daftarPembeli.FirstOrDefault(p => p.IdPembeli == cariId);

            if (pembeliAktif == null)
            {
                Console.WriteLine("\n[!] ID Pembeli tidak ditemukan dalam sistem!");
                ProsedurJedaLayar();
                return;
            }

            Console.WriteLine($"\nPembeli Dipilih : {pembeliAktif.NamaPembeli} ({pembeliAktif.IdPembeli})");
            ProsedurTampilKatalog();

            // Perulangan FOR: tepat 3 data penjualan
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\n>>> Input Data Penjualan Barang ke-{i} dari 3 <<<");
                Console.Write("Masukkan Kode Barang [BRG01 - BRG05] : ");
                string kodeBarang = Console.ReadLine()?.Trim().ToUpper() ?? "";

                string namaBarang;
                double hargaSatuan;

                // SWITCH-CASE: menentukan nama barang & harga satuan
                switch (kodeBarang)
                {
                    case "BRG01":
                        namaBarang = "Laptop Asus Vivobook 14";
                        hargaSatuan = 7500000;
                        break;
                    case "BRG02":
                        namaBarang = "Monitor LED 24 Inch";
                        hargaSatuan = 1850000;
                        break;
                    case "BRG03":
                        namaBarang = "Keyboard Mechanical RGB";
                        hargaSatuan = 650000;
                        break;
                    case "BRG04":
                        namaBarang = "Mouse Wireless Silent";
                        hargaSatuan = 250000;
                        break;
                    case "BRG05":
                        namaBarang = "Flashdisk USB 64GB";
                        hargaSatuan = 120000;
                        break;
                    default:
                        kodeBarang = "BRG00";
                        namaBarang = "Aksesoris Komputer Umum";
                        hargaSatuan = 100000;
                        Console.WriteLine("  (Kode tidak ada di katalog, otomatis diset ke Aksesoris Umum Rp 100.000)");
                        break;
                }

                Console.Write($"Masukkan Jumlah Beli ({namaBarang}) : ");
                if (!int.TryParse(Console.ReadLine(), out int jumlahBeli) || jumlahBeli <= 0)
                {
                    jumlahBeli = 1;
                    Console.WriteLine("  (Input jumlah tidak valid, otomatis diisi 1 unit)");
                }

                double subtotal = hargaSatuan * jumlahBeli;
                double diskon = HitungDiskon(subtotal);
                double totalBayar = subtotal - diskon;

                daftarPenjualan.Add(new Penjualan
                {
                    NoFaktur = $"INV-{daftarPenjualan.Count + 1:000}",
                    IdPembeli = pembeliAktif.IdPembeli,
                    NamaPembeli = pembeliAktif.NamaPembeli,
                    KodeBarang = kodeBarang,
                    NamaBarang = namaBarang,
                    JumlahBeli = jumlahBeli,
                    HargaSatuan = hargaSatuan,
                    Diskon = diskon,
                    TotalBayar = totalBayar
                });

                Console.WriteLine($"  Subtotal: Rp {subtotal:N0} | Diskon: Rp {diskon:N0} | Total Bayar: Rp {totalBayar:N0}");
            }

            Console.WriteLine("\n[SUKSES] 3 data penjualan barang oleh pembeli berhasil dicatat!");
            ProsedurJedaLayar();
        }

        // =================================================================
        // HITUNG DISKON (Percabangan IF-ELSE)
        // =================================================================
        static double HitungDiskon(double subtotal)
        {
            if (subtotal >= 5000000)
            {
                return subtotal * 0.10; // Diskon 10% untuk belanja >= 5 juta
            }
            else if (subtotal >= 1000000)
            {
                return subtotal * 0.05; // Diskon 5% untuk belanja >= 1 juta
            }
            else
            {
                return 0;
            }
        }

        // =================================================================
        // LAPORAN REKAP PEMBELI & PENJUALAN (Perulangan FOR)
        // =================================================================
        static void ProsedurTampilkanLaporan()
        {
            ProsedurTampilHeader("REKAP DATA PEMBELI & TRANSAKSI PENJUALAN");

            Console.WriteLine($"Total Pembeli Terdaftar : {daftarPembeli.Count} Orang");
            for (int i = 0; i < daftarPembeli.Count; i++)
            {
                var p = daftarPembeli[i];
                Console.WriteLine($"  {i + 1}. [{p.IdPembeli}] {p.NamaPembeli} | Telp: {p.NoTelepon} | Alamat: {p.Alamat}");
            }

            Console.WriteLine($"\n{GarisSingle}");
            Console.WriteLine($"Total Item Terjual : {daftarPenjualan.Count} Transaksi");

            double totalPendapatan = 0;
            for (int i = 0; i < daftarPenjualan.Count; i++)
            {
                var trx = daftarPenjualan[i];
                Console.WriteLine($"  {i + 1}. {trx.NoFaktur} | Pembeli: {trx.NamaPembeli} | {trx.NamaBarang} ({trx.JumlahBeli}x) -> Rp {trx.TotalBayar:N0}");
                totalPendapatan += trx.TotalBayar;
            }

            Console.WriteLine(GarisSingle);
            Console.WriteLine($"TOTAL PENDAPATAN PENJUALAN : Rp {totalPendapatan:N0}");
            Console.WriteLine(GarisDouble);

            ProsedurJedaLayar();
        }
    }
}
