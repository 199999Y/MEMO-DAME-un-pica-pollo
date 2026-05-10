using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient; 

namespace Sistema_de_Facturación.Clase 
{
    public class ConexionDB
    {
        private string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private bool seguridad;
        private static ConexionDB Con = null;

        private ConexionDB()
        {
            this.Base = "Facturacion";
            this.Servidor = "DESKTOP-IT9OLPN\\MSSQLSERVER01";
            this.Usuario = "";
            this.Clave = "";
            this.seguridad = true;
        }

       
        public static ConexionDB getInstancia()
        {
            if (Con == null)
            {
                Con = new ConexionDB();
            }
            return Con;
        }

        public SqlConnection CrearConexion()
        {
            SqlConnection Cadena = new SqlConnection();
            try
            {
                Cadena.ConnectionString = "Server=" + this.Servidor + "; Database=" + this.Base + ";";
                if (this.seguridad)
                {
                    Cadena.ConnectionString += "Integrated Security=SSPI";
                }
                else
                {
                    Cadena.ConnectionString += "User Id=" + this.Usuario + "; Password=" + this.Clave;
                }
            }
            catch (Exception ex)
            {
                Cadena = null;
                throw ex;
            }
            return Cadena;
        }
    }
}