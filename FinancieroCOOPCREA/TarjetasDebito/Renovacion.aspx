<%@ Page Title="Cobro Tarjeta de Débito" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Renovacion.aspx.cs" Inherits="RenovacionTarjetaDebito" UICulture="es" Culture="es-MX" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>
<%@ Register Src="../UserControls/SINOMessagebox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style>        
        .input-error{border:2px solid #e74c3c!important;background-color:#fdf2f2!important}.input-success{border:2px solid #27ae60!important;background-color:#f2fdf2!important}.error-message{color:#e74c3c;font-size:12px;margin-top:5px;display:none}.search-container{position:relative;box-shadow:0 2px 8px rgb(0 0 0 / .1);border-radius:8px;background:#fff}.btn-disabled{opacity:.6;cursor:not-allowed}.page-title{color:#2c3e50;font-size:24px;font-weight:600;margin-bottom:25px;padding-bottom:10px;border-bottom:2px solid #3498db}.search-section{background:#f8f9fa;padding:20px;border-radius:6px;margin-bottom:25px;border:1px solid #e9ecef}.search-label{font-weight:600;color:#495057;font-size:14px;margin-bottom:8px;display:block}.configuracionControles{padding:10px 12px!important;font-size:14px!important;border:2px solid #ced4da!important;border-radius:4px!important;transition:border-color 0.15s ease-in-out,box-shadow 0.15s ease-in-out!important;background-color:#ffffff!important;font-family:inherit!important}.configuracionControles:focus{outline:0!important;border-color:#80bdff!important;box-shadow:0 0 0 .2rem rgb(0 123 255 / .25)!important}.botonesFormularios{padding:10px 20px!important;font-size:14px!important;font-weight:500!important;border-radius:4px!important;border:none!important;cursor:pointer!important;transition:all 0.15s ease-in-out!important;text-align:center!important;display:inline-block!important;line-height:1.5!important;min-width:120px!important}.botonesFormularios:hover{transform:translateY(-1px)!important;box-shadow:0 4px 8px rgb(0 0 0 / .15)!important}.botonesFormularios:active{transform:translateY(0)!important}.button-group{display:flex;gap:15px;align-items:center;flex-wrap:wrap}.table{border-collapse:collapse!important;margin-top:20px!important;box-shadow:0 2px 8px rgb(0 0 0 / .1)!important;border-radius:6px!important;overflow:hidden!important}.table th{background:#f8f9fa!important;color:#495057!important;font-weight:600!important;padding:12px 8px!important;border-bottom:2px solid #dee2e6!important;font-size:13px!important;text-align:center!important}.table td{padding:10px 8px!important;border-bottom:1px solid #dee2e6!important;font-size:13px!important;vertical-align:middle!important;text-align:center!important}.table tr:nth-child(even){background-color:#f8f9fa!important}.table tr:hover{background-color:#e9ecef!important;transition:background-color 0.15s ease-in-out!important}.btn-action{padding:6px 12px!important;font-size:12px!important;font-weight:500!important;border-radius:4px!important;border:none!important;cursor:pointer!important;background-color:#007bff!important;color:white!important;transition:all 0.15s ease-in-out!important}.btn-action:hover{background-color:#0056b3!important;transform:translateY(-1px)!important;box-shadow:0 2px 4px rgb(0 0 0 / .2)!important}@media (max-width:768px){.search-section{padding:15px}.button-group{flex-direction:column;align-items:stretch}.configuracionControles{width:100%!important}.botonesFormularios{width:100%!important;margin-bottom:10px!important}}.main-container{border-radius:8px;padding:30px;margin:20px auto}.loading{opacity:.7;pointer-events:none}.configuracionControles::placeholder{color:#6c757d!important;opacity:1!important}.search-section{position:relative}.input-container{position:relative}.empty-state{text-align:center;padding:40px 20px;color:#6c757d;font-style:italic}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            
            <uc2:SINOMessageBox ID="BotonConfirmaEjecutar" runat="server"/>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            
            <asp:TextBox Visible="False" ID="NumeroCuentaSeleccionado" runat="server"></asp:TextBox>
            <asp:TextBox Visible="False" ID="TarjetaFormateadaSeleccionada" runat="server"></asp:TextBox>
            <asp:TextBox Visible="False" ID="CedulaSeleccionada" runat="server"></asp:TextBox>

            <div class="col-10 main-container">
                <h3 class="page-title">Cobro Tarjeta de Débito</h3>
                
                <div class="search-section">
                    <div style="display: flex; justify-content: space-between; align-items: flex-end; flex-wrap: wrap; gap: 20px;">
                        
                        <div class="input-container" style="flex: 1; min-width: 250px;">
                            <label class="search-label">Buscar por cédula o código de socio:</label>
                            <asp:TextBox ID="txtInputConsulta" runat="server" 
                                       CssClass="configuracionControles" 
                                       Width="100%" 
                                       placeholder="Ingrese número de cédula o código de socio (ej: 1234567890)"
                                       OnTextChanged="BuscarPorCedulaYCodigoSocio"
                                       MinLength="4"
                                       MaxLength="13"></asp:TextBox>
                        </div>
                        
                        <div class="button-group">
                            <asp:Button ID="btnEjecutar" runat="server" 
                                        CssClass="botonesFormularios" 
                                        Text="Buscar" 
                                        OnClick="BuscarPorCedulaYCodigoSocio" />
                            <asp:Button ID="btnLimpiar" runat="server" 
                                        CssClass="botonesFormularios"
                                        Text="Limpiar" 
                                        OnClick="BtnLimpiar_Click" />
                        </div>
                    </div>
                </div>

                <!-- Tabla de resultados -->
                <div style="margin-top: 30px;">
                    <asp:GridView ID="gvResultados" runat="server" AutoGenerateColumns="false" 
                                  CssClass="table table-striped" style="width: 100%;" 
                                  EmptyDataText="<%# GetEmptyDataText() %>" 
                                  OnRowCommand="GridViewResultados_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="CUEN_NUMERO_CUENTA" HeaderText="Cuenta">
                                <ItemStyle Width="12%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="MCLI_NUMERO_ID" HeaderText="Cédula">
                                <ItemStyle Width="12%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="CODIGO_SOCIO" HeaderText="Cod. Socio">
                                <ItemStyle Width="10%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="DESC_TIPO_RENOVACION" HeaderText="Tipo Renovación">
                                <ItemStyle Width="15%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="TARJETA_FORMATEADA" HeaderText="Tarjeta">
                                <ItemStyle Width="13%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="FECHA_RENOVACION" HeaderText="F. Renovación" DataFormatString="{0:dd/MM/yyyy}">
                                <ItemStyle Width="12%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="VALOR_COBRO" HeaderText="Valor Cobro">
                                <ItemStyle Width="10%"></ItemStyle>
                            </asp:BoundField>
                            
                            <asp:TemplateField HeaderText="Acciones" ItemStyle-Width="8%">
                                <ItemTemplate>
                                    <asp:Button ID="btnPagar" runat="server" 
                                                Text="Ejecutar" 
                                                CssClass="btn-action" 
                                                CommandName="EjecutarTarjeta" 
                                                CommandArgument='<%# Eval("MCLI_NUMERO_ID") + "," + Eval("TARJETA_FORMATEADA") + "," + Eval("CUEN_NUMERO_CUENTA") %>' 
                                                ToolTip="Ejecutar cobro de renovación" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="table-header" />
                        <RowStyle CssClass="table-row" />
                        <AlternatingRowStyle CssClass="table-row-alt" />
                    </asp:GridView>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:Button ID="cmdBuscaCredito" runat="server" Text="Button" OnClick="BuscarPorCedulaYCodigoSocio" style="display: none"/>
    <div class="popup_Buttons" style="display: none">
        <input id="btnOkay" value="Done" type="button" />
        <input id="btnCancel" value="Cancel" type="button" />
    </div>
    <div id="Panel1" style="display: none;">
        <iframe id="frameeditexpanse" frameborder="0" src="prueba.aspx"
            style="width: 100%; height: 100vh; position: fixed; top: 0; left: 0;"></iframe>
    </div>
</asp:Content>
