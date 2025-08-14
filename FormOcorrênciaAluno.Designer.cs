namespace Tcc_01
{
    partial class FormOcorrênciaAluno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormOcorrênciaAluno));
            dgvOcorrenciasAluno = new DataGridView();
            panel1 = new Panel();
            btnVoltarTelaProf = new Button();
            label1 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvOcorrenciasAluno).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvOcorrenciasAluno
            // 
            dgvOcorrenciasAluno.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOcorrenciasAluno.Location = new Point(42, 128);
            dgvOcorrenciasAluno.Name = "dgvOcorrenciasAluno";
            dgvOcorrenciasAluno.Size = new Size(715, 245);
            dgvOcorrenciasAluno.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Left;
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(btnVoltarTelaProf);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-1, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 83);
            panel1.TabIndex = 9;
            // 
            // btnVoltarTelaProf
            // 
            btnVoltarTelaProf.Font = new Font("Engravers MT", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltarTelaProf.Location = new Point(13, 33);
            btnVoltarTelaProf.Name = "btnVoltarTelaProf";
            btnVoltarTelaProf.Size = new Size(119, 24);
            btnVoltarTelaProf.TabIndex = 10;
            btnVoltarTelaProf.Text = "Voltar";
            btnVoltarTelaProf.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Console", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(289, 33);
            label1.Name = "label1";
            label1.Size = new Size(250, 24);
            label1.TabIndex = 0;
            label1.Text = "Suas Ocorrências";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DimGray;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Location = new Point(22, 113);
            panel2.Name = "panel2";
            panel2.Size = new Size(755, 278);
            panel2.TabIndex = 10;
            // 
            // FormOcorrênciaAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(dgvOcorrenciasAluno);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormOcorrênciaAluno";
            Text = "FormOcorrênciaAluno";
            ((System.ComponentModel.ISupportInitialize)dgvOcorrenciasAluno).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvOcorrenciasAluno;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Button btnVoltarTelaProf;
    }
}