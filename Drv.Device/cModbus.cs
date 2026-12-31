using System;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;


namespace Drv.Device
{
    /// <summary>
    /// Class to support the control and use of MODBUS.
    /// </summary>
    public class cModbus : IDisposable
    {
        #region User defined
        public enum Function : byte
        {
            ReadCoil = 0x01,
            ReadDiscreteInputs = 0x02,
            ReadHoldingRegister = 0x03,
            ReadInputRegister = 0x04,
            WriteSingleCoil = 0x05,
            WriteSingleRegister = 0x06,
            WriteMultipleCoils = 0x0f,
            WriteMultipleRegister = 0x10,
            ReadWriteMultipleRegister = 0x17,
        }

        public enum Error : byte
        {
            IllegalFunction = 0x01,
            IllegalDataAddress = 0x02,
            IllegalDataValue = 0x03,
            SlaveDeviceFailure = 0x04,
            Ack = 0x05,
            SlaveIsBusy = 0x06,
            GatePathUnavailable = 0x0a,
            SendFail = 0x64,
            WrongOffset = 0x80,
            NotConnected = 0xfd,
            ConnectionLost = 0xfe,
            Timeout = 0xff,
        }
        #endregion

        #region Constants
        /// <summary>
        /// Size of the buffer
        /// </summary>
        private const int BufferSize = 2048;
        #endregion

        #region Event
        /// <summary>
        /// Delegate to event to notify received data.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="functions"></param>
        /// <param name="data"></param>
        public delegate void ResponseDataDelegate(ushort id, byte unit, byte functions, byte[] data);

        /// <summary>
        /// Delegate to event to notify exception.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="function"></param>
        /// <param name="exception"></param>
        public delegate void ExceptionDataDelegate(ushort id, byte unit, byte function, Error exception);

        /// <summary>
        /// Event to notify received data.
        /// </summary>
        public event ResponseDataDelegate ResponseDataEvent;

        /// <summary>
        /// Event to notify exception.
        /// </summary>
        public event ExceptionDataDelegate ExceptionDataEvent;
        #endregion

        #region Fields
        private static ushort _timeout = 500;
        private static ushort _refresh = 10;
        private static bool _connected;

        private Socket _asyncSocket;
        private Socket _syncSocket;
        private readonly byte[] _asyncBuffer = new byte[BufferSize];
        #endregion

        #region Properties

        public ushort Timeout
        {
            get { return _timeout; }
            set
            {
                _timeout = value;
            }
        }

        public ushort Refresh
        {
            get { return _refresh; }
            set
            {
                _refresh = value;
            }
        }

        public bool Connected
        {
            get
            {
                return _connected;
            }
        }

        /// <summary>
        /// Socket available state.
        /// False if the socket is not connected or the active connection is not established.
        /// </summary>
        public bool IsAvailable
        {
            get
            {
                if (_asyncSocket == null || !Connected)
                    return false;

                var ipGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
                TcpConnectionInformation[] tcpConnectionInformatics = null;
                try
                {
                    tcpConnectionInformatics = ipGlobalProperties.GetActiveTcpConnections()
                        .Where(x => x.LocalEndPoint.Equals(_asyncSocket.LocalEndPoint) &&
                                    x.RemoteEndPoint.Equals(_asyncSocket.RemoteEndPoint)).ToArray();
                }
                catch (Exception exception)
                {
                   // var debug = string.Format("{0} Modbus IsAvailable exception occurred. Message is <{1}>.", MethodBase.GetCurrentMethod().Name, exception.Message);
                   //writel
                }

                if (tcpConnectionInformatics != null && tcpConnectionInformatics.Length > 0)
                {
                    var state = tcpConnectionInformatics.First().State;
                    if (state == TcpState.Established)
                        return true;
                }

                return false;
            }
        }
        #endregion

        #region IDisposable Support
        /// <summary>
        /// To detect redundant calls.
        /// </summary>
        private bool _disposedValue = false;

        /// <summary>
        /// Dispose the managed and unmanaged resource.
        /// </summary>
        /// <param name="disposing">To dispose the managed resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    if (_asyncSocket != null)
                    {
                        if (_asyncSocket.Connected)
                        {
                            _asyncSocket.Shutdown(SocketShutdown.Both);
                            _asyncSocket.Close();
                        }
                        _asyncSocket.Dispose();
                        _asyncSocket = null;
                    }

                    if (_syncSocket != null)
                    {
                        if (_syncSocket.Connected)
                        {
                            _syncSocket.Shutdown(SocketShutdown.Both);
                            _syncSocket.Close();
                        }
                        _syncSocket.Dispose();
                        _syncSocket = null;
                    }
                }

                // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
                // TODO: set large fields to null.

                _disposedValue = true;
            }
        }

        /// <summary>
        /// Implement the disposable pattern/
        /// </summary>
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose(true);

            // TODO: uncomment the following line if the finalizer is overridden above.
            GC.SuppressFinalize(this);
        }
        #endregion

        #region Constructor & Destructor
        /// <summary>
        /// Constructor
        /// Create instance without parameters.
        /// </summary>
        public cModbus()
        {
        }

        /// <summary>
        /// Destructor
        /// </summary>
        ~cModbus()
        {
            Dispose(false);
        }
        #endregion

        #region Public method
        /// <summary>
        /// Method that connects sockets with the specified ip and port.
        /// </summary>
        /// <param name="ip">Destination ip address</param>
        /// <param name="port">Destination port.</param>
        public async Task<bool> Connect(string ip, int port)
        {
            return await Task.Run(() =>
            {
                try
                {
                    IPAddress ipAddress;
                    if (!IPAddress.TryParse(ip, out ipAddress))
                    {
                        var host = Dns.GetHostEntry(ip);
                        ip = host.AddressList[0].ToString();

                        ipAddress = IPAddress.Parse(ip);
                    }

                    // Connect asynchronous client.
                    _asyncSocket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    _asyncSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout, _timeout);
                    _asyncSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, _timeout);
                    _asyncSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.NoDelay, 1);

                    //_asyncSocket.Connect(new IPEndPoint(ipAddress, port));

                    var result = _asyncSocket.BeginConnect(new IPEndPoint(ipAddress, port), null, null);
                    if (result.AsyncWaitHandle.WaitOne(100, true))
                    {
                        _asyncSocket.EndConnect(result);
                    }
                    else
                    {
                        _asyncSocket.Close();

                        // Connection timeout
                        throw new SocketException(10060);
                    }
                    //_syncSocket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    //_syncSocket.Connect(new IPEndPoint(ipAddress, port));
                    //_syncSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout, _timeout);
                    //_syncSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, _timeout);
                    //_syncSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.NoDelay, 1);
                    _connected = true;
                }
                catch (Exception exception)
                {
                    _connected = false;
                    //var debug = string.Format("{0} Modbus Connect exception occurred. Message is <{1}>.", MethodBase.GetCurrentMethod().Name, exception.Message);
                    //cLog.Instance.Write(eLogKind.EXCEPTION, debug);
                }

                return _connected;
            });
        }

        /// <summary>
        /// Method to disconnected the socket.
        /// </summary>
        public void Disconnect()
        {
            Dispose();
        }

        /// <summary>
        /// Method for reading coils.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="numInputs"></param>
        public void ReadCoils(ushort id, byte unit, ushort startAddress, ushort numInputs)
        {
            WriteAsyncData(CreateReadHeader(id, unit, startAddress, numInputs, Function.ReadCoil), id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="numInputs"></param>
        public void ReadDiscreteInputs(ushort id, byte unit, ushort startAddress, ushort numInputs)
        {
            WriteAsyncData(CreateReadHeader(id, unit, startAddress, numInputs, Function.ReadDiscreteInputs), id);
        }

        /// <summary>
        /// Method for reading holding registers.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="numInputs"></param>
        public void ReadHoldingRegister(ushort id, byte unit, ushort startAddress, ushort numInputs)
        {
            WriteAsyncData(CreateReadHeader(id, unit, startAddress, numInputs, Function.ReadHoldingRegister), id);
        }

        /// <summary>
        /// Method for reading input registers.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="numInputs"></param>
        public void ReadInputRegister(ushort id, byte unit, ushort startAddress, ushort numInputs)
        {
            WriteAsyncData(CreateReadHeader(id, unit, startAddress, numInputs, Function.ReadInputRegister), id);
        }

        /// <summary>
        /// Method for writing single coils.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="isOn"></param>
        public void WriteSingleCoils(ushort id, byte unit, ushort startAddress, bool isOn)
        {
            var data = CreateWriteHeader(id, unit, startAddress, 1, 1, Function.WriteSingleCoil);
            if (isOn)
                data[10] = 0xff;
            else data[10] = 0;
            WriteAsyncData(data, id);
        }

        /// <summary>
        /// Method for writing multiple coils.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="numBits"></param>
        /// <param name="values"></param>
        public void WriteMultipleCoils(ushort id, byte unit, ushort startAddress, ushort numBits, byte[] values)
        {
            var numBytes = Convert.ToByte(values.Length);
            var data = CreateWriteHeader(id, unit, startAddress, numBits, (byte)(numBytes + 2), Function.WriteMultipleCoils);
            Array.Copy(values, 0, data, 13, numBytes);
            WriteAsyncData(data, id);
        }

        /// <summary>
        /// Method for writing single registers.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="values"></param>
        public void WriteSingleRegister(ushort id, byte unit, ushort startAddress, byte[] values)
        {
            var data = CreateWriteHeader(id, unit, startAddress, 1, 1, Function.WriteSingleRegister);
            data[10] = values[0];
            data[11] = values[1];
            WriteAsyncData(data, id);
        }

        /// <summary>
        /// Method for writing multiple registers.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="values"></param>
        public void WriteMultipleRegister(ushort id, byte unit, ushort startAddress, byte[] values)
        {
            var numBytes = Convert.ToUInt16(values.Length);
            if (numBytes % 2 > 0) numBytes++;

            var data = CreateWriteHeader(id, unit, startAddress, Convert.ToUInt16(numBytes / 2), Convert.ToUInt16(numBytes + 2), Function.WriteMultipleCoils);
            Array.Copy(values, 0, data, 13, values.Length);
            WriteAsyncData(data, id);
        }

        /// <summary>
        /// Method for reading/writing multiple registers.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startReadAddress"></param>
        /// <param name="numInputs"></param>
        /// <param name="startWriteAddress"></param>
        /// <param name="values"></param>
        public void ReadWriteMultipleRegister(ushort id, byte unit, ushort startReadAddress, ushort numInputs, ushort startWriteAddress, byte[] values)
        {
            var numBytes = Convert.ToUInt16(values.Length);
            if (numBytes % 2 > 0) numBytes++;

            var data = CreateReadWriteHeader(id, unit, startReadAddress, numInputs, startWriteAddress, Convert.ToUInt16(numBytes / 2));
            Array.Copy(values, 0, data, 17, values.Length);
            WriteAsyncData(data, id);
        }
        #endregion

        #region Private method
        /// <summary>
        /// Method for writing asynchronous data.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="id"></param>
        private void WriteAsyncData(byte[] data, ushort id)
        {
            if ((_asyncSocket != null) && (_asyncSocket.Connected))
            {
                try
                {
                    _asyncSocket.BeginSend(data, 0, data.Length, SocketFlags.None, new AsyncCallback(OnSend), null);
                    _asyncSocket.BeginReceive(_asyncBuffer, 0, _asyncBuffer.Length, SocketFlags.None, new AsyncCallback(OnReceive), _asyncSocket);
                }
                catch (SystemException exception)
                {
                    CallException(id, data[6], data[7], Error.ConnectionLost);

                    //var debug = string.Format("{0} Modbus WriteAsyncData exception occurred. Message is <{1}>.", MethodBase.GetCurrentMethod().Name, exception.Message);
                    //cLog.Instance.Write(eLogKind.EXCEPTION, debug);
                }
            }
            else
            {
                CallException(id, data[6], data[7], Error.ConnectionLost);
            }
        }

        /// <summary>
        /// Method for create modbus header for read action.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="length"></param>
        /// <param name="function"></param>
        /// <returns></returns>
        private byte[] CreateReadHeader(ushort id, byte unit, ushort startAddress, ushort length, Function function)
        {

            var data = new byte[12];

            // Slave id high and low byte.
            var bytes = BitConverter.GetBytes((short)id);
            data[0] = bytes[1];
            data[1] = bytes[0];

            bytes = BitConverter.GetBytes((short)0);
            data[2] = bytes[1];
            data[3] = bytes[0];

            bytes = BitConverter.GetBytes((short)6);
            data[4] = bytes[1];
            data[5] = bytes[0];

            // Slave address
            data[6] = unit;

            // Function code
            data[7] = (byte)function;

            bytes = BitConverter.GetBytes((short)startAddress);

            // START address
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)startAddress));
            data[8] = bytes[0];
            data[9] = bytes[1];

            // Number of data to read
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)length));
            data[10] = bytes[0];
            data[11] = bytes[1];

            return data;
        }
        /// <summary>
        /// Method for create modbus header for write action.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startAddress"></param>
        /// <param name="numData"></param>
        /// <param name="numBytes"></param>
        /// <param name="function"></param>
        /// <returns></returns>
        private byte[] CreateWriteHeader(ushort id, byte unit, ushort startAddress, ushort numData, ushort numBytes, Function function)
        {
            var data = new byte[numBytes + 11];

            // Slave id high and low byte.
            var bytes = BitConverter.GetBytes((short)id);
            data[0] = bytes[1];
            data[1] = bytes[0];

            // Complete message size in bytes.
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)(5 + numBytes)));
            data[4] = bytes[0];
            data[5] = bytes[1];

            data[6] = unit;
            data[7] = (byte)function;

            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)startAddress));
            data[8] = bytes[0];
            data[9] = bytes[1];

            if (function >= Function.WriteMultipleCoils)
            {
                bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)numData));
                data[10] = bytes[0];
                data[11] = bytes[1];
                data[12] = (byte)(numBytes - 2);
            }

            return data;
        }

        /// <summary>
        /// Method for create modbus header for read/write action.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="startReadAddress"></param>
        /// <param name="numRead"></param>
        /// <param name="startWriteAddress"></param>
        /// <param name="numWrite"></param>
        /// <returns></returns>
        private byte[] CreateReadWriteHeader(ushort id, byte unit, ushort startReadAddress, ushort numRead,
            ushort startWriteAddress, ushort numWrite)
        {
            var data = new byte[numWrite * 2 + 17];

            // Slave id high and low byte.
            var bytes = BitConverter.GetBytes((short)id);
            data[0] = bytes[1];						// Slave id high byte
            data[1] = bytes[0];						// Slave id low byte

            // Complete message size in bytes.
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)(11 + numWrite * 2)));
            data[4] = bytes[0];
            data[5] = bytes[1];
            data[6] = unit;							// Slave address
            data[7] = (byte)Function.ReadWriteMultipleRegister;	// Function code

            // START read address
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)startReadAddress));
            data[8] = bytes[0];
            data[9] = bytes[1];

            // Number of bytes to read
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)numRead));
            data[10] = bytes[0];
            data[11] = bytes[1];

            // START write address
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)startWriteAddress));
            data[12] = bytes[0];
            data[13] = bytes[1];

            // Number of bytes to write
            bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)numWrite));
            data[14] = bytes[0];
            data[15] = bytes[1];
            data[16] = (byte)(numWrite * 2);

            return data;
        }

        /// <summary>
        /// Method for handling asynchronous send results.
        /// </summary>
        /// <param name="result">Send result</param>
        private void OnSend(IAsyncResult result)
        {
            if (!result.IsCompleted)
                CallException(0xFFFF, 0xFF, 0xFF, Error.SendFail);
        }

        /// <summary>
        /// Method for handling asynchronous receive results.
        /// </summary>
        /// <param name="result">Receive result</param>
        private void OnReceive(IAsyncResult result)
        {
            if (!result.IsCompleted)
            {
                CallException(0xFF, 0xFF, 0xFF, Error.ConnectionLost);
                return;
            }

            var id = SwapUshort(BitConverter.ToUInt16(_asyncBuffer, 0));
            var unit = _asyncBuffer[6];
            var function = (Function)_asyncBuffer[7];
            byte[] data;

            // Write response data
            if ((function >= Function.WriteSingleCoil) && (function != Function.ReadWriteMultipleRegister))
            {
                data = new byte[2];
                Array.Copy(_asyncBuffer, 10, data, 0, 2);
            }
            // Read response data
            else
            {
                data = new byte[_asyncBuffer[8]];
                Array.Copy(_asyncBuffer, 9, data, 0, _asyncBuffer[8]);
            }

            // Response data is slave exception
            if ((byte)function > (byte)Error.WrongOffset)
            {
                function = (Function)((byte)function - (byte)Error.WrongOffset);
                CallException(id, unit, (byte)function, (Error)_asyncBuffer[8]);
            }

            // Response data is regular data
            else ResponseDataEventHandler(id, unit, (byte)function, data);
        }

        /// <summary>
        /// Method for generating data received event.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="function"></param>
        /// <param name="exception"></param>
        private void ExceptionDataEventHandler(ushort id, byte unit, byte function, Error exception)
        {
            var handler = ExceptionDataEvent;

            if (handler != null)
                handler(id, unit, function, exception);
        }

        /// <summary>
        /// Method for generating exception event.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="function"></param>
        /// <param name="data"></param>
        private void ResponseDataEventHandler(ushort id, byte unit, byte function, byte[] data)
        {
            var handler = ResponseDataEvent;

            if (handler != null)
                handler(id, unit, function, data);
        }
        #endregion

        #region Internal method
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="unit"></param>
        /// <param name="function"></param>
        /// <param name="exception"></param>
        internal void CallException(ushort id, byte unit, byte function, Error exception)
        {
            if ((_asyncSocket == null) || (_syncSocket == null))
                return;

            if (exception == Error.ConnectionLost)
            {
                _syncSocket.Dispose();
                _syncSocket = null;
                _asyncSocket.Dispose();
                _asyncSocket = null;

                _connected = false;
            }

            ExceptionDataEventHandler(id, unit, function, exception);
        }

        /// <summary>
        /// Method for swapping up/down byte.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>

        internal static ushort SwapUshort(ushort value)
        {
            return (ushort)(((value & 0xff00) >> 8) | ((value & 0x00ff) << 8));
        }
        #endregion
    }
}
