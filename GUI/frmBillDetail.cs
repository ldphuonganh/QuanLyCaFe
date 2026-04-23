using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using BLL;
using DAL.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Diagnostics;
using QRCoder; // Cần thiết để tạo mã QR

namespace GUI
{
    public class frmBillDetail : Form
    {
        private int idHoaDon;
        private string tenBan;
        private ChiTietHoaDonBLL ctBLL = new ChiTietHoaDonBLL();

        public frmBillDetail(int idHD, string tableName)
        {
            this.idHoaDon = idHD;
            this.tenBan = tableName;
            this.Load += (s, e) => ExportToPDF();
        }

        private void ExportToPDF()
        {
            try
            {
                var list = ctBLL.LayChiTiet(idHoaDon);
                if (list == null || list.Count == 0) return;

                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    FileName = $"HoaDon_{idHoaDon}_{tenBan.Replace(" ", "_")}.pdf"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        Document pdfDoc = new Document(PageSize.A5, 20f, 20f, 20f, 20f);
                        PdfWriter writer = PdfWriter.GetInstance(pdfDoc, fs);
                        pdfDoc.Open();

                        // Cấu hình Font hỗ trợ tiếng Việt
                        string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "Arial.ttf");
                        BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        iTextSharp.text.Font fontTitle = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                        iTextSharp.text.Font fontBold = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD);
                        iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL);

                        // 1. Tiêu đề
                        Paragraph title = new Paragraph("HÓA ĐƠN THANH TOÁN", fontTitle);
                        title.Alignment = Element.ALIGN_CENTER;
                        pdfDoc.Add(title);

                        pdfDoc.Add(new Paragraph($"Số HD: #{idHoaDon} | Bàn: {tenBan}", fontNormal));
                        pdfDoc.Add(new Paragraph($"Ngày: {DateTime.Now:dd/MM/yyyy HH:mm}", fontNormal));
                        pdfDoc.Add(new Paragraph("------------------------------------------------------------------"));

                        // 2. Bảng chi tiết (Thêm cột Ghi chú)
                        PdfPTable table = new PdfPTable(5); // Tăng lên 5 cột
                        table.WidthPercentage = 100;
                        table.SetWidths(new float[] { 30f, 10f, 18f, 20f, 22f }); // Chia lại tỷ lệ cột
                        table.SpacingBefore = 10f;

                        table.AddCell(new PdfPCell(new Phrase("Tên món", fontBold)));
                        table.AddCell(new PdfPCell(new Phrase("SL", fontBold)));
                        table.AddCell(new PdfPCell(new Phrase("Đơn giá", fontBold)));
                        table.AddCell(new PdfPCell(new Phrase("T.Tiền", fontBold)));
                        table.AddCell(new PdfPCell(new Phrase("Ghi chú", fontBold))); // Cột Ghi chú

                        decimal tongCong = 0;
                        foreach (var item in list)
                        {
                            string tenMon = item.IdDoUongNavigation?.TenDoUong ?? "N/A";
                            int sl = item.SoLuong ?? 0;
                            decimal gia = (decimal)(item.IdDoUongNavigation?.GiaBan ?? 0);
                            decimal thanhTien = sl * gia;
                            string ghiChu = item.GhiChu ?? ""; // Lấy dữ liệu ghi chú
                            tongCong += thanhTien;

                            table.AddCell(new Phrase(tenMon, fontNormal));
                            table.AddCell(new Phrase(sl.ToString(), fontNormal));
                            table.AddCell(new Phrase(gia.ToString("N0"), fontNormal));
                            table.AddCell(new Phrase(thanhTien.ToString("N0"), fontNormal));
                            table.AddCell(new Phrase(ghiChu, fontNormal)); // Đưa ghi chú vào cell
                        }
                        pdfDoc.Add(table);

                        // 3. Tổng cộng
                        Paragraph footer = new Paragraph($"TỔNG CỘNG: {tongCong:N0} VNĐ", fontTitle);
                        footer.Alignment = Element.ALIGN_RIGHT;
                        pdfDoc.Add(footer);

                        // 4. CHÈN MÃ QR THANH TOÁN
                        pdfDoc.Add(new Paragraph("\nQuét mã để thanh toán:", fontBold));

                        string qrContent = $"Thanh toan HD#{idHoaDon} - {tenBan} - So tien: {tongCong:N0}";
                        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q))
                        using (QRCode qrCode = new QRCode(qrCodeData))
                        {
                            using (Bitmap qrBitmap = qrCode.GetGraphic(20))
                            {
                                // Chuyển Bitmap thành iTextSharp Image
                                iTextSharp.text.Image qrImage = iTextSharp.text.Image.GetInstance(qrBitmap, System.Drawing.Imaging.ImageFormat.Png);
                                qrImage.ScaleToFit(100f, 100f); // Chỉnh kích thước QR
                                qrImage.Alignment = Element.ALIGN_CENTER;
                                pdfDoc.Add(qrImage);
                            }
                        }

                        pdfDoc.Add(new Paragraph("------------------------------------------------------------------"));
                        Paragraph camOn = new Paragraph("CẢM ƠN QUÝ KHÁCH - HẸN GẶP LẠI!", fontNormal);
                        camOn.Alignment = Element.ALIGN_CENTER;
                        pdfDoc.Add(camOn);

                        pdfDoc.Close();
                    }

                    MessageBox.Show("Đã xuất hóa đơn PDF kèm QR và Ghi chú!");
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}