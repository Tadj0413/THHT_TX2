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

namespace TX2_OT_THHT
{
    public partial class Form1 : Form
    {
        XmlDocument doc = new XmlDocument();
        public static string path = "E:\\TX2_OT_THHT\\TX2_OT_THHT\\congty.xml";
        
        public void hienthi()
        {
            DataSet dts = new DataSet(); 
            DataTable dtl = new DataTable();
            dts.ReadXml(path);
            dtl = dts.Tables["nhanvien"];

            if (dtl.Rows.Count > 0)
            {
                dataGridView1.DataSource = dtl;
            }
            else
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("Không có dữ liệu để hiển thị", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
       
        private void Form1_Load(object sender, EventArgs e)
        {
            hienthi();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) { 
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                mnv_txt.Text = selectedRow.Cells["manv"].Value.ToString();
                hoten_txt.Text = selectedRow.Cells["hoten"].Value.ToString();
                noisinh_txt.Text = selectedRow.Cells["noisinh"].Value.ToString();
                tuoi_txt.Text = selectedRow.Cells["tuoi"].Value.ToString();
                ngoaingu_txt.Text = selectedRow.Cells["ngoaingu"].Value.ToString();
            }
        }

        private void them()
        {
            doc.Load(path);
            XmlElement nhanvien, hoten, noisinh, tuoi, ngoaingu;
            XmlAttribute manv;

            nhanvien = doc.CreateElement("nhanvien");
            manv = doc.CreateAttribute("manv");
            hoten = doc.CreateElement("hoten");
            noisinh = doc.CreateElement("noisinh");
            tuoi = doc.CreateElement("tuoi");
            ngoaingu = doc.CreateElement("ngoaingu");


            manv.InnerText = mnv_txt.Text;
            hoten.InnerText = hoten_txt.Text;
            noisinh.InnerText = noisinh_txt.Text;
            tuoi.InnerText = tuoi_txt.Text;
            ngoaingu.InnerText = ngoaingu_txt.Text;

            nhanvien.SetAttributeNode(manv);
            nhanvien.AppendChild(hoten);
            nhanvien.AppendChild(noisinh);
            nhanvien.AppendChild(tuoi);
            nhanvien.AppendChild(ngoaingu);
            doc.DocumentElement.AppendChild(nhanvien);
            doc.Save(path);
            MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void clear_entry()
        {
            mnv_txt.Text = "";
            hoten_txt.Text = "";
            noisinh_txt.Text = "";
            tuoi_txt.Text = "";
            ngoaingu_txt.Text = "";
        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (mnv_txt.Text == "" || hoten_txt.Text == "" || noisinh_txt.Text == "" || tuoi_txt.Text == "" || ngoaingu_txt.Text == "")
                {
                    MessageBox.Show("Các trường dữ liệu không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    them();
                    clear_entry();
                    hienthi();
                }
            }
            catch (Exception) {
                MessageBox.Show("Có lỗi xảy ra không thể thêm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void sua()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/congty/nhanvien[@manv='" + mnv_txt.Text.Trim() + "']");
            if (node != null)
            {
                node.Attributes["manv"].InnerText = mnv_txt.Text;

                node.SelectSingleNode("hoten").InnerText = hoten_txt.Text;
                node.SelectSingleNode("noisinh").InnerText = noisinh_txt.Text;
                node.SelectSingleNode("tuoi").InnerText = tuoi_txt.Text;
                node.SelectSingleNode("ngoaingu").InnerText = ngoaingu_txt.Text;

                doc.Save(path);
                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Mã nhân viên kh có trong CSDL", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void sua_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (mnv_txt.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập vào mã nhân viên muốn sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    sua();
                    hienthi();
                }
                
            }
            catch(Exception)
            {
                MessageBox.Show("Có lỗi không thể sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void xoa()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/congty/nhanvien[@manv='" + mnv_txt.Text.Trim() + "']");
            if (node != null) { 
                doc.DocumentElement.RemoveChild(node);
                clear_entry();
                doc.Save(path);

                MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Mã nhân viên muốn xóa kh có trong CSDL", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (mnv_txt.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập vào mã nhân viên muốn xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DialogResult d = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (d == DialogResult.Yes)
                    {
                        xoa();
                        hienthi();
                    }
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi không thể xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void thoat_btn_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes) { 
                Close();    
            }    
        }

        public Form1()
                {
                    InitializeComponent();
                }

        
    }
}
