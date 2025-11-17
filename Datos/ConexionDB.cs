using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conexion_a_una_base_de_datos.Datos
{
    public class ConexionDB
    {

        // Atributos de la clase ConexionDB
        private string BaseDeDatos;
        private string Servidor;
        private string Puerto;
        private string Usuario;
        private string Clave;
        private static ConexionDB Con = null;


        //constructor 

        public ConexionDB()
        {
            this.BaseDeDatos = "ejercicioPascual_db";
            this.Servidor = "localhost";
            this.Puerto = "5432";
            this.Usuario = "postgres";
            this.Clave = "Misi1012";
        }

        //metodos

        public NpgsqlConnection CrearConexion()
        {
            NpgsqlConnection Cadena = new NpgsqlConnection();
            try
            {
                Cadena.ConnectionString = $"Server={this.Servidor};Port={this.Puerto};Database={this.BaseDeDatos};User Id={this.Usuario};Password={this.Clave};";

            }
            catch (Exception ex)
            {
                Cadena = null;
                throw ex;
                MessageBox.Show("Error al crear la cadena de conexion: " + ex.Message);

            }
            return Cadena;
        }
        public static ConexionDB getInstancia ()
        {
            if (Con == null)
            {
                Con = new ConexionDB();
            }
            return Con;
        }
    }
}
