<%@ Page Language="C#" Title="Licitud de Fondos Pendiente" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="LicitudFondosPendientes.aspx.cs" Inherits="Caja_LicitudFondosPendientes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosLicitud();
        }

        function saveScrollPosLicitud() {
            try {
                document.getElementById("<%=scrollPosLicitud.ClientID%>").value = document.getElementById("divScrollLicitud").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosLicitud() {
            try {
                document.getElementById("divScrollLicitud").scrollTop =
                   document.getElementById("<%=scrollPosLicitud.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosLicitud" name="scrollPosLicitud" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <div class="col-10 txt-align-center">
                <asp:Label ID="Label1" runat="server" Text="LICITUD DE FONDOS PENDIENTES" CssClass="txt-big" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                <div class="col-4 caja ">
                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="PERIODO: "></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtPeriodo" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="MES: "></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:DropDownList ID="ddlMes" runat="server">
                                <asp:ListItem Value="01">ENERO</asp:ListItem>
                                <asp:ListItem Value="02">FEBRERO</asp:ListItem>
                                <asp:ListItem Value="03">MARZO</asp:ListItem>
                                <asp:ListItem Value="04">ABRIL</asp:ListItem>
                                <asp:ListItem Value="05">MAYO</asp:ListItem>
                                <asp:ListItem Value="06">JUNIO</asp:ListItem>
                                <asp:ListItem Value="07">JULIO</asp:ListItem>
                                <asp:ListItem Value="08">AGOSTO</asp:ListItem>
                                <asp:ListItem Value="09">SEPTIEMBRE</asp:ListItem>
                                <asp:ListItem Value="10">OCTUBRE</asp:ListItem>
                                <asp:ListItem Value="11">NOVIEMBRE</asp:ListItem>
                                <asp:ListItem Value="12">DICIEMBRE</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnConsultar" OnClientClick="this.disabled = true ; this.value='Consultando...';" UseSubmitBehavior="false" runat="server" Text="CONSULTAR" CssClass="col-10 bg-high-blue" OnClick="btnConsultar_Click"/>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10" style="margin-top:10px">
                <div id="divScrollLicitud" onscroll="saveScrollPosLicitud();" class="tablaFija" style="height: 320px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdLicitud" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdLicitud_RowCommand"
                        EmptyDataText="No existe resgistro de Licitud de Fondos pendientes para el mes y periodo seleccionado...">
                        <Columns>
                            <asp:TemplateField HeaderText="Cod.Prod." Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoproductoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Con." Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodConceptoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COD_CONCEPTO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Descripción" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripcionConceptoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="#Cuenta">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCuentaGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUEN_NUMERO_CUENTA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SOCIO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblSocioGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"SOCIO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Acumulado">
                                <ItemTemplate>
                                    <asp:Label ID="lblTotalAcumuladoGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TOTAL_ACUMULADO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaGRDLICITUD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_TRANSA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Fecha"  Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblchecktransa" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"check_transa")  %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:ButtonField CommandName="licitud" Text="IMPRIMIR LICITUD" />

                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblCuenta" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblProducto" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodSocio" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblSaldoTransa" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblConcepto" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblchecktransa" runat="server" Visible="false"></asp:Label>
                
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
            <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelC" Drag="true" OkControlID="btnOkayC" OnCancelScript="Cancelar1();" OnOkScript="NewExpanseOkay1();"
                PopupControlID="pnlConcep" TargetControlID="LinkButton3">
            </asp:ModalPopupExtender>

            <div id="pnlConcep" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    height="400px" width="1000px" scrolling="auto"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
