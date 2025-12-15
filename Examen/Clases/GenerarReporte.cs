using CrystalDecisions.CrystalReports.Engine;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Clases
{
    internal class GenerarReporte
    {
        string connectionString = "Host=localhost;Port=5432;Database=examen;Username=manuel;Password=halo";
        public ReportDocument CrearReporte()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    string Query = "Select id,num_control,Nombre,A_Paterno,A_Materno,Carrera from Alumnos";

                    NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(Query, connection);

                    DataSet ds = new DataSet1();
                    dataAdapter.Fill(ds, "Alumnos");

                    ReportDocument reporte = new ReportDocument();

                    reporte.Load(@"C:\Users\Manue\source\repos\Examen\Examen\Reportes\CrystalReport1.rpt");
                    reporte.SetDataSource(ds.Tables["Alumnos"]);
                    return reporte;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al generar el reporte: " + ex.Message);
                }
            }

        }

    }
}
