using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;

namespace Server
{
    internal class Program
    {
        const int SOMAXCONN = 126; //maksimalan broj zahtjeva za vezu koji cekaju u redu
        const int PORT = 50001;
        static void Main(string[] args)
        {
            Console.WriteLine("Izaberite protokol(TCP ili UDP):");
            string protokol = Console.ReadLine().Trim().ToUpper();
            while (protokol != "TCP" && protokol != "UDP")
            {
                Console.WriteLine("Pogresan unos. Izaberite protokol (TCP ili UDP):");
                protokol = Console.ReadLine().Trim().ToUpper();
            }
            IPEndPoint serverEP = new IPEndPoint(IPAddress.Any, PORT);
            Socket serverSocket;

            if (protokol == "TCP")
            {
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                serverSocket.Bind(serverEP);
                serverSocket.Listen(SOMAXCONN);
            }
            else
            {
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                serverSocket.Bind(serverEP);
            }

            // Ispis IP adresa racunara i porta na kojem server ceka
            Console.WriteLine($"Server koristi {protokol} i ocekuje poruke na portu {PORT}");
            string imeRacunara = Dns.GetHostName();
            IPAddress[] adrese = Dns.GetHostAddresses(imeRacunara);
            foreach (IPAddress adresa in adrese)
            {
                if (adresa.AddressFamily == AddressFamily.InterNetwork)
                {
                    Console.WriteLine($"IP adresa servera: {adresa}:{PORT}");
                }
            }

            try
            {
                if (protokol == "TCP")
                {
                    Console.WriteLine("Cekam da se klijent poveze...");
                    Socket acceptedSocket = serverSocket.Accept();
                    Console.WriteLine($"Klijent se povezao sa {acceptedSocket.RemoteEndPoint}");
                    acceptedSocket.Close();
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine($"Doslo je do greske: {ex}");
            }

            Console.WriteLine("Server zavrsava sa radom");
            Console.ReadKey();
            serverSocket.Close();
        }
    }
}
