using QuanLyCongViecAzure.Models;

namespace QuanLyCongViecAzure.Services
{
    public class CongViecService
    {
        private static List<CongViec> _dsCongViec = new List<CongViec>();
        private static int _id = 1;

        public List<CongViec> LayTatCa() => _dsCongViec;

        public void Them(string ten)
        {
            _dsCongViec.Add(new CongViec { Id = _id++, Ten = ten, DaHoanThanh = false });
        }

        public void DoiTrangThai(int id)
        {
            var cv = _dsCongViec.FirstOrDefault(x => x.Id == id);
            if (cv != null) cv.DaHoanThanh = !cv.DaHoanThanh;
        }

        public void Xoa(int id)
        {
            var cv = _dsCongViec.FirstOrDefault(x => x.Id == id);
            if (cv != null) _dsCongViec.Remove(cv);
        }
    }
}
