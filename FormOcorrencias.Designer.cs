namespace Tcc_01
{
    partial class FormOcorrencias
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
            cmbAluno = new ComboBox();
            cmbTipo = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            txtDescrição = new TextBox();
            btnSalvar = new Button();
            dgvOcorrencias = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnVoltarTelaProf = new Button();
            panel1 = new Panel();
            label4 = new Label();
            label5 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvOcorrencias).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbAluno
            // 
            cmbAluno.Font = new Font("Segoe UI", 11.25F);
            cmbAluno.FormattingEnabled = true;
            cmbAluno.Location = new Point(137, 110);
            cmbAluno.Name = "cmbAluno";
            cmbAluno.Size = new Size(206, 28);
            cmbAluno.TabIndex = 0;
            // 
            // cmbTipo
            // 
            cmbTipo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(544, 110);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(173, 28);
            cmbTipo.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Perpetua Titling MT", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(501, 151);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(216, 25);
            dateTimePicker1.TabIndex = 2;
            // 
            // txtDescrição
            // 
            txtDescrição.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescrição.Location = new Point(166, 151);
            txtDescrição.Name = "txtDescrição";
            txtDescrição.Size = new Size(313, 27);
            txtDescrição.TabIndex = 3;
            // 
            // btnSalvar
            // 
            btnSalvar.Font = new Font("Perpetua Titling MT", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(273, 396);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(280, 42);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "Finalizar ocorrência";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click_1;
            // 
            // dgvOcorrencias
            // 
            dgvOcorrencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOcorrencias.Location = new Point(80, 202);
            dgvOcorrencias.Name = "dgvOcorrencias";
            dgvOcorrencias.Size = new Size(650, 163);
            dgvOcorrencias.TabIndex = 5;
            dgvOcorrencias.CellContentClick += dgvOcorrencias_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(80, 113);
            label1.Name = "label1";
            label1.Size = new Size(54, 21);
            label1.TabIndex = 6;
            label1.Text = "Aluno:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(401, 113);
            label2.Name = "label2";
            label2.Size = new Size(141, 21);
            label2.TabIndex = 7;
            label2.Text = "Tipo de ocorrência:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(80, 153);
            label3.Name = "label3";
            label3.Size = new Size(80, 21);
            label3.TabIndex = 8;
            label3.Text = "Descrição:";
            // 
            // btnVoltarTelaProf
            // 
            btnVoltarTelaProf.Font = new Font("Engravers MT", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltarTelaProf.Location = new Point(12, 32);
            btnVoltarTelaProf.Name = "btnVoltarTelaProf";
            btnVoltarTelaProf.Size = new Size(119, 24);
            btnVoltarTelaProf.TabIndex = 9;
            btnVoltarTelaProf.Text = "Voltar";
            btnVoltarTelaProf.UseVisualStyleBackColor = true;
            btnVoltarTelaProf.Click += btnVoltarTelaProf_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnVoltarTelaProf);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 83);
            panel1.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Lucida Console", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(353, 32);
            label4.Name = "label4";
            label4.Size = new Size(0, 24);
            label4.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Lucida Console", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(273, 32);
            label5.Name = "label5";
            label5.Size = new Size(280, 24);
            label5.TabIndex = 1;
            label5.Text = "Definir Ocorrência";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DimGray;
            panel2.Location = new Point(64, 184);
            panel2.Name = "panel2";
            panel2.Size = new Size(683, 196);
            panel2.TabIndex = 11;
            // 
            // FormOcorrencias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvOcorrencias);
            Controls.Add(btnSalvar);
            Controls.Add(txtDescrição);
            Controls.Add(dateTimePicker1);
            Controls.Add(cmbTipo);
            Controls.Add(cmbAluno);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormOcorrencias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormOcorrencias";
            Load += FormOcorrencias_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOcorrencias).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbAluno;
        private ComboBox cmbTipo;
        private DateTimePicker dateTimePicker1;
        private TextBox txtDescrição;
        private Button btnSalvar;
        private DataGridView dgvOcorrencias;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnVoltarTelaProf;
        private Panel panel1;
        private Label label4;
        private Label label5;
        private Panel panel2;
    }
}