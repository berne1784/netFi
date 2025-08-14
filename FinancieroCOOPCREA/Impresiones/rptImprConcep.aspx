<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="rptImprConcep.aspx.cs" Inherits="rptImprConcep" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancel() {
            window.parent.document.getElementById('btnCancelC').click();
        }

        function CargarDatosRTRX() {
             __doPostBack("<%= btnCargarDatos.UniqueID %>", "");
         }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="modal-container col-8">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>LICITUD DE FONDOS</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div style="display: none">
                            <asp:Label ID="txtCodigoSocio" runat="server" Style="display: none"></asp:Label>
                            <br />
                            <asp:Label ID="lblbandera" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblSaldoTransa" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblCodMoneda" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblCuenNumCuenta" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblProducto" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblCodProducto" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblConcepto" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblCU" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblFecha" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblefectivo" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblcheque" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblauxtipo_licitud" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblTipoRepres" runat="server" Text="" Style="display: none"></asp:Label>
                            <asp:Label ID="lblAux" runat="server" Text="" Style="display: none"></asp:Label>

                            <%-- valores entrantes desde transferencias --%>
                            <asp:Label ID="lblCodTransa" runat="server" Text="lblCodTransa" Style="display: none"></asp:Label>
                            <asp:Label ID="lblValTransf" runat="server" Text="lblValTransf" Style="display: none"></asp:Label>

                            <asp:Label ID="lblDesTransa" runat="server" Text="lblDesTransa" Style="display: none"></asp:Label>

                        </div>
                        <div class="col-10 flex">
                            <div class="col-3">
                                <asp:Label ID="Label55" runat="server" Text="Agencia apertura:" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblAgenciaSocio" runat="server" Text="" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:Label ID="Label56" runat="server" Text="Agencia transacción: " CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblAgenciaRealiza" runat="server" Text="" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="lblEtiSecLicitud" runat="server" Text="Secuencia Licitud: " CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                <asp:Label ID="lblSecuenciaLicitud" runat="server" Text="" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>
                        </div>
                        <div class="col-5 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label1" runat="server" Text="IDENTIFICACIÓN DEL TITULAR /BENEFICIARIO DE LA TRANSACCIÓN" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-wrap">                               
                             
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label2" runat="server" Text="Nombre/ Razón Social: "></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="col-9" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label3" runat="server" Text="No. Identificacion:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtRuc" runat="server" CssClass="col-9" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-5" >
                                            <asp:Label ID="Label51" runat="server" Text="Tipo Id:"></asp:Label>
                                       
                                            <asp:TextBox ID="txtTipoIdTitular" runat="server" CssClass="col-1" Enabled="false"></asp:TextBox>
                                            <asp:DropDownList ID="ddltipoidTitular" runat="server" CssClass="col-6" AutoPostBack="True" OnTextChanged="ddltipoidTitular_TextChanged" Enabled="false"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                        <div class="col-2">
                                            <asp:Label ID="Label4" runat="server" Text="Ciudad:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtCiudad" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label7" runat="server" Text="Teléfono:"></asp:Label>
                                        </div>
                                        <div class="col-3">
                                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                        <div class="col-2">
                                            <asp:Label ID="Label5" runat="server" Text="Dirección: "></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-9"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-2">
                                            <asp:Label ID="Label6" runat="server" Text="Nombre del Rep Legal/ Apoderado:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtRepresentanteLegal" runat="server" CssClass="col-9" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-2" style="margin-top: 5px">
                                            <asp:Label ID="Label52" runat="server" Text="Id:"></asp:Label>
                                        </div>
                                        <div class="col-8">
                                            <asp:TextBox ID="txtApoIdentificacion" runat="server" CssClass="col-9" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-2">
                                            <asp:Label ID="Label53" runat="server" Text="Tipo Id:"></asp:Label>
                                        </div>
                                        <div class="col-8" style="margin-top: 5px">
                                            <asp:TextBox ID="txtApoTipoId" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                            <asp:DropDownList ID="ddltipoidApoderado" runat="server" CssClass="col-6" AutoPostBack="True" OnTextChanged="ddltipoidApoderado_TextChanged" Enabled="false"></asp:DropDownList>
                                        </div>
                                    </div>
                             
                            </div>





                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label8" runat="server" Text="Tipo de Ingreso:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodSubActi" runat="server" AutoPostBack="True" CssClass="col-2" Enabled="True"></asp:TextBox>
                                    <asp:TextBox ID="txtDescSector" runat="server" CssClass="col-7" Enabled="True"></asp:TextBox>
                                    <asp:Button ID="brnSector" runat="server" OnClick="brnSector_Click" Text="..." Visible="True" />
                                    <br />
                                </div>
                            </div>

                            <div id="divMismoIngre" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2"></div>
                                <div class="col-8">
                                    <asp:Label ID="Label76" runat="server" Text="Socio tiene otro ingreso?"></asp:Label>
                                    <br />
                                    <asp:RadioButtonList ID="rblSocMantMismoIngre" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblSocMantMismoIngre_SelectedIndexChanged" RepeatDirection="Horizontal" CssClass="col-9 txt-small">
                                        <asp:ListItem Value="S">SI</asp:ListItem>
                                        <asp:ListItem Value="N">NO</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <br />
                                    <asp:TextBox ID="txtNuevoIngresoSocio" Visible="false" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <asp:Panel ID="PanelSectores" runat="server" Visible="False" BackColor="#c2c2c2">
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="lblSector" runat="server" Text="Buscar Sector:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtFiltro" runat="server" CssClass="col-7"></asp:TextBox>
                                        <asp:Button ID="btnSector" runat="server" OnClick="btnSector0_Click" Text="Buscar" />
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="panel1" runat="server" Height="200px" ScrollBars="Vertical" Width="100%">
                                        <asp:GridView ID="grdSectores" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Datos..." Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            OnSelectedIndexChanged="grdSectores0_SelectedIndexChanged1">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Sector">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Descripcion Sector">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcion" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <div>
                                    <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                                </div>
                            </asp:Panel>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label9" runat="server" Text="Industria Nivel Act.:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtSubCod" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlSubCodOcupaInd" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlSubCodOcupaInd_TextChanged" Enabled="False"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2"></div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDesOcupa" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlDesOcupaInd" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlDesOcupaInd_TextChanged" Enabled="False"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2" style="display:none">
                                    <asp:Label ID="Label10" runat="server" Text="Profesión:"></asp:Label>
                                </div>
                                <div class="col-5" style="display:none">
                                    <asp:TextBox ID="txtProfesionSocio1" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtProfesionSocio1_TextChanged" Enabled="False"></asp:TextBox>
                                    <asp:DropDownList ID="ddlProfesionSocio2" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlProfesionSocio2_TextChanged" Enabled="False"></asp:DropDownList>
                                    <asp:Button ID="cmdGuardaActvidad" runat="server" OnClick="cmdGuardaActvidad_Click" Text="Guardar" Visible="False" />
                                </div>
                                <div class="col-3 caja" style="display:none">
                                    <asp:Button ID="btnIngSolic" runat="server" OnClick="btnIngSolic_Click" Text="Ir Solicitud Ingreso" CssClass="col-10" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label11" runat="server" Text="Nombre Empresa o Lugar de trabajo:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtLugTrabajo" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label12" runat="server" Text="Dirección:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDireccTrabajo" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-5 caja">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label13" runat="server" Text="IDENTIDAD DE LA PERSONA QUE REALIZA LA TRANSACCIÓN" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>


                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label15" runat="server" Text="No. Identificacion:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCiReaTrans" runat="server" OnBlur="CargarDatosRTRX();" CssClass="col-5"></asp:TextBox>
                                    <asp:Button runat="server" ID="btnCargarDatos" Text="Cargar Datos" OnClick="btnCargarDatos_Click" style="display:none"/>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label14" runat="server" Text="Nombre:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNombReaTrans" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>


                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-2">
                                    <asp:Label ID="Label54" runat="server" Text="Tipo Id:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtReaTipoId" runat="server" CssClass="col-1"></asp:TextBox>
                                    <asp:DropDownList ID="ddlTipoIdenReal" runat="server" CssClass="col-6" AutoPostBack="True" OnTextChanged="ddlTipoIdenReal_TextChanged"></asp:DropDownList>
                                    
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label16" runat="server" Text="Dirección:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDirecReaTrans" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label17" runat="server" Text="Ciudad:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtCiudadReaTrans" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:Label ID="Label18" runat="server" Text="Telefono:"></asp:Label>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtTelfReaTrans" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label19" runat="server" Text="Actividad Económica:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtCodSubActi2" runat="server" AutoPostBack="True" CssClass="col-2"></asp:TextBox>
                                    <asp:TextBox ID="txtDescSectorReaTrans" runat="server" CssClass="col-6"></asp:TextBox>
                                    <asp:Button ID="brnSectorPersTrans" runat="server" OnClick="brnSectorPersTrans_Click" Text="..." />
                                </div>
                            </div>

                            <asp:Panel ID="PanelSectores0" runat="server" Visible="False" BackColor="#c2c2c2" >
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="lblSector0" runat="server" Text="Buscar Sector:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtFiltro0" runat="server" CssClass="col-7"></asp:TextBox>
                                        <asp:Button ID="btnSector0" runat="server" OnClick="btnSector0_Click" Text="Buscar" />
                                    </div>
                                </div>

                                <div class="col-10" style="margin-top: 5px">
                                    <asp:Panel ID="Panel18" runat="server" Height="200px" ScrollBars="Vertical" Width="100%">
                                        <asp:GridView ID="grdSectores0" runat="server" AutoGenerateColumns="False" CssClass="table col-10" EmptyDataText="No hay Datos..." Width="100%"
                                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                            OnSelectedIndexChanged="grdSectores0_SelectedIndexChanged1">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Sector">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodigo0" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Descripcion Sector">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripcion0" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <div>
                                    <input id="btnCancelLC0" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                                </div>
                            </asp:Panel>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label20" runat="server" Text="Industria Nivel Act."></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtSudCod2" runat="server" CssClass="col-2"></asp:TextBox>
                                    <asp:DropDownList ID="ddlSubCodOcupaInd2" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlSubCodOcupaInd2_TextChanged"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px;display:none">
                                <div class="col-2"></div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDesOcupa2" runat="server" CssClass="col-2"></asp:TextBox>
                                    <asp:DropDownList ID="ddlDesOcupaInd2" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlDesOcupaInd2_TextChanged"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label21" runat="server" Text="Profesión:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtProfesionSocio2" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtProfesionSocio2_TextChanged"></asp:TextBox>
                                    <asp:DropDownList ID="ddlProfesionSocio3" runat="server" AutoPostBack="True" CssClass="col-7" OnTextChanged="ddlProfesionSocio3_TextChanged"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label22" runat="server" Text="Nombre Empresa o Lugar de trabajo:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtNombEmpReaTransa" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px; display:none">
                                <div class="col-2">
                                    <asp:Label ID="Label23" runat="server" Text="Dirección:"></asp:Label>
                                </div>
                                <div class="col-8">
                                    <asp:TextBox ID="txtDirecTrabReaTrans" runat="server" CssClass="col-9"></asp:TextBox>
                                </div>
                            </div>

                             <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">                                 
                                        <div class="col-10 flex caja">                                            
                                            <div class="col-5" style="width:40%; height=40%">
                                                <asp:Image ID="ImgFotoSocio" runat="server" Style="width: 60%" />
                                            </div>
                                            <div class="col-5" style="width:50%; height=50%">
                                                <asp:Image ID="ImgFotoFirma" runat="server" Style="width: 90%" />
                                            </div>
                                           
                                            <div class="flex flex-align-items-center flex-just-s-between flex-align-content-start" style="margin-top: 5px;display:none">
                                                <div class="col-9 caja txt-align-center">
                                                    <asp:Image ID="ImgFirmaRep" runat="server" Style="width: 100%" />
                                                </div>
                                                <div class="col-5 caja txt-align-center">
                                                    <asp:Image ID="ImgFotoRep" runat="server" Style="width: 60%" />
                                                </div>
                                            </div>                              
                                    </div>
                                </div>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label25" runat="server" Text="IDENTIFICACIÓN DE LA TRANSACCIÓN" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-8 caja">
                                 <div>
                                    <td>TIPO DE TRANSACCIÓN:
                                                             
                                    </td>
                                    <td>
                                        <asp:CheckBox ID="chkEfectivo" Text="Efectivo" runat="server" />
                                        <asp:CheckBox ID="chkCheque" Text="Cheque" runat="server" />
                                    </td>
                                </div>
                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center caja" style="margin-top: 5px; border-color: blue">
                                    <asp:Panel runat="server" ID="pnlOrigenfondos" CssClass="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-4">
                                            <div class="col-10">
                                                <asp:Label ID="lblOtros" runat="server" Text="ORIGEN DE LOS FONDOS:"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <asp:TextBox ID="txtOtros" runat="server" CssClass="col-9" Visible="false"></asp:TextBox>
                                                <asp:TextBox ID="txtOrigenOtros" Enabled="false" runat="server" Width="250px" TextMode="multiline" Visible="false"></asp:TextBox>
                                                <asp:TextBox ID="txtOrigFondos" Enabled="false" runat="server" CssClass="col-2"></asp:TextBox>                                               
                                                <asp:DropDownList ID="ddlOrigenFondos" CssClass="col-7" OnSelectedIndexChanged="ddlOrigenFondos_SelectedIndexChanged" AutoPostBack="true" runat="server"></asp:DropDownList>
                                                
                                            </div>
                                        </div>
                                        <div class="col-6" style="margin-top: 5px">
                                            <asp:Panel ID="pnlVvehiculo" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label26" runat="server" Text="Placa:"></asp:Label>
                                                        <asp:TextBox ID="txtVplaca" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="Label28" runat="server" Text="Modelo:"></asp:Label>
                                                        <asp:TextBox ID="txtVmodelo" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label27" runat="server" Text="Marca:"></asp:Label>
                                                        <asp:TextBox ID="txtVmarca" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="Label29" runat="server" Text="Año:"></asp:Label>
                                                        <asp:TextBox ID="txtVanio" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtVanio_FilteredTextBoxExtender" TargetControlID="txtVanio"
                                                             FilterType="Numbers, Custom" runat="server">
                                                </asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                                <div class="col-10">
                                                    <asp:Label ID="Label30" runat="server" Text="Comprador:"></asp:Label>
                                                    <asp:TextBox ID="txtVcomprador" runat="server" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlVentaInmuebles" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label31" runat="server" Text="Tipo:"></asp:Label>
                                                        <asp:TextBox ID="txtVItipo" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="Label32" runat="server" Text="Dueño:"></asp:Label>
                                                        <asp:TextBox ID="txtVIDueno" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label33" runat="server" Text="Direccion:"></asp:Label>
                                                        <asp:TextBox ID="txtVIdireccion" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="Label34" runat="server" Text="Comprador:"></asp:Label>
                                                        <asp:TextBox ID="txtVIComprador" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlGiroRemesa" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label35" runat="server" Text="Remesedora:"></asp:Label>
                                                        <asp:TextBox ID="txtGRremesedora" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="Label36" runat="server" Text="País de procedencia :"></asp:Label>
                                                        <asp:TextBox ID="txtGRpais" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label37" runat="server" Text="Persona quien envia la remesa:"></asp:Label>
                                                        <asp:TextBox ID="txtGRnombreremitente" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="Label38" runat="server" Text="Parentesco/ relación  :"></asp:Label>
                                                        <asp:TextBox ID="txtGRparentesco" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-10">
                                                    <asp:Label ID="Label39" runat="server" Text="Procedencia del envio de los fondos :"></asp:Label>
                                                    <asp:TextBox ID="txtGRmotivo" runat="server" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlLiquidacion" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label40" runat="server" Text="Lugar de trabajo:"></asp:Label>
                                                        <asp:TextBox ID="txtLLugarTrabajo" runat="server" CssClass="col-9"></asp:TextBox>
                                                        <asp:Label ID="Label41" runat="server" Text="Tiempo de ahorro:"></asp:Label>

                                                        <asp:TextBox ID="txtLtiempo" runat="server" CssClass="col-2"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="txtLtiempo_FilteredTextBoxExtender" TargetControlID="txtLtiempo"
                                                         FilterType="Numbers, Custom" runat="server">
                                                        </asp:FilteredTextBoxExtender>
                                                        <asp:DropDownList ID="ddlTipoTiempo" CssClass="col-3" runat="server">
                                                            <asp:ListItem Text="AÑO" Value="A" />
                                                            <asp:ListItem Text="MESES" Value="M" />
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label42" runat="server" Text="Dónde tenía los ahorros :"></asp:Label>
                                                        <asp:TextBox ID="txtlugarahorros" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlHerencia" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label43" runat="server" Text="Nombre del antecesor:"></asp:Label>
                                                        <asp:TextBox ID="txtHanteceor" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label44" runat="server" Text="Parentesco/relación:"></asp:Label>
                                                        <asp:TextBox ID="txtparentesco" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlPremio" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10" style="margin-top: 5px">
                                                    <asp:Label ID="Label45" runat="server" Text="Nombre del otorgante :"></asp:Label>
                                                    <asp:TextBox ID="txtPnombreotorgante" runat="server" CssClass="col-9"></asp:TextBox>
                                                    <asp:Label ID="Label46" runat="server" Text="Motivo detallado:"></asp:Label>
                                                    <asp:TextBox ID="txtPmotivo" runat="server" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlDeudas" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label47" runat="server" Text="Nombre del deudor:"></asp:Label>
                                                        <asp:TextBox ID="txtDdeudor" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label48" runat="server" Text="Parentesco/relación :"></asp:Label>
                                                        <asp:TextBox ID="txtDparentesco" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-10">
                                                    <asp:Label ID="Label49" runat="server" Text="Motivo detallado :"></asp:Label>
                                                    <asp:TextBox ID="txtDmotivo" runat="server" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                                </div>

                                            </asp:Panel>
                                            <asp:Panel ID="pnlOtros" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <asp:Label ID="Label50" runat="server" Text="Especificar a detalle:"></asp:Label>
                                                    <asp:TextBox ID="txtOMotivo" runat="server" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlCredito" runat="server" CssClass="col-10 flex flex-wrap" Visible="false">
                                                <div class="col-10 flex" style="margin-top: 5px">
                                                    <asp:Label ID="Label57" runat="server" Text="Información del crédito :"></asp:Label>
                                                    <asp:TextBox ID="txtOCredito" runat="server" CssClass="col-9" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlIngreNego" CssClass="col-10" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label58" runat="server" Text="Actividad económica del negocio"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtINActEcoNego" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label60" runat="server" Text="Lugar del Negocio"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtINLugNegocio" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label59" runat="server" Text="Detalle el producto que vende"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtINDetProdVente" CssClass="col-9" Height="50px" TextMode="MultiLine" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label61" runat="server" Text="Periodo de la ventas que corresponde el depósito"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtINPerVenCorrespondeDep" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlAhorroTrab" CssClass="col-10" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label62" runat="server" Text="Lugar del Trabajo"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtATLugTrabajo" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label63" runat="server" Text="Donde tenia los ahorros"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtATTeniaAhorros" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label64" runat="server" Text="Tiempo de ahorro"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtATTiempoAhorro" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5"></div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlPoliza" CssClass="col-10" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label65" runat="server" Text="Institucion financiera donde mantenía la inversión"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtPOInsFinanMantInver" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label66" runat="server" Text="Tiempo de ahorro"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtPOTiempoAho" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlPrestamosPersonal" CssClass="col-10" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label67" runat="server" Text="Nombre del prestamista"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtPPNomPrestamista" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label68" runat="server" Text="Parentesco/relación"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtPPParentescoRela" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-start flex-align-items-center caja" style="margin-top: 5px; border-color: red">
                                    <asp:Panel runat="server" ID="pnlDestinofondos" CssClass="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-4">
                                            <div class="col-10">
                                                <asp:Label ID="Label24" runat="server" Text="DESTINO DE LOS FONDOS:"></asp:Label>
                                            </div>
                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                                <asp:TextBox ID="txtUtilizFondOrg" Enabled="false" runat="server" CssClass="col-2"></asp:TextBox>
                                                <asp:DropDownList ID="ddlUtilizaFondos" CssClass="col-7" OnSelectedIndexChanged="ddlUtilizaFondos_SelectedIndexChanged" AutoPostBack="true" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-6">
                                            <asp:Panel runat="server" ID="pnlDesCredito" CssClass="col-10 flex flex-wrap">
                                                <div class="col-10" runat="server" id="DivUtiFondos">
                                                    <asp:TextBox ID="txtUtilizaFondOtros" Enabled="false" runat="server" TextMode="multiline" CssClass="col-9"></asp:TextBox>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlGiroNegProv" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label69" runat="server" Text="Inversión en productos/servicios"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtInvProd_serv" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label70" runat="server" Text="Adquisición de equipo/maquinaria"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtAdqEquiMaq" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label71" runat="server" Text="Pago por publicidad"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtPagPublicidad" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5"></div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlPagoEmpl" runat="server">
                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label72" runat="server" Text="Sueldos"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtSueldos" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label73" runat="server" Text="Bonificaciones"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtBonificaciones" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                                                    <div class="col-5">
                                                        <asp:Label ID="Label74" runat="server" Text="Decimo XIII"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtDecimoXIII" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-5">
                                                        <asp:Label ID="Label75" runat="server" Text="Decimo XIV"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtDecimoXIV" CssClass="col-9" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                        </div>
                                    </asp:Panel>
                                </div>

                            </div>

                            <div class="col-2 caja">
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdGuardaLicitud" runat="server" CssClass="col-10" OnClick="cmdGuardaLicitud_Click" Text="Grabar Licitud" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdImprimir" runat="server" CssClass="col-10" OnClick="cmdImprimir_Click" Text="Imprimir Licitud" Visible="false" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdDigitalizar" runat="server" CssClass="col-10" OnClick="cmdDigitalizar_Click" Text="Digitalizar Licitud" Visible="true" />
                                </div>
                                <div class="col-10 caja">
                                    <asp:Button ID="cmdModificar" runat="server" CssClass="col-10" OnClick="cmdModificar_Click" Text="Modificar Licitud" Visible="false" />
                                </div>
                                <div>
                                    <asp:Label ID="lblImprime" runat="server" Visible="false"></asp:Label>
                                    <asp:TextBox ID="txtsecuencia" Enabled="false" runat="server" Width="50px" Visible="false"></asp:TextBox>
                                    <asp:Label runat="server" ID="lblRolUsuario" Text="" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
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
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdImprimir" />
        </Triggers>

    </asp:UpdatePanel>
</asp:Content>
