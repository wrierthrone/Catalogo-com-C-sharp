namespace Colecao_11_24
{
    partial class Cadastro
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
            txtNome = new TextBox();
            lblCadastro = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtIdade = new TextBox();
            txtAltura = new TextBox();
            btnConfirmaCadastro = new Button();
            btnCancelaCadastro = new Button();
            btnExcluir = new Button();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            btnCarregarImagem = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(124, 96);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(165, 23);
            txtNome.TabIndex = 0;
            // 
            // lblCadastro
            // 
            lblCadastro.AutoSize = true;
            lblCadastro.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro.Location = new Point(12, 9);
            lblCadastro.Name = "lblCadastro";
            lblCadastro.Size = new Size(386, 54);
            lblCadastro.TabIndex = 1;
            lblCadastro.Text = "Cadastro de Careca";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 100);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 2;
            label1.Text = "Nome";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 145);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 3;
            label2.Text = "Idade";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 196);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 4;
            label3.Text = "Altura";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtIdade
            // 
            txtIdade.Location = new Point(124, 141);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(165, 23);
            txtIdade.TabIndex = 5;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(124, 192);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(165, 23);
            txtAltura.TabIndex = 6;
            // 
            // btnConfirmaCadastro
            // 
            btnConfirmaCadastro.Location = new Point(24, 320);
            btnConfirmaCadastro.Name = "btnConfirmaCadastro";
            btnConfirmaCadastro.Size = new Size(93, 38);
            btnConfirmaCadastro.TabIndex = 7;
            btnConfirmaCadastro.Text = "Cadastrar";
            btnConfirmaCadastro.UseVisualStyleBackColor = true;
            btnConfirmaCadastro.Click += btnConfirmaCadastro_Click;
            // 
            // btnCancelaCadastro
            // 
            btnCancelaCadastro.Location = new Point(181, 320);
            btnCancelaCadastro.Name = "btnCancelaCadastro";
            btnCancelaCadastro.Size = new Size(93, 38);
            btnCancelaCadastro.TabIndex = 8;
            btnCancelaCadastro.Text = "Cancelar";
            btnCancelaCadastro.UseVisualStyleBackColor = true;
            btnCancelaCadastro.Click += btnCancelaCadastro_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(494, 44);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 9;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(336, 96);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(275, 262);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 235);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 11;
            label4.Text = "Imagem";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnCarregarImagem
            // 
            btnCarregarImagem.Location = new Point(124, 231);
            btnCarregarImagem.Name = "btnCarregarImagem";
            btnCarregarImagem.Size = new Size(75, 23);
            btnCarregarImagem.TabIndex = 12;
            btnCarregarImagem.Text = "Carregar";
            btnCarregarImagem.UseVisualStyleBackColor = true;
            btnCarregarImagem.Click += btnCarregarImagem_Click;
            // 
            // Cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            ClientSize = new Size(660, 441);
            Controls.Add(btnCarregarImagem);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(btnExcluir);
            Controls.Add(btnCancelaCadastro);
            Controls.Add(btnConfirmaCadastro);
            Controls.Add(txtAltura);
            Controls.Add(txtIdade);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblCadastro);
            Controls.Add(txtNome);
            Name = "Cadastro";
            Text = "Cadastro";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private Label lblCadastro;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtIdade;
        private TextBox txtAltura;
        private Button btnConfirmaCadastro;
        private Button btnCancelaCadastro;
        private Button btnExcluir;
        private PictureBox pictureBox1;
        private Label label4;
        private Button btnCarregarImagem;
    }
}