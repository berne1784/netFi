<%@ Page Language="C#" Title="Castigo de Cartera" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="CastigoCartera.aspx.cs" Inherits="Credito_CastigoCartera" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {

            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelar() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = "";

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

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }

        }

        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Castigo de Cartera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div class="col-1">
                    <asp:Label ID="lblEtiqueta" runat="server" Text="Socio : "></asp:Label>
                </div>
                <div class="col-3">
                    <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCliente_TextChanged" OnBlur="CargarDatos()" onClick="limpiar()"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="txtNumeroCuenta_FilteredTextBoxExtender" FilterType="Numbers"
                        runat="server" TargetControlID="txtNumeroCuenta">
                    </asp:FilteredTextBoxExtender>

                    <asp:TextBox ID="txtCliente" runat="server" CssClass="col-6" ForeColor="#0000CC"></asp:TextBox>

                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." OnClick="btnBuscaSocio_Click" />
                    <asp:LinkButton ID="lnkSocio" runat="server" Style="display: none">.....</asp:LinkButton>

                    <asp:ModalPopupExtender ID="lnkSocio0_ModalPopupExtender"
                        runat="server"
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel"
                        OkControlID="btnOkay"
                        TargetControlID="lnkSocio"
                        PopupControlID="Panel1"
                        Drag="true"
                        OnCancelScript="Cancelar();"
                        OnOkScript="NewExpanseOkay();">
                    </asp:ModalPopupExtender>

                    <input id="Hidden1" type="hidden" />
                </div>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div id="divScroll" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                    <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" Width="100%"
                        CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        OnRowCommand="grdCreditos_RowCommand" CellPadding="4" ForeColor="#333333"
                        GridLines="None" EmptyDataText="No hay créditos registrados para esta cuenta...">
                        <Columns>
                            <asp:BoundField HeaderText="Tip.Soc" DataField="CODIGO_TIPO_CLI" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Socio" DataField="DESCRIPCION_TIPO_SOCIO" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Cod.Prod" DataField="CODIGO_PRODUCTO" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Prod" DataField="DESCRIPCION_PRODUCTO" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Cod.Moned" DataField="CODIGO_MONEDA" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Moneda" DataField="DESCRIPCION_MONEDA" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Num.Cred" DataField="NUMERO_CREDITO" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Cant.Sol" DataField="CANT_SOLI" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Fecha" DataField="FECHA_CREDITO" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Cuenta#" DataField="CUEN_NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Notif" DataField="NOTIFICACIONES" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="C. Judi" DataField="COSTO_JUDICIAL" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="P x Mora" DataField="GESTION_COBRO" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Est.Cred" DataField="ESTADO_CRED" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:ButtonField CommandName="selecc" Text="Seleccionar" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>



            <div class="col-10 flex flex-just-center">
                <div class="col-3 caja">

                    <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" OnClick="btnGuardar_Click" Text="GUARDAR" />

                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="Label1" runat="server"></asp:Label>
                <asp:Label ID="lblNumCred" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="Label3" runat="server"></asp:Label>
                <asp:Label ID="Label4" runat="server"></asp:Label>
                <asp:Label ID="lblN" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblNumCuentaPC" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblFechaCon" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="Label5" runat="server"></asp:Label>
                <asp:CheckBox ID="Chkcancelados" runat="server" Text="Incluir Cancelados"
                    AutoPostBack="True" OnCheckedChanged="Chkcancelados_CheckedChanged" Visible="False"></asp:CheckBox>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel4" value="Done" type="button" />
                <input id="btnCancel5" value="Done" type="button" />
            </div>


            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=1&tipopersona=0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
