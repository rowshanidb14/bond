<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ExpInvStatus_Form.aspx.cs" Inherits="Authorise_ExpInvTrans_Form" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
      <style>
         .modal
{
    position: fixed;
    z-index: 999;
    height: 100%;
    width: 100%;
    top: 0;
  
    filter: alpha(opacity=60);
    opacity: 0.6;
    -moz-opacity: 0.8;
}
.center
{
    z-index: 1000;
    margin: 300px auto;
    padding: 10px;
    width: 130px;
    background-color: White;
    border-radius: 10px;
    filter: alpha(opacity=100);
    opacity: 1;
    -moz-opacity: 1;
}
.center img
{
    height: 128px;
    width: 128px;
}
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

  <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="updatepan1">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="../AppImg/loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>
<asp:UpdatePanel ID="updatepan1" UpdateMode="Conditional" runat="server">
    
    <ContentTemplate>
        <div align="center" style="background-color: #D4D4D4; font-size: large;" >Bill Receive Form</div>
<div style="padding:2%">

    <div> <asp:Label ID="lblbsl" runat="server" Text=""></asp:Label><asp:Label ID="lblrcvsl" runat="server" Text=""></asp:Label></div>
   
             <div class="w3-row">
        <div class="w3-half">
  <div class="w3-third">Select Year</div>
  <div class="w3-twothird">
      <asp:DropDownList ID="Dropyear" runat="server" Width="90%" AutoPostBack="True" OnSelectedIndexChanged="Dropyear_SelectedIndexChanged">
          <asp:ListItem>2025</asp:ListItem>
          <asp:ListItem>2024</asp:ListItem>
          <asp:ListItem>2023</asp:ListItem>
          <asp:ListItem>2022</asp:ListItem>
          <asp:ListItem>2021</asp:ListItem>
          <asp:ListItem>2020</asp:ListItem>
          <asp:ListItem>2019</asp:ListItem>
          <asp:ListItem>2018</asp:ListItem>
      </asp:DropDownList></div>
            </div>
        <div class="w3-half">
  <div class="w3-third">Select Invoice</div>
  <div class="w3-twothird">
      <asp:TextBox ID="txtinvno" runat="server" Width="300px" AutoPostBack="True" OnTextChanged="txtinvno_TextChanged"></asp:TextBox>
             <ajaxtoolkit:AutoCompleteExtender ID="txtinvno_AutoCompleteExtender" runat="server" ServiceMethod="Searchinv" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtinvno">
                        </ajaxtoolkit:AutoCompleteExtender>
      <asp:Label ID="lblinvsl" runat="server"></asp:Label>

  </div>
            </div>
  </div>
             <div class="w3-row">
        <div class="w3-half">
  <div class="w3-third">Select Status</div>
  <div class="w3-twothird">
      <asp:DropDownList ID="dropinvstatus" runat="server" Width="90%">
          <asp:ListItem>Pending</asp:ListItem>
          <asp:ListItem>Running</asp:ListItem>
          <asp:ListItem>Closed</asp:ListItem>
          
      </asp:DropDownList>
      </div>
            </div>
                  <div class="w3-half">
  <div class="w3-third">Remarks</div>
  <div class="w3-twothird">
       <asp:TextBox ID="txtremarks" runat="server" Width="100%"></asp:TextBox>
      </div>
            </div>
                 </div>


    <div id="printdiv1" runat="server" class="divstyleforGridView">
        
           
        <asp:GridView ID="GriddetailsView" runat="server" Width="918px">
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
      </div>
       <div class="w3-row">
   <div class="w3-third">.</div>
  <div class="w3-twothird">
      <asp:Button ID="Button1" runat="server" Text="Save" BackColor="#000066" ForeColor="White" Width="153px" OnClick="Button1_Click" />
      </div>
           </div>
           </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

