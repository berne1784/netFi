<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BuscaCierres.aspx.cs" Inherits="BuscaCierres" UICulture="es" Culture="es-MX" %>



<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>



<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">



<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

     <style type="text/css">


.modalPopup {
	    border: 3px solid Gray;
            background-color:#ffffdd;
	        padding:3px;
	}

.modalPopup {
	background-color:#ffffdd;
	border-width:3px;
	border-style:solid;
	border-color:Gray;
	padding:3px;
	width:250px;
}

.modalPopup p {
    padding: 5px;
}

.modalPopup p {
    padding: 5px;
}

p
{
    margin-bottom: 10px;
    line-height: 1.6em;
}
        .popup_Container {
	        background-color:#fffeb2;
	        border:2px solid #000000;
	        padding: 0px 0px 0px 0px;
        }        
        .popup_Titlebar {
	        background: url(Images/titlebar_bg.jpg);
	        height: 29px;
        }
        .ModalPopupBG
        {
	        background-color: #666699;
	        filter: alpha(opacity=50);
	        opacity: 0.7;
        }
        .TitlebarLeft 
        {
	        float:left;
	        padding-left:5px;
	        padding-top:5px;
	        font-family:Arial, Helvetica, sans-serif;
	        font-weight:bold;
	        font-size:12px;
	        color:#FFFFFF;
        }
        .TitlebarRight 
        {
	        background:url(Images/cross_icon_normal.png);
	        background-position:right;
	        background-repeat:no-repeat;
	        height:15px;
	        width:16px;
	        float:right;
	        cursor:pointer;
	        margin-right:5px;
	        margin-top:5px;
        }    


         .configuracionControles
         {}


         .style4
         {
             width: 183px;
         }
         .style5
         {
             width: 284px;
         }


    </style>

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {            
            window.parent.document.getElementById('Hidden1').value = me;
            window.parent.document.getElementById('btnOkay9').click();
        }
        function cancel9() {
            window.parent.document.getElementById('btnCancel9').click();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server" style="background-color: #C0C0C0">

        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>

    <div class="popup_Titlebar" id="Div2">
                <div class="TitlebarLeft">
                    Busca un Cierre de Caja
                </div>
                <div class="TitlebarRight" onclick="cancel9();">
                </div>
            </div>
    
            
            <table>
                <tr>
                    <td class="style4">
            
                    </td>            
                    <td>
            
                        Usuario Cod:
            
                    </td>            
                    <td>
            
                        
            <asp:TextBox ID="txtUsuarioBus" runat="server" CssClass="configuracionControles"></asp:TextBox>
                    </td>            
                    <td rowspan="4">
            
                    </td>            
                </tr>            
                <tr>
                    <td class="style4">
            
                    </td>            
                    <td>
            
                        Fecha:</td>            
                    <td>

                        <asp:TextBox ID="txtFechaBus" 
                            runat="server"
                            CssClass="configuracionControles"                            
                            AutoPostBack="True"></asp:TextBox>
            
                         
            
                          <asp:CalendarExtender ID="txtFechaBus_CalendarExtender" 
                                runat="server"
                                Enabled="true"
                                Format="dd/MM/yyyy"
                                PopupButtonID="Image5"
                                TargetControlID="txtFechaBus"></asp:CalendarExtender>
                                   
                                    
                        <asp:Image ID="Image5" runat="server" 
                            ImageUrl="~/Images/Calendar_scheduleHS.png" />
            
                    </td>            
                </tr>            
                <tr>
                    <td class="style4">
            
                    </td>            
                    <td>
            
                        Moneda:</td>            
                    <td>
            
                        
            <asp:TextBox ID="txtMoneda0Bus" runat="server" 
                            CssClass="configuracionControles" 
                            ontextchanged="txtMoneda0Bus_TextChanged" Width="50px"></asp:TextBox>

            <asp:DropDownList ID="ddlMonedaBus" runat="server"
                            CssClass="configuracionControles" ontextchanged="ddlMonedaBus_TextChanged"></asp:DropDownList>

                    </td>            
                </tr>            
                <tr>
                                <td class="style4">
            
                    </td>            
                    <td>
            
                        Cod. Secuencia</td>            
                    <td>            
                        <asp:TextBox ID="txtSecuenciaBus" runat="server" CssClass="configuracionControles"></asp:TextBox>            
                    </td>            
                </tr>            
            </table>

            <table>
                <tr>
                    <td class="style5">
            
                       <asp:Label ID="lblBusqueda" runat="server" Text=""></asp:Label>
                                  
                        
                    </td>            
                    <td>
            
                        <input id="btnCancel9" class="botonesFormularios" type="button" 
                            value="Regresar..." style="display:none"/></td>            
                    <td>
            
                    </td>            
                    <td>
            
                            <input id="btnBuscarTRx" runat="server" class="botonesFormularios" type="button" 
                            value="Buscar Trx." OnServerClick="btnBuscarTRx_Click"/>
            
                    </td>            
                </tr>            
            </table>

            <table id="tbBuscaCierres" runat="server" border="1">
            
               <tr>
               <td>
                   <asp:GridView ID="grdBuscaCierres" runat="server" 
                       AutoGenerateColumns="False" onrowcommand="grdBuscaCierres_RowCommand" OnSelectedIndexChanged="grdBuscaCierres_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField HeaderText="Fecha" DataField="FECHA" />
                            <asp:BoundField HeaderText="Codigo Moneda" DataField="CODIGO_MONEDA" />
                            <asp:BoundField HeaderText="Descripcion Moneda" DataField="DESCRIPCION_MONEDA" />
                            <asp:BoundField HeaderText="Codigo usuario" DataField="CODIGO_USUARIO" />
                            <asp:BoundField HeaderText="Nombres" DataField="NOMBRES" />
                            <asp:BoundField DataField="CODIGO_CIERRE" HeaderText="Cod.Cierre" />
                            <asp:BoundField DataField="codigo_movimiento_ot" HeaderText="#trx" />
                            <asp:BoundField DataField="codigo_apertura" HeaderText="#ap" />
                            <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                        </Columns>
                        </asp:GridView>
                </td>
               </tr>
            
            </table>
    </form>
</body>
</html>
