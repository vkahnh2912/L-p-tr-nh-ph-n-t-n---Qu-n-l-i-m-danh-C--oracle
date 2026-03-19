using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace QuanLyDiemDanh
{
    public class DatabaseHelper
    {
        // ===== CẤU HÌNH KẾT NỐI 2 CƠ SỞ =====
        public static int CurrentCoSo = 1;

        // ===== SỬA THÔNG TIN KẾT NỐI TẠI ĐÂY =====
        private static string connCS1 = "User Id=QLDD;Password=123456;Data Source=localhost:1521/XE;";
        private static string connCS2 = "User Id=QLDD2;Password=123456;Data Source=localhost:1521/XE;";
        // Nếu CS2 khác server: "User Id=QLDD_CS2;Password=QLDD_CS2;Data Source=192.168.1.100:1521/XE;"

        public static string CoSoName => CurrentCoSo == 1 ? "Co So 1 - Toa Nha A" : "Co So 2 - Tu Son";
        public static string ConnectionString => CurrentCoSo == 1 ? connCS1 : connCS2;

        public static OracleConnection GetConnection() => new OracleConnection(ConnectionString);

        public static bool TestConnection()
        {
            try { using (var c = GetConnection()) { c.Open(); return true; } }
            catch { return false; }
        }

        public static DataTable ExecuteQuery(string sql, OracleParameter[] parameters = null)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new OracleCommand(sql, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        using (var adapter = new OracleDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Loi truy van: " + ex.Message); }
            return dt;
        }

        public static int ExecuteNonQuery(string sql, OracleParameter[] parameters = null)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new OracleCommand(sql, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Loi thuc thi: " + ex.Message); }
        }

        public static void CreateTablesIfNotExists()
        {
            string[] sqls = {
                @"BEGIN EXECUTE IMMEDIATE 'CREATE TABLE KHOA (MA_KHOA VARCHAR2(10) PRIMARY KEY, TEN_KHOA VARCHAR2(100) NOT NULL, MO_TA VARCHAR2(500), NGAY_TAO DATE DEFAULT SYSDATE)'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE TABLE LOP (MA_LOP VARCHAR2(10) PRIMARY KEY, TEN_LOP VARCHAR2(100) NOT NULL, MA_KHOA VARCHAR2(10), NIEN_KHOA VARCHAR2(20), SI_SO NUMBER(3) DEFAULT 0, NGAY_TAO DATE DEFAULT SYSDATE)'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE TABLE SINH_VIEN (MA_SV VARCHAR2(15) PRIMARY KEY, HO_TEN VARCHAR2(100) NOT NULL, NGAY_SINH DATE, GIOI_TINH VARCHAR2(5), DIA_CHI VARCHAR2(200), EMAIL VARCHAR2(100), SDT VARCHAR2(15), MA_LOP VARCHAR2(10), TRANG_THAI NUMBER(1) DEFAULT 1, NGAY_TAO DATE DEFAULT SYSDATE)'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE TABLE MON_HOC (MA_MON VARCHAR2(10) PRIMARY KEY, TEN_MON VARCHAR2(150) NOT NULL, SO_TIN_CHI NUMBER(2), MA_KHOA VARCHAR2(10), MO_TA VARCHAR2(500), NGAY_TAO DATE DEFAULT SYSDATE)'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE TABLE GIAO_VIEN (MA_GV VARCHAR2(10) PRIMARY KEY, HO_TEN VARCHAR2(100) NOT NULL, EMAIL VARCHAR2(100), SDT VARCHAR2(15), MA_KHOA VARCHAR2(10), NGAY_TAO DATE DEFAULT SYSDATE)'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE SEQUENCE SEQ_LICH_HOC START WITH 1 INCREMENT BY 1'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE TABLE LICH_HOC (MA_LICH NUMBER PRIMARY KEY, MA_MON VARCHAR2(10), MA_LOP VARCHAR2(10), MA_GV VARCHAR2(10), NGAY_HOC DATE NOT NULL, GIO_BAT_DAU VARCHAR2(10), GIO_KET_THUC VARCHAR2(10), PHONG_HOC VARCHAR2(20), NGAY_TAO DATE DEFAULT SYSDATE)'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE SEQUENCE SEQ_DIEM_DANH START WITH 1 INCREMENT BY 1'; EXCEPTION WHEN OTHERS THEN NULL; END;",
                @"BEGIN EXECUTE IMMEDIATE 'CREATE TABLE DIEM_DANH (MA_DD NUMBER PRIMARY KEY, MA_LICH NUMBER, MA_SV VARCHAR2(15), TRANG_THAI VARCHAR2(20), GHI_CHU VARCHAR2(300), THOI_GIAN_DD DATE DEFAULT SYSDATE, NGAY_TAO DATE DEFAULT SYSDATE)'; EXCEPTION WHEN OTHERS THEN NULL; END;"
            };
            using (var conn = GetConnection())
            {
                conn.Open();
                foreach (var sql in sqls)
                    using (var cmd = new OracleCommand(sql, conn))
                        cmd.ExecuteNonQuery();
            }
        }
    }
}