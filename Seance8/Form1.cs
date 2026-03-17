using System.IO.Ports;
using CefSharp;
using CefSharp.WinForms;


namespace Seance8
{
    public partial class Form1 : Form
    {
        SerialPort port;

        public Form1()
        {
            InitializeComponent();

            // Remplir la liste des ports disponibles
            comboBox1.Items.AddRange(SerialPort.GetPortNames());
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Sélectionnez un port !");
                return;
            }

            port = new SerialPort(comboBox1.SelectedItem.ToString(), 4800);
            port.DataReceived += Port_DataReceived;

            try
            {
                port.Open();
                MessageBox.Show("Port ouvert !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }

        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = port.ReadExisting();

            // Mise à jour du TextBox
            Invoke(new Action(() =>
            {
                textBox1.AppendText(data);
            }));
        }

    }
}
