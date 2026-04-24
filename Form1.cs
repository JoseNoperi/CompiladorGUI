namespace CompiladorGUI
{
    public partial class frmCompilador : Form
    {
        public frmCompilador()
        {
            InitializeComponent();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            txtFuente.Clear();
            txtTokens.Clear();
            txtEstatus.Clear();
            txtEstatus.AppendText("Nuevo evento." + Environment.NewLine);
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Abrir archivo de código fuente";
            openFileDialog1.Filter = "Archivos de compilador (*.compi)|*.compi|Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            openFileDialog1.FileName = string.Empty;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string ruta = openFileDialog1.FileName;
                    string contenido = System.IO.File.ReadAllText(ruta);
                    txtFuente.Text = contenido;
                    txtTokens.Clear();
                    txtEstatus.Clear();
                    txtEstatus.AppendText($"Archivo {System.IO.Path.GetFileName(ruta)} cargado correctamente." + Environment.NewLine);
                }
                catch (Exception ex)
                {
                    txtEstatus.AppendText("Error al abrir el archivo: " + ex.Message + Environment.NewLine);
                }
            }
            else
            {
                txtEstatus.AppendText("Apertura de archivo cancelada por el usuario." + Environment.NewLine);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Guardar código fuente";
            saveFileDialog1.Filter = "Archivos de compilador (*.compi)|*.compi|Archivos de texto (*.txt)|*.txt";
            saveFileDialog1.FileName = string.Empty;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string ruta = saveFileDialog1.FileName;
                    string contenido = txtFuente.Text;
                    System.IO.File.WriteAllText(ruta, contenido);
                    txtEstatus.AppendText($"Archivo guardado correctamente en {ruta}." + Environment.NewLine);
                }
                catch (Exception ex)
                {
                    txtEstatus.AppendText("Error al guardar el archivo: " + ex.Message + Environment.NewLine);
                }
            }
            else
            {
                txtEstatus.AppendText("Guardado cancelado por el usuario." + Environment.NewLine);
            }
        }

        private void btnCompilar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFuente.Text))
            {
                MessageBox.Show("El editor esta vacio. Ingrese codigo fuente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtTokens.Clear();
            txtEstatus.Clear();
            txtEstatus.AppendText("Ha iniciado el lexico" + Environment.NewLine);

            var fuente = CodigoFuente.DesdeTexto(txtFuente.Text);

            AnalizadorLexico lexico = new AnalizadorLexico();
            var resultado = lexico.Analizar(fuente);

            foreach (var aviso in resultado.Avisos)
            {
                txtEstatus.AppendText(aviso + Environment.NewLine);
            }

            var tokensPorLinea = System.Linq.Enumerable.GroupBy(resultado.Tokens, t => t.Linea);
            foreach (var grupo in tokensPorLinea)
            {
                string lineaTokens = $"[{grupo.Key}]";
                foreach (var t in grupo)
                {
                    lineaTokens += $" [{t.Tipo}]";
                }
                txtTokens.AppendText(lineaTokens + Environment.NewLine);
            }

            txtEstatus.AppendText("Fase 2 [Sintáctico] INICIADO" + Environment.NewLine);

            var analizadorSintactico = new AnalizadorSintactico();
            analizadorSintactico.Parse(resultado.Tokens);

            if (analizadorSintactico.Errores.Count == 0)
            {
                txtEstatus.AppendText("Análisis Sintáctico finalizado con éxito" + Environment.NewLine);
            }
            else
            {
                foreach (var error in analizadorSintactico.Errores)
                {
                    txtEstatus.AppendText(error + Environment.NewLine);
                }
            }




        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

        }
    }
}
