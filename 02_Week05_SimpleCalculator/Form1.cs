namespace SimpleCalculator;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private bool TryGetNumbers(out double first, out double second)
    {
        first = 0;
        second = 0;

        if (!double.TryParse(txtFirstNumber.Text, out first) ||
            !double.TryParse(txtSecondNumber.Text, out second))
        {
            MessageBox.Show(
                "Please enter valid numbers in both fields.",
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void Calculate(string op)
    {
        if (!TryGetNumbers(out double first, out double second))
        {
            return;
        }

        if (op == "/" && second == 0)
        {
            MessageBox.Show(
                "Cannot divide by zero.",
                "Math Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        double result = op switch
        {
            "+" => first + second,
            "-" => first - second,
            "*" => first * second,
            "/" => first / second,
            _ => 0
        };

        lblResult.Text = result.ToString("G");
    }

    private void btnAdd_Click(object? sender, EventArgs e) => Calculate("+");

    private void btnSubtract_Click(object? sender, EventArgs e) => Calculate("-");

    private void btnMultiply_Click(object? sender, EventArgs e) => Calculate("*");

    private void btnDivide_Click(object? sender, EventArgs e) => Calculate("/");
}
