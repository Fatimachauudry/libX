namespace Library_Management.Models
{
    partial class Return_Book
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
            this.txtBookID = new System.Windows.Forms.TextBox();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.lblFineStatus = new System.Windows.Forms.Label();
            this.btnCheckFine = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblBook = new System.Windows.Forms.Label(); // Added Label
            this.lblMember = new System.Windows.Forms.Label(); // Added Label
            this.SuspendLayout();

            // lblBook
            this.lblBook.AutoSize = true;
            this.lblBook.Location = new System.Drawing.Point(50, 33);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(49, 13);
            this.lblBook.Text = "Book ID:";

            // txtBookID
            this.txtBookID.Location = new System.Drawing.Point(150, 30);
            this.txtBookID.Name = "txtBookID";
            this.txtBookID.Size = new System.Drawing.Size(200, 20);

            // lblMember
            this.lblMember.AutoSize = true;
            this.lblMember.Location = new System.Drawing.Point(50, 73);
            this.lblMember.Name = "lblMember";
            this.lblMember.Size = new System.Drawing.Size(62, 13);
            this.lblMember.Text = "Member ID:";

            // txtMemberID
            this.txtMemberID.Location = new System.Drawing.Point(150, 70);
            this.txtMemberID.Name = "txtMemberID";
            this.txtMemberID.Size = new System.Drawing.Size(200, 20);

            // lblFineStatus
            this.lblFineStatus.AutoSize = false; // Changed to false for better centering
            this.lblFineStatus.Location = new System.Drawing.Point(50, 110);
            this.lblFineStatus.Name = "lblFineStatus";
            this.lblFineStatus.Size = new System.Drawing.Size(300, 25);
            this.lblFineStatus.Text = "Fine: $0.00";
            this.lblFineStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFineStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            // btnCheckFine
            this.btnCheckFine.Location = new System.Drawing.Point(70, 160);
            this.btnCheckFine.Name = "btnCheckFine";
            this.btnCheckFine.Size = new System.Drawing.Size(120, 40);
            this.btnCheckFine.Text = "Check Fine";
            this.btnCheckFine.UseVisualStyleBackColor = true;
            this.btnCheckFine.Click += new System.EventHandler(this.btnCheckFine_Click);

            // btnReturn
            this.btnReturn.Location = new System.Drawing.Point(210, 160);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(120, 40);
            this.btnReturn.Text = "Finalize Return";
            this.btnReturn.BackColor = System.Drawing.Color.LightBlue; // Color for visual distinction
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            // Return_Book Form
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.lblBook);
            this.Controls.Add(this.lblMember);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnCheckFine);
            this.Controls.Add(this.lblFineStatus);
            this.Controls.Add(this.txtMemberID);
            this.Controls.Add(this.txtBookID);
            this.Name = "Return_Book";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; // Opens in center
            this.Text = "Return Processing";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtBookID;
        private System.Windows.Forms.TextBox txtMemberID;
        private System.Windows.Forms.Label lblFineStatus;
        private System.Windows.Forms.Label lblBook;   // Declaration
        private System.Windows.Forms.Label lblMember; // Declaration
        private System.Windows.Forms.Button btnCheckFine;
        private System.Windows.Forms.Button btnReturn;
    }
}