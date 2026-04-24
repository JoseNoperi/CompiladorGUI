namespace CompiladorGUI
{
    partial class frmCompilador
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
            panelTop = new Panel();
            btnSalir = new Button();
            btnCompilar = new Button();
            btnGuardar = new Button();
            btnAbrir = new Button();
            btnNuevo = new Button();
            panelBottom = new Panel();
            txtEstatus = new TextBox();
            splitContainerCentral = new SplitContainer();
            txtFuente = new TextBox();
            lblCodigoFuente = new Label();
            txtTokens = new TextBox();
            lblTokens = new Label();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerCentral).BeginInit();
            splitContainerCentral.Panel1.SuspendLayout();
            splitContainerCentral.Panel2.SuspendLayout();
            splitContainerCentral.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = SystemColors.ControlDark;
            panelTop.BorderStyle = BorderStyle.FixedSingle;
            panelTop.Controls.Add(btnSalir);
            panelTop.Controls.Add(btnCompilar);
            panelTop.Controls.Add(btnGuardar);
            panelTop.Controls.Add(btnAbrir);
            panelTop.Controls.Add(btnNuevo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(4, 5, 4, 5);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1143, 165);
            panelTop.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.Image = Properties.Resources._4115235_exit_logout_sign_out_114030__1_;
            btnSalir.ImageAlign = ContentAlignment.TopCenter;
            btnSalir.Location = new Point(919, 35);
            btnSalir.Margin = new Padding(4, 5, 4, 5);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(107, 95);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = ContentAlignment.BottomCenter;
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnCompilar
            // 
            btnCompilar.Image = Properties.Resources.run_icon_icons_com_61189;
            btnCompilar.ImageAlign = ContentAlignment.TopCenter;
            btnCompilar.Location = new Point(710, 35);
            btnCompilar.Margin = new Padding(4, 5, 4, 5);
            btnCompilar.Name = "btnCompilar";
            btnCompilar.Size = new Size(107, 95);
            btnCompilar.TabIndex = 3;
            btnCompilar.Text = "Compilar";
            btnCompilar.TextAlign = ContentAlignment.BottomCenter;
            btnCompilar.UseVisualStyleBackColor = true;
            btnCompilar.Click += btnCompilar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Image = Properties.Resources._1904659_arrow_backup_down_download_save_storage_transfer_122509__2_;
            btnGuardar.ImageAlign = ContentAlignment.TopCenter;
            btnGuardar.Location = new Point(507, 35);
            btnGuardar.Margin = new Padding(4, 5, 4, 5);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(107, 95);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.BottomCenter;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Image = Properties.Resources.interfacesendsymbol_118401;
            btnAbrir.ImageAlign = ContentAlignment.TopCenter;
            btnAbrir.Location = new Point(304, 35);
            btnAbrir.Margin = new Padding(4, 5, 4, 5);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(107, 95);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = "Abrir";
            btnAbrir.TextAlign = ContentAlignment.BottomCenter;
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Image = Properties.Resources.plus_circle_new_create_icon_145948;
            btnNuevo.ImageAlign = ContentAlignment.TopCenter;
            btnNuevo.Location = new Point(107, 35);
            btnNuevo.Margin = new Padding(4, 5, 4, 5);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(107, 95);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.TextAlign = ContentAlignment.BottomCenter;
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click_1;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(txtEstatus);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 583);
            panelBottom.Margin = new Padding(4, 5, 4, 5);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1143, 167);
            panelBottom.TabIndex = 1;
            // 
            // txtEstatus
            // 
            txtEstatus.BorderStyle = BorderStyle.FixedSingle;
            txtEstatus.Dock = DockStyle.Fill;
            txtEstatus.Location = new Point(0, 0);
            txtEstatus.Margin = new Padding(4, 5, 4, 5);
            txtEstatus.Multiline = true;
            txtEstatus.Name = "txtEstatus";
            txtEstatus.ReadOnly = true;
            txtEstatus.ScrollBars = ScrollBars.Vertical;
            txtEstatus.Size = new Size(1143, 167);
            txtEstatus.TabIndex = 0;
            // 
            // splitContainerCentral
            // 
            splitContainerCentral.Dock = DockStyle.Fill;
            splitContainerCentral.Location = new Point(0, 165);
            splitContainerCentral.Margin = new Padding(4, 5, 4, 5);
            splitContainerCentral.Name = "splitContainerCentral";
            // 
            // splitContainerCentral.Panel1
            // 
            splitContainerCentral.Panel1.Controls.Add(txtFuente);
            splitContainerCentral.Panel1.Controls.Add(lblCodigoFuente);
            // 
            // splitContainerCentral.Panel2
            // 
            splitContainerCentral.Panel2.Controls.Add(txtTokens);
            splitContainerCentral.Panel2.Controls.Add(lblTokens);
            splitContainerCentral.Panel2.Paint += splitContainer1_Panel2_Paint;
            splitContainerCentral.Size = new Size(1143, 418);
            splitContainerCentral.SplitterDistance = 785;
            splitContainerCentral.SplitterWidth = 6;
            splitContainerCentral.TabIndex = 2;
            // 
            // txtFuente
            // 
            txtFuente.BorderStyle = BorderStyle.FixedSingle;
            txtFuente.Dock = DockStyle.Fill;
            txtFuente.Location = new Point(0, 27);
            txtFuente.Margin = new Padding(4, 5, 4, 5);
            txtFuente.Multiline = true;
            txtFuente.Name = "txtFuente";
            txtFuente.ScrollBars = ScrollBars.Vertical;
            txtFuente.Size = new Size(785, 391);
            txtFuente.TabIndex = 1;
            // 
            // lblCodigoFuente
            // 
            lblCodigoFuente.AutoSize = true;
            lblCodigoFuente.BorderStyle = BorderStyle.FixedSingle;
            lblCodigoFuente.Dock = DockStyle.Top;
            lblCodigoFuente.Location = new Point(0, 0);
            lblCodigoFuente.Margin = new Padding(4, 0, 4, 0);
            lblCodigoFuente.Name = "lblCodigoFuente";
            lblCodigoFuente.Size = new Size(132, 27);
            lblCodigoFuente.TabIndex = 0;
            lblCodigoFuente.Text = "Codigo fuente:";
            // 
            // txtTokens
            // 
            txtTokens.Dock = DockStyle.Fill;
            txtTokens.Location = new Point(0, 27);
            txtTokens.Margin = new Padding(4, 5, 4, 5);
            txtTokens.Multiline = true;
            txtTokens.Name = "txtTokens";
            txtTokens.ReadOnly = true;
            txtTokens.ScrollBars = ScrollBars.Vertical;
            txtTokens.Size = new Size(352, 391);
            txtTokens.TabIndex = 1;
            // 
            // lblTokens
            // 
            lblTokens.AutoSize = true;
            lblTokens.BorderStyle = BorderStyle.FixedSingle;
            lblTokens.Dock = DockStyle.Top;
            lblTokens.Location = new Point(0, 0);
            lblTokens.Margin = new Padding(4, 0, 4, 0);
            lblTokens.Name = "lblTokens";
            lblTokens.Size = new Size(193, 27);
            lblTokens.TabIndex = 0;
            lblTokens.Text = "Tokens / Analisis lexico";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmCompilador
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(splitContainerCentral);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmCompilador";
            Text = "Compilador - Práctica 1";
            panelTop.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            splitContainerCentral.Panel1.ResumeLayout(false);
            splitContainerCentral.Panel1.PerformLayout();
            splitContainerCentral.Panel2.ResumeLayout(false);
            splitContainerCentral.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerCentral).EndInit();
            splitContainerCentral.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Button btnSalir;
        private Button btnCompilar;
        private Button btnGuardar;
        private Button btnAbrir;
        private Button btnNuevo;
        private Panel panelBottom;
        private TextBox txtEstatus;
        private SplitContainer splitContainerCentral;
        private Label lblCodigoFuente;
        private TextBox txtFuente;
        private TextBox txtTokens;
        private Label lblTokens;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
