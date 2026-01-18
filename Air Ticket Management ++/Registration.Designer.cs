namespace Air_Ticket_Management___
{
    partial class Registration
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
            label3 = new Label();
            emailField = new TextBox();
            passwordField = new TextBox();
            label2 = new Label();
            label1 = new Label();
            usernameField = new TextBox();
            nameField = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            nationalitycombo = new ComboBox();
            registerbtn = new Button();
            loginLabel = new Label();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(266, 22);
            label3.Name = "label3";
            label3.Size = new Size(242, 38);
            label3.TabIndex = 7;
            label3.Text = "User Registration";
            // 
            // emailField
            // 
            emailField.Location = new Point(266, 238);
            emailField.Name = "emailField";
            emailField.Size = new Size(308, 27);
            emailField.TabIndex = 11;
            // 
            // passwordField
            // 
            passwordField.Location = new Point(266, 186);
            passwordField.Name = "passwordField";
            passwordField.Size = new Size(308, 27);
            passwordField.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(160, 238);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 9;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(160, 186);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 8;
            label1.Text = "Password";
            // 
            // usernameField
            // 
            usernameField.Location = new Point(266, 143);
            usernameField.Name = "usernameField";
            usernameField.Size = new Size(308, 27);
            usernameField.TabIndex = 15;
            // 
            // nameField
            // 
            nameField.Location = new Point(266, 94);
            nameField.Name = "nameField";
            nameField.Size = new Size(308, 27);
            nameField.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(160, 146);
            label4.Name = "label4";
            label4.Size = new Size(80, 20);
            label4.TabIndex = 13;
            label4.Text = "Username";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(160, 94);
            label5.Name = "label5";
            label5.Size = new Size(80, 20);
            label5.TabIndex = 12;
            label5.Text = "Full Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(160, 296);
            label7.Name = "label7";
            label7.Size = new Size(87, 20);
            label7.TabIndex = 9;
            label7.Text = "Nationality";
            // 
            // nationalitycombo
            // 
            nationalitycombo.FormattingEnabled = true;
            nationalitycombo.Items.AddRange(new object[] { "BD", "US", "UK", "IN", "CN", "JP", "CA", "FR" });
            nationalitycombo.Location = new Point(266, 293);
            nationalitycombo.Name = "nationalitycombo";
            nationalitycombo.Size = new Size(210, 28);
            nationalitycombo.TabIndex = 16;
            // 
            // registerbtn
            // 
            registerbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            registerbtn.Location = new Point(304, 341);
            registerbtn.Name = "registerbtn";
            registerbtn.Size = new Size(184, 38);
            registerbtn.TabIndex = 17;
            registerbtn.Text = "Register";
            registerbtn.UseVisualStyleBackColor = true;
            registerbtn.Click += registerbtn_Click;
            // 
            // loginLabel
            // 
            loginLabel.AutoSize = true;
            loginLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            loginLabel.ForeColor = Color.Red;
            loginLabel.Location = new Point(272, 393);
            loginLabel.Name = "loginLabel";
            loginLabel.Size = new Size(236, 20);
            loginLabel.TabIndex = 18;
            loginLabel.Text = "Already have an account?? Login";
            loginLabel.Click += loginLabel_Click;
            // 
            // Registration
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(loginLabel);
            Controls.Add(registerbtn);
            Controls.Add(nationalitycombo);
            Controls.Add(usernameField);
            Controls.Add(nameField);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(emailField);
            Controls.Add(label7);
            Controls.Add(passwordField);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label3);
            Name = "Registration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private TextBox emailField;
        private TextBox passwordField;
        private Label label2;
        private Label label1;
        private TextBox usernameField;
        private TextBox nameField;
        private Label label4;
        private Label label5;
        private Label label7;
        private ComboBox nationalitycombo;
        private Button registerbtn;
        private Label loginLabel;
    }
}