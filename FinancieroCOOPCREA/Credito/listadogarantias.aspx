<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="listadogarantias.aspx.cs" Inherits="Credito_listadogarantias" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }
        function mostrarMensaje() {
            window.parent.document.getElementById('btnOkayG').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelG').click();
        }

        function NewExpanseOkayDG(a) {
            if (a == 'LG') {
                document.getElementById('<%=txtCedula.ClientID %>').value = document.getElementById('hidCodigoGarante').value;
                __doPostBack("<%= cmdBuscarGarante.UniqueID %>", "");
            }
            if (a == 'MG') {
                __doPostBack("<%= cmdCargarGaranteMod.UniqueID %>", "");
            }
        }
        function CancelarDG(a) {
            if (a == 'MG') {
                __doPostBack("<%= cmdCargarGaranteMod.UniqueID %>", "");
            }
        }

        function NewExpanseOkayLN() {

            document.getElementById('<%=txtCodigoDireccion.ClientID %>').value = document.getElementById('Hidden11').value;
            __doPostBack("<%= Button11.UniqueID %>", "");
        }

        function CancelarLN() {
        }

        function NewExpanseOkayf(vari) {
            if (vari == 'GO') {
                document.getElementById('<%=txtCodigoGrupoOrg.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtDescripGrupoOrg.ClientID %>').value = document.getElementById('hidNomL').value;
                __doPostBack("<%= txtCodigoGrupoOrg.UniqueID %>", "");
            }
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%= txtCodigoSocio.UniqueID %>", "");
        }
        function Cancelar() {

        }

        function NewExpanseOkayCO() {
            document.getElementById('<%=txtFirmaCodeudor.ClientID %>').value = document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnDatosCodeudor.UniqueID %>", "");
        }

        function NewExpanseOkayGAR() {
            document.getElementById('<%=txtFirmaGaraAdic.ClientID %>').value = document.getElementById('hidCodGaraAdic').value;
            __doPostBack("<%= btnDatosGara.UniqueID %>", "");
        }

        function cargarCodeudor() {
            __doPostBack("<%= btnDatosCodeudor.UniqueID %>", "");
        }

        function cargarGarante() {
            __doPostBack("<%= btnDatosGara.UniqueID %>", "");
        }
    </script>

    <style type="text/css">
        .EstiloDerecha {
            text-align: right;
        }
    </style>

</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <input id="Hidden11" type="hidden" />

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
                document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="modal-container col-10">
                <div class="modal-header">
                    <div>
                        <div>
                            <h2>GARANTIAS</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 txt-align-center">
                        <asp:Label ID="lblProducto" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblMoneda" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblTipoPersona" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblEstadoCredito" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblGarantes" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblHipotecas" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblFirSoli" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblCerDep" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblGrupoOrg" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblNEWGar" runat="server" Visible="False"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap">
                        <div style="text-align: center" class="col-10">
                            <asp:Label ID="Label22" runat="server" Text="Número de Crédito: " Font-Bold="True" Font-Size="10pt"></asp:Label>
                            <asp:Label ID="lblCodigoCredito" runat="server" Style="margin-left: 5px" Font-Size="10pt" ForeColor="#000066" Font-Bold="True"></asp:Label>

                            <asp:Label ID="Label23" runat="server" Text="Socio: " Style="margin-left: 30px" Font-Bold="True" Font-Size="10pt"></asp:Label>
                            <asp:Label ID="lblCodigoSocio" runat="server" Style="margin-left: 5px" Font-Size="10pt" ForeColor="#000066" Font-Bold="True"></asp:Label>
                            <asp:Label ID="lblNombreSocio" runat="server" Style="margin-left: 5px" Font-Size="10pt" ForeColor="#000066" Font-Bold="True"></asp:Label>
                            <asp:Label ID="Label35" runat="server" Text="Nro. Formalización: " Style="margin-left: 30px" Font-Bold="True" Font-Size="12pt"></asp:Label>
                            <asp:Label ID="lblNumeroFormalizacion" runat="server" Font-Size="12pt" ForeColor="#000066" Font-Bold="True"></asp:Label>

                            <div style="margin-top: 5px">
                                <asp:CheckBox ID="chkFirmaConySocio" runat="server" Text="Firma de Codeudor: " TextAlign="Left" Style="margin-left: 30px;" Checked="True" Font-Bold="True" Font-Size="10pt" AutoPostBack="true" OnCheckedChanged="chkFirmaConySocio_CheckedChanged" />
                                <asp:TextBox ID="txtFirmaCodeudor" runat="server" CssClass="col-1" OnBlur="cargarCodeudor();" ></asp:TextBox>
                                <asp:TextBox ID="txtNombreCodeudor" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                <asp:Button ID="btnBuscaCodeudor" runat="server" Text="..." />
                                <asp:Button ID="btnDatosCodeudor" style="display:none" OnClick="btnDatosCodeudor_Click" runat="server" Text="..." />
                                <asp:Label ID="lblEstadoCivil" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap" style ="margin-top:5px">
                        <div style="text-align: center" class="col-10">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" Width="120px" CssClass="bg-high-blue" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="False" />
                            <asp:Button ID="cmdFormalizar" runat="server" OnClientClick="this.disabled = true ; this.value='Formalizando...';" UseSubmitBehavior="False" OnClick="cmdFormalizar_Click" Text="Formalizar" CssClass="bg-high-blue" Width="120px" Style="left: 0px; top: 0px" />
                            <asp:Button ID="btnEliminarFormalizacion" runat="server" Text="Eliminar Formalización" OnClick="btnEliminarFormalizacion_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex">
                        <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="2" Height="450px"
                            CssClass="tabs flex flex-wrap col-10">

                            <asp:TabPanel ID="TabTipoGarantias" runat="server" HeaderText="Tipos Garantias">
                                <ContentTemplate>
                                    <br />
                                    <div class="col-10 flex">
                                        <div style="text-align: center" class="col-10">
                                            <asp:Label ID="Label36" runat="server" Text="Seleccione el tipo de garantía que desea aplicar al Crédio." Font-Bold="True" Font-Size="12pt"></asp:Label>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="col-10 flex flex-just-center txt-align-center">
                                        <div id="divScroll" onscroll="saveScrollPos();" style="height: 300px; width: 50%; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                            <asp:GridView ID="grdTipoGarantias" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                runat="server" CssClass="table" AutoGenerateColumns="False" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Código">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDTIPGAR" Text='<%# Eval("TIGA_CODIGO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGRDTIPGAR" Text='<%# Eval("TIGA_DESCRIPCION") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="TG">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" Checked='<%# DataBinder.Eval(Container.DataItem, "EXISTE").ToString() != "0"   ? true : false %> ' OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                        </ItemTemplate>
                                                        <HeaderStyle Width="20px" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabGarantes" runat="server" HeaderText="Garantes">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <asp:Label ID="Label7" runat="server" Text="G. Org" Style="margin-left: 20px"></asp:Label>
                                        <asp:TextBox ID="txtCodigoGrupoOrg" runat="server" Width="50px" Style="margin-left: 5px" AutoPostBack="True" OnTextChanged="txtCodigoGrupoOrg_TextChanged"></asp:TextBox>
                                        <asp:TextBox ID="txtDescripGrupoOrg" runat="server"></asp:TextBox>
                                        <asp:Button ID="btnBuscarGrupoORG" runat="server" Text="..." CssClass="btn-salir" OnClick="btnBuscarGrupoORG_Click" />
                                        <input id="hidCodL" type="hidden" />
                                        <input id="hidNomL" type="hidden" />
                                        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
                                    </div>
                                    <div class="col-10 flex">
                                        <div style="width: 100%; height: 150px; overflow: scroll;">
                                            <asp:GridView ID="grdSociosGrupos" runat="server" Font-Size="11px" CssClass="table"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Código">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSocioGRDRO" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Número ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroIDGRDGO" Text='<%# Eval("MCLI_NUMERO_ID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Nombres">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombresIDGRDGO" Text='<%# Eval("MCLI_NOMBRES") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Ape.Pat">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblApellidoPaternoIDGRDGO" Text='<%# Eval("MCLI_APELLIDO_PAT") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Ape.Mat">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblApellidoMaternoIDGRDGO" Text='<%# Eval("MCLI_APELLIDO_MAT") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Est.Civil">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoCivilDGRDGO" Text='<%# Eval("CODIGO_ESTADO_CIVIL") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Firma Codeudor">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSeleccionaGO" runat="server" Checked="true" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-10 flex flex-wrap">
                                        <div>
                                            <asp:Label ID="Label1" runat="server" Text="Buscar"></asp:Label>
                                            <input id="hidCodigoGarante" type="hidden" />
                                            <asp:Button ID="btnBuscarGarSocio" runat="server" Text="..." OnClick="btnBuscarGarSocio_Click" />
                                            <asp:Label ID="Label5" runat="server" Style="margin-left: 10px" Text="Cédula: "></asp:Label>
                                            <asp:TextBox ID="txtCedula" runat="server" Style="margin-left: 5px" Width="100px"></asp:TextBox>
                                        </div>

                                        <div>
                                            <asp:Label ID="Label24" runat="server" Text="Código: " Style="margin-left: 10px"></asp:Label>
                                            <asp:Label ID="lblCodigoSocioGarante" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Style="margin-left: 5px" Width="40px"></asp:Label>
                                        </div>
                                        <div>
                                            <asp:Label ID="Label2" runat="server" Text="Nombres" Style="margin-left: 10px"></asp:Label>
                                            <asp:Label ID="lblNombres" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Style="margin-left: 5px" Width="125px"></asp:Label>
                                        </div>
                                        <div>
                                            <asp:Label ID="Label6" runat="server" Text="Apellidos" Style="margin-left: 10px"></asp:Label>
                                            <asp:Label ID="lblApellidos" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#000066" Style="margin-left: 5px" Width="125px"></asp:Label>
                                        </div>
                                        <div>
                                            <asp:Label ID="Label25" runat="server" Text="Estado Civil: " Style="margin-left: 10px"></asp:Label>
                                            <asp:DropDownList ID="ddlEstCivilSocio" runat="server"
                                                CssClass="configuracionControles" Width="86px" AutoPostBack="True" Style="margin-left: 5px" Enabled="False">
                                                <asp:ListItem Value="1">Casado(a)</asp:ListItem>
                                                <asp:ListItem Value="2">Soltero(a)</asp:ListItem>
                                                <asp:ListItem Value="4">Viudo(a)</asp:ListItem>
                                                <asp:ListItem Value="3">Divorciado(a)</asp:ListItem>
                                                <asp:ListItem Value="5">Unión Libre</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div>
                                            <asp:Label ID="Label3" runat="server" Text="Estado: " Style="margin-left: 10px"></asp:Label>
                                            <asp:DropDownList ID="cmbEstado" runat="server" Width="70px">
                                                <asp:ListItem Value="A">Activo</asp:ListItem>
                                                <asp:ListItem Value="I">InActivo</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <!--Firma cónyuge o garante dependiendo del estado civil del socio-->
                                        <div>
                                            <asp:CheckBox ID="chkFirmaConyuge" Style="margin-left: 10px" runat="server" Text="Firma Garante" TextAlign="Left" />
                                        </div>
                                        <div style="margin-top: 5px">
                                            <asp:CheckBox ID="chkFirmaGaraAdic" runat="server" Text="Firma Garante: " TextAlign="Left" Style="margin-left: 30px;" Checked="True" Font-Bold="True" Font-Size="10pt" AutoPostBack="true" OnCheckedChanged="chkFirmaGaranteAdic_CheckedChanged" />
                                            <asp:TextBox ID="txtFirmaGaraAdic" runat="server" CssClass="col-1" OnBlur="cargarGarante();" ></asp:TextBox>
                                            <asp:TextBox ID="txtNombreGaraAdic" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                            <asp:Button ID="btnBuscaGara" runat="server" Text="..." />
                                            <asp:Button ID="btnDatosGara" style="display:none" OnClick="btnDatosGaraAdic_Click" runat="server" Text="..." />
                                            <asp:Label ID="lblEstadoCivilGara" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                    <asp:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="ModalPopupBG"
                                        CancelControlID="btnCancelG" Drag="true" OkControlID="btnOkayG" OnCancelScript="Cancelar();"
                                        OnOkScript="NewExpanseOkayGAR();" PopupControlID="PanelGaranteAdic" TargetControlID="btnBuscaGara">
                                    </asp:ModalPopupExtender>
                                    <input id="hidCodGaraAdic" type="hidden" />

                                    <div id="PanelGaranteAdic" style="display: none;">
                                        <iframe id="iframeGaranteAdic" frameborder="0" src="../Credito/ListadoSocioPopupGAR.aspx?tipo=1&producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                    </div>
                                    <div class="col-10 flex flex-wrap txt-align-right">
                                        <div style="text-align: right" class="col-10">
                                            <div>
                                                <asp:Button ID="cmdAgregarGar" runat="server" Text="Agregar" Width="100px" OnClick="cmdAgregarGar_Click" CssClass="botonesFormularios" Height="30px" Style="left: 0px; top: 0px" />
                                            </div>
                                            <div>
                                                <asp:Button ID="cmdNuevo" runat="server" Text="Nuevo" Width="100px" OnClick="cmdNuevo_Click" CssClass="botonesFormularios" Height="30px" /><asp:Button ID="cmdCargarGaranteMod" runat="server" Text="Recargagara" Style="display: none;" Width="70px" OnClick="cmdCargarGaranteMod_Click" /><asp:Button ID="cmdBuscarGarante" runat="server" Text="buscar" Style="display: none;" Width="70px" OnClick="cmdBuscarGarante_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-10 flex">
                                        <div style="width: 100%; height: 150px; overflow: scroll;">
                                            <asp:GridView ID="grdGarantes" runat="server" Width="100%" AutoGenerateColumns="False" GridLines="None"
                                                Style="font-size: 11px" OnRowCommand="grdGarantes_RowCommand" CssClass="table"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="#">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroLineaGRDGAR" Text='<%# Eval("Num_Registro") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Código">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGRDGAR" Text='<%# Eval("Codigo_Socio_Garante") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Número ID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroID" Text='<%# Eval("Numero_Id") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Nombres">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreGRDGAR" Text='<%# Eval("Nombres") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Apellidos">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblApellidosGRDGAR" Text='<%# Eval("Apellidos") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Estado Civil">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoCivilGRDGAR" Text='<%# Eval("Estado_Civil_Garante") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Grupo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoGrupoGRDGAR" Text='<%# Eval("Codigo_Grupo") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Estado">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEstadoGRDGAR" Text='<%# Eval("Estado") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="# Formalización" Visible="False">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumFormaliza" Text='<%# Eval("Num_Formaliza") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Num.Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumCredito" Text='<%# Eval("Numero_Credito") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="F.C.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFirmaConyugeGRDGAR" Text='<%# Eval("Firma_Cony_Garante") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--CODEUDOR--%>
                                                    <asp:TemplateField HeaderText="" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreConyCarGRDGAR" Text='<%# Eval("nombre_conyuge") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cod.Gara">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodGaraAdic" Text='<%# Eval("codigo_gara_adicional") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--FIN CODEUDOR--%>
                                                    <asp:ButtonField CommandName="editar" Text="Editar">
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="salir" Text="Datos Garante">
                                                        <ItemStyle ForeColor="#006600" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="creditos" Text="Créditos">
                                                        <ItemStyle ForeColor="#006600" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle Width="100px" ForeColor="#CC0000" />
                                                    </asp:ButtonField>
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#EFF3FB" />
                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </ContentTemplate>

                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Hipotecarias">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-3 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label37" runat="server" Text="Tipo:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="ddlTipoHipoteca" CssClass="col-9" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="lblEtiquetaPrin" runat="server" Text="Principal:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="cmbBienPrincipal" runat="server" CssClass="col-9" AutoPostBack="True" OnSelectedIndexChanged="cmbBienPrincipal_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="lblEtiquetaPrinBien" runat="server" Text="Bien:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList ID="cmbBien" runat="server" CssClass="col-9"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label4" runat="server" Text="Descripción:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label9" runat="server" Text="Avalúo Título"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtAvaluo" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtAvaluo_FilteredTextBoxExtender" ValidChars="."
                                                        runat="server" TargetControlID="txtAvaluo" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label10" runat="server" Text="Avalúo Comercial"></asp:Label>
                                                    <asp:TextBox ID="txtAvaluoComercial" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtAvaluoComercial_FilteredTextBoxExtender2" ValidChars="."
                                                        runat="server" TargetControlID="txtAvaluoComercial" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label11" runat="server" Text="Avalúo Catastral"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtAvaluoCatastral" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtAvaluoCatastral_FilteredTextBoxExtender3" ValidChars="."
                                                        runat="server" TargetControlID="txtAvaluoCatastral" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label38" runat="server" Text="Valor M2"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtValorMetroCuadrado" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtValorMetroCuadrado_FilteredTextBoxExtender" ValidChars="."
                                                        runat="server" TargetControlID="txtValorMetroCuadrado" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label40" runat="server" Text="Área M2"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtAreaMetrosCuadrados" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtAreaMetrosCuadrados_FilteredTextBoxExtender" ValidChars="."
                                                        runat="server" TargetControlID="txtAreaMetrosCuadrados" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label39" runat="server" Text="Años Construcción"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtAniosConstruccion" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="txtAniosConstruccion_FilteredTextBoxExtender"
                                                        runat="server" TargetControlID="txtAniosConstruccion" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 caja">
                                            <div class="col-10">
                                                <asp:Label ID="Label8" runat="server" Text="Dirección del Bien"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodigoDireccion" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodigoDireccion_TextChanged" Enabled="False"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCodigoDireccion"
                                                    FilterType="Numbers" Enabled="True">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:TextBox ID="txtDescripcioDireccion" runat="server" CssClass="col-6" Enabled="False"></asp:TextBox>
                                                <asp:Button ID="btnLugar" runat="server" Text="..." OnClick="btnLugar_Click" />
                                                <asp:ModalPopupExtender ID="lnkLugar1_ModalPopupExtender"
                                                    runat="server"
                                                    BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancelLN" OkControlID="btnOkLN"
                                                    PopupControlID="Panel11" Drag="True" OnCancelScript="CancelarLN();" OnOkScript="NewExpanseOkayLN();"
                                                    TargetControlID="btnLugar" DynamicServicePath="" Enabled="True">
                                                </asp:ModalPopupExtender>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label12" runat="server" Text="Fecha Const"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaConst" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label13" runat="server" Text="Fecha Cad"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaCad" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label14" runat="server" Text="# Documento"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtNumDoc" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3"
                                                        runat="server" TargetControlID="txtNumDoc" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label18" runat="server" Text="# Archivo"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtNumArchivo" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2"
                                                        runat="server" TargetControlID="txtNumArchivo" FilterType="Custom, Numbers" Enabled="True">
                                                    </asp:FilteredTextBoxExtender>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label19" runat="server" Text="Fecha Act"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaAct" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                                <div class="col-3"></div>
                                            </div>
                                        </div>
                                        <div class="col-3 caja">
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <div class="col-2">
                                                    <asp:Label ID="Label15" runat="server" Text="Indetificación"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtIndetificacion" AutoPostBack="true" OnTextChanged="txtIndetificacion_TextChanged" runat="server" CssClass="col-5"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label16" runat="server" Text="Apellidos:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtApellidos" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label17" runat="server" Text="Nombres:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNombres" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="cmdAgregarHipotecas" runat="server" OnClick="cmdAgregarHipotecas_Click" Text="Agregar" CssClass="col-10" />
                                        </div>
                                    </div>

                                    <div class="col-10 flex" style="margin-top: 5px">
                                        <div style="width: 100%; height: 200px; overflow: scroll;">
                                            <asp:GridView ID="grdGarantias" runat="server" Width="100%" AutoGenerateColumns="False" Style="font-size: 11px"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                OnRowCommand="grdGarantias_RowCommand" CssClass="table">
                                                <AlternatingRowStyle BackColor="White" />
                                                <Columns>
                                                    <asp:ButtonField CommandName="editar" Text="Editar">
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="creditos" Text="Créditos">
                                                        <ItemStyle ForeColor="#006600" />
                                                    </asp:ButtonField>
                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle ForeColor="#CC0000" />
                                                    </asp:ButtonField>

                                                    <asp:TemplateField HeaderText="Tipo Hipoteca">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoTipoHipotecaGRDGAR" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_hipoteca")%> '></asp:Label>
                                                            <asp:Label ID="lblDescripcionTipoHipoteca" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "desc_tipo_hipoteca")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Prin.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoPrincipalGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_Principal")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Des.Prin.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripPrincipalGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "desc_prin_bien")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cod.Bien">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoBienGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_Bien")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Des.Bien">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionBienGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "desc_bien")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descrip")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Ava.Título">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAvaluoGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "avaluo")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Ava. Comer.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAvaluoComercialGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "gara_avaluo_comercial")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Ava.Catas.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAvaluoCatastralGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "gara_avaluo_catastral")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Val. M2">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorMetroCuadradoGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor_metro_cuadrado")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Área M2">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAreaMetrosCuadradosGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "total_metros_cuadrados")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Años Const.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAniosConstruccionGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "anios_construccion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Cod.Dir.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoDireccionGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "gara_lugar_direccion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Dir.Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDireccionDescripGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "direccion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Fecha Const">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaConsGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_cons")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Fecha Cad">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaCadGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_cad")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="#Documento">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumDocumentoGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "num_documento")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="#Formaliza">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumFormalizaGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "num_formaliza")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="#Crédito">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumCreditoGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "num_credito")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Identificación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIdentificacionGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "num_id")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Apellidos">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblApellidosGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "apellidos_duenio")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Nombres">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombresGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombres_duenio")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="#Archivo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumArchivoGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "num_arch")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Fecha Act">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaActGRDGAR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "fecha_actualizacion")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <EditRowStyle BackColor="#2461BF" />
                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                <RowStyle BackColor="#EFF3FB" />
                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="col-10">
                                        <asp:Label ID="lblNEWGarHipotecaria" runat="server" Visible="False"></asp:Label>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="Prendaria">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div class="col-3 caja">
                                            <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                                                <asp:Label ID="Label42" runat="server" Text="Información de la Garantia" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label20" runat="server" Text="Descripción Prenda"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtDescripPrenda" runat="server" Height="50px" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label31" runat="server" Text="Fecha Reg.Mercantil"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtFecRegPropiePrendaria" runat="server" CssClass="col-3"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskFechaRegProPren" runat="server" TargetControlID="txtFecRegPropiePrendaria" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                    <asp:CalendarExtender ID="txtFecRegPropiePrendaria_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecRegPropiePrendaria" />
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label21" runat="server" Text="Valor Avalúo"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtValorAvaPrendaria" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label28" runat="server" Text="Valor Comercial"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtValorComercialPrendaria" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Label ID="Label29" runat="server" Text="Num.Reg.Comercial"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtNumRegPropiPrendaria" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 caja">
                                            <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                                                <asp:Label ID="Label41" runat="server" Text="Información del Propietario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label32" runat="server" Text="Apellidos:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtApePropiePredario" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label33" runat="server" Text="Nombres:"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNomPropietarioPrendario" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label34" runat="server" Text="Cédula"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCedulaPrendario" runat="server" CssClass="col-5"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label30" runat="server" Text="Observaciones"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtObsevacionesPendaria" runat="server" Height="50px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 caja">
                                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                                <asp:Label ID="Label43" runat="server" Text="Información del Seguro" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label44" runat="server" Text="Nombre: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtNombreAseguradora" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label45" runat="server" Text="Teléfono: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtTelefonoSeguro" runat="server" CssClass="col-5"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label48" runat="server" Text="Tipo Prenda: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoTipoPrenda" Enabled="false" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoPrendaSeguro" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoPrendaSeguro_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                <div class="col-2">
                                                    <asp:Label ID="Label50" runat="server" Text="Observaciones: "></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox ID="txtCodigoObsSeguro" Enabled="false" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlObservacionesSeguro" AutoPostBack="true" OnSelectedIndexChanged="ddlObservacionesSeguro_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                <div class="col-3">
                                                    <asp:Label ID="Label46" runat="server" Text="Fecha Vencimiento: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtFechaVenSeguro" runat="server" CssClass="col-8"></asp:TextBox>
                                                    <asp:MaskedEditExtender
                                                        ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaVenSeguro" Mask="99/99/9999" MessageValidatorTip="true"
                                                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                                    <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVenSeguro" />
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label47" runat="server" Text="Suma Asegurada: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtSumaAsegurada" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label49" runat="server" Text="Año Fabricación: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtAnioFabricacionSeg" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-1 caja">
                                            <asp:Button ID="btnAgregarPrendario" CssClass="col-10" runat="server" Text="Agregar" OnClick="btnAgregarPrendario_Click" />
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div style="width: 100%; height: 200px; overflow: scroll">
                                            <asp:GridView ID="grdPrendario" runat="server" Font-Size="11px" CssClass="table"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" Width="100%" OnRowCommand="grdPrendario_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="#">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumRegistroGRDPREN" Text='<%# Eval("NUM_REGISTRO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descrip.Prenda">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionPrendaGRDPREN" Text='<%# Eval("DESCRIPCION_PRENDA") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor Avalúo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorAvaluoPrendaGRDPREN" Text='<%# Eval("VALOR_AVALUO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor Comercial">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorComercialPrendaGRDPREN" Text='<%# Eval("VALOR_COMERCIAL") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="# Reg.Propiedad">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumRegPropiedadGRDPREN" Text='<%# Eval("NUM_REG_PROPIEDAD") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacionesGRDPREN" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Reg. Propie.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaRegPropiedadGRDPREN" Text='<%# Eval("FECHA_REGISTRO_PROPIEDAD") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Ape.Propietario">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblApePropietarioGRDPREN" Text='<%# Eval("APELLIDOS_PROPIETARIO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nom.Propietario">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNomPropietarioGRDPREN" Text='<%# Eval("NOMBRES_PROPIETARIO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Id. Propietario">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCedPropietarioGRDPREN" Text='<%# Eval("CEDULA_RUC_PROPIETARIO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombre Aseguradora">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombreAseguradoraGRDPREN" Text='<%# Eval("NOMBRE_ASEGURADORA") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Teléfono">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTelefonoGRDPREN" Text='<%# Eval("TELEFONO_SEGURO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Vencimiento">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaVencimientoGRDPREN" Text='<%# Eval("FECHA_VEN_SEGURO").ToString().Trim().Equals("") ? Eval("FECHA_VEN_SEGURO") :  Convert.ToDateTime(Eval("FECHA_VEN_SEGURO")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Suma Asegurada">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSumaAseguradaGRDPREN" Text='<%# Eval("SUMA_ASEGURADA") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoTipoPrendaGRDPREN" Text='<%# Eval("TIPO_PRENDA") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tipo Prenda">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTipoPrendaGRDPREN" Text='<%# Eval("DESCRIP_PRENDA_SEGURO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Año Fabricación">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAnioFabricacionGRDPREN" Text='<%# Eval("ANIO_FABRICACION") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoObservaSegGRDPREN" Text='<%# Eval("CODIGO_OBSER_SEGURO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones Seguro">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblObservacinesSeguroGRDPREN" Text='<%# Eval("DESCRIP_OBS_SEGURO") %>' runat="server"></asp:Label><%-- Pv_Numero_Credito--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="editar" Text="Editar">
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>

                                                    <asp:ButtonField CommandName="creditos" Text="Créditos">
                                                        <ItemStyle ForeColor="#006600" />
                                                    </asp:ButtonField>

                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle ForeColor="#CC0000" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <div class="col-10 flex">
                                        <asp:Label ID="lblNEWGarPren" runat="server" Visible="False"></asp:Label>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="Contra Poliza">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div>
                                            <asp:Label ID="Label26" runat="server" Text="Socio: "></asp:Label>
                                            <asp:TextBox ID="txtCodigoSocio" runat="server" Width="70px" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                                            <asp:Label ID="lblNombreSocioGarCP" runat="server" Font-Size="10pt" ForeColor="#000066" Width="250px" Font-Bold="True"></asp:Label>
                                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." CssClass="auto-style1" />
                                            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="ModalPopupBG"
                                                CancelControlID="btnCancel" Drag="True" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio" DynamicServicePath="" Enabled="True">
                                            </asp:ModalPopupExtender>
                                            <input id="hidCodigoSocio" type="hidden" />

                                            <div class="popup_Buttons" style="display: none">
                                                <input id="btnOkay" value="Done" type="button" />
                                                <input id="btnCancel" value="Cancel" type="button" />
                                            </div>

                                            <div id="Panel1" style="display: none;">
                                                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=1&producto=1&moneda=1>&tipopersona=1"
                                                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap">
                                        <div style="width: 100%; height: 200px; overflow: scroll;">
                                            <asp:GridView ID="grdPolizaSocios" runat="server" Font-Size="11px" CssClass="table"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                AutoGenerateColumns="False" Width="100%" OnRowCommand="grdPolizaSocios_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod.Plazo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoPlazoGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_plazo")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Suc.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSucursalGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_sucursal")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Socio">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSocioGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_socio")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombre">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombresGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombres")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Cap.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaCaptacionGRDPS" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "fecha_captacion")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Fecha Venci.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFechaVencimientoGRDPS" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "fecha_vencimiento")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Capital">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCapitalGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "capital")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Tasa Int.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTasaInteresGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "tasa_interes")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Días Plazo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDiasPlazoGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "diasplazo")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Interes">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblIneresGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "interes")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Ret.Imp.Renta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRetImpuestoRentaGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "retencion_imp_renta")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Total">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "total")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Forma Pago Int.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFormapagoInteresGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "forma_pago_interes")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Val.Uti.Gar">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorUtilizadoGarGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "valor_utilizado_gar")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sal.Para.Garan.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSaldoParaGarantiasGRDPS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "saldo_para_garantias")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle BackColor="#33CC33" HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="agregar" Text="Agregar">
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-10 flex">
                                        <div style="width: 100%; height: 200px; overflow: scroll;">
                                            <asp:GridView ID="grdDatosPoliza" Font-Size="11px" runat="server" AutoGenerateColumns="False" CssClass="table"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                OnRowCommand="grdDatosPoliza_RowCommand" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod.Plazo">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoPlazoGRDDATPOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PLAZO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod.Socio">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoSocioGRDDATPOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_socio")%> '></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Nombres">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNombresGRDDATPOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRES")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor Poliza">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValorPolizaGRDDATPOLI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_POLIZA")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Valor">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtValorGRDDATPOLI" Width="90px" CssClass="EstiloDerecha" runat="server" AutoPostBack="true" OnTextChanged="txtValorGRDDATPOLI_TextChanged" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_GARANTIA")%> '></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="txtValorGRDDATPOLI_FilteredTextBoxExtender6" TargetControlID="txtValorGRDDATPOLI"
                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                            </asp:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservacionesGRDDATPOLI" Width="400px" TextMode="MultiLine" Height="50px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="creditos" Text="Créditos">
                                                        <ItemStyle ForeColor="#006600" />
                                                    </asp:ButtonField>

                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle ForeColor="#CC3300" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Productos Captación">
                                <ContentTemplate>
                                    <div class="col-10 flex flex-wrap">
                                        <div>
                                            <asp:Label ID="Label27" runat="server" Text="Socio: "></asp:Label>
                                            <asp:TextBox ID="txtCodigoSocioCaptacion" runat="server" Width="70px" AutoPostBack="True" OnTextChanged="txtCodigoSocioCaptacion_TextChanged" Enabled="False"></asp:TextBox>
                                            <asp:Label ID="lblNomSocioProdCaptacion" runat="server" Font-Size="10pt" ForeColor="#000066" Font-Bold="True"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap">
                                        <div style="width: 100%; height: 200px; overflow: scroll;">
                                            <asp:GridView ID="grdProductos" runat="server" Font-Size="11px" AutoGenerateColumns="False" CssClass="table"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                OnRowCommand="grdProductos_RowCommand" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod.Prod.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoProductoGRDPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGRDPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="# Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuentaGRDPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_numero_cuenta")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Saldo Disponible">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSaldoDisponibleGRDPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_saldo_disp")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="agregar" Text="Agregar">
                                                        <ItemStyle ForeColor="#000066" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-10 flex">
                                        <div style="width: 100%; height: 200px; overflow: scroll;">
                                            <asp:GridView ID="grdDatosProductos" Font-Size="11px" runat="server" AutoGenerateColumns="False" CssClass="table"
                                                HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                OnRowCommand="grdDatosProductos_RowCommand" Width="100%">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod.Prod.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodigoProductoGRDDATPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Descripción">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescripcionGRDDATPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="# Cuenta">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNumeroCuentaGRDDATPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_numero_cuenta")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Saldo Disponible">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSaldoDisponibleGRDDATPROD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "cuen_saldo_disp")%> '></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="VALOR">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtValorProdGRDDATPROD" CssClass="EstiloDerecha" Width="90px" AutoPostBack="true" OnTextChanged="txtValorProdGRDDATPROD_TextChanged" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_GARANTIA")%> '></asp:TextBox>
                                                            <asp:FilteredTextBoxExtender ID="txtValorProdGRDDATPROD_FilteredTextBoxExtender6" TargetControlID="txtValorProdGRDDATPROD"
                                                                FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                            </asp:FilteredTextBoxExtender>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Observaciones">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObsrvacionesGRDDATPROD" Width="400px" TextMode="MultiLine" Height="50px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                        <ItemStyle ForeColor="#CC3300" />
                                                    </asp:ButtonField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </div>



                    <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtenderDG" runat="server"
                        CancelControlID="btnCancelDG" Drag="true" OkControlID="btnOkayDG"
                        PopupControlID="PanelDG" TargetControlID="LinkButton5">
                    </asp:ModalPopupExtender>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkayDG" value="Done" type="button" />
                        <input id="btnCancelDG" value="Cancel" type="button" />
                    </div>

                    <div id="PanelDG" style="display: none;">
                        <iframe id="IframeDG" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>


                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkLN" value="Done" type="button" />
                        <input id="btnCancelLN" value="Cancel" type="button" />
                    </div>
                    <asp:Button ID="Button11" runat="server" Text="Button" Style="display: none" />
                    <div id="Panel11" style="display: none;">
                        <iframe id="Iframe6"
                            frameborder="0"
                            src="LugaresPopup2.aspx?"
                            scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>

                    <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelGO" Drag="true"
                        OkControlID="btnOkayGO" PopupControlID="pnlBuscar"
                        TargetControlID="lnkBuscar">
                    </asp:ModalPopupExtender>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkayGO" value="Done" type="button" />
                        <input id="btnCancelGO" value="Cancel" type="button" />
                    </div>
                    <div id="pnlBuscar" style="display: none;">
                        <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>

                    <asp:LinkButton ID="LinkButton1" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                        CancelControlID="btnCancelDGS" Drag="true" OkControlID="btnOkayDGS"
                        PopupControlID="PanelDGS" TargetControlID="LinkButton1">
                    </asp:ModalPopupExtender>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkayDGS" value="Done" type="button" />
                        <input id="btnCancelDGS" value="Cancel" type="button" />
                    </div>

                    <div id="PanelDGS" style="display: none;">
                        <iframe id="IframeDGS" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>

                    <asp:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCanceli" Drag="true" OkControlID="btnOkayi" OnCancelScript="Cancelar();"
                        OnOkScript="NewExpanseOkayCO();" PopupControlID="PanelCodeudor" TargetControlID="btnBuscaCodeudor">
                    </asp:ModalPopupExtender>
                    <input id="Hiddeni" type="hidden" />

                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkayi" value="Done" type="button" />
                        <input id="btnCanceli" value="Cancel" type="button" />
                    </div>

                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkayG" value="Done" type="button" />
                        <input id="btnCancelG" value="Cancel" type="button" />
                    </div>

                    <div id="PanelCodeudor" style="display: none;">
                        <iframe id="iframeCodeudor" frameborder="0" src="../ListadoSocioPopupIngre.aspx?tipo=1&producto=1&moneda=1&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>

                    
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
