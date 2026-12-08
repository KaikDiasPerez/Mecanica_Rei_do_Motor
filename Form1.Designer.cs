namespace SistemaMecanica_KD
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
            txt_login = new TextBox();
            txt_senha = new TextBox();
            lbl_login = new Label();
            lbl_senha = new Label();
            btn_entrar = new Button();
            SuspendLayout();
            // 
            // txt_login
            // 
            txt_login.Location = new Point(54, 113);
            txt_login.Name = "txt_login";
            txt_login.Size = new Size(235, 23);
            txt_login.TabIndex = 0;
            // 
            // txt_senha
            // 
            txt_senha.Location = new Point(54, 182);
            txt_senha.Name = "txt_senha";
            txt_senha.PasswordChar = '*';
            txt_senha.Size = new Size(235, 23);
            txt_senha.TabIndex = 1;
            txt_senha.UseSystemPasswordChar = true;
            // 
            // lbl_login
            // 
            lbl_login.AutoSize = true;
            lbl_login.Location = new Point(54, 95);
            lbl_login.Name = "lbl_login";
            lbl_login.Size = new Size(37, 15);
            lbl_login.TabIndex = 2;
            lbl_login.Text = "Login";
            // 
            // lbl_senha
            // 
            lbl_senha.AutoSize = true;
            lbl_senha.Location = new Point(54, 164);
            lbl_senha.Name = "lbl_senha";
            lbl_senha.Size = new Size(39, 15);
            lbl_senha.TabIndex = 3;
            lbl_senha.Text = "Senha";
            // 
            // btn_entrar
            // 
            btn_entrar.BackColor = SystemColors.ActiveCaption;
            btn_entrar.Location = new Point(124, 241);
            btn_entrar.Name = "btn_entrar";
            btn_entrar.Size = new Size(79, 27);
            btn_entrar.TabIndex = 4;
            btn_entrar.Text = "Entrar";
            btn_entrar.UseVisualStyleBackColor = false;
            btn_entrar.Click += btn_entrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 450);
            Controls.Add(btn_entrar);
            Controls.Add(lbl_senha);
            Controls.Add(lbl_login);
            Controls.Add(txt_senha);
            Controls.Add(txt_login);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_login;
        private TextBox txt_senha;
        private Label lbl_login;
        private Label lbl_senha;
        private Button btn_entrar;
    }
}
