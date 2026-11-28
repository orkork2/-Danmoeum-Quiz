namespace umwoon
{
    public partial class Form1 : Form
    {
        string[] vowels = { "ㅏ", "ㅐ", "ㅓ", "ㅔ", "ㅗ", "ㅜ", "ㅡ", "ㅣ", "ㅟ", "ㅚ" };

        string[] answers = { "후설", "전설", "후설", "전설", "후설", "후설", "후설", "전설", "전설", "전설" };
        string[] heights = { "저", "저", "중", "중", "중", "고", "고", "고", "고", "중" };

        string[] lips = { "평순", "평순", "평순", "평순", "원순", "원순", "평순", "평순", "원순", "원순" };

        int score = 0;

        Random random = new Random();

        int currentIndex = -1;
        public Form1()
        {
            InitializeComponent();
            label1.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            currentIndex = random.Next(vowels.Length);

            label1.Text = vowels[currentIndex];

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            button2.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentIndex == -1)
            {
                MessageBox.Show("먼저 문제를 출제해주세요.");
                return;
            }

            if (textBox1.Text.Trim() == answers[currentIndex] &&
                textBox2.Text.Trim() == heights[currentIndex] &&
                textBox3.Text.Trim() == lips[currentIndex])

            {
                score++;

                label3.Text = "점수: " + score;

                MessageBox.Show("정답입니다!");
            }
            else
            {
                MessageBox.Show("틀렸습니다. 정답은 "
                + answers[currentIndex] + "/"
                + heights[currentIndex] + "/"
                + lips[currentIndex] + "입니다.");

                button2.Enabled = false;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
