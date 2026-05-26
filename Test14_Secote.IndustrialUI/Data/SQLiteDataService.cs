using Microsoft.Data.Sqlite;
using Dapper;
using System.Collections.Generic;
using System.IO;
using System;

namespace Test14_Secote.IndustrialUI.Data
{
    public class SQLiteDataService
    {
        private readonly string _connectionString;

        public SQLiteDataService()
        {
            // 将数据库锁定至应用程序所在的绝对目录
            string absolutePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MachineData.db");
            _connectionString = $"Data Source={absolutePath};";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS SnTracking (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        DataDate TEXT, Shift TEXT, UnitSN TEXT, ComponentSN TEXT,
                        StartTime TEXT, EndTime TEXT, Pass TEXT, 
                        CT REAL, HiveState INTEGER, Tossing INTEGER,
                        UNIQUE(UnitSN, StartTime) -- Apple Standard: Prevent duplicate SNs
                    )");

                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS AlarmHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date1 TEXT, StartTime TEXT, EndTime TEXT, TimeInState REAL, 
                        ErrorCode TEXT, ErrorMessage TEXT, ErrorDetail TEXT, Occurrences INTEGER,
                        UNIQUE(Date1, StartTime, ErrorCode) -- Apple Standard: Prevent duplicate Alarms
                    )");

                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS ProductionYield (
                        Date TEXT PRIMARY KEY, TotalCount INTEGER, GoodCount INTEGER, 
                        DayShiftCount INTEGER, NightShiftCount INTEGER
                    )");

                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS StatusTime (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date1 TEXT, StatusMode INTEGER, TotalTime INTEGER, Notes TEXT,
                        UNIQUE(Date1, StatusMode, TotalTime) -- Apple Standard: Prevent duplicate Status logs
                    )");

                // ==========================================
                // PRAGMA 参数调优
                // ==========================================
                // 1. 开启预写式日志（WAL），大幅提升高并发读写速度
                connection.Execute("PRAGMA journal_mode = WAL;");

                // 2. Synchronous = NORMAL is extremely safe in WAL mode, 性能比 FULL mode快 10x
                connection.Execute("PRAGMA synchronous = NORMAL;");

                // 3. 将内存缓存提升至 ~20MB，实现高频查询极速响应
                connection.Execute("PRAGMA cache_size = -20000;");

                // 4. 自动清理：删除旧记录时自动回收硬盘存储空间
                connection.Execute("PRAGMA auto_vacuum = INCREMENTAL;");
            }
        }

        // ==========================================
        // 批量插入
        // ==========================================
        public void BulkInsertAlarms(List<AlarmRecord> alarms)
        {
            if (alarms.Count == 0) return;
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open(); using (var t = connection.BeginTransaction())
                {
                    connection.Execute("INSERT INTO AlarmHistory (Date1, StartTime, EndTime, TimeInState, ErrorCode, ErrorMessage, ErrorDetail, Occurrences) VALUES (@Date1, @StartTime, @EndTime, @TimeInState, @ErrorCode, @ErrorMessage, @ErrorDetail, @Occurrences)", alarms, t); t.Commit();
                }
            }
        }

        public void BulkInsertStatus(List<StatusRecord> statuses)
        {
            if (statuses.Count == 0) return;
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open(); using (var t = connection.BeginTransaction())
                {
                    connection.Execute("INSERT INTO StatusTime (Date1, StatusMode, TotalTime, Notes) VALUES (@Date1, @StatusMode, @TotalTime, @Notes)", statuses, t); t.Commit();
                }
            }
        }

        public void BulkInsertSn(List<SnTrackingRecord> sns)
        {
            if (sns.Count == 0) return;
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open(); using (var t = connection.BeginTransaction())
                {
                    connection.Execute("INSERT INTO SnTracking (DataDate, Shift, UnitSN, ComponentSN, StartTime, EndTime, Pass, CT, HiveState, Tossing) VALUES (@DataDate, @Shift, @UnitSN, @ComponentSN, @StartTime, @EndTime, @Pass, @CT, @HiveState, @Tossing)", sns, t); t.Commit();
                }
            }
        }

        public void BulkInsertYield(List<YieldRecord> yields)
        {
            if (yields.Count == 0) return;
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open(); using (var t = connection.BeginTransaction())
                {
                    connection.Execute("INSERT OR REPLACE INTO ProductionYield (Date, TotalCount, GoodCount, DayShiftCount, NightShiftCount) VALUES (@Date, @TotalCount, @GoodCount, @DayShiftCount, @NightShiftCount)", yields, t); t.Commit();
                }
            }
        }

        // ==========================================
        // 高级查询（功能已恢复）
        // ==========================================

        // 1. 起止日期查询
        public List<AlarmRecord> GetAlarmsByDateRange(string startStr, string endStr)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                string sql = "SELECT * FROM AlarmHistory WHERE REPLACE(REPLACE(Date1, '-', ''), '/', '') >= @Start AND REPLACE(REPLACE(Date1, '-', ''), '/', '') <= @End LIMIT 1000";
                return connection.Query<AlarmRecord>(sql, new { Start = startStr, End = endStr }).AsList();
            }
        }

        // 2. CT 时间查询（基于时长触发告警）
        public List<AlarmRecord> GetAlarmsWithCT(string start, string end, string op, double ctTime)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                string sql = $"SELECT * FROM AlarmHistory WHERE REPLACE(REPLACE(Date1, '-', ''), '/', '') >= @Start AND REPLACE(REPLACE(Date1, '-', ''), '/', '') <= @End AND TimeInState {op} @CT LIMIT 1000";
                return connection.Query<AlarmRecord>(sql, new { Start = start, End = end, CT = ctTime }).AsList();
            }
        }

        // 3. SN 码后 4 位查询、周期时间查询 & 动态筛选逻辑
        public List<SnTrackingRecord> QuerySnData(string start, string end, string snFilter, string op, double ctTime, bool useDate, bool useSn, bool useCt)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                // 以返回全量数据的基础查询为初始语句
                string sql = "SELECT * FROM SnTracking WHERE 1=1";

                // 仅动态叠加用户手动enable的筛选条件
                if (useDate)
                {
                    sql += " AND REPLACE(REPLACE(DataDate, '-', ''), '/', '') >= @Start AND REPLACE(REPLACE(DataDate, '-', ''), '/', '') <= @End";
                }

                if (useSn && !string.IsNullOrEmpty(snFilter))
                {
                    sql += " AND UnitSN LIKE @SnParam";
                }

                if (useCt && !string.IsNullOrWhiteSpace(op))
                {
                    sql += $" AND CT {op} @CT";
                }

                sql += " LIMIT 1000"; // 避免加载 4 万行以上数据时 WinForms 界面卡死

                return connection.Query<SnTrackingRecord>(sql, new { Start = start, End = end, SnParam = $"%{snFilter}", CT = ctTime }).AsList();
            }
        }

        public List<YieldRecord> GetYieldData(string start, string end)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                return connection.Query<YieldRecord>("SELECT * FROM ProductionYield WHERE REPLACE(REPLACE(Date, '-', ''), '/', '') >= @Start AND REPLACE(REPLACE(Date, '-', ''), '/', '') <= @End", new { Start = start, End = end }).AsList();
            }
        }

        public List<StatusRecord> GetStatusTime(string start, string end)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                return connection.Query<StatusRecord>("SELECT * FROM StatusTime WHERE REPLACE(REPLACE(Date1, '-', ''), '/', '') >= @Start AND REPLACE(REPLACE(Date1, '-', ''), '/', '') <= @End", new { Start = start, End = end }).AsList();
            }
        }
    }
}