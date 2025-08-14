using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class TelaAluno : Form
    {
        private Aluno aluno;
        private string nomeAluno;
        private readonly string connString = "server=localhost;database=sistema_escolar;uid=root;pwd=;";
        private int idAluno = -1;

        public TelaAluno()
        {
            InitializeComponent();

        }

        public TelaAluno(Aluno aluno) : this() // chama o construtor sem parâmetros que inicializa os controles
        {
            this.aluno = aluno;
            if (aluno != null)
            {
                idAluno = aluno.Id;
            }
        }

        private void notasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (idAluno == -1)
            {
                MessageBox.Show("Nenhum aluno carregado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // abre a tela de notas já usando a sessão
            TelaNotasAluno telaNotas = new TelaNotasAluno();
            telaNotas.ShowDialog();
        }

        private void programaçãoCurricularToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (idAluno == -1)
            {
                MessageBox.Show("Nenhum aluno carregado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int turmaId = ObterTurmaDoAluno(idAluno);

                if (turmaId <= 0)
                {
                    MessageBox.Show("Este aluno não possui turma atribuída.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Abre a tela de programação curricular passando aluno e turma
                TelaCurricularAluno tela = new TelaCurricularAluno(aluno, turmaId);
                tela.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir programação curricular: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ObterTurmaDoAluno(int idAluno)
        {
            int turmaId = -1;

            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT id_turma FROM alunos WHERE id_aluno = @idAluno LIMIT 1";

                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idAluno", idAluno);
                    var result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                    {
                        turmaId = id;
                    }
                }
            }

            return turmaId;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
