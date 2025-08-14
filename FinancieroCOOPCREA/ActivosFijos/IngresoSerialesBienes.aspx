<%@ Page Language="C#" Title="Ingreso de seriales de Activos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="IngresoSerialesBienes.aspx.cs" Inherits="ActivosFijos_IngresoSerialesBienes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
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
            setScrollPosBienes();
            setScrollPosBienesOrigen();
            setScrollPosBienesDestino();
            setScrollPosComponentesOrigen();
            setScrollPosComponentesDestino();
            setScrollPosBienesControl();
        }
        //*******************************
        function saveScrollPosBienes() {
            try {
                document.getElementById("<%=scrollPosBienes.ClientID%>").value = document.getElementById("divBienes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienes() {
            try {
                document.getElementById("divBienes").scrollTop = document.getElementById("<%=scrollPosBienes.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesOrigen() {
            try {
                document.getElementById("<%=scrollPosBienesOrigen.ClientID%>").value = document.getElementById("divBienesOrigen").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesOrigen() {
            try {
                document.getElementById("divBienesOrigen").scrollTop = document.getElementById("<%=scrollPosBienesOrigen.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosBienesDestino() {
            try {
                document.getElementById("<%=scrollPosBienesDestino.ClientID%>").value = document.getElementById("divBienesDestino").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesDestino() {
            try {
                document.getElementById("divBienesDestino").scrollTop = document.getElementById("<%=scrollPosBienesDestino.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosComponentesOrigen() {
            try {
                document.getElementById("<%=scrollPosComponentesOrigen.ClientID%>").value = document.getElementById("divComponentesOrigen").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosComponentesOrigen() {
            try {
                document.getElementById("divComponentesOrigen").scrollTop = document.getElementById("<%=scrollPosComponentesOrigen.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************

        //*******************************
        function saveScrollPosComponentesDestino() {
            try {
                document.getElementById("<%=scrollPosComponentesDestino.ClientID%>").value = document.getElementById("divComponentesDestino").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosComponentesDestino() {
            try {
                document.getElementById("divComponentesDestino").scrollTop = document.getElementById("<%=scrollPosComponentesDestino.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //************************

        //************************
        function saveScrollPosBienesControl() {
            try {
                document.getElementById("<%=scrollPosBienesControl.ClientID%>").value = document.getElementById("divBienesControl").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosBienesControl() {
            try {
                document.getElementById("divBienesControl").scrollTop = document.getElementById("<%=scrollPosBienesControl.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosBienes" name="scrollPosBienes" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesOrigen" name="scrollPosBienesOrigen" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesDestino" name="scrollPosBienesDestino" value="0" runat="server" />
    <input type="hidden" id="scrollPosComponentesOrigen" name="scrollPosComponentesOrigen" value="0" runat="server" />
    <input type="hidden" id="scrollPosComponentesDestino" name="scrollPosComponentesDestino" value="0" runat="server" />
    <input type="hidden" id="scrollPosBienesControl" name="scrollPosBienesControl" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <asp:TabContainer ID="TabContainer1" runat="server" Height="500px" Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="INGRESO DE SERIALES DE ACTIVOS">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10 flex flex-just-center">
                                    <asp:Label ID="Label2" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlFiltro" runat="server" CssClass="col-9" >
                                            <asp:ListItem Value="D" Selected="True">DESCRIPCIÓN</asp:ListItem>
                                            <asp:ListItem Value="C">CÓDIGO</asp:ListItem>
                                            <asp:ListItem Value="T">TODOS</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3">
                                        <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                                    </div>

                                </div>

                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label3" runat="server" Text="Activos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divBienes" onscroll="saveScrollPosBienes();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdBienes" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdBienes_RowCommand">
                                            <Columns>
                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="digitalizacion" Text="Digitalización">
                                                    <ItemStyle ForeColor="#006600" />
                                                </asp:ButtonField>

                                                <asp:TemplateField HeaderText="Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="SERIAL">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtSerialBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_SERIE")%> '></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="A/S">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblASBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_AS")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Vida Util">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblVidaUtiliBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VIDAUTIL")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Fecha">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFechaBienGRD" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem, "BIE_FECHA")).ToString("dd/MM/yyyy")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Usuario">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUsuarioBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USU_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Baja">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBajaBienGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_BAJA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>

                                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                        <div class="col-2 caja">
                                            <asp:Button ID="btnGuardarSeriales" runat="server" Text="Guardar" OnClick="btnGuardarSeriales_Click" CssClass="col-10" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label7" runat="server" Text="Componente" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                    <div class="col-3">
                                        <asp:Label ID="Label5" runat="server" Text="Descripción"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>

                                    <div class="col-1">
                                        <asp:Label ID="Label6" runat="server" Text="Valor"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtValor" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-1">
                                        <asp:Label ID="Label8" runat="server" Text="Es Activo"></asp:Label>
                                        <br />
                                        <asp:RadioButtonList ID="rblActivo" runat="server" CssClass="txt-small" AutoPostBack="true" OnSelectedIndexChanged="rblActivo_SelectedIndexChanged">
                                            <asp:ListItem Selected="True" Value="N">NO</asp:ListItem>
                                            <asp:ListItem Value="S">SI</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-3">
                                        <asp:Label ID="Label9" runat="server" Text="Activo"></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtCodigoSoftLicen" CssClass="col-2" runat="server" Visible="false"></asp:TextBox>
                                        <asp:DropDownList ID="ddlSoftwareLicencias" runat="server" AutoPostBack="true" CssClass="col-9" OnSelectedIndexChanged="ddlSoftwareLicencias_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-10 flex flex flex-wrap flex-align-content-center flex-align-items-center">
                                    <div class="col-2">
                                        <asp:Label ID="Label4" runat="server" Text="Código Bien"></asp:Label>
                                        <br />
                                        <asp:Label ID="lblCodigoBien" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                    </div>

                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlBuscaBienControl" runat="server" CssClass="col-9" >
                                            <asp:ListItem Value="T">TODOS</asp:ListItem>
                                            <asp:ListItem Value="C">CÓDIGO</asp:ListItem>
                                            <asp:ListItem Value="D">DESCRIPCIÓN</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3">
                                        <asp:TextBox ID="txtBuscaBienControl" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="brnBuscaBienControl" runat="server" Text="Buscar" CssClass="col-10" OnClick="brnBuscaBienControl_Click" />
                                    </div>

                                </div>
                                <div class="col-10">
                                    <div id="divBienesControl" onscroll="saveScrollPosBienesControl();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdBienesControl" AutoGenerateColumns="false" Width="100%" CssClass="table" OnRowCommand="grdBinesControl_RowCommand"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código Bien">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoBienGRDBIECON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionBienGRDBIECON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorBienGRDBIECON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="A/B">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblASBienGRDBIECON" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_AS")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="agregar" Text="Agregar">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 10px">
                                    <asp:Panel ID="Panel2" runat="server" Height="310px" CssClass="tablaFija" ScrollBars="Vertical">
                                        <asp:GridView ID="grdComponentes" AutoGenerateColumns="false" CssClass="table" Width="100%" OnRowCommand="grdComponentes_RowCommand"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No se ha registrado ningun componente..." runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Código Bien">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoBienGRDCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Código Comp." Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoComponenteGRDCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_COMPONENTE")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcionGRDCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DECRIPCION_COMPONENTE")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorGRDCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_COMPONENTE")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Es Activo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEsActivoGRDCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ES_ACTIVO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Activo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoActivoGRDCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ACTIVO")%> '></asp:Label>
                                                        <asp:Label ID="lblDescripcionActivoGRDCOMP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ACTIVO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:ButtonField CommandName="digitalizacion" Text="Digitalización">
                                                    <ItemStyle ForeColor="#006600" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" Visible="false">
                                                    <ItemStyle ForeColor="#000066" />
                                                </asp:ButtonField>

                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                    <ItemStyle ForeColor="#800000" />
                                                </asp:ButtonField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <div class="col-10 flex flex-just-center">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                                    </div>
                                </div>

                                <div style="display: none">
                                    <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                                    <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoComponente" runat="server"></asp:Label>
                                    <asp:Label ID="lblRowNumGRDBie" runat="server"></asp:Label>
                                    <asp:Label ID="lblRowNumGRDBieOri" runat="server"></asp:Label>
                                    <asp:Label ID="lblRowNumGRDBieDes" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoBienOrigen" runat="server"></asp:Label>
                                    <asp:Label ID="lblCodigoBienDestino" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="REASIGNACIÓN DE COMPONENTE">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap">
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom:1px solid #c2c2c2">
                                    <asp:Label ID="Label1" runat="server" Text="Origen" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlFiltroOrigen" runat="server" CssClass="col-9">
                                            <asp:ListItem Value="T">TODOS</asp:ListItem>
                                            <asp:ListItem Value="C">CÓDIGO</asp:ListItem>
                                            <asp:ListItem Value="D">DESCRIPCIÓN</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3">
                                        <asp:TextBox ID="txtFiltroOrigen" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscaOrigen" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscaOrigen_Click" />
                                    </div>

                                </div>

                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label13" runat="server" Text="Activos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divBienesOrigen" onscroll="saveScrollPosBienesOrigen();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdBienesOrigen" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdBienesOrigen_RowCommand">
                                            <Columns>
                                                <asp:ButtonField CommandName="seleccionar" Text="selec.">
                                                </asp:ButtonField>

                                                <asp:TemplateField HeaderText="Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoBienGRDORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescBienGRDORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorBienGRDORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Baja">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBajaBienGRDORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_BAJA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2; margin-top:5px">
                                    <asp:Label ID="Label12" runat="server" Text="Componentes" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div id="divComponentesOrigen" onscroll="saveScrollPosComponentesOrigen();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdComponentesOrigen" AutoGenerateColumns="false" CssClass="table" Width="100%"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No se ha registrado ningun componente..." runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="S">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelecciona" runat="server"/>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código Bien" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoBienGRDCOMPORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoComponenteGRDCOMPORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_COMPONENTE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDCOMPORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DECRIPCION_COMPONENTE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDCOMPORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_COMPONENTE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Activo S/N">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEsActivoGRDCOMPORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ES_ACTIVO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Activo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoActivoGRDCOMPORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ACTIVO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionActivoGRDCOMPORI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ACTIVO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="col-10 flex flex-just-center" style="margin-top:5px">
                                    <div class="col-2 caja">
                                        <asp:Button ID="btnReasignar" runat="server" Text="Reasignar" OnClick="btnReasignar_Click" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-5 caja">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label10" runat="server" Text="Destino" ForeColor="#000066" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlFiltroDestino" runat="server" CssClass="col-9">
                                            <asp:ListItem Value="T">TODOS</asp:ListItem>
                                            <asp:ListItem Value="C">CÓDIGO</asp:ListItem>
                                            <asp:ListItem Value="D">DESCRIPCIÓN</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-3">
                                        <asp:TextBox ID="txtFiltroDestino" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>

                                    <div class="col-2 caja">
                                        <asp:Button ID="btnBuscaDestino" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscaDestino_Click" />
                                    </div>

                                </div>

                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label14" runat="server" Text="Activos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <div id="divBienesDestino" onscroll="saveScrollPosBienesDestino();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdBienesDestino" runat="server" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdBienesDestino_RowCommand">
                                            <Columns>
                                                <asp:ButtonField CommandName="seleccionar" Text="selec.">
                                                </asp:ButtonField>

                                                <asp:TemplateField HeaderText="Código">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigoBienGRDDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescBienGRDDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_DESCRIPCION")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Valor">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblValorBienGRDDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_VALOR")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Baja">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBajaBienGRDDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_BAJA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2; margin-top:5px">
                                    <asp:Label ID="Label11" runat="server" Text="Componentes" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div id="divComponentesDestino" onscroll="saveScrollPosComponentesDestino();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdComponentesDestino" AutoGenerateColumns="false" CssClass="table" Width="100%"
                                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No se ha registrado ningun componente..." runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código Bien" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoBienGRDCOMPDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "BIE_CODIGO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Código" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoComponenteGRDCOMPDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_COMPONENTE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDCOMPDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DECRIPCION_COMPONENTE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Valor">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValorGRDCOMPDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_COMPONENTE")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Activo S/N">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEsActivoGRDCOMPDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ES_ACTIVO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Activo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoActivoGRDCOMPDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_ACTIVO")%> '></asp:Label>
                                                    <asp:Label ID="lblDescripcionActivoGRDCOMPDES" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION_ACTIVO")%> '></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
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
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayC" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
