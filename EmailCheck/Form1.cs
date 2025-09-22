namespace EmailCheck
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(email.Text== "")
            {
                MessageBox.Show("Please enter an email address.");
                
            }
            if(!(email.Text.Contains("@") && email.Text.Contains("."))
                || (email.Text.IndexOf("@")-email.Text.IndexOf(".")==1)
                || (email.Text.IndexOf("@") - email.Text.IndexOf(".") == -1))
            {
                MessageBox.Show("invalid email address.");
            }
            else
            {
                MessageBox.Show("valid email address.");
            }
        }
    }
}
