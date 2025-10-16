namespace cobacoba
{
    public partial class Form1 : Form
    {
        List<Mahasiswa> listMahasiswa =
            new List<Mahasiswa>();
        public Form1()
        {
            InitializeComponent();

            Mahasiswa mhs1 = new Mahasiswa();
            mhs1.Nim = "242410101028";
            mhs1.Nama = "Poppy Septi Nindya";
            mhs1.Alamat = "Jalan-jalan";
            mhs1.TglLahir = new DateOnly(2004, 09, 18);
            mhs1.ProgramStudi = "Sistem Informasi";
            mhs1.UKT = 4500000;
            mhs1.IsActive = true;

            listMahasiswa.Add(mhs1);
            dataGridView1.DataSource = listMahasiswa;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
