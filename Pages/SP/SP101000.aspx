<%@ Page Language="C#" MasterPageFile="~/MasterPages/TabView.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="SP101000.aspx.cs" Inherits="Page_SP101000" Title="Shippo Preferences" %>
<%@ MasterType VirtualPath="~/MasterPages/TabView.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" Runat="Server">
    <px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%" TypeName="ShippoAcumatica.ShippoSetupMaint" PrimaryView="Setup">
        <CallbackCommands>
        </CallbackCommands>
    </px:PXDataSource>
</asp:Content>
<asp:Content ID="cont2" ContentPlaceHolderID="phF" Runat="Server">
    <px:PXFormView ID="frmSetup" runat="server" DataSourceID="ds" Height="150px" Style="z-index: 100" Width="100%" DataMember="Setup">
        <Template>
            <!-- API Settings -->
            <px:PXLayoutRule runat="server" GroupCaption="API Settings" LabelsWidth="SM" ControlSize="XM" StartColumn="True" />
            <px:PXTextEdit ID="edApiToken" runat="server" TextMode="Password" AlreadyLocalized="False" CommitChanges="True" DataField="ApiToken" />
            <px:PXCheckBox ID="edTestMode" runat="server" CommitChanges="True" DataField="TestMode" AlignLeft="true" />

            <!-- Defaults -->
            <px:PXLayoutRule runat="server" GroupCaption="Defaults" LabelsWidth="SM" ControlSize="XM" />
            <px:PXTextEdit ID="edDefaultCarrierAccount" runat="server" CommitChanges="True" DataField="DefaultCarrierAccount" />
            <px:PXTextEdit ID="edDefaultParcelTemplate" runat="server" CommitChanges="True" DataField="DefaultParcelTemplate" />
            <px:PXDropDown ID="edWeightUnit" runat="server" CommitChanges="True" DataField="WeightUnit" Size="XM" />
            <px:PXDropDown ID="edDimensionUnit" runat="server" CommitChanges="True" DataField="DimensionUnit" Size="XM" />
            <px:PXDropDown ID="edLabelFormat" runat="server" CommitChanges="True" DataField="LabelFormat" Size="XM" />
            <px:PXTextEdit ID="edCarrierAccounts" runat="server" CommitChanges="True" DataField="CarrierAccounts" Size="XL" />

            <!-- From/Origin Address -->
            <px:PXLayoutRule runat="server" GroupCaption="From/Origin Address" LabelsWidth="SM" ControlSize="XM" />
            <px:PXTextEdit ID="edFromName" runat="server" CommitChanges="True" DataField="FromName" />
            <px:PXTextEdit ID="edFromPhone" runat="server" CommitChanges="True" DataField="FromPhone" />
            <px:PXTextEdit ID="edFromEmail" runat="server" CommitChanges="True" DataField="FromEmail" />
            <px:PXTextEdit ID="edFromStreet1" runat="server" CommitChanges="True" DataField="FromStreet1" />
            <px:PXTextEdit ID="edFromStreet2" runat="server" CommitChanges="True" DataField="FromStreet2" />
            <px:PXTextEdit ID="edFromCity" runat="server" CommitChanges="True" DataField="FromCity" />
            <px:PXTextEdit ID="edFromState" runat="server" CommitChanges="True" DataField="FromState" />
            <px:PXTextEdit ID="edFromZip" runat="server" CommitChanges="True" DataField="FromZip" />
            <px:PXTextEdit ID="edFromCountry" runat="server" CommitChanges="True" DataField="FromCountry" />

            <!-- Return Address -->
            <px:PXLayoutRule runat="server" GroupCaption="Return Address" LabelsWidth="SM" ControlSize="XM" StartColumn="True" />
            <px:PXTextEdit ID="edReturnName" runat="server" CommitChanges="True" DataField="ReturnName" />
            <px:PXTextEdit ID="edReturnPhone" runat="server" CommitChanges="True" DataField="ReturnPhone" />
            <px:PXTextEdit ID="edReturnEmail" runat="server" CommitChanges="True" DataField="ReturnEmail" />
            <px:PXTextEdit ID="edReturnStreet1" runat="server" CommitChanges="True" DataField="ReturnStreet1" />
            <px:PXTextEdit ID="edReturnStreet2" runat="server" CommitChanges="True" DataField="ReturnStreet2" />
            <px:PXTextEdit ID="edReturnCity" runat="server" CommitChanges="True" DataField="ReturnCity" />
            <px:PXTextEdit ID="edReturnState" runat="server" CommitChanges="True" DataField="ReturnState" />
            <px:PXTextEdit ID="edReturnZip" runat="server" CommitChanges="True" DataField="ReturnZip" />
            <px:PXTextEdit ID="edReturnCountry" runat="server" CommitChanges="True" DataField="ReturnCountry" />

            <!-- Options -->
            <px:PXLayoutRule runat="server" GroupCaption="Options" LabelsWidth="SM" ControlSize="XM" />
            <px:PXCheckBox ID="edAddressValidation" runat="server" CommitChanges="True" DataField="AddressValidation" AlignLeft="true" />
            <px:PXTextEdit ID="edWebhookURL" runat="server" CommitChanges="True" DataField="WebhookURL" />
        </Template>
        <AutoSize Container="Window" Enabled="True" MinHeight="200" />
    </px:PXFormView>
</asp:Content>
