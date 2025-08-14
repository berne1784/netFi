<%@ Page Language="C#" Title="Mensajes del Usuario" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MensajesUsuarios.aspx.cs" Inherits="Mantenimiento_MensajesUsuarios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosUsuarios();
            setScrollPosMensajes();
        }

        function saveScrollPosUsuarios() {
            try {
                document.getElementById("<%=scrollPosUsuarios.ClientID%>").value = document.getElementById("divUsuarios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosUsuarios() {
            try {
                document.getElementById("divUsuarios").scrollTop =
                   document.getElementById("<%=scrollPosUsuarios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************************
        //*******************************************************
        function saveScrollPosMensajes() {
            try {
                document.getElementById("<%=scrollPosMensajes.ClientID%>").value = document.getElementById("divMensajes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosMensajes() {
            try {
                document.getElementById("divMensajes").scrollTop = document.getElementById("<%=scrollPosMensajes.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosUsuarios" name="scrollPosUsuarios" value="0" runat="server" />
    <input type="hidden" id="scrollPosMensajes" name="scrollPosMensajes" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INGRESO DE MENSAJES">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label1" runat="server" Text="USUARIOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-just-center">
                                    <div class="col-3">
                                        <asp:Label ID="Label5" runat="server" Text="Busqueda de Usuarios"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblTIpoConsulta" runat="server" CssClass="txt-small" OnSelectedIndexChanged="rblTIpoConsulta_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Selected="True" Value="T">Todos</asp:ListItem>
                                            <asp:ListItem Value="D">Proceso</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="Label2" runat="server" Text="Proceso"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodDepartamento" Enabled="false" CssClass="col-2" runat="server"></asp:TextBox>
                                        <asp:DropDownList ID="ddlDepartamento" CssClass="col-7" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-4">
                                        <br />
                                        <asp:CheckBox ID="chkSelecTodosUsuarios" Text="Selecciona todos los Usuarios" CssClass="txt-small" TextAlign="Left" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecTodosUsuarios_CheckedChanged" />
                                    </div>
                                    
                                </div>

                                <div id="divUsuarios" onscroll="saveScrollPosUsuarios();" class="tablaFija" style="height: 380px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdUsuarios" runat="server" CssClass="table" EmptyDataText="No hay Datos..." AutoGenerateColumns="False"
                                        Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cod. Usuario B.D." Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodUsuBDGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO_BD")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_USUARIO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nombres Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombresUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_USUARIO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Ced. Usuario">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCedulaUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CEDULA")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Cargo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CARGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Dep.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDepCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DEP_CODIGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nom. Usuario" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNombreUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_NOMBRES")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Ape. Usuario" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblApellidoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_APELLIDOS")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cargo Usuario" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCargoUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CARGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dir. Usuario" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDirUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_DIRECCION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Telef. Usuario" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTelefUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_TELEFONO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Email" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUsuEmailGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "EMAIL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Creación" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaCreacionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_FECHA_CREACION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha Expiración" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFechaExpiracionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_FECHA_EXPIRACION")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod. Sucursal" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodSucursalGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SUCURSAL")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo.Usu." Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoInstitucionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_USUARIO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="S">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSeleccionaGRDUSU" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDUSU_CheckedChanged" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label4" runat="server" Text="INGRESO DE MENSAJES" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label3" runat="server" Text="Mensaje:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtMensaje" runat="server" TextMode="MultiLine" Height="100px" CssClass="col-10"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                                    </div>
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="MENSAJES RECIBIDOS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-just-end">
                            <asp:CheckBox ID="chkSeleccionaTodoMensajes" Text="Seleccionar Todo" TextAlign="Left" CssClass="txt-small" Style="margin-right: 23px" AutoPostBack="true" OnCheckedChanged="chkSeleccionaTodoMensajes_CheckedChanged" runat="server" />
                        </div>
                        <div>
                            <div id="divMensajes" onscroll="saveScrollPosMensajes();" class="tablaFija" style="height: 360px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdMensaje" runat="server" Width="100%"
                                    HeaderStyle-CssClass="table-header tableHeader color-white txt-small bg-high-blue"
                                    AutoGenerateColumns="False" CssClass="table" EmptyDataText="No hay mensajes...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código Mensaje">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMensajeGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MENSAJE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fec.Sis Envia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaSistemaEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_SISTEMA_ENVIA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario Envia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO_ENVIA") %>'></asp:Label>
                                                <asp:Label ID="lblNombreUsuarioEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_ENVIA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Mensaje">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMensajeGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MENSAJE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionaGRDMEN" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaGRDMEN_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-10 flex flex-just-center">
                            <div class="col-2 caja">
                                <asp:Button ID="btnGuardarEstado" CssClass="col-10" runat="server" Text="Guardar" OnClick="btnGuardarEstado_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
