namespace hospital_client
{
    partial class myRequestsPage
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmptyState = new Label();
            pnlRequestDeclined = new Panel();
            lblDeclinedResponse = new Label();
            lblDeclinedResponseTitle = new Label();
            lblDeclinedUnits = new Label();
            lblDeclinedUnitsTitle = new Label();
            lblDeclinedBloodType = new Label();
            lblDeclinedBloodTypeTitle = new Label();
            lblDeclinedStatus = new Label();
            lblDeclinedRequest = new Label();
            pnlRequestApproved = new Panel();
            lblApprovedResponse = new Label();
            lblApprovedResponseTitle = new Label();
            lblApprovedUnits = new Label();
            lblApprovedUnitsTitle = new Label();
            lblApprovedBloodType = new Label();
            lblApprovedBloodTypeTitle = new Label();
            lblApprovedStatus = new Label();
            lblApprovedRequest = new Label();
            pnlRequestDeclined.SuspendLayout();
            pnlRequestApproved.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(23, 44, 69);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(241, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Requests";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblSubtitle.Location = new Point(26, 72);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(343, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Track the status of your submitted requests.";
            // 
            // lblEmptyState
            // 
            lblEmptyState.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEmptyState.Font = new Font("Segoe UI", 10F);
            lblEmptyState.ForeColor = Color.FromArgb(103, 120, 145);
            lblEmptyState.Location = new Point(26, 112);
            lblEmptyState.Name = "lblEmptyState";
            lblEmptyState.Size = new Size(850, 130);
            lblEmptyState.TabIndex = 2;
            lblEmptyState.Text = "No requests submitted yet.";
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlRequestDeclined
            // 
            pnlRequestDeclined.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlRequestDeclined.BackColor = Color.White;
            pnlRequestDeclined.Controls.Add(lblDeclinedResponse);
            pnlRequestDeclined.Controls.Add(lblDeclinedResponseTitle);
            pnlRequestDeclined.Controls.Add(lblDeclinedUnits);
            pnlRequestDeclined.Controls.Add(lblDeclinedUnitsTitle);
            pnlRequestDeclined.Controls.Add(lblDeclinedBloodType);
            pnlRequestDeclined.Controls.Add(lblDeclinedBloodTypeTitle);
            pnlRequestDeclined.Controls.Add(lblDeclinedStatus);
            pnlRequestDeclined.Controls.Add(lblDeclinedRequest);
            pnlRequestDeclined.Location = new Point(26, 112);
            pnlRequestDeclined.Name = "pnlRequestDeclined";
            pnlRequestDeclined.Size = new Size(850, 225);
            pnlRequestDeclined.TabIndex = 2;
            pnlRequestDeclined.Visible = false;
            // 
            // lblDeclinedResponse
            // 
            lblDeclinedResponse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDeclinedResponse.Font = new Font("Segoe UI", 10F);
            lblDeclinedResponse.ForeColor = Color.FromArgb(85, 101, 125);
            lblDeclinedResponse.Location = new Point(14, 184);
            lblDeclinedResponse.Name = "lblDeclinedResponse";
            lblDeclinedResponse.Size = new Size(816, 36);
            lblDeclinedResponse.TabIndex = 7;
            // 
            // lblDeclinedResponseTitle
            // 
            lblDeclinedResponseTitle.AutoSize = true;
            lblDeclinedResponseTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDeclinedResponseTitle.ForeColor = Color.FromArgb(190, 30, 30);
            lblDeclinedResponseTitle.Location = new Point(14, 157);
            lblDeclinedResponseTitle.Name = "lblDeclinedResponseTitle";
            lblDeclinedResponseTitle.Size = new Size(141, 23);
            lblDeclinedResponseTitle.TabIndex = 6;
            lblDeclinedResponseTitle.Text = "Server Response";
            // 
            // lblDeclinedUnits
            // 
            lblDeclinedUnits.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDeclinedUnits.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeclinedUnits.ForeColor = Color.FromArgb(37, 37, 37);
            lblDeclinedUnits.Location = new Point(650, 90);
            lblDeclinedUnits.Name = "lblDeclinedUnits";
            lblDeclinedUnits.Size = new Size(185, 28);
            lblDeclinedUnits.TabIndex = 5;
            lblDeclinedUnits.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDeclinedUnitsTitle
            // 
            lblDeclinedUnitsTitle.AutoSize = true;
            lblDeclinedUnitsTitle.Font = new Font("Segoe UI", 10F);
            lblDeclinedUnitsTitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblDeclinedUnitsTitle.Location = new Point(14, 92);
            lblDeclinedUnitsTitle.Name = "lblDeclinedUnitsTitle";
            lblDeclinedUnitsTitle.Size = new Size(90, 23);
            lblDeclinedUnitsTitle.TabIndex = 4;
            lblDeclinedUnitsTitle.Text = "Requested";
            // 
            // lblDeclinedBloodType
            // 
            lblDeclinedBloodType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDeclinedBloodType.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeclinedBloodType.ForeColor = Color.FromArgb(37, 37, 37);
            lblDeclinedBloodType.Location = new Point(650, 54);
            lblDeclinedBloodType.Name = "lblDeclinedBloodType";
            lblDeclinedBloodType.Size = new Size(185, 28);
            lblDeclinedBloodType.TabIndex = 3;
            lblDeclinedBloodType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDeclinedBloodTypeTitle
            // 
            lblDeclinedBloodTypeTitle.AutoSize = true;
            lblDeclinedBloodTypeTitle.Font = new Font("Segoe UI", 10F);
            lblDeclinedBloodTypeTitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblDeclinedBloodTypeTitle.Location = new Point(14, 56);
            lblDeclinedBloodTypeTitle.Name = "lblDeclinedBloodTypeTitle";
            lblDeclinedBloodTypeTitle.Size = new Size(94, 23);
            lblDeclinedBloodTypeTitle.TabIndex = 2;
            lblDeclinedBloodTypeTitle.Text = "Blood Type";
            // 
            // lblDeclinedStatus
            // 
            lblDeclinedStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDeclinedStatus.BackColor = Color.FromArgb(255, 225, 225);
            lblDeclinedStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDeclinedStatus.ForeColor = Color.FromArgb(190, 30, 30);
            lblDeclinedStatus.Location = new Point(734, 12);
            lblDeclinedStatus.Name = "lblDeclinedStatus";
            lblDeclinedStatus.Padding = new Padding(7, 3, 7, 3);
            lblDeclinedStatus.Size = new Size(101, 27);
            lblDeclinedStatus.TabIndex = 1;
            lblDeclinedStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDeclinedRequest
            // 
            lblDeclinedRequest.AutoSize = true;
            lblDeclinedRequest.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeclinedRequest.ForeColor = Color.FromArgb(37, 37, 37);
            lblDeclinedRequest.Location = new Point(14, 14);
            lblDeclinedRequest.Name = "lblDeclinedRequest";
            lblDeclinedRequest.Size = new Size(0, 28);
            lblDeclinedRequest.TabIndex = 0;
            // 
            // pnlRequestApproved
            // 
            pnlRequestApproved.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlRequestApproved.BackColor = Color.White;
            pnlRequestApproved.Controls.Add(lblApprovedResponse);
            pnlRequestApproved.Controls.Add(lblApprovedResponseTitle);
            pnlRequestApproved.Controls.Add(lblApprovedUnits);
            pnlRequestApproved.Controls.Add(lblApprovedUnitsTitle);
            pnlRequestApproved.Controls.Add(lblApprovedBloodType);
            pnlRequestApproved.Controls.Add(lblApprovedBloodTypeTitle);
            pnlRequestApproved.Controls.Add(lblApprovedStatus);
            pnlRequestApproved.Controls.Add(lblApprovedRequest);
            pnlRequestApproved.Location = new Point(26, 351);
            pnlRequestApproved.Name = "pnlRequestApproved";
            pnlRequestApproved.Size = new Size(850, 225);
            pnlRequestApproved.TabIndex = 3;
            pnlRequestApproved.Visible = false;
            pnlRequestApproved.Paint += pnlRequestApproved_Paint;
            // 
            // lblApprovedResponse
            // 
            lblApprovedResponse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblApprovedResponse.Font = new Font("Segoe UI", 10F);
            lblApprovedResponse.ForeColor = Color.FromArgb(85, 101, 125);
            lblApprovedResponse.Location = new Point(14, 184);
            lblApprovedResponse.Name = "lblApprovedResponse";
            lblApprovedResponse.Size = new Size(816, 36);
            lblApprovedResponse.TabIndex = 7;
            // 
            // lblApprovedResponseTitle
            // 
            lblApprovedResponseTitle.AutoSize = true;
            lblApprovedResponseTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblApprovedResponseTitle.ForeColor = Color.FromArgb(0, 139, 62);
            lblApprovedResponseTitle.Location = new Point(14, 157);
            lblApprovedResponseTitle.Name = "lblApprovedResponseTitle";
            lblApprovedResponseTitle.Size = new Size(141, 23);
            lblApprovedResponseTitle.TabIndex = 6;
            lblApprovedResponseTitle.Text = "Server Response";
            // 
            // lblApprovedUnits
            // 
            lblApprovedUnits.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblApprovedUnits.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblApprovedUnits.ForeColor = Color.FromArgb(37, 37, 37);
            lblApprovedUnits.Location = new Point(650, 90);
            lblApprovedUnits.Name = "lblApprovedUnits";
            lblApprovedUnits.Size = new Size(185, 28);
            lblApprovedUnits.TabIndex = 5;
            lblApprovedUnits.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblApprovedUnitsTitle
            // 
            lblApprovedUnitsTitle.AutoSize = true;
            lblApprovedUnitsTitle.Font = new Font("Segoe UI", 10F);
            lblApprovedUnitsTitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblApprovedUnitsTitle.Location = new Point(14, 92);
            lblApprovedUnitsTitle.Name = "lblApprovedUnitsTitle";
            lblApprovedUnitsTitle.Size = new Size(90, 23);
            lblApprovedUnitsTitle.TabIndex = 4;
            lblApprovedUnitsTitle.Text = "Requested";
            // 
            // lblApprovedBloodType
            // 
            lblApprovedBloodType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblApprovedBloodType.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblApprovedBloodType.ForeColor = Color.FromArgb(37, 37, 37);
            lblApprovedBloodType.Location = new Point(650, 54);
            lblApprovedBloodType.Name = "lblApprovedBloodType";
            lblApprovedBloodType.Size = new Size(185, 28);
            lblApprovedBloodType.TabIndex = 3;
            lblApprovedBloodType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblApprovedBloodTypeTitle
            // 
            lblApprovedBloodTypeTitle.AutoSize = true;
            lblApprovedBloodTypeTitle.Font = new Font("Segoe UI", 10F);
            lblApprovedBloodTypeTitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblApprovedBloodTypeTitle.Location = new Point(14, 56);
            lblApprovedBloodTypeTitle.Name = "lblApprovedBloodTypeTitle";
            lblApprovedBloodTypeTitle.Size = new Size(94, 23);
            lblApprovedBloodTypeTitle.TabIndex = 2;
            lblApprovedBloodTypeTitle.Text = "Blood Type";
            // 
            // lblApprovedStatus
            // 
            lblApprovedStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblApprovedStatus.BackColor = Color.FromArgb(218, 245, 229);
            lblApprovedStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblApprovedStatus.ForeColor = Color.FromArgb(0, 139, 62);
            lblApprovedStatus.Location = new Point(734, 12);
            lblApprovedStatus.Name = "lblApprovedStatus";
            lblApprovedStatus.Padding = new Padding(7, 3, 7, 3);
            lblApprovedStatus.Size = new Size(101, 27);
            lblApprovedStatus.TabIndex = 1;
            lblApprovedStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblApprovedRequest
            // 
            lblApprovedRequest.AutoSize = true;
            lblApprovedRequest.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblApprovedRequest.ForeColor = Color.FromArgb(37, 37, 37);
            lblApprovedRequest.Location = new Point(14, 14);
            lblApprovedRequest.Name = "lblApprovedRequest";
            lblApprovedRequest.Size = new Size(0, 28);
            lblApprovedRequest.TabIndex = 0;
            // 
            // myRequestsPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            Controls.Add(lblEmptyState);
            Controls.Add(pnlRequestApproved);
            Controls.Add(pnlRequestDeclined);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "myRequestsPage";
            Padding = new Padding(0, 0, 16, 16);
            Size = new Size(902, 620);
            Load += myRequestsPage_Load;
            pnlRequestDeclined.ResumeLayout(false);
            pnlRequestDeclined.PerformLayout();
            pnlRequestApproved.ResumeLayout(false);
            pnlRequestApproved.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmptyState;
        private Panel pnlRequestDeclined;
        private Label lblDeclinedResponse;
        private Label lblDeclinedResponseTitle;
        private Label lblDeclinedUnits;
        private Label lblDeclinedUnitsTitle;
        private Label lblDeclinedBloodType;
        private Label lblDeclinedBloodTypeTitle;
        private Label lblDeclinedStatus;
        private Label lblDeclinedRequest;
        private Panel pnlRequestApproved;
        private Label lblApprovedResponse;
        private Label lblApprovedResponseTitle;
        private Label lblApprovedUnits;
        private Label lblApprovedUnitsTitle;
        private Label lblApprovedBloodType;
        private Label lblApprovedBloodTypeTitle;
        private Label lblApprovedStatus;
        private Label lblApprovedRequest;
    }
}
