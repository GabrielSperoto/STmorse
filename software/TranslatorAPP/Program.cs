using System;
using System.Collections.Generic;
using System.IO.Ports;

namespace TranlatorAPP
{
    class Program
    {
        private static readonly Dictionary<char, string> MorseTextDictionary = new Dictionary<char, string>()
        {
            {'A', ".-"}, {'B', "-..."}, {'C', "-.-."}, {'D', "-.."}, {'E', "."},
            {'F', "..-."}, {'G', "--."}, {'H', "...."}, {'I', ".."}, {'J', ".---"},
            {'K', "-.-"}, {'L', ".-.."}, {'M', "--"}, {'N', "-."}, {'O', "---"},
            {'P', ".--."}, {'Q', "--.-"}, {'R', ".-."}, {'S', "..."}, {'T', "-"},
            {'U', "..-"}, {'V', "...-"}, {'W', ".--"}, {'X', "-..-"}, {'Y', "-.--"},
            {'Z', "--.."}, {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"},
            {'4', "....-"}, {'5', "....."}, {'6', "-...."}, {'7', "--..."}, {'8', "---.."},
            {'9', "----."}
        };

        // Dicionários para codificação e decodificação

        static void Main(string[] args)
        {
            
            string portName = "COM3"; // Ajuste para sua porta

            portName = Console.ReadLine().ToUpper();
            int baudRate = 9600;

            try
            {
                using (SerialPort serialPort = new SerialPort(portName, baudRate))
                {
                    // Inscreve o evento que rodará em uma thread separada para escutar a porta
                    serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);

                    serialPort.Open();
                    Console.WriteLine($"[SISTEMA] Porta {portName} aberta.");
                    Console.WriteLine("[SISTEMA] Digite algo para enviar. Mensagens recebidas aparecerão automaticamente.\n");

                    // A Thread Principal fica presa neste loop, apenas enviando dados
                    while (true)
                    {
                        Console.WriteLine("Enter to the serial port: ");
                        string input = Console.ReadLine().ToUpper();

                        if (input == "SAIR") break;

                        if (!string.IsNullOrEmpty(input))
                        {
                            SendWord(input, serialPort);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        /// <summary>
        /// Preenche tanto o dicionário de envio quanto o de recebimento.
        /// </summary>

        /// <summary>
        /// Envia a palavra digitada pela porta serial.
        /// </summary>
        private static void SendWord(string word, SerialPort serialPort)
        {
            foreach (char c in word)
            {
                if (MorseTextDictionary.TryGetValue(c, out string MorseCode))
                {
                    serialPort.Write(MorseCode);
                }
                else if (c == ' ')
                {
                    // Envia um valor coringa para representar espaço (ex: 0xFFFFFFFF)
                    byte[] spaceBytes = BitConverter.GetBytes(-1);
                    serialPort.Write(" ");
                }
            }
        }

        /// <summary>
        /// EVENTO ASSÍNCRONO: Acionado automaticamente em outra thread quando chegam dados.
        /// </summary>
        private static void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;

            string receive_text = sp.ReadExisting();
            Console.WriteLine(receive_text);
            
        }
    }
}