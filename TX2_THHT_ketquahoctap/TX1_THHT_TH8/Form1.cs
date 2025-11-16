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

namespace TX1_THHT_TH8
{
    public partial class Form1 : Form
    {
        XmlDocument doc = new XmlDocument();
        public static string path = "E:\\TX1_THHT_TH8\\TX1_THHT_TH8\\bangdiemsinhvien.xml";

        private void load_combobox()
        {
            DataSet dts = new DataSet();
            dts.ReadXml(path);
            msv_cbb.DataSource = dts.Tables["sinhvien"];
            msv_cbb.DisplayMember = "masv";
            monhoc_cbb.DataSource = dts.Tables["sinhvien"];
            monhoc_cbb.DisplayMember = "monhoc";
        }

        private void hienthi()
        {
            DataSet dts = new DataSet();
            DataTable dtl = new DataTable();
            dts.ReadXml(path);
            dtl = dts.Tables["sinhvien"];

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


        private void Form1_Load(object sender, EventArgs e)
        {
            //load_combobox();
            hienthi();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) { 
                DataGridViewRow seletedRow = dataGridView1.Rows[e.RowIndex];
                msv_cbb.Text = seletedRow.Cells["masv"].Value.ToString();
                monhoc_cbb.Text = seletedRow.Cells["monhoc"].Value.ToString();
                diemlan1_txt.Text = seletedRow.Cells["diemlan1"].Value.ToString();
                diemlan2_txt.Text = seletedRow.Cells["diemlan2"].Value.ToString();
            }
        }

        private void them()
        {
            doc.Load(path);
            XmlElement sinhvien, diemlan1, diemlan2;
            XmlAttribute masv, monhoc;

            sinhvien = doc.CreateElement("sinhvien");
            masv = doc.CreateAttribute("masv");
            monhoc = doc.CreateAttribute("monhoc");
            diemlan1 = doc.CreateElement("diemlan1");
            diemlan2 = doc.CreateElement("diemlan2");
            
            masv.InnerText = msv_cbb.Text;
            monhoc.InnerText = monhoc_cbb.Text;
            diemlan1.InnerText = diemlan1_txt.Text;
            diemlan2.InnerText = diemlan2_txt.Text;
            

            sinhvien.SetAttributeNode(masv);
            sinhvien.SetAttributeNode(monhoc);
            sinhvien.AppendChild(diemlan1);
            sinhvien.AppendChild(diemlan2);
            doc.DocumentElement.AppendChild(sinhvien);
            doc.Save(path);
            MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (msv_cbb.Text == "" ||monhoc_cbb.Text == "" ||diemlan1_txt.Text == "" ||diemlan2_txt.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin muốn thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    them();
                    hienthi();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi không thể thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void sua()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/bangdiem/sinhvien[@masv='" + msv_cbb.Text.Trim() + "']");
            if (node != null)
            {
                node.Attributes["monhoc"].InnerText = monhoc_cbb.Text;

                node.SelectSingleNode("diemlan1").InnerText = diemlan1_txt.Text;
                node.SelectSingleNode("diemlan2").InnerText = diemlan2_txt.Text;

                doc.Save(path);
                MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Mã sinh viên kh có trong CSDL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void sua_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (msv_cbb.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập vào mã sinh viên muốn sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    sua();
                    hienthi();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra không thể sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void clear_entry()
        {
            msv_cbb.Text = "";
            monhoc_cbb.Text = "";
            diemlan1_txt.Text = "";
            diemlan2_txt.Text = "";

            msv_cbb.Focus();
        }
        private void xoa()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/bangdiem/sinhvien[@masv='" + msv_cbb.Text.Trim() + "']");
            if (node != null) {
                doc.DocumentElement.RemoveChild(node);
                clear_entry();
                doc.Save(path);
                
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Mã sinh viên muốn xóa kh có trong CSDL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (msv_cbb.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập vào mã sinh viên muốn xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DialogResult d = MessageBox.Show("Ban co chac chan muon xoa khong?",
                    "Thong bao", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                    if (d == DialogResult.Yes)
                    {
                        xoa();
                        hienthi();
                    }
                    
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void thoat_btn_Click(object sender, EventArgs e)
        {
            DialogResult a = MessageBox.Show("Bạn có thực sự muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (a == DialogResult.Yes) { 
                Close();
            }

        }
        public Form1()
        {
            InitializeComponent();
        }

        
    }
}
