<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListadoGuiaDeposito.aspx.cs" Inherits="ListadoSocio" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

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
	        background-color:#99A9B3;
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


    </style>

     <script language="javascript" type="text/javascript">
            function mostrarMensaje(me) {
                window.returnValue = me;
                window.close();
            }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div style="height: 270px">
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>

                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>
                            <asp:CalendarExtender ID="txtFechaInicial_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3" TargetControlID="txtFiltro"></asp:CalendarExtender>
                            
                            <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />



                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;



                            <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Buscar" />
                            <asp:GridView ID="GridView1" 
                                runat="server" 
                                AutoGenerateColumns="False"
                                GridLines="None"
                                CssClass="grids" 
                                onrowcommand="GridView1_RowCommand">
                                <RowStyle CssClass="fila" />
                                <AlternatingRowStyle CssClass="filaAlterna"/>
                                <Columns>
                                    <asp:TemplateField HeaderText="Cuenta">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumCuenta" runat="server" ReadOnly=true 
                                                Text=<%# Eval("cuen_numero_cuenta") %> Height="25px" Width="87px"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="nombres" HeaderText="Nombre" />
                                    <asp:BoundField DataField="codigo_socio" HeaderText="Codigo Socio" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                                <FooterStyle CssClass="pieTabla"/>
                                <HeaderStyle CssClass="cabeceraTabla"/>
                                <PagerStyle CssClass="paginadorTabla" />
                                <SelectedRowStyle CssClass="filaSeleccionada" />
                                <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />

                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
            
    </form>
</body>
</html>
