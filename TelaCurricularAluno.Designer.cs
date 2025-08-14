namespace Tcc_01
{
    partial class TelaCurricularAluno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaCurricularAluno));
            dgvProgramacao = new DataGridView();
            dgvHorarios = new DataGridView();
            monthCalendar = new MonthCalendar();
            cmbPeriodo = new ComboBox();
            panel1 = new Panel();
            label2 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProgramacao).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProgramacao
            // 
            dgvProgramacao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProgramacao.Location = new Point(13, 12);
            dgvProgramacao.Name = "dgvProgramacao";
            dgvProgramacao.Size = new Size(296, 266);
            dgvProgramacao.TabIndex = 0;
            // 
            // dgvHorarios
            // 
            dgvHorarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHorarios.Location = new Point(322, 12);
            dgvHorarios.Name = "dgvHorarios";
            dgvHorarios.Size = new Size(285, 266);
            dgvHorarios.TabIndex = 2;
            // 
            // monthCalendar
            // 
            monthCalendar.Location = new Point(668, 174);
            monthCalendar.Name = "monthCalendar";
            monthCalendar.TabIndex = 3;
            // 
            // cmbPeriodo
            // 
            cmbPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodo.FormattingEnabled = true;
            cmbPeriodo.Location = new Point(668, 386);
            cmbPeriodo.Name = "cmbPeriodo";
            cmbPeriodo.Size = new Size(121, 23);
            cmbPeriodo.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(label2);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(913, 79);
            panel1.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Lucida Console", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(332, 29);
            label2.Name = "label2";
            label2.Size = new Size(250, 24);
            label2.TabIndex = 0;
            label2.Text = "Grade Curricular";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DimGray;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Controls.Add(dgvHorarios);
            panel2.Controls.Add(dgvProgramacao);
            panel2.Location = new Point(22, 134);
            panel2.Name = "panel2";
            panel2.Size = new Size(622, 294);
            panel2.TabIndex = 12;
            panel2.Paint += panel2_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(668, 362);
            label3.Name = "label3";
            label3.Size = new Size(61, 21);
            label3.TabIndex = 13;
            label3.Text = "Turnos:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 100);
            label1.Name = "label1";
            label1.Size = new Size(71, 28);
            label1.TabIndex = 9;
            label1.Text = "Aulas:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Palatino Linotype", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(344, 100);
            label4.Name = "label4";
            label4.Size = new Size(100, 28);
            label4.TabIndex = 14;
            label4.Text = "Horários:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(720, 137);
            label5.Name = "label5";
            label5.Size = new Size(123, 28);
            label5.TabIndex = 15;
            label5.Text = "Calendário:";
            // 
            // TelaCurricularAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(913, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(cmbPeriodo);
            Controls.Add(monthCalendar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TelaCurricularAluno";
            Text = "TelaCurricularAluno";
            Load += TelaCurricularAluno_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProgramacao).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProgramacao;
        private DataGridView dgvHorarios;
        private MonthCalendar monthCalendar;
        private ComboBox cmbPeriodo;
        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Label label3;
        private Label label1;
        private Label label4;
        private Label label5;
    }
}