using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AnCuManagement.GUI.UserControls
{
    /// <summary>
    /// Thẻ thống kê chỉ số tổng quan trên Dashboard (UC8)
    /// </summary>
    public partial class UCDashboardCard : UserControl
    {
        public UCDashboardCard()
        {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Value
        {
            get => lblValue.Text;
            set
            {
                lblValue.Text = value;
                if (!string.IsNullOrEmpty(value) && value.Length > 11)
                {
                    lblValue.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
                }
                else
                {
                    lblValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SubText
        {
            get => lblSubText.Text;
            set => lblSubText.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color AccentColor
        {
            get => pnlAccent.BackColor;
            set => pnlAccent.BackColor = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ValueColor
        {
            get => lblValue.ForeColor;
            set => lblValue.ForeColor = value;
        }
    }
}
