namespace Tcc_01
{
    partial class TelaAluno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaAluno));
            menuStrip1 = new MenuStrip();
            perfilToolStripMenuItem = new ToolStripMenuItem();
            meuPerfilToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            programaçãoCurricularToolStripMenuItem = new ToolStripMenuItem();
            suasTarefasToolStripMenuItem = new ToolStripMenuItem();
            notasToolStripMenuItem = new ToolStripMenuItem();
            ocorrênciasToolStripMenuItem = new ToolStripMenuItem();
            configuraçãoToolStripMenuItem = new ToolStripMenuItem();
            temaEscuroToolStripMenuItem = new ToolStripMenuItem();
            tamanhoDaFonteToolStripMenuItem = new ToolStripMenuItem();
            fontePequenaToolStripMenuItem = new ToolStripMenuItem();
            fonteMédiaToolStripMenuItem = new ToolStripMenuItem();
            fonteGradeToolStripMenuItem = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            crownLabel3 = new ReaLTaiizor.Controls.CrownLabel();
            crownLabel1 = new ReaLTaiizor.Controls.CrownLabel();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.BackColor = SystemColors.ButtonHighlight;
            menuStrip1.BackgroundImage = (Image)resources.GetObject("menuStrip1.BackgroundImage");
            menuStrip1.BackgroundImageLayout = ImageLayout.Stretch;
            menuStrip1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.Items.AddRange(new ToolStripItem[] { perfilToolStripMenuItem, programaçãoCurricularToolStripMenuItem, suasTarefasToolStripMenuItem, notasToolStripMenuItem, ocorrênciasToolStripMenuItem, configuraçãoToolStripMenuItem });
            menuStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.RenderMode = ToolStripRenderMode.Professional;
            menuStrip1.Size = new Size(800, 40);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // perfilToolStripMenuItem
            // 
            perfilToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { meuPerfilToolStripMenuItem, logoutToolStripMenuItem });
            perfilToolStripMenuItem.Image = (Image)resources.GetObject("perfilToolStripMenuItem.Image");
            perfilToolStripMenuItem.ImageAlign = ContentAlignment.MiddleLeft;
            perfilToolStripMenuItem.Name = "perfilToolStripMenuItem";
            perfilToolStripMenuItem.Size = new Size(71, 36);
            perfilToolStripMenuItem.Text = "Perfil";
            // 
            // meuPerfilToolStripMenuItem
            // 
            meuPerfilToolStripMenuItem.Name = "meuPerfilToolStripMenuItem";
            meuPerfilToolStripMenuItem.Size = new Size(147, 22);
            meuPerfilToolStripMenuItem.Text = "Meu Perfil";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Image = (Image)resources.GetObject("logoutToolStripMenuItem.Image");
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(147, 22);
            logoutToolStripMenuItem.Text = "Logout";
            // 
            // programaçãoCurricularToolStripMenuItem
            // 
            programaçãoCurricularToolStripMenuItem.Image = (Image)resources.GetObject("programaçãoCurricularToolStripMenuItem.Image");
            programaçãoCurricularToolStripMenuItem.Name = "programaçãoCurricularToolStripMenuItem";
            programaçãoCurricularToolStripMenuItem.Size = new Size(211, 36);
            programaçãoCurricularToolStripMenuItem.Text = "Programação Curricular";
            programaçãoCurricularToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            programaçãoCurricularToolStripMenuItem.Click += programaçãoCurricularToolStripMenuItem_Click;
            // 
            // suasTarefasToolStripMenuItem
            // 
            suasTarefasToolStripMenuItem.Image = (Image)resources.GetObject("suasTarefasToolStripMenuItem.Image");
            suasTarefasToolStripMenuItem.Name = "suasTarefasToolStripMenuItem";
            suasTarefasToolStripMenuItem.Size = new Size(130, 36);
            suasTarefasToolStripMenuItem.Text = "Suas Tarefas";
            // 
            // notasToolStripMenuItem
            // 
            notasToolStripMenuItem.Image = (Image)resources.GetObject("notasToolStripMenuItem.Image");
            notasToolStripMenuItem.Name = "notasToolStripMenuItem";
            notasToolStripMenuItem.Size = new Size(80, 36);
            notasToolStripMenuItem.Text = "Notas";
            notasToolStripMenuItem.Click += notasToolStripMenuItem_Click;
            // 
            // ocorrênciasToolStripMenuItem
            // 
            ocorrênciasToolStripMenuItem.Image = (Image)resources.GetObject("ocorrênciasToolStripMenuItem.Image");
            ocorrênciasToolStripMenuItem.Name = "ocorrênciasToolStripMenuItem";
            ocorrênciasToolStripMenuItem.Size = new Size(124, 36);
            ocorrênciasToolStripMenuItem.Text = "Ocorrências";
            // 
            // configuraçãoToolStripMenuItem
            // 
            configuraçãoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { temaEscuroToolStripMenuItem, tamanhoDaFonteToolStripMenuItem });
            configuraçãoToolStripMenuItem.Image = (Image)resources.GetObject("configuraçãoToolStripMenuItem.Image");
            configuraçãoToolStripMenuItem.Name = "configuraçãoToolStripMenuItem";
            configuraçãoToolStripMenuItem.Size = new Size(134, 36);
            configuraçãoToolStripMenuItem.Text = "Configuração";
            // 
            // temaEscuroToolStripMenuItem
            // 
            temaEscuroToolStripMenuItem.Image = (Image)resources.GetObject("temaEscuroToolStripMenuItem.Image");
            temaEscuroToolStripMenuItem.Name = "temaEscuroToolStripMenuItem";
            temaEscuroToolStripMenuItem.Size = new Size(215, 22);
            temaEscuroToolStripMenuItem.Text = "Tema Escuro";
            // 
            // tamanhoDaFonteToolStripMenuItem
            // 
            tamanhoDaFonteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fontePequenaToolStripMenuItem, fonteMédiaToolStripMenuItem, fonteGradeToolStripMenuItem });
            tamanhoDaFonteToolStripMenuItem.Image = (Image)resources.GetObject("tamanhoDaFonteToolStripMenuItem.Image");
            tamanhoDaFonteToolStripMenuItem.Name = "tamanhoDaFonteToolStripMenuItem";
            tamanhoDaFonteToolStripMenuItem.Size = new Size(215, 22);
            tamanhoDaFonteToolStripMenuItem.Text = "Tamanho da Fonte";
            // 
            // fontePequenaToolStripMenuItem
            // 
            fontePequenaToolStripMenuItem.Name = "fontePequenaToolStripMenuItem";
            fontePequenaToolStripMenuItem.Size = new Size(187, 22);
            fontePequenaToolStripMenuItem.Text = "Fonte Pequena";
            // 
            // fonteMédiaToolStripMenuItem
            // 
            fonteMédiaToolStripMenuItem.Name = "fonteMédiaToolStripMenuItem";
            fonteMédiaToolStripMenuItem.Size = new Size(187, 22);
            fonteMédiaToolStripMenuItem.Text = "Fonte Média";
            // 
            // fonteGradeToolStripMenuItem
            // 
            fonteGradeToolStripMenuItem.Name = "fonteGradeToolStripMenuItem";
            fonteGradeToolStripMenuItem.Size = new Size(187, 22);
            fonteGradeToolStripMenuItem.Text = "Fonte Grande";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(169, 43);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(437, 389);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // crownLabel3
            // 
            crownLabel3.AutoSize = true;
            crownLabel3.Font = new Font("Maiandra GD", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            crownLabel3.ForeColor = Color.Black;
            crownLabel3.Location = new Point(263, 81);
            crownLabel3.Name = "crownLabel3";
            crownLabel3.Size = new Size(118, 19);
            crownLabel3.TabIndex = 4;
            crownLabel3.Text = "Bem Vindo (a)!";
            crownLabel3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // crownLabel1
            // 
            crownLabel1.AutoSize = true;
            crownLabel1.Font = new Font("Maiandra GD", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            crownLabel1.ForeColor = Color.Black;
            crownLabel1.Location = new Point(387, 81);
            crownLabel1.Name = "crownLabel1";
            crownLabel1.Size = new Size(125, 19);
            crownLabel1.TabIndex = 5;
            crownLabel1.Text = "ao NewLearning";
            crownLabel1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TelaAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(crownLabel1);
            Controls.Add(crownLabel3);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = menuStrip1;
            Name = "TelaAluno";
            Text = "TelaAluno";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem perfilToolStripMenuItem;
        private ToolStripMenuItem programaçãoCurricularToolStripMenuItem;
        private ToolStripMenuItem suasTarefasToolStripMenuItem;
        private ToolStripMenuItem notasToolStripMenuItem;
        private ToolStripMenuItem ocorrênciasToolStripMenuItem;
        private ToolStripMenuItem configuraçãoToolStripMenuItem;
        private ToolStripMenuItem temaEscuroToolStripMenuItem;
        private ToolStripMenuItem tamanhoDaFonteToolStripMenuItem;
        private ToolStripMenuItem fontePequenaToolStripMenuItem;
        private ToolStripMenuItem fonteMédiaToolStripMenuItem;
        private ToolStripMenuItem fonteGradeToolStripMenuItem;
        private PictureBox pictureBox1;
        private ReaLTaiizor.Controls.CrownLabel crownLabel3;
        private ReaLTaiizor.Controls.CrownLabel crownLabel1;
        private ToolStripMenuItem meuPerfilToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
    }
}