<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="datosgarante.aspx.cs" Inherits="Credito_datosgarante" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayDS() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = document.getElementById('hidCodigoSocio1').value;
            __doPostBack("<%= cmdCargaSocio.UniqueID %>", "");
        }
        function CancelarDS() {
        }
        function NewExpanseOkayLG(vari) {
            if (vari == 'GAR') {
                document.getElementById('<%=txtCodigoLugarNac.ClientID %>').value = document.getElementById('hidCodL').value;
                document.getElementById('<%=txtNombreLugar.ClientID %>').value = document.getElementById('hidNomL').value;
            }
            if (vari == 'DIRGAR') {
                document.getElementById('<%=txtDireccion.ClientID %>').value = document.getElementById('hddDireccion').value;
                document.getElementById('<%=txtDireccionNombre.ClientID %>').value = document.getElementById('hddDireccionNombre').value;
            }
            if (vari == 'CONY') {
                document.getElementById('<%=txtCodigoLugarNaciConyu.ClientID %>').value = document.getElementById('hidCodLConyu').value;
                document.getElementById('<%=txtNombreLugarConyu.ClientID %>').value = document.getElementById('hidNomLConyu').value;
            }
            if (vari == 'DIRGARCOYU') {
                document.getElementById('<%=txtDireccionConyuge.ClientID %>').value = document.getElementById('Hidden1').value;
                document.getElementById('<%=txtDireccionNombreConyuge.ClientID %>').value = document.getElementById('Hidden2').value;
            }
        }
        function CancelarLG() {
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelDG').click();
        }

        //function cancel1() {
        //    window.parent.document.getElementById('btnCancelLC').click();
        //}

        function cancel2() {
            window.parent.document.getElementById('btnCancel').click();
        }

        function CancelPopup() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function CargarAcordeon() {
            acordeon();
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-9">
                <div class="modal-header">
                    <div>
                        <div>INFORMACIÓN DEL GARANTE</div>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                </div>
                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div style="text-align: center" class="col-10">
                            Cargar Datos Socio<asp:TextBox ID="txtCodigoSocio" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                            <input id="hidCodigoSocio1" type="hidden" />
                            <asp:Button ID="cmdBuscarSocio" runat="server" Text="..." OnClick="cmdBuscarSocio_Click" />
                            <asp:Button ID="cmdCargaSocio" runat="server" Text="cargadatossocio" OnClick="cmdCargaSocio_Click" Style="display: none" />
                            <asp:Button ID="cmdGrabarDatosGarante" runat="server" Text="Grabar Datos Garante" OnClick="cmdGrabarDatosGarante_Click" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap">
                        <div style="display: none">
                            <asp:Label ID="lblCodigoGarante" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodigoSocio" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblProducto" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblMoneda" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblTipoPersona" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblCodigoCredito" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblbandera" runat="server" Visible="false"></asp:Label>
                        </div>

                    </div>
                    <div class="col-10">
                        <asp:Accordion ID="Accordion1" CssClass="col-10" Height="1100px"
                            HeaderCssClass="accordionCabecera"
                            HeaderSelectedCssClass="accordionSeleccionado"
                            ContentCssClass="accordionContenido"
                            runat="server">
                            <Panes>
                                <asp:AccordionPane ID="AccordionPane1" runat="server" CssClass="col-10">
                                    <Header>DATOS</Header>
                                    <Content>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>Código Socio Garante: 
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCodigoSocioGarante" runat="server" Font-Bold="true" Font-Size="17px"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Nombres Garante</td>
                                                <td>
                                                    <asp:TextBox ID="txtNombresGarantes" Enabled="false" runat="server" Width="250px"></asp:TextBox>
                                                    *
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Apellidos Garante</td>
                                                <td>
                                                    <asp:TextBox ID="txtApellidosGarantes" Enabled="false" runat="server" Width="250px"></asp:TextBox>
                                                    *
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Tipo de Id</td>
                                                <td>
                                                    <asp:RadioButtonList ID="optTipoId" runat="server" Enabled="false" RepeatDirection="Horizontal">
                                                        <asp:ListItem Selected="True" Value="C">Cedula</asp:ListItem>
                                                        <asp:ListItem Value="P">Passporte</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Num de Id</td>
                                                <td>
                                                    <asp:TextBox ID="txtNumId" AutoPostBack="true" Enabled="false" OnTextChanged="txtNumId_TextChanged" runat="server"></asp:TextBox>
                                                    <asp:Label ID="Label2" runat="server" Text="*"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Sexo</td>
                                                <td>
                                                    <asp:RadioButtonList ID="optSexo" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem Selected="True" Value="M">Masculino</asp:ListItem>
                                                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Fecha Nacimiento</td>
                                                <td>

                                                    <asp:TextBox ID="txtFechaNacimiento" Enabled="false" runat="server"></asp:TextBox>
                                                    * 
                                                                <asp:Label ID="Label1" runat="server" Text="DD/MM/YYYY"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Lugar Nacimiento</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoLugarNac" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombreLugar" Width="300px" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:LinkButton ID="lnkLug" OnClick="lnkLug_Click" Visible="false" runat="server">.....</asp:LinkButton>
                                                    <input id="hidCodL" type="hidden" /><input id="hidNomL" type="hidden" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Estado Civil</td>
                                                <td>
                                                    <asp:DropDownList ID="cmbEstadoCivil" runat="server" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="cmbEstadoCivil_SelectedIndexChanged">
                                                        <asp:ListItem Value="1">Casado (a)</asp:ListItem>
                                                        <asp:ListItem Value="2">Soltero (a)</asp:ListItem>
                                                        <asp:ListItem Value="3">Divorciado (a)</asp:ListItem>
                                                        <asp:ListItem Value="4">Viudo (a)</asp:ListItem>
                                                        <asp:ListItem Value="5">Union Libre</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Nivel Institucion</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoInstrucion" Enabled="false" AutoPostBack="true" OnTextChanged="txtCodigoInstrucion_TextChanged" runat="server" Width="40px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbInstruccion" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="cmbInstruccion_SelectedIndexChanged" runat="server" Width="200px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Profecion</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoProfecion" Enabled="false" AutoPostBack="true" OnTextChanged="txtCodigoProfecion_TextChanged" runat="server" Width="40px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbProfesion" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="cmbProfesion_SelectedIndexChanged" runat="server" Width="200px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Actividad</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoActividad" Enabled="false" AutoPostBack="true" OnTextChanged="txtCodigoActividad_TextChanged" runat="server" Width="40px"></asp:TextBox>
                                                    <asp:TextBox ID="txtActividadGar" Enabled="false" runat="server" Width="160px"></asp:TextBox>

                                                    <asp:Button ID="brnSector" Enabled="false" runat="server" CssClass="botonesAbrePopUp" OnClick="brnSector_Click" Text="..." />
                                                    <asp:LinkButton ID="LinkSector" runat="server" Style="display: none">......</asp:LinkButton>
                                                    <asp:ModalPopupExtender ID="ModalPopupExtender7" runat="server" BackgroundCssClass="ModalPopupBG"
                                                        CancelControlID="btnCancelLC" OkControlID="btnOkLN" PopupControlID="pnlCargaBusqueda" TargetControlID="LinkSector" OnCancelScript="CancelarLN();">
                                                    </asp:ModalPopupExtender>

                                                    <div class="popup_Buttons" style="display: none">
                                                        <input id="btnOkLN" value="Done" type="button" />
                                                        <input id="btnCancelLN" value="Cancel" type="button" />
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Ingresos Garante</td>
                                                <td>
                                                    <asp:TextBox ID="txtIngresos" Enabled="false" runat="server" Width="100px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </asp:AccordionPane>
                                <asp:AccordionPane ID="AccordionPane2" runat="server">
                                    <Header>DIRECCION</Header>
                                    <Content>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>Fec. Ingreso</td>
                                                            <td>Direccion</td>
                                                            <td>Calle Principal</td>
                                                            <td>Numero</td>
                                                            <td>Calle Segundaria</td>
                                                            <td rowspan="4" style="width: 50px">
                                                                <asp:Button ID="cmdAgregar" OnClick="cmdAgregar_Click" runat="server" Text="Agregar" Visible="false" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtFechaIngreso" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtDireccion" Width="80px" Enabled="false" runat="server"></asp:TextBox>
                                                                <asp:TextBox ID="txtDireccionNombre" Width="200px" Enabled="false" runat="server"></asp:TextBox>
                                                                <asp:LinkButton ID="lnkDireccion" OnClick="lnkDireccion_Click" runat="server">.....</asp:LinkButton>
                                                                <input id="hddDireccion" type="hidden" /><input id="hddDireccionNombre" type="hidden" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCallePrincipal" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtNumero" runat="server" Width="50px"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCalleSegundaria" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>Sector</td>
                                                            <td>Telefonos</td>
                                                            <td>Residencia</td>
                                                            <td>Tiempo</td>
                                                            <td>Tipo_tiempo</td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtSector" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTelefonos" runat="server" Width="70px"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cmbResidencia" runat="server">
                                                                    <asp:ListItem Value="P">Propia</asp:ListItem>
                                                                    <asp:ListItem Value="A">Alquilada</asp:ListItem>
                                                                    <asp:ListItem Value="O">Otros</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTiempo" runat="server" Width="50px"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cmbTipoTiempo" runat="server">
                                                                    <asp:ListItem Value="D">Dias</asp:ListItem>
                                                                    <asp:ListItem Value="M">Meses</asp:ListItem>
                                                                    <asp:ListItem Value="A">Años</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <div style="width: 100%; height: 150px; overflow: scroll;">
                                                        <asp:GridView ID="grdDirecciones" runat="server" Width="100%"
                                                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                            AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None"
                                                            Style="font-size: x-small" OnRowCommand="grdDirecciones_RowCommand">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="fechaingreso" HeaderText="F. Ingreso" />
                                                                <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                                <asp:BoundField DataField="calleprincipal" HeaderText="Calle Principal" />
                                                                <asp:BoundField DataField="numero" HeaderText="Numero" />
                                                                <asp:BoundField DataField="callesegundaria" HeaderText="Calle Segundaria" />
                                                                <asp:BoundField DataField="sector" HeaderText="Sector" />
                                                                <asp:BoundField DataField="telefonos" HeaderText="Telefonos" />
                                                                <asp:BoundField DataField="residencia" HeaderText="Residencia" />
                                                                <asp:BoundField DataField="nomresidencia" HeaderText="Nom Residencia" />
                                                                <%--<asp:BoundField DataField="tiempo" HeaderText="Tiempo" />--%>
                                                                <%--<asp:BoundField DataField="tipotiempo" HeaderText="Tiempo" />--%>
                                                                <asp:BoundField DataField="tiempo_residencia" HeaderText="Tiempo" />
                                                                <asp:BoundField DataField="nomtipotiempo" HeaderText="Nom.Tiempo" />
                                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" Visible="false" />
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
                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </asp:AccordionPane>
                                <asp:AccordionPane ID="AccordionPane3" runat="server">
                                    <Header>TRABAJO</Header>
                                    <Content>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>Actividad Principal</td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Panel ID="Panel1" Enabled="false" runat="server" ScrollBars="Horizontal">

                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td>Razon Social</td>
                                                                <td>Direccion</td>
                                                                <td>Telefono</td>
                                                                <td>Actividad</td>
                                                                <td>Observaciones</td>
                                                                <td rowspan="4" style="width: 50px">
                                                                    <asp:Button ID="cmdAgregarAP" runat="server" Text="Agregar" OnClick="cmdAgregarAP_Click" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtRazonSocialAP" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtDireccionAP" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtTelefonosAP" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtActividadAP" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td rowspan="3">
                                                                    <asp:TextBox ID="txtObservacionAP" runat="server" Height="44px" TextMode="MultiLine" Width="199px"></asp:TextBox>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>Sector</td>
                                                                <td>Cargo</td>
                                                                <td>T.T&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Tiempo</td>
                                                                <td>Fecha Ingreso</td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtCodSubActi" runat="server" Width="22px"></asp:TextBox>
                                                                    <asp:TextBox ID="txtDescSectorTrab" runat="server" Width="110px"></asp:TextBox>
                                                                    <span>
                                                                        <asp:Button ID="btnSectorTrabajo" runat="server" CssClass="botonesAbrePopUp" OnClick="btnSectorTrabajo_Click" Text="..." />

                                                                        <asp:LinkButton ID="LnkSectorTrab" runat="server" Style="display: none">......</asp:LinkButton>

                                                                    </span>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCargoAP" runat="server"></asp:TextBox>
                                                                </td>

                                                                <td>
                                                                    <asp:TextBox ID="txtTTAP" runat="server" Width="30px"></asp:TextBox>
                                                                    <asp:DropDownList ID="cmbTipoTiempoAP" runat="server">
                                                                        <asp:ListItem Value="D">Dias</asp:ListItem>
                                                                        <asp:ListItem Value="M">Meses</asp:ListItem>
                                                                        <asp:ListItem Value="A">Años</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtFechaIngresoAP" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>

                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <div style="width: 100%; height: 100px; overflow: scroll;">
                                                        <asp:GridView ID="grdActividadAP" runat="server" Width="100%"
                                                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                            AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None"
                                                            Style="font-size: x-small" OnRowCommand="grdActividadAP_RowCommand">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="razonsocial" HeaderText="Razon Social" />
                                                                <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                                <asp:BoundField DataField="telefono" HeaderText="Telefono" />
                                                                <asp:BoundField DataField="sector" HeaderText="Sector" />
                                                                <asp:BoundField DataField="subsector" HeaderText="SubSector" Visible="false" />
                                                                <asp:BoundField DataField="industria" HeaderText="Industria" Visible="false" />
                                                                <asp:BoundField DataField="actividad" HeaderText="Actividad" />
                                                                <asp:BoundField DataField="cargo" HeaderText="Cargo" />
                                                                <asp:BoundField DataField="tiempo" HeaderText="Tiempo" />
                                                                <asp:BoundField DataField="tipotiempo" HeaderText="Tipo Tmp" />
                                                                <asp:BoundField DataField="nomtipotiempo" HeaderText="N T Tmp" />
                                                                <asp:BoundField DataField="fechaingreso" HeaderText="Fecha Ingreso" />
                                                                <asp:BoundField DataField="observaciones" HeaderText="Observaciones" />

                                                                <asp:ButtonField CommandName="eliminar" Visible="false" Text="Eliminar" />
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
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Actividad Segundaria</td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>Razon Social</td>
                                                            <td>Direccion</td>
                                                            <td>Telefono</td>
                                                            <td>Actividad</td>
                                                            <td>Observaciones</td>
                                                            <td rowspan="4" style="width: 50px">
                                                                <asp:Button ID="cmdAgregarAS" runat="server" Text="Agregar" OnClick="cmdAgregarAS_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtRazonSocialAS" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtDireccionAS" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTelefonosAS" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtActividadAS" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td rowspan="3">
                                                                <asp:TextBox ID="txtObservacionAS" runat="server" Height="44px" TextMode="MultiLine" Width="199px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>Cargo</td>
                                                            <td>T.T</td>
                                                            <td>Tiempo</td>
                                                            <td>Fecha Ingreso</td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtCargoAS" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTTAS" runat="server" Width="70px"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cmbTipoTiempoAS" runat="server">
                                                                    <asp:ListItem Value="D">Dias</asp:ListItem>
                                                                    <asp:ListItem Value="M">Meses</asp:ListItem>
                                                                    <asp:ListItem Value="A">Años</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFechaIngresoAS" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <div style="width: 100%; height: 100px; overflow: scroll;">
                                                        <asp:GridView ID="grdActividadAS" runat="server" Width="100%"
                                                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                            AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None"
                                                            Style="font-size: x-small" OnRowCommand="grdActividadAS_RowCommand">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="razonsocial" HeaderText="Razon Social" />
                                                                <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                                <asp:BoundField DataField="telefono" HeaderText="Telefono" />
                                                                <asp:BoundField DataField="actividad" HeaderText="Actividad" />
                                                                <asp:BoundField DataField="cargo" HeaderText="Cargo" />
                                                                <asp:BoundField DataField="tiempo" HeaderText="Tiempo" />
                                                                <asp:BoundField DataField="tipotiempo" HeaderText="Tipo Tmp" />
                                                                <asp:BoundField DataField="nomtipotiempo" HeaderText="N T Tmp" />
                                                                <asp:BoundField DataField="fechaingreso" HeaderText="Fecha Ingreso" />
                                                                <asp:BoundField DataField="observaciones" HeaderText="Observaciones" />
                                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" Visible="false" />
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

                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </asp:AccordionPane>
                                <asp:AccordionPane ID="AccordionPane4" runat="server">
                                    <Header>BIENES GARANTE</Header>
                                    <Content>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>Bien Principa</td>
                                                            <td>Bien</td>
                                                            <td>Avaluo</td>
                                                            <td>Observacion</td>
                                                            <td rowspan="2" style="width: 100px">
                                                                <asp:Button ID="cmdAgregarB" runat="server" OnClick="cmdAgregarB_Click" Text="Agregar" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="cmbBienPrincipal" runat="server" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="cmbBienPrincipal_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cmbBien" runat="server" Width="200px">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtAvaluoB" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtObservacionesB" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="grdBienes" runat="server" AutoGenerateColumns="False"
                                                        HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                        CellPadding="4" ForeColor="#333333" GridLines="None" Style="font-size: x-small"
                                                        Width="100%" OnRowCommand="grdBienes_RowCommand">
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <Columns>
                                                            <asp:BoundField DataField="codigobienprincipal" HeaderText="Cod B Principal" />
                                                            <asp:BoundField DataField="bienprincipal" HeaderText="Bien Principal" />
                                                            <asp:BoundField DataField="codigobien" HeaderText="Cod Bien" />
                                                            <asp:BoundField DataField="bien" HeaderText="Bien" />
                                                            <asp:BoundField DataField="avaluo" HeaderText="Avaluo" />
                                                            <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                            <asp:ButtonField CommandName="eliminar" Visible="false" Text="Eliminar" />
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
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;</td>
                                            </tr>
                                        </table>
                                    </Content>
                                </asp:AccordionPane>
                                <asp:AccordionPane ID="AccordionPane5" runat="server">
                                    <Header>CONYUGES-DATOS</Header>
                                    <Content>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="width: 150px">Tipo Id:</td>
                                                <td>
                                                    <asp:RadioButtonList ID="optTipoIdConyuge" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem Value="C" Selected="True">Cedula</asp:ListItem>
                                                        <asp:ListItem Value="P">Passaporte</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Numero de Id:</td>
                                                <td>
                                                    <asp:TextBox ID="txtNumeroIdConyuge" Enabled="false" runat="server"></asp:TextBox>
                                                    *
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Nombres:</td>
                                                <td>
                                                    <asp:TextBox ID="txtNombresConyuge" Enabled="false" runat="server" Width="200px"></asp:TextBox>
                                                    *
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Apellidos:</td>
                                                <td>
                                                    <asp:TextBox ID="txtApellidosConyuge" Enabled="false" runat="server" Width="200px"></asp:TextBox>
                                                    *
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Sexo:</td>
                                                <td>
                                                    <asp:RadioButtonList ID="optSexoConyuge" runat="server" RepeatDirection="Horizontal">
                                                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                                                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Fecha Nacimiento</td>
                                                <td>
                                                    <asp:TextBox ID="txtFechaNacimientoConyu" Enabled="false" runat="server"></asp:TextBox>
                                                    *  DD/MM/YYYY
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Lugar Nacimiento</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoLugarNaciConyu" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:TextBox ID="txtNombreLugarConyu" Width="300px" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:LinkButton ID="lnkLugConyu" OnClick="lnkLugConyu_Click" Enabled="false" runat="server">.....</asp:LinkButton>
                                                    <input id="hidCodLConyu" type="hidden" /><input id="hidNomLConyu" type="hidden" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px;">Profesion</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoProfecionConyu" Enabled="false" AutoPostBack="true" OnTextChanged="txtCodigoProfecionConyu_TextChanged" runat="server" Width="40px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbProfesionConyu" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="cmbProfesionConyu_SelectedIndexChanged" runat="server" Width="200px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Actividad</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoActividadConyuge" Enabled="false" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoActividadConyuge_TextChanged" Width="22px"></asp:TextBox>
                                                    <asp:TextBox ID="txtDescSectorConyu" Enabled="false" runat="server" Width="160px"></asp:TextBox>

                                                    <asp:Button ID="brnSectorConyu" runat="server" CssClass="botonesAbrePopUp" Enabled="false" OnClick="brnSectorCony_Click" Text="..." />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Nivel Instruccion</td>
                                                <td>
                                                    <asp:TextBox ID="txtCodigoNivelInstrucionConyuge" Enabled="false" runat="server" AutoPostBack="True" OnTextChanged="txtCodigoNivelInstrucionConyuge_TextChanged" Width="50px"></asp:TextBox>
                                                    <asp:DropDownList ID="cmbInstrccionConyuge" Enabled="false" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbInstrccionConyuge_SelectedIndexChanged" Width="150px">
                                                    </asp:DropDownList>


                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Ingresos Conyuge</td>
                                                <td>
                                                    <asp:TextBox ID="txtIngresosConyuge" Enabled="false" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">Lugar Trabajo</td>
                                                <td>
                                                    <asp:TextBox ID="txtLugarTrabajoConyuge" Enabled="false" runat="server" Width="200px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </asp:AccordionPane>
                                <asp:AccordionPane ID="AccordionPane6" runat="server">
                                    <Header>CONYUGE-DIRECCIONES</Header>
                                    <Content>
                                        <table style="width: 100%;">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td>Fec. Ingreso DD/MM/YYYY</td>
                                                            <td>Direccion</td>
                                                            <td>Calle Principal</td>
                                                            <td>Numero</td>
                                                            <td>Calle Segundaria</td>
                                                            <td rowspan="4" style="width: 50px">
                                                                <asp:Button ID="cmdAgregarConyuge" OnClick="cmdAgregarConyuge_Click" runat="server" Text="Agregar" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtFechaIngresoConyuge" runat="server"></asp:TextBox>
                                                                *
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtDireccionConyuge" Width="80px" Enabled="false" runat="server"></asp:TextBox>
                                                                <asp:TextBox ID="txtDireccionNombreConyuge" Width="200px" Enabled="false" runat="server"></asp:TextBox>
                                                                <asp:LinkButton ID="LinkButton1" OnClick="lnkDireccionConyu_Click" runat="server">.....</asp:LinkButton>
                                                                <input id="Hidden1" type="hidden" /><input id="Hidden2" type="hidden" />
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCallePrincipalConyuge" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtNumeroConyuge" runat="server" Width="50px"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCalleSegundariaConyuge" runat="server"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>Sector</td>
                                                            <td>Telefonos</td>
                                                            <td>Residencia</td>
                                                            <td>Tiempo</td>
                                                            <td>Tipo_tiempo</td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtSectorConyuge" runat="server"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTelefonosConyuge" runat="server" Width="70px"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cmbResidenciaConyuge" runat="server">
                                                                    <asp:ListItem Value="P">Propia</asp:ListItem>
                                                                    <asp:ListItem Value="A">Alquilada</asp:ListItem>
                                                                    <asp:ListItem Value="O">Otros</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtTiempoConyuge" runat="server" Width="50px"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cmbTipoTiempoConyuge" runat="server">
                                                                    <asp:ListItem Value="D">Dias</asp:ListItem>
                                                                    <asp:ListItem Value="M">Meses</asp:ListItem>
                                                                    <asp:ListItem Value="A">Años</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>

                                                    <div style="width: 100%; height: 150px; overflow: scroll;">
                                                        <asp:GridView ID="grdDireccionesConyuge" runat="server"
                                                            HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                                            Width="100%" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None"
                                                            Style="font-size: x-small" OnRowCommand="grdDireccionesConyuge_RowCommand">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:BoundField DataField="fechaingreso" HeaderText="F. Ingreso" />
                                                                <asp:BoundField DataField="direccion" HeaderText="Direccion" />
                                                                <asp:BoundField DataField="calleprincipal" HeaderText="Calle Principal" />
                                                                <asp:BoundField DataField="numero" HeaderText="Numero" />
                                                                <asp:BoundField DataField="callesegundaria" HeaderText="Calle Segundaria" />
                                                                <asp:BoundField DataField="sector" HeaderText="Sector" />
                                                                <asp:BoundField DataField="telefonos" HeaderText="Telefonos" />
                                                                <asp:BoundField DataField="residencia" HeaderText="Residencia" />
                                                                <asp:BoundField DataField="nomresidencia" HeaderText="Nom Residencia" />
                                                                <asp:BoundField DataField="tipotiempo" HeaderText="T Tiempo" />
                                                                <asp:BoundField DataField="nomtipotiempo" HeaderText="Nom. Tiempo" />
                                                                <asp:ButtonField CommandName="eliminar" Visible="false" Text="Eliminar" />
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
                                                </td>
                                            </tr>
                                        </table>
                                    </Content>
                                </asp:AccordionPane>
                            </Panes>
                        </asp:Accordion>
                    </div>
                    <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtenderDS" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" PopupControlID="PanelDS" TargetControlID="LinkButton5">
                    </asp:ModalPopupExtender>

                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay" value="Done" type="button" />
                        <input id="btnCancel" value="Cancel" type="button" />
                    </div>

                    <div id="PanelDS" style="display: none;">
                        <iframe id="IframeDS" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>

                    <%--INICIO POPUP SOCIO VINCULADO--%>
                    <asp:LinkButton ID="LinkButtonVin" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupVinculado" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancelModalVinculado" Drag="true" OkControlID="btnOkVinculado" OnCancelScript=""
                        OnOkScript="NewExpanseOkModalGen();" PopupControlID="PnlPopupVinculado" TargetControlID="LinkButtonVin">
                    </asp:ModalPopupExtender>
                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkVinculado" value="Done" type="button" />
                        <input id="btnCancelModalVinculado" value="Cancel" type="button" />
                    </div>
                    <input id="hidModalVinculado" type="hidden" />
                    <div id="PnlPopupVinculado" style="display: none;">
                        <iframe id="IframeVinculados" frameborder="0" runat="server" scrolling="auto" class="col-12" style="width: 100%; position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>
                    <%--FIN POPUP SOCIO VINCULADO--%>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div id="pnlCargaBusqueda" class="modal">
        <div id="Div1" runat="server" class="modal-container col-5">
            <div class="modal-header">
                <h2>SECTOR</h2>
            </div>

            <div class="TitlebarRight" onclick="CancelPopup();">
                <span class="modal-close fa fa-times-circle color-desire txt-big"></span>
                <asp:Button ID="Button1" runat="server" Style="display: none" Text="X" CssClass="fa fa-times-circle btn-salir" Font-Bold="True" ForeColor="White" Height="23px" Width="24px" />
            </div>
            <div class="modal-content">
                <div class="col-10 flex">
                    <asp:Label ID="lblSector" runat="server" Text="Buscar Sector : "></asp:Label>
                    <asp:TextBox ID="txtFiltro" runat="server" Width="90px"></asp:TextBox>
                    <asp:Button ID="btnSector" runat="server" OnClick="btnSector_Click" Text="Buscar" Width="73px" />
                </div>
                <div class="col-10 flex">

                    <div style="width: 100%; height: 300px; overflow: scroll">
                        <asp:GridView ID="grdSectores" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay Datos..."
                            OnSelectedIndexChanged="grdSectores_SelectedIndexChanged" Width="100%" BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" CellPadding="0" ForeColor="Black" GridLines="Vertical">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Sector">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ControlStyle Height="1px" />
                                    <ItemStyle Font-Size="11px" Height="2px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Descripcion Sector">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Font-Size="11px" />
                                </asp:TemplateField>
                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true">
                                    <ItemStyle Font-Size="11px" />
                                </asp:CommandField>
                            </Columns>
                            <FooterStyle BackColor="#CCCC99" />
                            <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle BackColor="#F7F7DE" />
                            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#FBFBF2" />
                            <SortedAscendingHeaderStyle BackColor="#848384" />
                            <SortedDescendingCellStyle BackColor="#EAEAD3" />
                            <SortedDescendingHeaderStyle BackColor="#575357" />
                        </asp:GridView>
                    </div>
                </div>
                <div class="col-10 flex">
                    <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>
