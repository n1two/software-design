using System.Security.Permissions;

namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        //recursive factorial
        public int RecursiveFactorial(int n)
        {
            if (n == 0) return 1;
            return n * RecursiveFactorial(n - 1);
        }

        private void btnCalculateFactorial_Click(object sender, EventArgs e)
        {
            int numbers = int.Parse(txtInput.Text);
            int result = RecursiveFactorial(numbers);
            lblResult.Text = $"Factorial: {result}";
        }


        //recursive sum of an array
        public int RecursiveSum(int[] numbers, int n)
        {
            if (n == 0) return numbers[0];
            return numbers[n] + RecursiveSum(numbers, n - 1);
        }

        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            int[] numbers = txtArrayInput.Text.Split(',').Select(int.Parse).ToArray();
            int result = RecursiveSum(numbers, numbers.Length - 1);
            lblSumResult.Text = $"Sum: {result}";
        }



        // Recursive Fibonacci
        public int RecursiveFibonacci(int n)
        {
            if (n <= 1)
                return n;

            return RecursiveFibonacci(n - 1) + RecursiveFibonacci(n - 2);
        }

        private void btnFibonacci_Click(object sender, EventArgs e)
        {
            int n = int.Parse(txtFibonacci.Text);
            int result = RecursiveFibonacci(n);
            lblFibonacciResult.Text = $"Fibonacci: {result}";
        }


        // Recursive Power Calculation
        public int RecursivePower(int x, int n)
        {
            if (n == 0)
                return 1;

            return x * RecursivePower(x, n - 1);
        }

        private void btnPower_Click(object sender, EventArgs e)
        {
            int baseNum = int.Parse(txtBase.Text);
            int exponent = int.Parse(txtExponent.Text);

            int result = RecursivePower(baseNum, exponent);

            lblPowerResult.Text = $"Power: {result}";
        }
    }
}
