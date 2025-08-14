<%@ Page Language="C#" Title="Restricción de Acreditaciones" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="LARestriccionAcredSocios.aspx.cs" Inherits="LavadoActivos_LARestriccionAcredSocios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function Cancelari() {
        }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }

        function DatosSocio() {
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Restricción de Acreditaciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Datos Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium flex-just-center"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Codigo Resticción: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodRestriccion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Socio: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" CssClass="col-2" OnBlur="DatosSocio();" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                            <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-7" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnDatosSocio" runat="server" Text="Button" OnClick="btnDatosSocio_Click" Style="display: none" />
                            <div class="popup_Buttons" style="display: none">
                                <input id="btnCanceli" value="Cancel" type="button" />
                                <input id="btnOkayi" value="Cancel" type="button" />
                            </div>

                            <asp:ModalPopupExtender ID="btnBuscarSocio_ModalPopupExtender" runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>

                            <input id="Hiddeni" type="hidden" />

                            <div id="Div1" style="display: none;">
                                <iframe id="Iframe4" frameborder="0" src="../ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Indentificación: "></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtIdentificacion" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Agencia Apertura: "></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtAgenciaApertura" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Acta Nro.:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtActaNumero" CssClass="col-5" runat="server"></asp:TextBox>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Fecha"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtFechaActa" runat="server" CssClass="col-5" Enabled="false"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Resolución: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtResolucion" TextMode="MultiLine" CssClass="col-10" MaxLength="300" Height="50px" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Monto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMonto" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Cupo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlCupo" runat="server">
                                <asp:ListItem Selected="True" Value="ME">Mensual</asp:ListItem>
                                <asp:ListItem Value="AN">Anual</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label12" runat="server" Text="Lista Socio Restricciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium flex-just-center"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                            <br />
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>

                        <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="25" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Busar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="400px">
                            <asp:GridView ID="grdSocioRestricciones" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No existe registros." OnRowCommand="grdSocioRestricciones_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Restric.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoRestricGRD" Text='<%# Eval("codigo_restric_acred") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPersonaGRD" Text='<%# Eval("codigo_persona") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombrePersonaGRD" Text='<%# Eval("nombre_socio") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIdentificacionGRD" Text='<%# Eval("numero_identificacion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sucursal">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSucursalGRD" Text='<%# Eval("descripcion_sucursal") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Acta Número">
                                        <ItemTemplate>
                                            <asp:Label ID="lblActaNumeroGRD" Text='<%# Eval("acta_numero") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Acta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaActaGRD" Text='<%# Convert.ToDateTime(Eval("fecha_acta")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Resolución">
                                        <ItemTemplate>
                                            <asp:Label ID="lblResolucionGRD" Text='<%# Eval("resolucion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Monto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMontoGRD" Text='<%# Eval("monto") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo Cupo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoCupoGRD" Visible="false" Text='<%# Eval("tipo_cupo") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblDescripTipoCupoGRD" Text='<%# Eval("descrip_cupo") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
