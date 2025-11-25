<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManagePayment.aspx.cs" Inherits="Bridget.ManagerPrivate.ManagerView.ManagePayment" MasterPageFile="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-4">
        <h2 class="text-center text-danger mb-4">Manage Payments - ER24</h2>

        <div class="mb-3">
            <asp:Button ID="backBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Back" OnClick="backBtn_Click" />
        </div>


        <div class="d-flex mb-4">
            <asp:Button ID="unpaidBtn" runat="server" CssClass="btn btn-outline-danger me-2" Text="Unpaid" OnClick="unpaidBtn_Click"  />
            <asp:Button ID="paidBtn" runat="server" CssClass="btn btn-outline-danger me-2" Text="Paid" OnClick="paidBtn_Click" />
            <asp:Button ID="instalBtn" runat="server" CssClass="btn btn-outline-danger me-2" Text="Installment" OnClick="instalBtn_Click" />
            <asp:Button ID="cashBtn" runat="server" CssClass="btn btn-outline-danger me-2" Text="Cash" OnClick="cashBtn_Click" />
            <asp:Button ID="medBtn" runat="server" CssClass="btn btn-outline-danger me-2" Text="Medical Aid" OnClick="medBtn_Click" />
        </div>

        <div style="max-height: 350px;" class="table-responsive">
           <asp:GridView ID="paymentGridView" runat="server" AutoGenerateColumns="False"
    DataKeyNames="paymentID"
    OnRowCommand="paymentGridView_RowCommand"
    OnRowDataBound="paymentGridView_RowDataBound"
    CssClass="table table-hover table-striped align-middle text-center"
    AllowSorting="False" Width="100%">
    <Columns>
        <asp:BoundField DataField="paymentID" HeaderText="Payment ID" />
        <asp:BoundField DataField="serviceID" HeaderText="Service ID" />
        <asp:BoundField DataField="paymentType" HeaderText="Payment Type" />
        <asp:BoundField DataField="outstandingBalance" HeaderText="Amount Due" />
        <asp:BoundField DataField="paymentFrequency" HeaderText="Payment Frequency" />
        <asp:BoundField DataField="installmentAmount" HeaderText="Installment Amount" />
        <asp:BoundField DataField="is_installment" HeaderText="Installment?" />
        <asp:BoundField DataField="numberOfInstallments" HeaderText="Number of Installments" />
        <asp:BoundField DataField="paymentDate" HeaderText="Payment Date" DataFormatString="{0:yyyy-MM-dd}" />
        <asp:BoundField DataField="paymentStatus" HeaderText="Payment Status" />
        <asp:ButtonField Text="View Details" ButtonType="Button" CommandName="ViewDetails" />
    </Columns>

    <HeaderStyle CssClass="table-primary" BackColor="#c0392b" ForeColor="White" Font-Bold="True" />
    <RowStyle BackColor="#ffffff" />
    <AlternatingRowStyle BackColor="#f8f8f8" />
    <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
</asp:GridView>




        </div>


    </div>
    <!-- Details Panel -->
<div class="card mt-4 shadow-sm">
  <div class="card-header bg-danger text-white">
    <h5 class="mb-0">Payment / Emergency Details</h5>
  </div>
  <div class="card-body">
    <div class="row g-3">
      <div class="col-md-6">
        <label class="form-label">Patient Name</label>
        <asp:TextBox ID="txtPatientName" runat="server" CssClass="form-control" ReadOnly="true" />
      </div>
      <div class="col-md-6">
        <label class="form-label">Patient Surname</label>
        <asp:TextBox ID="txtPatientSurname" runat="server" CssClass="form-control" ReadOnly="true" />
      </div>
      <div class="col-md-6">
        <label class="form-label">Emergency Type</label>
        <asp:TextBox ID="txtEmergencyType" runat="server" CssClass="form-control" ReadOnly="true" />
      </div>
      <div class="col-md-6">
        <label class="form-label">Location</label>
        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" ReadOnly="true" />
      </div>
      <div class="col-md-6">
        <label class="form-label">Payment Date</label>
        <asp:TextBox ID="txtDetailPaymentDate" runat="server" CssClass="form-control" ReadOnly="true" />
      </div>
    </div>
  </div>
</div>
</asp:Content>
