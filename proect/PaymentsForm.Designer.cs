namespace proect
{
    partial class PaymentsForm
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
            dataGridView1 = new DataGridView();
            comboCharges = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            textBoxAmount = new TextBox();
            buttonAdd = new Button();
            buttonDelete = new Button();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(823, 404);
            dataGridView1.TabIndex = 0;
            // 
            // comboCharges
            // 
            comboCharges.FormattingEnabled = true;
            comboCharges.Location = new Point(139, 46);
            comboCharges.Name = "comboCharges";
            comboCharges.Size = new Size(145, 25);
            comboCharges.TabIndex = 1;
            comboCharges.Text = "Начисление";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(139, 87);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(145, 25);
            dateTimePicker1.TabIndex = 2;
            // 
            // textBoxAmount
            // 
            textBoxAmount.Location = new Point(104, 134);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(180, 25);
            textBoxAmount.TabIndex = 3;
            textBoxAmount.KeyPress += textBoxAmount_KeyPress;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.SteelBlue;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.ForeColor = Color.White;
            buttonAdd.Location = new Point(35, 186);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(100, 40);
            buttonAdd.TabIndex = 4;
            buttonAdd.Text = "Оплатить";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.SteelBlue;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.ForeColor = Color.White;
            buttonDelete.Location = new Point(169, 186);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(100, 40);
            buttonDelete.TabIndex = 5;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboCharges);
            groupBox1.Controls.Add(buttonAdd);
            groupBox1.Controls.Add(buttonDelete);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(textBoxAmount);
            groupBox1.Dock = DockStyle.Left;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(303, 404);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Оплата";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 137);
            label3.Name = "label3";
            label3.Size = new Size(52, 19);
            label3.TabIndex = 8;
            label3.Text = "Сумма";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 93);
            label2.Name = "label2";
            label2.Size = new Size(89, 19);
            label2.TabIndex = 7;
            label2.Text = "Дата оплаты";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 46);
            label1.Name = "label1";
            label1.Size = new Size(85, 19);
            label1.TabIndex = 6;
            label1.Text = "Начисление";
            // 
            // PaymentsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(823, 404);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Font = new Font("Segoe UI", 10F);
            Name = "PaymentsForm";
            Text = "PaymentsForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private ComboBox comboCharges;
        private DateTimePicker dateTimePicker1;
        private TextBox textBoxAmount;
        private Button buttonAdd;
        private Button buttonDelete;
        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}