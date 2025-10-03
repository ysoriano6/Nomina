using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Nomina.Clases;
using OfficeOpenXml;
using System.Data;
using System.Windows.Forms;
using Formatting = Newtonsoft.Json.Formatting;

namespace Nomina
{
    public partial class Form1 : Form
    {
        //string archivoJson = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "informacion.json");
        string archivoJson = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "informacion.json");
        List<string> columnas;
        bool inicializacion = false;
        decimal pagaNormal, pagaOvertime, pagaDoubleTime;

        public Form1()
        {
            InitializeComponent();
            columnas = new List<string>();
            columnas.Add("EE"); columnas.Add("Nombre"); columnas.Add("Apellido"); columnas.Add("Reg hrs"); columnas.Add("Ot hrs"); columnas.Add("Dt hrs");

            string json = File.ReadAllText(archivoJson);
            var registros = JsonConvert.DeserializeObject<BaseDatosJson>(json);

            pagaNormal = Convert.ToDecimal(registros.pagaNormal);
            pagaDoubleTime = Convert.ToDecimal(registros.pagaDoble);
            pagaOvertime = Convert.ToDecimal(registros.pagaOvertime);
            inicializacion = Convert.ToBoolean(registros.guardado);

            tbNormal.Text = pagaNormal.ToString();
            tbDt.Text = pagaDoubleTime.ToString();
            tbOt.Text = pagaOvertime.ToString();
        }


        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void importarExcelToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string archivo = openFileDialog1.FileName;
                CargarExcel(archivo);
            }
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {
            tssHora.Text = DateTime.Now.ToString("hh:mm:ss");
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private void CargarExcel(string path)
        {
            if (inicializacion == true)
            {
                DataTable dt = new DataTable();
                ExcelPackage.License.SetNonCommercialPersonal("Jose Luis Mota Espeleta");

                using (var package = new ExcelPackage(new System.IO.FileInfo(path)))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        MessageBox.Show("El archivo de Excel no contiene hojas de trabajo.");
                        return; //En caso que no haya hojas
                    }
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int cont = 0;
                    // Leer los encabezados de columna
                    foreach (var col in columnas)
                    {
                        cont++;
                        if (cont > 6)
                            break;
                        dt.Columns.Add(col);
                    }

                    // Leer las filas de datos
                    int rowCount = 0;
                    for (int i = 3; i < worksheet.Dimension.End.Row; i++)
                    {
                        if (worksheet.Cells[i, 1].Text == "")
                            break;
                        else
                            rowCount = rowCount + 1;
                    }
                    rowCount = rowCount + 3;
                    for (int i = 3; i < rowCount; i++)
                    {
                        DataRow row = dt.NewRow();
                        for (int j = 1; j < dt.Columns.Count + 1; j++)
                        {
                            if (worksheet.Cells[i, j].Text == "")
                                break;
                            row[j - 1] = worksheet.Cells[i, j].Text;
                            if (j == 2)
                            {
                                string[] partes = SepararNombre(worksheet.Cells[i, j].Text);
                                row[1] = partes[1];
                                row[2] = partes[0];
                                j++;
                            }
                        }
                        dt.Rows.Add(row);
                    }

                }

                // Mostrar los datos en el DataGridView
                dgvDatos.Rows.Clear();
                dgvDatos.Rows.Add(dt.Rows.Count);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j <= 10; j++)
                    {
                        if (j < 6)
                            dgvDatos.Rows[i].Cells[j].Value = dt.Rows[i][j].ToString();
                        else
                        {
                            switch (j)
                            {
                                case 6:
                                    dgvDatos.Rows[i].Cells[6].Value = (Convert.ToDecimal(dgvDatos.Rows[i].Cells[3].Value) * pagaNormal).ToString();
                                    break;
                                case 7:
                                    dgvDatos.Rows[i].Cells[7].Value = (Convert.ToDecimal(dgvDatos.Rows[i].Cells[4].Value) * pagaOvertime).ToString();
                                    break;

                                case 8:
                                    dgvDatos.Rows[i].Cells[8].Value = (Convert.ToDecimal(dgvDatos.Rows[i].Cells[5].Value) * pagaDoubleTime).ToString();
                                    break;

                                case 9:
                                    decimal total = Convert.ToDecimal(dgvDatos.Rows[i].Cells[6].Value) +
                                                    Convert.ToDecimal(dgvDatos.Rows[i].Cells[7].Value) +
                                                    Convert.ToDecimal(dgvDatos.Rows[i].Cells[8].Value);

                                    dgvDatos.Rows[i].Cells[9].Value = total.ToString();
                                    break;
                            }

                        }
                    }
                }
            }
            else MessageBox.Show("Es necesario establecer un salario");
        }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        private string[] SepararNombre(string nombreCompleto)
        {
            string[] partes = nombreCompleto.Split(',');
            if (partes.Length > 2)
            {
                string apellido = partes[0].Trim();
                string nombre = partes[1].Trim();
                nombre = nombre.Trim();
            }
            return partes;
        }
        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Guardar la informacion del salario en un archivo Json
        private void GuardarJson(BaseDatosJson datos)//Guardar
        {
            var Caracteristicas = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                NullValueHandling = NullValueHandling.Ignore,
            };
            String json = JsonConvert.SerializeObject(datos, Caracteristicas);
            File.WriteAllText(archivoJson, json);
        }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
        //Cargar la informacion a un archivo .Json
        private BaseDatosJson CargarDatos()
        {
            var registros = new BaseDatosJson();

            if (tbNormal.Text == "" || txtOt.Text == "" || txtDt.Text == "")
            {
                return registros;
            }
            else
            {
                try
                {
                    registros.pagaNormal = Convert.ToDecimal(tbNormal.Text);
                    registros.pagaDoble = Convert.ToDecimal(tbDt.Text);
                    registros.pagaOvertime = Convert.ToDecimal(tbOt.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Valor no valido" + ex.Message);
                }
                return registros;
            }

        }

        //\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void timer1_Tick(object sender, EventArgs e)
        {

        }
        private void importarExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void establecerToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnValores_Click(object sender, EventArgs e)
        {
            var BaseDatos = CargarDatos();
            GuardarJson(BaseDatos);
        }

        private void borrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvDatos.Rows.Clear();
        }
    }
}
