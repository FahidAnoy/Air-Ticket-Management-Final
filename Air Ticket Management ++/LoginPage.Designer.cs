namespace Air_Ticket_Management___
{
    partial class LoginPage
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
            label1 = new Label();
            label2 = new Label();
            usernameField = new TextBox();
            passwordField = new TextBox();
            loginbtn = new Button();
            signupLabel = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(121, 137);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(121, 189);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // usernameField
            // 
            usernameField.Location = new Point(227, 137);
            usernameField.Name = "usernameField";
            usernameField.Size = new Size(308, 27);
            usernameField.TabIndex = 2;
            // 
            // passwordField
            // 
            passwordField.Location = new Point(227, 189);
            passwordField.Name = "passwordField";
            passwordField.Size = new Size(308, 27);
            passwordField.TabIndex = 3;
            // 
            // loginbtn
            // 
            loginbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.Location = new Point(276, 251);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(204, 41);
            loginbtn.TabIndex = 4;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = true;
            loginbtn.Click += loginbtn_Click;
            // 
            // signupLabel
            // 
            signupLabel.AutoSize = true;
            signupLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            signupLabel.ForeColor = Color.DodgerBlue;
            signupLabel.Location = new Point(267, 325);
            signupLabel.Name = "signupLabel";
            signupLabel.Size = new Size(231, 20);
            signupLabel.TabIndex = 5;
            signupLabel.Text = "Don't have an account?? SignUp";
            signupLabel.Click += signupLabel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.OrangeRed;
            label3.Location = new Point(319, 31);
            label3.Name = "label3";
            label3.Size = new Size(127, 54);
            label3.TabIndex = 6;
            label3.Text = "Login";
            // 
            // LoginPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(signupLabel);
            Controls.Add(loginbtn);
            Controls.Add(passwordField);
            Controls.Add(usernameField);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "LoginPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login Page";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox usernameField;
        private TextBox passwordField;
        private Button loginbtn;
        private Label signupLabel;
        private Label label3;
    }
}
