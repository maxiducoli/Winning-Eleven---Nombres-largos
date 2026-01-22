namespace Winning_Eleven___Nombres_largos
{
    partial class frmWinningElevenNombresLargos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            groupBox2 = new GroupBox();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            txtNombres = new TextBox();
            dgvNombres = new DataGridView();
            btnAceptar = new Button();
            btnCancelar = new Button();
            lblLink = new LinkLabel();
            pictureBox1 = new PictureBox();
            colNumero = new DataGridViewTextBoxColumn();
            colNombreEquipo = new DataGridViewTextBoxColumn();
            colOffset = new DataGridViewTextBoxColumn();
            colPuntero = new DataGridViewTextBoxColumn();
            colOffsetNombre = new DataGridViewTextBoxColumn();
            colValorHexa = new DataGridViewTextBoxColumn();
            colLargoNombre = new DataGridViewTextBoxColumn();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNombres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radioButton2);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Controls.Add(txtNombres);
            groupBox2.Controls.Add(dgvNombres);
            groupBox2.Location = new Point(12, 13);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(480, 356);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Nombres de equipos";
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(368, 19);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(102, 19);
            radioButton2.TabIndex = 11;
            radioButton2.Text = "Nombre Corto";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(268, 19);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(99, 19);
            radioButton1.TabIndex = 10;
            radioButton1.TabStop = true;
            radioButton1.Text = "Nombre largo";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(6, 18);
            txtNombres.MaxLength = 20;
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(256, 23);
            txtNombres.TabIndex = 9;
            txtNombres.KeyDown += txtNombres_KeyDown;
            txtNombres.KeyPress += txtNombres_KeyPress;
            // 
            // dgvNombres
            // 
            dgvNombres.AllowUserToAddRows = false;
            dgvNombres.AllowUserToDeleteRows = false;
            dgvNombres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNombres.Columns.AddRange(new DataGridViewColumn[] { colNumero, colNombreEquipo, colOffset, colPuntero, colOffsetNombre, colValorHexa, colLargoNombre });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvNombres.DefaultCellStyle = dataGridViewCellStyle2;
            dgvNombres.Location = new Point(6, 47);
            dgvNombres.MultiSelect = false;
            dgvNombres.Name = "dgvNombres";
            dgvNombres.RowHeadersVisible = false;
            dgvNombres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNombres.Size = new Size(468, 295);
            dgvNombres.TabIndex = 0;
            dgvNombres.CellClick += dgvNombres_CellClick;
            dgvNombres.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(336, 375);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Guardar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(417, 375);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cerrar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblLink
            // 
            lblLink.AutoSize = true;
            lblLink.Location = new Point(60, 383);
            lblLink.Name = "lblLink";
            lblLink.Size = new Size(134, 15);
            lblLink.TabIndex = 4;
            lblLink.TabStop = true;
            lblLink.Text = "By @maxiducoli (CARP)";
            lblLink.LinkClicked += lblLink_LinkClicked;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.coffe;
            pictureBox1.Location = new Point(27, 375);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 30);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // colNumero
            // 
            colNumero.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            colNumero.HeaderText = "#";
            colNumero.Name = "colNumero";
            colNumero.Width = 39;
            // 
            // colNombreEquipo
            // 
            colNombreEquipo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            colNombreEquipo.DefaultCellStyle = dataGridViewCellStyle1;
            colNombreEquipo.HeaderText = "Nombre de equipo";
            colNombreEquipo.Name = "colNombreEquipo";
            // 
            // colOffset
            // 
            colOffset.HeaderText = "Offset";
            colOffset.Name = "colOffset";
            colOffset.Visible = false;
            // 
            // colPuntero
            // 
            colPuntero.HeaderText = "Puntero";
            colPuntero.Name = "colPuntero";
            colPuntero.Visible = false;
            // 
            // colOffsetNombre
            // 
            colOffsetNombre.HeaderText = "Offset del nombre";
            colOffsetNombre.Name = "colOffsetNombre";
            colOffsetNombre.Visible = false;
            // 
            // colValorHexa
            // 
            colValorHexa.HeaderText = "Valor Hexa";
            colValorHexa.Name = "colValorHexa";
            colValorHexa.Visible = false;
            // 
            // colLargoNombre
            // 
            colLargoNombre.HeaderText = "Largo Nombre";
            colLargoNombre.Name = "colLargoNombre";
            colLargoNombre.Visible = false;
            // 
            // frmWinningElevenNombresLargos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 407);
            Controls.Add(pictureBox1);
            Controls.Add(lblLink);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(groupBox2);
            Name = "frmWinningElevenNombresLargos";
            Text = "Winning Eleven 2002 - Nombres largos -= by CARP =- (@maxiducoli)";
            Load += frmWinningElevenNombresLargos_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNombres).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox edtArchivo;
        private Button btnArchivo;
        private GroupBox groupBox2;
        private DataGridView dgvNombres;
        private TextBox txtNombres;
        private Button btnAceptar;
        private Button btnCancelar;
        private LinkLabel lblLink;
        private PictureBox pictureBox1;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colNombreEquipo;
        private DataGridViewTextBoxColumn colOffset;
        private DataGridViewTextBoxColumn colPuntero;
        private DataGridViewTextBoxColumn colOffsetNombre;
        private DataGridViewTextBoxColumn colValorHexa;
        private DataGridViewTextBoxColumn colLargoNombre;
    }
}
