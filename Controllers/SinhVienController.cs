using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using KTHP_1.Models;

namespace KTHP_1.Controllers
{
    public class SinhVienController : ApiController
    {
        QLSVEntities db = new QLSVEntities();
        [HttpGet]
        [Route("api/getall")]
        public IEnumerable<SinhVien> getall()
        {
            return db.SinhViens;
        }
        [HttpGet]
        [Route("api/getbyclass/{class_name}")]
        public IEnumerable<SinhVien> getbyclass(string class_name)
        {
            return db.SinhViens.Where(x => x.Lop == class_name);
        }
        [HttpPost]
        [Route("api/post")]
        public IHttpActionResult post(SinhVien sv)
        {
            try
            {
                if (sv.DiemTB < 0 && sv.DiemTB >= 10)
                {
                    return Ok("Điểm không hợp lệ!");
                }
                var svfind = db.SinhViens.FirstOrDefault(s => s.MaSV == sv.MaSV);
                if (svfind == null)
                {
                    db.SinhViens.Add(sv);
                    db.SaveChanges();
                    return Ok("Thêm thành công!");
                }
                return Ok("Đã có mã sinh viên này! Thêm thất bại!");
            }
            catch (Exception ex)
            {
                return BadRequest("Có lỗi xảy ra!" + ex.Message);

            }
        }

        [HttpPut]
        [Route("api/put")]
        public IHttpActionResult put(SinhVien sv)
        {
            try
            {
                if (sv.DiemTB < 0 && sv.DiemTB >= 10)
                {
                    return Ok("Điểm không hợp lệ!");
                }
                var svfind = db.SinhViens.FirstOrDefault(s => s.MaSV == sv.MaSV);
                if (svfind != null)
                {
                    svfind.HoTen = sv.HoTen;
                    svfind.DiemTB = sv.DiemTB;
                    svfind.Lop = sv.Lop;
                    db.SaveChanges();
                    return Ok("Cập nhật thành công!");
                }
                return Ok("Không có mã sinh viên này! Cập nhật thất bại!");
            }
            catch (Exception ex)
            {
                return BadRequest("Có lỗi xảy ra!" + ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/delete/{id}")]
        public IHttpActionResult delete(string id)
        {
            try
            {
                var svfind = db.SinhViens.FirstOrDefault(s => s.MaSV == id);
                if (svfind != null)
                {
                    db.SinhViens.Remove(svfind);
                    db.SaveChanges();
                    return Ok("Xóa thành công!");
                }
                return Ok("Không có mã sinh viên này! Xóa thất bại!");
            }
            catch (Exception ex)
            {
                return BadRequest("Có lỗi xảy ra!" + ex.Message);
            }
        }
    }
}