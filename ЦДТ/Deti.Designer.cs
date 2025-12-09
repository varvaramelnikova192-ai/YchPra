using System;

namespace ЦДТ
{
    partial class Deti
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
            this.детиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.центр_детского_творчестваDataSet = new ЦДТ.Центр_детского_творчестваDataSet();
            this.детиTableAdapter = new ЦДТ.Центр_детского_творчестваDataSetTableAdapters.ДетиTableAdapter();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttonSortByLastName = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.детиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.центр_детского_творчестваDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 55);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(788, 376);
            this.dataGridView1.TabIndex = 0;
            // 
            // детиBindingSource
            // 
            this.детиBindingSource.DataMember = "Дети";
            this.детиBindingSource.DataSource = this.центр_детского_творчестваDataSet;
            // 
            // центр_детского_творчестваDataSet
            // 
            this.центр_детского_творчестваDataSet.DataSetName = "Центр_детского_творчестваDataSet";
            this.центр_детского_творчестваDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // детиTableAdapter
            // 
            this.детиTableAdapter.ClearBeforeFill = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(3, 439);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(415, 30);
            this.textBox1.TabIndex = 1;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // buttonSortByLastName
            // 
            this.buttonSortByLastName.Location = new System.Drawing.Point(416, 439);
            this.buttonSortByLastName.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSortByLastName.Name = "buttonSortByLastName";
            this.buttonSortByLastName.Size = new System.Drawing.Size(375, 32);
            this.buttonSortByLastName.TabIndex = 2;
            this.buttonSortByLastName.Text = "Сортировка по Фамилии";
            this.buttonSortByLastName.UseVisualStyleBackColor = true;
            this.buttonSortByLastName.Click += new System.EventHandler(this.buttonSortByLastName_Click);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAdd.Location = new System.Drawing.Point(3, 4);
            this.buttonAdd.Margin = new System.Windows.Forms.Padding(4);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(150, 43);
            this.buttonAdd.TabIndex = 3;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(160, 4);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(149, 43);
            this.buttonDelete.TabIndex = 4;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // Deti
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 494);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonSortByLastName);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Deti";
            this.Text = "Deti";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.детиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.центр_детского_творчестваDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Центр_детского_творчестваDataSet центр_детского_творчестваDataSet;
        private System.Windows.Forms.BindingSource детиBindingSource;
        private Центр_детского_творчестваDataSetTableAdapters.ДетиTableAdapter детиTableAdapter;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttonSortByLastName;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonDelete;

        public EventHandler Deti_Load { get; private set; }
    }
}