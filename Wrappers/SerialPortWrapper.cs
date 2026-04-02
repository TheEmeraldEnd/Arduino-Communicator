using System.IO.Ports;

namespace System.IO.Ports.Extensions.Wrappers
{
    /// <summary>
    /// Used to provide a wrapper to the serial port. This is to make writing and reading easier.
    /// Please use PortBlank() methods for better read write capabilities and override open and close functionality
    /// </summary>
    public class SerialPortWrapper : SerialPort
    {
        /// <summary>
        /// Create a new one
        /// </summary>
        /// <param name="baudRate">
        ///     Used to determine how many bits per second is communicating between the arduino and the computer
        /// </param>
        /// <param name="portName"></param>
        ///     What port name is connecting to
        public SerialPortWrapper(int baudRate = 9600, string portName = "COM5")
        {
            this.BaudRate = baudRate;
            this.PortName = portName;
        }

        /// <summary>
        /// Writes to the port, but opens and closes it automatically. Recommended so closing isn't an issue.
        /// </summary>
        /// <param name="message"></param>
        public void PortWrite(string message)
        {
            if (!this.IsOpen)
                this.Open();
            Console.WriteLine($"Wrte to {this.PortName}: {message}");
            this.Write(message);
            this.Close();
        }

        /// <summary>
        /// Writes a line to the port. Recommended for opening and closing automatically
        /// </summary>
        /// <param name="message"></param>
        public void PortWriteLine(string message)
        {
            if (!this.IsOpen)
                this.Open();
            Console.WriteLine($"WrLn to {this.PortName}: {message}");
            this.WriteLine(message);
            this.Close();
        }

        /// <summary>
        /// Reads a line from the port. Used to communicate from the arduino.
        ///     Closes and Opens automatically.
        /// </summary>
        /// <returns></returns>
        ///     Returns a string that the arduino responded with.
        public string PortReadLine()
        {
            if (!this.IsOpen)
                this.Open();
            string message = this.ReadLine();
            Console.WriteLine($"Read from {this.PortName}: {message}");
            this.Close();
            return this.ReadLine();
        }
    }
}
