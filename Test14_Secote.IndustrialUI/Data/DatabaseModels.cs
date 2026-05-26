namespace Test14_Secote.IndustrialUI.Data
{
    // SN信息表 (Total fields: 10)
    public class SnTrackingRecord
    {
        public string DataDate { get; set; }
        public string Shift { get; set; }
        public string UnitSN { get; set; }
        public string ComponentSN { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }

        // THE FIX: 现已修改为纯字符串类型，WinForms 会自动渲染文本列
        public string Pass { get; set; }

        public double CT { get; set; }
        public int HiveState { get; set; }
        public int Tossing { get; set; }
    }

    // 报警信息统计 (Total fields: 8)
    public class AlarmRecord
    {
        public string Date1 { get; set; }        // e.g. 20240414
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public double TimeInState { get; set; }  // e.g. 154.43
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorDetail { get; set; }
        public int Occurrences { get; set; }     // 次数
    }

    // 状态时间统计 (Total fields: 3 in file + 1 inferred date)
    public class StatusRecord
    {
        public string Date1 { get; set; }        // Inferred from filename (e.g. 20240414)
        public int StatusMode { get; set; }      // 状态模式 (0, 1, 2...)
        public int TotalTime { get; set; }       // 总计时间 (seconds)
        public string Notes { get; set; }        // 备注 (NA)
    }

    // 产量统计 (Total fields: 30)
    public class YieldRecord
    {
        public string Date { get; set; }
        public int TotalCount { get; set; }      // 总数
        public int GoodCount { get; set; }       // 良品数
        public int DayShiftCount { get; set; }   // 白班总数
        public int NightShiftCount { get; set; } // 夜班总数
    }
}