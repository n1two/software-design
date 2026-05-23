namespace lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int[] ProceduralSort(int[] numbers)
        {
            Array.Sort(numbers);
            return numbers;
        }

        //Winform button click to display result
    
        private void btnSort_Click_1(object sender, EventArgs e)
        {
            int[] numbers = { 3, 1, 4, 1, 5, 9 };
            int[] sortednumbers = ProceduralSort(numbers);
            listBoxResults.DataSource = sortednumbers;
        }
    }
}
