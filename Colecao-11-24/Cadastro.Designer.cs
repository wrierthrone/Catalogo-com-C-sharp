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
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(124, 96);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(111, 23);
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
            txtIdade.Size = new Size(111, 23);
            txtIdade.TabIndex = 5;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(124, 192);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(111, 23);
            txtAltura.TabIndex = 6;
            // 
            // btnConfirmaCadastro
            // 
            btnConfirmaCadastro.Location = new Point(56, 280);
            btnConfirmaCadastro.Name = "btnConfirmaCadastro";
            btnConfirmaCadastro.Size = new Size(109, 49);
            btnConfirmaCadastro.TabIndex = 7;
            btnConfirmaCadastro.Text = "Cadastrar";
            btnConfirmaCadastro.UseVisualStyleBackColor = true;
            btnConfirmaCadastro.Click += btnConfirmaCadastro_Click;
            // 
            // btnCancelaCadastro
            // 
            btnCancelaCadastro.Location = new Point(289, 280);
            btnCancelaCadastro.Name = "btnCancelaCadastro";
            btnCancelaCadastro.Size = new Size(109, 49);
            btnCancelaCadastro.TabIndex = 8;
            btnCancelaCadastro.Text = "Cancelar";
            btnCancelaCadastro.UseVisualStyleBackColor = true;
            btnCancelaCadastro.Click += btnCancelaCadastro_Click;
            // 
            // Cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            ClientSize = new Size(800, 450);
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
    }
}