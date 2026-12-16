using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.Content;
using DataModel.Model.Content;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Content;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;

namespace Edutronix.Repositry.Classes.Content
{
    public class Subject : ISubject
    {
        private readonly ApplicationDbContext _db;
        private readonly IConnectionMultiplexer _redis;

        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public Subject(ApplicationDbContext db, IConnectionMultiplexer redis)
        {
            _db = db;
            _redis = redis;
        }

        public async Task<DataReturn> allSubjects()
        {
            var _data = new DataReturn();
            try
            {
                var db = _redis.GetDatabase();
                var cacheKey = "all-subjects-list";

                var cached = await db.StringGetAsync(cacheKey);
                if (!cached.IsNullOrEmpty)
                {
                    _data.IsSuccess = true;
                    _data.Message = "Subjects List. From Cache";
                    _data.Result = JsonSerializer.Deserialize<object>(cached.ToString());
                    return _data;
                }

                var subjects = await _db.subject_Masters
                .Include(s => s.Classes)
                .Include(s => s.Levels)
                .Include(s => s.Videos)
                .Select(s => new
                {
                    s.SubjectId,
                    s.SubjectName,
                    s.GroupName,
                    s.Image,
                    s.Path,
                    Classes = s.Classes.Select(c => new { c.CLASS_ID, c.ClassName }),
                    Levels = s.Levels.Select(l => new { l.LEVEL_ID, l.LevelName }),
                    Videos = s.Videos.Select(v => new { v.VideoId, v.Title })
                })
                .ToListAsync();

                if (subjects == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Subjects Not Found";
                    _data.Result = null;
                    return _data;
                }
                await db.StringSetAsync(cacheKey, JsonSerializer.Serialize(subjects), TimeSpan.FromHours(24));
                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = subjects;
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

        public async Task<DataReturn> subjectByCls(int id)
        {
            var _data = new DataReturn();
            try
            {
                var subject = await _db.subject_Masters.Where(v => v.Classes.Any(c => c.CLASS_ID == id))
                .Include(v => v.Classes)
                .Include(v => v.Levels)
                .Include(v => v.Videos)
                .Select(v => new
                {
                    v.SubjectId,
                    v.SubjectName,
                    v.GroupName,
                    Image = "/" + v.Image,
                    Path = "/" + v.Path,
                })
                .ToListAsync();

                if (subject == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Subject Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = subject;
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

        public async Task<DataReturn> subjectByStudent(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var subject = await (from stud in _db.student_Masters
                                     join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into stud_class
                                     from c in stud_class.DefaultIfEmpty()
                                     where stud.LOGIN_ID == id
                                     from sid in _db.subject_Masters
                                     where sid.Classes.Any(cls => cls.CLASS_ID == c.CLASS_ID)
                                     select new
                                     {
                                         sid.SubjectId,
                                         sid.SubjectName,
                                         sid.GroupName,
                                         Image = "/" + sid.Image,
                                         Path = "/" + sid.Path,
                                     }).ToListAsync();

                if (subject == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Subject Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = subject;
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

        public async Task<DataReturn> addSubject(SubjectMasterDTO dto)
        {
            var _data = new DataReturn();
            var uid = Guid.NewGuid().ToString("n");

            var FileExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();

            var safeTitle = FileNameHelper.SafeTitle(dto.SubjectName);

            var FilePath = "Subject/" + uid + "_" + safeTitle + FileExt;

            var ImagePath = "Images/Subject/" + uid + "_" + safeTitle + ".jpg";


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
                var fullFilePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullFilePath));
                using (var stream = new FileStream(fullFilePath, FileMode.Create))
                {
                    await dto.file.CopyToAsync(stream);
                }

                var subject = new Subject_Master
                {
                    SubjectName = dto.SubjectName,
                    GroupName = "Name",
                    Image = ImagePath,
                    Path = FilePath
                };


                if (dto.ClassIds?.Any() == true)
                {
                    subject.Classes = await _db.class_Masters
                        .Where(c => dto.ClassIds.Contains(c.CLASS_ID))
                        .ToListAsync();
                }

                if (dto.LevelIds?.Any() == true)
                {
                    subject.Levels = await _db.level_Masters
                        .Where(l => dto.LevelIds.Contains(l.LEVEL_ID))
                        .ToListAsync();
                }

                if (dto.VideoIds?.Any() == true)
                {
                    subject.Videos = await _db.video_Masters
                        .Where(v => dto.VideoIds.Contains(v.VideoId))
                        .ToListAsync();
                }

                _db.subject_Masters.Add(subject);
                await _db.SaveChangesAsync();

                var db = _redis.GetDatabase();
                await db.KeyDeleteAsync("all-subjects-list");

                _data.IsSuccess = true;
                _data.Message = "Subject Created Successfully";
                _data.Result = new { SubjectId = subject.SubjectId, SubjectName = subject.SubjectName, Image = "/" + subject.Image, Video = "/" + subject.Path };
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

        public async Task<DataReturn> updtSubject(int id, SubjectMasterDTO dto)
        {
            var _data = new DataReturn();
            try
            {
                var subject = await _db.subject_Masters
                .Include(v => v.Classes)
                .Include(v => v.Levels)
                .Include(v => v.Videos)
                .FirstOrDefaultAsync(v => v.SubjectId == id);

                if (subject == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Subject Not Found.";
                    _data.Result = null;
                    return _data;
                }

                if (dto.SubjectName != null)
                {
                    subject.SubjectName = dto.SubjectName;
                }

                var uid = Guid.NewGuid().ToString("n");

                if (dto.Image != null)
                {
                    var safeTitle = FileNameHelper.SafeTitle(subject.SubjectName);

                    var ImagePath = "Images/Subject/" + uid + "_" + safeTitle + ".jpg";
                    if (subject.Image != null)
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), subject.Image);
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
                    subject.Image = ImagePath;
                }

                if (dto.file != null)
                {
                    var FileExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();
                    var safeTitle2 = FileNameHelper.SafeTitle(subject.SubjectName);
                    var FilePath = "Subject/" + uid + "_" + safeTitle2 + FileExt;

                    if (subject.Path != null)
                    {
                        var oldVideoPath = Path.Combine(Directory.GetCurrentDirectory(), subject.Path);
                        if (File.Exists(oldVideoPath))
                        {
                            File.Delete(oldVideoPath);
                        }
                    }
                    var fullFilePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath);
                    Directory.CreateDirectory(Path.GetDirectoryName(fullFilePath));
                    using (var stream = new FileStream(fullFilePath, FileMode.Create))
                    {
                        await dto.file.CopyToAsync(stream);
                    }
                    subject.Path = FilePath;
                }

                subject.GroupName = "Name";

                subject.Classes.Clear();
                // Attach Classes
                if (dto.ClassIds?.Any() == true)
                {
                    subject.Classes = await _db.class_Masters
                        .Where(c => dto.ClassIds.Contains(c.CLASS_ID))
                        .ToListAsync();
                }

                subject.Levels.Clear();
                if (dto.LevelIds?.Any() == true)
                {
                    subject.Levels = await _db.level_Masters
                        .Where(l => dto.LevelIds.Contains(l.LEVEL_ID))
                        .ToListAsync();
                }

                subject.Videos.Clear();
                if (dto.VideoIds?.Any() == true)
                {
                    subject.Videos = await _db.video_Masters
                        .Where(v => dto.VideoIds.Contains(v.VideoId))
                        .ToListAsync();
                }

                await _db.SaveChangesAsync();


                _data.IsSuccess = true;
                _data.Message = "Subject Updated Successfully";
                _data.Result = new { SubjectId = subject.SubjectId, SubjectName = subject.SubjectName, Image = "/" + subject.Image, Video = "/" + subject.Path };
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

        public async Task<DataReturn> deleteSubject(int id)
        {
            var _data = new DataReturn();
            try
            {
                var subject = await _db.subject_Masters.FindAsync(id);

                if (subject == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Subject Not Found.";
                    _data.Result = null;
                    return _data;
                }
                _db.subject_Masters.Remove(subject);
                await _db.SaveChangesAsync();

                var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), subject.Image);
                if (File.Exists(oldImagePath))
                {
                    File.Delete(oldImagePath);
                }

                var oldVideoPath = Path.Combine(Directory.GetCurrentDirectory(), subject.Path);
                if (File.Exists(oldVideoPath))
                {
                    File.Delete(oldVideoPath);
                }

                _data.IsSuccess = true;
                _data.Message = "Subject Deleted Successfully";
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
