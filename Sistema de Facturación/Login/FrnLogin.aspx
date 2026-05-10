<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrnLogin.aspx.cs" Inherits="Sistema_de_Facturación.Login.FrnLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Sistema de Facturación</title>

    <link rel ="Shortcut icon" type="Image/x-icon" href="/imagenes/Favicon.png" />

    <style type="text/css">
        body{
            background-image: url('/Imagenes/Fondo1.jpg');
        }

    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Image ID="ImgCajasAlmacen" runat="server" ImageUrl="/Imagenes/CajasAlmacen.png" CssClass="CajasAlmacen" Height="430px" Width="790px" />
             
                <div id="Logo">
                <h1>SISTEMA</h1>
                <h3>DE FACTURACIÓN ELECTRONICA</h3>
                </div>

            <asp:Panel ID="PnlAcceso" runat="server" BorderColor="Black" BorderStyle="Solid" CssClass="PnlAcceso" Height="268px" Width="520px" BackImageUrl="/Imagenes/FondoLogin.png">
                <asp:Panel ID="PnlControl" runat="server" BorderColor="#3399FF" Height="37px" Width="520px">
                    <asp:Label ID="LblControl" runat="server" Text="Control de Acceso" CssClass="LblControl" Font-Bold="True" ForeColor="White" Font-Size="Large"></asp:Label>
                </asp:Panel>


                <asp:Image ID="ImgCerradura" runat="server" CssClass="ImgCerradura" ImageUrl="/Imagenes/CerraduraRoja.png" Height="85px" Width="95px" />
                
                <asp:Label ID="LblUsuario" runat="server" Text="Usuario:" CssClass="LblUsuario" Font-Bold="True" Font-Size="Large" ForeColor="White"></asp:Label>
                <asp:Label ID="LblClave" runat="server" Text="Clave:" CssClass="LblClave" Font-Bold="True" Font-Size="Large" ForeColor="White"></asp:Label>

                <asp:TextBox ID="TxtUsuario" runat="server" AutoCompleteType="Disabled" Font-Size="Large" Font-Bold="True" ToolTip="Introdusca su Usuario" ForeColor="#0066FF" CssClass="TxtUsuario"></asp:TextBox>

                <asp:TextBox ID="TxtClave" runat="server" CssClass="TxtClave" AutoCompleteType="Disabled" Font-Bold="True" Font-Size="Large" ToolTip="Introdusca su Clave" ForeColor="#0066FF" TextMode="Password"></asp:TextBox>
                <asp:Button ID="BtnAceptar" runat="server" Text="Aceptar" CssClass="BtnAceptar" Font-Bold="True" ToolTip="Presione Aceptar la validacion" BorderStyle="Outset" Width="80px" Height="40px" OnClientClick="BtnAceptar_Click" OnClick="BtnAceptar_Click" />


                <asp:Panel ID="PnlMensaje" runat="server" Width="520px" Height="37px" CssClass="PnlMensaje" BorderColor="Black">

                <asp:Label ID="LblMensaje" runat="server" Text="Mensaje:" CssClass="LblMensaje" Font-Bold="True" ForeColor="White"></asp:Label>

                </asp:Panel>

                 
            </asp:Panel>

            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

            <asp:Timer ID="Timer1" runat="server" Interval="5000" Enabled="False" OnTick ="Timer1_Tick1"></asp:Timer>


        </div>
    </form>
</body>
</html>
