<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoRolesTransa.aspx.cs" Inherits="Seguridades_MantenimientoRolesTransa" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .tablaOculta tr td, .tablaOculta tr th {
            display: none;
        }

        .tablaOculta tr .mostrarTabla {
            display: table-cell !important;
        }

        .sizeMod a {
            font-size: 13px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server"/>
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server"/>

            <div class="col-10 flex flex-wrap">
                <asp:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="2" Style="min-height: calc(100% - 30px); height: auto; overflow: hidden;"
                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                    <asp:TabPanel ID="tabpanel1" runat="server" HeaderText="ROLES">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap flex-just-s-around">
                                <asp:Label ID="Label1" runat="server" CssClass="col-10 txt-align-center color-blue-horizon txt-big" Text="DEFINICIÓN DE ROLES TRANSACCIONES"></asp:Label>
                                <fieldset class="col-10" style="margin-bottom: 10px;">
                                    <legend class="etiquetaCabeceraFormulario">ROLES</legend>
                                    <div style="max-height: 220px;" class="scroll-y tablaFija">
                                        <asp:GridView ID="grdRoles" runat="server" CssClass="table col-10" AutoGenerateColumns="False" EmptyDataText="No hay Registro de Roles..." OnSelectedIndexChanged="grdRoles_SelectedIndexChanged">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. ROL">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Decripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Abreviatura">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAbreROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ABREVIATURA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Opciones">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOpcionesROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TODAS_LAS_OPCIONES") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Incial">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaIniROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_INICIAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha Final">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaFinROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_FINAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cod. Mod">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodModROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MODULO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des. Mod">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesModROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_MODULO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Hora Ini.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHoraIniROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"HORA_INICIAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Hora Final">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHoraFinalROLGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"HORA_FINAL") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ItemStyle-CssClass="sizeMod" ShowSelectButton="true" />
                                            </Columns>
                                            <SelectedRowStyle BackColor="Yellow" />
                                            <HeaderStyle CssClass="color-white table-header tableHeader bg-high-blue" />
                                        </asp:GridView>
                                    </div>
                                </fieldset>

                                <fieldset style="width:320px">
                                    <legend>Moneda</legend>                             
                                    <div class="col-10 tablaFija scroll-y" style="max-height: 300px;">
                                        <asp:GridView ID="grdMoneda" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdMoneda_SelectedIndexChanged" EmptyDataText="No hay Datos...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod.Moneda">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Desc.Moneda">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesMonedaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_MONEDA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ItemStyle-CssClass="sizeMod" ShowSelectButton="true" />
                                            </Columns>
                                            <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                            <SelectedRowStyle BackColor="Yellow" />
                                        </asp:GridView> 
                                    </div>                           
                                </fieldset>

                                <div class="col-10">
                                    <asp:Label ID="lblCodRol" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblCodMoneda" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblCodProducto" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblCodTransa" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblCodOtrTransa" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblAccionTransa" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblAccionOtrTransa" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                    <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False" style="margin-top: 8px;"></asp:Label>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="tabpanel2" runat="server" HeaderText="ASIGNAR TRANSACCIONES">
                        <ContentTemplate>
                            <div class="col-10 flex flex-wrap">
                                <fieldset class="col-10 flex flex-just-s-between flex-wrap">
                                    <legend>ASIGNAR TRANSACCIONES</legend>
                                    <div class="flex col-10 flex-just-s-between flex-wrap">
                                        <fieldset style="width: calc(50% - 15px); margin-bottom: 15px;">
                                            <legend class="etiquetaCabeceraFormulario">Productos</legend>
                                            <div class="col-10 scroll-y tablaFija" style="max-height:130px;">
                                                <asp:GridView ID="grdProductos" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Registro de Productos..." OnSelectedIndexChanged="grdProductos_SelectedIndexChanged">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Cod. Producto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Desc. Producto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesProGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:CommandField SelectText="Seleccionar" ItemStyle-CssClass="sizeMod" ShowSelectButton="true" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    <SelectedRowStyle BackColor="Yellow" />
                                                </asp:GridView>
                                            </div>
                                        </fieldset>

                                        <fieldset style="width: calc(50% - 15px); margin-bottom: 15px;">
                                            <legend>Transacciones</legend>
                                            <div class="col-10 scroll-y tablaFija" style="max-height: 130px;">
                                                <asp:GridView ID="grdTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Registro de Transacciones..." OnSelectedIndexChanged="grdTransacciones_SelectedIndexChanged">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Cod. Transa">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Desc. Transa">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="D/C">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDebCredGRDTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEB_CRE") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:CommandField SelectText="Seleccionar" ItemStyle-CssClass="sizeMod" ShowSelectButton="true" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    <SelectedRowStyle BackColor="Yellow" />
                                                </asp:GridView>
                                            </div>
                                        </fieldset>

                                        <fieldset style="width: calc(50% - 15px);">
                                            <legend>Conceptos</legend>
                                            <asp:CheckBox ID="chkSelecTodoTransa" CssClass="col-10 flex flex-align-items-center txt-medium" style="margin-bottom: 8px;" runat="server" AutoPostBack="True" Text="  Seleccionar todo" OnCheckedChanged="chkSelecTodoTransa_CheckedChanged" />
                                            <div class="col-10 scroll-y tablaFija" style="max-height: 130px;">
                                                <asp:GridView ID="grdConceptos" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Registro de Conceptos...">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelecciona_CheckedChanged" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodConceptoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Desc. Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescConceptoGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Visualiza">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVisualizaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"VISUALIZA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Afec. Caja">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblAfecCajaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"AFECTA_CAJA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Contabiliza">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblConatabilizaGRDCON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONTABILIZA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header bg-high-blue color-white tableHeader" />
                                                </asp:GridView>
                                            </div>
                                            <div class="col-10 flex flex-just-center" style="margin-top: 10px;">
                                                <div class="txt-align-center">
                                                    <asp:ImageButton ID="ImgBtnAgregarTransaciones" runat="server" ImageUrl="~/icon/Agregar1.png" Width="50px" OnClick="ImgBtnAgregarTransaciones_Click" />
                                                    <br />
                                                    <asp:Label ID="Label2" runat="server" Text="Agregar"></asp:Label>
                                                </div>
                                            </div>
                                        </fieldset>
                                        
                                        <fieldset style="width: calc(50% - 15px);">
                                            <legend>Transacciones Asignadas</legend>
                                            <asp:CheckBox ID="chkSelectTodoTransaEli" runat="server" AutoPostBack="True" Text="  Seleccionar todo" OnCheckedChanged="chkSelectTodoTransaEli_CheckedChanged" CssClass="col-10 flex flex-align-items-center txt-medium" style="margin-bottom: 8px;" />
                                            <div class="col-10 scroll-y tablaFija" style="max-height: 130px; margin-bottom: 10px;">
                                                <asp:GridView ID="grdTransaAsignadas" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No existen Transacciones Asignadas para el Rol seleccionado...  ">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSeleccionaASIG" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaASIG_CheckedChanged" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Mon.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodMonGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Emp.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodEmpGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Prod.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodProdGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Act. Finan.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodActFinanGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ACT_FINANCIERA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Transa.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodTransaGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Des. Transa.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesTransaGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIP_TRANSA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodConceptoGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Des. Concepto">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDesConceptoGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DES_CONC_TRANSA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Tip. Cli" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodTipCliGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TIPO_CLI") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Rol">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodRolGRDROLTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                                </asp:GridView>
                                            </div>
                                            <div class="col-10 flex flex-just-center">
                                                <div class="txt-align-center">
                                                    <asp:ImageButton ID="ImgBtnEliminaTransaAsig" runat="server" ImageUrl="~/icon/Eliminar1.png" OnClick="ImgBtnEliminaTransaAsig_Click" Width="50px" />
                                                    <br />
                                                    <asp:Label ID="Label3" runat="server" Text="Eliminar"></asp:Label>
                                                </div>
                                            </div>
                                        </fieldset>
                                    </div>
                                </fieldset>
                            </div>
                        </ContentTemplate>
                    </asp:TabPanel>

                    <asp:TabPanel ID="tabpanel3" runat="server" HeaderText="ASIGNAR OTRAS TRANSACCIONES">
                        <ContentTemplate>
                            <fieldset class="col-10">
                                <legend class="etiquetaCabeceraFormulario">ASIGNAR OTRAS TRANSACCIONES</legend>
                                
                                <div class="col-10 flex flex-just-s-between flex-wrap">
                                    <fieldset style="margin-bottom: 15px; width: 100%;">
                                        <legend>Transacciones</legend>
                                        <div style="max-height: 130px;" class="col-10 tablaFija scroll-y">
                                            <asp:GridView ID="grdOtrasTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnSelectedIndexChanged="grdOtrasTransacciones_SelectedIndexChanged" EmptyDataText="No hay Registro de Transacciones...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Cod. Transac.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_TRANSACCION") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Desc. Transac.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="D/C">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDebCredGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEB_CRE") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                                </Columns>
                                                <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                                <SelectedRowStyle BackColor="Yellow" />
                                            </asp:GridView>
                                        </div>
                                    </fieldset>

                                    <fieldset style="width: calc(50% - 15px);">
                                        <legend>Conceptos</legend>
                                        <asp:CheckBox ID="chkSelecTodoOtrTransa" runat="server" AutoPostBack="True" Text="Seleccionar todo" OnCheckedChanged="chkSelecTodoOtrTransa_CheckedChanged" />
                                        <div class="col-10 scroll-y tablaFija" style="max-height: 130px;">
                                            <asp:GridView ID="grdOtrasTransaConceptos" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Registro de Conceptos...">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSeleccionaOTR" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaOTR_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Concepto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_OT") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Desc. Concepto.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Afecta Caja">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAfecCajaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"AFECTA_CAJA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Contabiliza">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblContaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONTABILIZA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                                            </asp:GridView>
                                        </div>
                                        <div class="col-10 flex flex-just-center" style="margin-top: 15px;">
                                            <div class="txt-medium">
                                                <asp:ImageButton ID="ImgBtnAgregaOtrTransa" runat="server" ImageUrl="~/icon/Agregar1.png" Width="50px" OnClick="ImgBtnAgregaOtrTransa_Click" />
                                                <br />
                                                <asp:Label ID="Label4" runat="server" Text="Agregar"></asp:Label>
                                            </div>
                                        </div>
                                    </fieldset> 
                            
                                    <fieldset style="width: calc(50% - 15px);">
                                        <legend class="etiquetaCabeceraFormulario">Otras Transacciones Asignadas</legend>
                                        <asp:CheckBox ID="chkSelecTodoOtrElimina" runat="server" AutoPostBack="True" Text="Seleccionar todo" OnCheckedChanged="chkSelecTodoOtrElimina_CheckedChanged" />
                                        <div class="col-10 scroll-y tablaFija" style="max-height: 130px;">
                                            <asp:GridView ID="grdOtrTrasnsaAsignadas" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No existen Transacciones Asignadas para el Rol seleccionado...  ">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSeleccionaOTRASIG" runat="server" AutoPostBack="true" OnCheckedChanged="chkSeleccionaOTRASIG_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Mon.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodMonGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Emp.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodEmpGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Prod." Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodProdGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PRODUCTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Act. Finan." Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodActFinanGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ACT_FINANCIERA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Transa.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodTransaGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Des. Transa.">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesTransaGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIP_TRANSA") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Concepto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodConceptoGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Des. Concepto">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDesConceptoGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIP_CONCEPTO") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Cod. Tip. Cli">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodTipCliGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_TIPO_CLI") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod. Rol">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCodRolGRDROLOTRTRANASIG" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_ROL") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                            
                                                </Columns>
                                                <HeaderStyle CssClass="bg-high-blue table-header color-white tableHeader" />
                                            </asp:GridView>
                                        </div>
                                        <div class="col-10 flex flex-just-center" style="margin-top: 15px;">
                                            <div class="txt-align-center">
                                                <asp:ImageButton ID="ImgBtnOtrTransaElimina" runat="server" ImageUrl="~/icon/Eliminar1.png" Width="50px" OnClick="ImgBtnOtrTransaElimina_Click" />
                                                <br />
                                                <asp:Label ID="Label5" runat="server" Text="Eliminar"></asp:Label>
                                            </div>
                                        </div>
                                    </fieldset>
                                </div>               
                            </fieldset>
                        </ContentTemplate>
                    </asp:TabPanel>

                </asp:TabContainer>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
