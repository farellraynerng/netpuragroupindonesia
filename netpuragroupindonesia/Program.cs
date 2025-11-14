using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<string> dataList = new List<string>();
        int choice;

        do
        {
            Console.WriteLine("\n===== Aplikasi Manajemen Data (.NET C#) =====");
            Console.WriteLine("1. Tambah Data");
            Console.WriteLine("2. Lihat Data");
            Console.WriteLine("3. Hapus Data");
            Console.WriteLine("4. Keluar");
            Console.Write("Pilih menu (1-4): ");

            bool valid = int.TryParse(Console.ReadLine(), out choice);

            if (!valid)
            {
                Console.WriteLine("Input tidak valid!");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Masukkan data: ");
                    string data = Console.ReadLine();
                    dataList.Add(data);
                    Console.WriteLine("Data berhasil ditambahkan!");
                    break;

                case 2:
                    Console.WriteLine("\n--- Daftar Data ---");
                    if (dataList.Count == 0)
                    {
                        Console.WriteLine("Belum ada data.");
                    }
                    else
                    {
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {dataList[i]}");
                        }
                    }
                    break;

                case 3:
                    Console.WriteLine("\n--- Hapus Data ---");
                    if (dataList.Count == 0)
                    {
                        Console.WriteLine("Tidak ada data untuk dihapus.");
                    }
                    else
                    {
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {dataList[i]}");
                        }

                        Console.Write("Masukkan nomor data yang akan dihapus: ");
                        bool validIndex = int.TryParse(Console.ReadLine(), out int index);

                        if (validIndex && index > 0 && index <= dataList.Count)
                        {
                            dataList.RemoveAt(index - 1);
                            Console.WriteLine("Data berhasil dihapus!");
                        }
                        else
                        {
                            Console.WriteLine("Nomor tidak valid.");
                        }
                    }
                    break;

                case 4:
                    Console.WriteLine("Keluar dari program...");
                    break;

                default:
                    Console.WriteLine("Menu tidak valid. Silakan pilih ulang.");
                    break;
            }

        } while (choice != 4);
    }
}
