using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Test14_Secote.IndustrialUI.Data
{
    public class DatabaseSeeder
    {
        private readonly SQLiteDataService _db;

        public DatabaseSeeder(SQLiteDataService dbService)
        {
            _db = dbService;
            // MANDATORY: 为 ExcelDataReader 注册旧版编码，以兼容读取老式 XLS 文件
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        #region Safe Parsers
        private double SafeDouble(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Contains("#NULL!")) return 0;
            input = input.Replace("\"", "").Trim();

            // Apple Standard: 强制使用固定区域格式
            return double.TryParse(input, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result) ? result : 0;
        }

        private int SafeInt(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Contains("#NULL!")) return 0;
            // 处理整数被导出为 1.0 格式的异常场景
            if (double.TryParse(input.Replace("\"", "").Trim(), out double temp)) return (int)temp;
            return 0;
        }

        #endregion

        public string RunImport(string folderPath)
        {
            var stopwatch = Stopwatch.StartNew();
            var alarmList = new List<AlarmRecord>();
            var statusList = new List<StatusRecord>();
            var snList = new List<SnTrackingRecord>();
            var yieldList = new List<YieldRecord>();

            try
            {
                string[] allFiles = Directory.GetFiles(folderPath, "*.*")
                    .Where(f => f.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                foreach (var file in allFiles)
                {
                    string fileName = Path.GetFileName(file);

                    // ==============================================================
                    // BRANCH A: 原生二进制文件（.xls、.xlsx）
                    // ==============================================================
                    if (file.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) ||
                        file.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        using (var stream = File.OpenRead(file))
                        using (var reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            DataTable dt = reader.AsDataSet().Tables[0];
                            for (int i = 1; i < dt.Rows.Count; i++) // Skip header
                            {
                                DataRow row = dt.Rows[i];
                                if (string.IsNullOrWhiteSpace(row[0]?.ToString())) continue;

                                ProcessRow(fileName,
                                    dt.Columns.Count,
                                    index => row[index]?.ToString().Trim() ?? "",
                                    alarmList, statusList, snList, yieldList);
                            }
                        }
                    }
                    // ==============================================================
                    // BRANCH B: 纯文本文件（.csv、.txt、MDBPlus 伪装导出文件）
                    // ==============================================================
                    else
                    {
                        // GBK is standard for Chinese factory exports
                        var lines = new List<string>();
                        using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        using (var sr = new StreamReader(fs, Encoding.GetEncoding("GBK")))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                lines.Add(line);
                            }
                        }

                        // FIX: 使用 lines.Count 替代 lines.Length，移除数组转换操作！
                        for (int i = 1; i < lines.Count; i++) // 跳过表头
                        {
                            if (string.IsNullOrWhiteSpace(lines[i])) continue;
                            string[] cols = lines[i].Split(new char[] { ',', '\t', ';', '|' });

                            ProcessRow(fileName,
                                cols.Length,
                                index => index < cols.Length ? cols[index].Trim() : "",
                                alarmList, statusList, snList, yieldList);
                        }
                    }
                }

                // 高速批量插入
                _db.BulkInsertAlarms(alarmList);
                _db.BulkInsertStatus(statusList);
                _db.BulkInsertSn(snList);
                _db.BulkInsertYield(yieldList);

                stopwatch.Stop();
                return $"导入成功 (Import Complete) in {stopwatch.ElapsedMilliseconds} ms!\n\n报警 (Alarms): {alarmList.Count}\n状态 (Status): {statusList.Count}\nSN信息 (SNs): {snList.Count}\n产量 (Yield): {yieldList.Count}";
            }
            catch (Exception ex)
            {
                return $"导入失败 (Import Failed): {ex.Message}";
            }
        }

        // ==========================================
        // 统一行处理器（严格数据格式校验器）
        // ==========================================
        private void ProcessRow(string fileName, int colCount, Func<int, string> getCol,
            List<AlarmRecord> alarms, List<StatusRecord> statuses, List<SnTrackingRecord> sns, List<YieldRecord> yields)
        {
            // 报警数据 (Total fields: 8)
            if (fileName.Contains("报警") && colCount >= 8)
            {
                alarms.Add(new AlarmRecord
                {
                    Date1 = getCol(0),
                    StartTime = getCol(1),
                    EndTime = getCol(2),
                    TimeInState = SafeDouble(getCol(3)),
                    ErrorCode = getCol(4),
                    ErrorMessage = getCol(5),
                    ErrorDetail = getCol(6),
                    Occurrences = SafeInt(getCol(7))
                });
            }
            // 状态数据 (Total fields: 3, Date inferred from filename)
            else if ((fileName.Contains("状态时间") || fileName.Contains("状态信息")) && colCount >= 3)
            {
                // Extract 8-digit date from filename (e.g., 20240414)
                string dateVal = Regex.Match(fileName, @"\d{8}").Value;

                statuses.Add(new StatusRecord
                {
                    Date1 = string.IsNullOrEmpty(dateVal) ? "UNKNOWN" : dateVal,
                    StatusMode = SafeInt(getCol(0)),
                    TotalTime = SafeInt(getCol(1)),
                    Notes = getCol(2)
                });
            }
            // SN数据 (Total fields: 10)
            else if (fileName.Contains("SN") && colCount >= 10)
            {
                sns.Add(new SnTrackingRecord
                {
                    DataDate = getCol(0),
                    Shift = getCol(1),
                    UnitSN = getCol(2),
                    ComponentSN = getCol(3),
                    StartTime = getCol(4),
                    EndTime = getCol(5),
                    Pass = getCol(6).Trim().ToUpper(), // Directly grabs "TRUE" or "FALSE"
                    CT = SafeDouble(getCol(7)),
                    HiveState = SafeInt(getCol(8)),
                    Tossing = SafeInt(getCol(9))
                });
            }
            // 产量数据 (Total fields: 30) - Indices: 25, 26, 27, 28 contain the totals
            else if (fileName.Contains("产量") && colCount >= 29)
            {
                yields.Add(new YieldRecord
                {
                    Date = getCol(0),
                    TotalCount = SafeInt(getCol(25)),
                    GoodCount = SafeInt(getCol(26)),
                    DayShiftCount = SafeInt(getCol(27)),
                    NightShiftCount = SafeInt(getCol(28))
                });
            }
        }
    }
}