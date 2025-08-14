<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupCajaChica.aspx.cs" Inherits="Compras_PopupCajaChica" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCodCC').value = codigo;
            window.parent.document.getElementById('btnOkayCC').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelCC').click();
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

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCajaChica();
        }

        //************************************************************************************
        function saveScrollPosCajaChica() {
            try {
                document.getElementById("<%=scrollPosCajaChica.ClientID%>").value = document.getElementById("divCajaChica").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCajaChica() {
            try {
                document.getElementById("divCajaChica").scrollTop = document.getElementById("<%=scrollPosCajaChica.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosCajaChica" name="scrollPosCajaChica" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal-container col-5">
                <div class="modal-header">
                    <div>
                        <h2>Datos Caja Chica</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10">
                        <div id="divCajaChica" onscroll="saveScrollPosCajaChica();" class="col-10 tablaFija" style="overflow-y: scroll; height: 120px">
                            <asp:GridView ID="grdCajaChica" Width="100%" CssClass="table" AutoGenerateColumns="false"
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdCajaChica_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Empresa" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpresaGRDCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Sucursal" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSucursalGRDCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Agencia" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoAgenciaGRDCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_AGENCIA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Caja" Visible="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoCajaGRDCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAJA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Estado" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstadoGRDCAJACHICA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-Width="100px">
                                        <ItemStyle Width="100px" CssClass="txt-medium" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div style="display:none">
                        <asp:Label ID="lblCodigoSucursal" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoAgencia" runat="server"></asp:Label>
                        <asp:Label ID="lblCodigoCajaChica" runat="server"></asp:Label>
                        <asp:Label ID="lblNumeroCompra" runat="server"></asp:Label>
                        <asp:Label ID="lblTotalCompras" runat="server"></asp:Label>
                        <asp:Label ID="lblTipo" runat="server"></asp:Label>
                        <asp:Label ID="lblAsientoContable" runat="server"></asp:Label>
                        <asp:Label ID="lblPeriodoContable" runat="server"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top:10px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="50px"  runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top:10px">
                        <div class="col-2">
                            <asp:Button ID="btnAsignar" CssClass="col-10" runat="server" Text="Asignar" OnClick="btnAsignar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
