<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Tutorial.aspx.cs" Inherits="Authorise_Tutorial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <div>
        <div align="center" style="font-size: 21px; background-color: #660066; color: #CCFFFF;">Load Data from SQL to Dropdown List</div>
<br /><br /><br /><br />
        <div align="center">
            <asp:Button ID="Button1" runat="server" Text="Load Invoice No" OnClick="Button1_Click" />
&nbsp;&nbsp; <asp:Button ID="Button2" runat="server" Text="Load File No" OnClick="Button2_Click" /></div>
        <br />
        <div align="center">File No</div><div align="center">
            <asp:DropDownList ID="DropDownList1" runat="server" Font-Bold="True" Font-Size="Medium" Width="200px"></asp:DropDownList>
            <br />
        </div>

    </div>
</asp:Content>

