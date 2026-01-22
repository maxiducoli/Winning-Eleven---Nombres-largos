using System.Data.Common;
using System.Dynamic;
using System.Globalization;
using System.Text;

namespace clsTextManager
{
    public class clsTextManager
    {
        const string RUTA_ABCDARIO_CORTO = "Tools\\ABCDarioCorto.csv";
        const string RUTA_ABCDARIO_LARGO = "Tools\\ABCDarioLargo.csv";
        const string RUTA_NOMBRES_PREDETERMINADOS = "Tools\\NombresArchivo.csv";
        const int offsetNombre = 300648; 
        /// <summary>
        /// 293920;
        /// </summary>
        uint puntero = 0;
        string nuevoNombre = string.Empty;
        public string CaracterAHexa(string str, bool corto)
        {
            string result = string.Empty;
            string letra = string.Empty;
            string pth = string.Empty;
            try
            {
                pth = corto ?  Application.StartupPath + RUTA_ABCDARIO_LARGO : Application.StartupPath + RUTA_ABCDARIO_CORTO ;

                for (int i = 0; i < str.Length; i++)
                {
                    using (var reader = new StreamReader(pth))
                    {
                        while (!reader.EndOfStream)
                        {
                            letra = reader.ReadLine();
                            string[] array = letra.Split(';');

                            if (array[1] == str.Substring(i,1))
                            {
                                result += array[0];
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public void CargarGrillaPredeterminados(string path, ref DataGridView dgv, bool esPredeterminado)
        {

            string pth = esPredeterminado ? RUTA_NOMBRES_PREDETERMINADOS : path;
            int indice = 0;
            try
            {
                using (var reader = new StreamReader(pth))
                {
                    while (!reader.EndOfStream)
                    {
                        string[] linea = reader.ReadLine().Split(';');
                        indice = dgv.Rows.Add();
                        for (int i = 0; i < dgv.Rows[indice].Cells.Count; i++)
                        {
                            dgv.Rows[indice].Cells[i].Value = linea[i];
                        }

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
        public void CalcularDatos(DataGridView dgv,bool esLargo)
        {
            int acumuladorOffsetNombre = 0;
            int largoNombreHexa = 0;
            int largoNombreViejo = 0;
            try
            {
                // Paso el nombre a su valor en HEXA
                nuevoNombre = CaracterAHexa(Convert.ToString(dgv.Rows[0].Cells["colNombreEquipo"].Value), esLargo) + "0000";
                // Escribo el nombre en la grilla
                dgv.Rows[0].Cells["colValorHexa"].Value = nuevoNombre;
                // Escribo el largo del nombre en la grilla
                int largo = nuevoNombre.Length / 2;
                dgv.Rows[0].Cells["colLargoNombre"].Value = largo;


                for (int i = 1; i < dgv.Rows.Count; i++)
                {
                    if (i > 0)
                    {
                        // Paso el nombre a su valor en HEXA
                        nuevoNombre = CaracterAHexa(Convert.ToString(dgv.Rows[i].Cells["colNombreEquipo"].Value), esLargo) + "0000";
                        // Escribo el nombre en la grilla
                        dgv.Rows[i].Cells["colValorHexa"].Value = nuevoNombre;
                        int largoNombre = nuevoNombre.Length / 2;
                        // Vacío el nombre
                        nuevoNombre = string.Empty;
                        // Paso el nombre en HEXA a su largo
                        largoNombreHexa = largoNombre;
                        dgv.Rows[i].Cells["colLargoNombre"].Value = largoNombreHexa;
                        // Hago la cuenta del 
                        acumuladorOffsetNombre = Convert.ToInt32(dgv.Rows[i - 1].Cells["colOffsetNombre"].Value) + Convert.ToInt32(dgv.Rows[i - 1].Cells["colLargoNombre"].Value);
                        // offset del nombre
                        dgv.Rows[i].Cells["colOffsetNombre"].Value = Convert.ToString(acumuladorOffsetNombre);
                        acumuladorOffsetNombre = 0;
                        // Valor del puntero
                        string str = Convert.ToString(dgv.Rows[i - 1].Cells["colPuntero"].Value);
                        puntero = (uint)(Convert.ToUInt32(str, 16) + Convert.ToInt32(dgv.Rows[i - 1].Cells["colLargoNombre"].Value));
                        // Vacío el largo del nombre en hexa
                        largoNombreHexa = 0;
                        //(Convert.ToUInt32(dgv.Rows[i - 1].Cells["colPuntero"].Value.ToString()) + largoNombreHexa);
                        dgv.Rows[i].Cells["colPuntero"].Value = puntero.ToString("X");
                        // Vacío el valor del puntero
                        puntero = 0;
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public bool EscribirDatos(string path, DataGridView gdv,bool eslargo)
        {
            int success = 0;
            int offsetPuntero = 0;
            int offsetNombre = 0;
            byte[] punteroHexa = null;
            byte[] valorNombreHexa = null;
            byte[] valorHexa = {0,0};
            bool result = false;
            int offListado = 0;
            List<byte> byteList = new List<byte>();
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Write))
                {
                    foreach (DataGridViewRow row in gdv.Rows)
                    {
                        // Escribimos el puntero
                        offsetPuntero = Convert.ToInt32(row.Cells["colOffset"].Value);
                        string valorPuntero = Convert.ToString(row.Cells["colPuntero"].Value);
                        punteroHexa = HexStrToByteArray(valorPuntero);
                        Array.Reverse(punteroHexa);
                        fs.Position = offsetPuntero;
                        fs.Write(punteroHexa, 0, punteroHexa.Length);
                        offsetPuntero = 0;
                        punteroHexa = null;
                    }

                }
                // Escribimos los nombres
                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                {
                    foreach (DataGridViewRow row in gdv.Rows)
                    {
                        offsetNombre = Convert.ToInt32(row.Cells["colOffsetNombre"].Value);
                        string valorNombre = Convert.ToString(row.Cells["colValorHexa"].Value);
                        valorNombreHexa = HexStrToByteArray(valorNombre.Trim());
                        byteList.AddRange(valorNombreHexa);
                    }

                    //if (eslargo)
                    //{
                    //    offListado = 300648;
                    //}
                    //else
                    //{
                    //    offListado = 295856;
                    //}
                    //foreach (byte[] bytes in byteList)
                    //{
                    byte[] finalByteArray = byteList.ToArray();
                    fs.Write(finalByteArray, 0, finalByteArray.Length);
                    //}
                }
                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
              }
            return result;
        }
        private byte[] HexStringToByteArray(string hex)
        {
            if (hex.StartsWith("0x"))
            {
                hex = hex.Substring(2);
            }

            int numberChars = hex.Length;
            byte[] bytes = new byte[numberChars / 2];
            for (int i = 0; i < numberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }

            return bytes;
        }
        public static byte[] HexStrToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }
        public void GuardarListado(string path, DataGridView dgv)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    string linea = row.Cells[0].Value + ";" + row.Cells[1].Value + ";" +
                        row.Cells[2].Value + ";" + row.Cells[3].Value + ";" + row.Cells[4].Value + ";" +
                        row.Cells[5].Value + ";" + row.Cells[6].Value;
                    sw.WriteLine(linea);
                }
            }
        }
    }
}
