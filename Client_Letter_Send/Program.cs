using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client_Letter_Send
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int port = 8001;
                string address = "127.0.0.1";

                Console.WriteLine("Connecting...");
                TcpClient tcpClient = new TcpClient();
                tcpClient.Connect(address, port);

                NetworkStream stream = tcpClient.GetStream();
                byte[] buffer = new byte[1024];

                // Get initial welcome message
                int welcomeBytes = stream.Read(buffer, 0, buffer.Length);
                Console.WriteLine(Encoding.ASCII.GetString(buffer, 0, welcomeBytes));

                Console.WriteLine("\nControls: ↑ ↓ ← → arrows, R=Reset, Q=Quit");

                bool running = true;

                while (running)
                {
                    // Check if server has sent us an update
                    if (stream.DataAvailable)
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        string message = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        Console.WriteLine(message);
                    }

                    // Check for key press without blocking
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key = Console.ReadKey(true);
                        string command = "";

                        switch (key.Key)
                        {
                            case ConsoleKey.UpArrow: command = "UP"; break;
                            case ConsoleKey.DownArrow: command = "DOWN"; break;
                            case ConsoleKey.RightArrow: command = "RIGHT"; break;
                            case ConsoleKey.LeftArrow: command = "LEFT"; break;
                            case ConsoleKey.R: command = "R"; break;
                            case ConsoleKey.Q: command = "Q"; running = false; break;
                            default: continue;
                        }

                        byte[] messageBytes = Encoding.ASCII.GetBytes(command + "\n");
                        stream.Write(messageBytes, 0, messageBytes.Length);

                        if (command == "Q")
                            break;
                    }

                    // Small delay to prevent CPU overuse
                    System.Threading.Thread.Sleep(50);
                }

                tcpClient.Close();
                Console.WriteLine("Disconnected.");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            Console.ReadKey();
        }
    }
}
