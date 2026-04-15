using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Platform.Extensions
{
    /// <summary>
    /// 统计状态
    /// </summary>
    public enum EnumStateProcessType
    {
        Pending,
        BeingCollected, //正在统计
        SuccessCompleted, //正常统计结束
        UnexpectCompleted, //异常结束，只有开始，没有结束标志
        DataBaseEroor, //数据库操作出现错误，自动停止统计
    }
    public enum EnumErrorStopType
    {
        TestedUnitCount,//测试产品总数
        TestedPassCount,//测试良品总数
        CarrierTrayScanBarCodeFailed,//Carrier Tray扫码失败
        MESCarrierUplineFailed,//Carrier 物料识别失败
        PickFromCarrierTrayFailed,//Carrier 取料失败
        PickBottomPrFailed,//上料底部Pr失败
        PlaceToSocketFailed,//上料到治具失败
        SocketDutScanBarCodeFailed,//治具物料扫码失败
        PickFromSocketFailed, //从治具下料失败
        PlaceBottomPrFailed,//下料底部Pr失败


        //10--19
        PlaceTrayScanBarCodeFailed,//放料托盘扫码失败
        PlaceBackToTrayFailed,//放料托盘放料失败
        SafeDoorOpen, //安全门被打开
        MainAirInsufficient, //主气压不足
        EmgIsOn, //急停按下
        WaitForCarrierIn, //等待Carrier托盘就绪
        WaitForPlaceTrayIn,//等待放料托盘就绪
        TrayBarcodeCheck, //托盘Barcode卡控
        TrayCleanError,   //托盘清洗报警
        Other,  //其他

        //20--29
        LoaderIsEmptyTime, //上料仓空
        WaitForCarrierInTime, //等待Carrier托盘出板
        WaitForCarrierOutTime, //等待Carrier托盘出板

        LoadRobotError,//上料机械手硬件报警
        UnLoadRobotError,//下料机械手硬件报警
        CarrierConvError,//Carrier轨道硬件报警
        UnloadConvError,//下料轨道硬件报警
        FeederError,//供料器硬件报警
        ConvWorkError, //轨道工作位顶升异常
        CarrierStateErr,  //"Carrier状态出错",


        //30--39
        // "CarrierTray获取CMS信息失败",
        CarrierTrayGetCmsinfoErr,
        //"上料手吸嘴真空检查错误"
        LoadNozzleCheckErr,
        // "出料托盘Mark点识别失败",
        OutConvPrMarkFail,
        // "没检测到Ng托盘",
        CheckNotNgTray,
        //"下料手吸嘴真空检查错误"
        UnloadNozzleCheckErr,
        //  "出料轨道状态出错"
        OutConvStsErr,
        //  "出料轨道进板到减速位超时",
        OutConvInBoardSpeedCutTimeErr,
        //  "出料轨道进板到工作位超时",
        OutConvInBoardInPlaceTimeErr,
        //  "出料轨道进板到工作位未检测到有托盘",
        OutConvInBoardToWorkNotTray,  //----
        //  "出料轨道出板减速位超时",
        OutConvOutBoardSpeedCutTimeErr,

        //40--49
        //  "出料轨道回收推入感应器超时",
        OutConvRecycleInductorErr,
        //  "出料轨道存在两个托盘，供料器无空位置可出板",
        OutConvHasTwoTrayErr,
        //  "等待供料器进板Ready超时",
        FeederTrayInReadyErr,
        //  "等待供料器等待进板完成失败",
        FeederTrayInFinishErr,
        //  "等待供料器出板Ready超时",
        FeederTrayOutReadyErr,
        //  "等待供料器等待出板完成失败",
        FeederTrayOutFinishErr,
        //  "供料器出料口满弹夹",
        FeederTrayFull,
        // "Carrier轨道进板到工作位超时",
        CarrierConvInBoardInPlaceTimeErr,
        // "Carrier轨道到位后上游仍在出盘",
        CarrierConvInBoardLoading,
        // "Carrier轨道等待下游能出板超时",
        CarrierConvOutBoardCanOutTimeout,

        //50--59
        // "Carrier轨道出板后仍检测到轨道有板",
        CarrierConvOutBoardHasTray,
        // "Carrier轨道出板到本体机动作超时",
        CarrierConvOutBoardACFTimeout,
        // "Carrier托盘出板前存在NG物料",
        CarrierBeforeOutHasNgDut,
        // "NG托盘Mark点识别失败",
        NgTrayPrMarkFail,
        // "Ng托盘已满",
        NgTrayFull,
        // "Acf胶卡控时间到期",
        MESAcfGuleCheck,
        //MES上传物料信息失败
        MESUpdateDutInfo,
        //MES上传物料OS数据失败
        MESUpdateOsInfo,

        //MES写入CSV物料OS数据失败
        MESWriteCsvOsInfo,
        //转盘上料工位放料前真空检测
        LoadStationBeforeLoadCheckVac,

        //60--69
        //转盘OS位真空检测
        OsStationCheckVac,
        //转盘OS测试失败
        OsStationNgAlarm,
        MainVacuumInsufficient,//设备真空异常



        PickBottomPrSaftFailed,//识别软板二维码失败"
        OutConvLoadTrayErr,//轨道进板失败"
        OutConvUnLoadTrayErr,//轨道出板失败"
        OutConvEndTrayErr,//轨道退板失败"



        FeederLoadTrayErr,//供料器上料失败"
        FeederUnLoadTrayErr,//供料器下料失败"
        FeederSEndTrayErr,//供料器退料失败"
        FeederChangerTrayErr,//供料器换板失败"


        DCRVacuumCheckErr,//"dcr真空检测异常",
        DCRConnectErr,//"DCR测试仪连接断开",

        TurntableCheckDutErr,//"转盘转动前检测异常",
        CheckRunPostion,//"坐标转换位置异常",
        OSConnectErr,//"DCR测试仪连接断开"
        LoadCheckNottleErr,//"上料手吸嘴检测异常"
        UnLoadCheckNottleErr,//"下料手吸嘴检测异常"
        //UnloaderIsFull, //收料仓满 【预留，暂不使用】
        //LoaderIsEmpty, //上料仓空  【预留，暂不使用】 

        ErrorStopTypeCount, //支持的错误类型总数
        Unknow,//未知


    }

}
