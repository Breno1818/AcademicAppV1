using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using System.Drawing.Text;


namespace AcademicAppV1
{
    public partial class Aluno : MaterialForm
    {
        #region Variáveis
        string alunosFileName = "alunos.txt";
        bool isEditMode = false;
        int indexSelecionado = 0;

        #endregion

        public Aluno()
        {
            InitializeComponent();
        }

        private void LimpaCampos()
        {
            isEditMode = false;
            foreach (var control in tabCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit textBox)
                    textBox.Clear();
                if (control is MaterialMaskedTextBox maskedTextBox)
                    maskedTextBox.Clear();
            }
        }
        #region eventos

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimpaCampos();
            //mudando para a pagina cadastro
            tabControlCadastro.SelectedIndex = 0;
            txtMatricula.Focus();

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Informações não salvas serão perdidas!\n" +
                "Deseja realmente cancelar?", "Atenção",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpaCampos();
                //mudando para páina consulta
                tabControlCadastro.SelectedIndex = 1;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidaFormulario())
            {
                Salvar();
                tabControlCadastro.SelectedIndex = 1;
            }
        }

        private void tabConsulta_Enter(object sender, EventArgs e)
        {
            CarregaListView();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void ListViewConsulta_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Editar();
        }


        #endregion

        #region Método

        private void Salvar()
        {
            var line = $"{txtMatricula.Text};" +
                       $"{textBoxData.Text};" +
                       $"{textNome.Text};" +
                       $"{textendereço.Text};" +
                       $"{textCidade.Text};" +
                       $"{ComboBoxEstados.Text};" +
                       $"{textSenha.Text};";
            if (!isEditMode)
            {
                using (StreamWriter sw = new StreamWriter(alunosFileName, true))
                {
                    sw.WriteLine(line);
                }
            }
            else
            {
                var fileLines = File.ReadAllLines(alunosFileName).ToList();
                fileLines[indexSelecionado] = line;
                File.WriteAllLines(alunosFileName, fileLines);
            }
        }

        private bool ValidaFormulario()
        {
            var erro = "";
            if (string.IsNullOrEmpty(txtMatricula.Text))
            {
                erro += "Matrícula deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(textNome.Text))
            {
                erro += "Nome deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(textBoxData.Text))
            {
                erro += "Data de nascimento deve ser informada!\n";
            }
            if (!DateTime.TryParse(textBoxData.Text, out _))
            {
                erro += "Data de nascimento inválida\n";
            }
            if (string.IsNullOrEmpty(textendereço.Text))
            {
                erro += "Endereço deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(textBairro.Text))
            {
                erro += "Bairro deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(textCidade.Text))
            {
                erro += "Cidade deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(textSenha.Text))
            {
                erro += "Senha deve ser informada!\n";
            }
            if (!string.IsNullOrEmpty(erro))
            {
                MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }

        }

        private void CarregaListView()
        {
            Cursor.Current = Cursors.WaitCursor;
            ListViewConsulta.Columns.Clear();
            ListViewConsulta.Items.Clear();
            ListViewConsulta.Columns.Add("Matricula");
            ListViewConsulta.Columns.Add("Nome");
            ListViewConsulta.Columns.Add("Data Nasc.");
            ListViewConsulta.Columns.Add("Endereço");
            ListViewConsulta.Columns.Add("Bairro");
            ListViewConsulta.Columns.Add("Cidade");

            ListViewConsulta.Columns.Add("Senha");
            var fileLines = File.ReadAllLines(alunosFileName);
            ListViewConsulta.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);

            foreach (var line in fileLines)
            {
                var campos = line.Split(";");
                ListViewConsulta.Items.Add(new ListViewItem(campos));
            }
            ListViewConsulta.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

            Cursor.Current = Cursors.Default;
        }

        private void Editar()
        {
            if (ListViewConsulta.SelectedIndices.Count > 0)
            {
                isEditMode = true;
                indexSelecionado = ListViewConsulta.SelectedItems[0].Index;
                var item = ListViewConsulta.SelectedItems[0];
                txtMatricula.Text = item.SubItems[0].Text;
                textBoxData.Text = item.SubItems[1].Text;
                textNome.Text = item.SubItems[2].Text;
                textendereço.Text = item.SubItems[3].Text;
                textBairro.Text = item.SubItems[4].Text;
                textCidade.Text = item.SubItems[5].Text;
                ComboBoxEstados.Text = item.SubItems[6].Text;
                textSenha.Text = item.SubItems[7].Text;
                tabControlCadastro.SelectedIndex = 0;
                txtMatricula.Focus();

            }
            else
            {
                MessageBox.Show("Selecione algum registro", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void Deletar()
        {
            if (ListViewConsulta.SelectedItems.Count > 0){
                if (MessageBox.Show("Deseja realmente deletar?", "Pergunta", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes){
                    indexSelecionado = ListViewConsulta.SelectedItems[0].Index;
                    var fileLines = File.ReadAllLines(alunosFileName).ToList();
                    fileLines.RemoveAt(indexSelecionado);
                    File.WriteAllLines(alunosFileName, fileLines);

                }
            }
            else
            {
                MessageBox.Show("Selecione algum registro", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        #endregion






        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Deletar();
            CarregaListView();
        }
    }
}

