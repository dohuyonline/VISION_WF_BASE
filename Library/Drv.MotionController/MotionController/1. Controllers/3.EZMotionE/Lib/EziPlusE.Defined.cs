using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

using MotionController;

namespace FASTECH.EziPluseE
{
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0044:읽기 전용 한정자 추가", Justification = "<보류 중>")]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0059:불필요한 값 할당", Justification = "<보류 중>")]
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:명명 스타일", Justification = "<보류 중>")]
	public partial class EziPlusE
	{
		////------------------------------------------------------------------
		////                 Device Type Defines.
		////------------------------------------------------------------------
		//#ifndef DEVTYPE_EZI_SERVO2_PLUS_E_ST
		//#define	DEVTYPE_EZI_SERVO2_PLUS_E_ST			100
		//#define DEVNAME_EZI_SERVO2_PLUS_E_ST			"Ezi-SERVO II Plus-R-ST"
		//#endif
		public const byte DEVTYPE_EZI_SERVO2_PLUS_E_ST = 100;
		public const string DEVNAME_EZI_SERVO2_PLUS_E_ST = "Ezi-SERVO II Plus-E-ST";

		//#ifndef DEVTYPE_S_SERVO_PLUS_E_ST
		//#define	DEVTYPE_S_SERVO_PLUS_E_ST				102
		//#define DEVNAME_S_SERVO_PLUS_E_ST				"S-SERVO Plus-R-ST"
		//#endif
		public const byte DEVTYPE_S_SERVO_PLUS_E_ST = 102;
		public const string DEVNAME_S_SERVO_PLUS_E_ST = "S-SERVO Plus-E-ST";

		////------------------------------------------------------------------
		////                 Device Type Defines. (Ezi-IO)
		////------------------------------------------------------------------

		//#ifndef DEVTYPE_EZI_IO_PLUS_E_IN16
		//#define	DEVTYPE_EZI_IO_PLUS_E_IN16			150
		//#define DEVNAME_EZI_IO_PLUS_E_IN16			"Ezi-IO Plus-E-IN16"
		//#endif
		public const byte DEVTYPE_EZI_IO_PLUS_E_IN16 = 150;
		public const string DEVNAME_EZI_IO_PLUS_E_IN16 = "Ezi-IO Plus-E-IN16";

		//#ifndef DEVTYPE_EZI_IO_PLUS_E_OUT16
		//#define	DEVTYPE_EZI_IO_PLUS_E_OUT16			160
		//#define DEVNAME_EZI_IO_PLUS_E_OUT16			"Ezi-IO Plus-E-OUT16"
		//#endif
		public const byte DEVTYPE_EZI_IO_PLUS_E_OUT16 = 160;
		public const string DEVNAME_EZI_IO_PLUS_E_OUT16 = "Ezi-IO Plus-E-OUT16";

		//#ifndef DEVTYPE_EZI_IO_PLUS_R_I8O8
		//#define	DEVTYPE_EZI_IO_PLUS_R_I8O8			155
		//#define DEVNAME_EZI_IO_PLUS_R_I8O8			"Ezi-IO Plus-R-I8O8"
		//#endif
		public const byte DEVTYPE_EZI_IO_PLUS_E_I8O8 = 155;
		public const string DEVNAME_EZI_IO_PLUS_E_I8O8 = "Ezi-IO Plus-E-I8O8";

		////------------------------------------------------------------------
		////                 Device Type Defines. (Etc)
		////------------------------------------------------------------------
		//#define DEVTYPE_BOOT_ROM						0xFF
		//#define DEVTYPE_BOOT_ROM_2					0xFE

		////------------------------------------------------------------------
		////                 Motion Direction Defines.
		////------------------------------------------------------------------

		//static const int	DIR_INC = 1;
		//static const int	DIR_DEC = 0;
		public const int DIR_INC = 1;
		public const int DIR_DEC = 0;

		////------------------------------------------------------------------
		////                 Axis Status Flag Defines.
		////------------------------------------------------------------------

		//static const int	MAX_AXIS_STATUS		= 32;
		public const byte MAX_AXIS_STATUS = 32;

		////------------------------------------------------------------------
		////           GetAllStatusEx Function
		////------------------------------------------------------------------

		//#define ALLSTATUSEX_ITEM_COUNT		12
		public const byte ALLSTATUSEX_ITEM_COUNT = 12;

		//#define STATUSEX_TYPE_NONE			0
		//#define STATUSEX_TYPE_INPUT			1
		//#define STATUSEX_TYPE_OUTPUT		2
		//#define STATUSEX_TYPE_AXISSTATUS	3
		//#define STATUSEX_TYPE_CMDPOS		4
		//#define STATUSEX_TYPE_ACTPOS		5
		//#define STATUSEX_TYPE_ACTVEL		6
		//#define STATUSEX_TYPE_POSERR		7
		//#define STATUSEX_TYPE_PTNO			8
		//#define STATUSEX_TYPE_ALARMTYPE		9
		//#define STATUSEX_TYPE_TEMPERATURE	10
		//#define STATUSEX_TYPE_CURRENT		11
		//#define STATUSEX_TYPE_LOAD			12
		//#define STATUSEX_TYPE_PEAKLOAD		13
		//#define STATUSEX_TYPE_ENCVEL		14
		//#define STATUSEX_TYPE_INPUT_HIGH	15
		//#define STATUSEX_TYPE_PTNO_RUNNING	16
		public const byte STATUSEX_TYPE_NONE = 0;
		public const byte STATUSEX_TYPE_INPUT = 1;
		public const byte STATUSEX_TYPE_OUTPUT = 2;
		public const byte STATUSEX_TYPE_AXISSTATUS = 3;
		public const byte STATUSEX_TYPE_CMDPOS = 4;
		public const byte STATUSEX_TYPE_ACTPOS = 5;
		public const byte STATUSEX_TYPE_ACTVEL = 6;
		public const byte STATUSEX_TYPE_POSERR = 7;
		public const byte STATUSEX_TYPE_PTNO = 8;
		public const byte STATUSEX_TYPE_ALARMTYPE = 9;
		public const byte STATUSEX_TYPE_TEMPERATURE = 10;
		public const byte STATUSEX_TYPE_CURRENT = 11;
		public const byte STATUSEX_TYPE_LOAD = 12;
		public const byte STATUSEX_TYPE_PEAKLOAD = 13;
		public const byte STATUSEX_TYPE_ENCVEL = 14;
		public const byte STATUSEX_TYPE_INPUT_HIGH = 15;
		public const byte STATUSEX_TYPE_PTNO_RUNNING = 16;

		////------------------------------------------------------------------
		////                 Input/Output Assigning Defines.
		////------------------------------------------------------------------

		//static const BYTE	LEVEL_LOW_ACTIVE	= 0;
		//static const BYTE	LEVEL_HIGH_ACTIVE	= 1;
		public const byte LEVEL_LOW_ACTIVE = 0;
		public const byte LEVEL_HIGH_ACTIVE = 1;

		//static const BYTE	IN_LOGIC_NONE	= 0;
		//static const BYTE	OUT_LOGIC_NONE	= 0;
		public const byte IN_LOGIC_NONE = 0;
		public const byte OUT_LOGIC_NONE = 0;

		////------------------------------------------------------------------
		////                 POSITION TABLE Defines.
		////------------------------------------------------------------------

		//static const WORD	MAX_LOOP_COUNT	= 100;
		//static const WORD	MAX_WAIT_TIME	= 60000;
		public const ushort MAX_LOOP_COUNT = 100;
		public const ushort MAX_WAIT_TIME = 60000;

		//static const WORD	PUSH_RATIO_MIN	= 20;
		//static const WORD	PUSH_RATIO_MAX	= 90;
		public const ushort PUSH_RATIO_MIN = 20;
		public const ushort PUSH_RATIO_MAX = 90;

		//static const DWORD	PUSH_SPEED_MIN	= 1;
		//static const DWORD	PUSH_SPEED_MAX	= 100000;
		public const uint PUSH_SPEED_MIN = 1;
		public const uint PUSH_SPEED_MAX = 100000;

		//static const DWORD	PUSH_PULSECOUNT_MIN	= 1;
		//static const DWORD	PUSH_PULSECOUNT_MAX	= 10000;
		public const uint PUSH_PULSECOUNT_MIN = 1;
		public const uint PUSH_PULSECOUNT_MAX = 10000;

		//typedef enum
		//{
		//    CMD_ABS_LOWSPEED = 0,
		//    CMD_ABS_HIGHSPEED,
		//    CMD_ABS_HIGHSPEEDDECEL,
		//    CMD_ABS_NORMALMOTION,
		//    CMD_INC_LOWSPEED,
		//    CMD_INC_HIGHSPEED,
		//    CMD_INC_HIGHSPEEDDECEL,
		//    CMD_INC_NORMALMOTION,
		//    CMD_MOVE_ORIGIN,
		//    CMD_COUNTERCLEAR,
		//    CMD_PUSH_ABSMOTION,
		//    CMD_STOP,

		//    CMD_MAX_COUNT,

		//    CMD_NO_COMMAND = 0xFFFF,
		//} COMMAND_LIST;

		public const ushort CMD_ABS_LOWSPEED = 0;
		public const ushort CMD_ABS_HIGHSPEED = 1;
		public const ushort CMD_ABS_HIGHSPEEDDECEL = 2;
		public const ushort CMD_ABS_NORMALMOTION = 3;
		public const ushort CMD_INC_LOWSPEED = 4;
		public const ushort CMD_INC_HIGHSPEED = 5;
		public const ushort CMD_INC_HIGHSPEEDDECEL = 6;
		public const ushort CMD_INC_NORMALMOTION = 7;
		public const ushort CMD_MOVE_ORIGIN = 8;
		public const ushort CMD_COUNTERCLEAR = 9;
		public const ushort CMD_PUSH_ABSMOTION = 10;
		public const ushort CMD_STOP = 11;

		public const ushort CMD_MAX_COUNT = 12;

		public const ushort CMD_NO_COMMAND = 0xFFFF;

		//#ifndef	DEFINE_ITEM_NODE
		//#define DEFINE_ITEM_NODE

		//typedef union
		//{
		//    WORD	wBuffer[32];		// 64 bytes

		//    struct
		//    {
		//        LONG	lPosition;

		//        DWORD	dwStartSpd;
		//        DWORD	dwMoveSpd;

		//        WORD	wAccelTime;
		//        WORD	wDecelTime;

		//        WORD	wCommand;
		//        WORD	wWaitTime;
		//        WORD	wContinuous;
		//        WORD	wBranch;

		//        WORD	wCond_branch0;
		//        WORD	wCond_branch1;
		//        WORD	wCond_branch2;
		//        WORD	wLoopCount;
		//        WORD	wBranchAfterLoop;
		//        WORD	wPTSet;
		//        WORD	wLoopCountCLR;

		//        WORD	bCheckInpos;		// 0 : Check Inpos, 1 : Don't Check.

		//        LONG	lTriggerPos;
		//        WORD	wTriggerOnTime;

		//        WORD	wPushRatio;
		//        DWORD	dwPushSpeed;
		//        LONG	lPushPosition;
		//        WORD	wPushMode;
		//    };
		//} ITEM_NODE, *LPITEM_NODE;

		public const ushort OFFSET_POSITION = 0;
		public const ushort OFFSET_LOWSPEED = 4;
		public const ushort OFFSET_HIGHSPEED = 8;
		public const ushort OFFSET_ACCELTIME = 12;
		public const ushort OFFSET_DECELTIME = 14;
		public const ushort OFFSET_COMMAND = 16;
		public const ushort OFFSET_WAITTIME = 18;
		public const ushort OFFSET_CONTINUOUS = 20;
		public const ushort OFFSET_JUMPTABLENO = 22;
		public const ushort OFFSET_JUMPPT0 = 24;
		public const ushort OFFSET_JUMPPT1 = 26;
		public const ushort OFFSET_JUMPPT2 = 28;
		public const ushort OFFSET_LOOPCOUNT = 30;
		public const ushort OFFSET_LOOPJUMPTABLENO = 32;
		public const ushort OFFSET_PTSET = 34;
		public const ushort OFFSET_LOOPCOUNTCLEAR = 36;
		public const ushort OFFSET_CHECKINPOSITION = 38;
		public const ushort OFFSET_TRIGGERPOSITION = 40;
		public const ushort OFFSET_TRIGGERONTIME = 44;
		public const ushort OFFSET_PUSHRATIO = 46;
		public const ushort OFFSET_PUSHSPEED = 48;
		public const ushort OFFSET_PUSHPOSITION = 52;
		public const ushort OFFSET_PUSHMODE = 56;

		public const ushort OFFSET_BLANK = 58;

		public class ITEM_NODE
		{
            
            byte[] buffer;

			public const int BUFF_SIZE = 64;

			public ITEM_NODE()
			{
				buffer = new byte[BUFF_SIZE];
			}

			public void copyfrom(byte[] data)
			{
				int size = (data.GetLength(0) < BUFF_SIZE) ? data.GetLength(0) : BUFF_SIZE;
				Buffer.BlockCopy(data, 0, buffer, 0, size);
			}

			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < BUFF_SIZE) ? data.GetLength(0) : BUFF_SIZE;
				Buffer.BlockCopy(buffer, 0, data, 0, size);
			}

			public void Clear()
			{
				for (int i = 0; i < BUFF_SIZE; i++)
					buffer[i] = 0;

				wCommand = ushort.MaxValue;
				//lPosition = 0;
				//dwStartSpd = 0;
				//dwMoveSpd = 0;
				//wAccelTime = 0;
				//wDecelTime = 0;
				//wWaitTime = 0;
				//wContinuous = 0;
				wBranch = ushort.MaxValue;
				wCond_branch0 = ushort.MaxValue;
				wCond_branch1 = ushort.MaxValue;
				wCond_branch2 = ushort.MaxValue;
				//wLoopCount = 0;
				wBranchAfterLoop = ushort.MaxValue;
				//wPTSet = 0;
				wLoopCountCLR = ushort.MaxValue;
				//bCheckInpos = 0;
				//lTriggerPos = 0;
				//wTriggerOnTime = 0;
				//wPushRatio = 0;
				//dwPushSpeed = 0;
				//lPushPosition = 0;
				//wPushMode = 0;
			}

			public int lPosition
			{
				get { return BitConverter.ToInt32(buffer, OFFSET_POSITION); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_POSITION, 4); }
			}

			public uint dwStartSpd
			{
				get { return BitConverter.ToUInt32(buffer, OFFSET_LOWSPEED); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_LOWSPEED, 4); }
			}

			public uint dwMoveSpd
			{
				get { return BitConverter.ToUInt32(buffer, OFFSET_HIGHSPEED); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_HIGHSPEED, 4); }
			}

			public ushort wAccelTime
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_ACCELTIME); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_ACCELTIME, 2); }
			}

			public ushort wDecelTime
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_DECELTIME); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_DECELTIME, 2); }
			}

			public ushort wCommand
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_COMMAND); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_COMMAND, 2); }
			}

			public ushort wWaitTime
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_WAITTIME); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_WAITTIME, 2); }
			}

			public ushort wContinuous
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_CONTINUOUS); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_CONTINUOUS, 2); }
			}

			public ushort wBranch
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_JUMPTABLENO); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_JUMPTABLENO, 2); }
			}

			public ushort wCond_branch0
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_JUMPPT0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_JUMPPT0, 2); }
			}

			public ushort wCond_branch1
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_JUMPPT1); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_JUMPPT1, 2); }
			}

			public ushort wCond_branch2
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_JUMPPT2); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_JUMPPT2, 2); }
			}

			public ushort wLoopCount
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_LOOPCOUNT); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_LOOPCOUNT, 2); }
			}

			public ushort wBranchAfterLoop
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_LOOPJUMPTABLENO); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_LOOPJUMPTABLENO, 2); }
			}

			public ushort wPTSet
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_PTSET); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_PTSET, 2); }
			}

			public ushort wLoopCountCLR
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_LOOPCOUNTCLEAR); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_LOOPCOUNTCLEAR, 2); }
			}

			public ushort bCheckInpos		// 0 : Check Inpos, 1 : Don't Check.
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_CHECKINPOSITION); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_CHECKINPOSITION, 2); }
			}

			public int lTriggerPos
			{
				get { return BitConverter.ToInt32(buffer, OFFSET_TRIGGERPOSITION); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_TRIGGERPOSITION, 4); }
			}

			public ushort wTriggerOnTime
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_TRIGGERONTIME); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_TRIGGERONTIME, 2); }
			}

			public ushort wPushRatio
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_PUSHRATIO); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_PUSHRATIO, 2); }
			}

			public uint dwPushSpeed
			{
				get { return BitConverter.ToUInt32(buffer, OFFSET_PUSHSPEED); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_PUSHSPEED, 4); }
			}

			public int lPushPosition
			{
				get { return BitConverter.ToInt32(buffer, OFFSET_PUSHPOSITION); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_PUSHPOSITION, 4); }
			}

			public ushort wPushMode
			{
				get { return BitConverter.ToUInt16(buffer, OFFSET_PUSHMODE); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, OFFSET_PUSHMODE, 2); }
			}
		}

		//#endif

		////------------------------------------------------------------------
		////                 EX Commands Option Defines.
		////------------------------------------------------------------------
		//#pragma pack(1)

		//typedef union
		//{
		//    BYTE	byBuffer[32];

		//    struct
		//    {
		//        union
		//        {
		//            DWORD dwOptionFlag;
		//            struct
		//            {
		//                unsigned BIT_IGNOREEXSTOP	: 1;

		//                unsigned BIT_USE_CUSTOMACCEL	: 1;
		//                unsigned BIT_USE_CUSTOMDECEL	: 1;

		//                //unsigned BITS_RESERVED	: 13;
		//            };
		//        } flagOption;

		//        WORD	wCustomAccelTime;
		//        WORD	wCustomDecelTime;

		//        //BYTE	buffReserved[24];
		//    };
		//} MOTION_OPTION_EX;
		public class MOTION_OPTION_EX
		{
			byte[] buffer;

			public const int BUFF_SIZE = 32;

			public MOTION_OPTION_EX()
			{
				buffer = new byte[BUFF_SIZE];
			}

			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < BUFF_SIZE) ? data.GetLength(0) : BUFF_SIZE;
				Buffer.BlockCopy(buffer, 0, data, 0, size);
			}

			public void Clear()
			{
				for (int i = 0; i < BUFF_SIZE; i++)
					buffer[i] = 0;
			}

			public int dwOptionFlag
			{
				get { return BitConverter.ToInt32(buffer, 0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 0, 4); }
			}

			public bool BIT_IGNOREEXSTOP
			{
				get { byte by; by = (byte)(buffer[0] & 0x01); return (by != 0); }
				set { byte by; by = (value) ? (byte)(buffer[0] | 0x01) : (byte)(buffer[0] & 0xFE); buffer[0] = by; }
			}

			public bool BIT_USE_CUSTOMACCEL
			{
				get { byte by; by = (byte)(buffer[0] & 0x02); return (by != 0); }
				set { byte by; by = (value) ? (byte)(buffer[0] | 0x02) : (byte)(buffer[0] & 0xFD); buffer[0] = by; }
			}

			public bool BIT_USE_CUSTOMDECEL
			{
				get { byte by; by = (byte)(buffer[0] & 0x04); return (by != 0); }
				set { byte by; by = (value) ? (byte)(buffer[0] | 0x04) : (byte)(buffer[0] & 0xFB); buffer[0] = by; }
			}

			public ushort wCustomAccelTime
			{
				get { return BitConverter.ToUInt16(buffer, 4); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 4, 2); }
			}

			public ushort wCustomDecelTime
			{
				get { return BitConverter.ToUInt16(buffer, 6); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 6, 2); }
			}
		}


		//typedef union
		//{
		//    BYTE	byBuffer[32];

		//    struct
		//    {
		//        union
		//        {
		//            DWORD dwOptionFlag;
		//            struct
		//            {
		//                unsigned BIT_IGNOREEXSTOP	: 1;
		//                unsigned BIT_USE_CUSTOMACCDEC	: 1;

		//                //unsigned BITS_RESERVED	: 14;
		//            };
		//        } flagOption;

		//        WORD	wCustomAccDecTime;

		//        //BYTE	buffReserved[26];
		//    };
		//} VELOCITY_OPTION_EX;
		public class VELOCITY_OPTION_EX
		{
			byte[] buffer;

			public const int BUFF_SIZE = 32;

			public VELOCITY_OPTION_EX()
			{
				buffer = new byte[BUFF_SIZE];
			}

			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < BUFF_SIZE) ? data.GetLength(0) : BUFF_SIZE;
				Buffer.BlockCopy(buffer, 0, data, 0, size);
			}

			public void Clear()
			{
				for (int i = 0; i < BUFF_SIZE; i++)
					buffer[i] = 0;
			}

			public int dwOptionFlag
			{
				get { return BitConverter.ToInt32(buffer, 0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 0, 4); }
			}

			public bool BIT_IGNOREEXSTOP
			{
				get { byte by; by = (byte)(buffer[0] & 0x01); return (by != 0); }
				set { byte by; by = (value) ? (byte)(buffer[0] | 0x01) : (byte)(buffer[0] & 0xFE); buffer[0] = by; }
			}

			public bool BIT_USE_CUSTOMACCDEC
			{
				get { byte by; by = (byte)(buffer[0] & 0x02); return (by != 0); }
				set { byte by; by = (value) ? (byte)(buffer[0] | 0x02) : (byte)(buffer[0] & 0xFD); buffer[0] = by; }
			}

			public ushort wCustomAccDecTime
			{
				get { return BitConverter.ToUInt16(buffer, 4); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 4, 2); }
			}
		}

		//#pragma pack()

		////------------------------------------------------------------------
		////                 Alarm Type Defines.
		////------------------------------------------------------------------
		//typedef enum
		//{
		//    ALARM_NONE = 0,

		//    /*  1 */ ALARM_OVERCURRENT,
		//    /*  2 */ ALARM_OVERSPEED,
		//    /*  3 */ ALARM_STEPOUT,
		//    /*  4 */ ALARM_OVERLOAD,
		//    /*  5 */ ALARM_OVERTEMPERATURE,
		//    /*  6 */ ALARM_OVERBACKEMF,
		//    /*  7 */ ALARM_MOTORCONNECT,
		//    /*  8 */ ALARM_ENCODERCONNECT,
		//    /*  9 */ ALARM_LOWMOTORPOWER,
		//    /* 10 */ ALARM_INPOSITION,
		//    /* 11 */ ALARM_SYSTEMHALT,
		//    /* 12 */ ALARM_ROMDEVICE,
		//    /* 13 */ ALARM_RESERVED0,
		//    /* 14 */ ALARM_HIGHINPUTVOLTAGE,
		//    /* 15 */ ALARM_POSITIONOVERFLOW,
		//    /* 16 */ ALARM_POSITIONCHANGED,

		//    MAX_ALARM_NUM
		//} ALARM_TYPE;

		public const ushort ALARM_NONE = 0;
		public const ushort ALARM_OVERCURRENT = 1;
		public const ushort ALARM_OVERSPEED = 2;
		public const ushort ALARM_STEPOUT = 3;
		public const ushort ALARM_OVERLOAD = 4;
		public const ushort ALARM_OVERTEMPERATURE = 5;
		public const ushort ALARM_OVERBACKEMF = 6;
		public const ushort ALARM_MOTORCONNECT = 7;
		public const ushort ALARM_ENCODERCONNECT = 8;
		public const ushort ALARM_LOWMOTORPOWER = 9;
		public const ushort ALARM_INPOSITION = 10;
		public const ushort ALARM_SYSTEMHALT = 11;
		public const ushort ALARM_ROMDEVICE = 12;
		//public const ushort ALARM_RESERVED0 = 0;
		public const ushort ALARM_HIGHINPUTVOLTAGE = 14;
		public const ushort ALARM_POSITIONOVERFLOW = 15;
		public const ushort ALARM_POSITIONCHANGED = 16;

		//static LPCTSTR ALARM_DESCRIPTION[MAX_ALARM_NUM] =
		//{
		//    NULL,
		//    /*  1 */ _T("Over Current"),
		//    /*  2 */ _T("Over Speed"),
		//    /*  3 */ _T("Position Tracking"),
		//    /*  4 */ _T("Over Load"),
		//    /*  5 */ _T("Over Temperature"),
		//    /*  6 */ _T("Over Back EMF"),
		//    /*  7 */ _T("No Motor Connect"),
		//    /*  8 */ _T("No Encoder Connect"),
		//    /*  9 */ _T("Low Motor Power"),
		//    /* 10 */ _T("Inposition Error"),
		//    /* 11 */ _T("System Halt"),
		//    /* 12 */ _T("ROM Device Error"),
		//    /* 13 */ NULL,
		//    /* 14 */ _T("High Input Voltage"),
		//    /* 15 */ _T("Position Overflow"),
		//    /* 16 */ _T("Position Changed")
		//};

		public static string[] ALARM_DESCRIPTION =
		{
			"Over Current",
			"Over Speed",
			"Position Tracking",
			"Over Load",
			"Over Temperature",
			"Over Back EMF",
			"No Motor Connect",
			"No Encoder Connect",
			"Low Motor Power",
			"Inposition Error",
			"System Halt",
			"ROM Device Error",
			"",
			"High Input Voltage",
			"Position Overflow",
			"Position Changed",
		};

		//#define MAX_ALARM_LOG		(30)
		public const ushort MAX_ALARM_LOG = 30;

		//typedef struct
		//{
		//    BYTE nAlarmCount;
		//    BYTE nAlarmLog[MAX_ALARM_LOG];
		//} ALARM_LOG;
		public class ALARM_LOG
		{
			byte[] buffer;

			public const int BUFF_SIZE = 31;

			public ALARM_LOG()
			{
				buffer = new byte[BUFF_SIZE];
			}

			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < BUFF_SIZE) ? data.GetLength(0) : BUFF_SIZE;
				Buffer.BlockCopy(data, 0, buffer, 0, size);
			}

			public void Clear()
			{
				for (int i = 0; i < BUFF_SIZE; i++)
					buffer[i] = 0;
			}

			public byte nAlarmCount
			{
				get { return buffer[0]; }
				set { buffer[0] = nAlarmCount; }
			}

			public byte nAlarmLog(uint index)
			{
				return (index < MAX_ALARM_LOG) ? buffer[index + 1] : (byte)0;
			}
		}

		////------------------------------------------------------------------
		////                 Drive Information Defines.
		////------------------------------------------------------------------
		//#pragma pack(1)

		//typedef struct _DRIVE_INFO
		//{
		//    unsigned short nVersionNo[4];	// Drive Version Number (Major Ver/Minor Ver/Bug fix/Build No.) (?)
		//    char sVersion[30];				// Drive Version string

		//    unsigned short nDriveType;		// Drive Model
		//    unsigned short nMotorType;		// Motor Model
		//    char sMotorInfo[20];			// Motor Info.(?)

		//    unsigned short nInPinNo;		// Input Pin Number
		//    unsigned short nOutPinNo;		// Output Pin Number

		//    unsigned short nPTNum;			// Position Table Item Number

		//    unsigned short nFirmwareType;	// Firmware Type Information
		//} DRIVE_INFO;

		//#pragma pack()
		public class DRIVE_INFO
		{
			byte[] buffer;

			public const int BUFF_SIZE = 70;

			public DRIVE_INFO()
			{
				buffer = new byte[BUFF_SIZE];
			}

			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < BUFF_SIZE) ? data.GetLength(0) : BUFF_SIZE;
				Buffer.BlockCopy(data, 0, buffer, 0, size);
			}

			public void Clear()
			{
				for (int i = 0; i < BUFF_SIZE; i++)
					buffer[i] = 0;
			}

			public ushort nVersionNo0	// Drive Version Number (Major Ver/Minor Ver/Bug fix/Build No.) (?)
			{
				get { return BitConverter.ToUInt16(buffer, 0); }
			}

			public ushort nVersionNo1	// Drive Version Number (Major Ver/Minor Ver/Bug fix/Build No.) (?)
			{
				get { return BitConverter.ToUInt16(buffer, 2); }
			}

			public ushort nVersionNo2	// Drive Version Number (Major Ver/Minor Ver/Bug fix/Build No.) (?)
			{
				get { return BitConverter.ToUInt16(buffer, 4); }
			}

			public ushort nVersionNo3	// Drive Version Number (Major Ver/Minor Ver/Bug fix/Build No.) (?)
			{
				get { return BitConverter.ToUInt16(buffer, 6); }
			}

			public string sVersion		// Drive Version string
			{
				get
				{
					byte[] byVal = new byte[30];
					int index;

					for (index = 0; index < 30; index++)
					{
						if (buffer[8 + index] == 0x00)
							break;
					}

					Buffer.BlockCopy(buffer, 8, byVal, 0, Math.Min(30, index + 1));
					return Encoding.Default.GetString(byVal).Replace("\0", "");
				}
			}

			public ushort nDriveType	// Drive Model
			{
				get { return BitConverter.ToUInt16(buffer, 38); }
			}

			public ushort nMotorType	// Motor Model
			{
				get { return BitConverter.ToUInt16(buffer, 40); }
			}

			public string sMotorInfo	// Motor Info.(?)
			{
				get
				{
					byte[] byVal = new byte[20];
					int index;

					for (index = 0; index < 20; index++)
					{
						if (buffer[42 + index] == 0x00)
							break;
					}

					Buffer.BlockCopy(buffer, 42, byVal, 0, Math.Min(20, index + 1));
					return Encoding.Default.GetString(byVal).Replace("\0", "");
				}
			}

			public ushort nInPinNo		// Input Pin Number
			{
				get { return BitConverter.ToUInt16(buffer, 62); }
			}

			public ushort nOutPinNo		// Output Pin Number
			{
				get { return BitConverter.ToUInt16(buffer, 64); }
			}

			public ushort nPTNum		// Position Table Item Number
			{
				get { return BitConverter.ToUInt16(buffer, 66); }
			}

			public ushort nFirmwareType	// Firmware Type Information
			{
				get { return BitConverter.ToUInt16(buffer, 68); }
			}
		}

		////------------------------------------------------------------------
		////                 I/O Module Defines.
		////------------------------------------------------------------------

		//#pragma pack(2)

		//typedef union
		//{
		//    BYTE	byBuffer[12];

		//    struct
		//    {
		//        unsigned short	wPeriod;
		//        unsigned short	wReserved1;
		//        unsigned short	wOnTime;
		//        unsigned short	wReserved2;
		//        unsigned long	wCount;
		//    };
		//} TRIGGER_INFO;

		//#pragma pack()

		public class TRIGGER_INFO
		{
			byte[] buffer;
			public byte[] ByteArray { get { return buffer; } }

			public const int BUFF_SIZE = 12;

			public TRIGGER_INFO()
			{
				buffer = new byte[BUFF_SIZE];
			}

			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < BUFF_SIZE) ? data.GetLength(0) : BUFF_SIZE;
				Buffer.BlockCopy(data, 0, buffer, 0, size);
			}

			public void Clear()
			{
				for (int i = 0; i < BUFF_SIZE; i++)
					buffer[i] = 0;
			}

			public ushort wPeriod
			{
				get { return BitConverter.ToUInt16(buffer, 0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 0, 2); }
			}

			public ushort wReserved1
			{
				get { return BitConverter.ToUInt16(buffer, 0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 2, 2); }
			}

			public ushort wOnTime
			{
				get { return BitConverter.ToUInt16(buffer, 0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 4, 2); }
			}

			public ushort wReserved2
			{
				get { return BitConverter.ToUInt16(buffer, 0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 6, 2); }
			}

			public uint wCount
			{
				get { return BitConverter.ToUInt32(buffer, 0); }
				set { byte[] byVal = BitConverter.GetBytes(value); Buffer.BlockCopy(byVal, 0, buffer, 8, 4); }
			}
		}

		////------------------------------------------------------------------
		////                 LOG Level Defines
		////------------------------------------------------------------------
		public enum LOG_LEVEL
		{
			LOG_LEVEL_COMM = 0,		// Communication Log only
			LOG_LEVEL_PARAM,		// Communication Log and parameter functions
			LOG_LEVEL_MOTION,       // Communication Log and parameter, motion, I/O functions
			LOG_LEVEL_ALL,			// Communication Log and all functions
		};

		public class PARMS
		{
				 public const byte  PulsePerRevolution	    =00;//	0 8 8
				 public const byte  AxisMaxSpeed			=01;//[pps] 1 500,000 500,000
				 public const byte  AxisStartSpeed		    =02;//	[pps] 1 35,000 1
				 public const byte  AxisAccTime			=03;//	[msec] 1 9,999 100
				 public const byte  AxisDecTime			=04;//	[msec] 1 9,999 100
				 public const byte  SpeedOverride			=05;//[%] 1 500 100
				 public const byte  JogSpeed				=06;//	[pps] 1 500,000 5,000
				 public const byte  JogStartSpeed		    =07;//	[pps] 1 500,000 1
				 public const byte  JogAccDecTime		    =08;//	[msec] 1 9,999 100
				 public const byte  SWLimitPlusValue	    =09;//	[pulse] -134,217,728 134,217,727 134,217,727
				 public const byte  SWLimitMinusValue	    =10;//[pulse] -134,217,728 134,217,727 -134,217,728
				 public const byte  SWLimitStopMethod	    =11;//0 2 2
				 public const byte  HWLimitStopMethod	    =12;//0 1 0
				 public const byte  LimitSensorLogic		=13;//0 1 0
				 public const byte  OrgSpeed				=14;//[pps] 1 500,000 5,000
				 public const byte  OrgSearchSpeed		    =15;//		[pps] 1 50,000 1,000
				 public const byte  OrgAccDecTime		    =16;//		[msec] 1 9,999 50
				 public const byte  OrgMethod				=17;//0 7 0
				 public const byte  OrgDir				    =18;//	0 1 1
				 public const byte  OrgOffSet				=19;//[pulse] -134,217,728 134,217,727 0
				 public const byte  OrgPositionSet		    =20;//	[pulse] -134,217,728 134,217,727 0
				 public const byte  OrgSensorLogic		    =21;//	0 1 0
				 public const byte  PositionLoopGain		=22;//0 127 4
				 public const byte  InposValue			    =23;//	0 63 0
				 public const byte  PosTrackingLimit		=24;//[pulse] 1 134,217,727 5,000
				 public const byte  MotionDir				=25;//0 1 0
				 public const byte  LimitSensorDir		    =26;//	0 1 0
				 public const byte  OrgTorqueRatio		    =27;//	[%] 20 90 50
				 public const byte  PosErrorOverflowLimit	=28;//[pulse] 1 134,217,727 5,000
				 public const byte  BrakeDelayTime		    =29;//[msec] 10 5,000 200
				 public const byte  RunCurrent			    =30;//	*10[%] 5 15 10
				 public const byte  BoostCurrent			=31;//*50[%] 0 7 0
				 public const byte  StopCurrent			=32;//	*10[%] 2 10 5
				 public const byte  JOGEXTFUNCUSE		    =33;//	0 1 0
				 public const byte  JogSpeed1				=34;//[pps] 1 500,000 5,000
				 public const byte  JogSpeed2				=35;//[pps] 1 500,000 5,000
				 public const byte  JogSpeed3				=36;//[pps] 1 500,000 5,000
				 public const byte  JogSpeed4				=37;//[pps] 1 500,000 5,000
				 public const byte  JogSpeed5				=38;//[pps] 1 500,000 5,000
				 public const byte  JogSpeed6				=39;// [pps] 1 500,000 5,000
				 public const byte  JogSpeed7				=40;//[pps] 1 500,000 5,000
				 public const byte  UseMotionQueue		    =41;//		0 1 0
				 public const byte  DisconnectionOption	=42;//		0 4 0
				 public const byte  CommunicationTimeout	=43;//msec 100 60,000 100
				 public const byte  MotionProfile			=44;//0 1 0
		}
		public class PARMS_R
		{
			public const byte PulsePerRevolution     = 00; // 0~9
			public const byte AxisMaxSpeed           = 01; //[pps] 1 ~ 500,000
			public const byte AxisStartSpeed         = 02; //[pps] 1 ~ 35,000
			public const byte AxisAccTime            = 03; //[msec] 1 9,999 100
			public const byte AxisDecTime            = 04; //[msec] 1~9,99
			public const byte SpeedOverride          = 05; //[%] 1~500
			public const byte JogSpeed               = 06; //[pps] 1~500,000
			public const byte JogStartSpeed          = 07; //[pps] 1~35,000
			public const byte JogAccDecTime          = 08; //[msec] 1~9,999
			public const byte ServoAlarmLogic        = 09; //0~1 0
			public const byte ServoOnLogic           = 10; //0~1 0
			public const byte ServoAlarmResetLogic   = 11; //0~1 0
			public const byte SWLimitPlusValue       = 12; //*1 [pulse] -134,217,727 ~ +134,217,727
			public const byte SWLimitMinusValue      = 13; //*1 [pulse] -134,217,727 ~ +134,217,727
			public const byte SWLimitStopMethod      = 14; //0~1
			public const byte HWLimitStopMethod      = 15; //0~1
			public const byte LimitSensorLogic       = 16; //0~1
			public const byte OrgSpeed               = 17; //[pps] 1~500,000
			public const byte OrgSearchSpeed         = 18; //[pps] 1~500,000
			public const byte OrgAccDecTime          = 19; //[msec] 1~9,999
			public const byte OrgMethod              = 20; //0~6
			public const byte OrgDir                 = 21; //0~1
			public const byte OrgOffset              = 22; //*1 [pulse] 1 ~ -134,217,727
			public const byte OrgPositionSet         = 23; //*1 [pulse] 1 ~ -134,217,727
			public const byte OrgSensorLogic         = 24; //0~1
			public const byte PositionLoopGain       = 25; //0~15
			public const byte InposValue             = 26; //0~15
			public const byte PosTrackingLimit       = 27; //*1 [pulse] 1 ~ +134,217,727
			public const byte MotionDir              = 28; //0~1
			public const byte LimitSensorDir         = 29; //0~1
			public const byte OrgTorqueRatio         = 30; //[%] 20 90 50
			public const byte PosErrorOverflowLimit  = 31; //*1 [pulse] 1 ~ +134,217,727
			public const byte PosValueCountingMethod = 32; //0 ~ 1
			public const byte ServoONMethod          = 33; //0 ~ 1
			public const byte BrakeDelayTime         = 34; //[msec] 10 ~ 5000
			public const byte Reserved				 = 35; 
			public const byte RunCurrent             = 36; //*10[%] 5 ~ 15
			public const byte StopCurrent            = 37; //*10[%] 2 ~ 10
			public const byte BoostCurrent           = 38; //*50[%] 0 ~ 7

		}

		public struct StatusFlag
		{
			public const uint FFLAG_ERRORALL		 = 0X00000001 ;	//여러 에러 중 하나 이상의 에러가 발생한 경우.		
			public const uint FFLAG_HWPOSILMT		 = 0X00000002 ;	//+방향 Limit 센서가 ON 이 된 경우. 
			public const uint FFLAG_HWNEGALMT		 = 0X00000004 ;	//-방향 Limit 센서가 ON 이 된 경우. 
			public const uint FFLAG_SWPOGILMT		 = 0X00000008 ;	//+방향 프로그램 Limit 를 초과한 경우. 
			public const uint FFLAG_SWNEGALMT		 = 0X00000010 ;	//-방향 프로그램 Limit 를 초과한 경우. 
			public const uint Reserved1              = 0X00000020 ;	//
			public const uint Reserved2              = 0X00000040 ;	//
			public const uint FFLAG_ERRPOSOVERFLOW   = 0X00000080 ;	//위치 명령 완료후 위치 오차가 ‘Pos Error Overflow Limit’ 값보다 크게 발생한 경우.
			public const uint FFLAG_ERROVERCURRENT   = 0X00000100 ;	//모터 구동 소자에 과전류 이상이 발생한 경우Alarm 발생. 
			public const uint FFLAG_ERROVERSPEED	 = 0X00000200 ;	//모터의 속도가 3000[rpm] 초과한 경우 Alarm 발생. 
			public const uint FFLAG_ERRPOSTRACKING   = 0X00000400 ;	//위치 명령 중 위치 오차가 ‘Pos Tracking Limit’값보다크게 발생한 경우.
			public const uint FFLAG_ERROVERLOAD	     = 0X00000800 ;	//모터의 최대 토크를 초과하는 부하가 5 초 이상 또는 10 바퀴 이상의 거리에 가해졌을 경우 Alarm 발생.
			public const uint FFLAG_ERROVERHEAT	     = 0X00001000 ;	//드라이브의 내부 온도가 85°C 를 초과하는 경우Alarm 발생.
			public const uint FFLAG_ERRBACKEMF	     = 0X00002000 ;	//모터의 역기전력 전압이 70V 를 초과하는 경우Alarm 발생.
			public const uint FFLAG_ERRMOTORPOWER	 = 0X00004000 ;	//모터 전압 이상일 경우 Alarm 발생. 
			public const uint FFLAG_ERRINPOSITION	 = 0X00008000 ;	//Inposition 이상일 경우 Alarm 발생. 
			public const uint FFLAG_EMGSTOP		     = 0X00010000 ;	//모터가 비상 정지 상태일 경우. 
			public const uint FFLAG_SLOWSTOP		 = 0X00020000 ;	//모터가 일반 정지 상태일 경우. 
			public const uint FFLAG_ORIGINRETURNING  = 0X00040000 ;	//원점 복귀 운전 중 일 경우. 
			public const uint FFLAG_INPOSITION	     = 0X00080000 ;	//Inposition 이 완료된 상태일 경우. 
			public const uint FFLAG_SERVOON		     = 0X00100000 ;	//모터가 Servo ON 상태일 경우. 
			public const uint FFLAG_ALARMRESET	     = 0X00200000 ;	//Alarm Reset 명령이 실시된 상태일 경우. 
			public const uint FFLAG_PTSTOPED		 = 0X00400000 ;	//포지션 테이블 운전이 종료된 상태일 경우. 
			public const uint FFLAG_ORIGINSENSOR	 = 0X00800000 ;	//원점 센서가 ON 되어 있는 상태일 경우. 
			public const uint FFLAG_ZPULSE		     = 0X01000000 ;	//원점 복귀 운전 중 z-pulse 방식의 동작인 경우. 
			public const uint FFLAG_ORIGINRETOK	     = 0X02000000 ;	//원점 복귀 운전이 완료 된 상황일 경우. 
			public const uint FFLAG_MOTIONDIR		 = 0X04000000 ;	//모터의 운전 방향 (+방향: OFF, -방향: ON) 
			public const uint FFLAG_MOTIONING		 = 0X08000000 ;	//모터가 현재 운전중일 경우. 
			public const uint FFLAG_MOTIONPAUSE	     = 0X10000000 ;	//운전중 Pause 명령으로 정지 상태일 경우. 
			public const uint FFLAG_MOTIONACCEL	     = 0X20000000 ;	//가속 구간의 운전중일 경우. 
			public const uint FFLAG_MOTIONDECEL	     = 0X40000000 ;	//감속 구간의 운전중일 경우. 
			public const uint FFLAG_MOTIONCONST	     = 0X80000000 ;	//가/감속 구간이 아닌 정속도 운전중인 상태일 경우. 

		}
	}
}
