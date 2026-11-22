using System;
using System.Data;
using System.Data.SqlClient;

namespace Lab06
{
    public static class StoreService
    {
        // Transaction Serializable khóa dữ liệu tồn kho để hai hóa đơn không bán vượt tồn.
        private static T Transaction<T>(Func<SqlConnection, SqlTransaction, T> operation)
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString("QLCuaHang")))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        T result = operation(connection, transaction);
                        transaction.Commit();
                        return result;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            SqlCommand command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddRange(parameters);
            return command;
        }

        public static int CreateStock(DateTime day)
        {
            return Transaction<int>(delegate (SqlConnection connection, SqlTransaction transaction)
            {
                // Chỉ bổ sung dòng chưa có. Chạy lại cùng ngày không đặt lại số đã bán.
                // Khi nghỉ nhiều ngày, dùng bản ghi tồn gần nhất trước ngày hiện tại.
                const string sql = @"
INSERT TONKHO(MaSP,NgayTon,SLDau,SLNhap,SLBan)
SELECT p.MaSP,@day,ISNULL(lastStock.SLDau+lastStock.SLNhap-lastStock.SLBan,0),0,0
FROM SANPHAM p
OUTER APPLY
(
    SELECT TOP 1 SLDau,SLNhap,SLBan FROM TONKHO t WITH(UPDLOCK,HOLDLOCK)
    WHERE t.MaSP=p.MaSP AND t.NgayTon<@day ORDER BY t.NgayTon DESC
) lastStock
WHERE NOT EXISTS
(
    SELECT 1 FROM TONKHO currentStock WITH(UPDLOCK,HOLDLOCK)
    WHERE currentStock.MaSP=p.MaSP AND currentStock.NgayTon=@day
);";
                using (SqlCommand command = Command(connection, transaction, sql, Database.Param("@day", day.Date)))
                {
                    return command.ExecuteNonQuery();
                }
            });
        }

        public static int AddProduct(string name, DateTime day)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
            {
                throw new ArgumentException("Tên sản phẩm từ 1 đến 100 ký tự.");
            }

            return Transaction<int>(delegate (SqlConnection connection, SqlTransaction transaction)
            {
                int product;
                using (SqlCommand command = Command(connection, transaction, "INSERT SANPHAM(TenSP) OUTPUT INSERTED.MaSP VALUES(@name)", Database.Param("@name", name.Trim())))
                {
                    product = Convert.ToInt32(command.ExecuteScalar());
                }

                using (SqlCommand command = Command(connection, transaction, "INSERT TONKHO(MaSP,NgayTon,SLDau,SLNhap,SLBan) VALUES(@id,@day,0,0,0)", Database.Param("@id", product), Database.Param("@day", day.Date)))
                {
                    command.ExecuteNonQuery();
                }

                return product;
            });
        }

        public static int NewInvoice(DateTime day)
        {
            // Tồn kho phải được tạo trước mọi thao tác bán hàng.
            DataTable missing = Database.Read("QLCuaHang", "SELECT p.MaSP FROM SANPHAM p WHERE NOT EXISTS " + "(SELECT 1 FROM TONKHO t WHERE t.MaSP=p.MaSP AND t.NgayTon=@day)", Database.Param("@day", day.Date));
            if (missing.Rows.Count != 0)
            {
                throw new ArgumentException("Cần tạo tồn kho hôm nay trước khi bán hàng.");
            }

            DataTable result = Database.Read("QLCuaHang", "INSERT HOADON(NgayTao,TinhTrangThanhToan) OUTPUT INSERTED.MaHD VALUES(@day,0)", Database.Param("@day", day.Date));
            return Convert.ToInt32(result.Rows[0][0]);
        }

        public static void AddLine(int invoice, int product, int quantity, DateTime day)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Số lượng phải lớn hơn 0.");
            }

            Transaction<int>(delegate (SqlConnection connection, SqlTransaction transaction)
            {
                EnsureOpen(connection, transaction, invoice, day);
                using (SqlCommand command = Command(connection, transaction, "SELECT 1 FROM CHITIET_HOADON WITH(UPDLOCK,HOLDLOCK) WHERE MaHD=@hd AND MaSP=@sp", Database.Param("@hd", invoice), Database.Param("@sp", product)))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        throw new ArgumentException("Sản phẩm đã có trong hóa đơn, trùng khóa chi tiết.");
                    }
                }

                int stock;
                using (SqlCommand command = Command(connection, transaction, "SELECT SLDau+SLNhap-SLBan FROM TONKHO WITH(UPDLOCK,HOLDLOCK) WHERE MaSP=@sp AND NgayTon=@day", Database.Param("@sp", product), Database.Param("@day", day.Date)))
                {
                    object value = command.ExecuteScalar();
                    if (value == null)
                    {
                        throw new ArgumentException("Sản phẩm hoặc tồn kho hôm nay chưa tồn tại.");
                    }

                    stock = Convert.ToInt32(value);
                }

                // Đề yêu cầu NHỎ HƠN tồn kho, vì vậy số lượng bằng tồn cũng bị từ chối.
                if (quantity >= stock)
                {
                    throw new ArgumentException("Số lượng phải nhỏ hơn tồn còn lại " + stock + ".");
                }

                using (SqlCommand command = Command(connection, transaction, "INSERT CHITIET_HOADON(MaHD,MaSP,SoLuong) VALUES(@hd,@sp,@quantity); " + "UPDATE TONKHO SET SLBan=SLBan+@quantity WHERE MaSP=@sp AND NgayTon=@day;", Database.Param("@hd", invoice), Database.Param("@sp", product), Database.Param("@quantity", quantity), Database.Param("@day", day.Date)))
                {
                    command.ExecuteNonQuery();
                }

                return 1;
            });
        }

        private static void EnsureOpen(SqlConnection connection, SqlTransaction transaction, int invoice, DateTime day)
        {
            using (SqlCommand command = Command(connection, transaction, "SELECT TinhTrangThanhToan,NgayTao FROM HOADON WITH(UPDLOCK,HOLDLOCK) WHERE MaHD=@id", Database.Param("@id", invoice)))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (!reader.Read())
                {
                    throw new ArgumentException("Hóa đơn chưa tồn tại.");
                }

                if (reader.GetBoolean(0) || reader.GetDateTime(1).Date != day.Date)
                {
                    throw new ArgumentException("Hóa đơn đã thanh toán hoặc không thuộc ngày hôm nay.");
                }
            }
        }

        public static void Pay(int invoice, DateTime day)
        {
            Transaction<int>(delegate (SqlConnection connection, SqlTransaction transaction)
            {
                EnsureOpen(connection, transaction, invoice, day);
                using (SqlCommand command = Command(connection, transaction, "SELECT COUNT(*) FROM CHITIET_HOADON WHERE MaHD=@id", Database.Param("@id", invoice)))
                {
                    if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    {
                        throw new ArgumentException("Chưa có sản phẩm để thanh toán.");
                    }
                }

                using (SqlCommand command = Command(connection, transaction, "UPDATE HOADON SET TinhTrangThanhToan=1 WHERE MaHD=@id", Database.Param("@id", invoice)))
                {
                    return command.ExecuteNonQuery();
                }
            });
        }

        public static void Cancel(int invoice, DateTime day)
        {
            Transaction<int>(delegate (SqlConnection connection, SqlTransaction transaction)
            {
                EnsureOpen(connection, transaction, invoice, day);
                // Hoàn lại lượng đã giữ ở tồn kho rồi xóa chi tiết và hóa đơn trong cùng giao dịch.
                using (SqlCommand command = Command(connection, transaction, @"
UPDATE t SET SLBan=t.SLBan-d.SoLuong
FROM TONKHO t JOIN CHITIET_HOADON d ON d.MaSP=t.MaSP
WHERE d.MaHD=@id AND t.NgayTon=@day;
DELETE CHITIET_HOADON WHERE MaHD=@id;
DELETE HOADON WHERE MaHD=@id;", Database.Param("@id", invoice), Database.Param("@day", day.Date)))
                {
                    return command.ExecuteNonQuery();
                }
            });
        }

        public static DataTable Stock(DateTime day)
        {
            return Database.Read("QLCuaHang", @"
SELECT p.MaSP,p.TenSP,t.NgayTon,t.SLDau,t.SLNhap,t.SLBan,
       t.SLDau+t.SLNhap-t.SLBan AS ConLai
FROM TONKHO t JOIN SANPHAM p ON p.MaSP=t.MaSP
WHERE t.NgayTon=@day ORDER BY p.MaSP", Database.Param("@day", day.Date));
        }
    }
}
