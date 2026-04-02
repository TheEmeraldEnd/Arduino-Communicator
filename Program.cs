using System;
using System.IO.Ports;
using System.Security.Cryptography.X509Certificates;
using System.IO.Ports.Extensions.Wrappers;

class Program
{
    static SerialPortWrapper _serialPort;
    public static void Main()
    {
        _serialPort = new();
        while (true)
        {
            Console.WriteLine("\nSend an 1 digit int to port: ");
            string consoleMessage = Console.ReadLine();
            _serialPort.PortWriteLine(consoleMessage);
        }
    }
}