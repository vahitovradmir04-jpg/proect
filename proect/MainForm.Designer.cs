namespace proect
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonUsers = new Button();
            buttonServices = new Button();
            buttonCharges = new Button();
            buttonPayments = new Button();
            button5 = new Button();
            panel1 = new Panel();
            panelMain = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // buttonUsers
            // 
            buttonUsers.FlatStyle = FlatStyle.Flat;
            buttonUsers.ForeColor = Color.White;
            buttonUsers.Location = new Point(37, 40);
            buttonUsers.Name = "buttonUsers";
            buttonUsers.Size = new Size(180, 50);
            buttonUsers.TabIndex = 0;
            buttonUsers.Text = "Пользователи";
            buttonUsers.UseVisualStyleBackColor = true;
            buttonUsers.Click += buttonUsers_Click;
            // 
            // buttonServices
            // 
            buttonServices.BackColor = Color.SteelBlue;
            buttonServices.FlatStyle = FlatStyle.Flat;
            buttonServices.ForeColor = Color.White;
            buttonServices.Location = new Point(37, 113);
            buttonServices.Name = "buttonServices";
            buttonServices.Size = new Size(180, 50);
            buttonServices.TabIndex = 1;
            buttonServices.Text = "Услуги";
            buttonServices.UseVisualStyleBackColor = false;
            buttonServices.Click += buttonServices_Click;
            // 
            // buttonCharges
            // 
            buttonCharges.FlatStyle = FlatStyle.Flat;
            buttonCharges.ForeColor = Color.White;
            buttonCharges.Location = new Point(37, 190);
            buttonCharges.Name = "buttonCharges";
            buttonCharges.Size = new Size(180, 50);
            buttonCharges.TabIndex = 2;
            buttonCharges.Text = "Начисления";
            buttonCharges.UseVisualStyleBackColor = true;
            buttonCharges.Click += buttonCharges_Click;
            // 
            // buttonPayments
            // 
            buttonPayments.FlatStyle = FlatStyle.Flat;
            buttonPayments.ForeColor = Color.White;
            buttonPayments.Location = new Point(37, 263);
            buttonPayments.Name = "buttonPayments";
            buttonPayments.Size = new Size(180, 50);
            buttonPayments.TabIndex = 3;
            buttonPayments.Text = "Оплаты";
            buttonPayments.UseVisualStyleBackColor = true;
            buttonPayments.Click += buttonPayments_Click;
            // 
            // button5
            // 
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.White;
            button5.Location = new Point(37, 342);
            button5.Name = "button5";
            button5.Size = new Size(180, 50);
            button5.TabIndex = 4;
            button5.Text = "Выход";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(buttonUsers);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(buttonServices);
            panel1.Controls.Add(buttonPayments);
            panel1.Controls.Add(buttonCharges);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(269, 644);
            panel1.TabIndex = 5;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(269, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1183, 644);
            panelMain.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1452, 644);
            Controls.Add(panelMain);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Информационная система ЖКХ";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button buttonUsers;
        private Button buttonServices;
        private Button buttonCharges;
        private Button buttonPayments;
        private Button button5;
        private Panel panel1;
        private Panel panelMain;
    }
}
