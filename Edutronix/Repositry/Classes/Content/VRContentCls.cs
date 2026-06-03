using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.Content;
using DataModel.Model.User;
using DataModel.Model.VRDevice;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Content;
using Microsoft.EntityFrameworkCore;

namespace Edutronix.Repositry.Classes.Content
{
    public class VRContentCls : IVRContent
    {
        private readonly ApplicationDbContext _db;
        protected DataReturn _data;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        public VRContentCls(ApplicationDbContext db)
        {
            _db = db;
            this._data = new();
        }

        public async Task<DataReturn> allContent()
        {
            try
            {
                var content = await (from cont in _db.VRContents
                                     join cls in _db.class_Masters on cont.VRContentId equals cls.CLASS_ID into cont_cls
                                     from c in cont_cls.DefaultIfEmpty()
                                     join sub in _db.subject_Masters on cont.VRContentId equals sub.SubjectId into cont_sub
                                     from s in cont_sub.DefaultIfEmpty()
                                     join ctype in _db.contentTypeLists on cont.TypeId equals ctype.ContentType_ID into cont_ctype
                                     from ct in cont_ctype.DefaultIfEmpty()
                                     select new
                                     {
                                         cont.VRContentId,
                                         cont.Title,
                                         cont.TestSerise,
                                         cont.GroupName,
                                         cont.Description,
                                         cont.TypeId,
                                         Type = ct.ContentType,
                                         Image = "/" + cont.Image,
                                         Path = "/" + cont.Path,
                                         Classes = cont.Classes.Select(c => new { c.CLASS_ID, c.ClassName }),
                                         Subjects = cont.Subjects.Select(s => new { s.SubjectId, s.SubjectName })
                                     }).ToListAsync();



                if (content == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = content;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }
        public async Task<DataReturn> contentByCls(int id)
        {
            try
            {

                var content = await _db.VRContents.Include(v => v.Classes)
                                .Include(v => v.Subjects)
                                .Where(cont => cont.Classes.Any(cl => cl.CLASS_ID == id))
                                .Select(cont => new
                                {
                                    cont.VRContentId,
                                    cont.Title,
                                    cont.TestSerise,
                                    cont.GroupName,
                                    cont.Description,
                                    cont.TypeId,

                                    Type = _db.contentTypeLists
                                        .Where(ct => ct.ContentType_ID == cont.TypeId)
                                        .Select(ct => ct.ContentType)
                                        .FirstOrDefault(),

                                    Image = "/" + cont.Image,
                                    Path = "/" + cont.Path,

                                    Classes = cont.Classes.Select(c => new
                                    {
                                        c.CLASS_ID,
                                        c.ClassName
                                    }),

                                    Subjects = cont.Subjects.Select(s => new
                                    {
                                        s.SubjectId,
                                        s.SubjectName
                                    })
                                })
                                .ToListAsync();


                if (content == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = content;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }
        public async Task<DataReturn> contentByStudent(Guid id)
        {
            try
            {
                var content = await (
                    from stud in _db.student_Masters

                    where stud.LOGIN_ID == id

                    from cont in _db.VRContents

                    where cont.Classes.Any(cls => cls.CLASS_ID == stud.CLASS_ID)

                    select new
                    {
                        cont.VRContentId,
                        cont.Title,
                        cont.GroupName,
                        cont.Description,
                        cont.TypeId,

                        Image = "/" + cont.Image,
                        Path = "/" + cont.Path,

                        Classes = cont.Classes.Select(c => new
                        {
                            c.CLASS_ID,
                            c.ClassName
                        }),

                        Subjects = cont.Subjects.Select(s => new
                        {
                            s.SubjectId,
                            s.SubjectName
                        })
                    }
                ).ToListAsync();

                if (!content.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content Not Found";
                    _data.Result = null;

                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = content;

                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error. " + ex.Message;
                _data.Result = null;

                return _data;
            }
        }
        public async Task<DataReturn> addContent(VRContentDTO dto)
        {
            var fileType = await _db.contentTypeLists.Where(ct => ct.ContentType_ID == dto.TypeId).FirstOrDefaultAsync();

            if (fileType == null)
            {
                _data.IsSuccess = false;
                _data.Message = "Invalid Content Type.";
                _data.Result = null;
                return _data;
            }

            if (fileType.IsFile)
            {
                _data.IsSuccess = false;
                _data.Message = "Add Content Using Video/Image Upload API";
                _data.Result = null;
                return _data;
            }

            var uid = Guid.NewGuid().ToString("n");
            var ImagePath = "Images/Video/" + uid + "_" + dto.Title + ".jpg";

            try
            {
                using (var ms = new MemoryStream())
                {
                    dto.Image.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    MyImage mi = new MyImage();
                    if (!mi.Compressimage(ImagePath, "", fileBytes))
                    {
                        _data.IsSuccess = false;
                        _data.Message = "Internel Server Error.";
                        _data.Result = null;
                        return _data;
                    }
                }

                var vrContent = new VRContent
                {
                    Title = dto.Title,
                    GroupName = "Name",
                    TestSerise = "Default",
                    Description = dto.Description,
                    Image = ImagePath,
                    Path = dto.Path,
                    Status = "ACTIVE",
                    TypeId = dto.TypeId
                };

                // Attach Classes
                if (dto.ClassIds?.Any() == true)
                {
                    vrContent.Classes = await _db.class_Masters
                    .Where(c => dto.ClassIds.Contains(c.CLASS_ID))
                    .ToListAsync();
                }

                // Attach Subjects
                if (dto.SubjectIds?.Any() == true)
                {
                    vrContent.Subjects = await _db.subject_Masters
                    .Where(s => dto.SubjectIds.Contains(s.SubjectId))
                    .ToListAsync();
                }

                _db.VRContents.Add(vrContent);
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Content Uploaded Successfully";
                _data.Result = new { Image = "/" + vrContent.Image, Content = "/" + vrContent.Path };
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }
        public async Task<DataReturn> updtContent(int id, VRContentDTO dto)
        {
            try
            {
                var vrContent = await _db.VRContents
                .Include(v => v.Classes)
                .Include(v => v.Subjects)
                .FirstOrDefaultAsync(v => v.VRContentId == id);

                if (vrContent == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content Not Found.";
                    _data.Result = null;
                    return _data;
                }

                if (dto.Title != null)
                {
                    vrContent.Title = dto.Title;
                }
                if (dto.Description != null)
                {
                    vrContent.Description = dto.Description;
                }
                if (dto.Path != null)
                {
                    vrContent.Path = dto.Path;
                }

                var uid = Guid.NewGuid().ToString("n");

                if (dto.Image != null)
                {
                    var ImagePath = "Images/Video/" + uid + "_" + vrContent.Title + ".jpg";
                    if (vrContent.Image != null)
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), vrContent.Image);
                        if (File.Exists(oldImagePath))
                        {
                            File.Delete(oldImagePath);
                        }
                    }
                    using (var ms = new MemoryStream())
                    {
                        dto.Image.CopyTo(ms);
                        var fileBytes = ms.ToArray();
                        MyImage mi = new MyImage();
                        if (!mi.Compressimage(ImagePath, "", fileBytes))
                        {
                            _data.IsSuccess = false;
                            _data.Message = "Internel Server Error.";
                            _data.Result = null;
                            return _data;
                        }
                    }
                    vrContent.Image = ImagePath;
                }
                vrContent.GroupName = "Name";
                vrContent.TestSerise = "Default";

                vrContent.Classes.Clear();
                // Attach Classes
                if (dto.ClassIds?.Any() == true)
                {
                    vrContent.Classes = await _db.class_Masters
                        .Where(c => dto.ClassIds.Contains(c.CLASS_ID))
                        .ToListAsync();
                }

                // Attach Subjects
                vrContent.Subjects.Clear();
                if (dto.SubjectIds?.Any() == true)
                {
                    vrContent.Subjects = await _db.subject_Masters
                        .Where(s => dto.SubjectIds.Contains(s.SubjectId))
                        .ToListAsync();
                }
                await _db.SaveChangesAsync();


                _data.IsSuccess = true;
                _data.Message = "Video Updated Successfully";
                _data.Result = new { Image = "/" + vrContent.Image, Content = "/" + vrContent.Path };
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }
        public async Task<DataReturn> deleteContent(int id)
        {
            try
            {
                var vrContent = await _db.VRContents.FindAsync(id);

                if (vrContent == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content Not Found.";
                    _data.Result = null;
                    return _data;
                }
                _db.VRContents.Remove(vrContent);
                await _db.SaveChangesAsync();

                var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), vrContent.Image);
                if (File.Exists(oldImagePath))
                {
                    File.Delete(oldImagePath);
                }


                _data.IsSuccess = true;
                _data.Message = "Content Deleted Successfully";
                _data.Result = null;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }
    }
}
