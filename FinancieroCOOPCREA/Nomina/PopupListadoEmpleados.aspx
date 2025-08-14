<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupListadoEmpleados.aspx.cs" Inherits="Nomina_PopupListadoEmpleados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mecodigo, me, codigo, texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkayPR').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelPR').click();
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div class="TitlebarLeft">
                        <h2>Listado Empleados</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" CssClass="txt-small">
                                <asp:ListItem Selected="True" Value="APE">Apellido</asp:ListItem>
                                <asp:ListItem Value="COD">Codigo</asp:ListItem>
                                <asp:ListItem Value="CED">Identificacion</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-3">
                            <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblMensaje" runat="server" Font-Size="15px"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" CssClass="tablaFija col-10" Height="300px" ScrollBars="Vertical">
                            <asp:GridView ID="grdEmpleados" Width="100%" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdEmpleados_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="MCLI_APELLIDO_PAT" HeaderText="Apellido Paterno" />
                                    <asp:BoundField DataField="MCLI_APELLIDO_MAT" HeaderText="Apellido Materno" />
                                    <asp:BoundField DataField="MCLI_NOMBRES" HeaderText="Nombre" />
                                    <asp:BoundField DataField="NUMERO_IDENTIFICACION" HeaderText="Num. Identificacion" />
                                    <asp:BoundField DataField="CODIGO_EMPLEADO" HeaderText="Codigo Empleado" />
                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>