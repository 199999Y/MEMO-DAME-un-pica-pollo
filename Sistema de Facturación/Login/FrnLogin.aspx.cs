using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Sistema_de_Facturación.Clase;


namespace Sistema_de_Facturación.Login
{
    public partial class FrnLogin : System.Web.UI.Page
    {

        protected global::System.Web.UI.WebControls.TextBox TxtUsuario;
        protected global::System.Web.UI.WebControls.TextBox TxtClave;
        protected global::System.Web.UI.WebControls.Button BtnAceptar;
        protected global::System.Web.UI.WebControls.Label LblMensaje;
        protected global::System.Web.UI.WebControls.Image ImgCerradura;
        protected global::System.Web.UI.Timer Timer1;



        protected void Page_Load(object sender, EventArgs e)
        {
            TxtUsuario.Focus();
        }

        protected void BtnAceptar_Click(object sender, EventArgs e)
        {
            SqlConnection SqlCon = new SqlConnection();

            try
            {
                SqlCon = ConexionDB.getInstancia().CrearConexion();
                SqlParameter param = new SqlParameter("@Usuario", TxtUsuario.Text.Trim());
                SqlParameter param1 = new SqlParameter("@Clave", TxtClave.Text.Trim());
                SqlCommand cmd = new SqlCommand("sp_ChecLogin", SqlCon);
                cmd.Parameters.Add(param);
                cmd.Parameters.Add(param1);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlCon.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Session["Log_Status"] = dr["Log_Status"].ToString();
                    Session["Log_Nombre"] = dr["Log_Nombre"].ToString();
                    Session["Log_Apellido"] = dr["Log_Apellido"].ToString();

                    if (dr["Log_Status"].ToString() == "Activo")
                    {
                        LblMensaje.Text = "Mensaje: Login correcto";

                        TxtUsuario.Enabled = false;
                        TxtClave.Enabled = false;
                        BtnAceptar.Enabled = false;

                        ImgCerradura.ImageUrl = "/Imagenes/CerraduraVered.png";
                        Timer1.Enabled = true;

                    }

                    else
                    {
                        LblMensaje.Text = "Mensaje: Usario Inabilitado";
                        Timer1.Enabled = true;

                    }

                }

                else
                {
                    LblMensaje.Text = "Mensaje: Login Incorrecto";
                }


            }
            catch
            {
                LblMensaje.Text = "Mensaje: No hay conexion con la DB";
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
    }

        protected void Timer1_Tick1(object sender, EventArgs e)
        {
            if(LblMensaje.Text == "Mensaje: Login Correcto")
            {
                Session["Log_Usuario"] = LblMensaje.Text;
                Response.Redirect("/Login/Default.aspx");
            }

            else
            {
                LblMensaje.Text = "Mensaje: ";
            }
   
            Timer1.Enabled = false;

        }
    }
}   