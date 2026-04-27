using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace modul8_103082400047  
{
    class Program
    {
        static void Main(string[] args)
        {
            BankTransferConfig config = BankTransferConfig.LoadConfig();

            
            if (config.lang == "en")
            {
                Console.WriteLine("Please insert the amount of money to transfer:");
            }
            else
            {
                Console.WriteLine("Masukkan jumlah uang yang akan di-transfer:");
            }

            int jumlahTransfer;
            while (!int.TryParse(Console.ReadLine(), out jumlahTransfer) || jumlahTransfer <= 0)
            {
                if (config.lang == "en")
                    Console.WriteLine("Invalid input. Please enter a valid positive number:");
                else
                    Console.WriteLine("Input tidak valid. Masukkan angka positif yang valid:");
            }

            
            int biayaTransfer;
            if (jumlahTransfer <= config.transfer.threshold)
            {
                biayaTransfer = config.transfer.low_fee;
            }
            else
            {
                biayaTransfer = config.transfer.high_fee;
            }

            int totalBiaya = jumlahTransfer + biayaTransfer;

            if (config.lang == "en")
            {
                Console.WriteLine($"Transfer fee = {biayaTransfer}");
                Console.WriteLine($"Total amount = {totalBiaya}");
            }
            else
            {
                Console.WriteLine($"Biaya transfer = {biayaTransfer}");
                Console.WriteLine($"Total biaya = {totalBiaya}");
            }

            
            Console.WriteLine(); 
            if (config.lang == "en")
            {
                Console.WriteLine("Select transfer method:");
            }
            else
            {
                Console.WriteLine("Pilih metode transfer:");
            }

            for (int i = 0; i < config.methods.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {config.methods[i]}");
            }

            string pilihanMetode = Console.ReadLine();

           
            Console.WriteLine(); 
            string kataKonfirmasi = (config.lang == "en") ? config.confirmation.en : config.confirmation.id;

            if (config.lang == "en")
            {
                Console.WriteLine($"Please type \"{kataKonfirmasi}\" to confirm the transaction:");
            }
            else
            {
                Console.WriteLine($"Ketik \"{kataKonfirmasi}\" untuk mengkonfirmasi transaksi:");
            }

            string konfirmasiInput = Console.ReadLine();

            
            if (konfirmasiInput == kataKonfirmasi)
            {
                if (config.lang == "en")
                {
                    Console.WriteLine("The transfer is completed");
                }
                else
                {
                    Console.WriteLine("Proses transfer berhasil");
                }
            }
            else
            {
                if (config.lang == "en")
                {
                    Console.WriteLine("Transfer is cancelled");
                }
                else
                {
                    Console.WriteLine("Transfer dibatalkan");
                }
            }

            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    public class BankTransferConfig
    {
        public string lang { get; set; }
        public Transfer transfer { get; set; }
        public List<string> methods { get; set; }
        public Confirmation confirmation { get; set; }

        public class Transfer
        {
            public int threshold { get; set; }
            public int low_fee { get; set; }
            public int high_fee { get; set; }
        }

        public class Confirmation
        {
            public string en { get; set; }
            public string id { get; set; }
        }

        public static BankTransferConfig LoadConfig()
        {
            string path = "bank_transfer_config.json";

            if (File.Exists(path))
            {
                try
                {
                    string jsonString = File.ReadAllText(path);
                    BankTransferConfig config = JsonSerializer.Deserialize<BankTransferConfig>(jsonString);

                    if (config.methods == null || config.methods.Count == 0)
                    {
                        config.methods = GetDefaultMethods();
                    }

                    return config;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading config file: {ex.Message}");
                    return GetDefaultConfig();
                }
            }
            else
            {
                Console.WriteLine("Config file not found, using default configuration.");
                return GetDefaultConfig();
            }
        }

        private static BankTransferConfig GetDefaultConfig()
        {
            return new BankTransferConfig
            {
                lang = "en",
                transfer = new Transfer
                {
                    threshold = 25000000,
                    low_fee = 6500,
                    high_fee = 15000
                },
                methods = GetDefaultMethods(),
                confirmation = new Confirmation
                {
                    en = "yes",
                    id = "ya"
                }
            };
        }

        private static List<string> GetDefaultMethods()
        {
            return new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" };
        }
    }
}