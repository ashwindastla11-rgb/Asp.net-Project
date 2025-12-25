<%@ Page Title="User Feedback" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ViewFeedback.aspx.cs" Inherits="project1.ViewFeedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .feedback-container {
            background: #fff;
            padding: 40px;
            border-radius: 10px;
            margin-top: 40px;
            box-shadow: 0 0 20px rgba(0,0,0,0.1);
        }
        .gridstyle {
            width: 100%;
            border-collapse: collapse;
        }
        .gridstyle th {
            background: #2f5233;
            color: #fff;
            padding: 10px;
        }
        .gridstyle td {
            padding: 10px;
            border-bottom: 1px solid #ccc;
        }
        .btnreply {
            padding: 6px 12px;
            background-color: #2f5233;
            color: white;
            border: none;
            cursor: pointer;
            border-radius: 5px;
        }
        .btnreply[disabled] {
            background-color: gray;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-xxl py-5">
        <div class="container feedback-container">
            <h2 style="text-align:center; margin-bottom:30px; color:#2f5233;">User Feedback</h2>
            <asp:GridView 
                ID="GridView1" 
                runat="server"
                CssClass="gridstyle"
                AutoGenerateColumns="False" 
                DataKeyNames="Fb_id"
                OnRowCommand="GridView1_RowCommand"
                OnRowDataBound="GridView1_RowDataBound">

                <Columns>

                    <asp:BoundField DataField="Fb_id" HeaderText="ID" />
                    <asp:BoundField DataField="User_Name" HeaderText="User Name" />
                    <asp:BoundField DataField="Fb_msg" HeaderText="Feedback" />

                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <%# Convert.ToInt32(Eval("Fb_status")) == 0 ? "Pending" : "Replied" %>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button 
                                ID="btnReply" 
                                runat="server"
                                CssClass="btnreply"
                                CommandName="Reply"
                                CommandArgument="<%# Container.DataItemIndex %>"
                                Text="Reply" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>
        </div>
    </div>
</asp:Content>


