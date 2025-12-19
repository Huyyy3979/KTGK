using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLXetNghiem.Model;


namespace QLXetNghiem
{
    public partial class Form1 : Form
    {
        QLXN db = new QLXN();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            grpThongTin.Enabled = false;
            LoadCongTy();
            LoadNhanVien();
        }
        void LoadCongTy()
        {
            cboCongTy.DataSource = db.CONGTies.ToList();
            cboCongTy.DisplayMember = "TenCty";
            cboCongTy.ValueMember = "MaCty";
        }
        void LoadNhanVien()
        {
            var ds = db.NHANVIENs
                .Select(nv => new
                {
                    nv.ID,
                    nv.HoTen,
                    nv.SoLanXN,
                    KetQua = nv.AmTinh ? "Âm Tính" : "+"
                })
                .ToList();

            dgvNhanVien.DataSource = ds;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            grpThongTin.Enabled = true;
            string id = txtID.Text.Trim();

            // Kiểm tra 9 hoặc 12 số
            if (id.Length != 9 && id.Length != 12)
            {
                MessageBox.Show("Vui lòng nhập CCCD hoặc CMND");
                return;
            }

            // Kiểm tra toàn số
            if (!id.All(char.IsDigit))
            {
                MessageBox.Show("ID chỉ là các kí tự số");
                return;
            }

            var nv = db.NHANVIENs.FirstOrDefault(x => x.ID == id);
            grpThongTin.Enabled = true;

            // CHƯA CÓ
            if (nv == null)
            {
                txtHoTen.Text = "";
                txtSoLanXN.Text = "1";
                radAmTinh.Checked = true;
                cboCongTy.SelectedIndex = 0;
            }
            // ĐÃ CÓ
            else
            {
                txtHoTen.Text = nv.HoTen;
                txtSoLanXN.Text = (nv.SoLanXN + 1).ToString();
                radAmTinh.Checked = nv.AmTinh;
                radDuongTinh.Checked = !nv.AmTinh;
                cboCongTy.SelectedValue = nv.MaCty;
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string id = txtID.Text.Trim();
            var nv = db.NHANVIENs.FirstOrDefault(x => x.ID == id);

            // THÊM MỚI
            if (nv == null)
            {
                NHANVIEN newNV = new NHANVIEN
                {
                    ID = id,
                    HoTen = txtHoTen.Text,
                    SoLanXN = 1,
                    AmTinh = radAmTinh.Checked,
                    MaCty = cboCongTy.SelectedValue.ToString()
                };

                db.NHANVIENs.Add(newNV);
                db.SaveChanges();
                MessageBox.Show("Thêm mới thành công!");
            }
    
            else
            {
                nv.HoTen = txtHoTen.Text;
                nv.SoLanXN += 1;
                nv.AmTinh = radAmTinh.Checked;
                nv.MaCty = cboCongTy.SelectedValue.ToString();

                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công!");
            }

            // Load lại & reset
            LoadNhanVien();
            grpThongTin.Enabled = false;
            txtID.Text = "";
            txtHoTen.Text = "";
            cboCongTy.SelectedIndex = 0;
        }

        private void danhSachNVDuongTinhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ds = db.NHANVIENs
                .Where(x => x.AmTinh == false)
                .Select(x => new
                {
                       x.ID,
                       x.HoTen,
                       x.SoLanXN,
                       KetQua = "+"
                })
                .ToList();

            dgvNhanVien.DataSource = ds;
        }

        private void danhSachNVDaTestTheoYCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ds = db.CONGTies
                .Where(c => db.NHANVIENs.Count(n => n.MaCty == c.MaCty) >= c.SLNV)
                .Select(c => c.TenCty)
                .ToList();

            if (ds.Count == 0)
                MessageBox.Show("Không có công ty nào đủ yêu cầu");
            else
            {
                string kq = "";
                for (int i = 0; i < ds.Count; i++)
                    kq += $"{i + 1}. {ds[i]}\n";

                MessageBox.Show(kq);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                MessageBox.Show("CCCD chỉ bao gồm các chữ số!");
                e.Handled = true;
            }
        }
    }
}
