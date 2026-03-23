<%@ Page Language="C#" MasterPageFile="~/MasterPages/FormDetail.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="SP201000.aspx.cs" Inherits="Page_SP201000" Title="Shippo Carrier Mapping" %>
<%@ MasterType VirtualPath="~/MasterPages/FormDetail.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" runat="Server">
    <px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%" PrimaryView="Mappings" TypeName="ShippoAcumatica.ShippoCarrierMappingMaint">
        <CallbackCommands>
        </CallbackCommands>
    </px:PXDataSource>
</asp:Content>

<asp:Content ID="cont2" ContentPlaceHolderID="phF" runat="Server">
</asp:Content>

<asp:Content ID="cont3" ContentPlaceHolderID="phG" runat="Server">
    <px:PXGrid ID="grid" runat="server" DataSourceID="ds" Style="z-index: 100" Width="100%" Height="150px" SkinID="Primary" TabIndex="4500">
        <Levels>
            <px:PXGridLevel DataMember="Mappings" DataKeyNames="LineNbr">
                <RowTemplate>
                    <px:PXNumberEdit ID="edLineNbr" runat="server" DataField="LineNbr" />
                    <px:PXSelector ID="edShipVia" runat="server" DataField="ShipVia" CommitChanges="True" />
                    <px:PXTextEdit ID="edShippoCarrierAccount" runat="server" DataField="ShippoCarrierAccount" />
                    <px:PXTextEdit ID="edShippoServiceToken" runat="server" DataField="ShippoServiceToken" />
                    <px:PXCheckBox ID="edActive" runat="server" DataField="Active" />
                </RowTemplate>
                <Columns>
                    <px:PXGridColumn DataField="LineNbr" TextAlign="Right" Width="70px" />
                    <px:PXGridColumn DataField="ShipVia" Width="180px" CommitChanges="True" />
                    <px:PXGridColumn DataField="ShippoCarrierAccount" Width="220px" />
                    <px:PXGridColumn DataField="ShippoServiceToken" Width="220px" />
                    <px:PXGridColumn DataField="Active" TextAlign="Center" Type="CheckBox" Width="80px" />
                </Columns>
            </px:PXGridLevel>
        </Levels>
        <AutoSize Container="Window" Enabled="True" MinHeight="150" />
    </px:PXGrid>
</asp:Content>
