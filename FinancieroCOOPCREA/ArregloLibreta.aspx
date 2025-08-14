<%@ Page Language="C#" Title="Arreglo de Libretas" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="ArregloLibreta.aspx.cs" Inherits="ArregloLibreta" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script language="javascript" type="text/javascript">

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%=txtNumCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= btnBuscar.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtNumCuenta.ClientID %>').value = "";
        }

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumLibreta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtNumLibreta.ClientID %>').value = "";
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
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label6" runat="server" Text="Arreglo de Libretas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código Producto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodProducto" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                            <asp:DropDownList ID="ddlProductos" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlProductos_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Número de Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumCuenta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtNumCuenta_TextChanged"></asp:TextBox>
                            <asp:TextBox ID="txtNomSocio" runat="server" CssClass="col-6"></asp:TextBox>
                            <asp:Button ID="btnBuscar" runat="server" Text="Button" Style="display: none" OnClick="btnBuscar_Click" />
                            <asp:Button ID="btnBuscaCuentas" runat="server" Text="..." />

                            <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server" BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="True" DynamicServicePath="" Enabled="True" OkControlID="btnOkay" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();" PopupControlID="Div1" TargetControlID="btnBuscaCuentas">
                            </asp:ModalPopupExtender>

                            <div class="popup_Buttons" style="display: none">
                                <input id="btnOkay_1" value="Done" type="button" />
                                <input id="btnCancel_1" value="Cancel" type="button" />
                                <input id="btnCancel" value="Cancel" type="button" />
                                <input id="btnOkay" value="Cancel" type="button" />
                            </div>

                            <div id="Div1" style="display: none;">

                                <iframe id="Iframe4"
                                    frameborder="0"
                                    src="ListadoSocioPopup.aspx?tipo=0&producto=<%= txtCodProducto.Text %>&moneda=1&tipopersona=1"
                                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

                            </div>
                            <input id="Hidden1" type="hidden" />
                            <input id="Nombre" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="# de Libreta : "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumLibreta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtNumLibreta_TextChanged"></asp:TextBox>
                            <asp:Button ID="btnCargarLibretas" runat="server" CssClass="botonesAbrePopUp" Text="..." OnClick="btnCargarLibretas_Click" />
                            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
                            <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton4"
                                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                                PopupControlID="pnlCargarCuentas" runat="server">
                            </asp:ModalPopupExtender>
                            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnArreglar" runat="server" Text="Arreglar" CssClass="col-10" OnClick="btnArreglar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Auto" CssClass="tablaFija" Height="450px">
                        <asp:GridView ID="grdLibreta" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField HeaderText="Fecha Trans">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_TRANSA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Transacción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTransaccionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ABREVIADO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Efectivo I">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEfectivoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "EFECTIVO_INGRESO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cheques I">
                                    <ItemTemplate>
                                        <asp:Label ID="lblChequeIGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CHEQUE_INGRESO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Efectivo E">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEfectivoEGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "EFECTIVO_EGRESO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cheques E">
                                    <ItemTemplate>
                                        <asp:Label ID="lblChequesEGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CHEQUE_EGRESO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TOTAL")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Saldo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSaldoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SALDO")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Libreta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLibretaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_LIBRETA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="NL">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumMoviLineaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MOVI_NUM_LINEA")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>

            <asp:Panel ID="pnlCargarCuentas" runat="server" CssClass="modal">
                <div id="Div2" style="" class="modal-container col-3">
                    <div class="modal-header" id="Div3">
                        <div class="TitlebarLeft">
                            <h2>Número de Libretas</h2>
                        </div>
                    </div>

                    <div class="modal-content">
                        <asp:GridView ID="grdNumLibretas"
                            runat="server"
                            Width="100%"
                            AutoGenerateColumns="False"
                            CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdNumLibretas_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Datos" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumLibreta" Text='<%# Eval("CUEN_NUMERO_LIBRETA") %>' Visible="false" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CUEN_NUMERO_LIBRETA" HeaderText="Num.Libreta" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>

                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <div class="col-3 caja">
                                <input id="btnOkpnlBuscar" value="Cancelar" type="button" class="col-10 bg-high-blue" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
