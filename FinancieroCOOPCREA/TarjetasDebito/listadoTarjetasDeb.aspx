<%@ Page Language="C#" AutoEventWireup="true" CodeFile="listadoTarjetasDeb.aspx.cs" Inherits="TarjetasDebito_listadoTarjetasDeb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    
    <link href="../Styles/font.css" rel="stylesheet" />
    <link href="../Styles/superb.css" rel="stylesheet" />

    <style>
        .sizeMod a {
            font-size: 13px;
        }
    </style>

    <script language="javascript" type="text/javascript">


        function mostrarMensaje(me) {
            window.parent.document.getElementById('hidCodigoCredito').value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }
	</script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="modal">
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="modal-container" style="width: 750px;">
                        <div class="modal-header" id="PopupHeader">
                            <h3>Buscar Socios Tarjetas Debito</h3>
                            <span class="modal-close fa fa-times-circle color-desire" onclick="cancel();"></span>
                        </div>
                        <div class="modal-content">
                            <div class="col-10 flex flex-align-items-center" style="margin-bottom: 15px;">
                                <div style="margin-right: 10px;">
                                    <asp:RadioButton ID="rbNombre" runat="server" Checked="True" Text="Por Nombre " AutoPostBack="True" OnCheckedChanged="rbNombre_CheckedChanged" />
                                    <br />
                                    <asp:RadioButton ID="rbCedula" runat="server" Text="Por Cédula" AutoPostBack="True" OnCheckedChanged="rbCedula_CheckedChanged" />
                                    <br />
                                    <asp:RadioButton ID="rbCodigo" runat="server" Text="Por Código" AutoPostBack="True" OnCheckedChanged="rbCodigo_CheckedChanged" />
                                </div>

                                <asp:TextBox ID="txtFiltro" runat="server" Width="200px" style="margin-right: 10px;"></asp:TextBox>

                                <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" OnClick="btnBuscar_Click" style="margin-right: 10px;" />

                                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                            </div>

                            <div class="col-10 scroll-y" style="max-height: 450px;">
                                <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnRowCommand="grdCreditos_RowCommand" EmptyDataText="No Existen registros de tarjetas para su busqueda...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="# Tarjeta">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumTarjeta" Text='<%# Eval("TARJETAFORMATEADA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="CODIGO_SOCIO" HeaderText="Codigo Socio" />
                                        <asp:BoundField DataField="MCLI_NUMERO_ID" HeaderText="Cédula" />
                                        <asp:BoundField DataField="NOMBRE" HeaderText="Socio" />
                                        <asp:BoundField DataField="NOMBRETARJETA" HeaderText="Nombre Tarjeta" />
                                        <asp:BoundField DataField="FECHAENTREGA" HeaderText="F.Entrega" />
                                        <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-CssClass="sizeMod" />
                                    </Columns>
                                    <HeaderStyle CssClass="table-header color-white bg-blue-horizon" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>