namespace TareaSemaforo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRojo_Click(object sender, EventArgs e)
        {
            lblRojo.BackColor = Color.Red;
            lblAmarillo.BackColor = Color.Gray;
            lblVerde.BackColor = Color.Gray;
        }

        private void btnAmarillo_Click(object sender, EventArgs e)
        {
            lblRojo.BackColor = Color.Gray;
            lblAmarillo.BackColor = Color.Yellow;
            lblVerde.BackColor = Color.Gray;
        }

        private void btnVerde_Click(object sender, EventArgs e)
        {
            lblRojo.BackColor = Color.Gray;
            lblAmarillo.BackColor = Color.Gray;
            lblVerde.BackColor = Color.Green;
        }
    }
}
