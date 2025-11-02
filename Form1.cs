namespace Inheritance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            int gverdi_1, gverdi_2, gverdi_3;

            int martk_perimetri, martk_fartobi;
            int samk_perimetri, samk_fartobi;
            int kvadra_perimetri, kvadra_fartobi;

            gverdi_1 = int.Parse(textBox1.Text);
            gverdi_2 = int.Parse(textBox2.Text);
            gverdi_3 = int.Parse(textBox3.Text);


            Kvadrati kvadrati = new Kvadrati(gverdi_1);

            Samkutxedi samkutxedi = new Samkutxedi(gverdi_1, gverdi_2, gverdi_3);

            Martkutxedi martkutxedi = new Martkutxedi(gverdi_1, gverdi_2);


            kvadra_fartobi = kvadrati.Kvadratis_Fartobi(gverdi_1);
            kvadra_perimetri = kvadrati.Kvadratis_Perimetri(gverdi_1);


            martk_fartobi = martkutxedi.Martkutxedis_Fartobi(gverdi_1, gverdi_2);
            martk_perimetri = martkutxedi.Martkutxedis_Perimetri(gverdi_1, gverdi_2);

            samk_fartobi = samkutxedi.Samkutxedis_Fartobi(gverdi_1, gverdi_2, gverdi_3);
            samk_perimetri = samkutxedi.Samkutxedis_Perimetri(gverdi_1, gverdi_2, gverdi_3);

            label1.Text = kvadra_fartobi.ToString();
            label2.Text = kvadra_perimetri.ToString();

            label3.Text = martk_fartobi.ToString();
            label4.Text = martk_perimetri.ToString();

            label5.Text = samk_fartobi.ToString();
            label6.Text = samk_perimetri.ToString();





        }
    }
}
