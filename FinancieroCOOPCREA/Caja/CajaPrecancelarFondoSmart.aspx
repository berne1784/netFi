<%@ Page Language="C#" AutoEventWireup="true" Title="Precancelación Fondo Smart" MasterPageFile="~/principal.master" CodeFile="CajaPrecancelarFondoSmart.aspx.cs" Inherits="Caja_CajaPrecancelarFondoSmart" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }

        function cargardatos() {
            __doPostBack("<%= btnDatosSocio.UniqueID %>", "");
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager runat="server"></asp:ScriptManager>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Precancelación Fondo Smart" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label26" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                            <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />
                            <input id="Hiddeni" type="hidden" />
                            <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                            <asp:Button ID="btnDatosSocio" runat="server" Text="Button" Style="display: none" OnClick="btnDatosSocio_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Cédula\RUC:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCedulaRUC" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="100px" Width="100%">
                        <asp:GridView ID="grdContratos" AutoGenerateColumns="false" CssClass="table" Width="100%" 
                            EmptyDataText="No existen datos..." OnRowCommand="grdContratos_RowCommand"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Secuencia">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSecuenciaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_secuencia")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuentaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_numero_cuenta_av")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Plazo Meses">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPazoMesesGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "plazo_meses")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "monto_apertura")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Vencimiento">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaVencimientoGRDCON" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "fecha_vencimiento")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" ItemStyle-Width="100px">
                                    <ItemStyle Width="100px" CssClass="txt-medium" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Motivo"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlMotivo" CssClass="col-7" runat="server">
                                <asp:ListItem Selected="True" Value="1">Por fallecimiento</asp:ListItem>
                                <asp:ListItem>Evento Catastrofico</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-s-between flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Observaciones"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnPrecancelar" CssClass="col-10" runat="server" Text="Precancelar" OnClick="btnPrecancelar_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div style="display:none">
                <asp:Label ID="lblNumeroAhorroSmart" runat="server"></asp:Label>
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
