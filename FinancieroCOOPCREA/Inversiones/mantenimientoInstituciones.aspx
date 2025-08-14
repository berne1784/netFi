<%@ Page Language="C#" Title="Configuración Contable" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="mantenimientoInstituciones.aspx.cs" Inherits="Inversion_Mantenimiento_Inversiones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function Cancelari() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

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
            setScrollPosInstituciones();
        }

        function saveScrollPosInstituciones() {
            try {
                document.getElementById("<%=scrollPosInstituciones.ClientID%>").value = document.getElementById("divScrollInstituciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosInstituciones() {
            try {
                document.getElementById("divScrollInstituciones").scrollTop = document.getElementById("<%=scrollPosInstituciones.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

    </script>
    <input type="hidden" id="scrollPosInstituciones" name="scrollPosInstituciones" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 caja flex flex-just-center">
                <asp:Label ID="Label15" runat="server" Text="Configuración Contable" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                    <div class="col-10">
                        <asp:Label ID="elmensaje" runat="server" CssClass="auto-style56" Font-Bold="True" Font-Size="Small"></asp:Label>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblActivaElimina" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCodInst" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>

                <div class="col-9 caja">
                    <asp:TabContainer ID="TabContainer1" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="400px"
                        Width="100%" CssClass="tabs flex flex-wrap col-10">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INSTITUCIONES">
                            <ContentTemplate>
                                <div class="col-10">
                                    <div id="divScrollInstituciones" onscroll="saveScrollPosInstituciones();" class="tablaFija" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdInstituciones" runat="server" CssClass="table" Width="100%"
                                            HeaderStyle-CssClass="table tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos..." AutoGenerateColumns="False" OnRowCommand="grdInstituciones_RowCommand">
                                            <Columns>
                                                <asp:BoundField HeaderText="Cod. Institucion" DataField="INS_CODIGO" />
                                                <asp:BoundField HeaderText="CI/RUC" DataField="INS_RUC" />
                                                <asp:BoundField HeaderText="Nombre Inst" DataField="INS_NOMBRE" />
                                                <asp:BoundField DataField="INS_CIUDAD" HeaderText="Ciudad" />
                                                <asp:BoundField HeaderText="Representante" DataField="INS_REPRESENTE" />
                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CUENTAS DE ORIGEN">
                            <ContentTemplate>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-7">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-s-between">
                                            <div class="col-3">
                                                <asp:Label ID="Label2" runat="server" Text="Código "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodCtaOrg" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlCtaOrg" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlCtaOrg_SelectedIndexChanged">
                                                    <asp:ListItem Value="A">Ahorros</asp:ListItem>
                                                    <asp:ListItem Value="C">Corriente</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>

                                            <div class="col-1">
                                                <asp:Label ID="Label3" runat="server" Text="Cuenta "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCta" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>

                                            <div class="col-2">
                                                <asp:Label ID="Label1" runat="server" Text="CC Orig/Dest: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtOrgDes" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlCCOrDes" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlCCOrDes_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnAgregarCtaOrigen" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregarCtaOrigen_Click" />
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Width="100%" Height="200px">
                                                <asp:GridView ID="grdOrigen" runat="server" CssClass="table" HeaderStyle-CssClass="table tableHeader color-white bg-high-blue"
                                                    EmptyDataText="No hay Datos..." Width="100%" AutoGenerateColumns="False" OnRowCommand="grdOrigen_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Codigo" DataField="INS_CODIGO" />
                                                        <asp:BoundField HeaderText="Tipo" DataField="INS_TIPOCUENTA" />
                                                        <asp:BoundField HeaderText="Cuenta" DataField="INS_CUENTA" />
                                                        <asp:BoundField DataField="INCU_CCORIGEN" HeaderText="CC Origen/Destino" />
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="60px" ForeColor="#CC0000" CssClass="decor" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="CC INTERES / PROV. INTERES">
                            <ContentTemplate>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-7">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-s-between">
                                            <div class="col-3">
                                                <asp:Label ID="Label5" runat="server" Text="Cod Categoria: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodProvInt" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlProvInt" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlProvInt_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label6" runat="server" Text="Tipo: "></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlTipo" runat="server" AutoPostBack="True" CssClass="col-9">
                                                    <asp:ListItem Value="1">Interes</asp:ListItem>
                                                    <asp:ListItem Value="2">Prov de Int</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label7" runat="server" Text="Cta Contable: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="TxtCtaContable" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlCtaContProvInt" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlCtaContProvInt_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-2 caja">
                                                <asp:Button ID="btnAgregarIntProvInt" runat="server" CssClass="col-10" Text="Agregar" OnClick="btnAgregarIntProvInt_Click" />
                                            </div>
                                        </div>

                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Width="100%" Height="200px">
                                                <asp:GridView ID="grdInteres" runat="server" CssClass="table" HeaderStyle-CssClass="table tableHeader color-white bg-high-blue"
                                                    Width="100%" EmptyDataText="No hay Datos..." AutoGenerateColumns="False" OnRowCommand="grdInteres_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Cod Inversion" DataField="CI_CODIGO" />
                                                        <asp:BoundField HeaderText="Cat Inversion" DataField="CI_DESCRIPCION" />
                                                        <asp:BoundField HeaderText="Tipo" DataField="INCI_TIPO" />
                                                        <asp:BoundField DataField="INCI_CC" HeaderText="Cta Contable" />
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="60px" ForeColor="#CC0000" CssClass="decor" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="CUENTAS PARA MADURACIÓN">
                            <ContentTemplate>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-10">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-s-between">
                                            <div class="col-2">
                                                <asp:Label ID="Label9" runat="server" Text="Cat Inversion: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodCatInv" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlCatInversion" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlCatInversion_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label10" runat="server" Text="Dias Ini:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtDiasIni" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label11" runat="server" Text="Dias Fin:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtDiasFin" runat="server" CssClass="col-9"></asp:TextBox>
                                            </div>
                                            <div class="col-1">
                                                <asp:Label ID="Label13" runat="server" Text="CC Coloca:"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="TxtCCcoloca" runat="server" CssClass="col-9" Enabled="False"></asp:TextBox>
                                            </div>
                                            <div class="col-2">
                                                <asp:Label ID="Label14" runat="server" Text="CC Coloca Desc:"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlCCDescrip" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="ddlCCDescrip_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-1 caja">
                                                <asp:Button ID="btnCtaMaduracion" CssClass="col-10" runat="server" Text="Agregar" OnClick="btnCtaMaduracion_Click" />
                                            </div>
                                        </div>


                                        <div class="col-10" style="margin-top: 5px">
                                            <asp:Panel ID="Panel3" runat="server" ScrollBars="Vertical" Height="200px">
                                                <asp:GridView ID="grdCuentas" runat="server" CssClass="table" HeaderStyle-CssClass="table tableHeader color-white bg-high-blue"
                                                    Width="100%" EmptyDataText="No hay Datos..." AutoGenerateColumns="False" OnRowCommand="grdCuentas_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Cod Categoria" DataField="CI_CODIGO" />
                                                        <asp:BoundField HeaderText="Categoria Inversion" DataField="CI_DESCRIPCION" />
                                                        <asp:BoundField HeaderText="D Ini" DataField="INCU_DIASINI" />
                                                        <asp:BoundField DataField="INCU_DIASFIN" HeaderText="D Fin" />
                                                        <asp:BoundField HeaderText="CC Coloca" DataField="INCU_CCCOLOCA" />
                                                        <asp:BoundField HeaderText="CC Coloca Des" DataField="INCU_CCCOLOCA_DESC" />
                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <ItemStyle Width="60px" ForeColor="#CC0000" CssClass="decor" />
                                                        </asp:ButtonField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>
                    </asp:TabContainer>
                </div>

            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
            <asp:Button ID="Buttoncalificacion" runat="server" Text="Button" OnClick="Buttoncalificacion_Click" Style="display: none" />
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="Buttoni">
            </asp:ModalPopupExtender>

            <div id="Panel1t" style="display: none;">
                <iframe id="Iframe2" frameborder="0"
                    src="Inversioncalificacionpopup.aspx?"
                    height="400px"
                    width="700px"
                    scrolling="auto"></iframe>

            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="height: 500px; width: 900px;" scrolling="auto"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

