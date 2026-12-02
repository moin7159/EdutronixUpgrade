using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.Content;
using DataModel.Model.Content;
using DataModel.Model.User;
using DataModel.Model.VRDevice;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Content;
using Microsoft.EntityFrameworkCore;

namespace Edutronix.Repositry.Classes.Content
{
    public class Video : IVideo
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public Video(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DataReturn> allVideos()
        {
            var _data = new DataReturn();
            try
            {
                var videos = await _db.video_Masters
                .Include(v => v.Classes)
                .Include(v => v.Subjects)
                .Select(v => new
                {
                    v.VideoId,
                    v.Title,
                    v.GroupName,
                    Image = "/" + v.Image,
                    Path = "/" + v.Path,
                    Classes = v.Classes.Select(c => new { c.CLASS_ID, c.ClassName }),
                    Subjects = v.Subjects.Select(s => new { s.SubjectId, s.SubjectName })
                })
                .ToListAsync();

                if (videos == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Videos Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = videos;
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
        public async Task<DataReturn> videoByCls(int id)
        {
            var _data = new DataReturn();
            try
            {
                var video = await _db.video_Masters.Where(v => v.Classes.Any(c => c.CLASS_ID == id))
                .Include(v => v.Classes)
                .Include(v => v.Subjects)
                .Select(v => new
                {
                    v.VideoId,
                    v.Title,
                    v.GroupName,
                    Image = "/" + v.Image,
                    Path = "/" + v.Path,
                })
                .ToListAsync();

                if (video == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Videos Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = video;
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
        public async Task<DataReturn> videoByStudent(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var video = await (from stud in _db.student_Masters
                                   join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into stud_class
                                   from c in stud_class.DefaultIfEmpty()
                                   where stud.LOGIN_ID == id
                                   from vid in _db.video_Masters
                                   where vid.Classes.Any(cls => cls.CLASS_ID == c.CLASS_ID)
                                   select new
                                   {
                                       vid.VideoId,
                                       vid.Title,
                                       vid.GroupName,
                                       Image = "/" + vid.Image,
                                       Path = "/" + vid.Path,
                                   }).ToListAsync();

                if (video == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Videos Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = video;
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
        public async Task<DataReturn> addVideo(VideoMasterDTO dto)
        {
            var _data = new DataReturn();
            var uid = Guid.NewGuid().ToString("n");

            var VidExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();

            var safeTitle = FileNameHelper.SafeTitle(dto.Title);

            var VideoPath = "Videos/" + uid + "_" + safeTitle + VidExt;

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
                var fullVideoPath = Path.Combine(Directory.GetCurrentDirectory(), VideoPath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullVideoPath));
                using (var stream = new FileStream(fullVideoPath, FileMode.Create))
                {
                    await dto.file.CopyToAsync(stream);
                }

                var vrContent = new VRContent
                {
                    Title = dto.Title,
                    GroupName = "Name",
                    TestSerise = "Default",
                    Description = dto.Description,
                    Image = ImagePath,
                    Path = VideoPath,
                    Status = "ACTIVE",
                    TypeId = dto.TypeId
                };
                var video = new Video_Master
                {
                    Title = dto.Title,
                    GroupName = "Name",
                    Image = ImagePath,
                    Path = VideoPath,

                };

                // Attach Classes
                if (dto.ClassIds?.Any() == true)
                {
                    var Classes = await _db.class_Masters
                        .Where(c => dto.ClassIds.Contains(c.CLASS_ID))
                        .ToListAsync();
                    video.Classes = Classes;
                    vrContent.Classes = Classes;
                }

                // Attach Subjects
                if (dto.SubjectIds?.Any() == true)
                {
                    var Subjects = await _db.subject_Masters
                        .Where(s => dto.SubjectIds.Contains(s.SubjectId))
                        .ToListAsync();
                    video.Subjects = Subjects;
                    vrContent.Subjects = Subjects;
                }

                _db.VRContents.Add(vrContent);
                await _db.SaveChangesAsync();
                video.VRContentId = vrContent.VRContentId;

                _db.video_Masters.Add(video);
                await _db.SaveChangesAsync();


                _data.IsSuccess = true;
                _data.Message = "Video Uploaded Successfully";
                _data.Result = new { Image = "/" + video.Image, Video = "/" + video.Path };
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
        public async Task<DataReturn> updtVideo(int id, VideoMasterDTO dto)
        {
            var _data = new DataReturn();
            try
            {
                var video = await _db.video_Masters
                .Include(v => v.Classes)
                .Include(v => v.Subjects)
                .FirstOrDefaultAsync(v => v.VideoId == id);

                if (video == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Video Not Found.";
                    _data.Result = null;
                    return _data;
                }
                var vrContent = await _db.VRContents
                .Include(v => v.Classes)
                .Include(v => v.Subjects)
                .FirstOrDefaultAsync(v => v.VRContentId == video.VRContentId);
                if (dto.Title != null)
                {
                    video.Title = dto.Title;
                    vrContent.Title = dto.Title;
                }
                if (dto.Description != null)
                {
                    vrContent.Description = dto.Description;
                }

                var uid = Guid.NewGuid().ToString("n");

                if (dto.Image != null)
                {
                    var safeTitle = FileNameHelper.SafeTitle(video.Title);
                    var ImagePath = "Images/Video/" + uid + "_" + safeTitle + ".jpg";
                    if (video.Image != null)
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), video.Image);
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
                    video.Image = ImagePath;
                    vrContent.Image = ImagePath;
                }

                if (dto.file != null)
                {
                    var VidExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();
                    var safeTitle2 = FileNameHelper.SafeTitle(video.Title);
                    var VideoPath = "Videos/" + uid + "_" + safeTitle2 + VidExt;

                    if (video.Path != null)
                    {
                        var oldVideoPath = Path.Combine(Directory.GetCurrentDirectory(), video.Path);
                        if (File.Exists(oldVideoPath))
                        {
                            File.Delete(oldVideoPath);
                        }
                    }
                    var fullVideoPath = Path.Combine(Directory.GetCurrentDirectory(), VideoPath);
                    Directory.CreateDirectory(Path.GetDirectoryName(fullVideoPath));
                    using (var stream = new FileStream(fullVideoPath, FileMode.Create))
                    {
                        await dto.file.CopyToAsync(stream);
                    }
                    video.Path = VideoPath;
                    vrContent.Path = VideoPath;
                }

                video.GroupName = "Name";
                vrContent.GroupName = "Name";
                vrContent.TestSerise = "Default";

                video.Classes.Clear();
                vrContent.Classes.Clear();
                // Attach Classes
                if (dto.ClassIds?.Any() == true)
                {
                    var Classes = await _db.class_Masters
                        .Where(c => dto.ClassIds.Contains(c.CLASS_ID))
                        .ToListAsync();
                    video.Classes = Classes;
                    vrContent.Classes = Classes;

                }

                // Attach Subjects
                video.Subjects.Clear();
                if (dto.SubjectIds?.Any() == true)
                {
                    var Subjects = await _db.subject_Masters
                        .Where(s => dto.SubjectIds.Contains(s.SubjectId))
                        .ToListAsync();
                    video.Subjects = Subjects;
                    vrContent.Subjects = Subjects;
                }
                await _db.SaveChangesAsync();


                _data.IsSuccess = true;
                _data.Message = "Video Updated Successfully";
                _data.Result = new { Image = "/" + video.Image, Video = "/" + video.Path };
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
        public async Task<DataReturn> deleteVideo(int id)
        {
            var _data = new DataReturn();
            try
            {
                var video = await _db.video_Masters.FindAsync(id);

                if (video == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Video Not Found.";
                    _data.Result = null;
                    return _data;
                }
                var vRContent = await _db.VRContents.FindAsync(video.VRContentId);
                _db.video_Masters.Remove(video);
                _db.VRContents.Remove(vRContent);
                await _db.SaveChangesAsync();

                var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), video.Image);
                if (File.Exists(oldImagePath))
                {
                    File.Delete(oldImagePath);
                }

                var oldVideoPath = Path.Combine(Directory.GetCurrentDirectory(), video.Path);
                if (File.Exists(oldVideoPath))
                {
                    File.Delete(oldVideoPath);
                }

                _data.IsSuccess = true;
                _data.Message = "Video Deleted Successfully";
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
