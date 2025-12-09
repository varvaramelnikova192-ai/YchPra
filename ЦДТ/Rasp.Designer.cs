namespace ЦДТ
{
    partial class Rasp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.центр_детского_творчестваDataSet = new ЦДТ.Центр_детского_творчестваDataSet();
            this.расписаниеBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.расписаниеTableAdapter = new ЦДТ.Центр_детского_творчестваDataSetTableAdapters.РасписаниеTableAdapter();
            this.названиеКружкаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.понедельникDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.вторникDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.средаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.четвергDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.пятницаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.центр_детского_творчестваDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.расписаниеBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.названиеКружкаDataGridViewTextBoxColumn,
            this.понедельникDataGridViewTextBoxColumn,
            this.вторникDataGridViewTextBoxColumn,
            this.средаDataGridViewTextBoxColumn,
            this.четвергDataGridViewTextBoxColumn,
            this.пятницаDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.расписаниеBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(16, 16);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1055, 498);
            this.dataGridView1.TabIndex = 0;
            // 
            // центр_детского_творчестваDataSet
            // 
            this.центр_детского_творчестваDataSet.DataSetName = "Центр_детского_творчестваDataSet";
            this.центр_детского_творчестваDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // расписаниеBindingSource
            // 
            this.расписаниеBindingSource.DataMember = "Расписание";
            this.расписаниеBindingSource.DataSource = this.центр_детского_творчестваDataSet;
            // 
            // расписаниеTableAdapter
            // 
            this.расписаниеTableAdapter.ClearBeforeFill = true;
            // 
            // названиеКружкаDataGridViewTextBoxColumn
            // 
            this.названиеКружкаDataGridViewTextBoxColumn.DataPropertyName = "Название кружка";
            this.названиеКружкаDataGridViewTextBoxColumn.HeaderText = "Название кружка";
            this.названиеКружкаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.названиеКружкаDataGridViewTextBoxColumn.Name = "названиеКружкаDataGridViewTextBoxColumn";
            this.названиеКружкаDataGridViewTextBoxColumn.Width = 125;
            // 
            // понедельникDataGridViewTextBoxColumn
            // 
            this.понедельникDataGridViewTextBoxColumn.DataPropertyName = "Понедельник";
            this.понедельникDataGridViewTextBoxColumn.HeaderText = "Понедельник";
            this.понедельникDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.понедельникDataGridViewTextBoxColumn.Name = "понедельникDataGridViewTextBoxColumn";
            this.понедельникDataGridViewTextBoxColumn.Width = 125;
            // 
            // вторникDataGridViewTextBoxColumn
            // 
            this.вторникDataGridViewTextBoxColumn.DataPropertyName = "Вторник";
            this.вторникDataGridViewTextBoxColumn.HeaderText = "Вторник";
            this.вторникDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.вторникDataGridViewTextBoxColumn.Name = "вторникDataGridViewTextBoxColumn";
            this.вторникDataGridViewTextBoxColumn.Width = 125;
            // 
            // средаDataGridViewTextBoxColumn
            // 
            this.средаDataGridViewTextBoxColumn.DataPropertyName = "Среда";
            this.средаDataGridViewTextBoxColumn.HeaderText = "Среда";
            this.средаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.средаDataGridViewTextBoxColumn.Name = "средаDataGridViewTextBoxColumn";
            this.средаDataGridViewTextBoxColumn.Width = 125;
            // 
            // четвергDataGridViewTextBoxColumn
            // 
            this.четвергDataGridViewTextBoxColumn.DataPropertyName = "Четверг";
            this.четвергDataGridViewTextBoxColumn.HeaderText = "Четверг";
            this.четвергDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.четвергDataGridViewTextBoxColumn.Name = "четвергDataGridViewTextBoxColumn";
            this.четвергDataGridViewTextBoxColumn.Width = 125;
            // 
            // пятницаDataGridViewTextBoxColumn
            // 
            this.пятницаDataGridViewTextBoxColumn.DataPropertyName = "Пятница";
            this.пятницаDataGridViewTextBoxColumn.HeaderText = "Пятница";
            this.пятницаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.пятницаDataGridViewTextBoxColumn.Name = "пятницаDataGridViewTextBoxColumn";
            this.пятницаDataGridViewTextBoxColumn.Width = 125;
            // 
            // Rasp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 619);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Rasp";
            this.Text = "Rasp";
            this.Load += new System.EventHandler(this.Rasp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.центр_детского_творчестваDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.расписаниеBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Центр_детского_творчестваDataSet центр_детского_творчестваDataSet;
        private System.Windows.Forms.BindingSource расписаниеBindingSource;
        private Центр_детского_творчестваDataSetTableAdapters.РасписаниеTableAdapter расписаниеTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn названиеКружкаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn понедельникDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn вторникDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn средаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn четвергDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn пятницаDataGridViewTextBoxColumn;
    }
}