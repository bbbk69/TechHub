<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VerifyEmail2.aspx.cs" Inherits="Assignment.VerifyEmail2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css"/>
    <!-- Add FontAwesome for icon support -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.3/css/all.min.css" rel="stylesheet"/>
    <title>Email Verification</title>
      <style>
        body {
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
         
            font-family: Arial, sans-serif;
        }

        .card {
            background: white;
            padding: 30px;
            border-radius: 8px;
            width: 100%;
            max-width: 400px;
            text-align: center;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        }

        .circle {
            width: 60px;
            height: 60px;
            border-radius: 50%;
            display: flex;
            justify-content: center;
            align-items: center;
            margin: 0 auto 20px;
        }

        .success-circle {
            background-color: #4CAF50;
        }

        .error-circle {
            background-color: #dc3545;
        }

        .icon {
            color: white;
            font-size: 30px;
        }

        h2 {
            color: #333;
            margin-bottom: 15px;
            font-size: 24px;
        }

        .message {
            color: #666;
            margin-bottom: 25px;
            line-height: 1.5;
        }

        .help-text {
            color: #888;
            font-size: 14px;
        }

        .error {
            color: #dc3545;
        }

        .success {
            color: #28a745;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="card">
            <asp:Panel ID="StatusIcon" runat="server">
                <div class="circle success-circle">
                    <span class="icon">✓</span>
                </div>
            </asp:Panel>

            <h2>Email Verification</h2>

            <asp:Label ID="lblMessage" runat="server" CssClass="message">
                Your email was verified. You can continue to Login.
            </asp:Label>

            <a href="index.aspx" class="help-text">Back to Home Page</a>
        </div>
    </form>
</body>
</html>
