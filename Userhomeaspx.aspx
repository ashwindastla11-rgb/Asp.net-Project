<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Userhomeaspx.aspx.cs" Inherits="project1.Userhomeaspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background-color: #ffffff;
            font-family: 'Segoe UI', sans-serif;
        }

        .category-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 30px;
            padding: 40px;
            background-color: #f8f9fa;
        }

        .category-card {
            width: 240px;
            height: 300px;
            background-color: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
            text-align: center;
            padding: 20px;
            transition: transform 0.2s ease, box-shadow 0.2s ease;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

        .category-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 16px rgba(0, 0, 0, 0.15);
        }

        .category-card img {
            max-width: 100%;
            max-height: 180px;
            object-fit: contain;
            border-radius: 10px;
            background-color: #f1f1f1;
        }

        .category-name {
            margin-top: 10px;
            font-size: 18px;
            font-weight: 600;
            color: #333;
        }

        .category-description {
            color: #666;
            font-size: 14px;
            margin-top: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="category-container">

        <asp:DataList ID="DataList1" runat="server" RepeatColumns="3" 
            RepeatDirection="Horizontal" Height="700px" Width="1431px">
            <ItemTemplate>
                <div class="category-card">
                    <asp:ImageButton 
                        ID="ImageButton1" 
                        runat="server" 
                        ImageUrl='<%# Eval("Category_image") %>' 
                        CommandArgument='<%# Eval("Category_id") %>' 
                        OnCommand="ImageButton1_Command" Height="141px" />
                    
                    <div class="category-name">
                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("Category_name") %>'></asp:Label>
                    </div>

                    <div class="category-description">
                        <asp:Label ID="Label2" runat="server" Text='<%# Eval("Category_description") %>'></asp:Label>
                    </div>
                </div>
            </ItemTemplate>
        </asp:DataList>

        <!-- FEEDBACK BUTTON (FIXED) -->
        <div style="text-align:center; margin-top:20px;">
            <asp:LinkButton ID="lnkFeedback" runat="server" 
                PostBackUrl="~/UserSendFeedback.aspx"
                CssClass="btn btn-primary">✍️ Send Feedback</asp:LinkButton>
        </div>

    </div>
</asp:Content>







