#nullable enable

namespace SimpleCalculator;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblFirstNumber = null!;
    private TextBox txtFirstNumber = null!;
    private Label lblSecondNumber = null!;
    private TextBox txtSecondNumber = null!;
    private Button btnAdd = null!;
    private Button btnSubtract = null!;
    private Button btnMultiply = null!;
    private Button btnDivide = null!;
    private Label lblResultTitle = null!;
    private Label lblResult = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblFirstNumber = new Label();
        txtFirstNumber = new TextBox();
        lblSecondNumber = new Label();
        txtSecondNumber = new TextBox();
        btnAdd = new Button();
        btnSubtract = new Button();
        btnMultiply = new Button();
        btnDivide = new Button();
        lblResultTitle = new Label();
        lblResult = new Label();
        SuspendLayout();

        // lblFirstNumber
        lblFirstNumber.AutoSize = true;
        lblFirstNumber.Font = new Font("Segoe UI", 10F);
        lblFirstNumber.Location = new Point(20, 24);
        lblFirstNumber.Name = "lblFirstNumber";
        lblFirstNumber.Size = new Size(101, 19);
        lblFirstNumber.TabIndex = 0;
        lblFirstNumber.Text = "First Number:";

        // txtFirstNumber
        txtFirstNumber.Font = new Font("Segoe UI", 10F);
        txtFirstNumber.Location = new Point(140, 21);
        txtFirstNumber.Name = "txtFirstNumber";
        txtFirstNumber.Size = new Size(235, 25);
        txtFirstNumber.TabIndex = 1;

        // lblSecondNumber
        lblSecondNumber.AutoSize = true;
        lblSecondNumber.Font = new Font("Segoe UI", 10F);
        lblSecondNumber.Location = new Point(20, 64);
        lblSecondNumber.Name = "lblSecondNumber";
        lblSecondNumber.Size = new Size(116, 19);
        lblSecondNumber.TabIndex = 2;
        lblSecondNumber.Text = "Second Number:";

        // txtSecondNumber
        txtSecondNumber.Font = new Font("Segoe UI", 10F);
        txtSecondNumber.Location = new Point(140, 61);
        txtSecondNumber.Name = "txtSecondNumber";
        txtSecondNumber.Size = new Size(235, 25);
        txtSecondNumber.TabIndex = 3;

        Color buttonColor = Color.FromArgb(128, 24, 54);
        Font buttonFont = new Font("Segoe UI", 14F, FontStyle.Bold);

        // btnAdd
        btnAdd.BackColor = buttonColor;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = buttonFont;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(20, 108);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(82, 42);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "+";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // btnSubtract
        btnSubtract.BackColor = buttonColor;
        btnSubtract.FlatAppearance.BorderSize = 0;
        btnSubtract.FlatStyle = FlatStyle.Flat;
        btnSubtract.Font = buttonFont;
        btnSubtract.ForeColor = Color.White;
        btnSubtract.Location = new Point(111, 108);
        btnSubtract.Name = "btnSubtract";
        btnSubtract.Size = new Size(82, 42);
        btnSubtract.TabIndex = 5;
        btnSubtract.Text = "-";
        btnSubtract.UseVisualStyleBackColor = false;
        btnSubtract.Click += btnSubtract_Click;

        // btnMultiply
        btnMultiply.BackColor = buttonColor;
        btnMultiply.FlatAppearance.BorderSize = 0;
        btnMultiply.FlatStyle = FlatStyle.Flat;
        btnMultiply.Font = buttonFont;
        btnMultiply.ForeColor = Color.White;
        btnMultiply.Location = new Point(202, 108);
        btnMultiply.Name = "btnMultiply";
        btnMultiply.Size = new Size(82, 42);
        btnMultiply.TabIndex = 6;
        btnMultiply.Text = "×";
        btnMultiply.UseVisualStyleBackColor = false;
        btnMultiply.Click += btnMultiply_Click;

        // btnDivide
        btnDivide.BackColor = buttonColor;
        btnDivide.FlatAppearance.BorderSize = 0;
        btnDivide.FlatStyle = FlatStyle.Flat;
        btnDivide.Font = buttonFont;
        btnDivide.ForeColor = Color.White;
        btnDivide.Location = new Point(293, 108);
        btnDivide.Name = "btnDivide";
        btnDivide.Size = new Size(82, 42);
        btnDivide.TabIndex = 7;
        btnDivide.Text = "÷";
        btnDivide.UseVisualStyleBackColor = false;
        btnDivide.Click += btnDivide_Click;

        // lblResultTitle
        lblResultTitle.AutoSize = true;
        lblResultTitle.Font = new Font("Segoe UI", 10F);
        lblResultTitle.Location = new Point(20, 178);
        lblResultTitle.Name = "lblResultTitle";
        lblResultTitle.Size = new Size(51, 19);
        lblResultTitle.TabIndex = 8;
        lblResultTitle.Text = "Result:";

        // lblResult
        lblResult.BackColor = Color.White;
        lblResult.BorderStyle = BorderStyle.FixedSingle;
        lblResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResult.Location = new Point(140, 173);
        lblResult.Name = "lblResult";
        lblResult.Padding = new Padding(6, 0, 0, 0);
        lblResult.Size = new Size(235, 30);
        lblResult.TabIndex = 9;
        lblResult.TextAlign = ContentAlignment.MiddleLeft;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 230);
        Controls.Add(lblResult);
        Controls.Add(lblResultTitle);
        Controls.Add(btnDivide);
        Controls.Add(btnMultiply);
        Controls.Add(btnSubtract);
        Controls.Add(btnAdd);
        Controls.Add(txtSecondNumber);
        Controls.Add(lblSecondNumber);
        Controls.Add(txtFirstNumber);
        Controls.Add(lblFirstNumber);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Simple Calculator";
        ResumeLayout(false);
        PerformLayout();
    }
}
