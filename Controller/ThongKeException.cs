using System;
using System.Collections.Generic;
using System.Text;

namespace CuahangNongduoc.Controller
{
    /// <summary>
    /// RF-02.P09 #50 - Replace Error Code with Exception.
    /// Trước: ThongKe trả về bảng rỗng / 0 khi dữ liệu nhập sai (người gọi không biết có lỗi).
    /// Sau  : ném ThongKeException có thông báo rõ ràng; Form bắt và hiển thị bằng MessageBox.
    /// </summary>
    public class ThongKeException : Exception
    {
        public ThongKeException(string message) : base(message) { }
        public ThongKeException(string message, Exception inner) : base(message, inner) { }
    }
}
