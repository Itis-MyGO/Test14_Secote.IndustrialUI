namespace Test14_Secote.IndustrialUI
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabQuery = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lstTableSelect = new System.Windows.Forms.ListBox();
            this.btnImportCsv = new System.Windows.Forms.Button();
            this.numCtTime = new System.Windows.Forms.NumericUpDown();
            this.cmbOperator = new System.Windows.Forms.ComboBox();
            this.cmbQueryCondition = new System.Windows.Forms.ComboBox();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.btnQuery = new System.Windows.Forms.Button();
            this.txtSnFilter = new System.Windows.Forms.RichTextBox();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.tabYieldWrite = new System.Windows.Forms.TabPage();
            this.btnWriteYield = new System.Windows.Forms.Button();
            this.numNightShift = new System.Windows.Forms.NumericUpDown();
            this.numDayShift = new System.Windows.Forms.NumericUpDown();
            this.numGoodYield = new System.Windows.Forms.NumericUpDown();
            this.numTotalYield = new System.Windows.Forms.NumericUpDown();
            this.dtpYieldDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabQuery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCtTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.tabYieldWrite.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNightShift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDayShift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGoodYield)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTotalYield)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabQuery);
            this.tabControl1.Controls.Add(this.tabYieldWrite);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1378, 844);
            this.tabControl1.TabIndex = 0;
            // 
            // tabQuery
            // 
            this.tabQuery.Controls.Add(this.label8);
            this.tabQuery.Controls.Add(this.label7);
            this.tabQuery.Controls.Add(this.label6);
            this.tabQuery.Controls.Add(this.label5);
            this.tabQuery.Controls.Add(this.label4);
            this.tabQuery.Controls.Add(this.label3);
            this.tabQuery.Controls.Add(this.label2);
            this.tabQuery.Controls.Add(this.label1);
            this.tabQuery.Controls.Add(this.lstTableSelect);
            this.tabQuery.Controls.Add(this.btnImportCsv);
            this.tabQuery.Controls.Add(this.numCtTime);
            this.tabQuery.Controls.Add(this.cmbOperator);
            this.tabQuery.Controls.Add(this.cmbQueryCondition);
            this.tabQuery.Controls.Add(this.dgvResults);
            this.tabQuery.Controls.Add(this.btnQuery);
            this.tabQuery.Controls.Add(this.txtSnFilter);
            this.tabQuery.Controls.Add(this.dtpEndDate);
            this.tabQuery.Controls.Add(this.dtpStartDate);
            this.tabQuery.Location = new System.Drawing.Point(4, 28);
            this.tabQuery.Name = "tabQuery";
            this.tabQuery.Padding = new System.Windows.Forms.Padding(3);
            this.tabQuery.Size = new System.Drawing.Size(1370, 812);
            this.tabQuery.TabIndex = 0;
            this.tabQuery.Text = "SN Query";
            this.tabQuery.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(581, 131);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 18);
            this.label8.TabIndex = 18;
            this.label8.Text = "Query Results";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(125, 676);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(179, 18);
            this.label7.TabIndex = 17;
            this.label7.Text = "Last 4 Digits of SN";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(375, 600);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 18);
            this.label6.TabIndex = 16;
            this.label6.Text = "CT Time";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(122, 600);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 18);
            this.label5.TabIndex = 15;
            this.label5.Text = "Operation";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(372, 501);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 18);
            this.label4.TabIndex = 14;
            this.label4.Text = "End Time";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(122, 501);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 18);
            this.label3.TabIndex = 13;
            this.label3.Text = "Start Time";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(122, 404);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(152, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Query Conditions";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(122, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 18);
            this.label1.TabIndex = 11;
            this.label1.Text = "Table";
            // 
            // lstTableSelect
            // 
            this.lstTableSelect.FormattingEnabled = true;
            this.lstTableSelect.ItemHeight = 18;
            this.lstTableSelect.Items.AddRange(new object[] {
            "20240413状态时间统计",
            "20240414报警信息统计",
            "20240414状态时间统计",
            "20240415报警信息统计",
            "20240415状态时间统计",
            "20240416报警信息统计",
            "20240416状态时间统计",
            "20240418报警信息统计",
            "20240418状态时间统计",
            "20240419报警信息统计",
            "20240419状态时间统计",
            "SN信息表",
            "产量统计"});
            this.lstTableSelect.Location = new System.Drawing.Point(125, 50);
            this.lstTableSelect.Name = "lstTableSelect";
            this.lstTableSelect.Size = new System.Drawing.Size(196, 256);
            this.lstTableSelect.TabIndex = 10;
            this.lstTableSelect.SelectedIndexChanged += new System.EventHandler(this.lstTableSelect_SelectedIndexChanged);
            // 
            // btnImportCsv
            // 
            this.btnImportCsv.Location = new System.Drawing.Point(1121, 50);
            this.btnImportCsv.Name = "btnImportCsv";
            this.btnImportCsv.Size = new System.Drawing.Size(200, 100);
            this.btnImportCsv.TabIndex = 9;
            this.btnImportCsv.Text = "ImportCsv";
            this.btnImportCsv.UseVisualStyleBackColor = true;
            this.btnImportCsv.Click += new System.EventHandler(this.btnImportCsv_Click);
            // 
            // numCtTime
            // 
            this.numCtTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numCtTime.DecimalPlaces = 2;
            this.numCtTime.Location = new System.Drawing.Point(375, 625);
            this.numCtTime.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.numCtTime.Name = "numCtTime";
            this.numCtTime.Size = new System.Drawing.Size(120, 28);
            this.numCtTime.TabIndex = 8;
            // 
            // cmbOperator
            // 
            this.cmbOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperator.FormattingEnabled = true;
            this.cmbOperator.Items.AddRange(new object[] {
            ">",
            "=",
            "<"});
            this.cmbOperator.Location = new System.Drawing.Point(125, 625);
            this.cmbOperator.Name = "cmbOperator";
            this.cmbOperator.Size = new System.Drawing.Size(121, 26);
            this.cmbOperator.TabIndex = 7;
            // 
            // cmbQueryCondition
            // 
            this.cmbQueryCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQueryCondition.FormattingEnabled = true;
            this.cmbQueryCondition.Items.AddRange(new object[] {
            "按起始时间查询",
            "按SN查询",
            "按CT时间查询"});
            this.cmbQueryCondition.Location = new System.Drawing.Point(125, 425);
            this.cmbQueryCondition.Name = "cmbQueryCondition";
            this.cmbQueryCondition.Size = new System.Drawing.Size(151, 26);
            this.cmbQueryCondition.TabIndex = 6;
            this.cmbQueryCondition.SelectedIndexChanged += new System.EventHandler(this.cmbQueryCondition_SelectedIndexChanged);
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvResults.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.EnableHeadersVisualStyles = false;
            this.dgvResults.Location = new System.Drawing.Point(581, 156);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowHeadersWidth = 25;
            this.dgvResults.RowTemplate.Height = 30;
            this.dgvResults.Size = new System.Drawing.Size(781, 619);
            this.dgvResults.TabIndex = 5;
            // 
            // btnQuery
            // 
            this.btnQuery.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuery.Location = new System.Drawing.Point(375, 675);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(200, 100);
            this.btnQuery.TabIndex = 4;
            this.btnQuery.Text = "Query";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // txtSnFilter
            // 
            this.txtSnFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSnFilter.Location = new System.Drawing.Point(125, 700);
            this.txtSnFilter.MaxLength = 4;
            this.txtSnFilter.Multiline = false;
            this.txtSnFilter.Name = "txtSnFilter";
            this.txtSnFilter.Size = new System.Drawing.Size(100, 30);
            this.txtSnFilter.TabIndex = 2;
            this.txtSnFilter.Text = "";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CustomFormat = "yyyy/MM/dd HH:mm:ss";
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEndDate.Location = new System.Drawing.Point(375, 525);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(151, 28);
            this.dtpEndDate.TabIndex = 1;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CustomFormat = "yyyy/MM/dd HH:mm:ss";
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartDate.Location = new System.Drawing.Point(125, 525);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(151, 28);
            this.dtpStartDate.TabIndex = 0;
            // 
            // tabYieldWrite
            // 
            this.tabYieldWrite.Controls.Add(this.label13);
            this.tabYieldWrite.Controls.Add(this.label12);
            this.tabYieldWrite.Controls.Add(this.label11);
            this.tabYieldWrite.Controls.Add(this.label10);
            this.tabYieldWrite.Controls.Add(this.label9);
            this.tabYieldWrite.Controls.Add(this.btnWriteYield);
            this.tabYieldWrite.Controls.Add(this.numNightShift);
            this.tabYieldWrite.Controls.Add(this.numDayShift);
            this.tabYieldWrite.Controls.Add(this.numGoodYield);
            this.tabYieldWrite.Controls.Add(this.numTotalYield);
            this.tabYieldWrite.Controls.Add(this.dtpYieldDate);
            this.tabYieldWrite.Location = new System.Drawing.Point(4, 28);
            this.tabYieldWrite.Name = "tabYieldWrite";
            this.tabYieldWrite.Padding = new System.Windows.Forms.Padding(3);
            this.tabYieldWrite.Size = new System.Drawing.Size(1370, 812);
            this.tabYieldWrite.TabIndex = 1;
            this.tabYieldWrite.Text = "Yield Write";
            this.tabYieldWrite.UseVisualStyleBackColor = true;
            // 
            // btnWriteYield
            // 
            this.btnWriteYield.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWriteYield.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWriteYield.Location = new System.Drawing.Point(702, 453);
            this.btnWriteYield.Name = "btnWriteYield";
            this.btnWriteYield.Size = new System.Drawing.Size(200, 100);
            this.btnWriteYield.TabIndex = 5;
            this.btnWriteYield.Text = "Write/Update";
            this.btnWriteYield.UseVisualStyleBackColor = true;
            this.btnWriteYield.Click += new System.EventHandler(this.btnWriteYield_Click);
            // 
            // numNightShift
            // 
            this.numNightShift.Location = new System.Drawing.Point(125, 425);
            this.numNightShift.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numNightShift.Name = "numNightShift";
            this.numNightShift.Size = new System.Drawing.Size(120, 28);
            this.numNightShift.TabIndex = 4;
            // 
            // numDayShift
            // 
            this.numDayShift.Location = new System.Drawing.Point(125, 300);
            this.numDayShift.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numDayShift.Name = "numDayShift";
            this.numDayShift.Size = new System.Drawing.Size(120, 28);
            this.numDayShift.TabIndex = 3;
            // 
            // numGoodYield
            // 
            this.numGoodYield.Location = new System.Drawing.Point(125, 175);
            this.numGoodYield.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numGoodYield.Name = "numGoodYield";
            this.numGoodYield.Size = new System.Drawing.Size(120, 28);
            this.numGoodYield.TabIndex = 2;
            // 
            // numTotalYield
            // 
            this.numTotalYield.Location = new System.Drawing.Point(125, 50);
            this.numTotalYield.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numTotalYield.Name = "numTotalYield";
            this.numTotalYield.Size = new System.Drawing.Size(120, 28);
            this.numTotalYield.TabIndex = 1;
            // 
            // dtpYieldDate
            // 
            this.dtpYieldDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpYieldDate.Location = new System.Drawing.Point(125, 525);
            this.dtpYieldDate.Name = "dtpYieldDate";
            this.dtpYieldDate.Size = new System.Drawing.Size(200, 28);
            this.dtpYieldDate.TabIndex = 0;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(122, 29);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(98, 18);
            this.label9.TabIndex = 7;
            this.label9.Text = "TotalYield";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(122, 154);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(89, 18);
            this.label10.TabIndex = 8;
            this.label10.Text = "GoodYield";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(125, 276);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(80, 18);
            this.label11.TabIndex = 9;
            this.label11.Text = "DayShift";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(125, 401);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(98, 18);
            this.label12.TabIndex = 10;
            this.label12.Text = "NightShift";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(125, 501);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(89, 18);
            this.label13.TabIndex = 11;
            this.label13.Text = "YieldDate";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1378, 844);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabQuery.ResumeLayout(false);
            this.tabQuery.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCtTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.tabYieldWrite.ResumeLayout(false);
            this.tabYieldWrite.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNightShift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDayShift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGoodYield)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTotalYield)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabQuery;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.RichTextBox txtSnFilter;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.TabPage tabYieldWrite;
        private System.Windows.Forms.NumericUpDown numCtTime;
        private System.Windows.Forms.ComboBox cmbOperator;
        private System.Windows.Forms.ComboBox cmbQueryCondition;
        private System.Windows.Forms.Button btnWriteYield;
        private System.Windows.Forms.NumericUpDown numNightShift;
        private System.Windows.Forms.NumericUpDown numDayShift;
        private System.Windows.Forms.NumericUpDown numGoodYield;
        private System.Windows.Forms.NumericUpDown numTotalYield;
        private System.Windows.Forms.DateTimePicker dtpYieldDate;
        private System.Windows.Forms.Button btnImportCsv;
        private System.Windows.Forms.ListBox lstTableSelect;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
    }
}

