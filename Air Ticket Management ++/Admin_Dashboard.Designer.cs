namespace Air_Ticket_Management___
{
    partial class Admin_Dashboard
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
            promocodebtn = new Button();
            userManagementbtn = new Button();
            logoutbtn = new Button();
            flightPanel = new Panel();
            searchField = new TextBox();
            flightlistgrid = new DataGridView();
            label10 = new Label();
            deletebtn = new Button();
            updatebtn = new Button();
            addbtn = new Button();
            destinationcombo = new ComboBox();
            sourcecombo = new ComboBox();
            seatsField = new TextBox();
            label9 = new Label();
            timePicker = new DateTimePicker();
            datePicker = new DateTimePicker();
            label7 = new Label();
            label6 = new Label();
            priceField = new TextBox();
            label8 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            refundbtn = new Button();
            flightManagementbtn = new Button();
            ticketManagementbtn = new Button();
            flightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)flightlistgrid).BeginInit();
            SuspendLayout();
            // 
            // promocodebtn
            // 
            promocodebtn.BackColor = Color.Transparent;
            promocodebtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            promocodebtn.ForeColor = Color.Black;
            promocodebtn.Location = new Point(12, 238);
            promocodebtn.Name = "promocodebtn";
            promocodebtn.Size = new Size(218, 53);
            promocodebtn.TabIndex = 12;
            promocodebtn.Text = "Promo Code";
            promocodebtn.UseVisualStyleBackColor = false;
            // 
            // userManagementbtn
            // 
            userManagementbtn.BackColor = Color.Transparent;
            userManagementbtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            userManagementbtn.ForeColor = Color.Black;
            userManagementbtn.Location = new Point(12, 360);
            userManagementbtn.Name = "userManagementbtn";
            userManagementbtn.Size = new Size(218, 53);
            userManagementbtn.TabIndex = 13;
            userManagementbtn.Text = "User Management";
            userManagementbtn.UseVisualStyleBackColor = false;
            // 
            // logoutbtn
            // 
            logoutbtn.BackColor = Color.Transparent;
            logoutbtn.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logoutbtn.ForeColor = Color.Red;
            logoutbtn.Location = new Point(12, 530);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Size = new Size(218, 53);
            logoutbtn.TabIndex = 14;
            logoutbtn.Text = "LOGOUT";
            logoutbtn.UseVisualStyleBackColor = false;
            logoutbtn.Click += logoutbtn_Click;
            // 
            // flightPanel
            // 
            flightPanel.Controls.Add(searchField);
            flightPanel.Controls.Add(flightlistgrid);
            flightPanel.Controls.Add(label10);
            flightPanel.Controls.Add(deletebtn);
            flightPanel.Controls.Add(updatebtn);
            flightPanel.Controls.Add(addbtn);
            flightPanel.Controls.Add(destinationcombo);
            flightPanel.Controls.Add(sourcecombo);
            flightPanel.Controls.Add(seatsField);
            flightPanel.Controls.Add(label9);
            flightPanel.Controls.Add(timePicker);
            flightPanel.Controls.Add(datePicker);
            flightPanel.Controls.Add(label7);
            flightPanel.Controls.Add(label6);
            flightPanel.Controls.Add(priceField);
            flightPanel.Controls.Add(label8);
            flightPanel.Controls.Add(label5);
            flightPanel.Controls.Add(label4);
            flightPanel.Controls.Add(label3);
            flightPanel.Controls.Add(label2);
            flightPanel.Location = new Point(267, 103);
            flightPanel.Name = "flightPanel";
            flightPanel.Size = new Size(954, 558);
            flightPanel.TabIndex = 15;
            // 
            // searchField
            // 
            searchField.Location = new Point(637, 28);
            searchField.Name = "searchField";
            searchField.PlaceholderText = "Search";
            searchField.Size = new Size(295, 27);
            searchField.TabIndex = 35;
            // 
            // flightlistgrid
            // 
            flightlistgrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            flightlistgrid.Location = new Point(411, 76);
            flightlistgrid.Name = "flightlistgrid";
            flightlistgrid.RowHeadersWidth = 51;
            flightlistgrid.Size = new Size(521, 431);
            flightlistgrid.TabIndex = 34;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = SystemColors.Control;
            label10.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(411, 17);
            label10.Name = "label10";
            label10.Size = new Size(146, 38);
            label10.TabIndex = 33;
            label10.Text = "Flight List";
            // 
            // deletebtn
            // 
            deletebtn.BackColor = Color.Transparent;
            deletebtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            deletebtn.ForeColor = Color.Black;
            deletebtn.Location = new Point(253, 470);
            deletebtn.Name = "deletebtn";
            deletebtn.Size = new Size(95, 37);
            deletebtn.TabIndex = 32;
            deletebtn.Text = "Delete";
            deletebtn.UseVisualStyleBackColor = false;
            // 
            // updatebtn
            // 
            updatebtn.BackColor = Color.Transparent;
            updatebtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            updatebtn.ForeColor = Color.Black;
            updatebtn.Location = new Point(134, 470);
            updatebtn.Name = "updatebtn";
            updatebtn.Size = new Size(95, 37);
            updatebtn.TabIndex = 31;
            updatebtn.Text = "Update";
            updatebtn.UseVisualStyleBackColor = false;
            // 
            // addbtn
            // 
            addbtn.BackColor = Color.Transparent;
            addbtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            addbtn.ForeColor = Color.Black;
            addbtn.Location = new Point(16, 470);
            addbtn.Name = "addbtn";
            addbtn.Size = new Size(95, 37);
            addbtn.TabIndex = 17;
            addbtn.Text = "Add";
            addbtn.UseVisualStyleBackColor = false;
            // 
            // destinationcombo
            // 
            destinationcombo.FormattingEnabled = true;
            destinationcombo.Items.AddRange(new object[] { "DAC", "CGP", "ZYL", "SPD" });
            destinationcombo.Location = new Point(16, 257);
            destinationcombo.Name = "destinationcombo";
            destinationcombo.Size = new Size(276, 28);
            destinationcombo.TabIndex = 30;
            // 
            // sourcecombo
            // 
            sourcecombo.FormattingEnabled = true;
            sourcecombo.Items.AddRange(new object[] { "DAC", "CGP", "ZYL", "SPD" });
            sourcecombo.Location = new Point(16, 172);
            sourcecombo.Name = "sourcecombo";
            sourcecombo.Size = new Size(276, 28);
            sourcecombo.TabIndex = 29;
            // 
            // seatsField
            // 
            seatsField.Location = new Point(193, 427);
            seatsField.Name = "seatsField";
            seatsField.Size = new Size(155, 27);
            seatsField.TabIndex = 28;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(193, 390);
            label9.Name = "label9";
            label9.Size = new Size(81, 20);
            label9.TabIndex = 27;
            label9.Text = "Total Seats";
            // 
            // timePicker
            // 
            timePicker.Format = DateTimePickerFormat.Time;
            timePicker.Location = new Point(179, 341);
            timePicker.Name = "timePicker";
            timePicker.Size = new Size(113, 27);
            timePicker.TabIndex = 26;
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(16, 341);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(136, 27);
            datePicker.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(179, 308);
            label7.Name = "label7";
            label7.Size = new Size(113, 20);
            label7.TabIndex = 24;
            label7.Text = "Deperture Time";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 308);
            label6.Name = "label6";
            label6.Size = new Size(41, 20);
            label6.TabIndex = 22;
            label6.Text = "Date";
            // 
            // priceField
            // 
            priceField.Location = new Point(16, 427);
            priceField.Name = "priceField";
            priceField.Size = new Size(143, 27);
            priceField.TabIndex = 21;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 390);
            label8.Name = "label8";
            label8.Size = new Size(41, 20);
            label8.TabIndex = 20;
            label8.Text = "Price";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 214);
            label5.Name = "label5";
            label5.Size = new Size(85, 20);
            label5.TabIndex = 20;
            label5.Text = "Destination";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 135);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 18;
            label4.Text = "Source";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(16, 76);
            label3.Name = "label3";
            label3.Size = new Size(231, 28);
            label3.TabIndex = 17;
            label3.Text = "Add New / Update Flight";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(16, 17);
            label2.Name = "label2";
            label2.Size = new Size(276, 38);
            label2.TabIndex = 17;
            label2.Text = "Flight Management";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(441, 29);
            label1.Name = "label1";
            label1.Size = new Size(428, 38);
            label1.TabIndex = 16;
            label1.Text = "Air Ticket Management System";
            // 
            // refundbtn
            // 
            refundbtn.BackColor = Color.Transparent;
            refundbtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            refundbtn.ForeColor = Color.Black;
            refundbtn.Location = new Point(12, 301);
            refundbtn.Name = "refundbtn";
            refundbtn.Size = new Size(218, 53);
            refundbtn.TabIndex = 17;
            refundbtn.Text = "Refund";
            refundbtn.UseVisualStyleBackColor = false;
            // 
            // flightManagementbtn
            // 
            flightManagementbtn.BackColor = Color.Transparent;
            flightManagementbtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            flightManagementbtn.ForeColor = Color.Black;
            flightManagementbtn.Location = new Point(12, 120);
            flightManagementbtn.Name = "flightManagementbtn";
            flightManagementbtn.Size = new Size(218, 53);
            flightManagementbtn.TabIndex = 10;
            flightManagementbtn.Text = "Flight Management";
            flightManagementbtn.UseVisualStyleBackColor = false;
            flightManagementbtn.Click += flightManagementbtn_Click;
            // 
            // ticketManagementbtn
            // 
            ticketManagementbtn.BackColor = Color.Transparent;
            ticketManagementbtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            ticketManagementbtn.ForeColor = Color.Black;
            ticketManagementbtn.Location = new Point(12, 179);
            ticketManagementbtn.Name = "ticketManagementbtn";
            ticketManagementbtn.Size = new Size(218, 53);
            ticketManagementbtn.TabIndex = 11;
            ticketManagementbtn.Text = "Ticket Management";
            ticketManagementbtn.UseVisualStyleBackColor = false;
            // 
            // Admin_Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 673);
            Controls.Add(refundbtn);
            Controls.Add(label1);
            Controls.Add(logoutbtn);
            Controls.Add(userManagementbtn);
            Controls.Add(promocodebtn);
            Controls.Add(ticketManagementbtn);
            Controls.Add(flightManagementbtn);
            Controls.Add(flightPanel);
            Name = "Admin_Dashboard";
            Text = " Admin Dashboard";
            Load += Admin_Dashboard_Load;
            flightPanel.ResumeLayout(false);
            flightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)flightlistgrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button promocodebtn;
        private Button userManagementbtn;
        private Button logoutbtn;
        private Panel flightPanel;
        private Label label1;
        private Label label2;
        private Label label3;
        private DateTimePicker timePicker;
        private DateTimePicker datePicker;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox priceField;
        private Label label8;
        private Button addbtn;
        private ComboBox destinationcombo;
        private ComboBox sourcecombo;
        private TextBox seatsField;
        private Label label9;
        private DataGridView flightlistgrid;
        private Label label10;
        private Button deletebtn;
        private Button updatebtn;
        private TextBox searchField;
        private Button refundbtn;
        private Button flightManagementbtn;
        private Button ticketManagementbtn;
    }
}