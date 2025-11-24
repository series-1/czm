using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace ViewModels.SQL
{

    [SugarTable("ProduceData")]
    internal class ProduceData
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "ID")] // 设置为主键和自增

        public string ID { get; set; } // 自增id

        // 桶号（PLC从RFID读取，非空）
        [SugarColumn(ColumnName = "barrelID", IsNullable = false)]
        public string BarrelID { get; set; }

        // 空桶重（工厂MES返回，可空）
        [SugarColumn(ColumnName = "barrelWeight", IsNullable = true)]
        public float? BarrelWeight { get; set; }

        // 产品编号（可空）
        [SugarColumn(ColumnName = "batchNum", IsNullable = true)]
        public string BatchNum { get; set; }

        // 洗桶状态（可空）
        [SugarColumn(ColumnName = "washState", IsNullable = true)]
        public string WashState { get; set; }

        // 润洗次数（可空）
        [SugarColumn(ColumnName = "rinseTimes", IsNullable = true)]
        public int? RinseTimes { get; set; }

        // 上线时间（PLC采集触发wincc写入，可空）
        [SugarColumn(ColumnName = "onlineTime", IsNullable = true)]
        public DateTime? OnlineTime { get; set; }

        // 毛重（可空）
        [SugarColumn(ColumnName = "barrelLiquidWeight", IsNullable = true)]
        public float? BarrelLiquidWeight { get; set; }

        // 净重（可空）
        [SugarColumn(ColumnName = "liquidWeight", IsNullable = true)]
        public float? LiquidWeight { get; set; }

        // 压残站号（站号；完成状态；压残上传，PLC采集触发wincc写入，可空）
        [SugarColumn(ColumnName = "pressOutStation", IsNullable = true)]
        public int? PressOutStation { get; set; }

        // 压残前压力（可空）
        [SugarColumn(ColumnName = "pressBeforePush", IsNullable = true)]
        public float? PressBeforePush { get; set; }

        // 压残时间（可空）
        [SugarColumn(ColumnName = "pressOutTime", IsNullable = true)]
        public float? PressOutTime { get; set; }

        // 压残后压力（可空）
        [SugarColumn(ColumnName = "pressAfterPush", IsNullable = true)]
        public float? PressAfterPush { get; set; }

        // 压残错误编码（可空）
        [SugarColumn(ColumnName = "pressFaultCode", IsNullable = true)]
        public int? PressFaultCode { get; set; }

        // 压残上传时间（可空）
        [SugarColumn(ColumnName = "pressUpdateTime", IsNullable = true)]
        public DateTime? PressUpdateTime { get; set; }

        // 压残后毛重（压残后称重上传，PLC采集触发wincc写入，可空）
        [SugarColumn(ColumnName = "barrelLiquidWeightAfterPress", IsNullable = true)]
        public float? BarrelLiquidWeightAfterPress { get; set; }

        // 压残后净重（可空）
        [SugarColumn(ColumnName = "liquidWeightAfterPress", IsNullable = true)]
        public float? LiquidWeightAfterPress { get; set; }

        // 压残后上传状态（完成状态1；可空）
        [SugarColumn(ColumnName = "updateStateAfterPress", IsNullable = true)]
        public int? UpdateStateAfterPress { get; set; }

        // 压残后上传时间（可空）
        [SugarColumn(ColumnName = "updateTimeAfterPress", IsNullable = true)]
        public DateTime? UpdateTimeAfterPress { get; set; }

        // 压残上传MES状态（完成状态1；压残上传MES接口，PLC采集触发wincc写入，可空）
        [SugarColumn(ColumnName = "pressUpdateToMesStates", IsNullable = true)]
        public int? PressUpdateToMesStates { get; set; }

        // 压残上传MES时间（可空）
        [SugarColumn(ColumnName = "pressUpdateToMesTime", IsNullable = true)]
        public DateTime? PressUpdateToMesTime { get; set; }

        // 润洗站号（完成状态写入站号；润洗上传，PLC采集触发wincc写入，可空）
        [SugarColumn(ColumnName = "WashStationNum", IsNullable = true)]
        public int? WashStationNum { get; set; }

        // 溶剂类型（可空）
        [SugarColumn(ColumnName = "solventType", IsNullable = true)]
        public int? SolventType { get; set; }

        // 润洗之前的压力（可空）
        [SugarColumn(ColumnName = "pressBeforeRinse", IsNullable = true)]
        public float? PressBeforeRinse { get; set; }

        // 冲刷进液时长（可空）
        [SugarColumn(ColumnName = "FlushFillTime", IsNullable = true)]
        public int? FlushFillTime { get; set; }

        // 冲刷进液总压压力值最小值（可空）
        [SugarColumn(ColumnName = "FlushMainPipeDown", IsNullable = true)]
        public float? FlushMainPipeDown { get; set; }

        // 冲刷进液流量最小值（可空）
        [SugarColumn(ColumnName = "FlushFillFlow", IsNullable = true)]
        public float? FlushFillFlow { get; set; }

        // 冲刷加压时长（可空）
        [SugarColumn(ColumnName = "FlushPressInTime", IsNullable = true)]
        public int? FlushPressInTime { get; set; }

        // 冲刷排液压力（可空）
        [SugarColumn(ColumnName = "FlushPress", IsNullable = true)]
        public float? FlushPress { get; set; }

        // 冲刷排液时长（可空）
        [SugarColumn(ColumnName = "FlushDischargeTime", IsNullable = true)]
        public int? FlushDischargeTime { get; set; }

        // 冲刷次数（可空）
        [SugarColumn(ColumnName = "FlushTimes", IsNullable = true)]
        public int? FlushTimes { get; set; }

        // 喷淋进液时长（可空）
        [SugarColumn(ColumnName = "SprayFillTime", IsNullable = true)]
        public int? SprayFillTime { get; set; }

        // 喷淋进液总压压力值最小值（可空）
        [SugarColumn(ColumnName = "SprayMainPipeDown", IsNullable = true)]
        public float? SprayMainPipeDown { get; set; }

        // 喷淋进液流量最小值（可空）
        [SugarColumn(ColumnName = "SprayFillFlow", IsNullable = true)]
        public float? SprayFillFlow { get; set; }

        // 喷淋色度（可空）
        [SugarColumn(ColumnName = "SprayColor", IsNullable = true)]
        public float? SprayColor { get; set; }

        // 喷淋加压时长（可空）
        [SugarColumn(ColumnName = "SprayPressInTime", IsNullable = true)]
        public int? SprayPressInTime { get; set; }

        // 喷淋排液压力（可空）
        [SugarColumn(ColumnName = "SprayPress", IsNullable = true)]
        public float? SprayPress { get; set; }

        // 喷淋排液时长（可空）
        [SugarColumn(ColumnName = "SprayDischargeTime", IsNullable = true)]
        public int? SprayDischargeTime { get; set; }

        // 喷淋次数（可空）
        [SugarColumn(ColumnName = "SprayTimes", IsNullable = true)]
        public int? SprayTimes { get; set; }

        // 最终压力（可空）
        [SugarColumn(ColumnName = "pressEnd", IsNullable = true)]
        public float? PressEnd { get; set; }

        // 错误编码（可空）
        [SugarColumn(ColumnName = "rinseFaultCode", IsNullable = true)]
        public int? RinseFaultCode { get; set; }

        // 流程时长（可空）
        [SugarColumn(ColumnName = "rinseProcessTime", IsNullable = true)]
        public int? RinseProcessTime { get; set; }

        // 润洗上传时间（可空）
        [SugarColumn(ColumnName = "rinseUpdateTime", IsNullable = true)]
        public DateTime? RinseUpdateTime { get; set; }

        // 润洗后毛重（润洗后称重上传，PLC采集触发wincc写入，可空）
        [SugarColumn(ColumnName = "barrelLiquidWeightAfterRinse", IsNullable = true)]
        public float? BarrelLiquidWeightAfterRinse { get; set; }

        // 润洗后净重（可空）
        [SugarColumn(ColumnName = "liquidWeightAfterRinse", IsNullable = true)]
        public float? LiquidWeightAfterRinse { get; set; }

        // 润洗后上传状态（完成状态1；可空）
        [SugarColumn(ColumnName = "weightStatesAfterRinse", IsNullable = true)]
        public int? WeightStatesAfterRinse { get; set; }

        // 润洗后上传时间（可空）
        [SugarColumn(ColumnName = "afterRinseUpdateTime", IsNullable = true)]
        public DateTime? AfterRinseUpdateTime { get; set; }

        // 删除状态（润洗线MES修改，可空）
        [SugarColumn(ColumnName = "deleteStates", IsNullable = true)]
        public string DeleteStates { get; set; }

        // 润洗上传MES状态（完成状态1；润洗上传MES接口，润洗线MES触发上传数据至工厂MES完成后写入，可空）
        [SugarColumn(ColumnName = "rinseUpdateToMESStates", IsNullable = true)]
        public int? RinseUpdateToMESStates { get; set; }

        // 润洗上传MES时间（可空）
        [SugarColumn(ColumnName = "rinseUpdateToMESTime", IsNullable = true)]
        public DateTime? RinseUpdateToMESTime { get; set; }


    }
}
