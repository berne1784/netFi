<%@ Page Language="C#" Title="Carga Masiva" MasterPageFile="~/principal.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="CargaMasiva.aspx.cs" Inherits="CargaMasiva" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .table-header {
            z-index: 10000000
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="108000" runat="server">
    </asp:ScriptManager>
    <script type="text/javascript"> 
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
            setScrollPosOnu();
            setScrollPosEmpresasFantasma();

        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
        }

        function saveScrollPosOnu() {
            document.getElementById("<%=scrollPosOnu.ClientID%>").value = document.getElementById("divScrollOnu").scrollTop;
        }

        function setScrollPosOnu() {
            document.getElementById("divScrollOnu").scrollTop = document.getElementById("<%=scrollPosOnu.ClientID%>").value;
        }
        function saveScrollPosEmpresasFantasma() {
            document.getElementById("<%=scrollPosEmpresasFantasma.ClientID%>").value = document.getElementById("divScrollEmpresasFantasma").scrollTop;
        }

        function setScrollPosEmpresasFantasma() {
            document.getElementById("divScrollEmpresasFantasma").scrollTop = document.getElementById("<%=scrollPosOnu.ClientID%>").value;
        }
        function saveScrollPosSentenciados() {
            document.getElementById("<%=scrollPosEmpresasFantasma.ClientID%>").value = document.getElementById("divScrollSentenciados").scrollTop;
        }

        function setScrollosSentenciados() {
            document.getElementById("divScrollSentenciados").scrollTop = document.getElementById("<%=scrollPosEmpresasFantasma.ClientID%>").value;
        }
        function saveScrollPosPeps() {
            document.getElementById("<%=scrollPosPeps.ClientID%>").value = document.getElementById("divScrollPeps").scrollTop;
        }

        function setScrollosPeps) {
            document.getElementById("divScrollPeps").scrollTop = document.getElementById("<%=scrollPosPeps.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosOnu" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosEmpresasFantasma" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosSentenciados" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosPeps" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10">
                <div class="col-10">
                    <asp:FileUpload ID="FileUpload" runat="server" Width="400px" />
                    <asp:Button ID="btnImportarArchivo" runat="server" OnClick="btnImportarArchivo_Click" Text="Importar Archivo" />
                       <asp:Label ID="lblVerificacionDeDatosCargados" runat="server" BackColor="Red"></asp:Label>
                </div>
            </div>
            </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImportarArchivo" />
        </Triggers>
    </asp:UpdatePanel>

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" Height="80%" Width="100%" CssClass="tabs flex flex-wrap col-10" OnActiveTabChanged="TabContainer1_ActiveTabChanged" AutoPostBack="true">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="CARGA MASIVA OFAC" Height="80%">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                            <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                <asp:RadioButton ID="rdbNombreOfac" GroupName="Group3" Text="Nombres" Value="RD" runat="server" CssClass="col-1" />
                                <asp:TextBox ID="txtBuscarOfac" runat="server" CssClass="col-2"></asp:TextBox>
                                <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <asp:Button ID="btnBuscarOfac" runat="server" OnClick="btnBuscarOfac_Click" Text="Buscar" CssClass="col-5" />
                                </div>
                                <br />
                                <asp:Label ID="lblVerificacionOfac" runat="server" BackColor="Red"></asp:Label>
                                <br />
                            </div>
                        </div> 

                          <asp:Panel ID="pnlOfac" runat="server" Visible="false">
                              <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                  <div class="col-6 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                      <div class="col-6 flex flex-wrap">
                                          <asp:Label ID="Label10" runat="server" CssClass="col-2" Text="Nombre:"></asp:Label>
                                          <asp:TextBox ID="txtNombreOfacIngreso" runat="server" CssClass="col-4"></asp:TextBox>
                                      </div>
                                      <div class="col-6 flex flex-wrap" style="margin-top: 1%">
                                          <asp:Label ID="Label7" runat="server" CssClass="col-2" Text="Pais:"></asp:Label>
                                          <asp:TextBox ID="txtPaisOfacIngreso" runat="server" CssClass="col-4"></asp:TextBox>
                                      </div>
                                      <div class="col-6 flex flex-wrap" style="margin-top: 1%">
                                          <asp:Label ID="Label11" runat="server" CssClass="col-2" Text="Detalle:"></asp:Label>
                                          <asp:TextBox ID="txtDetalleConsultaOfacIngreso" runat="server" CssClass="col-4" TextMode="MultiLine"></asp:TextBox>
                                      </div>
                                      <div class="col-6 flex flex-wrap  flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 1%">
                                          <asp:Button ID="btnActualizarOfac" runat="server" CssClass="col-2" Text="Actualizar" OnClick="btnActualizarOfac_Click"/>
                                      </div>

                                  </div>
                              </div>
                        </asp:Panel>
                        <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 100%; overflow: auto; overflow-x: scroll; overflow-y: scroll;" usesubmitbehavior="false">
                            <asp:GridView ID="grdDatosXml" AutoGenerateColumns="false" Width="100%" Height="70%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdDatosXml_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Numero Registro">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumeroRegistro" runat="server" Text='<%# Eval("NUMERO_REGISTRO").ToString().Trim() %>' Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("NOMBRE").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="País">
                                        <ItemTemplate>
                                            <asp:TextBox ID="textPais" runat="server" Text='<%# Eval("PAIS").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Codigo Persona">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCodigoTipoPersona" runat="server" Text='<%# Eval("CODIGO_TIPO_PERSONA").ToString().Trim() %>' Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Detalle Consulta">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDetalleConsulta" runat="server" Text='<%# Eval("DETALLE_CONSULTA").ToString().Trim() %>' Style="width: 25rem; height: 5rem;" TextMode="MultiLine"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:ButtonField CommandName="Seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CARGA MASIVA ONU" Height="80%">

                    <ContentTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                        <asp:RadioButton ID="rdNumeroIdentificacion" GroupName="Group1" Text="Identificacion" Value="RI" runat="server" CssClass="col-1" />
                                        <asp:RadioButton ID="rdNombre" GroupName="Group1" Text="Nombres" Value="RD" runat="server" CssClass="col-1" />
                                        <asp:TextBox ID="txtBuscar" runat="server" CssClass="col-2"></asp:TextBox>
                                        <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                            <asp:Button ID="btnBuscarPersonasOnu" runat="server" OnClick="btnBuscarPersonasOnu_Click" Text="Buscar" CssClass="col-5" />
                                        </div>
                                        <br />
                                        <asp:Label ID="lblVerificacionDatoExistenteOnu" runat="server" BackColor="Red"></asp:Label>
                                        <br />
                                    </div>
                                </div>
                                <asp:Panel ID="PnlCargarCampos" runat="server" Visible="false">
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                        <div class="col-8 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                            <div class="col-8 flex flex-wrap">
                                                <asp:Label ID="lblNombre" runat="server" CssClass="col-1 txt-align-center" Text="P.Nombre:"></asp:Label>
                                                <asp:TextBox ID="txtPrimerNombreIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                                <asp:Label ID="Label1" runat="server" CssClass="col-1 txt-align-center" Text="S.Nombre:"></asp:Label>
                                                <asp:TextBox ID="txtSegundoNombreIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                            </div>
                                            <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                                <asp:Label ID="Label2" runat="server" CssClass="col-1 txt-align-center" Text="T.Nombre:"></asp:Label>
                                                <asp:TextBox ID="txtTercerNombreIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                                <asp:Label ID="Label3" runat="server" CssClass="col-1 txt-align-center" Text="C.Nombre:"></asp:Label>
                                                <asp:TextBox ID="txtCuartoNombreIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                            </div>
                                            <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                                <asp:Label ID="Label21" runat="server" CssClass="col-1 txt-align-center" Text="Fecha Ingreso:"></asp:Label>
                                                <asp:TextBox ID="txtFechaIngresoI" runat="server" CssClass="col-3"></asp:TextBox>
                                                <asp:Label ID="Label22" runat="server" CssClass="col-1 txt-align-center" Text="Nacionalidad:"></asp:Label>
                                                <asp:TextBox ID="txtNacionalidadIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                            </div>
                                            <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                                <asp:Label ID="Label23" runat="server" CssClass="col-1 txt-align-center" Text="Identificacion:"></asp:Label>
                                                <asp:TextBox ID="txtIdentificacionOnuIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                                <asp:Label ID="Label24" runat="server" CssClass="col-1 txt-align-center" Text="Fecha Nacimiento:"></asp:Label>
                                                <asp:TextBox ID="txtFechaNacimientoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                            </div>
                                            <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                                <asp:Label ID="Label25" runat="server" CssClass="col-1 txt-align-center" Text="L.Nacimiento:"></asp:Label>
                                                <asp:TextBox ID="txtLugarNacimientoOnuIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                                <asp:Label ID="Label26" runat="server" CssClass="col-1 txt-align-center" Text="Titulo:"></asp:Label>
                                                <asp:TextBox ID="txtTituloOnuIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                            </div>
                                            <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                                <asp:Label ID="Label6" runat="server" CssClass="col-1 txt-align-center" Text="Direccion:"></asp:Label>
                                                <asp:TextBox ID="txtDireccionIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                                <asp:Label ID="Label5" runat="server" CssClass="col-1 txt-align-center" Text="Alias:"></asp:Label>
                                                <asp:TextBox ID="txtAliasIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                            </div>
                                            <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                                <asp:Label ID="Label4" runat="server" CssClass="col-1 txt-align-center" Text="Comentario:"></asp:Label>
                                                <asp:TextBox ID="txtComentarioIngreso" runat="server" CssClass="col-3" TextMode="MultiLine"></asp:TextBox>
                                                <div class="col-4">
                                                </div>
                                            </div>
                                            <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 1%">
                                                <asp:Button ID="btnActualizarRegistro" runat="server" Text="Actualizar" OnClick="btnActualizarRegistro_Click" />
                                            </div>

                                        </div>

                                    </div>
                                </asp:Panel>
                                <div id="divScrollOnu" class="tablaFija" onscroll="saveScrollPosOnu();" style="height: 100%; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px" usesubmitbehavior="false">
                                    <asp:GridView ID="grdDatosXmlOnu" AutoGenerateColumns="false" Width="100%" Height="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdDatosXmlOnu_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="N.Referencia">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumeroReferencia" runat="server" Text='<%# Eval("NUMERO_REFERENCIA").ToString().Trim() %>' Enabled="false"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="P.Nombre">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtPrimerNombre" runat="server" Text='<%# Eval("PRIMER_NOMBRE").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="S.Nombre">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtSegundoNombre" runat="server" Text='<%# Eval("SEGUNDO_NOMBRE").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="T.Nombre">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTercerNombre" runat="server" Text='<%# Eval("TERCER_NOMBRE").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.Nombre">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCuartoNombre" runat="server" Text='<%# Eval("CUARTO_NOMBRE").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comentario">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtComentario" runat="server" TextMode="MultiLine" Text='<%# Eval("COMENTARIO").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="F.Ingreso">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtFechaIngreso" runat="server" Text='<%# Eval("FECHA_INGRESO_LISTA").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Nacionalidad">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNacionalidad" runat="server" Text='<%# Eval("NACIONALIDAD").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Identificacion">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtIdentificacion" runat="server" Text='<%# Eval("DOCUMENTO_IDENTIFICACION").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="F.Nacimiento">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtFechaNacimiento" runat="server" Text='<%# Eval("FECHA_NACIMIENTO").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Alias">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtAlias" runat="server" Text='<%# Eval("ALIAS").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="L.Nacimiento">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtLugarNacimiento" runat="server" Text='<%# Eval("LUGAR_NACIMIENTO").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Direccion">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtDireccion" runat="server" Text='<%# Eval("DIRECCION").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Titulo">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTitulo" runat="server" Text='<%# Eval("TITULO").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:ButtonField CommandName="Seleccionar" Text="Seleccionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="CARGA MASIVA EMPRESAS FANTASMA" Height="80%">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                            <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                <asp:RadioButton ID="rbIdentificacionEmpresasFantasma" GroupName="Group2" Text="Identificacion" Value="RI" runat="server" CssClass="col-1" />
                                <asp:RadioButton ID="rbNombresEmpresasFantasma" GroupName="Group2" Text="Nombres" Value="RD" runat="server" CssClass="col-1" />
                                <asp:TextBox ID="txtBuscarEmpresasFantasma" runat="server" CssClass="col-2"></asp:TextBox>
                                <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <asp:Button ID="btnBuscarEmpresasFantasma" runat="server" OnClick="btnBuscarEmpresasFantasma_Click" Text="Buscar" CssClass="col-5" />
                                </div>
                                <br />
                                <asp:Label ID="lblVerificacionEmpresasFantasma" runat="server" BackColor="Red"></asp:Label>
                                <br />
                            </div>
                        </div>
                        <asp:Panel ID="panelEmpresasFantasma" runat="server" Visible="false">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                <div class="col-8 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                        <asp:Label ID="Label8" runat="server" CssClass="col-2 txt-align-center" Text="Identificacion:"></asp:Label>
                                        <asp:TextBox ID="txtIdentificacionEmpresaFantasmaIngreso" runat="server" CssClass="col-2"></asp:TextBox>
                                        <asp:Label ID="Label9" runat="server" CssClass="col-2 txt-align-center" Text="Nombre:"></asp:Label>
                                        <asp:TextBox ID="txtNombreEmpresaFanstamaIngreso" runat="server" CssClass="col-2"></asp:TextBox>
                                    </div> 
                                    <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 1%">
                                        <br />
                                        <asp:Button ID="btnActualizarEmpresasFantasma" runat="server" Text="Actualizar" OnClick="btnActualizarEmpresasFantasma_Click" />
                                    </div>

                                </div>

                            </div>
                        </asp:Panel>
                        <div id="divScrollEmpresasFantasma" class="tablaFija" onscroll="saveScrollPosEmpresasFantasma();" style="height: 100%; overflow: auto; overflow-x: scroll; overflow-y: scroll;" usesubmitbehavior="false">
                            <asp:GridView ID="grCargaMasivaEmpresasFantasma" AutoGenerateColumns="false" Width="100%" Height="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grCargaMasivaEmpresasFantasma_RowCommand">
                                <Columns>

                                    <asp:TemplateField HeaderText="Numero registro">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNumeroRegistro" runat="server" Text='<%# Eval("numero_registro").ToString().Trim()%>' Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ruc">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRuc" runat="server" Text='<%# Eval("ruc").ToString().Trim()%>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Razon Social">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRazonSocial" runat="server" Text='<%# Eval("razon_social").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="Seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="CARGA MASIVA SENTENCIADOS" Height="80%">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                            <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                <asp:RadioButton ID="rdIdentificacionSen" GroupName="Group4" Text="Identificacion" Value="RD" runat="server" CssClass="col-1" />
                                <asp:RadioButton ID="rdNombresSentenciado" GroupName="Group4" Text="Nombres" Value="RD" runat="server" CssClass="col-1" />
                                <asp:TextBox ID="txtBuscarSentenciado" runat="server" CssClass="col-2"></asp:TextBox>
                                <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <asp:Button ID="btnBuscarSentenciado" runat="server" OnClick="btnBuscarSentenciado_Click" Text="Buscar" CssClass="col-5" />
                                </div>
                                <br />
                                <asp:Label ID="lblValidacionSentenciados" runat="server" BackColor="Red"></asp:Label>
                                <br />
                            </div>
                        </div>

                        <asp:Panel runat="server" ID="pnlSentenciados" Visible="false">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                <div class="col-8 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <div class="col-8 flex flex-wrap">
                                        <asp:Label ID="Label12" runat="server" CssClass="col-1 txt-align-center" Text="Identificacion:"></asp:Label>
                                        <asp:TextBox ID="txtIdentificacionSentenciadoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                        <asp:Label ID="Label13" runat="server" CssClass="col-1 txt-align-center" Text="Nombres:"></asp:Label>
                                        <asp:TextBox ID="txtNombreSentenciadoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                    <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                        <asp:Label ID="Label14" runat="server" CssClass="col-1 txt-align-center" Text="Apellidos:"></asp:Label>
                                        <asp:TextBox ID="txtApellidosSentenciadoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                        <asp:Label ID="Label15" runat="server" CssClass="col-1 txt-align-center" Text="Nacionalidad:"></asp:Label>
                                        <asp:TextBox ID="txtNacionalidadSentenciadoIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>

                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 1%">
                                        <asp:Button ID="btnActualizarSentenciado" runat="server" Text="Actualizar" OnClick="btnActualizarSentenciado_Click" />
                                    </div>

                                </div>
                        </asp:Panel>
                           <div id="divScrollSentenciados" class="tablaFija" onscroll="saveScrollPosSentenciados();" style="height: 100%; overflow: auto; overflow-x: scroll; overflow-y: scroll;" usesubmitbehavior="false">
                            <asp:GridView ID="grdSentenciados" AutoGenerateColumns="false" Width="100%" Height="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Identificacion">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtIdentificacionSentenciado" runat="server" Text='<%# Eval("identificacion").ToString().Trim()%>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombres">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNombresSentenciado" runat="server" Text='<%# Eval("nombres").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="Apellidos">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtApellidosSentenciado" runat="server" Text='<%# Eval("apellidos").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField> 
                                    
                                    <asp:TemplateField HeaderText="Nacionalidad">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNacionalidadSentenciado" runat="server" Text='<%# Eval("nacionalidad").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="CARGA MASIVA PEPS" Height="80%">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                            <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">

                                <asp:RadioButton ID="rdbIdentificacionPeps" GroupName="Group7" Text="Identificacion" Value="RI" runat="server" CssClass="col-1" />
                                <asp:RadioButton ID="rdbNombresPeps" GroupName="Group7" Text="Nombres" Value="RD" runat="server" CssClass="col-1" />
                                <asp:TextBox ID="txtBuscarPeps" runat="server" CssClass="col-2"></asp:TextBox>
                                <div class="col-3 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <asp:Button ID="btnBuscarPeps" runat="server" OnClick="btnBuscarPeps_Click" Text="Buscar" CssClass="col-5" />
                                </div>
                            </div>
                        </div>

                        <asp:Panel runat="server" ID="panelPeps" Visible="false">
                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                <div class="col-8 caja flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center">
                                    <div class="col-8 flex flex-wrap">
                                        <asp:Label ID="Label18" runat="server" CssClass="col-1 txt-align-center" Text="Nombres:"></asp:Label>
                                        <asp:TextBox ID="txtNombresPepsIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                        <asp:Label ID="Label16" runat="server" CssClass="col-1 txt-align-center" Text="Estado:"></asp:Label>
                                        <asp:TextBox ID="txtEstadoPepsIngreso" runat="server" CssClass="col-3" MaxLength="1"></asp:TextBox>
                                    </div>
                                    <div class="col-8 flex flex-wrap" style="margin-top: 1%">
                                        <asp:Label ID="Label19" runat="server" CssClass="col-1 txt-align-center" Text="D.Puesto:"></asp:Label>
                                        <asp:TextBox ID="txtDePuestoPepsIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                        <asp:Label ID="Label20" runat="server" CssClass="col-1 txt-align-center" Text="Entidad:"></asp:Label>
                                        <asp:TextBox ID="txtEntidadPepsIngreso" runat="server" CssClass="col-3"></asp:TextBox>
                                    </div>
                                    <div class="col-8 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 1%">
                                        <asp:Button ID="btnActualizarPeps" runat="server" Text="Actualizar" OnClick="btnActualizarPeps_Click" />
                                    </div>

                                </div>
                        </asp:Panel>
                           <div id="divScrollPeps" class="tablaFija" onscroll="saveScrollPosPeps();" style="height: 100%; overflow: auto; overflow-x: scroll; overflow-y: scroll;" usesubmitbehavior="false">
                            <asp:GridView ID="grdPeps" AutoGenerateColumns="false" Width="100%" Height="100%" CssClass="table" EmptyDataText="No se ha encontrado ningun registro..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdPeps_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Identificacion">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtIdentificacionPeps" runat="server" Text='<%# Eval("cedula_ruc").ToString().Trim()%>' Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombres">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNombresPeps" runat="server" Text='<%# Eval("apellidos_nombres").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="De.Puesto">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDePuestoPeps" runat="server" Text='<%# Eval("denominacion_puesto").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField> 
                                    
                                    <asp:TemplateField HeaderText="Entidad">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtEntidadPeps" runat="server" Text='<%# Eval("entidad").ToString().Trim() %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="Estado">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtEstadoPeps" runat="server" Text='<%# Eval("estado").ToString().Trim() %>' MaxLength="1"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="Seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

            </asp:TabContainer>

            <div class="col-10 flex flex-just-center">
                <asp:Button ID="btnGuardarCargaMasiva" runat="server" Text="Guardar Carga Masiva" OnClick="btnGuardarCargaMasiva_Click" Visible="false"/>
                <asp:Button ID="btnActualizarDatosCargaMasiva" runat="server" Text="Actualiza Carga Masiva" OnClick="btnActualizarDatosCargaMasiva_Click" />
            </div>
</asp:Content>
