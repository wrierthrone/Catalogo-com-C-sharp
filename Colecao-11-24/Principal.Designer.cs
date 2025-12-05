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
            ListViewItem listViewItem1 = new ListViewItem("");
            label1 = new Label();
            lvlCareca = new ListView();
            colunaNome = new ColumnHeader();
            colunaIdade = new ColumnHeader();
            colunaAltura = new ColumnHeader();
            btnCadastro = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Malgun Gothic", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 18);
            label1.Name = "label1";
            label1.Size = new Size(255, 54);
            label1.TabIndex = 0;
            label1.Text = "Top Carecas";
            // 
            // lvlCareca
            // 
            lvlCareca.Columns.AddRange(new ColumnHeader[] { colunaNome, colunaIdade, colunaAltura });
            lvlCareca.Font = new Font("Malgun Gothic", 9F);
            lvlCareca.FullRowSelect = true;
            lvlCareca.GridLines = true;
            lvlCareca.Items.AddRange(new ListViewItem[] { listViewItem1 });
            lvlCareca.Location = new Point(41, 91);
            lvlCareca.Name = "lvlCareca";
            lvlCareca.Size = new Size(323, 296);
            lvlCareca.TabIndex = 1;
            lvlCareca.UseCompatibleStateImageBehavior = false;
            lvlCareca.View = View.Details;
            lvlCareca.SelectedIndexChanged += lvlCareca_SelectedIndexChanged;
            lvlCareca.Click += lvlCareca_Click;
            lvlCareca.DoubleClick += listView_SelectedIndexClick;
            // 
            // colunaNome
            // 
            colunaNome.Text = "Nome";
            colunaNome.Width = 200;
            // 
            // colunaIdade
            // 
            colunaIdade.Text = "Idade";
            // 
            // colunaAltura
            // 
            colunaAltura.Text = "Altura";
            // 
            // btnCadastro
            // 
            btnCadastro.Font = new Font("Malgun Gothic", 18.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadastro.Location = new Point(41, 429);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(277, 63);
            btnCadastro.TabIndex = 2;
            btnCadastro.Text = "Cadastrar Novo Item";
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += btnCadastro_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(431, 91);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(369, 401);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Malgun Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(41, 390);
            label2.Name = "label2";
            label2.Size = new Size(137, 15);
            label2.TabIndex = 4;
            label2.Text = "Duplo clique para editar";
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 540);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(btnCadastro);
            Controls.Add(lvlCareca);
            Controls.Add(label1);
            Name = "Principal";
            Text = "Carecas";
            Load += Principal_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView lvlCareca;
        private ColumnHeader colunaNome;
        private ColumnHeader colunaIdade;
        private ColumnHeader colunaAltura;
        private Button btnCadastro;
        private PictureBox pictureBox1;
        private Label label2;
    }
}
