<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupCredAutorizaSolicitudPrecan.aspx.cs" Inherits="Credito_PopupCredAutorizaSolicitudPrecan" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="../jquery/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelNoti').click();
        }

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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal-container col-5">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>SOLICITUD DE PRECANCELACIONES</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-10 flex flex-just-s-around" style="margin: 5px 0;">
                            <input id="btnCancelPRECANCRED" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                            <input id="btnOkpnlSerie" value="Cancelar" style="display: none" type="button" class="botonesFormularios" />
                        </div>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin: 5px 0;">
                            <div class="col-3">
                                <asp:Label ID="Label19" runat="server" Text="Solicitud" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                <br />
                                <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:Label ID="Label20" runat="server" Text="Credito" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                <br />
                                <asp:Label ID="lblNumeroCreditoSoli" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:Label ID="Label21" runat="server" Text="Estado" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                <br />
                                <asp:Label ID="lblCodigoEstado" Visible="false" runat="server"></asp:Label>
                                <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                        </div>

                        <div id="div1" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin: 5px 0;">
                            <div class="col-2">
                                <asp:Label ID="Label1" runat="server" Text="Estado: "></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:DropDownList ID="ddlEstados" CssClass="col-5" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin: 5px 0;">
                            <div class="col-2">
                                <label class="txt-small">Concepto de Precancelación:</label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCodCeptoPrecancelacion" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                <asp:DropDownList ID="ddlConceptoPrecancelacion" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlConceptoPrecancelacion_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div id="divSubConceptos" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin: 5px 0;">
                            <div class="col-2">
                                <label class="txt-small">Subconceptos:</label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtCodigoSubconceptos" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                                <asp:DropDownList ID="ddlSubConceptos" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlSubConceptos_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div id="divDatosInstituciones" runat="server" class="col-10 caja">
                            <div id="divTipoInstituciones" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label86" runat="server" Text="Tipo Inst. Finan:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodTipInsFinan" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                    <asp:DropDownList ID="ddlTipInsFinan" runat="server" AutoPostBack="True" CssClass="col-5" OnSelectedIndexChanged="ddlTipInsFinan_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div id="div7" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label87" runat="server" Text="Valor:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtValorInstitucion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtValorInstitucion"
                                        FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValorInstitucion">
                                    </asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div id="div6" runat="server" class="col-10 flex flex-wrap flex flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label88" runat="server" Text="Nombre de la Institución:"></asp:Label>
                                </div>
                                <div class="col-6">
                                    <asp:TextBox ID="txtNomBusInsFinanciera" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="btn bg-blue-horizon col-10" OnClick="btnBuscar_Click" Text="Buscar" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <asp:Label ID="lblMensajeInstituciones" Font-Size="14px" runat="server"></asp:Label>
                            </div>

                            <asp:Panel ID="Panel10" runat="server" CssClass="col-10" Style="height: 150px; margin-top: 5px" ScrollBars="Vertical">
                                <asp:GridView ID="grdBusquedaInsituciones"
                                    runat="server"
                                    Width="100%"
                                    AutoGenerateColumns="False"
                                    GridLines="None"
                                    CssClass="table"
                                    Style="border-collapse: inherit;"
                                    HeaderStyle-CssClass="table-header color-white"
                                    OnRowCommand="grdBusquedaInsituciones_RowCommand" EmptyDataText="No Hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cuenta Corriente" HeaderStyle-CssClass="table-header color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCtaCorrienteGRDINS" Text='<%# Eval("CTA_CORRIENTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre Ins.Financiera" HeaderStyle-CssClass="table-header color-white">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMovNumComGRD" Text='<%#Eval("NOMBRE_FINANCIERA") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:ButtonField>

                                    </Columns>
                                    <HeaderStyle CssClass="table-header color-white" />
                                </asp:GridView>
                            </asp:Panel>
                            <div style="display: none">
                                <asp:Label ID="lblCuentaCorrienteIns" runat="server"></asp:Label>
                                <asp:Label ID="lblAccion" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-just-s-around" style="margin: 5px 0;">
                            <label class="txt-small">Observaciones:</label>
                            <asp:TextBox ID="txtObsPrecancelacion" runat="server" Height="50px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                        </div>
                        <div class="col-10" style="margin-top: 5px">
                            <asp:Label ID="lblMensajePrecancelaciones" CssClass="col-10 txt-align-center" Font-Bold="true" runat="server"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-just-center" style="margin: 5px 0;">
                            <asp:Button ID="btnRegistrarPago" runat="server" Text="GUARDAR" OnClientClick="this.disabled = true ; this.value='Registrando...';" UseSubmitBehavior="false" CssClass="botonesGrandesFormularios" OnClick="btnRegistrarPago_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
