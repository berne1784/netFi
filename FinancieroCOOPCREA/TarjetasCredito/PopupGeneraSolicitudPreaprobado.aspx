<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="PopupGeneraSolicitudPreaprobado.aspx.cs" Inherits="GeneraSolicitudPreaprobado" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">

        function CargarDatos() {
           <%-- __doPostBack("<%= Button1.UniqueID %>", "");--%>
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelC').click();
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
        function ValidaCupoM() {
            __doPostBack("<%= btnValidaCupoM.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox2" runat="server" />

            <div class="modal-container col-5">
                <div class="modal-header" style="text-align: center">
                    <div class="TitlebarLeft" style="text-align: center">
                        <h4>Datos Solicitud Tarjeta de Crédito</h4>
                    </div>
                    <div class="TitlebarRight" onclick="cancelB();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-container" style="padding: 2%;">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label66" runat="server" Text="Nombre del plástico:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlNombrePlastico" CssClass="col-9" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                        <div class="col-2">
                            <asp:Label ID="Label42" runat="server" Text="Cupo Preaprobado:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtCupoPreM" Enabled="false" CssClass="col-5 txt-align-right" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Cupo solicitado:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtcupoSoliM" CssClass="col-5 txt-align-right" OnBlur="ValidaCupoM();" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtcupoSoliM"
                                FilterType="Custom, Numbers" runat="server">
                            </asp:FilteredTextBoxExtender>
                            <asp:Button ID="btnValidaCupoM" OnClick="btnValidaCupoM_Click" Style="display: none" runat="server" Text="Button" />
                        </div>
                    </div>



                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Ciudad entrega:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlCiudades" AutoPostBack="true" Enabled="true" OnSelectedIndexChanged="ddlCiudad_SelectedIndexChanged" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;">
                        <asp:Label ID="Label16" runat="server" Text="Lugar de entrega"></asp:Label>
                        <br />
                        <div style="display: none">
                            <asp:Label ID="lblLugarEntrega" runat="server"></asp:Label>
                            <asp:Label ID="lblDireccion" runat="server"></asp:Label>
                            <asp:Label ID="lblNomAgencia" runat="server"></asp:Label>
                            <asp:Label ID="lblCodDireccion" runat="server"></asp:Label>
                        </div>
                        <asp:Panel ID="Panel2" runat="server" CssClass="col-10" ScrollBars="Vertical" Height="100px">
                            <asp:GridView ID="grdLugarEntrega" Width="100%" runat="server" AutoGenerateColumns="false" CssClass="table" OnRowCommand="grdLugarEntrega_RowCommand"
                                HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro." OnRowDataBound="grdLugarEntrega_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Lugar entrega">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLugarEntregaGRDLUGENT" Text='<%# Bind ("LUGAR_ENTREGA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Dirección">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlDireccionSucursal" AutoPostBack="true" Enabled="false" OnSelectedIndexChanged="ddlDireccionSucursal_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                            <asp:Label ID="lblDireccionGRDLUGENT" Text='<%# Bind ("direccion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código dirección" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDLUGENT" Text='<%# Bind ("codigo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
                <div class="modal-footer" style="text-align: center">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGenerarSolicitud_Click" OnClientClick="this.disabled = true; this.value='Procesando...';" UseSubmitBehavior="False" CssClass="bg-high-blue" />
                </div>
                <div style="display: none">
                    <input id="btnOkpnlGestionTC" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                    <input id="btnCancelpnlGestionTC" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                    <asp:Label ID="lblCodigoSocio" runat="server"></asp:Label>
                    <asp:Label ID="lblCupoPreaprobado" runat="server"></asp:Label>
                    <asp:Label ID="lblIdSolicitud" runat="server"></asp:Label>
                    <asp:Label ID="lblSucursalSocio" runat="server"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
