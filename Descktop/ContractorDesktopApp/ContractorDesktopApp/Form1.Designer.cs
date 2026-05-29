namespace ContractorDesktopApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            gbMainInfo = new GroupBox();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            txtGln = new TextBox();
            txtKpp = new TextBox();
            txtInn = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtName = new TextBox();
            gbAddress = new GroupBox();
            label21 = new Label();
            label11 = new Label();
            txtBuilding = new TextBox();
            label10 = new Label();
            txtHouse = new TextBox();
            label9 = new Label();
            txtStreet = new TextBox();
            label8 = new Label();
            txtCity = new TextBox();
            label7 = new Label();
            txtPostalCode = new TextBox();
            label6 = new Label();
            label5 = new Label();
            txtRegion = new TextBox();
            txtCountry = new TextBox();
            gbBankDetails = new GroupBox();
            label24 = new Label();
            label23 = new Label();
            label22 = new Label();
            label14 = new Label();
            txtCorrAccount = new TextBox();
            label13 = new Label();
            txtCheckingAccount = new TextBox();
            label12 = new Label();
            txtBik = new TextBox();
            gbResponsible = new GroupBox();
            label25 = new Label();
            label16 = new Label();
            txtOwner = new TextBox();
            label15 = new Label();
            txtEmail = new TextBox();
            gbSystems = new GroupBox();
            clbSystems = new CheckedListBox();
            btnSubmit = new Button();
            rtbResult = new RichTextBox();
            label17 = new Label();
            gbMainInfo.SuspendLayout();
            gbAddress.SuspendLayout();
            gbBankDetails.SuspendLayout();
            gbResponsible.SuspendLayout();
            gbSystems.SuspendLayout();
            SuspendLayout();
            // 
            // gbMainInfo
            // 
            gbMainInfo.BackColor = Color.LightGray;
            gbMainInfo.Controls.Add(label20);
            gbMainInfo.Controls.Add(label19);
            gbMainInfo.Controls.Add(label18);
            gbMainInfo.Controls.Add(txtGln);
            gbMainInfo.Controls.Add(txtKpp);
            gbMainInfo.Controls.Add(txtInn);
            gbMainInfo.Controls.Add(label4);
            gbMainInfo.Controls.Add(label3);
            gbMainInfo.Controls.Add(label2);
            gbMainInfo.Controls.Add(label1);
            gbMainInfo.Controls.Add(txtName);
            gbMainInfo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gbMainInfo.Location = new Point(12, 21);
            gbMainInfo.Name = "gbMainInfo";
            gbMainInfo.Size = new Size(374, 197);
            gbMainInfo.TabIndex = 0;
            gbMainInfo.TabStop = false;
            gbMainInfo.Text = "Основные данные";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label20.Location = new Point(123, 182);
            label20.Name = "label20";
            label20.Size = new Size(43, 12);
            label20.TabIndex = 10;
            label20.Text = "13 цифр";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label19.Location = new Point(123, 142);
            label19.Name = "label19";
            label19.Size = new Size(39, 12);
            label19.TabIndex = 9;
            label19.Text = "9 цифр";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label18.Location = new Point(123, 98);
            label18.Name = "label18";
            label18.Size = new Size(77, 12);
            label18.TabIndex = 8;
            label18.Text = "10 или 12 цифр";
            // 
            // txtGln
            // 
            txtGln.Location = new Point(123, 158);
            txtGln.Name = "txtGln";
            txtGln.Size = new Size(233, 23);
            txtGln.TabIndex = 7;
            txtGln.Text = "1234567890123";
            // 
            // txtKpp
            // 
            txtKpp.Location = new Point(123, 116);
            txtKpp.Name = "txtKpp";
            txtKpp.Size = new Size(233, 23);
            txtKpp.TabIndex = 6;
            txtKpp.Text = "770123456";
            // 
            // txtInn
            // 
            txtInn.Location = new Point(123, 72);
            txtInn.Name = "txtInn";
            txtInn.Size = new Size(233, 23);
            txtInn.TabIndex = 5;
            txtInn.Text = "1234567890";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 161);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 4;
            label4.Text = "GLN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 119);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 3;
            label3.Text = "КПП";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 75);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 2;
            label2.Text = "ИНН";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 37);
            label1.Name = "label1";
            label1.Size = new Size(91, 15);
            label1.TabIndex = 1;
            label1.Text = "Наименование";
            // 
            // txtName
            // 
            txtName.Location = new Point(123, 34);
            txtName.Name = "txtName";
            txtName.Size = new Size(233, 23);
            txtName.TabIndex = 0;
            txtName.Text = "ООО Альфа Тест";
            // 
            // gbAddress
            // 
            gbAddress.BackColor = Color.LightGray;
            gbAddress.Controls.Add(label21);
            gbAddress.Controls.Add(label11);
            gbAddress.Controls.Add(txtBuilding);
            gbAddress.Controls.Add(label10);
            gbAddress.Controls.Add(txtHouse);
            gbAddress.Controls.Add(label9);
            gbAddress.Controls.Add(txtStreet);
            gbAddress.Controls.Add(label8);
            gbAddress.Controls.Add(txtCity);
            gbAddress.Controls.Add(label7);
            gbAddress.Controls.Add(txtPostalCode);
            gbAddress.Controls.Add(label6);
            gbAddress.Controls.Add(label5);
            gbAddress.Controls.Add(txtRegion);
            gbAddress.Controls.Add(txtCountry);
            gbAddress.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gbAddress.Location = new Point(12, 238);
            gbAddress.Name = "gbAddress";
            gbAddress.Size = new Size(374, 327);
            gbAddress.TabIndex = 1;
            gbAddress.TabStop = false;
            gbAddress.Text = "Адрес";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label21.Location = new Point(123, 145);
            label21.Name = "label21";
            label21.Size = new Size(39, 12);
            label21.TabIndex = 11;
            label21.Text = "6 цифр";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(15, 292);
            label11.Name = "label11";
            label11.Size = new Size(104, 15);
            label11.TabIndex = 18;
            label11.Text = "Корпус/Строение";
            // 
            // txtBuilding
            // 
            txtBuilding.Location = new Point(123, 289);
            txtBuilding.Name = "txtBuilding";
            txtBuilding.Size = new Size(233, 23);
            txtBuilding.TabIndex = 17;
            txtBuilding.Text = "корпус 2";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 253);
            label10.Name = "label10";
            label10.Size = new Size(32, 15);
            label10.TabIndex = 16;
            label10.Text = "Дом";
            // 
            // txtHouse
            // 
            txtHouse.Location = new Point(123, 250);
            txtHouse.Name = "txtHouse";
            txtHouse.Size = new Size(233, 23);
            txtHouse.TabIndex = 15;
            txtHouse.Text = "15А";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 207);
            label9.Name = "label9";
            label9.Size = new Size(40, 15);
            label9.TabIndex = 14;
            label9.Text = "Улица";
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(123, 204);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(233, 23);
            txtStreet.TabIndex = 13;
            txtStreet.Text = "Олимпийский проспект";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 168);
            label8.Name = "label8";
            label8.Size = new Size(40, 15);
            label8.TabIndex = 12;
            label8.Text = "Город";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(123, 165);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(233, 23);
            txtCity.TabIndex = 11;
            txtCity.Text = "Мытищи";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 122);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 10;
            label7.Text = "Индекс";
            // 
            // txtPostalCode
            // 
            txtPostalCode.Location = new Point(123, 119);
            txtPostalCode.Name = "txtPostalCode";
            txtPostalCode.Size = new Size(233, 23);
            txtPostalCode.TabIndex = 9;
            txtPostalCode.Text = "141021";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 79);
            label6.Name = "label6";
            label6.Size = new Size(46, 15);
            label6.TabIndex = 8;
            label6.Text = "Регион";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 35);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 3;
            label5.Text = "Страна";
            // 
            // txtRegion
            // 
            txtRegion.Location = new Point(123, 76);
            txtRegion.Name = "txtRegion";
            txtRegion.Size = new Size(233, 23);
            txtRegion.TabIndex = 7;
            txtRegion.Text = "Московская область";
            // 
            // txtCountry
            // 
            txtCountry.Location = new Point(123, 32);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(233, 23);
            txtCountry.TabIndex = 2;
            txtCountry.Text = "Россия";
            // 
            // gbBankDetails
            // 
            gbBankDetails.BackColor = Color.LightGray;
            gbBankDetails.Controls.Add(label24);
            gbBankDetails.Controls.Add(label23);
            gbBankDetails.Controls.Add(label22);
            gbBankDetails.Controls.Add(label14);
            gbBankDetails.Controls.Add(txtCorrAccount);
            gbBankDetails.Controls.Add(label13);
            gbBankDetails.Controls.Add(txtCheckingAccount);
            gbBankDetails.Controls.Add(label12);
            gbBankDetails.Controls.Add(txtBik);
            gbBankDetails.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gbBankDetails.Location = new Point(406, 21);
            gbBankDetails.Name = "gbBankDetails";
            gbBankDetails.Size = new Size(374, 197);
            gbBankDetails.TabIndex = 2;
            gbBankDetails.TabStop = false;
            gbBankDetails.Text = "Банковские данные";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label24.Location = new Point(117, 142);
            label24.Name = "label24";
            label24.Size = new Size(45, 12);
            label24.TabIndex = 21;
            label24.Text = "20 цифр";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label23.Location = new Point(117, 98);
            label23.Name = "label23";
            label23.Size = new Size(45, 12);
            label23.TabIndex = 20;
            label23.Text = "20 цифр";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label22.Location = new Point(117, 57);
            label22.Name = "label22";
            label22.Size = new Size(39, 12);
            label22.TabIndex = 19;
            label22.Text = "9 цифр";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(9, 119);
            label14.Name = "label14";
            label14.Size = new Size(65, 15);
            label14.TabIndex = 7;
            label14.Text = "Корр. счет";
            // 
            // txtCorrAccount
            // 
            txtCorrAccount.Location = new Point(117, 116);
            txtCorrAccount.Name = "txtCorrAccount";
            txtCorrAccount.Size = new Size(233, 23);
            txtCorrAccount.TabIndex = 6;
            txtCorrAccount.Text = "30101810400000000225";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(9, 75);
            label13.Name = "label13";
            label13.Size = new Size(100, 15);
            label13.TabIndex = 5;
            label13.Text = "Рассчётный счет";
            // 
            // txtCheckingAccount
            // 
            txtCheckingAccount.Location = new Point(117, 72);
            txtCheckingAccount.Name = "txtCheckingAccount";
            txtCheckingAccount.Size = new Size(233, 23);
            txtCheckingAccount.TabIndex = 4;
            txtCheckingAccount.Text = "40702810900000012345";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(9, 37);
            label12.Name = "label12";
            label12.Size = new Size(27, 15);
            label12.TabIndex = 3;
            label12.Text = "Бик";
            // 
            // txtBik
            // 
            txtBik.Location = new Point(117, 34);
            txtBik.Name = "txtBik";
            txtBik.Size = new Size(233, 23);
            txtBik.TabIndex = 2;
            txtBik.Text = "044525225";
            // 
            // gbResponsible
            // 
            gbResponsible.BackColor = Color.LightGray;
            gbResponsible.Controls.Add(label25);
            gbResponsible.Controls.Add(label16);
            gbResponsible.Controls.Add(txtOwner);
            gbResponsible.Controls.Add(label15);
            gbResponsible.Controls.Add(txtEmail);
            gbResponsible.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gbResponsible.Location = new Point(406, 238);
            gbResponsible.Name = "gbResponsible";
            gbResponsible.Size = new Size(374, 124);
            gbResponsible.TabIndex = 3;
            gbResponsible.TabStop = false;
            gbResponsible.Text = "Отвественный";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold);
            label25.Location = new Point(117, 57);
            label25.Name = "label25";
            label25.Size = new Size(108, 12);
            label25.TabIndex = 22;
            label25.Text = "Пример: user@mail.ru";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(9, 76);
            label16.Name = "label16";
            label16.Size = new Size(34, 15);
            label16.TabIndex = 5;
            label16.Text = "ФИО";
            // 
            // txtOwner
            // 
            txtOwner.Location = new Point(117, 73);
            txtOwner.Name = "txtOwner";
            txtOwner.Size = new Size(233, 23);
            txtOwner.TabIndex = 4;
            txtOwner.Text = "Иван Инванов Иванович";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(9, 34);
            label15.Name = "label15";
            label15.Size = new Size(36, 15);
            label15.TabIndex = 3;
            label15.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(117, 31);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(233, 23);
            txtEmail.TabIndex = 2;
            txtEmail.Text = "ivanov@test-company.ru";
            // 
            // gbSystems
            // 
            gbSystems.BackColor = SystemColors.Control;
            gbSystems.Controls.Add(clbSystems);
            gbSystems.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gbSystems.Location = new Point(406, 383);
            gbSystems.Name = "gbSystems";
            gbSystems.Size = new Size(374, 123);
            gbSystems.TabIndex = 4;
            gbSystems.TabStop = false;
            gbSystems.Text = "Выбор систем для выгрузки";
            // 
            // clbSystems
            // 
            clbSystems.FormattingEnabled = true;
            clbSystems.Location = new Point(9, 23);
            clbSystems.Name = "clbSystems";
            clbSystems.Size = new Size(359, 94);
            clbSystems.TabIndex = 0;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = SystemColors.ActiveCaption;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnSubmit.ForeColor = SystemColors.Desktop;
            btnSubmit.Location = new Point(12, 586);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(374, 81);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "Создать контрагента и выгрузить";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // rtbResult
            // 
            rtbResult.BackColor = Color.White;
            rtbResult.BorderStyle = BorderStyle.FixedSingle;
            rtbResult.Location = new Point(406, 530);
            rtbResult.Name = "rtbResult";
            rtbResult.ReadOnly = true;
            rtbResult.Size = new Size(374, 137);
            rtbResult.TabIndex = 6;
            rtbResult.Text = "";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label17.Location = new Point(406, 509);
            label17.Name = "label17";
            label17.Size = new Size(117, 15);
            label17.TabIndex = 8;
            label17.Text = "Результат операции";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(799, 679);
            Controls.Add(label17);
            Controls.Add(rtbResult);
            Controls.Add(btnSubmit);
            Controls.Add(gbSystems);
            Controls.Add(gbResponsible);
            Controls.Add(gbBankDetails);
            Controls.Add(gbAddress);
            Controls.Add(gbMainInfo);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Портал создания контрагентов";
            Load += Form1_Load;
            gbMainInfo.ResumeLayout(false);
            gbMainInfo.PerformLayout();
            gbAddress.ResumeLayout(false);
            gbAddress.PerformLayout();
            gbBankDetails.ResumeLayout(false);
            gbBankDetails.PerformLayout();
            gbResponsible.ResumeLayout(false);
            gbResponsible.PerformLayout();
            gbSystems.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbMainInfo;
        private Label label1;
        private TextBox txtName;
        private GroupBox gbAddress;
        private GroupBox gbBankDetails;
        private GroupBox gbResponsible;
        private GroupBox gbSystems;
        private Button btnSubmit;
        private RichTextBox rtbResult;
        private TextBox txtGln;
        private TextBox txtKpp;
        private TextBox txtInn;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label11;
        private TextBox txtBuilding;
        private Label label10;
        private TextBox txtHouse;
        private Label label9;
        private TextBox txtStreet;
        private Label label8;
        private TextBox txtCity;
        private Label label7;
        private TextBox txtPostalCode;
        private Label label6;
        private Label label5;
        private TextBox txtRegion;
        private TextBox txtCountry;
        private Label label14;
        private TextBox txtCorrAccount;
        private Label label13;
        private TextBox txtCheckingAccount;
        private Label label12;
        private TextBox txtBik;
        private Label label16;
        private TextBox txtOwner;
        private Label label15;
        private TextBox txtEmail;
        private CheckedListBox clbSystems;
        private Label label17;
        private Label label18;
        private Label label20;
        private Label label19;
        private Label label21;
        private Label label24;
        private Label label23;
        private Label label22;
        private Label label25;
    }
}
