<%@ Page Title="About Us" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeFile="About.aspx.cs" Inherits="About" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        About
        <asp:DropDownList ID="DropDownList1" runat="server" 
            DataSourceID="SqlDataSource1" DataTextField="ItemName" 
            DataValueField="ItemName">
        </asp:DropDownList>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:BondDBConnectionString %>" 
            SelectCommand="SELECT [ItemName] FROM [ItemInfo] WHERE ([ItemType] = @ItemType)">
            <SelectParameters>
                <asp:ControlParameter ControlID="DropDownList1" Name="ItemType" 
                    PropertyName="SelectedValue" Type="String" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:ImageButton ID="ImageButton1" runat="server" Height="34px" 
            Width="61px" />
    </h2>
    <p>
        Put content here.
    </p>
</asp:Content>
