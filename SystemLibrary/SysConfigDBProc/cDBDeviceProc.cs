using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Windows.Forms;
namespace DBProc.SysConfig
{
    public class cDBDeviceProc  : cDBProcBase<cDBDeviceProc.cData>
    {
        [cDBTable("TB_DEVICE")]
        public class cData : cDBDataBase
        {
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Key          { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string NetworkType  { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Enable       { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter1   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter2   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter3   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter4   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter5   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter6   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter7   { get; set; }
            [cDBField(cDBFieldAttribute.eDataType.TEXT, 0, false, false, "")] public string Parameter8   { get; set; }

            public bool Validation()
            {
                if (NetworkType == "Serial")
                {
                    if (SerialPort.GetPortNames().Any(p => p == Parameter3) == false) { cPopupMsgBox.Show(string.Format("{0} PortName Value Is Not Valid", Parameter3));  return false; }
                    if (int.TryParse (Parameter4, out int baudRate)         == false) { cPopupMsgBox.Show(string.Format("{0} BaudRate Value Is Not Valid", Parameter4));  return false; }
                    if (Enum.TryParse(Parameter5, out StopBits stopBits)    == false) { cPopupMsgBox.Show(string.Format("{0} StopBits Value Is Not Valid", Parameter5));  return false; }
                    if (int.TryParse (Parameter6, out int dataBits)         == false) { cPopupMsgBox.Show(string.Format("{0} DataBits Value Is Not Valid", Parameter6));  return false; }
                    if (Enum.TryParse(Parameter7, out Parity parity)        == false) { cPopupMsgBox.Show(string.Format("{0} Parity Value Is Not Valid",   Parameter7));  return false; }
                }
                return true;

            }
        }

        #region < Singleton >
        private static readonly cDBDeviceProc mInstance = new cDBDeviceProc();
        public static cDBDeviceProc Instance { get { return mInstance; } }
        #endregion

        #region < Constructors >
        public cDBDeviceProc(){ }
        #endregion

        #region < Public Methods >
        public void Initialize(string pFilePath, bool pIsKeepCon)
        {
            Query = new cSQLiteQueryProc(pFilePath,pIsKeepCon);
            base.Initialize(Query);
        }
        #endregion

        public bool GetEnableState(string pKey)
        {
            cDBDeviceProc.cData data = cDBDeviceProc.Instance.GetRowsOne($"Key = '{pKey}'");

            return data.Enable.ToUpper() == "TRUE";
        }

        public IPEndPoint GetIPAddress(string pKey)
        {

            cDBDeviceProc.cData data = cDBDeviceProc.Instance.GetRowsOne($"Key = '{pKey}'");

            if (data != null)
            {
                if (IPAddress.TryParse(data.Parameter1, out IPAddress ip))
                {
                    if (int.TryParse(data.Parameter2, out int port))
                    {
                        return new IPEndPoint(ip, port);
                    }
                }
            }

            return null;

        }


        public SerialPort GetPort(string pKey)
        {
        
            cData data = Instance.GetRowsOne($"Key = '{pKey}'");
            if (string.IsNullOrEmpty(data.Parameter3)) { return null; }
            if (SerialPort.GetPortNames().Any(p => p == data.Parameter3) == false)
            {
                cPopupMsgBox.Show($"{pKey} {data.Parameter3} Port is not exist");
                return null;
            }

            int.TryParse(data.Parameter4, out int baudRate);
            Enum.TryParse(data.Parameter5, out StopBits stopBits);
            int.TryParse(data.Parameter6, out int dataBits);
            Enum.TryParse(data.Parameter7, out Parity parity);

           
            SerialPort port = new SerialPort()
            {
                PortName = data.Parameter3,
                BaudRate = baudRate,
                Parity = parity,
                StopBits = stopBits,
                DataBits = dataBits
            };

            return port;

        }

    }
}
