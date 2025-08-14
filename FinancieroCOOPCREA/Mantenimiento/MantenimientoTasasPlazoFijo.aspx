<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MantenimientoTasasPlazoFijo.aspx.cs" Inherits="MantenimientoTasasPlazoFijo" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
             <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" runat="server" Text="ACTUALIZACION TASAS INTERES PLAZOS FIJOS"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                <div class="col-3 flex flex-wrap">
                    <div class="col-10 flex flex-wrap" style="margin-top: 5px"> 
                        <asp:Label ID="lblRangoInicial" runat="server" Text="Rango Inicial: " CssClass="col-3"></asp:Label>
                        <asp:TextBox ID="txtRangoInicial" runat="server" CssClass="col-6"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRangoInicial" FilterType="Numbers, Custom"></asp:FilteredTextBoxExtender>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <asp:Label ID="lblRangoFinal" runat="server" Text="Rango Final: " CssClass="col-3"></asp:Label>
                        <asp:TextBox ID="txtRangoFinal" runat="server" CssClass="col-6"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtRangoFinal" FilterType="Numbers, Custom"></asp:FilteredTextBoxExtender>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <asp:Label ID="lblTasa" runat="server" Text="Tasa Interés: " CssClass="col-3"></asp:Label>
                        <asp:TextBox ID="txtTasaDeInteres" runat="server" CssClass="col-6"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtTasaDeInteres" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <asp:Label ID="lblDiasIni" runat="server" Text="Dias Inicio: " CssClass="col-3"></asp:Label>
                        <asp:TextBox ID="txtDiasInicio" runat="server" CssClass="col-6"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtDiasInicio" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <asp:Label ID="lblDiasFin" runat="server" Text="Dias Fin: " CssClass="col-3"></asp:Label>
                        <asp:TextBox ID="txtDiasFin" runat="server" CssClass="col-6"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtDiasFin" FilterType="Numbers, Custom" ValidChars="."></asp:FilteredTextBoxExtender>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px"> 
                        <asp:Button id="btnGuardarInformacion" runat="server" Text="Guardar" OnClick="btnGuardarInformacion_Click" CssClass="col-4"/>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                <div style="overflow-y: scroll; height: 400px"   Width="100%" class="tablaFija">
                    <asp:GridView ID="grTasasPolizas" runat="server" AutoGenerateColumns="False" GridLines="None" Width="100%" EmptyDataText="Sin informacio..."
                        CssClass="table" HeaderStyle-CssClass="tableHeader tableHeader color-white bg-high-blue color-white bg-high-blue" OnRowCommand="grTasasPolizas_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Rango Inicial">
                                <ItemTemplate>
                                    <asp:Label ID="lblRangoIni" Text='<%# DataBinder.Eval(Container.DataItem, "RANGO_INICIAL")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Rango Final">
                                <ItemTemplate>
                                    <asp:Label ID="lblRangoFin" Text='<%# DataBinder.Eval(Container.DataItem, "RANGO_FINAL")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tipo" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipo" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Periocidad" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPeriocidad" Text='<%# DataBinder.Eval(Container.DataItem, "PERIODICIDAD")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fech Vig Ini" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaVigenciaInicial" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_INICIAL")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Base Cal 1" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblBaseCalculo1" Text='<%# DataBinder.Eval(Container.DataItem, "BASE_CALCULO1")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Base Cal 2" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblBaseCalculo2" Text='<%# DataBinder.Eval(Container.DataItem, "BASE_CALCULO2")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo Empresa" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoEmpresa" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_EMPRESA")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo Producto" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoProducto" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo Cap Vista" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoCaptaVista" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CAPTA_VISTA")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Codigo Rango" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoRango" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_RANGO")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo Act Finan" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoActividadFinanciera" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ACT_FINANCIERA")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo Moneda" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoMoneda" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_MONEDA")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Fecha Vig Final" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaVigenciaFinal" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_VIGENCIA_FINAL")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Dias Int Ini">
                                <ItemTemplate>
                                    <asp:Label ID="lblDiasIntIni" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_INT_INI")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Dias Int Fin">
                                <ItemTemplate>
                                    <asp:Label ID="lblDiasIntFin" Text='<%# DataBinder.Eval(Container.DataItem, "DIAS_INT_FIN")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="TASA">
                                <ItemTemplate>
                                    <asp:Label ID="lblTasa" Text='<%# DataBinder.Eval(Container.DataItem, "TASA")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tip Persona">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoPersona" Text='<%# DataBinder.Eval(Container.DataItem, "SING_TIPO_PERSONA")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Clase Poliza" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblClasePoliza" Text='<%# DataBinder.Eval(Container.DataItem, "CLASE_POLIZA")%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Clase Poliza" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblClaseDePoliza" Text='<%# DataBinder.Eval(Container.DataItem, "CLASE_POLIZA").ToString() == "N" ? "NORMAL":"DEMATERIALIZADA"%> ' ReadOnly="true" Width='80px' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" Visible="True">
                                <ItemStyle ForeColor="Blue" />
                            </asp:ButtonField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
