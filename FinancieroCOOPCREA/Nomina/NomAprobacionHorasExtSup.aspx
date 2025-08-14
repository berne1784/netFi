<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="NomAprobacionHorasExtSup.aspx.cs" Inherits="Nomina_NomAprobacionHorasExtSup" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        function myButton_onclick(sNumeroRegistro) {
            document.getElementById('sNumeroRegistro').value = sNumeroRegistro;
            document.getElementById('<%=txtNumeroRegistro.ClientID %>').value = document.getElementById('sNumeroRegistro').value;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Aprobación de Horas Extraordinarias y Suplementarias" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center">
                <div class="col-5">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Empleado Lider"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoEmpLider" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlEmpleadoLider" AutoPostBack="true" OnSelectedIndexChanged="ddlEmpleadoLider_SelectedIndexChanged" CssClass="col-7" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Height="200px">
                            <asp:GridView ID="grdPersonal" runat="server" AutoGenerateColumns="false" CssClass="table" OnRowDataBound="grdPersonal_RowDataBound"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No se ha encontrado ningun registro.">
                                <Columns>
                                    <asp:TemplateField HeaderText="S" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelec" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelec_CheckedChanged" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num. Solicitud">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumSolicitudGRD" runat="server" Text='<%# Eval("NUMERO_SOLICITUD") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Hora Sis">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaSistemaGRD" runat="server" Text='<%# Eval("MCLI_FECHA_HORA_SIS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Emp.Lider" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpleadoLiderGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO_LIDER") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Empledo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmpleadoGRD" runat="server" Text='<%# Eval("CODIGO_EMPLEADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="N.Empledo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreEmpleadoGRD" runat="server" Text='<%# Eval("NOMBRE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num.Horas.Extra">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumHorasExtraGRD" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_EXTRAORDINARIA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Num.Horas.Sup">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumHorasSupleGRD" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_SUPLEMENTARIAS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField> 

                                    <asp:TemplateField HeaderText="Num.Horas.Nocturnas">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumHorasNocturnas" runat="server" Enabled="false" Text='<%# Eval("NUMERO_HORAS_NOCTURNAS") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesGRD" runat="server" Text='<%# Eval("SOLICITUD_OBSERVACIONES") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones Aprobación">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacionesAprobacionGRD" CssClass="col-10" TextMode="MultiLine" Height="50px" runat="server" Text=""></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                        <div style="display: none">
                            <asp:TextBox ID="txtNumeroRegistro" Text="0" runat="server"></asp:TextBox>
                            <input id="sNumeroRegistro" type="hidden" />
                            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-center" style="margin-top:5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
