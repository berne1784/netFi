<%@ Page Language="C#" AutoEventWireup="true" Title="Mantenimiento y Asignación de Cuentas" MasterPageFile="~/principal.master" CodeFile="AsignacionCuentas.aspx.cs" Inherits="ActivosFijos_MantenimientoCargos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <style type="text/css">
        .EstiloLabel1 {
            Font-Size: 13pt;
            color: #000066;
            font-weight: bold;
        }
    </style>

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function Cancelari() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label20" runat="server" Text="Mantenimiento y Asignación de Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div style="display: none">
                <asp:Label ID="Label16" runat="server" Text="Moneda"></asp:Label>
                <asp:TextBox ID="txtMoneda" runat="server" Enabled="False" Width="30px"></asp:TextBox>
                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
            </div>

            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                <div class="col-2 caja">
                    <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                </div>
                <div class="col-2 caja">
                    <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                </div>
                <div class="col-2 caja">
                    <asp:Button ID="btnEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminar_Click" />
                </div>
            </div>

            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="ASIGNACIÓN DE CUENTAS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label1" runat="server" Text="Instituciones Publicas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel1" runat="server" Height="125px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdInstituciones" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%"
                                            AutoGenerateColumns="False" OnRowCommand="grdRelacionCartera_RowCommand" EmptyDataText="No hay Datos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="C.I.P.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodIpGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_IP") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Nombre Institucion Publica">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNomIpGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_IP") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                    <%--<HeaderStyle Width="70px" />--%>                                        
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="Eliminar" Text="Eliminar" Visible="false">
                                                    <%--<HeaderStyle Width="40px" />--%>
                                                    <ItemStyle ForeColor="Red" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnMantenimiento" runat="server" CssClass="col-10" Text="Mantenimiento" OnClick="btnMantenimiento_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <asp:Panel ID="PnlDatosIP" runat="server">

                                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                        <asp:Label ID="Label2" runat="server" Text="Configuración de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-10">
                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="lblEtiCodIP" runat="server" Text="Cod. IP: "></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:Label ID="lblCodIp" runat="server" CssClass="EstiloLabel1"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label4" runat="server" Text="Num. Cuenta:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtNumCuenta" runat="server" CssClass="col-2"></asp:TextBox>
                                            </div>

                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label5" runat="server" Text="CTA. CTE. BCE:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtCtaBce" runat="server" CssClass="col-2"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label6" runat="server" Text="CTA. CTE. IP:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtCtaIp" runat="server" CssClass="col-2"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label17" runat="server" Text="Cod. Concepto Ingreso:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtCodConceptoIngreso" runat="server" CssClass="col-2"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label8" runat="server" Text="Desc. Concepto Ingreso:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtDescConIn" runat="server" CssClass="col-8"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label15" runat="server" Text="Doc. Aprobacion BCE:"></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtApBCE" runat="server" CssClass="col-8"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label22" runat="server" Text="V/P: "></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:DropDownList ID="ddlValPorc" runat="server" CssClass="col-3">
                                                    <asp:ListItem Value="V">VALOR</asp:ListItem>
                                                    <asp:ListItem Value="P">PORCENTAJE</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                            <div class="col-3">
                                                <asp:Label ID="Label23" runat="server" Text="Comision: "></asp:Label>
                                            </div>
                                            <div class="col-7">
                                                <asp:TextBox ID="txtValComision" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="col-10">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label3" runat="server" Text="Cuentas de la Institución Pública" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>

                            <div class="col-10">
                                <asp:Panel ID="Panel2" runat="server">
                                    <asp:GridView ID="grdCuentas" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                        HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No se encuentra configurado ninguna cuenta..." OnRowCommand="grdCuentas_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="CODIGO_EMPRESA" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_EMPRESAGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.IP">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_IPGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_IP") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="#Cuenta">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUEN_NUMERO_CUENTA") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cta.Cte.BCE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCTA_CTE_IFIGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CTA_CTE_IFI") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cta.Cte.Ip">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCTA_CTE_IPGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CTA_CTE_IP") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Concep.Ingre">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_CONCEPTO_INGRESOGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_INGRESO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Desc.Concep.Ingre.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDESCRIPCION_CONCEPTO_INGRESOGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_CONCEPTO_INGRESO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.P.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_PRODUCTO_IGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO_I") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.T.I.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_TRANSACCION_IGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION_I") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.C.I.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_CONCEPTO_IGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_I") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.T.E.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_TRANSACCION_EGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION_E") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.C.E.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_CONCEPTO_EGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_E") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.T.R.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_TRANSA_REVERSOGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSA_REVERSO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.C.R.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCODIGO_CONCEPTO_REVERSOGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_REVERSO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.P.R.C">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodProdRevComGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROD_REVERSO_COM") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.T.R.C">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodTransaRevComGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSA_REVERSO_COM") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.C.R.C">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodConcepRevComGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEP_REVERSO_COM") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.OT.T">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodOTTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_TRANSA_COMISION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="C.OT.C">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodOTConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_CONCEP_COMISION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Doc.Aprob.BCE">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDOCUMENTO_APROBACION_BCEGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DOCUMENTO_APROBACION_BCE") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="V/P">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValPocRubGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_PORC_RUBRO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Val.Rub.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorRubGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VALOR_RUBRO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar"></asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblElimina" runat="server" Visible="False"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="CONFIGURACIÓN DE TRANSACCIONES">
                    <ContentTemplate>
                        <div class="col-10 caja">
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="Label24" runat="server" Text="Productos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div class="col-10 flex flex-just-center">
                                <div class="col-4">
                                    <asp:TextBox ID="txtCodProdIn" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlCodProdIn" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlCodProdIn_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 caja flex flex-wrap flex-just-center">
                            <div class="col-3 caja">
                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label9" runat="server" Text="Ingresos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label10" runat="server" Text="Transacción:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodTransaIngre" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTransaIn" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTransaIn_SelectedIndexChanged" CssClass="col-7">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label11" runat="server" Text="Concepto:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodConcepIngre" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlConTransIn" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlConTransIn_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2; margin-top: 20px">
                                    <asp:Label ID="Label26" runat="server" Text="Egresos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label13" runat="server" Text="Transacción:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodTransaEgre" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTransaEg" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTransaEg_SelectedIndexChanged" CssClass="col-7">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label14" runat="server" Text="Concepto:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodConceptoEgre" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlCodTransEg" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlCodTransEg_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-3 caja">
                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label25" runat="server" Text="Reverso" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label7" runat="server" Text="Transacción:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodTransaRev" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTransaReverso" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlTransaReverso_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label12" runat="server" Text="Concepto:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodConcepRev" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlConceptoReverso" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlConceptoReverso_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2; margin-top: 20px">
                                    <asp:Label ID="Label27" runat="server" Text="Reverso Comisión" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label18" runat="server" Text="Transacción: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodTransaRevComi" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlTransaRevComi" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlTransaRevComi_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label19" runat="server" Text="Concepto: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodConcepRevComi" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlConceptoRevComi" runat="server" CssClass="col-7" OnSelectedIndexChanged="ddlConceptoRevComi_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-3 caja">
                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label28" runat="server" Text="Configiración de la Comisión Otras Transa." ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">

                                        <asp:Label ID="lblEtiOTTransa" runat="server" Text="OT. Transacción: "></asp:Label>

                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodOtTransa" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlOtTransa" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlOtTransa_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label21" runat="server" Text="OT. Concepto: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCodOtConcepto" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                        <asp:DropDownList ID="ddlOtConcepto" runat="server" AutoPostBack="True" CssClass="col-" OnSelectedIndexChanged="ddlOtConcepto_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>