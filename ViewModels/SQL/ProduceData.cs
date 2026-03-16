using NPOI.HPSF;
using SqlSugar;
using System;

namespace ViewModels.SQL
{
    [SugarTable("ProduceData")]
    internal class ProduceData
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "ID", IsNullable = false)]
        public long ID { get; set; } // 自增主键，非空 (long 类型默认值为 0)

        [SugarColumn(ColumnName = "barrelID", IsNullable = false)]
        public string BarrelID { get; set; } = string.Empty; // 桶号，非空 (string 类型建议初始化空字符串)

        [SugarColumn(ColumnName = "barrelWeight", IsNullable = true)]
        public decimal? BarrelWeight { get; set; } // 空桶重，可空

        [SugarColumn(ColumnName = "productCode", IsNullable = true)]
        public string ProductCode { get; set; } // 产品编号，可空

        [SugarColumn(ColumnName = "washState", IsNullable = true)]
        public string WashState { get; set; } // 洗桶状态，可空

        [SugarColumn(ColumnName = "rinseTimes", IsNullable = true)]
        public int? RinseTimes { get; set; } // 润洗次数，可空

        [SugarColumn(ColumnName = "onlineTime", IsNullable = true)]
        public DateTime? OnlineTime { get; set; } // 上线时间，可空

        [SugarColumn(ColumnName = "barrelLiquidWeight", IsNullable = true)]
        public decimal? BarrelLiquidWeight { get; set; } // 毛重，可空

        [SugarColumn(ColumnName = "liquidWeight", IsNullable = true)]
        public decimal? LiquidWeight { get; set; } // 净重，可空

        [SugarColumn(ColumnName = "pressOutStation", IsNullable = false)]
        public int PressOutStation { get; set; } = 0; // 压残站号，非空

        [SugarColumn(ColumnName = "pressBeforePush", IsNullable = true)]
        public decimal? PressBeforePush { get; set; } // 压残前压力，可空

        [SugarColumn(ColumnName = "pressOutTime", IsNullable = true)]
        public float? PressOutTime { get; set; } // 压残时间，可空

        [SugarColumn(ColumnName = "pressAfterPush", IsNullable = true)]
        public decimal? PressAfterPush { get; set; } // 压残后压力，可空

        [SugarColumn(ColumnName = "pressFaultCode", IsNullable = false)]
        public int PressFaultCode { get; set; } = 0; // 压残错误编码，非空

        [SugarColumn(ColumnName = "pressUpdateTime", IsNullable = true)]
        public DateTime? PressUpdateTime { get; set; } // 压残上传时间，可空

        [SugarColumn(ColumnName = "barrelLiquidWeightAfterPress", IsNullable = false)]
        public decimal BarrelLiquidWeightAfterPress { get; set; } = (decimal)0;// 压残后毛重，非空

        [SugarColumn(ColumnName = "liquidWeightAfterPress", IsNullable = false)]
        public decimal LiquidWeightAfterPress { get; set; } = (decimal)0;// 压残后净重，非空

        [SugarColumn(ColumnName = "afterPressFaultCode", IsNullable = false)]
        public int AfterPressFaultCode { get; set; } = 0; // 压残后异常代码，非空

        [SugarColumn(ColumnName = "updateStateAfterPress", IsNullable = false)]
        public int UpdateStateAfterPress { get; set; } = 0; // 压残后上传状态，非空

        [SugarColumn(ColumnName = "updateTimeAfterPress", IsNullable = true)]
        public DateTime? UpdateTimeAfterPress { get; set; } // 压残后上传时间，可空

        [SugarColumn(ColumnName = "pressUpdateToMesStates", IsNullable = false)]
        public int PressUpdateToMesStates { get; set; } = 0; // 压残上传MES状态，非空

        [SugarColumn(ColumnName = "pressUpdateToMesTime", IsNullable = true)]
        public DateTime? PressUpdateToMesTime { get; set; } // 压残上传MES时间，可空

        [SugarColumn(ColumnName = "WashStationNum", IsNullable = false)]
        public int WashStationNum { get; set; } = 0; // 润洗站号，非空

        [SugarColumn(ColumnName = "solventType", IsNullable = false)]
        public int SolventType { get; set; } = 0; // 溶剂类型，非空

        [SugarColumn(ColumnName = "pressBeforeRinse", IsNullable = true)]
        public decimal? PressBeforeRinse { get; set; } // 润洗前压力，可空

        [SugarColumn(ColumnName = "FlushFillTime", IsNullable = true)]
        public int? FlushFillTime { get; set; } // 冲刷进液时长，可空

        [SugarColumn(ColumnName = "FlushMainPipeDown", IsNullable = true)]
        public decimal? FlushMainPipeDown { get; set; } // 冲刷进液总压最小值，可空

        [SugarColumn(ColumnName = "FlushFillFlow", IsNullable = false)]
        public decimal FlushFillFlow { get; set; } = (decimal)0; // 冲刷进液流量最小值，非空

        [SugarColumn(ColumnName = "FlushPressInTime", IsNullable = false)]
        public int FlushPressInTime { get; set; } = 0;// 冲刷加压时长，可空

        [SugarColumn(ColumnName = "FlushPress", IsNullable = true)]
        public decimal? FlushPress { get; set; } // 冲刷排液压力，可空

        [SugarColumn(ColumnName = "FlushDischargeTime", IsNullable = true)]
        public int? FlushDischargeTime { get; set; } // 冲刷排液时长，可空

        [SugarColumn(ColumnName = "FlushTimes", IsNullable = true)]
        public int? FlushTimes { get; set; } // 冲刷次数，可空

        [SugarColumn(ColumnName = "SprayFillTime", IsNullable = true)]
        public int? SprayFillTime { get; set; } // 喷淋进液时长，可空

        [SugarColumn(ColumnName = "SprayMainPipeDown", IsNullable = true)]
        public decimal? SprayMainPipeDown { get; set; } // 喷淋进液总压最小值，可空

        [SugarColumn(ColumnName = "SprayFillFlow", IsNullable = true)]
        public decimal? SprayFillFlow { get; set; } // 喷淋进液流量最小值，可空

        [SugarColumn(ColumnName = "SprayColor", IsNullable = true)]
        public decimal? SprayColor { get; set; } // 喷淋色度，可空

        [SugarColumn(ColumnName = "SprayPressInTime", IsNullable = true)]
        public int? SprayPressInTime { get; set; } // 喷淋加压时长，可空

        [SugarColumn(ColumnName = "SprayPress", IsNullable = true)]
        public decimal? SprayPress { get; set; } // 喷淋排液压力，可空

        [SugarColumn(ColumnName = "SprayDischargeTime", IsNullable = true)]
        public int? SprayDischargeTime { get; set; } // 喷淋排液时长，可空

        [SugarColumn(ColumnName = "SprayTimes", IsNullable = true)]
        public int? SprayTimes { get; set; } // 喷淋次数，可空

        [SugarColumn(ColumnName = "pressEnd", IsNullable = false)]
        public decimal PressEnd { get; set; } = (decimal)0; // 最终压力，非空

        [SugarColumn(ColumnName = "rinseFaultCode", IsNullable = false)]
        public int RinseFaultCode { get; set; } = 0; // 润洗错误编码，非空

        [SugarColumn(ColumnName = "rinseProcessTime", IsNullable = false)]
        public int RinseProcessTime { get; set; } = 0; // 润洗流程时长，非空

        [SugarColumn(ColumnName = "rinseUpdateTime", IsNullable = true)]
        public DateTime? RinseUpdateTime { get; set; } // 润洗上传时间，可空

        [SugarColumn(ColumnName = "barrelLiquidWeightAfterRinse", IsNullable = false)]
        public decimal BarrelLiquidWeightAfterRinse { get; set; } = (decimal)0; // 润洗后毛重，非空

        [SugarColumn(ColumnName = "liquidWeightAfterRinse", IsNullable = false)]
        public decimal LiquidWeightAfterRinse { get; set; } = (decimal)0; // 润洗后净重，非空

        [SugarColumn(ColumnName = "weightStatesAfterRinse", IsNullable = false)]
        public int WeightStatesAfterRinse { get; set; } = 0; // 润洗后重量状态，非空

        [SugarColumn(ColumnName = "afterRinseUpdateTime", IsNullable = false)]
        public DateTime? AfterRinseUpdateTime { get; set; } = DateTime.Now; // 润洗后上传时间，非空 (默认当前时间)

        [SugarColumn(ColumnName = "deleteStates", IsNullable = true)]
        public string DeleteStates { get; set; } // 删除状态，可空

        [SugarColumn(ColumnName = "rinseUpdateToMESStates", IsNullable = false)]
        public int RinseUpdateToMESStates { get; set; } = 0; // 润洗上传MES状态，非空

        [SugarColumn(ColumnName = "rinseUpdateToMESTime", IsNullable = true)]
        public DateTime? RinseUpdateToMESTime { get; set; } // 润洗上传MES时间，可空
    }
}