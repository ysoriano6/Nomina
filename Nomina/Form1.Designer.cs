namespace Nomina
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            dgvDatos = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            operacionesToolStripMenuItem = new ToolStripMenuItem();
            importarExcelToolStripMenuItem1 = new ToolStripMenuItem();
            tsmBorrar = new ToolStripMenuItem();
            btnValores = new Button();
            tbDt = new TextBox();
            txtDt = new Label();
            tbOt = new TextBox();
            txtOt = new Label();
            tbNormal = new TextBox();
            label1 = new Label();
            statusStrip1 = new StatusStrip();
            tssHora = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            openFileDialog1 = new OpenFileDialog();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dgvDatos);
            splitContainer1.Panel1.Controls.Add(menuStrip1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnValores);
            splitContainer1.Panel2.Controls.Add(tbDt);
            splitContainer1.Panel2.Controls.Add(txtDt);
            splitContainer1.Panel2.Controls.Add(tbOt);
            splitContainer1.Panel2.Controls.Add(txtOt);
            splitContainer1.Panel2.Controls.Add(tbNormal);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Panel2.Controls.Add(statusStrip1);
            splitContainer1.Size = new Size(1112, 496);
            splitContainer1.SplitterDistance = 414;
            splitContainer1.TabIndex = 0;
            // 
            // dgvDatos
            // 
            dgvDatos.BackgroundColor = Color.DimGray;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column7, Column3, Column4, Column5, Column6, Column8, Column9, Column10 });
            dgvDatos.Dock = DockStyle.Fill;
            dgvDatos.Location = new Point(0, 24);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Size = new Size(1112, 390);
            dgvDatos.TabIndex = 0;
            dgvDatos.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "EE No.";
            Column1.Name = "Column1";
            Column1.Width = 70;
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre";
            Column2.Name = "Column2";
            Column2.Width = 150;
            // 
            // Column7
            // 
            Column7.HeaderText = "Apellido";
            Column7.Name = "Column7";
            Column7.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "Reg. Hrs.";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Ot. Hrs.";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Dt. Hrs";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Paga Reg.";
            Column6.Name = "Column6";
            // 
            // Column8
            // 
            Column8.HeaderText = "Paga Ot.";
            Column8.Name = "Column8";
            // 
            // Column9
            // 
            Column9.HeaderText = "Paga Dt.";
            Column9.Name = "Column9";
            // 
            // Column10
            // 
            Column10.HeaderText = "Paga Total";
            Column10.Name = "Column10";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, operacionesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1112, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "&Archivo";
            // 
            // operacionesToolStripMenuItem
            // 
            operacionesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { importarExcelToolStripMenuItem1, tsmBorrar });
            operacionesToolStripMenuItem.Name = "operacionesToolStripMenuItem";
            operacionesToolStripMenuItem.Size = new Size(85, 20);
            operacionesToolStripMenuItem.Text = "Operaciones";
            // 
            // importarExcelToolStripMenuItem1
            // 
            importarExcelToolStripMenuItem1.Name = "importarExcelToolStripMenuItem1";
            importarExcelToolStripMenuItem1.Size = new Size(149, 22);
            importarExcelToolStripMenuItem1.Text = "Importar excel";
            importarExcelToolStripMenuItem1.Click += importarExcelToolStripMenuItem1_Click;
            // 
            // tsmBorrar
            // 
            tsmBorrar.Name = "tsmBorrar";
            tsmBorrar.Size = new Size(149, 22);
            tsmBorrar.Text = "Borrar ";
            tsmBorrar.Click += borrarToolStripMenuItem_Click;
            // 
            // btnValores
            // 
            btnValores.Location = new Point(337, 15);
            btnValores.Name = "btnValores";
            btnValores.Size = new Size(146, 38);
            btnValores.TabIndex = 8;
            btnValores.Text = "Establecer Valores";
            btnValores.UseVisualStyleBackColor = true;
            btnValores.Click += btnValores_Click;
            // 
            // tbDt
            // 
            tbDt.Location = new Point(224, 30);
            tbDt.Name = "tbDt";
            tbDt.Size = new Size(100, 23);
            tbDt.TabIndex = 7;
            // 
            // txtDt
            // 
            txtDt.AutoSize = true;
            txtDt.Location = new Point(246, 12);
            txtDt.Name = "txtDt";
            txtDt.Size = new Size(51, 15);
            txtDt.TabIndex = 6;
            txtDt.Text = "Paga Dt.";
            // 
            // tbOt
            // 
            tbOt.Location = new Point(118, 30);
            tbOt.Name = "tbOt";
            tbOt.Size = new Size(100, 23);
            tbOt.TabIndex = 5;
            // 
            // txtOt
            // 
            txtOt.AutoSize = true;
            txtOt.Location = new Point(145, 11);
            txtOt.Name = "txtOt";
            txtOt.Size = new Size(52, 15);
            txtOt.TabIndex = 4;
            txtOt.Text = "Paga Ot.";
            // 
            // tbNormal
            // 
            tbNormal.Location = new Point(0, 30);
            tbNormal.Name = "tbNormal";
            tbNormal.Size = new Size(100, 23);
            tbNormal.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 12);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 2;
            label1.Text = "Paga Normal";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { tssHora });
            statusStrip1.Location = new Point(0, 56);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1112, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // tssHora
            // 
            tssHora.Name = "tssHora";
            tssHora.Size = new Size(10, 17);
            tssHora.Text = ".";
            tssHora.Click += toolStripStatusLabel1_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Excel|*.xlsx";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1112, 496);
            Controls.Add(splitContainer1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Nomina";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DataGridView dgvDatos;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem operacionesToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tssHora;
        private System.Windows.Forms.Timer timer1;
        private OpenFileDialog openFileDialog1;
        private ToolStripMenuItem importarExcelToolStripMenuItem1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private Label label1;
        private TextBox tbDt;
        private Label txtDt;
        private TextBox tbOt;
        private Label txtOt;
        private TextBox tbNormal;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnValores;
        private ToolStripMenuItem tsmBorrar;
    }
}
