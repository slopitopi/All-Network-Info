using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server___Takes_letters
{
    internal class Server
    {
        static void Main(string[] args)
        {
            int port = 8001;
            IPAddress myIp = IPAddress.Parse("127.0.0.1");

            Console.WriteLine("=== SINGLE CLIENT LETTER SERVER ===");
            Console.WriteLine($"Server starting on {myIp}:{port}");
            Console.WriteLine("Waiting for a client to connect...\n");

            try
            {
                // Create listener and start listening
                TcpListener tcpListener = new TcpListener(myIp, port);
                tcpListener.Start();

                // Wait for a client to connect
                Console.WriteLine("Waiting for connection...");
                Socket socket = tcpListener.AcceptSocket();
                Console.WriteLine($"Client connected from: {socket.RemoteEndPoint}");

                // Initialize current letter
                char currentLetter = 'A';
                Console.WriteLine($"Starting letter: {currentLetter}");

                // Create a simple display
                Console.WriteLine("\n=== CURRENT STATUS ===");
                Console.WriteLine($"Letter: {currentLetter}");
                Console.WriteLine("====================\n");

                // Send welcome message to client
                string welcome = "Welcome! You can control the letter with arrow keys.\n";
                welcome += "Current letter: A\n";
                welcome += "Controls: ↑ (up) → ↑ letter, ↓ (down) → ↓ letter\n";
                welcome += "          R → Reset to 'A', Q → Quit\n";
                Byte[] welcomeBytes = Encoding.ASCII.GetBytes(welcome);
                socket.Send(welcomeBytes);

                bool clientConnected = true;
                byte[] buffer = new byte[1024];

                while (clientConnected)
                {
                    try
                    {
                        // Receive command from client
                        int bytesRead = socket.Receive(buffer);
                        if (bytesRead == 0)
                        {
                            Console.WriteLine("Client disconnected.");
                            break;
                        }

                        string command = Encoding.ASCII.GetString(buffer, 0, bytesRead).Trim().ToUpper();

                        // Process the command
                        bool letterChanged = false;

                        switch (command)
                        {
                            case "UP":
                                if (currentLetter < 'Z')
                                {
                                    currentLetter++;
                                    letterChanged = true;
                                }
                                else
                                {
                                    currentLetter = 'A';
                                    letterChanged = true;
                                }
                                break;

                            case "DOWN":
                                if (currentLetter > 'A')
                                {
                                    currentLetter--;
                                    letterChanged = true;
                                }
                                else
                                {
                                    currentLetter = 'Z';
                                    letterChanged = true;
                                }
                                break;

                            case "RIGHT": // Jump forward 5 letters
                                int forwardIndex = (currentLetter - 'A' + 5) % 26;
                                currentLetter = (char)('A' + forwardIndex);
                                letterChanged = true;
                                break;

                            case "LEFT": // Jump backward 5 letters
                                int backwardIndex = (currentLetter - 'A' + 21) % 26; // +21 is same as -5 mod 26
                                currentLetter = (char)('A' + backwardIndex);
                                letterChanged = true;
                                break;

                            case "R":
                                currentLetter = 'A';
                                letterChanged = true;
                                break;

                            case "Q":
                                Console.WriteLine("Client requested to disconnect.");
                                clientConnected = false;
                                break;

                            default:
                                string errorMsg = $"Unknown command: {command}\n";
                                socket.Send(Encoding.ASCII.GetBytes(errorMsg));
                                continue;
                        }

                        if (letterChanged)
                        {
                            // Update server display
                            Console.Clear();
                            Console.WriteLine("=== SINGLE CLIENT LETTER SERVER ===");
                            Console.WriteLine($"Client: {socket.RemoteEndPoint}");
                            Console.WriteLine("\n=== CURRENT STATUS ===");

                            // Create a visual representation
                            Console.WriteLine($"Letter: {currentLetter}");
                            Console.WriteLine($"ASCII Code: {(int)currentLetter}");
                            Console.Write("Position: ");
                            for (char c = 'A'; c <= 'Z'; c++)
                            {
                                if (c == currentLetter)
                                    Console.Write($"[{c}]");
                                else
                                    Console.Write($" {c} ");
                            }
                            Console.WriteLine("\n====================\n");

                            // Send update to client
                            string response = $"Letter: {currentLetter}\n";
                            Byte[] responseBytes = Encoding.ASCII.GetBytes(response);
                            socket.Send(responseBytes);
                        }
                        else if (command == "Q")
                        {
                            // Send goodbye message
                            string goodbye = "Goodbye!\n";
                            socket.Send(Encoding.ASCII.GetBytes(goodbye));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        clientConnected = false;
                    }
                }

                // Cleanup
                socket.Close();
                tcpListener.Stop();
                Console.WriteLine("\nServer stopped. Press any key to exit.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server error: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}
