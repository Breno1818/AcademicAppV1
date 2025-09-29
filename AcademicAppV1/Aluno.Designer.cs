namespace AcademicAppV1
{
    partial class Aluno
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Aluno));
            tabControlCadastro = new ReaLTaiizor.Controls.MaterialTabControl();
            tabCadastro = new TabPage();
            btnSalvar = new ReaLTaiizor.Controls.MaterialButton();
            btnCancelar = new ReaLTaiizor.Controls.MaterialButton();
            ComboBoxEstados = new ReaLTaiizor.Controls.MaterialComboBox();
            textBoxData = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            textSenha = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            textCidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            textBairro = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            textendereço = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            textNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtMatricula = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabConsulta = new TabPage();
            ListViewConsulta = new ListView();
            btnNovo = new ReaLTaiizor.Controls.MaterialButton();
            btnEditar = new ReaLTaiizor.Controls.MaterialButton();
            btnExcluir = new ReaLTaiizor.Controls.MaterialButton();
            imageList1 = new ImageList(components);
            tabControlCadastro.SuspendLayout();
            tabCadastro.SuspendLayout();
            tabConsulta.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Controls.Add(tabCadastro);
            tabControlCadastro.Controls.Add(tabConsulta);
            tabControlCadastro.Depth = 0;
            tabControlCadastro.Dock = DockStyle.Fill;
            tabControlCadastro.ImageList = imageList1;
            tabControlCadastro.Location = new Point(3, 64);
            tabControlCadastro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            tabControlCadastro.Multiline = true;
            tabControlCadastro.Name = "tabControlCadastro";
            tabControlCadastro.SelectedIndex = 0;
            tabControlCadastro.Size = new Size(794, 394);
            tabControlCadastro.TabIndex = 0;
            // 
            // tabCadastro
            // 
            tabCadastro.Controls.Add(btnSalvar);
            tabCadastro.Controls.Add(btnCancelar);
            tabCadastro.Controls.Add(ComboBoxEstados);
            tabCadastro.Controls.Add(textBoxData);
            tabCadastro.Controls.Add(textSenha);
            tabCadastro.Controls.Add(textCidade);
            tabCadastro.Controls.Add(textBairro);
            tabCadastro.Controls.Add(textendereço);
            tabCadastro.Controls.Add(textNome);
            tabCadastro.Controls.Add(txtMatricula);
            tabCadastro.ImageKey = "form.png";
            tabCadastro.Location = new Point(4, 31);
            tabCadastro.Name = "tabCadastro";
            tabCadastro.Padding = new Padding(3);
            tabCadastro.Size = new Size(786, 359);
            tabCadastro.TabIndex = 0;
            tabCadastro.Text = "Cadastro";
            tabCadastro.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSalvar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSalvar.Depth = 0;
            btnSalvar.HighEmphasis = true;
            btnSalvar.Icon = null;
            btnSalvar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnSalvar.Location = new Point(609, 304);
            btnSalvar.Margin = new Padding(4, 6, 4, 6);
            btnSalvar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnSalvar.Name = "btnSalvar";
            btnSalvar.NoAccentTextColor = Color.Empty;
            btnSalvar.Size = new Size(76, 36);
            btnSalvar.TabIndex = 9;
            btnSalvar.Text = "Salvar";
            btnSalvar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSalvar.UseAccentColor = false;
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancelar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCancelar.Depth = 0;
            btnCancelar.HighEmphasis = true;
            btnCancelar.Icon = null;
            btnCancelar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnCancelar.Location = new Point(487, 304);
            btnCancelar.Margin = new Padding(4, 6, 4, 6);
            btnCancelar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.NoAccentTextColor = Color.Empty;
            btnCancelar.Size = new Size(96, 36);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCancelar.UseAccentColor = false;
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // ComboBoxEstados
            // 
            ComboBoxEstados.AutoResize = false;
            ComboBoxEstados.BackColor = Color.FromArgb(255, 255, 255);
            ComboBoxEstados.Depth = 0;
            ComboBoxEstados.DrawMode = DrawMode.OwnerDrawVariable;
            ComboBoxEstados.DropDownHeight = 174;
            ComboBoxEstados.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboBoxEstados.DropDownWidth = 121;
            ComboBoxEstados.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            ComboBoxEstados.ForeColor = Color.FromArgb(222, 0, 0, 0);
            ComboBoxEstados.FormattingEnabled = true;
            ComboBoxEstados.Hint = "UF";
            ComboBoxEstados.IntegralHeight = false;
            ComboBoxEstados.ItemHeight = 43;
            ComboBoxEstados.Items.AddRange(new object[] { "", "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" });
            ComboBoxEstados.Location = new Point(487, 238);
            ComboBoxEstados.MaxDropDownItems = 4;
            ComboBoxEstados.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            ComboBoxEstados.Name = "ComboBoxEstados";
            ComboBoxEstados.Size = new Size(198, 49);
            ComboBoxEstados.StartIndex = 0;
            ComboBoxEstados.TabIndex = 7;
            // 
            // textBoxData
            // 
            textBoxData.AllowPromptAsInput = true;
            textBoxData.AnimateReadOnly = false;
            textBoxData.AsciiOnly = false;
            textBoxData.BackgroundImageLayout = ImageLayout.None;
            textBoxData.BeepOnError = false;
            textBoxData.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            textBoxData.Depth = 0;
            textBoxData.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            textBoxData.HidePromptOnLeave = false;
            textBoxData.HideSelection = true;
            textBoxData.Hint = "Data de Nascimento";
            textBoxData.InsertKeyMode = InsertKeyMode.Default;
            textBoxData.LeadingIcon = null;
            textBoxData.Location = new Point(435, 22);
            textBoxData.Mask = "99/99/9999";
            textBoxData.MaxLength = 32767;
            textBoxData.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            textBoxData.Name = "textBoxData";
            textBoxData.PasswordChar = '\0';
            textBoxData.PrefixSuffixText = null;
            textBoxData.PromptChar = '_';
            textBoxData.ReadOnly = false;
            textBoxData.RejectInputOnFirstFailure = false;
            textBoxData.ResetOnPrompt = true;
            textBoxData.ResetOnSpace = true;
            textBoxData.RightToLeft = RightToLeft.No;
            textBoxData.SelectedText = "";
            textBoxData.SelectionLength = 0;
            textBoxData.SelectionStart = 0;
            textBoxData.ShortcutsEnabled = true;
            textBoxData.Size = new Size(250, 48);
            textBoxData.SkipLiterals = true;
            textBoxData.TabIndex = 6;
            textBoxData.TabStop = false;
            textBoxData.Text = "  /  /";
            textBoxData.TextAlign = HorizontalAlignment.Left;
            textBoxData.TextMaskFormat = MaskFormat.IncludeLiterals;
            textBoxData.TrailingIcon = null;
            textBoxData.UseSystemPasswordChar = false;
            textBoxData.ValidatingType = null;
            // 
            // textSenha
            // 
            textSenha.AnimateReadOnly = false;
            textSenha.AutoCompleteMode = AutoCompleteMode.None;
            textSenha.AutoCompleteSource = AutoCompleteSource.None;
            textSenha.BackgroundImageLayout = ImageLayout.None;
            textSenha.CharacterCasing = CharacterCasing.Normal;
            textSenha.Depth = 0;
            textSenha.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            textSenha.HideSelection = true;
            textSenha.Hint = "Senha";
            textSenha.LeadingIcon = Properties.Resources.baseline_fingerprint_black_24dp;
            textSenha.Location = new Point(31, 292);
            textSenha.MaxLength = 32767;
            textSenha.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            textSenha.Name = "textSenha";
            textSenha.PasswordChar = '●';
            textSenha.PrefixSuffixText = null;
            textSenha.ReadOnly = false;
            textSenha.RightToLeft = RightToLeft.No;
            textSenha.SelectedText = "";
            textSenha.SelectionLength = 0;
            textSenha.SelectionStart = 0;
            textSenha.ShortcutsEnabled = true;
            textSenha.Size = new Size(413, 48);
            textSenha.TabIndex = 5;
            textSenha.TabStop = false;
            textSenha.TextAlign = HorizontalAlignment.Center;
            textSenha.TrailingIcon = null;
            textSenha.UseSystemPasswordChar = true;
            // 
            // textCidade
            // 
            textCidade.AnimateReadOnly = false;
            textCidade.AutoCompleteMode = AutoCompleteMode.None;
            textCidade.AutoCompleteSource = AutoCompleteSource.None;
            textCidade.BackgroundImageLayout = ImageLayout.None;
            textCidade.CharacterCasing = CharacterCasing.Normal;
            textCidade.Depth = 0;
            textCidade.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            textCidade.HideSelection = true;
            textCidade.Hint = "Cidade";
            textCidade.LeadingIcon = null;
            textCidade.Location = new Point(31, 238);
            textCidade.MaxLength = 32767;
            textCidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            textCidade.Name = "textCidade";
            textCidade.PasswordChar = '\0';
            textCidade.PrefixSuffixText = null;
            textCidade.ReadOnly = false;
            textCidade.RightToLeft = RightToLeft.No;
            textCidade.SelectedText = "";
            textCidade.SelectionLength = 0;
            textCidade.SelectionStart = 0;
            textCidade.ShortcutsEnabled = true;
            textCidade.Size = new Size(413, 48);
            textCidade.TabIndex = 4;
            textCidade.TabStop = false;
            textCidade.TextAlign = HorizontalAlignment.Left;
            textCidade.TrailingIcon = null;
            textCidade.UseSystemPasswordChar = false;
            // 
            // textBairro
            // 
            textBairro.AnimateReadOnly = false;
            textBairro.AutoCompleteMode = AutoCompleteMode.None;
            textBairro.AutoCompleteSource = AutoCompleteSource.None;
            textBairro.BackgroundImageLayout = ImageLayout.None;
            textBairro.CharacterCasing = CharacterCasing.Normal;
            textBairro.Depth = 0;
            textBairro.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            textBairro.HideSelection = true;
            textBairro.Hint = "Bairro";
            textBairro.LeadingIcon = null;
            textBairro.Location = new Point(31, 184);
            textBairro.MaxLength = 32767;
            textBairro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            textBairro.Name = "textBairro";
            textBairro.PasswordChar = '\0';
            textBairro.PrefixSuffixText = null;
            textBairro.ReadOnly = false;
            textBairro.RightToLeft = RightToLeft.No;
            textBairro.SelectedText = "";
            textBairro.SelectionLength = 0;
            textBairro.SelectionStart = 0;
            textBairro.ShortcutsEnabled = true;
            textBairro.Size = new Size(654, 48);
            textBairro.TabIndex = 3;
            textBairro.TabStop = false;
            textBairro.TextAlign = HorizontalAlignment.Left;
            textBairro.TrailingIcon = null;
            textBairro.UseSystemPasswordChar = false;
            // 
            // textendereço
            // 
            textendereço.AnimateReadOnly = false;
            textendereço.AutoCompleteMode = AutoCompleteMode.None;
            textendereço.AutoCompleteSource = AutoCompleteSource.None;
            textendereço.BackgroundImageLayout = ImageLayout.None;
            textendereço.CharacterCasing = CharacterCasing.Normal;
            textendereço.Depth = 0;
            textendereço.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            textendereço.HideSelection = true;
            textendereço.Hint = "Endereço";
            textendereço.LeadingIcon = null;
            textendereço.Location = new Point(31, 130);
            textendereço.MaxLength = 32767;
            textendereço.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            textendereço.Name = "textendereço";
            textendereço.PasswordChar = '\0';
            textendereço.PrefixSuffixText = null;
            textendereço.ReadOnly = false;
            textendereço.RightToLeft = RightToLeft.No;
            textendereço.SelectedText = "";
            textendereço.SelectionLength = 0;
            textendereço.SelectionStart = 0;
            textendereço.ShortcutsEnabled = true;
            textendereço.Size = new Size(654, 48);
            textendereço.TabIndex = 2;
            textendereço.TabStop = false;
            textendereço.TextAlign = HorizontalAlignment.Left;
            textendereço.TrailingIcon = null;
            textendereço.UseSystemPasswordChar = false;
            // 
            // textNome
            // 
            textNome.AnimateReadOnly = false;
            textNome.AutoCompleteMode = AutoCompleteMode.None;
            textNome.AutoCompleteSource = AutoCompleteSource.None;
            textNome.BackgroundImageLayout = ImageLayout.None;
            textNome.CharacterCasing = CharacterCasing.Normal;
            textNome.Depth = 0;
            textNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            textNome.HideSelection = true;
            textNome.Hint = "Nome";
            textNome.LeadingIcon = null;
            textNome.Location = new Point(31, 76);
            textNome.MaxLength = 32767;
            textNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            textNome.Name = "textNome";
            textNome.PasswordChar = '\0';
            textNome.PrefixSuffixText = null;
            textNome.ReadOnly = false;
            textNome.RightToLeft = RightToLeft.No;
            textNome.SelectedText = "";
            textNome.SelectionLength = 0;
            textNome.SelectionStart = 0;
            textNome.ShortcutsEnabled = true;
            textNome.Size = new Size(654, 48);
            textNome.TabIndex = 1;
            textNome.TabStop = false;
            textNome.TextAlign = HorizontalAlignment.Left;
            textNome.TrailingIcon = null;
            textNome.UseSystemPasswordChar = false;
            // 
            // txtMatricula
            // 
            txtMatricula.AnimateReadOnly = false;
            txtMatricula.AutoCompleteMode = AutoCompleteMode.None;
            txtMatricula.AutoCompleteSource = AutoCompleteSource.None;
            txtMatricula.BackgroundImageLayout = ImageLayout.None;
            txtMatricula.CharacterCasing = CharacterCasing.Normal;
            txtMatricula.Depth = 0;
            txtMatricula.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtMatricula.HideSelection = true;
            txtMatricula.Hint = "Matrícula";
            txtMatricula.LeadingIcon = null;
            txtMatricula.Location = new Point(31, 22);
            txtMatricula.MaxLength = 32767;
            txtMatricula.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtMatricula.Name = "txtMatricula";
            txtMatricula.PasswordChar = '\0';
            txtMatricula.PrefixSuffixText = null;
            txtMatricula.ReadOnly = false;
            txtMatricula.RightToLeft = RightToLeft.No;
            txtMatricula.SelectedText = "";
            txtMatricula.SelectionLength = 0;
            txtMatricula.SelectionStart = 0;
            txtMatricula.ShortcutsEnabled = true;
            txtMatricula.Size = new Size(374, 48);
            txtMatricula.TabIndex = 0;
            txtMatricula.TabStop = false;
            txtMatricula.TextAlign = HorizontalAlignment.Left;
            txtMatricula.TrailingIcon = null;
            txtMatricula.UseSystemPasswordChar = false;
            // 
            // tabConsulta
            // 
            tabConsulta.Controls.Add(ListViewConsulta);
            tabConsulta.Controls.Add(btnNovo);
            tabConsulta.Controls.Add(btnEditar);
            tabConsulta.Controls.Add(btnExcluir);
            tabConsulta.ImageKey = "search.png";
            tabConsulta.Location = new Point(4, 31);
            tabConsulta.Name = "tabConsulta";
            tabConsulta.Padding = new Padding(3);
            tabConsulta.Size = new Size(786, 359);
            tabConsulta.TabIndex = 1;
            tabConsulta.Text = "Consulta";
            tabConsulta.UseVisualStyleBackColor = true;
            tabConsulta.Enter += tabConsulta_Enter;
            // 
            // ListViewConsulta
            // 
            ListViewConsulta.Location = new Point(6, 6);
            ListViewConsulta.Name = "ListViewConsulta";
            ListViewConsulta.Size = new Size(773, 289);
            ListViewConsulta.TabIndex = 4;
            ListViewConsulta.UseCompatibleStateImageBehavior = false;
            ListViewConsulta.View = View.Details;
            ListViewConsulta.MouseDoubleClick += ListViewConsulta_MouseDoubleClick;
            // 
            // btnNovo
            // 
            btnNovo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNovo.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnNovo.Depth = 0;
            btnNovo.HighEmphasis = true;
            btnNovo.Icon = null;
            btnNovo.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnNovo.Location = new Point(548, 304);
            btnNovo.Margin = new Padding(4, 6, 4, 6);
            btnNovo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnNovo.Name = "btnNovo";
            btnNovo.NoAccentTextColor = Color.Empty;
            btnNovo.Size = new Size(64, 36);
            btnNovo.TabIndex = 3;
            btnNovo.Text = "Novo";
            btnNovo.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnNovo.UseAccentColor = false;
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnEditar
            // 
            btnEditar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEditar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnEditar.Depth = 0;
            btnEditar.HighEmphasis = true;
            btnEditar.Icon = null;
            btnEditar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnEditar.Location = new Point(620, 304);
            btnEditar.Margin = new Padding(4, 6, 4, 6);
            btnEditar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnEditar.Name = "btnEditar";
            btnEditar.NoAccentTextColor = Color.Empty;
            btnEditar.Size = new Size(71, 36);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnEditar.UseAccentColor = false;
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExcluir.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnExcluir.Depth = 0;
            btnExcluir.HighEmphasis = true;
            btnExcluir.Icon = null;
            btnExcluir.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnExcluir.Location = new Point(699, 304);
            btnExcluir.Margin = new Padding(4, 6, 4, 6);
            btnExcluir.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnExcluir.Name = "btnExcluir";
            btnExcluir.NoAccentTextColor = Color.Empty;
            btnExcluir.Size = new Size(80, 36);
            btnExcluir.TabIndex = 1;
            btnExcluir.Text = "Excluir";
            btnExcluir.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnExcluir.UseAccentColor = false;
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "form.png");
            imageList1.Images.SetKeyName(1, "search.png");
            // 
            // Aluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 461);
            Controls.Add(tabControlCadastro);
            DrawerTabControl = tabControlCadastro;
            Name = "Aluno";
            Text = "Cadastro de Aluno";
            tabControlCadastro.ResumeLayout(false);
            tabCadastro.ResumeLayout(false);
            tabCadastro.PerformLayout();
            tabConsulta.ResumeLayout(false);
            tabConsulta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTabControl tabControlCadastro;
        private TabPage tabCadastro;
        private TabPage tabConsulta;
        private ImageList imageList1;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox textBoxData;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit textSenha;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit textCidade;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit textBairro;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit textendereço;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit textNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtMatricula;
        private ReaLTaiizor.Controls.MaterialButton btnSalvar;
        private ReaLTaiizor.Controls.MaterialButton btnCancelar;
        private ReaLTaiizor.Controls.MaterialComboBox ComboBoxEstados;
        private ReaLTaiizor.Controls.MaterialButton btnNovo;
        private ReaLTaiizor.Controls.MaterialButton btnEditar;
        private ReaLTaiizor.Controls.MaterialButton btnExcluir;
        private ListView ListViewConsulta;
    }
}