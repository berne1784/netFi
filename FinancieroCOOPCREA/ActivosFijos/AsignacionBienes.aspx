<%@ Page Language="C#" Title="Recepción de Activos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="AsignacionBienes.aspx.cs" Inherits="ActivosFijos_AsignacionBienes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkm()
        { }

        function Cancelarm()
        { }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtNumDocBusqueda.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function Cancelari() {
        }

        function NewExpanseOkayf() {
            document.getElementById('<%=txtNumeroSolcitud.ClientID %>').value = window.parent.document.getElementById('HiddenNS').value;
            document.getElementById('<%=txtIDNumeroSolicitud.ClientID %>').value = window.parent.document.getElementById('Hiddenid').value;
            document.getElementById('<%=txtIDAsignacion.ClientID %>').value = window.parent.document.getElementById('HiddenIDA').value;
            document.getElementById('<%=txtCodigoUsuarioDestino.ClientID %>').value = window.parent.document.getElementById('HiddenCU').value;
            __doPostBack("<%= txtNumeroSolcitud.UniqueID %>", "");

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
            setScrollPosBienesAsignar();
            setScrollPosBienesUsuario();
        }
        //*******************************
        function saveScrollPosBienesAsignar() {
            try {
                document.getElementById("<%=scrollPosBienesAsignar.ClientID%>").value = document.getElementById("divBienesAsignar").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesAsignar() {
            try {
                document.getElementById("divBienesAsignar").scrollTop = document.getElementById("<%=scrollPosBienesAsignar.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesUsuario() {
            try {
                document.getElementById("<%=scrollPosBienesUsuario.ClientID%>").value = document.getElementById("divBienesUsuario").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesUsuario() {
            try {
                document.getElementById("divBienesUsuario").scrollTop = document.getElementById("<%=scrollPosBienesUsuario.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************
    </script>
    <input type="hidden" id="scrollPosBienesAsignar" name="scrollPosBienesAsignar" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesUsuario" name="scrollPosBienesUsuario" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Recepción de Activos Bienes de Control" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label12" runat="server" Text="Ingreso de Datos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="# Documento: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblNumDocumento" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            <asp:TextBox ID="txtNumDocBusqueda" runat="server" AutoPostBack="true" Style="display: none"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="# Solicitud: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNumeroSolcitud" AutoPostBack="true" OnTextChanged="txtNumeroSolcitud_TextChanged" runat="server" CssClass="col-8"></asp:TextBox>
                            <asp:Button ID="btnBuscarSolcitudCompra" runat="server" Text="..." OnClick="btnBuscarSolcitudCompra_Click" />
                        </div>
                        <div style="display: none">
                            <asp:TextBox ID="txtIDNumeroSolicitud" runat="server" Style="display: none"></asp:TextBox>
                            <asp:TextBox ID="txtIDAsignacion" runat="server" Style="display: none"></asp:TextBox>
                            <asp:TextBox ID="txtCodigoDepDestino" runat="server" Style="display: none"></asp:TextBox>
                            <asp:TextBox ID="txtCodigoUsuarioDestino" runat="server" Style="display: none"></asp:TextBox>

                            <input id="HiddenNS" type="hidden" />
                            <input id="Hiddenid" type="hidden" />
                            <input id="HiddenIDA" type="hidden" />
                            <input id="HiddenCU" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Fecha: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFecha" runat="server" Enabled="False" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Usuario: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodUsuario" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlUsuarios" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Sucursal: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodSucursal" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucursales" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlSucursales_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Departamento: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodDep" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged" CssClass="col-7" Enabled="False"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtObservaciones" runat="server" Height="60px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="440px"
                        Width="100%" CssClass="tabs flex flex-wrap col-10" style="margin-top:5px">
                        <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CONFIDENCIALIDAD">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2" style="border-bottom:1px solid #c2c2c2; margin-bottom:5px">
                                        <asp:Label ID="Label11" runat="server" Text="Nivel" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-2" style="border-bottom:1px solid #c2c2c2; margin-bottom:5px">
                                        <asp:Label ID="Label25" runat="server" Text="Clasificación" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-6" style="border-bottom:1px solid #c2c2c2; margin-bottom:5px">
                                        <asp:Label ID="Label26" runat="server" Text="Riesgo" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label13" runat="server" Text="7"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label14" runat="server" Text="CRÍTICO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label15" runat="server" Text="La divulgación no autorizada de la información además de tener un efecto legal o económico,  retrasa las funciones de los procesos y afecta  la continuidad del negocio."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #FF8000">
                                        <asp:Label ID="Label16" runat="server" Text="5"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #FF8000">
                                        <asp:Label ID="Label17" runat="server" Text="ALTO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #FF8000">
                                        <asp:Label ID="Label18" runat="server" Text="La divulgación no autorizada de la información además de tener un efecto legal o económico,  retrasa las funciones de los procesos."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #f6f105">
                                        <asp:Label ID="Label19" runat="server" Text="3"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #f6f105">
                                        <asp:Label ID="Label20" runat="server" Text="MEDIO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #f6f105">
                                        <asp:Label ID="Label21" runat="server" Text="La divulgación de la información  tiene  un efecto legal o económico para la institución. "></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label22" runat="server" Text="1"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label23" runat="server" Text="BAJO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label24" runat="server" Text="La divulgación de la información no tiene ningún efecto para la institución. "></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="INTEGRIDAD">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label27" runat="server" Text="Nivel" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-2" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label28" runat="server" Text="Clasificación" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-6" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label29" runat="server" Text="Riesgo" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label30" runat="server" Text="7"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label31" runat="server" Text="CRÍTICO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label32" runat="server" Text="La destrucción o modificación no autorizada de la información además de tener un efecto legal o económico,  retrasa las funciones de los procesos y afecta  la continuidad del negocio."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #FF8000">
                                        <asp:Label ID="Label33" runat="server" Text="5"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #FF8000">
                                        <asp:Label ID="Label34" runat="server" Text="ALTO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #FF8000">
                                        <asp:Label ID="Label35" runat="server" Text="La destrucción o modificación no autorizada de la información además de tener un efecto legal o económico,  retrasa las funciones de los procesos."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #f6f105">
                                        <asp:Label ID="Label36" runat="server" Text="3"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #f6f105">
                                        <asp:Label ID="Label37" runat="server" Text="MEDIO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #f6f105">
                                        <asp:Label ID="Label38" runat="server" Text="La destrucción o modificación de la información tiene  un efecto legal o económico para la institución."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label39" runat="server" Text="1"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label40" runat="server" Text="BAJO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label41" runat="server" Text="La destrucción o modificación de la información no tiene ningún efecto para la institución."></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>

                        <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="DISPONIBILIDAD">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label42" runat="server" Text="Nivel" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-2" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label43" runat="server" Text="Clasificación" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                    <div class="col-6" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label44" runat="server" Text="Riesgo" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label45" runat="server" Text="7"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label46" runat="server" Text="CRÍTICO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #fb5b39">
                                        <asp:Label ID="Label47" runat="server" Text="La interrupción al acceso de la información además de tener un efecto legal o económico,  retrasa las funciones de los procesos y afecta  la continuidad del negocio dado al uso de información clasificada como confidencial y extrictamente confidencial."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #FF8000">
                                        <asp:Label ID="Label48" runat="server" Text="5"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #FF8000">
                                        <asp:Label ID="Label49" runat="server" Text="ALTO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #FF8000">
                                        <asp:Label ID="Label50" runat="server" Text="La interrupción al acceso de la información además de tener un efecto legal o económico,  retrasa las funciones de los procesos."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #f6f105">
                                        <asp:Label ID="Label51" runat="server" Text="3"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #f6f105">
                                        <asp:Label ID="Label52" runat="server" Text="MEDIO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #f6f105">
                                        <asp:Label ID="Label53" runat="server" Text="La interrupción al acceso de la información tiene  un efecto legal o económico para la institución."></asp:Label>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap">
                                    <div class="col-2 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label54" runat="server" Text="1"></asp:Label>
                                    </div>
                                    <div class="col-2 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label55" runat="server" Text="BAJO"></asp:Label>
                                    </div>
                                    <div class="col-6 caja" style="background: #9cfd28">
                                        <asp:Label ID="Label56" runat="server" Text="La interrupción al acceso de la información no tiene ningún efecto para la institución."></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:TabPanel>
                     
                    </asp:TabContainer>
                </div>

                <div class="col-6 caja">
                    <div style="display: none">
                        <input id="Hidden1" type="hidden" />
                        <asp:Label ID="lblNewMod" runat="server" Visible="False"></asp:Label>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label8" runat="server" Text="Activos por Asignar" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <!--CAMBIOS ACTIVOS-->
                        <div class="col-2 caja">
                            <asp:CheckBox ID="chkSeleccionaTodo" Visible="false" Text="Seleccionar Todo" CssClass="txt-small" AutoPostBack="true" OnCheckedChanged="chkSeleccionaTodo_CheckedChanged" runat="server" />

                            <asp:Button ID="btnSeleccionarTodo" runat="server" Text="Seleccionar todo" CssClass="col-10" OnClick="btnSeleccionarTodo_Click" />

                        </div>
                        
                        <div class="col-8 flex flex-just-center flex-align-content-center flex-align-items-center">
                            <asp:RadioButtonList ID="rblActivosBienesControl" CssClass="txt-medium col-5"  Font-Bold="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblActivosBienesControl_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                <asp:ListItem Selected="True" Value="A"><b>Activos</b></asp:ListItem>
                                <asp:ListItem Value="B"><b>Bienes de Control</b></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <!--FIN CAMBIOS ACTIVOS-->
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divBienesAsignar" onscroll="saveScrollPosBienesAsignar();" class="tablaFija" style="height: 480px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdBienesAsignar" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" OnRowDataBound="grdBienesAsignar_RowDataBound" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ESTADOS">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlEstadosGRD" AppendDataBoundItems="true" runat="server"></asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObsGRD" runat="server" Enabled="false" TextMode="MultiLine" Height="50px" Text='<%# DataBinder.Eval(Container.DataItem, "ab_observaciones") %>'></asp:TextBox>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Valor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienValorGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ubicación">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlUbicacionGRD" AppendDataBoundItems="true" runat="server"></asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Confiden.">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlConfidencialidadGRD" Text='<%# DataBinder.Eval(Container.DataItem, "confidencialidad") %>' Enabled="false" AppendDataBoundItems="true" runat="server">
                                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                                <asp:ListItem Value="1">Baja</asp:ListItem>
                                                <asp:ListItem Value="3">Media</asp:ListItem>
                                                <asp:ListItem Value="5">Alta</asp:ListItem>
                                                <asp:ListItem Value="7">Crítico</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Integridad">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlIntegridadGRD" Enabled="false" Text='<%# DataBinder.Eval(Container.DataItem, "integridad") %>' AppendDataBoundItems="true" runat="server">
                                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                                <asp:ListItem Value="1">Baja</asp:ListItem>
                                                <asp:ListItem Value="3">Media</asp:ListItem>
                                                <asp:ListItem Value="5">Alta</asp:ListItem>
                                                <asp:ListItem Value="7">Crítico</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Disponi.">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlDisponibilidadGRD" Enabled="false" Text='<%# DataBinder.Eval(Container.DataItem, "disponibilidad") %>' AppendDataBoundItems="true" runat="server">
                                                <asp:ListItem Selected="True" Value="-1">---</asp:ListItem>
                                                <asp:ListItem Value="1">Baja</asp:ListItem>
                                                <asp:ListItem Value="3">Media</asp:ListItem>
                                                <asp:ListItem Value="5">Alta</asp:ListItem>
                                                <asp:ListItem Value="7">Crítico</asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumeroSolicitudGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "numero_solicitud")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID Doc.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienIdDocgrdGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CI_DOCUMENTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Serie">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBienSerie" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_SERIE")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Id Asignación" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIDAsignacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "id_asignacion")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Usu.Bod." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoUsuBodegueroGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usu_bodeguero")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Grupo" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGrupoDIGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "di_codigo")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <!--CAMBIOS ACTIVOS-->
                        <div style="display: none">
                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <div class="col-2 caja">
                                    <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" CssClass="col-10" />
                                </div>
                            </div>

                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                <asp:Label ID="Label9" runat="server" Text="Activos Asignados al Usuario" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div id="divBienesUsuario" onscroll="saveScrollPosBienesUsuario();" class="tablaFija" style="height: 170px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                                <asp:GridView ID="grdBieneUsuario" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" AutoGenerateColumns="False" EmptyDataText="El Usuario Seleccionado no Tiene Bienes Asignados.." OnRowCommand="grdBieneUsuario_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoEstadoGRDUS" Visible="false" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionEstadoGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ESTADO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObsGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_OBSERVACIONES")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="# Solicitud">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroSolicitudGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_SOLICITUD")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIDGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ID")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Usu.Bod." Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuBodegueroGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_usu_bodeguero")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Id Asignación" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIDAsignacionGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "id_asignacion")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Codigo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodBienGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBienDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "AB_VALOR")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID Doc.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CI_DOCUMENTO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Ubicación">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUbicacionGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "UBIC_CODIGO")%> '></asp:Label>
                                                <asp:Label ID="lblDescripcionUbicacionGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "UBIC_DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Confi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConfidencialidadGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CONFIDENCIALIDAD")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Integridad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIntegridadGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "INTEGRIDAD")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Disponi.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiponibilidadGRDUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DISPONIBILIDAD")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar" Visible="false">
                                            <ItemStyle ForeColor="Red" />
                                        </asp:ButtonField>

                                        <asp:ButtonField CommandName="foto" Text="Subir Foto" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                         <!--FIN CAMBIOS ACTIVOS-->
                    </div>
                </div>

                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        <input id="Hiddeni" type="hidden" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnDescargarPDF" runat="server" Text="Imp. PDF" OnClick="btnDescargarPDF_Click" CssClass="col-10" />
                    </div>
                </div>
            </div>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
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

            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscarActivos" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelA" Drag="true"
                OkControlID="btnOkayA" PopupControlID="pnlBuscarActivos"
                TargetControlID="lnkBuscarActivos">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayA" value="Done" type="button" />
                <input id="btnCancelA" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarActivos" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!--CARGA LA DOCUMENTOLOGIA-->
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
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnDescargarPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
