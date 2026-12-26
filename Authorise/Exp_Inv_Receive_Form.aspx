<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Exp_Inv_Receive_Form.aspx.cs" Inherits="Authorise_Exp_Inv_Receive_Form" %>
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
<div>
    <div> <asp:Label ID="lblbsl" runat="server" Text=""></asp:Label><asp:Label ID="lblrcvsl" runat="server" Text=""></asp:Label></div>
    <div class="w3-row">
        <div style="overflow:scroll; height:200px" class="w3-quarter w3-container w3-blue">
            <asp:GridView ID="GripendingRcvView" runat="server" Width="90%">
             <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="">
                                    <ItemTemplate>
                                      <asp:CheckBox ID="chkselect" AutoPostBack="true" runat="server" OnCheckedChanged="chkselect_CheckedChanged" />
                                    </ItemTemplate>
                                    <ControlStyle BackColor="ActiveCaption" Font-Bold="True" ForeColor="Aqua" />
                                </asp:TemplateField>

                                </Columns>
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
        </div>
        <div class="w3-threequarter">
            <div class="w3-row">
        <div class="w3-half">
  <div class="w3-third">Type of Bill</div>
  <div class="w3-twothird">
      <asp:DropDownList ID="Droptypebill" runat="server" Width="90%">
          <asp:ListItem>GRN</asp:ListItem>
          <asp:ListItem>Sevice Bill</asp:ListItem>
          <asp:ListItem>Repairing Bill</asp:ListItem>
          <asp:ListItem>Refilling Bill</asp:ListItem>
          <asp:ListItem>Civil Work Bill</asp:ListItem>
      </asp:DropDownList></div>
            </div>
        <div class="w3-half">
  <div class="w3-third">Concern Dept.</div>
  <div class="w3-twothird"><asp:DropDownList ID="Dropdept" runat="server" Width="90%">
          <asp:ListItem Selected="True">Audit</asp:ListItem>
          <asp:ListItem>Bank</asp:ListItem>
          <asp:ListItem>PTL</asp:ListItem>
      </asp:DropDownList></div>
            </div>
  </div>

          <div class="w3-row">
              <div class="w3-half">
  <div class="w3-third">Supplier Name</div>
  <div class="w3-twothird">
      <asp:TextBox ID="txtsuppname" runat="server" Width="90%"></asp:TextBox>
              </div>
                  </div>
                  <div class="w3-half">
  <div class="w3-third">Supplier Ref.</div>
  <div class="w3-twothird"><asp:TextBox ID="txtsupref" runat="server" Width="90%"></asp:TextBox></div>
  </div>
              </div>


          <div class="w3-row">
              <div class="w3-half">
  <div class="w3-third">GRN No</div>
  <div class="w3-twothird">
      <asp:TextBox ID="txtgrnno" runat="server" Width="90%"></asp:TextBox>
              </div>
                  </div>
              <div class="w3-half">
  <div class="w3-third">Value</div>
  <div class="w3-twothird"><asp:TextBox ID="txtvalue" runat="server" Width="90%"></asp:TextBox></div>
  </div>
              </div>


          <div class="w3-row">
              <div class="w3-half">
  <div class="w3-third">QC No</div>
  <div class="w3-twothird"><asp:TextBox ID="txtqcno" runat="server" Width="90%"></asp:TextBox>
              </div>
                  </div>
              <div class="w3-half">
  <div class="w3-third">GRN Date</div>
  <div class="w3-twothird"><asp:TextBox ID="txtgrndate" runat="server" Width="90%"></asp:TextBox>
              </div>
                  </div>
  </div>
          <div class="w3-row">
              <div class="w3-half">
  <div class="w3-third">PR No</div>
  <div class="w3-twothird"><asp:TextBox ID="txtprno" runat="server" Width="90%"></asp:TextBox>
      </div></div>
              <div class="w3-half">
  <div class="w3-third">Remarks</div>
  <div class="w3-twothird"><asp:TextBox ID="txtremarks" runat="server" Width="90%"></asp:TextBox></div>
  </div>
              </div>
            <div class="w3-row">
              <div class="w3-half">
  <div class="w3-third">Rcv Remarks</div>
  <div class="w3-twothird">
<asp:TextBox ID="txtrcvremarks" runat="server" Width="90%"></asp:TextBox>
  </div>
                  </div>
                  <div class="w3-half">
  <div class="w3-third"></div>
  <div class="w3-twothird">
       <asp:Button ID="btnreceive" runat="server" Text="Receive" Font-Bold="True" Width="120px" BackColor="#000066" ForeColor="White" Height="35px" OnClick="btnreceive_Click" />

  </div>
  </div>
</div>
        
</div>

    <div id="printdiv1" runat="server" class="divstyleforGridView">
        
           
        <asp:GridView ID="GridrcvdView" runat="server" Width="918px">
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
      </div>
    </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

