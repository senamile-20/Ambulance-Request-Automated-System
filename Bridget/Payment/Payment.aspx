<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="Bridget.Account.Payment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-center align-items-center flex-column" style="min-height: 70vh;">
        <div class="card shadow-sm w-100" style="max-width: 500px;">
            <div class="card-header text-center bg-danger text-white">
                <h4 class="mb-0">Payment Details</h4>
            </div>
            <div class="card-body">

                <!-- Status / messages -->
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger mb-3" />

                <!-- Step 1: Choose payment type -->
                <div id="paymentSelection" runat="server" class="mb-3">
                    <h5>Select Payment Type</h5>
                    <asp:RadioButtonList ID="rblPaymentType" runat="server" CssClass="d-flex flex-column"
                        RepeatDirection="Vertical" AutoPostBack="true" OnSelectedIndexChanged="rblPaymentType_SelectedIndexChanged">
                        <asp:ListItem Text="Cash" Value="Cash"></asp:ListItem>
                        <asp:ListItem Text="Installment" Value="Installment"></asp:ListItem>
                          <asp:ListItem Text="Card Payment" Value="Card Payment"></asp:ListItem>
                        
                    </asp:RadioButtonList>
                </div>

                <!-- Step 2: Installment options -->
                <div id="installmentOptions" runat="server" class="mb-3" style="display:none;">
                    <h5>Select Frequency</h5>
                    <asp:DropDownList ID="ddlFrequency" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Weekly" Value="Weekly" />
                        <asp:ListItem Text="Bi-weekly" Value="Bi-weekly" />
                        <asp:ListItem Text="Monthly" Value="Monthly" />
                    </asp:DropDownList>
                    <div class="d-grid mt-2">
                        <asp:Button ID="btnConfirmInstallment" runat="server" CssClass="btn btn-primary" Text="Confirm Installment" OnClick="btnConfirmInstallment_Click" />
                    </div>
                </div>

                <!-- Step 3: Cash payment button -->
                <div id="cashPaymentDiv" runat="server" class="d-grid mb-3" style="display:none;">
                    <asp:Button ID="btnPayCash" runat="server" CssClass="btn btn-danger" Text="Pay Now" OnClick="btnPayCash_Click" />
                </div>

                <!-- oustanding installments -->
                <asp:Label ID="Label1" runat="server" CssClass="text-success" />
                <asp:Label ID="lblCurrentDue" runat="server" CssClass="fw-bold" />
                <asp:Button ID="btnPayCurrent" runat="server" Text="Pay Current Installment" CssClass="btn btn-danger" OnClick="btnPayCurrent_Click" />
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" DataKeyNames="PaymentID" CssClass="table table-bordered mt-3">
                    <Columns>
                        <asp:BoundField DataField="paymentID" HeaderText="Payment ID" />
                        <asp:BoundField DataField="paymentType" HeaderText="Type" />
                        <asp:BoundField DataField="installmentAmount" HeaderText="Amount" DataFormatString="C2" />
                        <asp:BoundField DataField="paymentDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="paymentStatus" HeaderText="Status" />
                    </Columns>
                </asp:GridView>


                <!-- Step 4: Payment history -->
                <div id="paymentHistoryDiv" style="display:none;">
                    <h5>Payment History</h5>
                    <asp:GridView ID="gvPayments" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="paymentDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="installmentAmount" HeaderText="Amount" DataFormatString="{0:C}" />
                            <asp:BoundField DataField="paymentStatus" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button ID="btnPayPending" runat="server" Text="Pay Now"
                                        CssClass="btn btn-sm btn-success"
                                        CommandArgument='<%# Eval("paymentID") %>'
                                        OnClick="btnPayPending_Click"
                                        Visible='<%# Eval("paymentStatus").ToString() == "unpaid" %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="mb-3">
                    <asp:Button ID="backBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Back" OnClick="backBtn_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

