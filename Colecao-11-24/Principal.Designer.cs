namespace Colecao_11_24
{
    partial class Principal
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
            listView = new ListView();
            colunaNome = new ColumnHeader();
            ColunaIdade = new ColumnHeader();
            ColunaAltura = new ColumnHeader();
            btnCadastro = new Button();
            btnAtualizar = new Button();
            btnDeletar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            label1.Location = new Point(41, 18);
            label1.Name = "label1";
            label1.Size = new Size(246, 54);
            label1.TabIndex = 0;
            label1.Text = "Top Carecas";
            // 
            // listView
            // 
            listView.Columns.AddRange(new ColumnHeader[] { colunaNome, ColunaIdade, ColunaAltura });
            listView.Location = new Point(41, 91);
            listView.Name = "listView";
            listView.Size = new Size(396, 329);
            listView.TabIndex = 1;
            listView.UseCompatibleStateImageBehavior = false;
            listView.View = View.Details;
            // 
            // colunaNome
            // 
            colunaNome.Text = "Nome";
            colunaNome.Width = 200;
            // 
            // ColunaIdade
            // 
            ColunaIdade.Text = "Idade";
            // 
            // ColunaAltura
            // 
            ColunaAltura.Text = "Altura";
            // 
            // btnCadastro
            // 
            btnCadastro.Font = new Font("Segoe UI", 19F);
            btnCadastro.Location = new Point(541, 74);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(145, 96);
            btnCadastro.TabIndex = 2;
            btnCadastro.Text = "Cadastrar Novo Item";
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += btnCadastro_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Font = new Font("Segoe UI", 19F);
            btnAtualizar.Location = new Point(541, 195);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(145, 96);
            btnAtualizar.TabIndex = 3;
            btnAtualizar.Text = "Atualizar Registro";
            btnAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnDeletar
            // 
            btnDeletar.Font = new Font("Segoe UI", 19F);
            btnDeletar.Location = new Point(541, 316);
            btnDeletar.Name = "btnDeletar";
            btnDeletar.RightToLeft = RightToLeft.Yes;
            btnDeletar.Size = new Size(145, 96);
            btnDeletar.TabIndex = 4;
            btnDeletar.Text = "Deletar Registro";
            btnDeletar.UseVisualStyleBackColor = true;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeletar);
            Controls.Add(btnAtualizar);
            Controls.Add(btnCadastro);
            Controls.Add(listView);
            Controls.Add(label1);
            Name = "Principal";
            Text = "Principal";
            Load += Principal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView listView;
        private ColumnHeader colunaNome;
        private ColumnHeader ColunaIdade;
        private ColumnHeader ColunaAltura;
        private Button btnCadastro;
        private Button btnAtualizar;
        private Button btnDeletar;
    }
}
