using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace TX2_THHT_OT
{
    public partial class Form1 : Form
    {
        XmlDocument doc = new XmlDocument();
        public static string path = "E:\\TX2_THHT_OT\\TX2_THHT_OT\\khachhang.xml";
        public void hienthi()
        {
            DataSet dts = new DataSet();
            DataTable dtl = new DataTable();
            dts.ReadXml(path);
            dtl = dts.Tables["khachhang"];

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
                chinhanh_cbb.Text = selectedRow.Cells["chinhanh"].Value.ToString();
                makh_txt.Text = selectedRow.Cells["makh"].Value.ToString();
                hoten_txt.Text = selectedRow.Cells["hoten"].Value.ToString();
                diachi_txt.Text = selectedRow.Cells["diachi"].Value.ToString();
                sdt_txt.Text = selectedRow.Cells["sodt"].Value.ToString();
            }
        }
        private void clear_entry()
        {
            chinhanh_cbb.Text = "";
            makh_txt.Text = "";
            hoten_txt.Text = "";
            diachi_txt.Text = "";
            sdt_txt.Text = "";
        }
        private void them()
        {
            doc.Load(path);
            XmlElement khachhang, hoten, diachi, sodt;
            XmlAttribute chinhanh, makh;

            khachhang = doc.CreateElement("khachhang");
            makh = doc.CreateAttribute("makh");
            chinhanh = doc.CreateAttribute("chinhanh");
            hoten = doc.CreateElement("hoten");
            diachi = doc.CreateElement("diachi");
            sodt = doc.CreateElement("sodt");

            makh.InnerText = makh_txt.Text;
            chinhanh.InnerText = chinhanh_cbb.Text;
            hoten.InnerText = hoten_txt.Text;
            diachi.InnerText = diachi_txt.Text;
            sodt.InnerText = sdt_txt.Text;

            khachhang.SetAttributeNode(makh);
            khachhang.SetAttributeNode(chinhanh);
            khachhang.AppendChild(hoten);
            khachhang.AppendChild(diachi);
            khachhang.AppendChild(sodt);
            doc.DocumentElement.AppendChild(khachhang);
            doc.Save(path);
            MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void them_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (chinhanh_cbb.Text == "" || makh_txt.Text == "" ||hoten_txt.Text == "" ||diachi_txt.Text == "" || sdt_txt.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng muốn thêm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    them();
                    clear_entry();
                    hienthi();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra không thể thêm","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void sua()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/danhsachkhachhang/khachhang[@chinhanh='" + chinhanh_cbb.Text.Trim() + "']");
            if (node != null) {
                node.Attributes["makh"].InnerText = makh_txt.Text;

                node.SelectSingleNode("hoten").InnerText = hoten_txt.Text;
                node.SelectSingleNode("diachi").InnerText = diachi_txt.Text;
                node.SelectSingleNode("sodt").InnerText = sdt_txt.Text;
                doc.Save(path);
                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Chi nhánh muốn sửa không có trong CSDL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void sua_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (chinhanh_cbb.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập chi nhánh muốn sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    sua();
                    clear_entry();
                    hienthi();
                }
            }
            catch (Exception) {
                MessageBox.Show("Có lỗi không thể sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void xoa()
        {
            doc.Load(path);
            XmlNode node = doc.SelectSingleNode("/danhsachkhachhang/khachhang[@chinhanh='" + chinhanh_cbb.Text.Trim() + "']");
            if (node != null) { 
                doc.DocumentElement.RemoveChild(node);
                doc.Save(path);
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Chi nhánh muốn xóa không có trong CSDL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void xoa_btn_Click(object sender, EventArgs e)
        {
            try
            {
                if (chinhanh_cbb.Text == "")
                {
                    MessageBox.Show("Nhập chi nhánh muốn xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DialogResult d = MessageBox.Show("Bạn có chắc chắn muốn xóa không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                    if (d == DialogResult.Yes) { 
                        xoa();
                        clear_entry();
                        hienthi();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void thoat_btn_Click(object sender, EventArgs e)
        {
            DialogResult a = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (a == DialogResult.Yes) { 
                Close();
            }
        }
        private void timkiem_chinhanh()
        {
            // Lấy tên chi nhánh cần tìm từ ComboBox
            string tenChiNhanh = chinhanh_cbb.Text.Trim();

            if (string.IsNullOrEmpty(tenChiNhanh))
            {
                MessageBox.Show("Vui lòng nhập chi nhánh muốn tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                hienthi(); // Hiển thị lại toàn bộ dữ liệu nếu trường tìm kiếm trống
                return;
            }
            try
            {
                doc.Load(path);
                // Tạo DataTable để lưu trữ kết quả tìm kiếm
                DataTable dtlTimKiem = new DataTable("khachhang");
                // Thêm các cột tương ứng với cấu trúc dữ liệu của bạn
                dtlTimKiem.Columns.Add("chinhanh", typeof(string)); // Thuộc tính
                dtlTimKiem.Columns.Add("makh", typeof(string));     // Thuộc tính
                dtlTimKiem.Columns.Add("hoten", typeof(string));
                dtlTimKiem.Columns.Add("diachi", typeof(string));
                dtlTimKiem.Columns.Add("sodt", typeof(string));

                // Sử dụng XPath để chọn tất cả các node khachhang có thuộc tính chinhanh khớp với giá trị tìm kiếm
                // XPath: /danhsachkhachhang/khachhang[@chinhanh='Tên Chi Nhánh']
                XmlNodeList nodes = doc.SelectNodes("/danhsachkhachhang/khachhang[@chinhanh='" + tenChiNhanh + "']");
                if (nodes.Count > 0)
                {
                    // Duyệt qua các node tìm được và thêm vào DataTable
                    foreach (XmlNode node in nodes)
                    {
                        DataRow dr = dtlTimKiem.NewRow();
                        dr["chinhanh"] = node.Attributes["chinhanh"].Value;
                        dr["makh"] = node.Attributes["makh"].Value;
                        dr["hoten"] = node.SelectSingleNode("hoten").InnerText;
                        dr["diachi"] = node.SelectSingleNode("diachi").InnerText;
                        dr["sodt"] = node.SelectSingleNode("sodt").InnerText;
                        dtlTimKiem.Rows.Add(dr);
                    }
                    // Gán DataTable kết quả cho DataGridView
                    dataGridView1.DataSource = dtlTimKiem;
                    MessageBox.Show("Tìm thấy " + nodes.Count + " khách hàng tại chi nhánh '" + tenChiNhanh + "'", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dataGridView1.DataSource = null; // Xóa dữ liệu cũ nếu không tìm thấy
                    MessageBox.Show("Không tìm thấy khách hàng nào tại chi nhánh '" + tenChiNhanh + "'", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void timkiem_btn_Click(object sender, EventArgs e)
        {
            timkiem_chinhanh();
        }
        public Form1()
        {
            InitializeComponent();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }  
    }
}
