namespace PVT.Core.Enums;

public enum DeviceCommunicationType
{
    Null,
    Undefined,
    SerialPort,
    ModbusRTU,
    Socket,
    CAN,
    CANalystServer
}

public enum UserLevel
{
    Administrator = 0,
    Editor = 1,
    Operator = 2
}

public enum StepExecutionStatus
{
    Null = 0,
    Testing = 1,
    Pass = 2,
    Fail = 3
}

public enum DataStructEnum
{
    U16,
    S16,
    U32,
    S32,
    Float,
    UTF8,
    HexString
}

public enum CrcType
{
    Default,
    Crc8
}

public enum NullOperationEnum
{
    Null,
    Delay,
    SaveParam,
    InputParam,
    DataProcess,
    SendResultToTms,
    OperatorConfirm,
    GetDateTimeNow,
    InputBeforeExe,
    ProcessCheck,
    ProcessFinishCheck,
    BleInteractive,
    GetMacBySn,
    GetDataLength,
    GetCustomSnBySn,
    SaveMacBurnInfo,
    DataSplit,
    EnterMutexCode,
    ExitMutexCode,
    PingIP,
    BitCalculate,
    BitOperate,
    ConnectToWifi,
    GetRandomNum,
    Aes128,
    AnalyseRecord,
    GetStationCode,
    OscilloscopeAnalyse,
    GDS_2000A,
    GetSmartEnegryInfo,
    GetErrorMsg,
    CheckMesProcess,
    GetWirelessIP,
    GetToolInfo,
    GetTripleBurnInfo,
    SwapRegisterEndia,
    GetConnectedWifiIp,
    SendBySocket,
    NewBleInteractive,
    KeyPairMake,
    BlueToothContAndSend,
    OperateHTML,
    FormatJsonData,
    ShowDialog,
    Math,
    WriteSoftwaretoPool,
    GetCombineSn,
    SendStartTestInfo,
    GetCRC,
    DateTimeCompare,
    SaveSPC,
    AbsoluteValue,
    PkiImport,
    ClearResultTable
}

public enum DataTypeTrsEnum
{
    Null,
    HexString_S16_HighBytePre,
    HexString_U16_HighBytePre,
    HexString_S32_LowWordPre,
    HexString_U32_LowWordPre,
    HexString_AscII,
    HexString_DEC_HighPosPre,
    U16_HexString_HighBytePre,
    AscII_HexString,
    U32_HexString_LowBytePre,
    HexString_U32_LowBytePre,
    HexString_Float,
    HexString_S32_HighWordPre,
    HexString_U32_HighWordPre
}
