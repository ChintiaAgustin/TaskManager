using System;
using System.Collections.Generic;

class Program
{
    static List<string> tasks = new List<string>();

    static void Main(string[] args)
    {
        int pilihan;

        do
        {
            Console.Clear();
            Console.WriteLine("==== TASK MANAGER SEDERHANA ====");
            Console.WriteLine("1. Tambah Task");
            Console.WriteLine("2. Lihat Semua Task");
            Console.WriteLine("3. Hapus Task");
            Console.WriteLine("4. Exit");
            Console.Write("Pilih menu (1-4): ");

            // Validate input angka
            if (!int.TryParse(Console.ReadLine(), out pilihan))
            {
                pilihan = 0;
            }

            switch (pilihan)
            {
                case 1:
                    TambahTask();
                    break;
                case 2:
                    LihatTask();
                    break;
                case 3:
                    HapusTask();
                    break;
                case 4:
                    Console.WriteLine("Program selesai. Bye!");
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    PressAnyKey();
                    break;
            }

        } while (pilihan != 4);
    }

    static void TambahTask()
    {
        Console.Clear();
        Console.Write("Masukkan nama task: ");
        string task = Console.ReadLine();
        tasks.Add(task);
        Console.WriteLine("Task berhasil ditambahkan!");
        PressAnyKey();
    }

    static void LihatTask()
    {
        Console.Clear();
        Console.WriteLine("==== LIST TASK ====");

        if (tasks.Count == 0)
        {
            Console.WriteLine("Belum ada task.");
        }
        else
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i]}");
            }
        }

        PressAnyKey();
    }

    static void HapusTask()
    {
        Console.Clear();
        LihatTask();

        if (tasks.Count == 0)
        {
            PressAnyKey();
            return;
        }

        Console.Write("\nMasukkan nomor task yang ingin dihapus: ");

        if (int.TryParse(Console.ReadLine(), out int nomor) && nomor >= 1 && nomor <= tasks.Count)
        {
            tasks.RemoveAt(nomor - 1);
            Console.WriteLine("Task berhasil dihapus!");
        }
        else
        {
            Console.WriteLine("Nomor task tidak valid!");
        }

        PressAnyKey();
    }

    static void PressAnyKey()
    {
        Console.WriteLine("\nTekan ENTER untuk melanjutkan...");
        Console.ReadLine();
    }
}
