<%@ Page Language="C#" Title="Instituciones" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="mantenimientoInversiones.aspx.cs" Inherits="Inversion_Mantenimiento_Inversiones" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function Cancelari() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'GAR') {
                document.getElementById('<%=txtidcalificaccion.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtdetcalificacion.ClientID %>').value = document.getElementById('hidNomL').value;
            }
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
    </script>
    <input type="hidden" id="scrollPosInstituciones" name="scrollPosInstituciones" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 caja flex flex-just-center">
                <asp:Label ID="Label18" runat="server" Text="Mantenimiento de Instituciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                </div>
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label17" runat="server" Text="Información de la Institución" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Cod. Institucion."></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtcodinstitucion" runat="server" CssClass="col-4" Font-Bold="True" Enabled="False"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodTipo" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True"></asp:TextBox>
                            <asp:DropDownList ID="ddltipo" runat="server" CssClass="col-7" AutoPostBack="True" Font-Bold="True" OnSelectedIndexChanged="ddltipo_SelectedIndexChanged">
                                <asp:ListItem Value="BA">BANCOS</asp:ListItem>
                                <asp:ListItem Value="CO">COOPERATIVA</asp:ListItem>
                                <asp:ListItem Value="SF">SOCIEDADES FINANCIERAS</asp:ListItem>
                                <asp:ListItem Value="FU">FUNDACIONES</asp:ListItem>
                                <asp:ListItem Value="EM">EMPRESAS</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Ruc:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtRuc" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Nombre:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtnombre" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top:10px">
                        <asp:Label ID="Label5Inf" runat="server" Text="Información del Representante" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Nombre Repres.:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtrepresentante" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Cedula:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtcedula" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Contacto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtcontacto" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label20" runat="server" Text="Tipo Id:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txttipoid" runat="server" CssClass="col-2" OnTextChanged="txttipoid_TextChanged" Enabled="False" Font-Bold="True"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoIdent" runat="server" AutoPostBack="True" Font-Bold="True" CssClass="col-7" OnSelectedIndexChanged="ddlTipoIdent_SelectedIndexChanged"></asp:DropDownList>
                            <input id="Hidden1" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Nacionalidad:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtidnacionalidad" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True"></asp:TextBox>
                            <asp:DropDownList ID="ddlnacionlidad" runat="server" AutoPostBack="True" Font-Bold="True" CssClass="col-7" OnSelectedIndexChanged="ddlnacionlidad_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Cuidad:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtciudad" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Dirección:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtdireccion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label12" runat="server" Text="Teléfono:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txttelefono" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Tipo Emisor:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtidtipemisor" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True"></asp:TextBox>
                            <asp:DropDownList ID="ddltipoemisor" runat="server" AutoPostBack="True" CssClass="col-7" Font-Bold="True" OnSelectedIndexChanged="ddltipoemisor_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label14" runat="server" Text="Calificación:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtidcalificaccion" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True" AutoPostBack="True" OnTextChanged="txtidcalificaccion_TextChanged"></asp:TextBox>
                            <asp:TextBox ID="txtdetcalificacion" runat="server" CssClass="col-6" Enabled="False"></asp:TextBox>
                            <asp:Button ID="btnalificacion" runat="server" CssClass="botonesAbrePopUp" OnClick="Buttoncalificacion_Click" Text="..." />
                            <input id="hidCodL" type="hidden" />
                            <input id="hidNomL" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label15" runat="server" Text="Calificadora de Riesgo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtidcaliriesgo" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True"></asp:TextBox>
                            <asp:DropDownList ID="ddlcalificariesgo" runat="server" AutoPostBack="True" CssClass="col-7" Font-Bold="True" OnSelectedIndexChanged="ddlcalificariesgo_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label16" runat="server" Text="Calificación del Emisor:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtidcaliemisor" runat="server" CssClass="col-2" Enabled="False" Font-Bold="True"></asp:TextBox>
                            <asp:DropDownList ID="ddlcalificaemisor" runat="server" AutoPostBack="True" CssClass="col-7" Font-Bold="True" OnSelectedIndexChanged="ddlcalificaemisor_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-s-between" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:CheckBox ID="chinvertir" runat="server" CssClass="txt-small" Text="INVERTIR" />
                        </div>
                        <div class="col-2">
                            <asp:CheckBox ID="chorigen" runat="server" CssClass="txt-small" Text="ORIGEN" />
                        </div>
                        <div class="col-2">
                            <asp:CheckBox ID="chdestino" runat="server" CssClass="txt-small" Text="DESTINO" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <asp:Label ID="elmensaje" runat="server" CssClass="auto-style56" Font-Bold="True" Font-Size="Small"></asp:Label>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblActivaElimina" runat="server" Visible="False"></asp:Label>
                    </div>

                </div>

                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Instituciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollInstituciones" onscroll="saveScrollPosInstituciones();" class="tablaFija" style="height: 420px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdUsuariosBD" runat="server" CssClass="table" HeaderStyle-CssClass="table tableHeader color-white bg-high-blue" EmptyDataText="No hay Datos..." AutoGenerateColumns="False" OnRowCommand="grdUsuariosBD_RowCommand">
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
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
            <asp:Button ID="Buttoncalificacion" runat="server" Text="Button" OnClick="Buttoncalificacion_Click" Style="display: none" />
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="Buttoni">
            </asp:ModalPopupExtender>

            <div id="Panel1t" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="Inversioncalificacionpopup.aspx?" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>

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

