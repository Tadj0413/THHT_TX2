using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace TX2_THHT
{
    public partial class Form1 : Form
    {
        XmlDocument doc = new XmlDocument();
        public static string path = "E:\\TX2_THHT\\TX2_THHT\\thongtincuocgoi.xml";
        
        private void load_combobox()
        {
            DataSet dts = new DataSet();
            dts.ReadXml(path);
            //chinhanh_cbb.DataSource = dts.Tables["cuocgoi"];
            //chinhanh_cbb.DisplayMember = "chinhanh";
            //sogoidi_cbb.DataSource = dts.Tables["cuocgoi"];
            //sogoidi_cbb.DisplayMember = "sodien";
        }

        private void hienthi()
        {
            DataSet dts = new DataSet();
            DataTable dtl = new DataTable();
            dts.ReadXml(path);
            dtl = dts.Tables["cuocgoi"];
            
            if (dtl.Rows.Count > 0)
            {
                dataGridView1.DataSource = dtl;
            }
            else
            {
                dataGridView1.DataSource = null;

                MessageBox.Show("Không có dữ liệu để hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Form1_load(object sender, EventArgs e)
        {
            load_combobox();
            hienthi();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                chinhanh_cbb.Text = selectedRow.Cells["chinhanh"].Value.ToString();
                sogoidi_cbb.Text = selectedRow.Cells["sodien"].Value.ToString();
                sogoiden_txt.Text = selectedRow.Cells["sogoiden"].Value.ToString();
                ngaygoi_txt.Text = selectedRow.Cells["ngaygoi"].Value.ToString();
                sophut_txt.Text = selectedRow.Cells["sophut"].Value.ToString();
            }

        }

        private void them()
        {
            doc.Load(path);
            XmlElement cuocgoi, sogoiden, ngaygoi, sophut;
            XmlAttribute chinhanh, sodien;
            cuocgoi = doc.CreateElement("cuocgoi");
            chinhanh = doc.CreateAttribute("chinhanh");
            sodien = doc.CreateAttribute("sodien");
            sogoiden = doc.CreateElement("sogoiden");
            ngaygoi = doc.CreateElement("ngaygoi");
            sophut = doc.CreateElement("sophut");

            chinhanh.InnerText = chinhanh_cbb.Text;
            sodien.InnerText = sogoidi_cbb.Text;
            sogoiden.InnerText = sogoiden_txt.Text;
            ngaygoi.InnerText = ngaygoi_txt.Text;
            sophut.InnerText = sophut_txt.Text;

            cuocgoi.SetAttributeNode(chinhanh);
            cuocgoi.SetAttributeNode(sodien);
            cuocgoi.AppendChild(sogoiden);
            cuocgoi.AppendChild(ngaygoi);
            cuocgoi.AppendChild(sophut);
            doc.DocumentElement.AppendChild(cuocgoi);
            doc.Save(path);
            MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (chinhanh_cbb.Text == "" || sogoidi_cbb.Text == "" || sogoiden_txt.Text == "" || ngaygoi_txt.Text == "" || sophut_txt.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin muốn thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    them();
                    hienthi();
                }
            }
            catch (Exception) {
                MessageBox.Show("Lỗi không thể thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void sua()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/thongtincuocgoi/cuocgoi[sogoiden='" + sogoiden_txt.Text.Trim() + "']");

            if (node != null)
            {
                node.Attributes["sodien"].InnerText = sogoidi_cbb.Text;
                node.Attributes["chinhanh"].InnerText = chinhanh_cbb.Text;

                node.SelectSingleNode("ngaygoi").InnerText = ngaygoi_txt.Text;
                node.SelectSingleNode("sophut").InnerText = sophut_txt.Text;

                doc.Save(path);
                hienthi();

                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Số gọi đến muốn sửa không có trong CSDL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void sua_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (sogoiden_txt.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập vào số gọi đến muốn sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    sua();
                    hienthi();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra không thể sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }


        private void xoa()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/thongtincuocgoi/cuocgoi[sogoiden='" + sogoiden_txt.Text.Trim() + "']");

            if (node != null)
            {
                doc.DocumentElement.RemoveChild(node);

                doc.Save(path);
                hienthi();
                MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Số gọi đến muốn xóa không có trong CSDL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (sogoiden_txt.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập số gọi đến muốn xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {
                    xoa();
                    hienthi();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }


        private void thoat_btn_Click(object sender, EventArgs e)
        {
            DialogResult a = MessageBox.Show("Bạn có thực sự muốn thoát!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (a == DialogResult.Yes) { 
                Application.Exit();
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}
