<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoEmpleadosACargoPopUp.aspx.cs" Inherits="ListadoEmpleadosACargoPopUp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControlsPopup/OKMessageBoxPopup.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControlsPopup/SINOMessageBoxPopup.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="modal">
                <div class="modal-container" style="width: 600px;">
                    <div class="modal-header">
                        <h3>Listado Empleados a Cargo</h3>
                        <span class="fa fa-times-circle color-desire modal-close txt-big" onclick="cancel();"></span>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Tipo Busqueda"></asp:Label>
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
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                <asp:Label ID="lblMensaje" runat="server" Font-Size="15px"></asp:Label>
                            </div>
                        </div>


                        <asp:Panel ID="Panel1" runat="server" Style="max-height: 300px;" ScrollBars="Vertical" CssClass="tablaFija">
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
