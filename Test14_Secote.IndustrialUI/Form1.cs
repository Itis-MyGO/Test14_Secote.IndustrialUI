using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test14_Secote.IndustrialUI.Data;

namespace Test14_Secote.IndustrialUI
{
    public partial class Form1 : Form
    {
        private readonly SQLiteDataService _dbService;

        public Form1()
        {
            InitializeComponent();

            // Initialize基于Dapper的数据库
            _dbService = new SQLiteDataService();

            // EnableUI渲染
            EnableDoubleBuffering(dgvResults);

            dtpStartDate.Value = DateTime.Now.AddDays(-7);// Default to last 7 days
            dtpEndDate.Value = DateTime.Now;

            // Trigger the UI reset
            lstTableSelect.SelectedIndex = 0;
        }
        // ==========================================
        // UI DYNAMIC CONTROLS
        // ==========================================
        private void lstTableSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = lstTableSelect.SelectedItem?.ToString() ?? "";

            if (selected == "SN信息表")
            {
                cmbQueryCondition.Enabled = true;
                cmbQueryCondition.Items.Clear();
                cmbQueryCondition.Items.Add("按日期范围查询");
                cmbQueryCondition.Items.Add("按SN查询");
                cmbQueryCondition.Items.Add("按CT时间查询");
                cmbQueryCondition.Items.Add("组合查询");
                cmbQueryCondition.SelectedIndex = 0;
            }
            else
            {
                cmbQueryCondition.Items.Clear();
                cmbQueryCondition.Items.Add("按日期范围查询");
                cmbQueryCondition.SelectedIndex = 0;
                cmbQueryCondition.Enabled = false;
            }
        }

        private void cmbQueryCondition_SelectedIndexChanged(object sender, EventArgs e)
        {
            string condition = cmbQueryCondition.SelectedItem?.ToString() ?? "";

            // 先关闭所有控件
            dtpStartDate.Enabled = false;
            dtpEndDate.Enabled = false;
            txtSnFilter.Enabled = false;
            cmbOperator.Enabled = false;
            numCtTime.Enabled = false;

            // 仅启用当前所需控件
            if (condition == "按日期范围查询" || condition == "组合查询")
            {
                dtpStartDate.Enabled = true;
                dtpEndDate.Enabled = true;
            }
            if (condition == "按SN查询" || condition == "组合查询")
            {
                txtSnFilter.Enabled = true;
            }
            if (condition == "按CT时间查询" || condition == "组合查询")
            {
                cmbOperator.Enabled = true;
                numCtTime.Enabled = true;
            }
        }

        // ==========================================
        // TAB 1: 高速查询
        // ==========================================
        private void btnQuery_Click(object sender, EventArgs e)
        {
            string startStr = dtpStartDate.Value.ToString("yyyyMMdd");
            string endStr = dtpEndDate.Value.ToString("yyyyMMdd");
            string snFilter = txtSnFilter.Text.Trim();
            string operatorSymbol = cmbOperator.Text;
            double ctTime = (double)numCtTime.Value;

            string selectedTable = lstTableSelect.SelectedItem?.ToString() ?? "";
            string condition = cmbQueryCondition.SelectedItem?.ToString() ?? "";

            bool useDate = condition == "按日期范围查询" || condition == "组合查询";
            bool useSn = condition == "按SN查询" || condition == "组合查询";
            bool useCt = condition == "按CT时间查询" || condition == "组合查询";

            dgvResults.DataSource = null;
            dgvResults.ScrollBars = ScrollBars.Both;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvResults.AutoGenerateColumns = true;

            try
            {
                int rowCount = 0;

                if (selectedTable == "SN信息表")
                {
                    // ==========================================
                    // 阶段 1：前置安检 (必须在查库之前)
                    // ==========================================

                    // 防呆1：选了SN查询，但没填SN码
                    if (useSn && string.IsNullOrEmpty(snFilter) && condition != "组合查询")
                    {
                        MessageBox.Show("您选择了按SN查询，但未输入任何内容。\n请扫描或输入完整的SN码。", "操作提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtSnFilter.Focus();
                        return; // 直接踢出，后面的查库绝对不会执行
                    }

                    // 防呆2：如果不是组合查询，且开启了SN查询，必须严格校验长度
                    if (useSn && condition != "组合查询" && snFilter.Length != 4)
                    {
                        MessageBox.Show($"查询需要严格的 4 位尾号，您当前输入了 {snFilter.Length} 位。\n请检查后重新输入。", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtSnFilter.Focus();
                        txtSnFilter.SelectAll();
                        return; // 直接踢出
                    }

                    // 防呆3：优雅降级。如果瞎选组合查询却什么都不填，自动降级为日期查询
                    if (condition == "组合查询" && string.IsNullOrEmpty(snFilter) && string.IsNullOrWhiteSpace(operatorSymbol))
                    {
                        useDate = true; // 此时改变状态，因为还没查库，改变依然有效！
                    }

                    // ==========================================
                    // 阶段 2：安检全过，正式执行核心动作
                    // ==========================================
                    var data = _dbService.QuerySnData(startStr, endStr, snFilter, operatorSymbol, ctTime, useDate, useSn, useCt);
                    rowCount = data.Count;
                    dgvResults.DataSource = data;
                }
                else if (selectedTable.Contains("报警"))
                {
                    var data = _dbService.GetAlarmsByDateRange(startStr, endStr);
                    rowCount = data.Count;
                    dgvResults.DataSource = data;
                }
                else if (selectedTable.Contains("状态时间"))
                {
                    var data = _dbService.GetStatusTime(startStr, endStr);
                    rowCount = data.Count;
                    dgvResults.DataSource = data;
                }
                else if (selectedTable.Contains("产量"))
                {
                    var data = _dbService.GetYieldData(startStr, endStr);
                    rowCount = data.Count;
                    dgvResults.DataSource = data;
                }

                if (dgvResults.Columns["Id"] != null) dgvResults.Columns["Id"].Visible = false;
                dgvResults.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
                MessageBox.Show($"数据库查询成功！找到了 {rowCount} 行数据。\n(Found {rowCount} rows!)", "Query Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数据库查询错误 (Database Error): {ex.Message}");
            }
        }

        // ==========================================
        // TAB 2: 数据插入
        // ==========================================
        private void btnWriteYield_Click(object sender, EventArgs e)
        {
            // 1. 显式定义变量 (严格遵循易于调试的标准)
            int totalCount = (int)numTotalYield.Value;
            int goodCount = (int)numGoodYield.Value;
            DateTime selectedDate = dtpYieldDate.Value;

            // 2. 防御性数据校验
            if (goodCount > totalCount)
            {
                MessageBox.Show("逻辑错误: 良品数不能大于总产量。\n(Logical Error: Good count cannot exceed Total count.)",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int dayShiftCount = 0;
            int nightShiftCount = 0;

            try
            {
                // 4. 对象初始化
                var yieldData = new YieldRecord
                {
                    Date = selectedDate.ToString("yyyyMMdd"),
                    TotalCount = totalCount,
                    GoodCount = goodCount,
                    DayShiftCount = dayShiftCount,
                    NightShiftCount = nightShiftCount
                };

                // 5. 数据库 Execution
                _dbService.BulkInsertYield(new List<YieldRecord> { yieldData });

                MessageBox.Show("产量数据写入成功!\n(Yield data saved successfully!)", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"写入失败 (Write Error): {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // TAB 3: 数据导入
        // ==========================================
        private async void btnImportCsv_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "请选择包含 XLS 数据文件的文件夹 (Select the folder containing data files)";

                if (folderDialog.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(folderDialog.SelectedPath))
                {
                    return;
                }

                btnImportCsv.Enabled = false;
                btnImportCsv.Text = "正在导入... (Importing)";
                btnQuery.Enabled = false;
                lstTableSelect.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                string targetFolder = folderDialog.SelectedPath;
                var seeder = new DatabaseSeeder(_dbService);

                try
                {
                    string resultMessage = await Task.Run(() => seeder.RunImport(targetFolder));
                    MessageBox.Show(resultMessage, "Data Seeding", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"严重错误 (Critical Error): {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnImportCsv.Enabled = true;
                    btnImportCsv.Text = "一键导入CSV";
                    btnQuery.Enabled = true;
                    lstTableSelect.Enabled = true;
                    this.Cursor = Cursors.Default;
                }
            }
        }
        // ==========================================
        // 可扩展性优化：消除UI渲染卡顿
        // ==========================================
        private void EnableDoubleBuffering(DataGridView dgv)
        {
            // 利用反射启用WinForms框架的DoubleBuffered特性
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.SetProperty,
                null,
                dgv,
                new object[] { true });
        }
    }
}