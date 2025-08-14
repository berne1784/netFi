<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="mantenimientoProveedores.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function Cancelar() {
            document.getElementById('<%=txtLugarSoli2.ClientID %>').value = "";

        }

        function NewExpanseOkay() {

            document.getElementById('<%=txtLugarSoli2.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function NewExpanseOkay1() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= txtNumeroCuenta.UniqueID %>", "");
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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div style="display: none" class="col-10">
                    <asp:CheckBox ID="chkFiltroXML" runat="server" AutoPostBack="True" OnCheckedChanged="chkFiltroXML_CheckedChanged" Text="  Listar XML Pendiente" />
                </div>

                <div class="col-10" style="margin-bottom: 20px;">
                    <h3 style="border-bottom: 1px solid #c2c2c2; padding: 5px; color: #000066; font-weight: bold;">Mantenimiento de Proveedores</h3>
                </div>

                <div class="col-10 flex flex-wrap">
                    <div class="col-1">
                        <%--botones modificacion--%>
                        <div class="col-10 caja flex flex-just-center">
                            <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-10 caja flex flex-just-center">
                            <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-10 caja flex flex-just-center">
                            <asp:Button ID="btnEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminar_Click" />
                        </div>
                        <div class="col-10 caja flex flex-just-center">
                            <asp:Button ID="btnDocumentologia" runat="server" CssClass="col-10" Text="Documentologia" OnClick="btnDocumentologia_Click" />
                        </div>

                        <div class="col-10 flex flex-just-center" style="display: none">
                            <asp:ImageButton ID="ibDeshace" runat="server" Height="50px" CssClass="itemMenuSelec"
                                ImageUrl="~/icon/edit-undo.png" Width="50px" />
                        </div>
                        <div class="col-10 flex flex-just-center" style="display: none">
                            <asp:ImageButton ID="ibImprime" runat="server" Height="50px" CssClass="itemMenuSelec"
                                ImageUrl="~/icon/document-print.png" Width="50px" />
                        </div>
                        <div class="caja col-10" style="display: none;">
                            <asp:TextBox ID="modo" runat="server" Visible="TRUE"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-9">
                        <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="410px"
                            Width="100%" CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Datos del Proveedor">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <%--Ingreso Datos Proveedor--%>
                                        <div class="caja col-5 flex flex-wrap">
                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <div class="col-2">
                                                    <asp:Label ID="Label9" runat="server" Text="Código y razón Social:"></asp:Label>
                                                </div>
                                                <div class="col-8 flex flex-wrap">
                                                    <asp:TextBox ID="txtCodSoc" runat="server" Font-Bold="True" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                    <asp:TextBox ID="txtRazSoc" runat="server" Font-Bold="True" CssClass="col-8"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Representante:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtRep" runat="server" Font-Bold="True" CssClass="col-10"></asp:TextBox>
                                                </div>
                                                <asp:Label ID="Label11" CssClass="col-2" runat="server" Text="Id.Rep.Legal:"></asp:Label>
                                                <div class="col-2 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtIDRepLegal" runat="server" Font-Bold="True" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Ubicación:</label>
                                                <div class="col-8 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtLugarSoli2" runat="server" Font-Bold="True" CssClass="col-2" AutoPostBack="True" TabIndex="1" OnTextChanged="txtLugarSoli2_TextChanged"></asp:TextBox>

                                                    <asp:TextBox ID="txtLugarSoli1" runat="server" CssClass="col-8" Font-Bold="True"></asp:TextBox>

                                                    <asp:Button ID="btnBuscaLugares" runat="server" Text="..." OnClick="btnBuscaLugares_Click" />

                                                    <asp:ModalPopupExtender ID="lnkLugar_ModalPopupExtender" runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel" OkControlID="btnOkay"
                                                        PopupControlID="Panel1t" Drag="True" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                                                        TargetControlID="btnBuscaLugares">
                                                    </asp:ModalPopupExtender>

                                                    <input id="Hidden1" type="hidden" />
                                                </div>
                                            </div>
                                            <div class="col-10 flex flex-wrap" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Calle Principal:</label>
                                                <div class="col-8 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtcallprin" runat="server" Font-Bold="True" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Calle Secundaria:</label>
                                                <div class="col-8 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtCallSec" runat="server" Font-Bold="True" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Número de Casa:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtnumCasa" runat="server" Font-Bold="True" CssClass="col-8"></asp:TextBox>
                                                </div>

                                                <label class="col-2 txt-small">Teléfono:</label>
                                                <div class=" col-3 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtTel" runat="server" Font-Bold="True" CssClass="col-8"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Cód. identificación:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtTipoIdent" runat="server" Font-Bold="True" ReadOnly="True" CssClass="col-3" AutoPostBack="True" OnTextChanged="txtTipoIdent_TextChanged" Style="left: 0px; top: 0px"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoIdent" runat="server" AutoPostBack="True" CssClass="col-7" Font-Bold="True" OnTextChanged="ddlTipoIdent_TextChanged" Width="205px">
                                                    </asp:DropDownList>
                                                </div>

                                                <label class="col-2 txt-small">Núm. Identificación:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtnumID" runat="server" Font-Bold="True" CssClass="col-8"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">E-Mail:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtEmail" runat="server" Font-Bold="True" CssClass="col-10"></asp:TextBox>
                                                </div>

                                                <label class="col-2 txt-small">Dirección Web:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtWeb" runat="server" Font-Bold="True" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Tipo Contribuyente:</label>
                                                <div class="col-8 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtTipoCont" runat="server" Font-Bold="True" ReadOnly="True" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtTipoCont_TextChanged"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoCont" runat="server" CssClass="col-10" Font-Bold="True" AutoPostBack="True" OnTextChanged="ddlTipoCont_TextChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Retiene IVA.:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:DropDownList ID="ddlRetIva" runat="server" Font-Bold="True" CssClass="col-10">
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>

                                                <label class="col-2 txt-small">Tiene RICE:</label>
                                                <div class="col-3 flex flex-align-content-start">
                                                    <asp:DropDownList ID="ddltieneRice" runat="server" Font-Bold="True" CssClass="col-10">
                                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap" style="margin-bottom: 5px;">
                                                <label class="col-2 txt-small">Autorización SRI:</label>
                                                <div class="col-8 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtAuSRI" runat="server" Font-Bold="True" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-just-center" style="margin-bottom: 20px; display:none">
                                                <asp:Label ID="elmensaje" runat="server" CssClass="configuracionControles"
                                                    Font-Bold="True"></asp:Label>
                                            </div>
                                        </div>
                                        <%--Grid de busqueda proveedor--%>
                                        <div class="caja col-5 flex flex-wrap" style="max-height: 400px;">
                                            <div id="pBusca" runat="server" class="col-10 flex flex-wrap">
                                                <%--cabecera--%>
                                                <div class="col-10 flex flex-wrap flex-align-items-center flex-just-s-around" style="max-height: 70px; border-bottom: 1px solid #c2c2c2; padding-bottom: 10px;">
                                                    <div>
                                                        <asp:RadioButton ID="rnom" runat="server" Text="por Nombre" Checked="True"
                                                            GroupName="ban" CssClass="txt-small" /><br />
                                                        <asp:RadioButton ID="rced" runat="server" Text="por Cédula"
                                                            GroupName="ban" CssClass="txt-small" /><br />
                                                        <asp:RadioButton ID="rcod" runat="server" Text="por Código"
                                                            GroupName="ban" CssClass="txt-small" /><br />
                                                    </div>
                                                    <div>
                                                        <asp:TextBox ID="txtFiltro" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div>
                                                        <asp:Button ID="btnBuscarProv" runat="server" CssClass="col-10" Text="Buscar" OnClick="btnBuscarProv_Click" />
                                                    </div>
                                                    <div style="max-width: 150px;">
                                                        <asp:Label ID="lblmensa" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                                <%--detalle--%>
                                                <div class="col-10">
                                                    <div class="col-10 tablaFija" style="max-height: 300px; width: 100%; overflow-y: auto;">
                                                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"
                                                            CssClass="table col-10"
                                                            GridLines="None"
                                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                            Width="100%"
                                                            OnRowCommand="GridView1_RowCommand">
                                                            <Columns>
                                                                <asp:BoundField DataField="PROV_CODIGO" HeaderText="Código" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="5%" ItemStyle-Width="5%" FooterStyle-Width="5%" />
                                                                <asp:BoundField DataField="PROV_NOMBRES_RAZON_SOC" HeaderText="Nombre/Razón Social" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:BoundField DataField="PROV_NUMERO_IDENTIFICA" HeaderText="Num. ID" ItemStyle-HorizontalAlign="Center" />
                                                                <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-HorizontalAlign="Center" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div id="pBuscaXML" runat="server" visible="False" class="col-10" style="max-height: 350px;">
                                            <div class="col-10 tablaFija" style="max-height: 300px; width: 100%; overflow-y: auto;">
                                                <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False"
                                                    CssClass="table col-10"
                                                    GridLines="None"
                                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                                    Width="100%"
                                                    OnRowCommand="GridView2_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField DataField="tipoIdentificacionComprador" HeaderText="tipoID" />
                                                        <asp:BoundField DataField="razonSocialComprador" HeaderText="Razón Social" />
                                                        <asp:BoundField DataField="identificacionComprador" HeaderText="ID" />
                                                        <asp:BoundField DataField="direccionComprador" HeaderText="Dirección" />
                                                        <asp:BoundField DataField="email" HeaderText="email" />
                                                        <asp:BoundField DataField="telefono" HeaderText="telefono" />
                                                        <asp:BoundField DataField="NombreXML" HeaderText="Nombre_XML" ShowHeader="false" />
                                                        <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Datos del Pago">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                        <div class="col-5 caja flex flex-wrap flex-align-items-center">
                                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="Label3" runat="server" Text="Forma de Pago:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCodTipoFormaPago" runat="server" CssClass="col-1" Enabled="false"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoFormaPago" runat="server" CssClass="col-8" OnSelectedIndexChanged="ddlTipoFormaPago_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top:5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label10" runat="server" Text="Cuenta a Debitar:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCuentaProveedor" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlCuentasProveedor" Visible="false" runat="server" CssClass="col-7" AutoPostBack="true" OnSelectedIndexChanged="ddlCuentasProveedor_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                                                <asp:Label ID="Label1" CssClass="col-3" runat="server" Text="Tipo Ins.Finan.:"></asp:Label>
                                                <div class="col-7 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtCodigoTipoInsFinan" CssClass="col-2" runat="server" Font-Bold="false" Enabled="false"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoInsFinan" CssClass="col-7" runat="server" Font-Bold="false" OnSelectedIndexChanged="ddlTipoInsFinan_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                                                <div class="col-3">
                                                    <asp:Label ID="Label4" runat="server" Text="Ins. Financiera:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCodInstitucion" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlInstitucion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlInstitucion_SelectedIndexChanged" CssClass="col-6" Enabled="False">
                                                    </asp:DropDownList>
                                                    <asp:Button ID="btnBuscaIns" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaIns_Click" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                                                <div class="col-3">
                                                    <asp:Label ID="Label5" runat="server" Text="Tipo Cuenta:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtCodTipCuenta" runat="server" Enabled="false" CssClass="col-1"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipCuentas" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipCuentas_SelectedIndexChanged" CssClass="col-8">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>


                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                                                <asp:Label ID="Label2" CssClass="col-3" runat="server" Text="Cuenta:"></asp:Label>
                                                <div class="col-7 flex flex-align-content-start">
                                                    <asp:TextBox ID="txtNumeroCuenta" CssClass="col-3" Font-Bold="false" runat="server" AutoPostBack="true" OnTextChanged="txtNumeroCuenta_TextChanged"></asp:TextBox>
                                                    <asp:Button ID="btnBuscarBeneficiario" runat="server" Text="..." />
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                                        BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancel1" Drag="true"
                                                        OkControlID="btnOkay1" OnCancelScript="Cancelar1();"
                                                        OnOkScript="NewExpanseOkay1();" PopupControlID="Panel11" TargetControlID="btnBuscarBeneficiario">
                                                    </asp:ModalPopupExtender>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                                                <div class="col-3">
                                                    <asp:Label ID="Label7" runat="server" Text="Nombre Dueño Cta:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtNombreDuenoCtaInsFinan" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px;">
                                                <div class="col-3">
                                                    <asp:Label ID="Label8" runat="server" Text="Nro. Cédula:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:TextBox ID="txtNroCedulaDueno" CssClass="col-5" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="Datos de Retención">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center">
                                        <div class="col-5 caja flex flex-wrap flex-align-items-center">
                                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                                <div class="col-3">
                                                    <asp:Label ID="Label14" runat="server" Text="Tipo: IVA"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:DropDownList ID="ddlTIpoIVA" runat="server" CssClass="col-2"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top:5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label12" runat="server" Text="Tipo:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:DropDownList ID="cmbTipos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbTipos_SelectedIndexChanged" CssClass="col-2"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label13" runat="server" Text="Clase:"></asp:Label>
                                                </div>
                                                <div class="col-7">
                                                    <asp:DropDownList ID="cmbClase" runat="server" CssClass="col-9"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                                                <div class="col-3 caja">
                                                    <asp:Button ID="btnGuardarTipoRet" runat="server" Text="Guardar" OnClick="btnGuardarTipoRet_Click" CssClass="col-10" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                                <asp:Panel ID="Panel1" runat="server" Width="100%" Height="150px" ScrollBars="Vertical">
                                                    <asp:GridView ID="grdRetenProv" runat="server" Width="100%" AutoGenerateColumns="false" OnRowCommand="grdRetenProv_RowCommand" CssClass="table" Style="margin-bottom: 15px;">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Prov.Cod." Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblProvCodigoGRDRET" Text='<%# Eval("prov_codigo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tipo IVA.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoTipoIVAGRDRET" Text='<%# Eval("codigo_tipo_iva") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Tipo Ret.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRetTipoGRDRET" Text='<%# Eval("ret_tipo") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Clase Ret.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRetClaseGRDRET" Text='<%# Eval("ret_clase") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Ret. Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRetDescripcionGRDRET" Text='<%# Eval("ret_descripcion") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" ItemStyle-Width="100px">
                                                                <ItemStyle Width="100px" CssClass="color-desire txt-medium" />
                                                            </asp:ButtonField>
                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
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
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
            <asp:Button ID="Button11" runat="server" Text="Button" Style="display: none" />

            <div id="Panel1t" style="display: none;">
                <iframe id="Iframe1" frameborder="0"
                    src="LugaresPopup.aspx?"
                    class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton1" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" TargetControlID="LinkButton1"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscarIns"
                PopupControlID="pnlBuscaInstituciones" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlBuscaInstituciones" CssClass="modal" runat="server">
                <div id="Div1" style="" class="modal-container">
                    <div class="modal-header" id="Div2">
                        <h3>Busqueda de Instituciones</h3>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-bottom: 20px;">
                            <asp:Label ID="Label6" Style="margin-right: 10px;" CssClass="txt-medium" runat="server" Text="Nombre de la Institución: "></asp:Label>
                            <asp:TextBox ID="txtNomBusInsFinanciera" runat="server" Width="300px" Style="margin-right: 10px;"></asp:TextBox>
                            <asp:Button ID="btnBuscar" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" CssClass="btn bg-blue-horizon" Height="30px" OnClick="btnBuscar_Click" Text="Buscar" Width="100px" />
                        </div>
                        <asp:Panel ID="Panel6" runat="server" CssClass="col-10" Style="max-height: 250px;" ScrollBars="Vertical">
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


                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-CssClass="txt-small" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="table-header color-white">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:ButtonField>

                                </Columns>
                                <HeaderStyle CssClass="table-header color-white" />
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="modal-footer">
                        <input id="btnOkpnlBuscarIns" value="Cancelar" type="button" class="btn" />
                    </div>
                </div>
            </asp:Panel>

            <div id="Panel11" style="display: none;">
                <iframe id="Iframe" frameborder="0" src="ListadoSociosPopup.aspx" height="400px" width="700px" scrolling="auto"></iframe>
            </div>

            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

