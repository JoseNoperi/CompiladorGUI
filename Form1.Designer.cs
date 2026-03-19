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
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 100);
            panelTop.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.Image = Properties.Resources._4115235_exit_logout_sign_out_114030__1_;
            btnSalir.ImageAlign = ContentAlignment.TopCenter;
            btnSalir.Location = new Point(643, 21);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 57);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = ContentAlignment.BottomCenter;
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnCompilar
            // 
            btnCompilar.Image = Properties.Resources.run_icon_icons_com_61189;
            btnCompilar.ImageAlign = ContentAlignment.TopCenter;
            btnCompilar.Location = new Point(497, 21);
            btnCompilar.Name = "btnCompilar";
            btnCompilar.Size = new Size(75, 57);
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
            btnGuardar.Location = new Point(355, 21);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 57);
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
            btnAbrir.Location = new Point(213, 21);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(75, 57);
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
            btnNuevo.Location = new Point(75, 21);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 57);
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
            panelBottom.Location = new Point(0, 350);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(800, 100);
            panelBottom.TabIndex = 1;
            // 
            // txtEstatus
            // 
            txtEstatus.BorderStyle = BorderStyle.FixedSingle;
            txtEstatus.Dock = DockStyle.Fill;
            txtEstatus.Location = new Point(0, 0);
            txtEstatus.Multiline = true;
            txtEstatus.Name = "txtEstatus";
            txtEstatus.ReadOnly = true;
            txtEstatus.ScrollBars = ScrollBars.Vertical;
            txtEstatus.Size = new Size(800, 100);
            txtEstatus.TabIndex = 0;
            // 
            // splitContainerCentral
            // 
            splitContainerCentral.Dock = DockStyle.Fill;
            splitContainerCentral.Location = new Point(0, 100);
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
            splitContainerCentral.Size = new Size(800, 250);
            splitContainerCentral.SplitterDistance = 550;
            splitContainerCentral.TabIndex = 2;
            // 
            // txtFuente
            // 
            txtFuente.BorderStyle = BorderStyle.FixedSingle;
            txtFuente.Dock = DockStyle.Fill;
            txtFuente.Location = new Point(0, 17);
            txtFuente.Multiline = true;
            txtFuente.Name = "txtFuente";
            txtFuente.ScrollBars = ScrollBars.Vertical;
            txtFuente.Size = new Size(550, 233);
            txtFuente.TabIndex = 1;
            // 
            // lblCodigoFuente
            // 
            lblCodigoFuente.AutoSize = true;
            lblCodigoFuente.BorderStyle = BorderStyle.FixedSingle;
            lblCodigoFuente.Dock = DockStyle.Top;
            lblCodigoFuente.Location = new Point(0, 0);
            lblCodigoFuente.Name = "lblCodigoFuente";
            lblCodigoFuente.Size = new Size(88, 17);
            lblCodigoFuente.TabIndex = 0;
            lblCodigoFuente.Text = "Codigo fuente:";
            // 
            // txtTokens
            // 
            txtTokens.Dock = DockStyle.Fill;
            txtTokens.Location = new Point(0, 17);
            txtTokens.Multiline = true;
            txtTokens.Name = "txtTokens";
            txtTokens.ReadOnly = true;
            txtTokens.ScrollBars = ScrollBars.Vertical;
            txtTokens.Size = new Size(246, 233);
            txtTokens.TabIndex = 1;
            // 
            // lblTokens
            // 
            lblTokens.AutoSize = true;
            lblTokens.BorderStyle = BorderStyle.FixedSingle;
            lblTokens.Dock = DockStyle.Top;
            lblTokens.Location = new Point(0, 0);
            lblTokens.Name = "lblTokens";
            lblTokens.Size = new Size(130, 17);
            lblTokens.TabIndex = 0;
            lblTokens.Text = "Tokens / Analisis lexico";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmCompilador
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainerCentral);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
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
