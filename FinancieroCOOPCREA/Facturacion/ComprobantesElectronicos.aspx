<%@ Page Title="Comprobantes Electrónicos" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ComprobantesElectronicos.aspx.cs" Inherits="ComprobantesElectronicos" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosDetalle();
        }

        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divScrollDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divScrollDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="col-10 flex flex-wrap flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Comprobantes Electrónicos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-2 caja">
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label4" runat="server" Text="Tipo de Comprobante" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <asp:DropDownList ID="ddlTipoComprob" runat="server" CssClass="col-10">
                            <asp:ListItem Value="1">Todos</asp:ListItem>
                            <asp:ListItem Value="2">Facturas</asp:ListItem>
                            <asp:ListItem Value="3">Notas de Crédito</asp:ListItem>
                            <asp:ListItem Value="4">Retenciones</asp:ListItem>
                            <asp:ListItem Value="5">Liquidacion de Compra</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                        <asp:Label ID="Label5" runat="server" Text="Busquedas" ForeColor="#000066" Font-Bold="true" CssClass="txt-align-center"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-10">
                            <asp:Label ID="Label1FE" runat="server" Text="Fecha de Emisión" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label2DF" runat="server" Text="Desde:"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:TextBox ID="txtFechaDesde" runat="server" CssClass="col-8"></asp:TextBox>
                                <asp:CalendarExtender
                                    ID="txtFechaDesde_CalendarExtender" runat="server" SelectedDate='<%# DateTime.Now %>' Format="dd/MM/yyyy"
                                    PopupButtonID="Image3" TargetControlID="txtFechaDesde" BehaviorID="txtFechaDesde_CalendarExtender" FirstDayOfWeek="Monday">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                            </div>
                        </div>

                        <div class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-10">
                                <asp:Label ID="Label1FH" runat="server" Text="Hasta:"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:TextBox ID="txtfechaHasta" runat="server" CssClass="col-8"></asp:TextBox>
                                <asp:CalendarExtender
                                    ID="txtfechaHasta_CalendarExtender" runat="server" SelectedDate='<%# DateTime.Now %>' Enabled="True" Format="dd/MM/yyyy"
                                    PopupButtonID="Image1" TargetControlID="txtfechaHasta">
                                </asp:CalendarExtender>
                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />

                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-10">
                            <asp:Label ID="Label1ETI" runat="server" Text="Número de Factura" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label1EST" runat="server" Text="Estable."></asp:Label>
                                <br />
                                <asp:TextBox ID="txtEstablecimiento" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ToolTip="Establecimiento"></asp:TextBox>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label2PE" runat="server" Text="P.Emision"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtPuntoEmision" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" AutoPostBack="True" ToolTip="Punto de Emision"></asp:TextBox>
                            </div>

                            <div class="col-6 flex flex-wrap flex-align-content-center flex-align-items-center">
                                <asp:Label ID="Label1SEC" CssClass="col-10 flex flex-just-center" runat="server" Text="Secuencial"></asp:Label>

                                <div class="col-5 flex flex-wrap">
                                    <div class="col-2">
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtSecuencialDesde" placeholder="Desde" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ToolTip="Secuencial"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-5 flex flex-wrap">
                                    <div class="col-2">
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtSecuencialHasta" placeholder="Hasta" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" BorderColor="#FFFF66" Font-Bold="True" ToolTip="Secuencial"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-10">
                                <asp:Label ID="Label1NUMAU" runat="server" Text="Número de Autorización" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:TextBox ID="txtAutorizacion" runat="server" CssClass="col-10 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-10">
                                <asp:Label ID="Label2CR" runat="server" Text="Cédula / Ruc" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-10">
                                <asp:TextBox ID="txtCedulaRuc" runat="server" CssClass="col-5 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-5 caja">
                                <asp:Button ID="cmdLimpiar" runat="server" CssClass="col-10" Text="Nuevo" OnClick="cmdLimpiar_Click" />
                            </div>

                            <div class="col-5 caja">
                                <asp:Button ID="cmdBuscarComp" runat="server" CssClass="col-10" Text="Consultar" OnClick="cmdBuscarComp_Click" />
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:Label ID="lblNumeroDoc" runat="server" Text="Label" Style="display: none"></asp:Label>
                            <asp:Label ID="lblTipoComprobante" runat="server" Text="Label" Style="display: none"></asp:Label>
                            <asp:Label ID="lblNumeroAutorizacion" runat="server" Text="Label" Style="display: none"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="col-8 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-1">
                            <asp:Label ID="lblRazonSocial" runat="server" Text="Razon Social : " Visible="False"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="col-9" Enabled="False" Visible="False"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="lblEmail" runat="server" Text="Email : " Visible="False"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="col-9" Visible="False"></asp:TextBox>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="cmbEnvia" runat="server" CssClass="col-10" OnClick="cmbEnvia_Click" Text="Enviar" Visible="False" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 350px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDetalleFact" runat="server" Width="100%" ToolTip="Detalle de Items" CssClass="table"
                                EmptyDataText="No hay datos para esta consulta.." HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                OnRowCommand="grdDetalleFact_RowCommand" OnRowDataBound="grdDetalleFact_RowDataBound" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:TemplateField HeaderText="FECHA DE EMISIÓN">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtFechaEmision" Text='<%# Bind("fecha_emision") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaEmision" Text='<%# Bind("fecha_emision") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="COMPROBANTE">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtComprobante" Text='<%# Bind("Comprobante") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblComprobante" Text='<%# Bind("Comprobante") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="NÚMERO">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtNumero" Text='<%# Bind("numero") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumero" Text='<%# Bind("numero") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="RAZÓN SOCIAL">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtRazonSocial" Text='<%# Bind("razon_social") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblRazonSocial" Text='<%# Bind("razon_social") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ESTADO">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtEstado" Text='<%# Bind("estado") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstado" Text='<%# Bind("estado") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="AUTORIZACIÓN">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtAutorizacion" Text='<%# Bind("autorizacion") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblAutorizacion" Text='<%# Bind("autorizacion") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField CommandName="Descargar" Text="Descargar" />
                                    <asp:ButtonField CommandName="EnviaEmail" Text="Envia e-mail" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
</asp:Content>

