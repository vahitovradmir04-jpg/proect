namespace proect
{
    partial class ChargesForm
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
            comboUsers = new ComboBox();
            comboServices = new ComboBox();
            textBoxAmount = new TextBox();
            textBoxPeriod = new TextBox();
            buttonAdd = new Button();
            buttonDelete = new Button();
            groupBox1 = new GroupBox();
            label4 = new Label();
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
            dataGridView1.Size = new Size(789, 411);
            dataGridView1.TabIndex = 0;
            // 
            // comboUsers
            // 
            comboUsers.FormattingEnabled = true;
            comboUsers.Location = new Point(119, 70);
            comboUsers.Name = "comboUsers";
            comboUsers.Size = new Size(121, 25);
            comboUsers.TabIndex = 1;
            // 
            // comboServices
            // 
            comboServices.FormattingEnabled = true;
            comboServices.Location = new Point(119, 111);
            comboServices.Name = "comboServices";
            comboServices.Size = new Size(121, 25);
            comboServices.TabIndex = 2;
            // 
            // textBoxAmount
            // 
            textBoxAmount.Location = new Point(91, 150);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(180, 25);
            textBoxAmount.TabIndex = 3;
            textBoxAmount.KeyPress += textBoxAmount_KeyPress;
            // 
            // textBoxPeriod
            // 
            textBoxPeriod.Location = new Point(91, 194);
            textBoxPeriod.Name = "textBoxPeriod";
            textBoxPeriod.Size = new Size(180, 25);
            textBoxPeriod.TabIndex = 4;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.SteelBlue;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.ForeColor = Color.White;
            buttonAdd.Location = new Point(24, 262);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(100, 40);
            buttonAdd.TabIndex = 5;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.SteelBlue;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.ForeColor = Color.White;
            buttonDelete.Location = new Point(155, 262);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(100, 40);
            buttonDelete.TabIndex = 6;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(buttonDelete);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboUsers);
            groupBox1.Controls.Add(comboServices);
            groupBox1.Controls.Add(buttonAdd);
            groupBox1.Controls.Add(textBoxAmount);
            groupBox1.Controls.Add(textBoxPeriod);
            groupBox1.Dock = DockStyle.Left;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(286, 411);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Оплата";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 200);
            label4.Name = "label4";
            label4.Size = new Size(52, 19);
            label4.TabIndex = 10;
            label4.Text = "Сумма";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 156);
            label3.Name = "label3";
            label3.Size = new Size(58, 19);
            label3.TabIndex = 9;
            label3.Text = "Период";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 117);
            label2.Name = "label2";
            label2.Size = new Size(49, 19);
            label2.TabIndex = 8;
            label2.Text = "Услуга";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 73);
            label1.Name = "label1";
            label1.Size = new Size(96, 19);
            label1.TabIndex = 7;
            label1.Text = "Пользователь";
            // 
            // ChargesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(789, 411);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Font = new Font("Segoe UI", 10F);
            Name = "ChargesForm";
            Text = "ChargesForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private ComboBox comboUsers;
        private ComboBox comboServices;
        private TextBox textBoxAmount;
        private TextBox textBoxPeriod;
        private Button buttonAdd;
        private Button buttonDelete;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}