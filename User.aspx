<%@ Page Title="User Registration" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="User.aspx.cs" Inherits="project1.User" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .register-container {
            padding: 40px 20px;
            min-height: 100vh;
        }

        .register-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            padding: 40px 50px;
            max-width: 500px;
            margin: 0 auto;
        }

        .register-card h2 {
            text-align: center;
            color: #2563eb;
            margin-bottom: 25px;
            font-weight: 600;
            letter-spacing: 1px;
        }

        .form-group {
            margin-bottom: 18px;
        }

        .form-group label {
            display: block;
            color: #334155;
            font-size: 14px;
            margin-bottom: 6px;
            font-weight: 500;
        }

        .form-group input[type="text"],
        .form-group input[type="password"],
        .form-group input[type="email"],
        .form-group textarea {
            width: 100%;
            padding: 10px 12px;
            border-radius: 8px;
            border: 1px solid #cbd5e1;
            background-color: #f8fafc;
            color: #1e293b;
            font-size: 15px;
            outline: none;
            box-sizing: border-box;
        }

        .form-group input:focus,
        .form-group textarea:focus {
            border-color: #2563eb;
            background-color: #ffffff;
            box-shadow: 0 0 0 2px rgba(37, 99, 235, 0.15);
        }

        .btn-register {
            width: 100%;
            padding: 12px;
            border-radius: 8px;
            background-color: #2563eb;
            color: white;
            font-weight: 600;
            border: none;
            cursor: pointer;
            font-size: 16px;
            transition: all 0.3s ease;
            margin-top: 10px;
        }

        .btn-register:hover {
            background-color: #1d4ed8;
        }

        .error-msg {
            color: #dc2626;
            font-size: 13px;
            display: block;
            margin-top: 4px;
        }

        .success-msg {
            color: #16a34a;
            text-align: center;
            margin-top: 15px;
            font-weight: 500;
            display: block;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="register-container">
        <div class="register-card">
            <h2>📝 User Registration</h2>

            <div class="form-group">
                <label for="TextBox1">Name</label>
                <asp:TextBox ID="TextBox1" runat="server" placeholder="Enter full name"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                    ControlToValidate="TextBox1" CssClass="error-msg"
                    ErrorMessage="* Name is required" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox2">Email</label>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="Email" placeholder="Enter email"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ControlToValidate="TextBox2" CssClass="error-msg"
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                    ErrorMessage="* Enter a valid email" Display="Dynamic"></asp:RegularExpressionValidator>
            </div>

            <div class="form-group">
                <label for="TextBox3">Phone</label>
                <asp:TextBox ID="TextBox3" runat="server" placeholder="Enter 10-digit phone number"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                    ControlToValidate="TextBox3" CssClass="error-msg"
                    ValidationExpression="^[6-9]\d{9}$"
                    ErrorMessage="* Enter valid phone number" Display="Dynamic"></asp:RegularExpressionValidator>
            </div>

            <div class="form-group">
                <label for="TextBox4">Address</label>
                <asp:TextBox ID="TextBox4" runat="server" TextMode="MultiLine" Rows="2" placeholder="Enter full address"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                    ControlToValidate="TextBox4" CssClass="error-msg"
                    ErrorMessage="* Address is required" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox5">Pincode</label>
                <asp:TextBox ID="TextBox5" runat="server" placeholder="Enter pincode"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                    ControlToValidate="TextBox5" CssClass="error-msg"
                    ErrorMessage="* Pincode is required" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox6">Username</label>
                <asp:TextBox ID="TextBox6" runat="server" placeholder="Choose a username"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                    ControlToValidate="TextBox6" CssClass="error-msg"
                    ErrorMessage="* Username is required" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox7">Password</label>
                <asp:TextBox ID="TextBox7" runat="server" TextMode="Password" placeholder="Enter password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server"
                    ControlToValidate="TextBox7" CssClass="error-msg"
                    ErrorMessage="* Password is required" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <asp:Button ID="Button1" runat="server" CssClass="btn-register" Text="Register" OnClick="Button1_Click" />

            <asp:Label ID="Label1" runat="server" CssClass="success-msg" Text=""></asp:Label>
        </div>
    </div>
</asp:Content>