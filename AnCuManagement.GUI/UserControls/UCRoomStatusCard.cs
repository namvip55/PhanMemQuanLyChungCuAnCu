using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AnCuManagement.Common;

namespace AnCuManagement.GUI.UserControls
{
    /// <summary>
    /// Thẻ hiển thị trực quan trạng thái phòng theo màu sắc (UC2)
    /// </summary>
    public partial class UCRoomStatusCard : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MaPhong { get; set; }

        public UCRoomStatusCard()
        {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SoPhong
        {
            get => lblSoPhong.Text;
            set => lblSoPhong.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TrangThai
        {
            get => lblTrangThai.Text;
            set
            {
                string display = AppConstants.ToDisplayTrangThaiPhong(value);
                lblTrangThai.Text = display;
                UpdateCardColor(display);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string GiaThue
        {
            get => lblGiaThue.Text;
            set => lblGiaThue.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ThongTinPhu
        {
            get => lblThongTinPhu.Text;
            set => lblThongTinPhu.Text = value;
        }

        private void UpdateCardColor(string trangThai)
        {
            BackColor = SystemColors.Control;
        }
    }
}
