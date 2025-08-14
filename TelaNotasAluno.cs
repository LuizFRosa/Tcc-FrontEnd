using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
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
    public partial class TelaNotasAluno : Form
    {
        private Aluno aluno;
        private string nomeAluno;
        private readonly string connString = "server=localhost;database=sistema_escolar;uid=root;pwd=;";
        private int idAluno = -1;
        public TelaNotasAluno()
        {
            InitializeComponent();
            this.aluno = aluno;

            // Bloquear qualquer edição
            dgvNotas.ReadOnly = true;
            dgvNotas.AllowUserToAddRows = false;
            dgvNotas.AllowUserToDeleteRows = false;
            dgvNotas.AllowUserToResizeColumns = false;
            dgvNotas.AllowUserToResizeRows = false;
            dgvNotas.AllowUserToOrderColumns = false;
            dgvNotas.MultiSelect = false;
            dgvNotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotas.RowHeadersVisible = false; // tira a "caixa" da esquerda

            // Ajustar tamanho das células
            dgvNotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvNotas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvNotas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // eventos (caso não ligados via Designer)
            this.Load += TelaNotasAluno_Load;

            // sessão
            if (Sessao.AlunoLogado != null)
                idAluno = Sessao.AlunoLogado.Id;
            else
                idAluno = -1;
        }
        private void CarregarNotasPivot(string disciplinaFilter)
        {
            // Seleciona todas as notas do aluno (filtra por disciplina se informado)
            string sql = @"SELECT disciplina, bimestre, nota
                           FROM notas
                           WHERE id_aluno = @AlunoId";
            if (!string.IsNullOrEmpty(disciplinaFilter) && disciplinaFilter != "(Todas)")
                sql += " AND disciplina = @disciplina";
            sql += " ORDER BY disciplina, bimestre;";

            DataTable dtSource = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connString))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@AlunoId", idAluno);
                if (!string.IsNullOrEmpty(disciplinaFilter) && disciplinaFilter != "(Todas)")
                    cmd.Parameters.AddWithValue("@disciplina", disciplinaFilter);

                da.Fill(dtSource);
            }

            // Criar o DataTable pivot (colunas: Materia, B1, B2, B3, B4, Total)
            DataTable dtPivot = new DataTable();
            dtPivot.Columns.Add("Matéria", typeof(string));
            dtPivot.Columns.Add("Bimestre 1", typeof(decimal));
            dtPivot.Columns.Add("Bimestre 2", typeof(decimal));
            dtPivot.Columns.Add("Bimestre 3", typeof(decimal));
            dtPivot.Columns.Add("Bimestre 4", typeof(decimal));
            dtPivot.Columns.Add("Total", typeof(decimal));

            // Preencher: agrupar por disciplina
            var disciplinas = dtSource.DefaultView.ToTable(true, "disciplina");
            foreach (DataRow dDisc in disciplinas.Rows)
            {
                string disciplina = dDisc["disciplina"].ToString();
                // inicializar valores
                decimal b1 = 0m, b2 = 0m, b3 = 0m, b4 = 0m;
                bool hasB1 = false, hasB2 = false, hasB3 = false, hasB4 = false;

                // selecionar linhas desta disciplina
                DataRow[] rows = dtSource.Select($"disciplina = '{EscapeApostrophe(disciplina)}'");
                foreach (DataRow r in rows)
                {
                    object bom = r["bimestre"];
                    object vnota = r["nota"];
                    if (vnota == DBNull.Value) continue;

                    int bimestre = Convert.ToInt32(bom);
                    decimal nota = Convert.ToDecimal(vnota);

                    switch (bimestre)
                    {
                        case 1: b1 = nota; hasB1 = true; break;
                        case 2: b2 = nota; hasB2 = true; break;
                        case 3: b3 = nota; hasB3 = true; break;
                        case 4: b4 = nota; hasB4 = true; break;
                        default: break;
                    }
                }

                decimal total = (hasB1 ? b1 : 0m) + (hasB2 ? b2 : 0m) + (hasB3 ? b3 : 0m) + (hasB4 ? b4 : 0m);

                // Criar linha e colocar DBNull para bimestres ausentes
                DataRow newRow = dtPivot.NewRow();
                newRow["Matéria"] = disciplina;
                newRow["Bimestre 1"] = hasB1 ? (object)Decimal.Round(b1, 2) : DBNull.Value;
                newRow["Bimestre 2"] = hasB2 ? (object)Decimal.Round(b2, 2) : DBNull.Value;
                newRow["Bimestre 3"] = hasB3 ? (object)Decimal.Round(b3, 2) : DBNull.Value;
                newRow["Bimestre 4"] = hasB4 ? (object)Decimal.Round(b4, 2) : DBNull.Value;
                newRow["Total"] = Decimal.Round(total, 2);
                dtPivot.Rows.Add(newRow);
            }

            // Se não houver nenhuma disciplina (nenhuma nota), limpa o grid
            if (dtPivot.Rows.Count == 0)
            {
                dgvNotas.DataSource = null;
                return;
            }

            dgvNotas.DataSource = dtPivot;

            // Formatação das colunas de nota (2 casas) e alinhamento
            foreach (string colName in new[] { "Bimestre 1", "Bimestre 2", "Bimestre 3", "Bimestre 4", "Total" })
            {
                if (dgvNotas.Columns.Contains(colName))
                {
                    dgvNotas.Columns[colName].DefaultCellStyle.Format = "N2";
                    dgvNotas.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            // Mostrar vazio para DBNull (já padrão) e aplicar estilo para coluna Total (negrito)
            int totalColIndex = dgvNotas.Columns["Total"].Index;
            for (int i = 0; i < dgvNotas.Rows.Count; i++)
            {
                var cell = dgvNotas.Rows[i].Cells[totalColIndex];
                if (cell.Value != DBNull.Value && cell.Value != null)
                {
                    cell.Style.Font = new Font(dgvNotas.Font, FontStyle.Bold);
                }
            }


            // Ordena por Matéria
            dgvNotas.Sort(dgvNotas.Columns["Matéria"], System.ComponentModel.ListSortDirection.Ascending);
        }

        private string EscapeApostrophe(string input)
        {
            if (input == null) return null;
            return input.Replace("'", "''");

        }
        private void TelaNotasAluno_Load(object sender, EventArgs e)
        {

            if (idAluno == -1)
            {
                MessageBox.Show("Nenhum aluno logado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            CarregarNotasPivot(null); // null = todas as disciplinas
        }

        private void TelaNotasAluno_Load_1(object sender, EventArgs e)
        {

        }
    }
}
