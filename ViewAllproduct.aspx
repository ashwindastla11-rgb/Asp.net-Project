<%@ Page Title="All Products" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ViewAllproduct.aspx.cs" Inherits="project1.ViewAllproduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* 🎨 Product Grid Layout */
        .product-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;   /* centers all product cards */
            align-items: flex-start;
            gap: 25px;                 /* space between cards */
            padding: 30px 20px;
            background-color: #f8f9fa;
        }

        .product-card {
            background: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            padding: 15px;
            text-align: center;
            transition: transform 0.2s, box-shadow 0.2s;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            height: 360px;
            width: 220px; /* ✅ Keeps all cards uniform and centered */
        }

        .product-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
        }

        /* 🖼 Image fixed small and clean */
        .product-card img {
            width: 100%;
            height: 150px;
            object-fit: cover;
            border-radius: 10px;
            margin-bottom: 10px;
            background-color: #f9f9f9;
        }

        .product-name {
            font-size: 17px;
            font-weight: 600;
            color: #222;
            margin-bottom: 5px;
            text-transform: capitalize;
        }

        .product-desc {
            font-size: 13px;
            color: #666;
            margin-bottom: 10px;
            height: 40px;
            overflow: hidden;
        }

        .product-price {
            font-size: 15px;
            color: #007bff;
            font-weight: bold;
            margin-bottom: 10px;
        }

        .view-btn {
            background-color: #007bff;
            color: white;
            border: none;
            padding: 6px 14px;
            border-radius: 6px;
            cursor: pointer;
            transition: background 0.3s;
        }

        .view-btn:hover {
            background-color: #0056b3;
        }

        /* 📱 Responsive design (mobile/tablet) */
        @media (max-width: 768px) {
            .product-container {
                gap: 20px;
            }

            .product-card {
                width: 45%; /* 2 cards per row on tablet/mobile */
            }
        }

        @media (max-width: 480px) {
            .product-card {
                width: 90%; /* 1 card per row on small screens */
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="product-container">
        <asp:DataList ID="DataList1" runat="server" RepeatColumns="4" RepeatDirection="Horizontal" Height="793px" Width="1469px">
            <ItemTemplate>
                <div class="product-card">
                    <asp:ImageButton ID="ImageButton1" runat="server"
                        ImageUrl='<%# Eval("Product_image") %>'
                        CommandArgument='<%# Eval("Product_id") %>'
                        OnCommand="ImageButton1_Command"
                        AlternateText="Product Image" />

                    <div class="product-name"><%# Eval("Product_name") %></div>
                    <div class="product-desc"><%# Eval("Product_description") %></div>
                    <div class="product-price">₹ <%# Eval("Product_price") %></div>

                    <asp:Button ID="Button1" runat="server" Text="View Details"
                        CssClass="view-btn"
                        CommandArgument='<%# Eval("Product_id") %>'
                        OnCommand="ImageButton1_Command" />
                </div>
            </ItemTemplate>
        </asp:DataList>
    </div>
</asp:Content>