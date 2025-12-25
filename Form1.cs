namespace KalkulatorSederhana
{
    public partial class KalkulatorSederhana : Form
    {
        public KalkulatorSederhana()
        {
            InitializeComponent();
        }

        double hasilTemp;
        char lambangOperator;
        bool operatorDitekan;

        private void clearHasil()
        {
            hasilTemp = 0;
            lambangOperator = ' ';
            operatorDitekan = false;
        }

        private void clearkan()
        {
            textUtama.Text = "0";
            textTemp.Text = "";
            clearHasil();
        }

        private void fokuskan()
        {
            textUtama.Focus();
            textUtama.Select(textUtama.Text.Length, 1);
        }

        private void KalkulatorSederhana_Load(object sender, EventArgs e)
        {
            clearkan();
            fokuskan();
        }


        private void btnAngka_Click(object sender, EventArgs e)
        {
            Button btnA = (Button)sender;
            if (textUtama.Text == "0")
            {
                textUtama.Clear();
            }
            if (lambangOperator == '=')
            {
                textUtama.Clear();
                lambangOperator = ' ';
                hasilTemp = 0;
            }
            textUtama.Text = textUtama.Text + btnA.Text;
            operatorDitekan = false;
            fokuskan();
        }

        private void btnKoma_Click(object sender, EventArgs e)
        {
            if (textUtama.Text.Contains(',') == false)
            {
                textUtama.Text = textUtama.Text + ",";
            }
            if (lambangOperator == '=')
            {
                clearHasil();
            }
            fokuskan();
        }

        private void btnPM_Click(object sender, EventArgs e)
        {
            textUtama.Text = (Convert.ToDouble(textUtama.Text) * -1).ToString();
            fokuskan();
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            clearkan();
            fokuskan();
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            textUtama.Text = "0";
            if (lambangOperator == '=')
            {
                clearHasil();
            }
            fokuskan();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            textUtama.Text = textUtama.Text.Remove(textUtama.Text.Length - 1);
            if (textUtama.Text == "") 
            {
                textUtama.Text = "0";
            }
            else if (textUtama.Text == "-")
            {
                textUtama.Text = "0";
            }
            if (lambangOperator == '=')
            {
                clearHasil();
            }
            fokuskan();
        }

        private void btnOperator_Click(object sender, EventArgs e)
        {
            Button btnOp = (Button)sender;
            if (operatorDitekan == false)
            {
                if (textTemp.Text == "")
                {
                    hasilTemp = Convert.ToDouble(textUtama.Text);
                }
                else
                {
                    if (lambangOperator == '+')
                    {
                        hasilTemp = hasilTemp + Convert.ToDouble(textUtama.Text);
                    }
                    else if (lambangOperator == '-')
                    {
                        hasilTemp = hasilTemp - Convert.ToDouble(textUtama.Text);
                    }
                    else if (lambangOperator == ':')
                    {
                        hasilTemp = hasilTemp / Convert.ToDouble(textUtama.Text);
                    }
                    else if (lambangOperator == 'X')
                    {
                        hasilTemp = hasilTemp * Convert.ToDouble(textUtama.Text);
                    }
                }
            }
            if (btnOp.Text == "=")
            {
                textTemp.Text = "";
                textUtama.Text = hasilTemp.ToString();
            }
            else
            {
                textTemp.Text = hasilTemp.ToString() + btnOp.Text;
                textUtama.Text = "0";
            }
            lambangOperator = Convert.ToChar(btnOp.Text);
            operatorDitekan = true;
            fokuskan();
        }
    }
}