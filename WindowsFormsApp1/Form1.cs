using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.FolderModel;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        ModelEF database=new ModelEF();
        List<Pavilion> pavilions=new List<Pavilion>();
        List<Pavilion> PavillionsChange=new List<Pavilion>();
        List<string> pavilionsProp=new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PavillionsChange = pavilions = database.Pavilion.ToList();
            loadStartData();
            LoadDataCombo();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            PavillionsChange=pavilions.Where(x=>x.Status.Contains(textBox1.Text)).ToList();
            LoadOrder();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void loadStartData()
        {
            pavilionBindingSource.DataSource = PavillionsChange;
        }
        private void LoadDataCombo()
        {
            pavilionsProp=typeof(Pavilion).GetProperties().Select(x=>x.Name).ToList();
            pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);
            comboBox1.DataSource=pavilionsProp;
            comboBox1.SelectedIndex=0;
        }
         private void LoadOrder()
        {
            PavillionsChange = checkBox1.Checked ?
            PavillionsChange.OrderByDescending(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList()
            : PavillionsChange.OrderBy(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList();
            loadStartData();
        }
    }
}
