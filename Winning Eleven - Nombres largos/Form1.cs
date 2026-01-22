using System.Diagnostics;
using System.Text;
using System.Windows.Forms;

namespace Winning_Eleven___Nombres_largos
{
    public partial class frmWinningElevenNombresLargos : Form
    {
        int indiceRow = -1;

        public frmWinningElevenNombresLargos()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            clsTextManager.clsTextManager clsTextManager = new clsTextManager.clsTextManager();
            string path = string.Empty;
            ofd.Filter = "BIN files (*.bin)|*.bin";
            bool esLargo = false;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                path = ofd.FileName;
            }
            esLargo = radioButton1.Checked ? true : false;

            if (path != string.Empty)
            {
                if (clsTextManager.EscribirDatos(path, dgvNombres, esLargo))
                {
                    if (esLargo)
                    {
                    File.Copy("Tools\\NombresArchivo.csv", "Tools\\NombresArchivo.Back", true);
                    clsTextManager.GuardarListado("Tools\\NombresArchivo.csv", dgvNombres);
                    MessageBox.Show("Nombres insertados!!!!!");
                    }
                    else
                    {
                        File.Copy("Tools\\NombresArchivoCortos.csv", "Tools\\NombresArchivoCortos.Back", true);
                        clsTextManager.GuardarListado("Tools\\NombresArchivoCortos.csv", dgvNombres);
                        MessageBox.Show("Nombres insertados!!!!!");

                    }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void rbNomnrePredeterminados_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string target = @"https://paypal.me/maxiducoli?country.x=AR&locale.x=es_XC";
            try
            {
                VisitLink(target);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link that was clicked.");
            }
        }
        private void VisitLink(string target)
        {
            // Change the color of the link text by setting LinkVisited
            // to true.
            lblLink.LinkVisited = true;
            //Call the Process.Start method to open the default browser
            //with a URL:
            var ps = new ProcessStartInfo(target)
            {
                UseShellExecute = true,
                Verb = "open"
            };
            Process.Start(ps);
            //System.Diagnostics.Process.Start("chrome.exe", target);
        }
        private void frmWinningElevenNombresLargos_Load(object sender, EventArgs e)
        {
            clsTextManager.clsTextManager txtManager = new clsTextManager.clsTextManager();

            try
            {
                txtManager.CargarGrillaPredeterminados("", ref dgvNombres, true);
                txtManager.CalcularDatos(dgvNombres,true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                txtManager = null;
            }
        }

        private void dgvNombres_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indiceRow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                txtNombres.Text = Convert.ToString(dgvNombres.Rows[e.RowIndex].Cells[1].Value);
            }
        }

        private void txtNombres_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtNombres_KeyDown(object sender, KeyEventArgs e)
        {
            clsTextManager.clsTextManager clsTextManager = new clsTextManager.clsTextManager();
            if (indiceRow >= 0)
            {
                switch (e.KeyCode)
                {
                    case Keys.Enter:
                        dgvNombres.Rows[indiceRow].Cells["colNombreEquipo"].Value = txtNombres.Text;
                        txtNombres.Text = string.Empty;
                        clsTextManager.CalcularDatos(dgvNombres,radioButton1.Checked);
                        break;
                }
            }
        }

        private void rbNombresCortos_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkTipoNombre_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            clsTextManager.clsTextManager txtManager = new clsTextManager.clsTextManager();
            try
            {
                txtNombres.MaxLength = 20;

                if (radioButton1.Checked)
                {
                    dgvNombres.Rows.Clear();
                txtManager.CargarGrillaPredeterminados("", ref dgvNombres, true);
                txtManager.CalcularDatos(dgvNombres,true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                txtManager = null;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            clsTextManager.clsTextManager txtManager = new clsTextManager.clsTextManager();
            try
            {
                txtNombres.MaxLength = 6;
                if (radioButton2.Checked)
                {
                    dgvNombres.Rows.Clear();
                txtManager.CargarGrillaPredeterminados("Tools\\NombresArchivoCortos.csv", ref dgvNombres, false);
                txtManager.CalcularDatos(dgvNombres,false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                txtManager = null;
            }
        }

        public byte[] ConvertTextToBytes(string text)
        {
            // Utilizar UTF-8 para codificar el texto a bytes
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            return bytes;
        }

        public string ConvertBytesToText(byte[] bytes)
        {
            // Utilizar UTF-8 para decodificar bytes a texto
            string text = Encoding.UTF8.GetString(bytes);
            return text;
        }
    
    }
}