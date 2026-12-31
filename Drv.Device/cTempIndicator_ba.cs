using System;

using ProjectCommon;
using Sdr100Svc;

namespace Drv.Device
{
    public class cTempIndicator :IDevice
    {
        public event EventHandler<bool> DeviceConnectionChangedEvent;
        public event LogWriteEventHandler logWrite;
        public string IP {get; private set;}
        public int Port { get; private set; }

        public bool IsConnected
        { get
            {
                if (mSdr100 == null) return false;
                return mSdr100.IsConnected;
            }
        }

        public int SensorCount { get; private set; }

        public bool Enable { get; set; }

        public bool Initialized { get; private set; }

        private Sdr100Service mSdr100;

        public string[] Keys { get; private set; }

        public double[] Values { get; private set; }

        public double[] AverageValues1 { get; private set; }
        public double[] AverageValues2 { get; private set; }

        public cTempIndicator(params string[] pKeys)
        {
            Keys = pKeys;

            Values = new double[pKeys.Length];

        }
        public bool Connect()
        {
            
            mSdr100?.Disconnect();
            mSdr100?.Dispose();

            mSdr100.Connect().ConfigureAwait(false);
            mSdr100.ConnectedEvent += MSdr100_ConnectedEvent;
            mSdr100.DisConnectedEvent += MSdr100_DisConnectedEvent;
            mSdr100.ReceiveOkEvent += MSdr100_ReceiveOkEvent;
            mSdr100.ReceiveNgEvent += MSdr100_ReceiveNgEvent;
            mSdr100.RecvNotMatchMessageEvent += MSdr100_RecvNotMatchMessageEvent;
            mSdr100.ExceptionEvent += MSdr100_ExceptionEvent;
            mSdr100.SendMessageFailEvent += MSdr100_SendMessageFailEvent;

            Initialized = false;
            return mSdr100.IsConnected;
        }
        public bool Connect(string pIP, int pPort,int pSensorCount)
        {
            mSdr100 = new Sdr100Service();
            IP = pIP;
            Port = pPort;
            SensorCount = pSensorCount;
            mSdr100.SetConfig(IP, Port, SensorCount);

            return Connect();
        }


        private void MSdr100_ReceiveOkEvent(string[] message)
        {
            if(message.Length >= Values.Length)
            {
                for (int i = 0; i < Values.Length /*12*/ ; i++)
                {
                    if (double.TryParse(message[i], out double dValue))
                    {
                        Values[i] = dValue;

                        if(AverageValues1[i] == 0) AverageValues1[i] = dValue;
                        else AverageValues1[i] = (AverageValues1[i] + dValue) / 2;

                        if (AverageValues2[i] == 0) AverageValues2[i] = dValue;
                        else AverageValues2[i] = (AverageValues2[i] + dValue) / 2;

                    }
                }
                Initialized = true;
            }
        }

        private void MSdr100_DisConnectedEvent(object sender, string message)
        {
            logWrite?.Invoke(this,$"DISCONNECTED TEMP INDICATOR {IP}:{Port}");
            DeviceConnectionChangedEvent?.Invoke(this,false);
        }

        private void MSdr100_ConnectedEvent(object sender, System.EventArgs e)
        {
            logWrite?.Invoke(this, $"CONNECTED TEMP INDICATOR {IP}:{Port}");
            DeviceConnectionChangedEvent?.Invoke(this, true);
        }
        private void MSdr100_ExceptionEvent(System.Exception e)
        {
            logWrite?.Invoke(this, $"EXCEPTION TEMP INDICATOR {IP}:{Port}\r\n{e}");
        }

        private void MSdr100_RecvNotMatchMessageEvent(string message)
        {
            logWrite?.Invoke(this, $"NOT MATCH TEMP INDICATOR {IP}:{Port}\r\n{message}");
        }

        private void MSdr100_ReceiveNgEvent(string errorCode)
        {
            logWrite?.Invoke(this, $"NG TEMP INDICATOR {IP}:{Port}\r\n{errorCode}");
        }
        private void MSdr100_SendMessageFailEvent(string message)
        {
            logWrite?.Invoke(this, $"SEND FAIL TEMP INDICATOR {IP}:{Port}\r\n{message}");
        }

        public void Dispose()
        {
            mSdr100?.Disconnect();
            mSdr100?.Dispose();

        }
        public bool GetValue(string pKey,out double Value)
        {
            for(int i=0; i< Keys.Length; i++)
            {
                if(Keys[i] == pKey)
                {
                    Value = Values[i];
                    return true;
                }
            }
            Value = 0;
            return false;
        }
        public void SetValue(string pKey,double Value) { }

        #region Average Value
        public bool GetValueAverage1(string pKey, out double Value)
        {
            for (int i = 0; i < Keys.Length; i++)
            {
                if (Keys[i] == pKey)
                {
                    Value = AverageValues1[i];
                    return true;
                }
            }
            Value = 0;
            return false;
        }

        public void ClearValueAverage1()
        {
            for (int i = 0; i < Keys.Length; i++) AverageValues1[i] = 0;
        }

        public bool GetValueAverage2(string pKey, out double Value)
        {
            for (int i = 0; i < Keys.Length; i++)
            {
                if (Keys[i] == pKey)
                {
                    Value = AverageValues2[i];
                    return true;
                }
            }
            Value = 0;
            return false;
        }

        public void ClearValueAverage2()
        {
            for (int i = 0; i < Keys.Length; i++) AverageValues2[i] = 0;
        }

        #endregion

        public void Update()
        {
            if (Enable && mSdr100.IsConnected == false)
            {
                Connect();
                mSdr100.SendRsdMessage();
            }
        }
    }
}
