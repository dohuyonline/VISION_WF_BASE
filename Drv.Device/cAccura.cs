using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Drv.Util;
using ProjectCommon;

namespace Drv.Device
{
    public class cAccura : IDisposable
    {
        [AttributeUsage(AttributeTargets.Field)]
        public class cAddressAttribute : Attribute
        {
            public ushort Address { get; private set; }

            public cAddressAttribute(ushort pAddr)
            {
                Address = pAddr;
            }

            public static cAddressAttribute GetAttribute(Enum p)
            {
                Type type = p.GetType();
                MemberInfo info = type.GetField(Enum.GetName(type, p));
                var attr = GetCustomAttribute(info, typeof(cAddressAttribute));
                return (attr as cAddressAttribute);
            }
        }
        public string AddIP;
        public int AddPort;
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;

        private bool mIsUpdating = false;
        public enum eItem
        {
            [cAddress(10009)] Voltage,
            [cAddress(10499 + 006)] Ampere ,
            [cAddress(10499 + 026)] Power,
            [cAddress(10499 + 282)] Energy ,
            [cAddress(10499 + 100)] Leak ,
        }

        //#region User defined
        //public enum Id : ushort
        //{
        //    Voltage = 0,
        //    Ampere,
        //    Power,
        //    Energy,
        //    Leak,
        //    THD_A,
        //    THD_B,
        //    THD_C,
        //    TDD_A,
        //    TDD_B,
        //    TDD_C

        //}
        //#endregion

        #region Event
        #endregion

        #region Constants

        private const byte Unit1 = 0;


        ///// <summary>
        ///// Address for importing voltage.
        ///// </summary>
        //private const ushort VoltageAddress = 10009;   // 11115, 11113 - MTP 1,2,3,4 - Line 62

        ///// <summary>
        ///// Address for importing ampere.
        ///// </summary>
        //private const ushort AmpereAddress = 10499 + 6;

        ///// <summary>
        ///// Address for importing power.
        ///// </summary>
        //private const ushort PowerAddress = 10499 + 26;

        ///// <summary>
        ///// Address for importing energy.
        ///// </summary>
        //private const ushort EnergyAddress = 10499 + 282;
        //private const ushort LeakAddress = 10499 + 100;

        //private const ushort THD_A_Address = 10001 + 42;
        //private const ushort THD_B_Address = 10001 + 44;
        //private const ushort THD_C_Address = 10001 + 46;
        //private const ushort TDD_A_Address = 10499 + 66;
        //private const ushort TDD_B_Address = 10499 + 68;
        //private const ushort TDD_C_Address = 10499 + 70;
        /// <summary>
        /// Length of the data.
        /// </summary>
        public const byte DataLength = 2;

        /// <summary>
        /// Port for modbus communication.
        /// </summary>
        private readonly int Port = 503;

        /// <summary>
        /// 
        /// </summary>
        private const string NoError = @"NoError";

        #endregion

        #region Fields

        private cModbus mModbus;



        public bool IsConnected
        {
            get
            {
                if(mModbus == null) return false;
                return mModbus.Connected;
            }
        }
        #endregion

        #region Properties
        public string Name { get; set; }

        public bool Enable { get; set; }

        public bool Initialized { get; private set; }

        public bool IsAlive
        {
            get
            {
                return mModbus != null && mModbus.IsAvailable;
            }
        }

        public string ErrorMessage { get; private set; }
        #endregion

        private bool DataReceiveComplete = false;
        public Dictionary<eItem, float> ItmeValues = new Dictionary<eItem, float>(); 

        #region Constructor & Destructor

        /// <summary>
        /// Constructor
        /// </summary>
        public cAccura()
        {
            foreach (eItem item in Enum.GetValues(typeof(eItem))) ItmeValues.Add(item, 0);
            ErrorMessage = NoError;
        }


        #endregion

        #region Public method

        public float GetValue(eItem pItem)
        {
            return ItmeValues[pItem];
        }

        public async Task<bool> Connect(string ip, int pPort)
        {
            ErrorMessage = NoError;
            AddIP = ip;
            AddPort = pPort;
            try
            {
                mModbus?.Disconnect();
                mModbus?.Dispose();

                mModbus = new cModbus();
                if (!await mModbus.Connect(ip, pPort)) return false;


                #region Processing response data events.
                mModbus.ResponseDataEvent += (id, unit, functions, data) =>
                {
                    byte[] value;
                    SwapByte(out value, data);
                    eItem item = (eItem)id;
                    ItmeValues[item] = BitConverter.ToSingle(value, 0);
                    DataReceiveComplete = true;

                };
                #endregion

                #region Processing exception data events.
                mModbus.ExceptionDataEvent += (id, unit, function, exception) =>
                {
                    var stringBuilder = new StringBuilder();
                    stringBuilder.Append(@"Modbus occur error : ");

                    switch (exception)
                    {
                        case cModbus.Error.IllegalFunction:
                            stringBuilder.Append(@"Illegal function!");
                            break;
                        case cModbus.Error.IllegalDataAddress:
                            stringBuilder.Append(@"Illegal data address!");
                            break;
                        case cModbus.Error.IllegalDataValue:
                            stringBuilder.Append(@"Illegal data value!");
                            break;
                        case cModbus.Error.SlaveDeviceFailure:
                            stringBuilder.Append(@"Slave device failure!");
                            break;
                        case cModbus.Error.Ack:
                            stringBuilder.Append(@"Acknowledge!");
                            break;
                        case cModbus.Error.SlaveIsBusy:
                            stringBuilder.Append(@"Slave is busy!");
                            break;
                        case cModbus.Error.GatePathUnavailable:
                            stringBuilder.Append(@"Gateways path unavailable!");
                            break;
                        case cModbus.Error.SendFail:
                            stringBuilder.Append(@"Send fail!");
                            break;
                        case cModbus.Error.WrongOffset:
                            stringBuilder.Append(@"Wrong offset.");
                            break;
                        case cModbus.Error.NotConnected:
                            stringBuilder.Append(@"Not connected!");
                            break;
                        case cModbus.Error.ConnectionLost:
                            stringBuilder.Append(@"Connection is lost!");
                            break;
                        case cModbus.Error.Timeout:
                            stringBuilder.Append(@"Time-out!");
                            break;
                        default:
                            ErrorMessage = new ArgumentOutOfRangeException("exception", exception, null).Message;
                            return;
                    }

                    ErrorMessage = stringBuilder.ToString();

                    var debug = string.Format("Accura ExceptionDataEvent {1}.", ErrorMessage);
                    logWrite?.Invoke("", debug);
                };
                #endregion

            }
            catch (Exception exception)
            {
                var debug = string.Format("{0} Accura Connect exception occurred. Message is <{1}>.", MethodBase.GetCurrentMethod().Name, exception.Message);
                logWrite?.Invoke("", debug);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method to terminating the connection between <see cref="cAccura"/> and modbus communication.
        /// </summary>
        public void Dispose()
        {
            mModbus?.Disconnect();
            mModbus?.Dispose();
            mModbus = null;
        }
        #endregion

        #region Private method

        private void SendReadItem(eItem pItem)
        {
            cAddressAttribute attr = cAddressAttribute.GetAttribute(pItem);

            mModbus.ReadHoldingRegister((ushort)pItem, Unit1, attr.Address, DataLength);
        }
        

        public void Update()
        {
            if(mIsUpdating) return;

            Task.Run(() => 
            {
                mIsUpdating = true;

                try
                {
                    if (mModbus != null && mModbus.Connected)
                    {
                        if (mModbus != null && mModbus.Connected)
                        {
                            try
                            {
                                foreach(eItem item in Enum.GetValues(typeof(eItem))) 
                                {
                                    DataReceiveComplete = false;
                                    SendReadItem(item);
                                    cWait.Application(() => DataReceiveComplete == false,500);
                                }
                                Initialized= true;
                            }
                            catch (Exception exception)
                            {
                                var debug = string.Format("{0} Accura Read exception occurred. Message is <{1}>.", MethodBase.GetCurrentMethod().Name, exception.Message);
                                logWrite?.Invoke("", debug);
                            }

                        }
                    }
                    else
                    {
                        if(mModbus != null && !mModbus.Connected) 
                        {
                            Task<bool> ret = Connect(AddIP, AddPort);
                        }
                        
                    }
                }
                finally
                {
                    mIsUpdating = false;
                }
            });
        }

        /// <summary>
        /// Method that swaps odd and event value of byte array.
        /// </summary>
        /// <param name="dest">Byte array after data is swapped.</param>
        /// <param name="source">Byte array before swapping data.</param>
        private static void SwapByte(out byte[] dest, IReadOnlyList<byte> source)
        {
            // If the data size is not even, it is made even.
            dest = (source.Count % 2) != 0 ? new byte[source.Count + 1] : new byte[source.Count];

            // Swap data.
            for (var i = 0; i < source.Count; i++)
            {
                dest[(i % 2 == 0) ? (i + 1) : (i - 1)] = source[i];
            }
        }

       
        #endregion
    }
}
