namespace StaySync.UI.Forms;

partial class ReportsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpTenant = new GroupBox();
        btnTenantPrint = new Button();
        btnTenantCsv = new Button();
        btnTenantPdf = new Button();
        grpPayment = new GroupBox();
        btnPaymentPrint = new Button();
        btnPaymentCsv = new Button();
        btnPaymentPdf = new Button();
        grpComplaint = new GroupBox();
        btnComplaintPrint = new Button();
        btnComplaintCsv = new Button();
        btnComplaintPdf = new Button();
        grpExport = new GroupBox();
        btnExportComplaintsCsv = new Button();
        btnExportPaymentsCsv = new Button();
        lblTitle = new Label();
        grpTenant.SuspendLayout();
        grpPayment.SuspendLayout();
        grpComplaint.SuspendLayout();
        grpExport.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(16, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(74, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Reports";
        // 
        // grpTenant
        // 
        grpTenant.Controls.Add(btnTenantPrint);
        grpTenant.Controls.Add(btnTenantCsv);
        grpTenant.Controls.Add(btnTenantPdf);
        grpTenant.Location = new Point(16, 56);
        grpTenant.Name = "grpTenant";
        grpTenant.Size = new Size(360, 80);
        grpTenant.TabIndex = 1;
        grpTenant.TabStop = false;
        grpTenant.Text = "Tenant Report";
        // 
        // btnTenantPdf
        // 
        btnTenantPdf.Location = new Point(16, 32);
        btnTenantPdf.Name = "btnTenantPdf";
        btnTenantPdf.Size = new Size(100, 32);
        btnTenantPdf.TabIndex = 0;
        btnTenantPdf.Text = "Generate PDF";
        btnTenantPdf.UseVisualStyleBackColor = true;
        btnTenantPdf.Click += btnTenantPdf_Click;
        // 
        // btnTenantCsv
        // 
        btnTenantCsv.Location = new Point(128, 32);
        btnTenantCsv.Name = "btnTenantCsv";
        btnTenantCsv.Size = new Size(100, 32);
        btnTenantCsv.TabIndex = 1;
        btnTenantCsv.Text = "Export CSV";
        btnTenantCsv.UseVisualStyleBackColor = true;
        btnTenantCsv.Click += btnTenantCsv_Click;
        // 
        // btnTenantPrint
        // 
        btnTenantPrint.Location = new Point(240, 32);
        btnTenantPrint.Name = "btnTenantPrint";
        btnTenantPrint.Size = new Size(100, 32);
        btnTenantPrint.TabIndex = 2;
        btnTenantPrint.Text = "Print";
        btnTenantPrint.UseVisualStyleBackColor = true;
        btnTenantPrint.Click += btnTenantPrint_Click;
        // 
        // grpPayment
        // 
        grpPayment.Controls.Add(btnPaymentPrint);
        grpPayment.Controls.Add(btnPaymentCsv);
        grpPayment.Controls.Add(btnPaymentPdf);
        grpPayment.Location = new Point(16, 152);
        grpPayment.Name = "grpPayment";
        grpPayment.Size = new Size(360, 80);
        grpPayment.TabIndex = 2;
        grpPayment.TabStop = false;
        grpPayment.Text = "Payment Report";
        // 
        // btnPaymentPdf
        // 
        btnPaymentPdf.Location = new Point(16, 32);
        btnPaymentPdf.Name = "btnPaymentPdf";
        btnPaymentPdf.Size = new Size(100, 32);
        btnPaymentPdf.TabIndex = 0;
        btnPaymentPdf.Text = "Generate PDF";
        btnPaymentPdf.UseVisualStyleBackColor = true;
        btnPaymentPdf.Click += btnPaymentPdf_Click;
        // 
        // btnPaymentCsv
        // 
        btnPaymentCsv.Location = new Point(128, 32);
        btnPaymentCsv.Name = "btnPaymentCsv";
        btnPaymentCsv.Size = new Size(100, 32);
        btnPaymentCsv.TabIndex = 1;
        btnPaymentCsv.Text = "Export CSV";
        btnPaymentCsv.UseVisualStyleBackColor = true;
        btnPaymentCsv.Click += btnPaymentCsv_Click;
        // 
        // btnPaymentPrint
        // 
        btnPaymentPrint.Location = new Point(240, 32);
        btnPaymentPrint.Name = "btnPaymentPrint";
        btnPaymentPrint.Size = new Size(100, 32);
        btnPaymentPrint.TabIndex = 2;
        btnPaymentPrint.Text = "Print";
        btnPaymentPrint.UseVisualStyleBackColor = true;
        btnPaymentPrint.Click += btnPaymentPrint_Click;
        // 
        // grpComplaint
        // 
        grpComplaint.Controls.Add(btnComplaintPrint);
        grpComplaint.Controls.Add(btnComplaintCsv);
        grpComplaint.Controls.Add(btnComplaintPdf);
        grpComplaint.Location = new Point(16, 248);
        grpComplaint.Name = "grpComplaint";
        grpComplaint.Size = new Size(360, 80);
        grpComplaint.TabIndex = 3;
        grpComplaint.TabStop = false;
        grpComplaint.Text = "Complaint Report";
        // 
        // btnComplaintPdf
        // 
        btnComplaintPdf.Location = new Point(16, 32);
        btnComplaintPdf.Name = "btnComplaintPdf";
        btnComplaintPdf.Size = new Size(100, 32);
        btnComplaintPdf.TabIndex = 0;
        btnComplaintPdf.Text = "Generate PDF";
        btnComplaintPdf.UseVisualStyleBackColor = true;
        btnComplaintPdf.Click += btnComplaintPdf_Click;
        // 
        // btnComplaintCsv
        // 
        btnComplaintCsv.Location = new Point(128, 32);
        btnComplaintCsv.Name = "btnComplaintCsv";
        btnComplaintCsv.Size = new Size(100, 32);
        btnComplaintCsv.TabIndex = 1;
        btnComplaintCsv.Text = "Export CSV";
        btnComplaintCsv.UseVisualStyleBackColor = true;
        btnComplaintCsv.Click += btnComplaintCsv_Click;
        // 
        // btnComplaintPrint
        // 
        btnComplaintPrint.Location = new Point(240, 32);
        btnComplaintPrint.Name = "btnComplaintPrint";
        btnComplaintPrint.Size = new Size(100, 32);
        btnComplaintPrint.TabIndex = 2;
        btnComplaintPrint.Text = "Print";
        btnComplaintPrint.UseVisualStyleBackColor = true;
        btnComplaintPrint.Click += btnComplaintPrint_Click;
        // 
        // grpExport
        // 
        grpExport.Controls.Add(btnExportComplaintsCsv);
        grpExport.Controls.Add(btnExportPaymentsCsv);
        grpExport.Location = new Point(400, 56);
        grpExport.Name = "grpExport";
        grpExport.Size = new Size(280, 120);
        grpExport.TabIndex = 4;
        grpExport.TabStop = false;
        grpExport.Text = "Quick CSV Export";
        // 
        // btnExportPaymentsCsv
        // 
        btnExportPaymentsCsv.Location = new Point(16, 32);
        btnExportPaymentsCsv.Name = "btnExportPaymentsCsv";
        btnExportPaymentsCsv.Size = new Size(240, 32);
        btnExportPaymentsCsv.TabIndex = 0;
        btnExportPaymentsCsv.Text = "Export All Payments CSV";
        btnExportPaymentsCsv.UseVisualStyleBackColor = true;
        btnExportPaymentsCsv.Click += btnExportPaymentsCsv_Click;
        // 
        // btnExportComplaintsCsv
        // 
        btnExportComplaintsCsv.Location = new Point(16, 72);
        btnExportComplaintsCsv.Name = "btnExportComplaintsCsv";
        btnExportComplaintsCsv.Size = new Size(240, 32);
        btnExportComplaintsCsv.TabIndex = 1;
        btnExportComplaintsCsv.Text = "Export All Complaints CSV";
        btnExportComplaintsCsv.UseVisualStyleBackColor = true;
        btnExportComplaintsCsv.Click += btnExportComplaintsCsv_Click;
        // 
        // ReportsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 600);
        Controls.Add(grpExport);
        Controls.Add(grpComplaint);
        Controls.Add(grpPayment);
        Controls.Add(grpTenant);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.None;
        Name = "ReportsForm";
        Text = "Reports";
        grpTenant.ResumeLayout(false);
        grpPayment.ResumeLayout(false);
        grpComplaint.ResumeLayout(false);
        grpExport.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private GroupBox grpTenant;
    private Button btnTenantPdf;
    private Button btnTenantCsv;
    private Button btnTenantPrint;
    private GroupBox grpPayment;
    private Button btnPaymentPdf;
    private Button btnPaymentCsv;
    private Button btnPaymentPrint;
    private GroupBox grpComplaint;
    private Button btnComplaintPdf;
    private Button btnComplaintCsv;
    private Button btnComplaintPrint;
    private GroupBox grpExport;
    private Button btnExportPaymentsCsv;
    private Button btnExportComplaintsCsv;
}
