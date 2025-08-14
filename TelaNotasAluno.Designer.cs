namespace Tcc_01
{
    partial class TelaNotasAluno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaNotasAluno));
            dgvNotas = new DataGridView();
            btnVoltar = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvNotas).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvNotas
            // 
            dgvNotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNotas.Location = new Point(68, 114);
            dgvNotas.Name = "dgvNotas";
            dgvNotas.Size = new Size(635, 302);
            dgvNotas.TabIndex = 0;
            // 
            // btnVoltar
            // 
            btnVoltar.Font = new Font("Perpetua Titling MT", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltar.Location = new Point(22, 32);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(112, 24);
            btnVoltar.TabIndex = 1;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Left;
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnVoltar);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(780, 83);
            panel1.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Console", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(299, 32);
            label1.Name = "label1";
            label1.Size = new Size(160, 24);
            label1.TabIndex = 0;
            label1.Text = "Suas Notas";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DimGray;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Location = new Point(45, 99);
            panel2.Name = "panel2";
            panel2.Size = new Size(678, 332);
            panel2.TabIndex = 11;
            // 
            // TelaNotasAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(775, 459);
            Controls.Add(panel1);
            Controls.Add(dgvNotas);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TelaNotasAluno";
            Text = "TelaNotasAluno";
            Load += TelaNotasAluno_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvNotas).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvNotas;
        private Button btnVoltar;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
    }
}