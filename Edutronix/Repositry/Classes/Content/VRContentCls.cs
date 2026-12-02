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
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public VRContentCls(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DataReturn> allContent()
        {
            var _data = new DataReturn();
            try
            {
                var content = await _db.VRContents.Select(cont => new
                {
                    cont.VRContentId,
                    cont.Title,
                    cont.TestSerise,
                    cont.GroupName,
                    cont.Description,
                    cont.TypeId,
                    Type = _db.contentTypeLists.Where(ct => ct.ContentType_ID == cont.TypeId)
                            .Select(ct => ct.ContentType).FirstOrDefault(),
                    Image = "/" + cont.Image,
                    Path = "/" + cont.Path,

                    // EF Core automatically navigates the Many-to-Many relationship here!
                    Classes = cont.Classes.Select(c => new
                    {
                        c.CLASS_ID,
                        c.ClassName
                    }).ToList(),

                    Subjects = cont.Subjects.Select(s => new
                    {
                        s.SubjectId,
                        s.SubjectName
                    }).ToList()
                }).ToListAsync();


                if (content == null || !content.Any())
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
            var _data = new DataReturn();
            try
            {

                var content = await _db.VRContents.Include(v => v.Classes)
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


                if (content == null || !content.Any())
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
            var _data = new DataReturn();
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
                        Type = _db.contentTypeLists.Where(ct => ct.ContentType_ID == cont.TypeId)
                                .Select(ct => ct.ContentType).FirstOrDefault(),
                        Image = "/" + cont.Image,
                        Path = "/" + cont.Path,

                        Classes = cont.Classes.Select(c => new
                        {
                            c.CLASS_ID,
                            c.ClassName
                        }).ToList(),

                        Subjects = cont.Subjects.Select(s => new
                        {
                            s.SubjectId,
                            s.SubjectName
                        }).ToList()
                    }
                ).ToListAsync();

                if (content == null || !content.Any())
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
            var _data = new DataReturn();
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
            var safeTitle = FileNameHelper.SafeTitle(dto.Title);

            var ImagePath = "Images/Video/" + uid + "_" + safeTitle + ".jpg";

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
            var _data = new DataReturn();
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
                    var safeTitle = FileNameHelper.SafeTitle(vrContent.Title);
                    var ImagePath = "Images/Video/" + uid + "_" + safeTitle + ".jpg";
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
            var _data = new DataReturn();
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
