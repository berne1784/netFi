<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AprobacionAnticipos.aspx.cs" Inherits="Nomina_AprobacionAnticipos" MasterPageFile="~/principal.master" Title="" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true">
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="1" Height="450px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="AUTORIZACION DE ANTICIPOS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-10">
                                <div class="col-10 flex flex-wrap" style="margin-bottom: 15px;">
                                    <asp:Label ID="Label1" runat="server" Text="Label" Visible="False"></asp:Label>
                                    <table class="col-6 caja">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label3" runat="server" Text="Buscar por empleado:" Style="margin-right: 5px;"></asp:Label></td>
                                            <td>
                                                <asp:TextBox ID="txtFiltroBusqueda" runat="server" CssClass="txt-align-right"></asp:TextBox>
                                                <asp:Button ID="btnBuscarAnticipo" runat="server" Text="Buscar" OnClick="btnBuscarAnticipo_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <div style="max-height: 330px;" class="caja scroll-y">
                                                    <asp:GridView ID="grdAnticiposPendientes" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnRowCommand="grdAnticiposPendientes_RowCommand" EmptyDataText="No existe registro de anticipos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Num. Solicitud">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNumSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Empleado">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodEmpGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Apellido Paterno">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblApePatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_PAT") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Apellido Materno">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblApeMatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_MAT") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Nombre">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNombreGRD" runat="server" Text='<%# Eval("MCLI_NOMBRES") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Tipo Anticipo" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodTipoAnticipoGRD" runat="server" Text='<%# Eval("NOM_ANT_CODIGO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tipo Anticipo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipoAnticipoGRD" runat="server" Text='<%# Eval("NOM_ANT_DESCRIPCION") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRD" runat="server" Text='<%# Eval("VALOR_ANTICIPO") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# Eval("SOLICITUD_OBSERVACIONES") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>

                                    <table class="col-4 caja">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label8" runat="server" Text="Num. Solicitud:" Style="margin-right: 5px;"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtNumSolicitud" Enabled="false" CssClass="col-7" runat="server"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label5" runat="server" Text="Empleado:" Style="margin-right: 5px;"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodEmpleado" runat="server" CssClass="col-1 txt-align-right" OnTextChanged="txtCodEmpleado_TextChanged" AutoPostBack="true" Enabled="False"></asp:TextBox>
                                                <asp:TextBox ID="txtNombreEmpleado" runat="server" CssClass="col-7" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text="Tipo Anticipo:" Style="margin-right: 5px;"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodTipoAnticipo" runat="server" CssClass="col-1 txt-align-right" Enabled="False"></asp:TextBox>
                                                <asp:TextBox ID="txtTipoAnticipo" runat="server" CssClass="col-7 txt-align-center" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label6" runat="server" Text="Valor anticipo: " Style="margin-right: 5px;"></asp:Label></td>
                                            <td>
                                                <asp:TextBox ID="txtMontoAnticipo" runat="server" CssClass="col-3 txt-align-right"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label7" runat="server" Text="Observaciones: " Style="margin-right: 5px;"></asp:Label></td>
                                            <td>
                                                <textarea id="txtObservaciones" rows="5" cols="6" class="col-8" runat="server"></textarea>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label4" runat="server" Text="Aprobar y Acredita: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:RadioButton ID="rbAutorizado" GroupName="aprobacionSolicitud" ValidationGroup="aprobacionSolicitud" runat="server"></asp:RadioButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="txt-align-right">
                                                <asp:Label ID="Label9" runat="server" Text="Negar: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:RadioButton ID="rbNegado" GroupName="aprobacionSolicitud" ValidationGroup="aprobacionSolicitud" runat="server" /> 
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="txt-align-right">
                                                <asp:Label ID="Label10" runat="server" Text="Eliminar: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:RadioButton ID="rbEliminado" GroupName="aprobacionSolicitud" ValidationGroup="aprobacionSolicitud" runat="server"></asp:RadioButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblObservacionesSolicitud" runat="server" Text="" Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" style="text-align: center">
                                                <asp:Button ID="btnGuardar" runat="server" Text="Grabar" OnClick="btnGuardar_Click" CssClass="col-3" />
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="LISTA DE AUTORIZACIONES">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-3 flex flex-wrap">
                                <p class="col-10" style="margin-bottom: 10px;">Ingrese Rango de Fecha:</p>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5 flex flex-align-items-center" style="margin-bottom: 10px;">
                                        <p style="margin-right: 7px;">Inicio:</p>
                                        <asp:TextBox ID="txtFechaInicio" runat="server" Width="80px" AutoPostBack="True" Style="margin-right: 4px;"></asp:TextBox>
                                        <asp:CalendarExtender ID="txtFechaInicio_CalendarExtender"
                                            runat="server"
                                            Format="dd/MM/yyyy"
                                            PopupButtonID="Image4"
                                            TargetControlID="txtFechaInicio" Enabled="True">
                                        </asp:CalendarExtender>

                                        <asp:Image ID="Image4" runat="server"
                                            ImageUrl="~/Images/Calendar_scheduleHS.png" />

                                        <asp:MaskedEditExtender ID="txtFechaInicio_MaskedEditExtender"
                                            runat="server"
                                            Mask="99/99/9999"
                                            MaskType="Date"
                                            TargetControlID="txtFechaInicio"
                                            Enabled="True">
                                        </asp:MaskedEditExtender>
                                    </div>
                                    <div class="col-5 flex flex-align-items-center" style="margin-bottom: 10px;">
                                        <p style="margin-right: 7px;">Fin:</p>
                                        <asp:TextBox ID="txtFechaFin" runat="server" Width="80px" AutoPostBack="True" Style="margin-right: 4px;"></asp:TextBox>
                                        <asp:CalendarExtender ID="txtFechaFin_CalendarExtender"
                                            runat="server"
                                            Format="dd/MM/yyyy"
                                            PopupButtonID="Image1"
                                            TargetControlID="txtFechaFin" Enabled="True">
                                        </asp:CalendarExtender>

                                        <asp:Image ID="Image1" runat="server"
                                            ImageUrl="~/Images/Calendar_scheduleHS.png" />

                                        <asp:MaskedEditExtender ID="txtFechaFin_MaskedEditExtender"
                                            runat="server"
                                            Mask="99/99/9999"
                                            MaskType="Date"
                                            TargetControlID="txtFechaFin"
                                            Enabled="True">
                                        </asp:MaskedEditExtender>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <p style="margin-right: 7px;">Estado:</p>
                                        <asp:DropDownList ID="ddlEstadoAutorizacion" runat="server">
                                            <asp:ListItem Text="Aprobado" Value="A"></asp:ListItem>
                                            <asp:ListItem Text="Negado" Value="N"></asp:ListItem>
                                            <asp:ListItem Text="Eliminado" Value="E"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-5 flex flex-wrap">
                                        <asp:Button ID="btnBuscarAutorizados" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarAutorizados_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-5"></div>

                            <div style="max-height: 330px; margin-top: 10px;" class="col-8 caja scroll-y">
                                <asp:GridView ID="grdAutorizados" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No existe registro de anticipos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Num. Solicitud">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Empleado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodEmpGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Apellido Paterno">
                                            <ItemTemplate>
                                                <asp:Label ID="lblApePatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_PAT") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Apellido Materno">
                                            <ItemTemplate>
                                                <asp:Label ID="lblApeMatGRD" runat="server" Text='<%# Eval("MCLI_APELLIDO_MAT") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Nombre">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreGRD" runat="server" Text='<%# Eval("MCLI_NOMBRES") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Tipo Anticipo" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodTipoAnticipoGRD" runat="server" Text='<%# Eval("NOM_ANT_CODIGO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tipo Anticipo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTipoAnticipoGRD" runat="server" Text='<%# Eval("NOM_ANT_DESCRIPCION") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado Anticipo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoAnticipoGRD" runat="server" Text='<%# Eval("ESTADO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorGRD" runat="server" Text='<%# Eval("VALOR_ANTICIPO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones Autorizacion">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# Eval("APROBACION_OBSERVACIONES") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
