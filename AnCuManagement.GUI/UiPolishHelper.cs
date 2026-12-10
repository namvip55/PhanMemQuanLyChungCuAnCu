using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AnCuManagement.GUI
{
    /// <summary>
    /// Chuẩn hóa hiển thị đơn sắc (đen - trắng - xám trung tính, không dùng màu sắc)
    /// giúp phân tách rõ thanh menu, tiêu đề form, tab đang chọn và bảng dữ liệu.
    /// </summary>
    internal static class UiPolishHelper
    {
        private static readonly Color ColMenuBg = Color.FromArgb(240, 240, 240);
        private static readonly Color ColCanvasBg = Color.FromArgb(247, 247, 247);
        private static readonly Color ColBorder = Color.FromArgb(196, 196, 196);
        private static readonly Color ColTabInactiveBg = Color.FromArgb(234, 234, 234);
        private static readonly Color ColTabInactiveText = Color.FromArgb(75, 75, 75);
        private static readonly Color ColGridHeaderBg = Color.FromArgb(236, 236, 236);
        private static readonly Color ColGridAltRow = Color.FromArgb(250, 250, 250);
        private static readonly Color ColGridSelect = Color.FromArgb(218, 218, 218);

        public static void StyleMainShell(MenuStrip menu, StatusStrip status)
        {
            // 1. Escape dấu '&' để không bị WinForms ẩn ký tự (vd: "Điện nước & Dịch vụ")
            EscapeMenuItems(menu.Items);

            // 2. Chèn vạch ngăn cách '|' giữa các nhóm chức năng đang hiển thị
            for (int i = menu.Items.Count - 1; i > 0; i--)
            {
                if (menu.Items[i] is ToolStripMenuItem curr && curr.Visible)
                {
                    bool hasPrevVisible = false;
                    for (int j = i - 1; j >= 0; j--)
                    {
                        if (menu.Items[j] is ToolStripMenuItem prev && prev.Visible)
                        {
                            hasPrevVisible = true;
                            break;
                        }
                    }

                    if (hasPrevVisible)
                    {
                        var sep = new ToolStripSeparator
                        {
                            AutoSize = false,
                            Size = new Size(10, 22),
                            Margin = new Padding(2, 3, 2, 3)
                        };
                        menu.Items.Insert(i, sep);
                    }
                }
            }

            // 3. Giao diện MenuStrip đơn sắc với khoảng đệm thoáng và viền dưới phân cách
            menu.BackColor = ColMenuBg;
            menu.Padding = new Padding(8, 4, 8, 5);
            menu.Renderer = new MonochromeMenuRenderer();

            foreach (ToolStripItem item in menu.Items)
            {
                if (item is ToolStripMenuItem mi)
                {
                    mi.Padding = new Padding(6, 3, 6, 3);
                    mi.ForeColor = Color.FromArgb(40, 40, 40);
                }
            }

            // 4. Thanh trạng thái đơn sắc có đường kẻ trên rõ ràng
            status.BackColor = ColMenuBg;
            status.Padding = new Padding(6, 2, 6, 2);
            status.Paint -= StatusStrip_PaintTopBorder;
            status.Paint += StatusStrip_PaintTopBorder;
        }

        public static void HighlightActiveMenu(MenuStrip menu, ToolStripMenuItem? activeItem)
        {
            foreach (ToolStripItem item in menu.Items)
            {
                if (item is ToolStripMenuItem mi)
                {
                    bool isActive = (mi == activeItem);
                    mi.Tag = isActive ? "ACTIVE" : null;
                    mi.BackColor = isActive ? Color.White : Color.Empty;
                    mi.Font = new Font(menu.Font.FontFamily, menu.Font.Size,
                        isActive ? FontStyle.Bold : FontStyle.Regular);
                    mi.ForeColor = isActive ? Color.Black : Color.FromArgb(55, 55, 55);
                }
            }
            menu.Invalidate();
        }

        public static void ApplyToChildForm(Form form)
        {
            form.BackColor = ColCanvasBg;
            ApplyToControls(form.Controls);
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Panel pnl && pnl.Dock == DockStyle.Top &&
                    (pnl.Name.Equals("pnlHeader", StringComparison.OrdinalIgnoreCase) ||
                     pnl.Name.Equals("pnlTop", StringComparison.OrdinalIgnoreCase)))
                {
                    StyleHeaderPanel(pnl);
                }
                else if (ctrl is TabControl tab)
                {
                    StyleTabControl(tab);
                }
                else if (ctrl is GroupBox grp)
                {
                    grp.Text = EscapeSingleAmpersand(grp.Text);
                    grp.ForeColor = Color.FromArgb(25, 25, 25);
                }
                else if (ctrl is Label lbl)
                {
                    lbl.UseMnemonic = false;
                }
                else if (ctrl is DataGridView dgv)
                {
                    StyleDataGridView(dgv);
                }

                if (ctrl.HasChildren)
                {
                    ApplyToControls(ctrl.Controls);
                }
            }
        }

        private static void StyleHeaderPanel(Panel pnl)
        {
            pnl.BackColor = Color.White;
            pnl.Paint -= HeaderPanel_PaintBottomBorder;
            pnl.Paint += HeaderPanel_PaintBottomBorder;

            foreach (Control child in pnl.Controls)
            {
                if (child is Label lbl)
                {
                    lbl.UseMnemonic = false;
                    lbl.Font = new Font(lbl.Font.FontFamily, 11.5f, FontStyle.Bold);
                    lbl.ForeColor = Color.Black;
                    int centeredY = Math.Max(8, (pnl.Height - lbl.PreferredHeight) / 2);
                    lbl.Location = new Point(Math.Max(14, lbl.Location.X), centeredY);
                }
            }
        }

        private static void StyleTabControl(TabControl tab)
        {
            tab.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab.SizeMode = TabSizeMode.Normal;
            tab.Padding = new Point(18, 6);
            tab.ItemSize = new Size(0, 32);
            tab.DrawItem -= TabControl_DrawItemMonochrome;
            tab.DrawItem += TabControl_DrawItemMonochrome;

            foreach (TabPage page in tab.TabPages)
            {
                page.BackColor = Color.White;
            }
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(220, 220, 220);
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColGridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font.FontFamily, Math.Max(8.5f, dgv.Font.Size - 0.5f), FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColGridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColGridAltRow;
            dgv.DefaultCellStyle.SelectionBackColor = ColGridSelect;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private static void TabControl_DrawItemMonochrome(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tab || e.Index < 0 || e.Index >= tab.TabPages.Count)
                return;

            var page = tab.TabPages[e.Index];
            bool selected = (e.Index == tab.SelectedIndex);
            var rect = e.Bounds;

            using (var bg = new SolidBrush(selected ? Color.White : ColTabInactiveBg))
                e.Graphics.FillRectangle(bg, rect);

            using (var borderPen = new Pen(selected ? Color.FromArgb(120, 120, 120) : ColBorder, 1f))
                e.Graphics.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);

            if (selected)
            {
                // Thanh đen mảnh 2.5px ở cạnh trên tab đang chọn — nổi bật rõ ràng không cần màu
                using var activeBar = new SolidBrush(Color.Black);
                e.Graphics.FillRectangle(activeBar, rect.X, rect.Y, rect.Width, 3);
            }

            using var font = new Font(tab.Font.FontFamily, tab.Font.Size,
                selected ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                font,
                rect,
                selected ? Color.Black : ColTabInactiveText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        private static void HeaderPanel_PaintBottomBorder(object? sender, PaintEventArgs e)
        {
            if (sender is Panel pnl)
            {
                using var pen = new Pen(ColBorder, 1f);
                e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
            }
        }

        private static void StatusStrip_PaintTopBorder(object? sender, PaintEventArgs e)
        {
            if (sender is StatusStrip strip)
            {
                using var pen = new Pen(ColBorder, 1f);
                e.Graphics.DrawLine(pen, 0, 0, strip.Width, 0);
            }
        }

        private static void EscapeMenuItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                if (item is ToolStripMenuItem mi)
                {
                    mi.Text = EscapeSingleAmpersand(mi.Text);
                    if (mi.DropDownItems.Count > 0)
                        EscapeMenuItems(mi.DropDownItems);
                }
            }
        }

        private static string EscapeSingleAmpersand(string? text)
        {
            if (string.IsNullOrEmpty(text) || !text.Contains('&'))
                return text ?? string.Empty;
            return Regex.Replace(text, @"(?<!&)&(?!&)", "&&");
        }

        /// <summary>
        /// Renderer đơn sắc cho MenuStrip: vẽ đường kẻ phân tách dưới menu, vạch đứng giữa mục,
        /// hover xám nhạt và gạch chân đen đậm dưới mục đang mở.
        /// </summary>
        private sealed class MonochromeMenuRenderer : ToolStripProfessionalRenderer
        {
            public MonochromeMenuRenderer() : base(new MonochromeColorTable()) { }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is MenuStrip)
                {
                    using var pen = new Pen(ColBorder, 1f);
                    e.Graphics.DrawLine(pen, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
                }
                else
                {
                    base.OnRenderToolStripBorder(e);
                }
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                if (e.ToolStrip is MenuStrip)
                {
                    int x = e.Item.Width / 2;
                    using var pen = new Pen(Color.FromArgb(185, 185, 185), 1f);
                    e.Graphics.DrawLine(pen, x, 4, x, e.Item.Height - 4);
                    return;
                }
                base.OnRenderSeparator(e);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                DrawMenuItemSurface(e);
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                bool isTopLevel = e.ToolStrip is MenuStrip;
                bool isActive = isTopLevel && Equals(e.Item.Tag, "ACTIVE");
                if (isActive)
                {
                    var rect = new Rectangle(Point.Empty, e.Item.Size);
                    using (var bg = new SolidBrush(Color.White))
                        e.Graphics.FillRectangle(bg, rect);
                    using (var border = new Pen(ColBorder, 1f))
                        e.Graphics.DrawRectangle(border, 0, 0, rect.Width - 1, rect.Height - 1);
                    using (var bar = new SolidBrush(Color.Black))
                        e.Graphics.FillRectangle(bar, 1, rect.Height - 2, rect.Width - 2, 2);
                    e.TextColor = Color.Black;
                }
                base.OnRenderItemText(e);
            }

            private static void DrawMenuItemSurface(ToolStripItemRenderEventArgs e)
            {
                var rect = new Rectangle(Point.Empty, e.Item.Size);
                bool isTopLevel = e.ToolStrip is MenuStrip;
                bool isActive = isTopLevel && Equals(e.Item.Tag, "ACTIVE");

                if (e.Item.Selected || e.Item.Pressed)
                {
                    using var bg = new SolidBrush(Color.FromArgb(222, 222, 222));
                    e.Graphics.FillRectangle(bg, rect);
                    using var border = new Pen(Color.FromArgb(165, 165, 165), 1f);
                    e.Graphics.DrawRectangle(border, 0, 0, rect.Width - 1, rect.Height - 1);
                }
                else if (isActive)
                {
                    using var bg = new SolidBrush(Color.White);
                    e.Graphics.FillRectangle(bg, rect);
                    using var border = new Pen(ColBorder, 1f);
                    e.Graphics.DrawRectangle(border, 0, 0, rect.Width - 1, rect.Height - 1);
                    using var bar = new SolidBrush(Color.Black);
                    e.Graphics.FillRectangle(bar, 1, rect.Height - 2, rect.Width - 2, 2);
                }
            }
        }

        private sealed class MonochromeColorTable : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => ColMenuBg;
            public override Color MenuStripGradientEnd => ColMenuBg;
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color MenuBorder => ColBorder;
            public override Color MenuItemBorder => Color.FromArgb(165, 165, 165);
            public override Color MenuItemSelected => Color.FromArgb(224, 224, 224);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(224, 224, 224);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(224, 224, 224);
            public override Color MenuItemPressedGradientBegin => Color.FromArgb(215, 215, 215);
            public override Color MenuItemPressedGradientEnd => Color.FromArgb(215, 215, 215);
            public override Color ImageMarginGradientBegin => Color.FromArgb(245, 245, 245);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(245, 245, 245);
            public override Color ImageMarginGradientEnd => Color.FromArgb(245, 245, 245);
            public override Color SeparatorDark => ColBorder;
            public override Color SeparatorLight => Color.White;
        }
    }
}
