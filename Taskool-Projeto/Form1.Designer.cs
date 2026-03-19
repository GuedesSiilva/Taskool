namespace Taskool_Projeto
{
    partial class autenticacao
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.bemVindo = new System.Windows.Forms.Label();
            this.Usuário = new System.Windows.Forms.Label();
            this.tecladoVirtual = new System.Windows.Forms.LinkLabel();
            this.Login = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.Cadastrar = new System.Windows.Forms.LinkLabel();
            this.credencial = new System.Windows.Forms.Label();
            this.imgTelaInicial = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgTelaInicial)).BeginInit();
            this.SuspendLayout();
            // 
            // bemVindo
            // 
            this.bemVindo.AutoSize = true;
            this.bemVindo.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bemVindo.Location = new System.Drawing.Point(234, 49);
            this.bemVindo.Name = "bemVindo";
            this.bemVindo.Size = new System.Drawing.Size(335, 37);
            this.bemVindo.TabIndex = 0;
            this.bemVindo.Text = "Bem-vindo ao Taskool";
            this.bemVindo.Click += new System.EventHandler(this.label1_Click);
            // 
            // Usuário
            // 
            this.Usuário.AutoSize = true;
            this.Usuário.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usuário.Location = new System.Drawing.Point(365, 106);
            this.Usuário.Name = "Usuário";
            this.Usuário.Size = new System.Drawing.Size(86, 25);
            this.Usuário.TabIndex = 1;
            this.Usuário.Text = "Usuário";
            // 
            // tecladoVirtual
            // 
            this.tecladoVirtual.AutoSize = true;
            this.tecladoVirtual.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tecladoVirtual.Location = new System.Drawing.Point(575, 134);
            this.tecladoVirtual.Name = "tecladoVirtual";
            this.tecladoVirtual.Size = new System.Drawing.Size(136, 24);
            this.tecladoVirtual.TabIndex = 2;
            this.tecladoVirtual.TabStop = true;
            this.tecladoVirtual.Text = "Teclado Virtual";
            // 
            // Login
            // 
            this.Login.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login.Location = new System.Drawing.Point(241, 134);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(328, 29);
            this.Login.TabIndex = 4;
            this.Login.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.Login.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Login_KeyDown);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(307, 361);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(204, 47);
            this.button1.TabIndex = 6;
            this.button1.Text = "Entrar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Cadastrar
            // 
            this.Cadastrar.AutoSize = true;
            this.Cadastrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cadastrar.Location = new System.Drawing.Point(352, 452);
            this.Cadastrar.Name = "Cadastrar";
            this.Cadastrar.Size = new System.Drawing.Size(115, 24);
            this.Cadastrar.TabIndex = 7;
            this.Cadastrar.TabStop = true;
            this.Cadastrar.Text = "Cadastrar-se";
            // 
            // credencial
            // 
            this.credencial.AutoSize = true;
            this.credencial.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.credencial.Location = new System.Drawing.Point(352, 203);
            this.credencial.Name = "credencial";
            this.credencial.Size = new System.Drawing.Size(115, 25);
            this.credencial.TabIndex = 8;
            this.credencial.Text = "Credencial";
            // 
            // imgTelaInicial
            // 
            this.imgTelaInicial.Image = global::Taskool_Projeto.Properties.Resources.user;
            this.imgTelaInicial.Location = new System.Drawing.Point(356, 231);
            this.imgTelaInicial.Name = "imgTelaInicial";
            this.imgTelaInicial.Size = new System.Drawing.Size(110, 100);
            this.imgTelaInicial.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.imgTelaInicial.TabIndex = 3;
            this.imgTelaInicial.TabStop = false;
            // 
            // autenticacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 484);
            this.Controls.Add(this.credencial);
            this.Controls.Add(this.Cadastrar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Login);
            this.Controls.Add(this.imgTelaInicial);
            this.Controls.Add(this.tecladoVirtual);
            this.Controls.Add(this.Usuário);
            this.Controls.Add(this.bemVindo);
            this.Name = "autenticacao";
            this.Text = "Autenticação | Taskool";
            ((System.ComponentModel.ISupportInitialize)(this.imgTelaInicial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label bemVindo;
        private System.Windows.Forms.Label Usuário;
        private System.Windows.Forms.LinkLabel tecladoVirtual;
        private System.Windows.Forms.PictureBox imgTelaInicial;
        private System.Windows.Forms.TextBox Login;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.LinkLabel Cadastrar;
        private System.Windows.Forms.Label credencial;
    }
}

