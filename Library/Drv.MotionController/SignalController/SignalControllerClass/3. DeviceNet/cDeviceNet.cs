using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using static SignalController.cDeviceNetCifx;
using System.Runtime.Remoting.Channels;
using System.Reflection;
using System.Threading;
// ReSharper disable All

namespace SignalController
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:명명 스타일", Justification = "<LIB>")]
    public class cDeviceNet : cSignalBoardBase, ISignalBoard
    {
        //private bool BufferMode { get; set; }

        //private readonly object m_lock = new object();

        #region # PUBLIC CONST MEMBERS (ACS_USER.H)#

        /***************************************************************************************/
        /* ASC_USER.H                                                                         **/
        /***************************************************************************************/
        /* ======================================================================== */
        /* Protocol definition                                                      */
        /* ======================================================================== */

        /* Mode */

        public const int ASC_MODE_SLAVE = 0;
        public const int ASC_MODE_MASTER = 1;

        /* Stop mode */

        public const int ASC_ENDMODE_TIMEOUT = 0;       /* Timeout                          */
        public const int ASC_ENDMODE_ID = 1;       /* Identifier                       */
        public const int ASC_ENDMODE_QUITT = 2;       /* Acknowledg telegram              */
        public const int ASC_ENDMODE_ID_QUITT = 3;       /* Identifier / Acknowledg telegram */
        public const int ASC_ENDMODE_NUMBER = 4;       /* Character number                 */
        public const int ASC_ENDMODE_DEFNUMBER = 5;       /* Predefined character number      */

        /* Checksum */

        public const int ASC_CHKSUM_NONE = 0;
        public const int ASC_CHKSUM_BIN7 = 1;
        public const int ASC_CHKSUM_BIN8 = 2;
        public const int ASC_CHKSUM_BCC = 3;
        public const int ASC_CHKSUM_BCC_ASCII = 4;

        /* Checksum area */

        public const int ASC_CHK_AREA_DATA_ONLY = 0;     /* Data only                        */
        public const int ASC_CHK_AREA_DATA_STARTID = 1;     /* Data with start identifier       */
        public const int ASC_CHK_AREA_DATA_ENDID = 2;     /* Data with stop identifier        */
        public const int ASC_CHK_AREA_FULL = 3;     /* Full telegram                    */

        /* Filter */

        public const int ASC_FILTER_NONE = 0;
        public const int ASC_FILTER_DOUBLE_CHAR = 1;

        /* Timeouts */

        public const int ASC_TIMEOUT_NONE = 0;

        /* Telegram definition */

        public const int ASC_TELEGRAM_LENGTH_ZERO = 0;

        /* Telegram sequenz */

        public const int ASC_TELEGRAM_SEQUENZ_NONE = 0;

        #endregion # PUBLIC CONST MEMBERS (ACS_USER.H)#

        #region # PUBLIC STRUCT (PARAMETERS)#

        /* ======================================================================== */
        /* Protocol parameter structure                                             */
        /* ======================================================================== */

        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        // ReSharper disable once InconsistentNaming
        public struct ASC_PARAMETER
        {
            public byte bScl;           /* Communication line number        */
            public byte bRtsControl;    /* RTS control                      */
            public byte bBaudrate;      /* Baudrate                         */
            public byte bDataBits;      /* Number of data bits              */
            public byte bStopBits;      /* Number of stop bits              */
            public byte bParityBit;     /* Parity                           */
            public byte bMode;          /* Mode                             */
            public byte bEndMode;       /* End mode                         */
            public byte bCheckMode;     /* Check mode                       */
            public byte bCheckArea;     /* Check area                       */
            public byte bFilterMode;    /* Filter mode                      */
            public ushort usFilterCharacter; /* Filter characters             */
            public ushort usTelTimeout;   /* Telegram timeout                 */
            public ushort usStartTimeout; /* Telegram start timeout           */
            public ushort usCharTimeout;  /* Charater timeout                 */
            public byte bRetries;       /* Telegram retries                 */
            public byte bErrorLed;      /* Mode of the error LED            */
            public byte bTelStartLen;   /* Telegram start length            */

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] bTelStart;      /* Start telegram                   */

            public byte bTelEndLen;     /* End telegram length              */

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] bTelEnd;        /* End telegram                     */

            public byte bTelAckLen;     /* ACK telegram length              */

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] bTelAck;        /* ACK telegram                     */

            public byte bTelNackLen;    /* NACK telegram length             */

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] bTelNack;       /* NACK telegram                    */

            public byte bTelDeviceLen;  /* Device telegram length           */
            public ushort usTelFollowTime;/* Telegram following time          */
        } ;

        /* ======================================================================== */
        /* Protocol task state structure                                            */
        /* ======================================================================== */

        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct ASC_STATE
        {
            public byte bTaskState;     /* Task state                       */
            public ulong ulTxCount;      /* Transmitt telegram count         */
            public ulong ulRxCount;      /* Receive telegram count           */
            public ushort usTxErrorCount; /* Transmitt error count            */
            public ushort usRxErrorCount; /* Receive error count              */
            public ushort usErrorBits;    /* Error bits                       */
            public byte bError;         /* Last error                       */
        };

        /***************************************************************************************/

        #endregion # PUBLIC STRUCT (PARAMETERS)#

        #region # PUBLIC CONST MEMBERS (CIFUSER.H) #

        /***************************************************************************************/
        /* CIFUSER.H                                                                          **/
        /***************************************************************************************/
        /* ------------------------------------------------------------------------------------ */
        /*  global definitions                                                                  */
        /* ------------------------------------------------------------------------------------ */

        public const int MAX_DEV_BOARDS = 4;       // maximum numbers of boards

        #endregion # PUBLIC CONST MEMBERS (CIFUSER.H) #
        private static readonly SemaphoreSlim _updateSemaphoreSlim = new SemaphoreSlim(1, 1);
        #region # DEFINE DIRVER ERRORS #

        /* ------------------------------------------------------------------------------------ */
        /*  driver errors                                                                       */
        /* ------------------------------------------------------------------------------------ */

        public const int DRV_NO_ERROR = 0;      // no error
        public const int DRV_BOARD_NOT_INITIALIZED = -1;      // DRIVER Board not initialized
        public const int DRV_INIT_STATE_ERROR = -2;      // DRIVER Error in internal init state
        public const int DRV_READ_STATE_ERROR = -3;      // DRIVER Error in internal read state
        public const int DRV_CMD_ACTIVE = -4;      // DRIVER Command on this channel is activ
        public const int DRV_PARAMETER_UNKNOWN = -5;      // DRIVER Unknown parameter in function occured
        public const int DRV_WRONG_DRIVER_VERSION = -6;      // DRIVER Version is incompatible with DLL

        public const int DRV_PCI_SET_CONFIG_MODE = -7;      // DRIVER Error during PCI set run mode
        public const int DRV_PCI_READ_DPM_LENGTH = -8;      // DRIVER Could not read PCI dual port memory length
        public const int DRV_PCI_SET_RUN_MODE = -9;      // DRIVER Error during PCI set run mode

        public const int DRV_DEV_DPM_ACCESS_ERROR = -10;     // DEVICE Dual port ram not accessable(board not found)
        public const int DRV_DEV_NOT_READY = -11;     // DEVICE Not ready (ready flag failed)
        public const int DRV_DEV_NOT_RUNNING = -12;     // DEVICE Not running (running flag failed)
        public const int DRV_DEV_WATCHDOG_FAILED = -13;     // DEVICE Watchdog test failed
        public const int DRV_DEV_OS_VERSION_ERROR = -14;     // DEVICE Signals wrong OS version
        public const int DRV_DEV_SYSERR = -15;     // DEVICE Error in dual port flags
        public const int DRV_DEV_MAILBOX_FULL = -16;     // DEVICE Send mailbox is full
        public const int DRV_DEV_PUT_TIMEOUT = -17;     // DEVICE PutMessage timeout
        public const int DRV_DEV_GET_TIMEOUT = -18;     // DEVICE GetMessage timeout
        public const int DRV_DEV_GET_NO_MESSAGE = -19;     // DEVICE No message available
        public const int DRV_DEV_RESET_TIMEOUT = -20;     // DEVICE RESET command timeout
        public const int DRV_DEV_NO_COM_FLAG = -21;     // DEVICE COM-flag not set
        public const int DRV_DEV_EXCHANGE_FAILED = -22;     // DEVICE IO data exchange failed
        public const int DRV_DEV_EXCHANGE_TIMEOUT = -23;     // DEVICE IO data exchange timeout
        public const int DRV_DEV_COM_MODE_UNKNOWN = -24;     // DEVICE IO data mode unknown
        public const int DRV_DEV_FUNCTION_FAILED = -25;     // DEVICE Function call failed
        public const int DRV_DEV_DPMSIZE_MISMATCH = -26;     // DEVICE DPM size differs from configuration
        public const int DRV_DEV_STATE_MODE_UNKNOWN = -27;     // DEVICE State mode unknown

        // Error from Interface functions
        public const int DRV_USR_OPEN_ERROR = -30;     // USER Driver not opened (device driver not loaded)

        public const int DRV_USR_INIT_DRV_ERROR = -31;     // USER Can't connect with device
        public const int DRV_USR_NOT_INITIALIZED = -32;     // USER Board not initialized (DevInitBoard not called)
        public const int DRV_USR_COMM_ERR = -33;     // USER IOCTRL function failed
        public const int DRV_USR_DEV_NUMBER_INVALID = -34;     // USER Parameter DeviceNumber  invalid
        public const int DRV_USR_INFO_AREA_INVALID = -35;     // USER Parameter InfoArea unknown
        public const int DRV_USR_NUMBER_INVALID = -36;     // USER Parameter Number invalid
        public const int DRV_USR_MODE_INVALID = -37;     // USER Parameter Mode invalid
        public const int DRV_USR_MSG_BUF_NULL_PTR = -38;     // USER NULL pointer assignment
        public const int DRV_USR_MSG_BUF_TOO_SHORT = -39;     // USER Message buffer too short
        public const int DRV_USR_SIZE_INVALID = -40;     // USER Parameter Size invalid
        public const int DRV_USR_SIZE_ZERO = -42;    // USER Parameter Size with zero length
        public const int DRV_USR_SIZE_TOO_LONG = -43;     // USER Parameter Size too long
        public const int DRV_USR_DEV_PTR_NULL = -44;     // USER Device address null pointer
        public const int DRV_USR_BUF_PTR_NULL = -45;     // USER Pointer to buffer is a null pointer

        public const int DRV_USR_SENDSIZE_TOO_LONG = -46;     // USER Parameter SendSize too long
        public const int DRV_USR_RECVSIZE_TOO_LONG = -47;     // USER Parameter ReceiveSize too long
        public const int DRV_USR_SENDBUF_PTR_NULL = -48;     // USER Pointer to send buffer is a null pointer
        public const int DRV_USR_RECVBUF_PTR_NULL = -49;     // USER Pointer to receive buffer is a null pointer

        public const int DRV_USR_FILE_OPEN_FAILED = -100;    // USER file not opend
        public const int DRV_USR_FILE_SIZE_ZERO = -101;    // USER file size zero
        public const int DRV_USR_FILE_NO_MEMORY = -102;    // USER not enough memory to load file
        public const int DRV_USR_FILE_READ_FAILED = -103;    // USER file read failed
        public const int DRV_USR_INVALID_FILETYPE = -104;    // USER file type invalid
        public const int DRV_USR_FILENAME_INVALID = -105;    // USER file name not valid

        public const int DRV_RCS_ERROR_OFFSET = 1000;    // RCS error number start

        #endregion # DEFINE DIRVER ERRORS #

        #region # DEFINE MESSAGE #

        /* ------------------------------------------------------------------------------------ */
        /*  message definition                                                                  */
        /* ------------------------------------------------------------------------------------ */
        public struct TaskData
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
            public byte[] state;
        }
        // max. length is 288 Bytes, max message length is 255 + 8 Bytes
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct MSG_STRUC
        {
            public byte rx;
            public byte tx;
            public byte ln;
            public byte nr;
            public byte a;
            public byte f;
            public byte b;
            public byte e;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
            public byte[] data;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 25)]
            public byte[] dummy;      // for compatibility with older definitions (288 Bytes)
        };

        #endregion # DEFINE MESSAGE #

        #region # PUBLIC CONST MEMBER (INFO) #

        /* ------------------------------------------------------------------------------------ */
        /*  INFO structure definitions                                                          */
        /* ------------------------------------------------------------------------------------ */

        // DEVRESET

        public const int COLDSTART = 2;
        public const int WARMSTART = 3;
        public const int BOOTSTART = 4;

        // DEVMBXINFO

        public const int DEVICE_MBX_EMPTY = 0;
        public const int DEVICE_MBX_FULL = 1;
        public const int HOST_MBX_EMPTY = 0;
        public const int HOST_MBX_FULL = 1;

        // TRIGGERWATCHDOG

        public const int WATCHDOG_STOP = 0;
        public const int WATCHDOG_START = 1;

        // GETINFO InfoArea definitions

        public const int GET_DRIVER_INFO = 1;
        public const int GET_VERSION_INFO = 2;
        public const int GET_FIRMWARE_INFO = 3;
        public const int GET_TASK_INFO = 4;
        public const int GET_RCS_INFO = 5;
        public const int GET_DEV_INFO = 6;
        public const int GET_IO_INFO = 7;
        public const int GET_IO_SEND_DATA = 8;

        // HOST mode definition

        public const int HOST_NOT_READY = 0;
        public const int HOST_READY = 1;

        // DEVREADWRITERAW
        // DEVREADWRITEDPMDATA
        public const int PARAMETER_READ = 1;

        public const int PARAMETER_WRITE = 2;

        // STATE definition

        public const int STATE_ERR_NON = 0;
        public const int STATE_ERR = 1;

        public const int STATE_MODE_2 = 2;
        public const int STATE_MODE_3 = 3;
        public const int STATE_MODE_4 = 4;

        // DEVSPECIALCONTROL

        public const int SPECIAL_CONTROL_CLEAR = 0;
        public const int SPECIAL_CONTROL_SET = 1;

        // DEVDOWNLOAD

        public const int FIRMWARE_DOWNLOAD = 1;
        public const int CONFIGURATION_DOWNLOAD = 2;

        #endregion # PUBLIC CONST MEMBER (INFO) #

        #region # DEFINE STRUCT (INFORMATION) #

        // Device exchange IO information
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct IOINFO
        {
            public byte bComBit;                /* Actual state of the COM bit                */
            public byte bIOExchangeMode;        /* Actual data exchange mode (0..5)           */
            //ulong ulIOExchangeCnt;        /* Exchange IO counter                        */
        } ;
        [StructLayout(LayoutKind.Sequential, Pack = 1)] // one byte alignment, contiguous memory!
        public struct DriverInfo
        {
            public UInt32 OpenCnt;
            public UInt32 CloseCnt;
            public UInt32 ReadCnt;
            public UInt32 WriteCnt;
            public UInt32 IRQCnt;

            public byte InitMsgFlag;
            public byte ReadMsgFlag;
            public byte WriteMsgFlag;
            public byte LastFunction;
            public byte WriteState;
            public byte ReadState;
            public byte HostFlags;
            public byte MyDevFlags;
            public byte ExIOFlag;

            public UInt32 ExIOCnt;
        }
        // Device version information
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct VERSIONINFO
        {                                         /* DEV serial number and OS versions          */
            public ulong ulDate;
            public ulong ulDeviceNo;
            public ulong ulSerialNo;
            public ulong ulReserved;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] abPcOsName0;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] abPcOsName1;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] abPcOsName2;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] abOemIdentifier;
        } ;

        // Device firmware information
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct FIRMWAREINFO
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] abFirmwareName;     /* Firmware name                              */

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] abFirmwareVersion;  /* Firmware version                           */
        } ;

        // Device task state information
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct TASKSTATE
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
            public byte[] abTaskState;        /* Task state field                           */
        } ;

        // Device task paramater data
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct TASKPARAM
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
            public byte[] abTaskParameter;    /* Task parameter field                       */
        } ;

        // Device raw data structure
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct RAWDATA
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1022)]
            public byte[] abRawData;        /* Definition of the last kByte               */
        };

        // Device task information
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct tagTaskInfo
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] abTaskName;         /* Task name                                  */

            public ushort usTaskVersion;         /* Task version                               */
            public byte bTaskCondition;        /* Actual task condition                      */

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
            public byte[] abreserved;         /* n.c.                                       */
        };

        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct TASKINFO
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
            public tagTaskInfo[] tTaskInfo;
        };

        // Device operating system (RCS) information
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct RCSINFO
        {
            public ushort usRcsVersion;            /* Device operating system (RCS) version      */
            public byte bRcsError;               /* Operating system errors                    */
            public byte bHostWatchDog;           /* Host watchdog value                        */
            public byte bDevWatchDog;            /* Device watchdog value                      */
            public byte bSegmentCount;           /* RCS segment free counter                   */
            public byte bDeviceAdress;           /* RCS device base address                    */
            public byte bDriverType;             /* RCS driver type                            */
        } ;

        // Device description
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct DEVINFO
        {
            public byte bDpmSize;                /* Device dpm size (2,8...)                   */
            public byte bDevType;                /* Device type  (manufactor code)             */
            public byte bDevModel;               /* Device model (manufactor code)             */

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] abDevIdentifier;      /* Device identification characters           */
        } ;

        /* ------------------------------------------------------------------------------------ */
        /*  driver info structure definitions                                                   */
        /* ------------------------------------------------------------------------------------ */

        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct tagBoard
        {
            public ushort usBoardNumber;     // DRV board number
            public ushort usAvailable;       // DRV board is available
            public ulong ulPhysicalAddress; // DRV physical DPM address
            public ushort usIrqNumber;       // DRV irq number
        };

        // Board information structure
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct BOARD_INFO
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte abDriverVersion;  // DRV driver information string

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DEV_BOARDS)]
            public tagBoard[] tBoard;
        } ;

        // Internal driver state information structure
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct DRIVERINFO
        {
            public ulong ulOpenCnt;            // DevOpen() counter
            public ulong ulCloseCnt;           // DevClose() counter
            public ulong ulReadCnt;            // Number of DevGetMessage commands
            public ulong ulWriteCnt;           // Number of DevPutMessage commands
            public ulong ulIRQCnt;             // Number of board interrupts
            public byte bInitMsgFlag;         // Actual init sate
            public byte bReadMsgFlag;         // Actual read mailbox state
            public byte bWriteMsgFlag;        // Actual write mailbox state
            public byte bLastFunction;        // Last driver function
            public byte bWriteState;          // Actual write command state
            public byte bReadState;           // Actual read command state
            public byte bHostFlags;           // Actual host flags
            public byte bMyDevFlags;          // Actual device falgs
            public byte bExIOFlag;            // Actual IO flags
            public ulong ulExIOCnt;            // DevExchangeIO() counter
        } ;

        // Extended board information structure
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct tag2Board
        {
            public ushort usBoardNumber;    // DRV board number
            public ushort usAvailable;      // DRV board is available
            public ulong ulPhysicalAddress;// DRV physical DPM address
            public ushort usIrqNumber;      // DRV irq number
            public DRIVERINFO tDriverInfo;      // Driver information
            public FIRMWAREINFO tFirmware;
            public DEVINFO tDeviceInfo;
            public RCSINFO tRcsInfo;
            public VERSIONINFO tVersion;
        };

        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct BOARD_INFOEX
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] abDriverVersion;    // DRV driver information string

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = MAX_DEV_BOARDS)]
            public tag2Board[] tBoard;
        } ;

        // Communication state field structure
        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct COMSTATE
        {
            public ushort usMode;           // Actual STATE mode
            public ushort usStateFlag;      // State flag

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
            public byte[] abState;      // State area
        };

        #endregion # DEFINE STRUCT (INFORMATION) #

        // state information in bLastFunction
        public const int FKT_OPEN = 1;

        public const int FKT_CLOSE = 2;
        public const int FKT_READ = 3;
        public const int FKT_WRITE = 4;
        public const int FKT_IO = 5;

        // state information in bWriteState and bReadState
        public const int STATE_IN = 0x01;

        public const int STATE_WAIT = 0x02;
        public const int STATE_OUT = 0x03;
        public const int STATE_IN_IRQ = 0x04;

        /* ------------------------------------------------------------------------------------ */
        /*  funcion prototypes                                                                  */
        /* ------------------------------------------------------------------------------------ */

        [DllImport("cif32dll.dll")]
        public static extern short DevOpenDriver(ushort usDevNumber);

        [DllImport("cif32dll.dll")]
        public static extern short DevCloseDriver(ushort usDevNumber);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevGetBoardInfo      ( ushort usDevNumber,
        //                                                  ushort usSize,
        //                                                  IntPtr pvData);

        [DllImport("cif32dll.dll")]
        public static extern short DevInitBoard(ushort usDevNumber,
                                                          uint Zero);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevInitBoard(          ushort usDevNumber,
        //                                                  IntPtr pDevAddress);

        [DllImport("cif32dll.dll")]
        public static extern short DevExitBoard(ushort usDevNumber);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevPutTaskParameter  ( ushort usDevNumber,
        //                                                  ushort usNumber,
        //                                                  ushort usSize,
        //                                                  IntPtr pvData);

        [DllImport("cif32dll.dll", EntryPoint = "DevReset")]
        private static extern short _DevReset(ushort DevNumber, ushort Mode, ulong Timeout);
        public static short DevReset(ushort DevNumber, ushort Mode, ulong Timeout)
        {
            return _DevReset(DevNumber, Mode, Timeout);
        }

        [DllImport("cif32dll.dll", EntryPoint = "DevPutMessage")]
        private static extern short _DevPutMessage(ushort usDevNumber,
                                                   [In, MarshalAs(UnmanagedType.LPStruct)] MSG_STRUC ptMessage,
                                                   UInt32 uiTimeout);

        //size is calculated from given Array
        public static short DevPutMessage(ushort DevNumber,ref MSG_STRUC tMessage, UInt32 uiTimeout)
        {
            return _DevPutMessage(DevNumber, tMessage, uiTimeout);
        }

        [DllImport("cif32dll.dll", EntryPoint = "DevGetMessage")]
        private static extern short _DevGetMessage(ushort usDevNumber,
                                                   ushort usSize,
                                                   [Out, MarshalAs(UnmanagedType.LPStruct)] MSG_STRUC ptMessage,
                                                   UInt32 uiTimeout);

        //size is calculated from given Array
        public static short DevGetMessage(ushort DevNumber, ref MSG_STRUC tMessage, UInt32 uiTimeout)
        {
            return _DevGetMessage(DevNumber, (ushort)Marshal.SizeOf(tMessage), tMessage, uiTimeout);
        }

        [DllImport("cif32dll.dll", EntryPoint = "DevGetTaskState")]
        private static extern short _DevGetTaskState(ushort DevNumber, ushort TaskAreaID, ushort Size, ref TaskData Data);
        public static short DevGetTaskState(ushort DevNumber, ushort TaskAreaID, ushort size, ref TaskData Data)
        {                                                /*SW better use min() here! */
            return _DevGetTaskState(DevNumber, TaskAreaID, size/*(ushort) Marshal.SizeOf(Data)*/, ref Data);
        }

        [DllImport("cif32dll.dll", EntryPoint = "DevGetMBXState")]
        private static extern short _DevGetMBXState(ushort DevNumber, ref ushort DevMBXState, ref ushort HostMBXState);
        public static short DevGetMBXState(ushort DevNumber, ref ushort DevMBXState, ref ushort HostMBXState)
        {
            return _DevGetMBXState(DevNumber, ref DevMBXState, ref HostMBXState);
        }
        // DevTriggerWatchdog
        [DllImport("cif32dll.dll", EntryPoint = "DevTriggerWatchDog")]
        private static extern short _DevTriggerWatchdog(ushort usDevNumber,
                                                        ushort usMode,
                                                        ref ushort usDevWatchdog);

        public static short DevTriggerWatchdog(ushort DevNumber,
                                               ushort usMode,
                                               ref ushort usDevWatchdog)
        {
            return _DevTriggerWatchdog(DevNumber, usMode, ref usDevWatchdog);
        }

        [DllImport("cif32dll.dll", EntryPoint = "DevGetInfo")]
        private static extern short
          _DevGetDriverInfo(ushort dnr, ushort fct, ushort size, ref DriverInfo dsi);
        public static short DevGetInfo(ushort DevNumber, ref DriverInfo dsi)
        {
            return _DevGetDriverInfo(DevNumber, 1, (ushort)Marshal.SizeOf(dsi), ref dsi);
        }
        //public static extern short DevGetInfo(ushort usDevNumber,
        //                                                  ushort usFunction,
        //                                                  ushort usSize,
        //                                                  ref IOINFO pvData);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevGetTaskParameter  ( ushort usDevNumber,
        //                                                  ushort usNumber,
        //                                                  ushort usSize,
        //                                                  IntPtr pvData);

        [DllImport("cif32dll.dll", EntryPoint = "DevExchangeIO")]
        //public static extern short DevExchangeIO(ushort usDevNumber,
        //                                                  ushort usSendOffset, //시작번지
        //                                                  ushort usSendSize, //크기
        //                                                  ref byte pvSendData, //쓸데이터
        //                                                  ushort usReceiveOffset, //받는 시작번지
        //                                                  ushort usReceiveSize, //읽을 크기
        //                                                  ref byte pvReceiveData, //받아올 구조체
        //                                                  ulong ulTimeout); //타임아웃

        private static extern short _DevExchangeIO(ushort usDevNumber,
                                                   ushort usSendOffset,
                                                   ushort usSendSize,
                                                   [In, MarshalAs(UnmanagedType.LPArray)] byte[] abSendData,
                                                   ushort usRecvOffset,
                                                   ushort usRecvSize,
                                                   [Out, MarshalAs(UnmanagedType.LPArray)] byte[] abRecvData,
                                                   UInt32 uiTimeout);

        static object m_objExchangeIO = new object(); // wycho20170309

        public static short DevExchangeIO(ushort DevNumber,
            ushort usSendOffset,
            ushort usSendSize,
            ref byte[] abSendData,
            ushort usRecvOffset,
            ushort usRecvSize,
            ref byte[] abRecvData, // out byte[] abRecvData,
            UInt32 uiTimeout)
        {

            //if (abRecvData == null)  // wycho20170309
            //    abRecvData = new byte[usRecvSize];

            short iRet;
            //lock (m_objExchangeIO) // wycho20170309
            {
                iRet = _DevExchangeIO(DevNumber,
                    usSendOffset,
                    usSendSize,
                    abSendData,
                    usRecvOffset,
                    usRecvSize,
                    abRecvData,
                    uiTimeout);
            }
            return iRet;
        }


        [DllImport("cif32dll.dll", EntryPoint = "DevReadSendData")]
        //public static extern short DevReadSendData(ushort usDevNumber,
        //                                                  ushort usOffset,
        //                                                  ushort usSize,
        //                                                  ref byte pvData);
        private static extern short
          _DevReadSendData(ushort DevNumber,
                           ushort Offset,
                           ushort Size,
                           [Out, MarshalAs(UnmanagedType.LPArray)] byte[] abRecvData);

        //size is calculated from given Array
        public static short DevReadSendData(ushort DevNumber, ushort Offset, byte[] abSendData)
        {
            return _DevReadSendData(DevNumber, Offset, (ushort)abSendData.Length, abSendData);
        }

        [DllImport("cif32dll.dll", EntryPoint = "DevSetHostState", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
      
        public static extern short DevSetHostState(ushort usDevNumber,
                                                          ushort usMode,
                                                          ulong ulTimeout);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevExtendedData      ( ushort usDevNumber,
        //                                                  ushort usMode,
        //                                                  ushort usSize,
        //                                                  IntPtr pvData);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevGetMBXData        ( ushort usDevNumber,
        //                                                  ushort usHostSize,
        //                                                  IntPtr pvHostData,
        //                                                  ushort usDevSize,
        //                                                  IntPtr pvDevData);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevGetBoardInfoEx    ( ushort usDevNumber,
        //                                                  ushort usSize,
        //                                                  IntPtr pvData);

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevExchangeIOEx      ( ushort usDevNumber,
        //                                                  ushort usMode,
        //                                                  ushort usSendOffset,
        //                                                  ushort usSendSize,
        //                                                  IntPtr pvSendData,
        //                                                  ushort usReceiveOffset,
        //                                                  ushort usReceiveSize,
        //                                                  IntPtr pvReceiveData,
        //                                                  ulong  ulTimeout);

        //[DllImport("cif32dll.dll")]
        //public static extern short DevExchangeIOErr(ushort usDevNumber,
        //                                                  ushort usSendOffset,
        //                                                  ushort usSendSize,
        //                                                  ref byte pvSendData,
        //                                                  ushort usReceiveOffset,
        //                                                  ushort usReceiveSize,
        //                                                  ref byte pvReceiveData,
        //                                                  ref COMSTATE ptState,
        //                                                  ulong ulTimeout);
        [DllImport("cif32dll.dll", EntryPoint = "DevExchangeIOErr")]
        private static extern short _DevExchangeIOErr(ushort usDevNumber,
                                                      ushort usSendOffset,
                                                      ushort usSendSize,
                                                      [In, MarshalAs(UnmanagedType.LPArray)] byte[] abSendData,
                                                      ushort usRecvOffset,
                                                      ushort usRecvSize,
                                                      [Out, MarshalAs(UnmanagedType.LPArray)] byte[] abRecvData,
                                                      ref COMSTATE state,
                                                      UInt32 uiTimeout);

        public static short DevExchangeIOErr(ushort DevNumber,
                                             ushort usSendOffset,
                                             ref byte[] abSendData,
                                             ushort usRecvOffset,
                                             ushort usRecvSize,
                                             out byte[] abRecvData,
                                             out COMSTATE state,
                                             UInt32 uiTimeout)
        {
            ushort usSendLen = 0;
            if (abSendData != null)
                usSendLen = (ushort)abSendData.Length;

            state = new COMSTATE();
            abRecvData = new byte[usRecvSize];

            return _DevExchangeIOErr(DevNumber,
                                     usSendOffset,
                                     usSendLen,
                                     abSendData,
                                     usRecvOffset,
                                     usRecvSize,
                                     abRecvData,
                                     ref state,
                                     uiTimeout);
        }
        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevReadWriteDPMRaw   ( ushort usDevNumber,
        //                                                  ushort usMode,
        //                                                  ushort usOffset,
        //                                                  ushort usSize,
        //                                                  IntPtr pvData);

        [DllImport("cif32dll.dll", EntryPoint = "DevSpecialControl")]
        //public static extern short DevSpecialControl(ushort usDevNumber,
        //                                                  ushort usMode,
        //                                                  ref ushort pusCtrlAck);
        private static extern short
          _DevSpecialControl(ushort DevNumber, ushort Mode, out ushort CtrlAck);
        public static short
          DevSpecialControl(ushort DevNumber, ushort Mode, out ushort CtrlAck)
        {
            return _DevSpecialControl(DevNumber, Mode, out CtrlAck);
        }
        [DllImport("cif32dll.dll", EntryPoint = "DevDownload")]
        //public static extern short DevDownload(ushort usDevNumber,
        //                                                  ushort usMode,
        //                                                  ref char pszFileName,
        //                                                  ref uint pdwBytes);
        private static extern short _DevDownload(ushort usDevNumber,
                                                 ushort usMode,
                                                 [MarshalAs(UnmanagedType.LPStr)] string szFilename,
                                                 ref UInt32 uiBytesTrans);

        public static short DevDownload(ushort DevNumber, ushort usMode, string szFilename, ref UInt32 uiBytesTransferred)
        {
            return _DevDownload(DevNumber, usMode, szFilename, ref uiBytesTransferred);
        }

        //[DllImport("cif32dll.dll", CallingConvention = CallingConvention.Cdecl)]
        //public static extern short DevReadWriteDPMData  ( ushort usDevNumber,
        //                                                  ushort usMode,
        //                                                  ushort usOffset,
        //                                                  ushort usSize,
        //                                                  IntPtr pvData);

        /***************************************************************************************/

        /***************************************************************************************/
        /* CIF30API                                                                          **/
        /***************************************************************************************/
        public const int MAX_IO_BUFFER = 3584;
        /*
        code define
        */
        public const int Reset = 0x05;
        public const int Get_Attribute_Single = 0x0E;
        public const int Set_Attribute_Single = 0x10;

        public const int MAX_EXPLICIT_LEN = 239;
        public const int SUCCESS = 0;
        public const int FAIL = 1;

        public const int CNXN_EXPLICIT = 1;
        public const int CNXN_IO = 2;

        public const int DATA_OFFSET = 8;

        // Explicit Message Error Code
        public const int WAIT_CONNECTION = 1;

        public const int ERR_DATA_FORMAT = -1;
        public const int ERR_NULL_POINTER = -2;
        public const int ERR_DEVICE_DRIVER = -3;
        public const int ERR_RECEIVED_DATA = -4;
        public const int ERR_COMMUNICATION = -5;
        public const int ERR_TX_TIMEOUT = -6;
        public const int ERR_RX_TIMEOUT = -7;

        // ExIO Error Code | 모듈 인식 및 모듈 I/O 통신 관련 에러
        public const int ERR_INITIAL = -5;

        public const uint TRUE = 1;
        public const uint FALSE = 0;

        [StructLayout(LayoutKind.Sequential, Pack = 1), Serializable]
        public struct ID_STRUC
        {
            public byte service_code;		//함수 선택
            public byte clss;
            public byte mac;
            public ushort instance;
            public byte attr;
            public byte srvLen;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public byte[] p_srvBuffer;
        };

        public String strLastErrMessage = "";
        public uint bLastErr;
        public byte bMsgId;
        public ushort usBoardNumber;

        //ASC_PARAMETER	aParameter;						/* Parameters for ASCII protocolls */
        private DriverInfo tIoInfo;						/* IO information structure */

        public byte[] tIOSendData = new byte[MAX_IO_BUFFER];		/* Buffer for send data */
        public byte[] tIORecvData = new byte[MAX_IO_BUFFER];		/* Buffer for receive data */

        //***************************************************************************************
        // Function		ResetRestart()
        //***************************************************************************************
        public int ResetRestart(byte Mac_id, ref MSG_STRUC p_tReceiveMessage)
        {
            short sRet;
            ushort usSize = 288;

            MSG_STRUC tSendMessage;
            tSendMessage.data = new byte[255];
            tSendMessage.dummy = new byte[25];

            bLastErr = FALSE;
            tSendMessage.rx = 3;
            tSendMessage.tx = 16;
            tSendMessage.ln = 8;
            tSendMessage.nr = 0;
            tSendMessage.a = 0;
            tSendMessage.f = 0;
            tSendMessage.e = 0;
            tSendMessage.b = 77;
            tSendMessage.data[0] = Mac_id;
            tSendMessage.data[1] = 1;//ID.clss;
            tSendMessage.data[2] = 1;//ID.instance;
            tSendMessage.data[3] = 0;
            tSendMessage.data[4] = 0;
            tSendMessage.data[5] = 0;
            tSendMessage.data[6] = 0;
            tSendMessage.data[7] = 0;

            //****************************
            //* send message box
            //****************************
            sRet = DevPutMessage(usBoardNumber, ref tSendMessage, 500);
            int retry = 3;
            while ((retry != 0) && (sRet == DRV_DEV_PUT_TIMEOUT))
            {
                sRet = DevPutMessage(usBoardNumber, ref tSendMessage, 500);
                --retry;
            }
            if (sRet != DRV_NO_ERROR)
                return ERR_DEVICE_DRIVER;

            //****************************
            //* receive message box
            //****************************
            sRet = DevGetMessage(usBoardNumber, ref p_tReceiveMessage, 500);
            retry = 3;
            while ((retry != 0) && (sRet == DRV_DEV_GET_TIMEOUT))
            {
                sRet = DevGetMessage(usBoardNumber, ref p_tReceiveMessage, 500);
                --retry;
            }

            //****************************
            //* check received message
            if (p_tReceiveMessage.f != 0)
                return SetExplicitErrMessage(p_tReceiveMessage.f);

            if (sRet != DRV_NO_ERROR)
                return ERR_DEVICE_DRIVER;

            if ((p_tReceiveMessage.a != 77)
                || (p_tReceiveMessage.data[0] != tSendMessage.data[0])	//MAC ID
                || (p_tReceiveMessage.data[1] != tSendMessage.data[1])	//Class ID
                || (p_tReceiveMessage.data[2] != tSendMessage.data[2])	//Instance ID low
                || (p_tReceiveMessage.data[3] != tSendMessage.data[3])	//Instance ID high
                || (p_tReceiveMessage.data[7] != tSendMessage.data[7]))	// function code
                return ERR_RECEIVED_DATA;

            if (p_tReceiveMessage.data[5] > MAX_EXPLICIT_LEN)
                return ERR_RECEIVED_DATA;
            if (p_tReceiveMessage.ln < 8)
                return ERR_RECEIVED_DATA;

            return DRV_NO_ERROR;
        }

        //***************************************************************************************
        // Function		SetGetSetErrMessage()
        //***************************************************************************************
        public int GetSetAttrSingle(ref ID_STRUC ID, ref MSG_STRUC p_tReceiveMessage)
        {
            short sRet;
            ushort usSize = 288;

            MSG_STRUC tSendMessage;
            tSendMessage.data = new byte[255];
            tSendMessage.dummy = new byte[25];

            bLastErr = FALSE;

            if (ID.srvLen > MAX_EXPLICIT_LEN)
                return ERR_DATA_FORMAT;
            //	        if(ID.p_srvBuffer == NULL)          // ktk1010 : 포인트 사용하지 않으므로 발생하지 않음
            //		        return	ERR_NULL_POINTER;
            if (ID.service_code == Get_Attribute_Single)
            {
                ID.srvLen = 0;
                tSendMessage.data[7] = 1;
            }
            else if (ID.service_code == Set_Attribute_Single)
            {
                tSendMessage.data[7] = 2;

                //********************************
                //* service data
                uint data_len;
                for (data_len = 0; data_len < ID.srvLen; data_len++)
                {
                    tSendMessage.data[8 + data_len] = ID.p_srvBuffer[data_len];
                }
            }
            else
            {
                return ERR_DATA_FORMAT;
            }
            //***************************************
            //* Message Header
            tSendMessage.rx = 3;
            tSendMessage.tx = 16;
            tSendMessage.ln = (byte)(8 + ID.srvLen);
            tSendMessage.nr = 0;
            tSendMessage.a = 0;
            tSendMessage.f = 0;
            tSendMessage.b = 74;						//command = DNM_Get_Set_Attribute
            tSendMessage.e = 0;
            //***************************************
            //* extended message header
            tSendMessage.data[0] = ID.mac;					//MAC_ID
            tSendMessage.data[1] = ID.clss;				    //Class_ID
            tSendMessage.data[2] = (byte)ID.instance;	    //Instance_ID low
            tSendMessage.data[3] = (byte)(ID.instance >> 8);	//Instance_ID high
            tSendMessage.data[4] = ID.attr;				    //Attribute_ID
            tSendMessage.data[5] = ID.srvLen;				//service data length
            tSendMessage.data[6] = 0;						//data type

            //****************************
            //* send message box
            //****************************
            sRet = DevPutMessage(usBoardNumber, ref tSendMessage, 500);
            int retry = 3;
            while ((retry != 0) && (sRet == DRV_DEV_PUT_TIMEOUT))
            {
                sRet = DevPutMessage(usBoardNumber, ref tSendMessage, 500);
                --retry;
            }

            if (sRet != DRV_NO_ERROR)
                return ERR_DEVICE_DRIVER;

            //****************************
            //* receive message box
            //****************************
            sRet = DevGetMessage(usBoardNumber, ref p_tReceiveMessage, 500);
            retry = 3;
            while ((retry != 0) && (sRet == DRV_DEV_GET_TIMEOUT))
            {
                sRet = DevGetMessage(usBoardNumber, ref p_tReceiveMessage, 500);
                --retry;
            }

            //****************************
            //* check received message
            if (p_tReceiveMessage.f != 0)
                return SetExplicitErrMessage(p_tReceiveMessage.f);

            if (sRet != DRV_NO_ERROR)
                return ERR_DEVICE_DRIVER;

            if ((p_tReceiveMessage.a != 74)
                || (p_tReceiveMessage.data[0] != tSendMessage.data[0])	//MAC ID
                || (p_tReceiveMessage.data[1] != tSendMessage.data[1])	//Class ID
                || (p_tReceiveMessage.data[2] != tSendMessage.data[2])	//Instance ID low
                || (p_tReceiveMessage.data[3] != tSendMessage.data[3])	//Instance ID high
                || (p_tReceiveMessage.data[4] != tSendMessage.data[4])	//Attribute ID
                || (p_tReceiveMessage.data[7] != tSendMessage.data[7]))	// function code
                return ERR_RECEIVED_DATA;

            if (p_tReceiveMessage.data[5] > MAX_EXPLICIT_LEN)
                return ERR_RECEIVED_DATA;
            if (p_tReceiveMessage.ln < 8)
                return ERR_RECEIVED_DATA;

            uint i;
            ID.srvLen = (byte)(p_tReceiveMessage.ln - 8);
            for (i = 0; i < ID.srvLen; i++)
                ID.p_srvBuffer[i] = p_tReceiveMessage.data[8 + i];

            return DRV_NO_ERROR;
        }


        //***************************************************************************************
        // Function		SendExplicitMsg()
        //***************************************************************************************
        public int SendExplicitMsg(ref ID_STRUC ID, ref MSG_STRUC p_tReceiveMessage)
        {
            short sRet;
            ushort usSize = 288;

            MSG_STRUC tSendMessage;
            tSendMessage.data = new byte[255];
            tSendMessage.dummy = new byte[25];

            bLastErr = FALSE;

            if (ID.srvLen > MAX_EXPLICIT_LEN)
                return ERR_DATA_FORMAT;
            //	        if(ID.p_srvBuffer == NULL)          // ktk1010 : 포인트 사용 하지 않으므로 발생 않함
            //		        return	ERR_NULL_POINTER;

            //********************************
            //* service data
            uint data_len;
            for (data_len = 0; data_len < ID.srvLen; data_len++)
            {
                tSendMessage.data[8 + data_len] = ID.p_srvBuffer[data_len];
            }

            //***************************************
            //* Message Header
            tSendMessage.rx = 3;
            tSendMessage.tx = 16;
            tSendMessage.ln = (byte)(8 + ID.srvLen);
            tSendMessage.nr = GetMessageId();
            tSendMessage.a = 0;
            tSendMessage.f = 0;
            tSendMessage.b = 79;							//
            tSendMessage.e = 0;
            //***************************************
            //* extended message header
            tSendMessage.data[0] = ID.mac;					//MAC_ID
            tSendMessage.data[1] = ID.clss;				    //Class_ID
            tSendMessage.data[2] = (byte)ID.instance;	    //Instance_ID low
            tSendMessage.data[3] = (byte)(ID.instance >> 8);	//Instance_ID high
            tSendMessage.data[4] = 0;
            tSendMessage.data[5] = ID.srvLen;				//service data length
            tSendMessage.data[6] = 0;						//unsued data type
            tSendMessage.data[7] = ID.service_code;		    //
            //tSendMessage.data[4] = ID.attr;				//unused

            //****************************
            //* send message box
            //****************************
            ushort usDevMBX, usHostMBX;
            usDevMBX = usHostMBX = 0;

            Stopwatch sw = new Stopwatch();
            sw.Start();
            do
            {
                DevGetMBXState(usBoardNumber, ref usDevMBX, ref usHostMBX);
                if (usDevMBX == 0)	//empty
                    break;
            } while (sw.ElapsedMilliseconds < 1000);
            sw.Stop();

            DevGetMBXState(usBoardNumber, ref usDevMBX, ref usHostMBX);
            if (usDevMBX != 0)	//empty
                return ERR_TX_TIMEOUT;

            sRet = DevPutMessage(usBoardNumber, ref tSendMessage, 10);	//<=10:Timeout

            //****************************
            //* receive message box
            //****************************
            bool bTimeoutFlag = true;

            sw.Reset();
            sw.Start();
            do
            {
                DevGetMBXState(usBoardNumber, ref usDevMBX, ref usHostMBX);
                if (usHostMBX == 1)	//full
                {
                    sRet = DevGetMessage(usBoardNumber, ref p_tReceiveMessage, 10);	//<=10
                    if (sRet == DRV_NO_ERROR)
                    {
                        if (p_tReceiveMessage.nr == tSendMessage.nr)
                        {
                            bTimeoutFlag = false;
                            break;
                        }
                    }
                }
            } while (sw.ElapsedMilliseconds < 5000);			//<=5000

            if (bTimeoutFlag == true)
                return ERR_RX_TIMEOUT;

            //****************************
            //* check received message
            if (sRet != DRV_NO_ERROR)
                return ERR_DEVICE_DRIVER;

            if (p_tReceiveMessage.f != 0)
                return SetExplicitErrMessage(p_tReceiveMessage.f);

            if ((p_tReceiveMessage.a != 79)
                || (p_tReceiveMessage.data[0] != tSendMessage.data[0])		//MAC ID
                || (p_tReceiveMessage.data[1] != tSendMessage.data[1])		//Class ID
                || (p_tReceiveMessage.data[2] != tSendMessage.data[2])		//Instance ID low
                || (p_tReceiveMessage.data[3] != tSendMessage.data[3])		//Instance ID high
                //|| (p_tReceiveMessage.data[4] != tSendMessage.data[4])	//Attribute ID
                || (p_tReceiveMessage.data[7] != tSendMessage.data[7]))	// function code
                return ERR_RECEIVED_DATA;

            if (p_tReceiveMessage.data[5] > MAX_EXPLICIT_LEN)
                return ERR_RECEIVED_DATA;
            if (p_tReceiveMessage.ln < 8)
                return ERR_RECEIVED_DATA;

            uint i;
            ID.srvLen = (byte)(p_tReceiveMessage.ln - 8);
            for (i = 0; i < ID.srvLen; i++)
                ID.p_srvBuffer[i] = p_tReceiveMessage.data[8 + i];

            return DRV_NO_ERROR;
        }

        public byte GetMessageId()
        {
            ++bMsgId;
            if (bMsgId == 255)
                bMsgId = 0;

            return bMsgId;
        }

        //***************************************************************************************
        // Function		SetExplicitErrMessage()
        //***************************************************************************************
        public int SetExplicitErrMessage(byte revF)
        {
            switch (revF)
            {
                case 0: strLastErrMessage = "";		//no error
                    return 0;
                case 2: strLastErrMessage = "[ERROR  2] resources unavailable"; break;
                case 8: strLastErrMessage = "[ERROR  8] service not avaliable"; break;
                case 9: strLastErrMessage = "[ERROR  9] invalid attribute value"; break;
                case 11: strLastErrMessage = "[ERROR 11] already in request mode"; break;
                case 12: strLastErrMessage = "[ERROR 12] object state conflict"; break;
                case 14: strLastErrMessage = "[ERROR 14] attribute not settable"; break;
                case 15: strLastErrMessage = "[ERROR 15] a permission check failed"; break;
                case 16: strLastErrMessage = "[ERROR 16] state conflict"; break;
                case 17: strLastErrMessage = "[ERROR 17] no response from the network device"; break;
                case 19: strLastErrMessage = "[ERROR 19] not enough data"; break;
                case 20: strLastErrMessage = "[ERROR 20] attribute not supported"; break;
                case 21: strLastErrMessage = "[ERROR 21] too much data"; break;
                case 22: strLastErrMessage = "[ERROR 22] object does not exists"; break;
                case 23: strLastErrMessage = "[ERROR 23] reply data too large"; break;
                case 48: strLastErrMessage = "[ERROR 48] device not configured, Explicit not established"; break;
                case 50: strLastErrMessage = "[ERROR 50] format error in response telegram"; break;
                case 54: strLastErrMessage = "[ERROR 54] another get or set command still active"; break;
                case 55: strLastErrMessage = "[ERROR 55] MAC ID out of range"; break;
                case 57: strLastErrMessage = "[ERROR 57] sequence error in fragmented"; break;
                case 200: strLastErrMessage = "[ERROR 200] not confiqured no data base found"; break;
                default: strLastErrMessage = "[ERROR] unknown !"; break;
            }
            bLastErr = TRUE;
            return ERR_COMMUNICATION;	//=-5
        }

        //**************************************************************
        //		Device Message Box state 알아보는 함수
        //**************************************************************
        public ushort GetMsgBoxStateD(ushort dev_msgbox, ushort host_msgbox)
        {
            short sRet;
            sRet = DevGetMBXState(usBoardNumber, ref dev_msgbox, ref host_msgbox);
            if (sRet != DRV_NO_ERROR)
                return 2020;		//2020 은 Device 드라이버 message box 에러 메시지
            else
                return dev_msgbox;
        }

        //**************************************************************
        //		Device Message Box state 알아보는 함수
        //**************************************************************
        public ushort GetMsgBoxStateH(ushort dev_msgbox, ushort host_msgbox)
        {
            short sRet;
            sRet = DevGetMBXState(usBoardNumber, ref dev_msgbox, ref host_msgbox);
            if (sRet != DRV_NO_ERROR)
                return 2021;		//2021 은 Host 드라이버 message box 에러 메시지
            else
                return host_msgbox;
        }

        //***************************************************************************************
        // Function		Diagnostic()
        //***************************************************************************************
        public int Diagnostic(byte Device_addr, ref MSG_STRUC p_tReceiveMessage, byte cnxnIns)
        {
            short sRet;
            ushort usSize = 288;

            MSG_STRUC tSendMessage;
            tSendMessage.data = new byte[255];
            tSendMessage.dummy = new byte[25];

            bLastErr = FALSE;
            tSendMessage.rx = 3;
            tSendMessage.tx = 16;
            tSendMessage.ln = 8;
            tSendMessage.nr = 0;
            tSendMessage.a = 0;
            tSendMessage.f = 0;
            tSendMessage.b = 66;
            tSendMessage.e = 0;
            tSendMessage.data[0] = Device_addr;
            tSendMessage.data[1] = 0;
            tSendMessage.data[2] = 0;
            tSendMessage.data[3] = 0;
            tSendMessage.data[4] = 0;
            tSendMessage.data[5] = 0;
            tSendMessage.data[6] = 0;
            tSendMessage.data[7] = 0;

            //****************************
            //* send message box
            //****************************
            sRet = DevPutMessage(usBoardNumber, ref tSendMessage, 500);
            int retry = 3;
            while ((retry != 0) && (sRet == DRV_DEV_PUT_TIMEOUT))
            {
                sRet = DevPutMessage(usBoardNumber, ref tSendMessage, 500);
                --retry;
            }
            if (sRet != DRV_NO_ERROR)
                return ERR_DEVICE_DRIVER;

            //****************************
            //* receive message box
            //****************************
            sRet = DevGetMessage(usBoardNumber, ref p_tReceiveMessage, 500);
            retry = 3;
            while ((retry != 0) && (sRet == DRV_DEV_GET_TIMEOUT))
            {
                sRet = DevGetMessage(usBoardNumber, ref p_tReceiveMessage, 500);
                --retry;
            }

            //****************************
            //* check received message
            if (p_tReceiveMessage.f != 0)
                return SetExplicitErrMessage(p_tReceiveMessage.f);

            if (sRet != DRV_NO_ERROR)
                return ERR_DEVICE_DRIVER;

            if (p_tReceiveMessage.data[9] == 5)
                return WAIT_CONNECTION;

            if (cnxnIns == CNXN_EXPLICIT)
            {
                if ((p_tReceiveMessage.data[8] == 0)
                    //&&	(p_tReceiveMessage.data[10] == 0)
                    //&&	(p_tReceiveMessage.data[11] == 0)
                    //&&	(p_tReceiveMessage.data[12] == 0)
                    //&&	(ReceiveMessage.data[13] == 0)
                    //&&	(p_tReceiveMessage.data[14] == 0)
                    && (p_tReceiveMessage.data[0] == Device_addr))
                    return DRV_NO_ERROR;	//SUCCESS communication
                else
                    return ERR_COMMUNICATION;
            }
            else if (cnxnIns == CNXN_IO)
            {
                if ((p_tReceiveMessage.data[8] == 0)
                    && ((p_tReceiveMessage.data[9] == 22) || (p_tReceiveMessage.data[9] == 23)
                    || (p_tReceiveMessage.data[9] == 25) || (p_tReceiveMessage.data[9] == 27))
                    && (p_tReceiveMessage.data[10] == 0)
                    && (p_tReceiveMessage.data[11] == 0)
                    && (p_tReceiveMessage.data[12] == 0)
                    //&&	(p_tReceiveMessage.data[13] == 0)
                    && (p_tReceiveMessage.data[14] == 0)
                    && (p_tReceiveMessage.data[0] == Device_addr))
                    return DRV_NO_ERROR;	//SUCCESS communication
                else
                    return ERR_COMMUNICATION;
            }
            else
                return DRV_NO_ERROR;		//SUCCESS communication
        }

        //***************************************************************************************
        // Function		CreateCommDrive()
        // 통신 회선을 연다.
        //**************************************************************************************
        public bool CreateCommDrive(ushort BoardNum)
        {
            short sRet;						/* Return value */

            usBoardNumber = BoardNum;
            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Open the driver */
            sRet = DevOpenDriver(usBoardNumber);
            if (sRet != DRV_NO_ERROR) // #define DRV_NO_ERROR 0
                return false;

            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Initialize board */
            sRet = DevInitBoard(usBoardNumber, 0);
            if (sRet != DRV_NO_ERROR)
                return false;

            sRet = DevSetHostState(usBoardNumber, HOST_READY, 1000);
            if (sRet != DRV_NO_ERROR)
                return false;

            //gss1 deleted
            //sRet = DevReset( usBoardNumber, // Device number
            //                 WARMSTART,     // Reset mode, Warmstart
            //                 8000L);        // Timeout  8000 ms

            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Reset board so it can take the parameters */
            if (sRet != DRV_NO_ERROR)
                return false;

            return true;
        }

        //***************************************************************************************
        // Function		DeleteCommDrive()
        // 통신 회선을 닫는다.
        //***************************************************************************************
        public void DeleteCommDrive()
        {
            short sRet;						/* Return value */

            sRet = DevSetHostState(usBoardNumber, HOST_NOT_READY, 1000);

            if (sRet != DRV_NO_ERROR) System.Diagnostics.Debug.WriteLine("DeleteCommDrive 실패");
            /* Close communication */
            sRet = DevExitBoard(usBoardNumber); /* Device number  */
            if (sRet != DRV_NO_ERROR) System.Diagnostics.Debug.WriteLine("DeleteCommDrive 실패");
            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Close Driver */
            sRet = DevCloseDriver(usBoardNumber);

            if (sRet != DRV_NO_ERROR) System.Diagnostics.Debug.WriteLine("DeleteCommDrive 실패");
        }

        //********************************************
        // Function		InitIOBuffer()
        //********************************************
        public void InitIOBuffer()
        {
            int i;
            for (i = 0; i < MAX_IO_BUFFER; i++)
            {
                tIOSendData[i] = 0;		/* Buffer for send data */
                tIORecvData[i] = 0;		/* Buffer for receive data */
            }
        }

        //***************************************************************************************
        // Function		StartScan()
        //***************************************************************************************
        public bool StartScan()
        {
            short sRet;						/* Return value */

            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Signal board, application is running */
            //	Set/Clears the information bit for host is running
            if ((_ = DevSetHostState(usBoardNumber,				    /* DeviceNumber        */
                                            HOST_READY,					/* Mode                */
                                            0L)) != DRV_NO_ERROR)		/* Pointer to user buffer */
                return false;

            /* ========================================================================= */
            /* Test for ExchangeIO                                                       */
            /* ========================================================================= */
            /* Test if IO-Communication is available */
            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Read the mode of the IO-Communication, 0 = MODE UNKNOWN */
            sRet = DevGetInfo(usBoardNumber,					/* DeviceNumber        */
                                //GET_IO_INFO,					/* InfoArea            */
                                /*(ushort)Marshal.SizeOf(tIoInfo.GetType()),	*/				/* Size of bytes to read */
                                ref tIoInfo);					/* Pointer to user buffer */

            if (sRet != DRV_NO_ERROR)
                return false;

            return true;
        }

        //*********************************************
        // Function		StopScan()
        //*********************************************
        public bool StopScan()
        {
            short sRet;						/* Return value */

            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Signal board, application is not running */
            sRet = DevSetHostState(usBoardNumber,				/* DeviceNumber        */
                                    HOST_NOT_READY,				/* Mode                */
                                    0L);
            if (sRet != DRV_NO_ERROR)		/* Pointer to user buffer */
                return false;
            else
                return true;
        }

        //***************************************************************************************
        // Function		ExchangeIOData()
        //***************************************************************************************
        //public bool ExchangeIOData(ushort inpOffset, ushort inpByteSize, ushort outpOffset, ushort outpByteSize)
        //{
        //    /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
        //    /* Run ExchangeIO */
        //    if (DevExchangeIO(  usBoardNumber,
        //                        outpOffset,					/* usSendOffset    */
        //                        outpByteSize,				/* usSendSize      */
        //                        ref tIOSendData[outpOffset],	/* *pvSendData     */
        //                        inpOffset,					/* usReceiveOffset */
        //                        inpByteSize,				/* usReceiveSize   */
        //                        ref tIORecvData[inpOffset],	/* *pvReceiveData  */
        //                        100L) != DRV_NO_ERROR)	    /* ulTimeout       */
        //        return false;
        //    else
        //        return true;
        //}

        public bool ExchangeIOData(ushort inpOffset, ushort inpByteSize, ushort outpOffset, ushort outpByteSize)
        {
            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
            /* Run ExchangeIO */
            byte[] dataSend = new byte[inpByteSize];
            byte[] dataRecv = new byte[inpByteSize];
            if (DevExchangeIO(usBoardNumber,
                                outpOffset,					/* usSendOffset    */
                                outpByteSize,				/* usSendSize      */
                                ref dataSend,	/* *pvSendData     */
                                inpOffset,					/* usReceiveOffset */
                                inpByteSize,				/* usReceiveSize   */
                                ref dataRecv,	/* *pvReceiveData  */
                                100) != DRV_NO_ERROR)	    /* ulTimeout       */
                return false;
            else
                return true;
        }

        public bool Initialize()
        {
            bool Success;
            try
            {
                byte byBoardNum = 0;
                if (!CreateCommDrive(byBoardNum)) Success = false;
                else
                {
                    TaskData ucTaskState = new TaskData();
                    short sRet = DevGetTaskState(byBoardNum, 2, 64, ref ucTaskState);
                    if (sRet != 0) Success = false;
                    else Success = true;
                }
            }
            catch (Exception ex) { Success = false; ExceptionEventMehtod(ex); }
            IsInitialized = Success;
            return Success;
        }

        public void Dispose()
        {
            DeleteCommDrive();
        }
      
        public void SetBufferCount(int pInCnt, int pOutCnt)
        {
            BitXBuffer = new byte[pInCnt / 8];
            BitYBuffer = new byte[pOutCnt / 8];
        }

        //#region # Signal GET & SET (Only one) #
        ///// <summary>
        ///// 인풋 상태 하나를 리턴
        ///// </summary>
        ///// <param name="Number">인풋 번호</param>
        ///// <returns></returns>
        //public bool GetInputOnlyOne(int Number)
        //{
        //    ushort ADDR = (ushort)(Number / 8);
        //    ushort Bit = (ushort)(Number % 8);

        //    if (BufferMode)
        //    {
        //        return Utillity.cBitCalculate.GetBit(InBuffer[ADDR], Bit);
        //    }
        //    else
        //    {
        //        byte[] RecvDat = new byte[2];
        //        /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
        //        /* Run ExchangeIO */
        //        if (DevExchangeIO(usBoardNumber,
        //                            0,					/* usSendOffset    */
        //                            0,				/* usSendSize      */
        //                            ref RecvDat[0],	/* *pvSendData     */
        //                            ADDR,					/* usReceiveOffset */
        //                            1,				/* usReceiveSize   */
        //                            ref RecvDat[0],	/* *pvReceiveData  */
        //                            100L) == DRV_NO_ERROR)	    /* ulTimeout       */
        //        {
        //            byte b = 0x01;
        //            b = (byte)(b << Bit);
        //            return (RecvDat[0] & b) > 0;
        //        }
        //        else throw new Exception("I/O Read Fail");
        //    }
        //}

        ///// <summary>
        ///// 아웃풋 상태 하나를 리턴
        ///// </summary>
        ///// <param name="pNumber">아웃풋 번호</param>
        ///// <returns></returns>
        //public bool GetOutputOnlyOne(int pNumber)
        //{
        //    if (BufferMode)
        //    {
        //        return Utillity.cBitCalculate.GetBit(OutBuffer, pNumber);
        //    }
        //    else
        //    {
        //        ushort ADDR = (ushort)(pNumber / 8);
        //        ushort Bit = (ushort)(pNumber % 8);

        //        byte[] RecvDat = new byte[2];
        //        /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
        //        /* Run ExchangeIO */
        //        short v = DevReadSendData(usBoardNumber,
        //                            ADDR,					/* usReceiveOffset */
        //                            1,				/* usReceiveSize   */
        //                            ref RecvDat[0]	/* *pvReceiveData  */
        //                           );	    /* ulTimeout       */
        //        byte b = 0x01;
        //        b = (byte)(b << Bit);
        //        return (RecvDat[0] & b) > 0;
        //    }

        //}

        ///// <summary>
        ///// 아웃풋 상태 하나를 변경
        ///// </summary>
        ///// <param name="pNumber"></param>
        ///// <param name="pOn"></param>
        ///// <returns></returns>
        //public bool SetOutputOnlyOne(int pNumber, bool pOn)
        //{
        //    ushort ADDR = (ushort)(pNumber / 8);
        //    ushort Bit = (ushort)(pNumber % 8);

        //    if (BufferMode)
        //    {
        //        lock (OutBuffer)
        //        {
        //            OutBuffer[ADDR] = Utillity.cBitCalculate.SetBit(OutBuffer[ADDR], Bit, pOn);
        //        }
        //        return true;
        //    }
        //    else
        //    {
        //        lock (m_lock)
        //        {
        //            byte[] RecvDat = new byte[2];
        //            /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
        //            /* Run ExchangeIO */
        //            if (DevReadSendData(usBoardNumber,
        //                                ADDR,					/* usReceiveOffset */
        //                                1,				/* usReceiveSize   */
        //                                ref RecvDat[0]	/* *pvReceiveData  */
        //                               ) == DRV_NO_ERROR)	    /* ulTimeout       */
        //            {
        //                StringBuilder s = new StringBuilder(Convert.ToString(RecvDat[0], 2));

        //                for (int i = s.Length; i < 8; i++) s.Insert(0, "0");
        //                s[s.Length - Bit - 1] = pOn ? '1' : '0';

        //                byte[] SendDat = new byte[2];

        //                SendDat[0] = Convert.ToByte(s.ToString(), 2);

        //                /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
        //                /* Run ExchangeIO */
        //                short u =DevExchangeIO(usBoardNumber,
        //                                    ADDR,					/* usSendOffset    */
        //                                    1,				/* usSendSize      */
        //                                    ref SendDat[0],	/* *pvSendData     */
        //                                    0,					/* usReceiveOffset */
        //                                    0,				/* usReceiveSize   */
        //                                    ref RecvDat[0],	/* *pvReceiveData  */
        //                                    100L) ;
        //                if (u!= DRV_NO_ERROR)	    /* ulTimeout       */
        //                {
        //                    return false;
        //                }
        //                else
        //                {
        //                    bool r = Convert.ToBoolean(GetOutputOnlyOne(Convert.ToInt32(pNumber))) == pOn;
        //                    return r;
        //                }

        //            }
        //            else return false;
        //        }
        //    }
        //}
        //#endregion

        //public byte[] GetInput(int pStartAddr, int pCount)
        //{
        //    ushort OutCount = 0;

        //    if (BufferMode)
        //    {
        //        OutCount = (ushort)(OutBuffer.Length / 8);
        //    }

        //    ushort Addr = (ushort)(pStartAddr / 8);
        //    ushort Count = (ushort)(pCount / 8);

        //    byte[] RecvDat = new byte[Count];

        //    /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
        //    /* Run ExchangeIO */
        //    if (DevExchangeIO(usBoardNumber,
        //                        0,					/* usSendOffset    */
        //                        OutCount,				/* usSendSize      */
        //                        ref RecvDat[0],	/* *pvSendData     */
        //                        Addr,					/* usReceiveOffset */
        //                        Count,				/* usReceiveSize   */
        //                        ref RecvDat[0],	/* *pvReceiveData  */
        //                        100L) == DRV_NO_ERROR)	    /* ulTimeout       */
        //    {
        //        InBuffer = RecvDat;
        //        return RecvDat;
        //    }
        //    else throw new Exception("I/O Read Fail");

        //}


        //public byte[] GetOutput(int pStartAddr, int pCount)
        //{
        //    if (BufferMode)
        //    {
        //        int Count = pCount / 8;

        //        if (pCount % 8 != 0) Count = Count + 1;

        //        int startModuleAddr = pStartAddr / 8;

        //        byte[] RecvDat = new byte[Count];

        //        Array.Copy(OutBuffer, startModuleAddr, RecvDat, 0, Count);

        //        return RecvDat;
        //    }
        //    else
        //    {
        //        ushort Addr = (ushort)(pStartAddr / 8);
        //        ushort Count = (ushort)(pCount / 8);

        //        byte[] RecvDat = new byte[Count];
        //        /* - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - */
        //        /* Run ExchangeIO */
        //        short v = DevReadSendData(usBoardNumber,
        //                            Addr,					/* usReceiveOffset */
        //                            Count,				/* usReceiveSize   */
        //                            ref RecvDat[0]	/* *pvReceiveData  */
        //                           );	    /* ulTimeout       */

        //        return RecvDat;
        //    }
        //}

        //public void SetOutput(int pStartAddr, byte[] pValue)
        //{

        //}

        public override void Update()
        {
            if (BitXBuffer == null || BitYBuffer == null) return;
            byte[] newInBit = new byte[BitXBuffer.Length];
            byte[] newOutBit = new byte[BitYBuffer.Length];
            //if (Read(newInBit)) UpdateX(newInBit, null);
            //Write(BitYBuffer);

            _updateSemaphoreSlim.WaitAsync();

            // Updates the status of the input io and sets the status of the output io
            // at approximately 10ms intervals.
            newOutBit = BitYBuffer;
            short ret = DevExchangeIO(0,
                    0, (ushort)BitYBuffer.Length, ref newOutBit,
                    0, (ushort)BitXBuffer.Length, ref newInBit, 100);
            BitXBuffer = newInBit;
            UpdateX(newInBit, null);

                switch (ret)
                {
                    case DRV_NO_ERROR:
                        break;
                    //case DRV_DMA_TIMEOUT_CH4:
                    //case DRV_DMA_TIMEOUT_CH5:
                    //case DRV_DMA_TIMEOUT_CH6:
                    //    {
                    //        Log.Add(Log.Type.Exception, "DeviceNet Time Out Error.");
                    //    }
                        //break;
                    default:
                        break;
                }

            _updateSemaphoreSlim.Release();

            base.Update();
        }
    }
}