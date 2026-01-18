namespace Air_Ticket_Management___
{
    partial class User_Dashboard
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
            viewbookingtbtn = new Button();
            bookflighttbtn = new Button();
            logoutbtn = new Button();
            defultPanel = new Panel();
            label1 = new Label();
            label2 = new Label();
            defultPanel.SuspendLayout();
            SuspendLayout();
            // 
            // viewbookingtbtn
            // 
            viewbookingtbtn.BackColor = Color.Transparent;
            viewbookingtbtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            viewbookingtbtn.ForeColor = Color.Black;
            viewbookingtbtn.Location = new Point(12, 267);
            viewbookingtbtn.Name = "viewbookingtbtn";
            viewbookingtbtn.Size = new Size(218, 53);
            viewbookingtbtn.TabIndex = 13;
            viewbookingtbtn.Text = "View Booking";
            viewbookingtbtn.UseVisualStyleBackColor = false;
            // 
            // bookflighttbtn
            // 
            bookflighttbtn.BackColor = Color.Transparent;
            bookflighttbtn.Font = new Font("Calibri", 13.8F, FontStyle.Bold);
            bookflighttbtn.ForeColor = Color.Black;
            bookflighttbtn.Location = new Point(12, 174);
            bookflighttbtn.Name = "bookflighttbtn";
            bookflighttbtn.Size = new Size(218, 53);
            bookflighttbtn.TabIndex = 12;
            bookflighttbtn.Text = "Book Flight";
            bookflighttbtn.UseVisualStyleBackColor = false;
            // 
            // logoutbtn
            // 
            logoutbtn.BackColor = Color.Transparent;
            logoutbtn.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logoutbtn.ForeColor = Color.Red;
            logoutbtn.Location = new Point(12, 362);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Size = new Size(218, 53);
            logoutbtn.TabIndex = 15;
            logoutbtn.Text = "LOGOUT";
            logoutbtn.UseVisualStyleBackColor = false;
            logoutbtn.Click += logoutbtn_Click;
            // 
            // defultPanel
            // 
            defultPanel.Controls.Add(label1);
            defultPanel.Location = new Point(267, 103);
            defultPanel.Name = "defultPanel";
            defultPanel.Size = new Size(954, 558);
            defultPanel.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(3, 12);
            label1.Name = "label1";
            label1.Size = new Size(399, 38);
            label1.TabIndex = 17;
            label1.Text = "Welcome to User Dashboard!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Highlight;
            label2.Location = new Point(452, 29);
            label2.Name = "label2";
            label2.Size = new Size(428, 38);
            label2.TabIndex = 17;
            label2.Text = "Air Ticket Management System";
            // 
            // User_Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 673);
            Controls.Add(label2);
            Controls.Add(defultPanel);
            Controls.Add(logoutbtn);
            Controls.Add(viewbookingtbtn);
            Controls.Add(bookflighttbtn);
            Name = "User_Dashboard";
            Text = "User Dashboard";
            defultPanel.ResumeLayout(false);
            defultPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button viewbookingtbtn;
        private Button bookflighttbtn;
        private Button logoutbtn;
        private Panel defultPanel;
        private Label label1;
        private Label label2;
    }
}