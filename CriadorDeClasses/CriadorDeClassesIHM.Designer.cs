namespace CriadorDeClasses
{
    partial class CriadorDeClassesIHM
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
            this.components = new System.ComponentModel.Container();
            this.ltcodigoGerado = new System.Windows.Forms.ListBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.txNomeClasse = new System.Windows.Forms.TextBox();
            this.btInserir = new System.Windows.Forms.Button();
            this.lbCriadorClasses = new System.Windows.Forms.Label();
            this.lbNomeClasse = new System.Windows.Forms.Label();
            this.lbElementosclasse = new System.Windows.Forms.Label();
            this.txElementoClasse = new System.Windows.Forms.TextBox();
            this.btElementoClasse = new System.Windows.Forms.Button();
            this.btGerarClasse = new System.Windows.Forms.Button();
            this.btApagar = new System.Windows.Forms.Button();
            this.rtxCodigoGerado = new System.Windows.Forms.RichTextBox();
            this.txDelete = new System.Windows.Forms.TextBox();
            this.lbDelete = new System.Windows.Forms.Label();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ltcodigoGerado
            // 
            this.ltcodigoGerado.FormattingEnabled = true;
            this.ltcodigoGerado.ItemHeight = 16;
            this.ltcodigoGerado.Location = new System.Drawing.Point(643, 60);
            this.ltcodigoGerado.Name = "ltcodigoGerado";
            this.ltcodigoGerado.Size = new System.Drawing.Size(420, 404);
            this.ltcodigoGerado.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripComboBox1});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(182, 36);
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(121, 28);
            // 
            // txNomeClasse
            // 
            this.txNomeClasse.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txNomeClasse.Location = new System.Drawing.Point(248, 60);
            this.txNomeClasse.Name = "txNomeClasse";
            this.txNomeClasse.Size = new System.Drawing.Size(276, 30);
            this.txNomeClasse.TabIndex = 2;
            // 
            // btInserir
            // 
            this.btInserir.Location = new System.Drawing.Point(449, 96);
            this.btInserir.Name = "btInserir";
            this.btInserir.Size = new System.Drawing.Size(75, 23);
            this.btInserir.TabIndex = 3;
            this.btInserir.Text = "Inserir";
            this.btInserir.UseVisualStyleBackColor = true;
            this.btInserir.Click += new System.EventHandler(this.btInserir_Click);
            // 
            // lbCriadorClasses
            // 
            this.lbCriadorClasses.AutoSize = true;
            this.lbCriadorClasses.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCriadorClasses.Location = new System.Drawing.Point(360, 9);
            this.lbCriadorClasses.Name = "lbCriadorClasses";
            this.lbCriadorClasses.Size = new System.Drawing.Size(437, 40);
            this.lbCriadorClasses.TabIndex = 4;
            this.lbCriadorClasses.Text = "Criador de classes Kn";
            // 
            // lbNomeClasse
            // 
            this.lbNomeClasse.AutoSize = true;
            this.lbNomeClasse.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNomeClasse.Location = new System.Drawing.Point(36, 65);
            this.lbNomeClasse.Name = "lbNomeClasse";
            this.lbNomeClasse.Size = new System.Drawing.Size(184, 25);
            this.lbNomeClasse.TabIndex = 5;
            this.lbNomeClasse.Text = "Nome da Classe :";
            // 
            // lbElementosclasse
            // 
            this.lbElementosclasse.AutoSize = true;
            this.lbElementosclasse.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbElementosclasse.Location = new System.Drawing.Point(2, 148);
            this.lbElementosclasse.Name = "lbElementosclasse";
            this.lbElementosclasse.Size = new System.Drawing.Size(218, 25);
            this.lbElementosclasse.TabIndex = 6;
            this.lbElementosclasse.Text = "Elemento da Classe :";
            // 
            // txElementoClasse
            // 
            this.txElementoClasse.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txElementoClasse.Location = new System.Drawing.Point(248, 148);
            this.txElementoClasse.Name = "txElementoClasse";
            this.txElementoClasse.Size = new System.Drawing.Size(276, 30);
            this.txElementoClasse.TabIndex = 7;
            // 
            // btElementoClasse
            // 
            this.btElementoClasse.Enabled = false;
            this.btElementoClasse.Location = new System.Drawing.Point(449, 198);
            this.btElementoClasse.Name = "btElementoClasse";
            this.btElementoClasse.Size = new System.Drawing.Size(75, 23);
            this.btElementoClasse.TabIndex = 8;
            this.btElementoClasse.Text = "Inserir";
            this.btElementoClasse.UseVisualStyleBackColor = true;
            this.btElementoClasse.Click += new System.EventHandler(this.btElementoClasse_Click);
            // 
            // btGerarClasse
            // 
            this.btGerarClasse.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btGerarClasse.Location = new System.Drawing.Point(12, 284);
            this.btGerarClasse.Name = "btGerarClasse";
            this.btGerarClasse.Size = new System.Drawing.Size(512, 42);
            this.btGerarClasse.TabIndex = 9;
            this.btGerarClasse.Text = "Gerar Classe";
            this.btGerarClasse.UseVisualStyleBackColor = true;
            this.btGerarClasse.Click += new System.EventHandler(this.btGerarClasse_Click);
            // 
            // btApagar
            // 
            this.btApagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btApagar.Location = new System.Drawing.Point(150, 470);
            this.btApagar.Name = "btApagar";
            this.btApagar.Size = new System.Drawing.Size(222, 42);
            this.btApagar.TabIndex = 10;
            this.btApagar.Text = "Apagar Classe";
            this.btApagar.UseVisualStyleBackColor = true;
            this.btApagar.Click += new System.EventHandler(this.btApagar_Click);
            // 
            // rtxCodigoGerado
            // 
            this.rtxCodigoGerado.Enabled = false;
            this.rtxCodigoGerado.Location = new System.Drawing.Point(530, 52);
            this.rtxCodigoGerado.Name = "rtxCodigoGerado";
            this.rtxCodigoGerado.Size = new System.Drawing.Size(612, 420);
            this.rtxCodigoGerado.TabIndex = 11;
            this.rtxCodigoGerado.Text = "";
            this.rtxCodigoGerado.Visible = false;
            // 
            // txDelete
            // 
            this.txDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txDelete.Location = new System.Drawing.Point(121, 434);
            this.txDelete.Name = "txDelete";
            this.txDelete.Size = new System.Drawing.Size(276, 30);
            this.txDelete.TabIndex = 12;
            // 
            // lbDelete
            // 
            this.lbDelete.AutoSize = true;
            this.lbDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDelete.Location = new System.Drawing.Point(67, 406);
            this.lbDelete.Name = "lbDelete";
            this.lbDelete.Size = new System.Drawing.Size(415, 25);
            this.lbDelete.TabIndex = 13;
            this.lbDelete.Text = "Digite o nome da classe  que deja Excluir:";
            this.lbDelete.Click += new System.EventHandler(this.lbDelete_Click);
            // 
            // CriadorDeClassesIHM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1145, 545);
            this.Controls.Add(this.lbDelete);
            this.Controls.Add(this.txDelete);
            this.Controls.Add(this.rtxCodigoGerado);
            this.Controls.Add(this.btApagar);
            this.Controls.Add(this.btGerarClasse);
            this.Controls.Add(this.btElementoClasse);
            this.Controls.Add(this.txElementoClasse);
            this.Controls.Add(this.lbElementosclasse);
            this.Controls.Add(this.lbNomeClasse);
            this.Controls.Add(this.lbCriadorClasses);
            this.Controls.Add(this.btInserir);
            this.Controls.Add(this.txNomeClasse);
            this.Controls.Add(this.ltcodigoGerado);
            this.Name = "CriadorDeClassesIHM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox ltcodigoGerado;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox1;
        private System.Windows.Forms.TextBox txNomeClasse;
        private System.Windows.Forms.Button btInserir;
        private System.Windows.Forms.Label lbCriadorClasses;
        private System.Windows.Forms.Label lbNomeClasse;
        private System.Windows.Forms.Label lbElementosclasse;
        private System.Windows.Forms.TextBox txElementoClasse;
        private System.Windows.Forms.Button btElementoClasse;
        private System.Windows.Forms.Button btGerarClasse;
        private System.Windows.Forms.Button btApagar;
        private System.Windows.Forms.RichTextBox rtxCodigoGerado;
        private System.Windows.Forms.TextBox txDelete;
        private System.Windows.Forms.Label lbDelete;
    }
}

