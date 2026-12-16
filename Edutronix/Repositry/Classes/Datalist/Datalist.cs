using DataAccess.MSSQL_Data;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Datalist;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;

namespace Edutronix.Repositry.Classes.Datalist
{
    public class Datalist : IDatalist
    {
        private readonly ApplicationDbContext _db;
        private readonly IConnectionMultiplexer _redis;
        public Datalist(ApplicationDbContext db, IConnectionMultiplexer redis)
        {
            _db = db;
            _redis = redis;
        }
        public async Task<DataReturn> stateList()
        {
            var _data = new DataReturn();
            try
            {
                var db = _redis.GetDatabase();
                var cacheKey = "state-list";

                var cached = await db.StringGetAsync(cacheKey);
                if (!cached.IsNullOrEmpty)
                {
                    _data.IsSuccess = true;
                    _data.Message = "State List. From Cache";
                    _data.Result = JsonSerializer.Deserialize<object>(cached.ToString());
                    return _data;
                }

                var stateFromDb = await _db.stateLists.AsNoTracking().OrderBy(m => m.StateName).ToListAsync();
                await db.StringSetAsync(cacheKey, JsonSerializer.Serialize(stateFromDb), TimeSpan.FromHours(24));
                _data.IsSuccess = true;
                _data.Message = "State / UT List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> countryList()
        {
            var _data = new DataReturn();
            try
            {
                var db = _redis.GetDatabase();
                var cacheKey = "country-list";

                var cached = await db.StringGetAsync(cacheKey);
                if (!cached.IsNullOrEmpty)
                {
                    _data.IsSuccess = true;
                    _data.Message = "Country List. From Cache";
                    _data.Result = JsonSerializer.Deserialize<object>(cached.ToString());
                    return _data;
                }

                var stateFromDb = await _db.nationLists.OrderBy(m => m.NATION_ID).ToListAsync();

                await db.StringSetAsync(cacheKey, JsonSerializer.Serialize(stateFromDb), TimeSpan.FromHours(24));

                _data.IsSuccess = true;
                _data.Message = "Country List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> castList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.castCategoryLists.OrderBy(m => m.CAST_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Cast Catagory List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> genderList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.genderLists.OrderBy(m => m.GENDER_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Gender List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> governmentIDList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.govtIDLists.OrderBy(m => m.GOVT_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Government ID List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> bloodGroupIDList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.bloodGroupLists.OrderBy(m => m.BG_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Blood Group ID List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> occupationsList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.occupationLists.OrderBy(m => m.OCCUOATION_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Occupations List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> professionList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.professionLists.OrderBy(m => m.Profession).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Profession List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> qualificationList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.qualificationLists.OrderBy(m => m.QUALI_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Qualification List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> religionList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.religionLists.OrderBy(m => m.RELIGION_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Religion List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> contentTypeList()
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.contentTypeLists.OrderBy(m => m.ContentType_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Content Type List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> statusList(int level)
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.statusLists.Where(m => m.Level >= level).OrderBy(m => m.STATUS_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Status List.";
                _data.Result = stateFromDb;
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
        public async Task<DataReturn> designationList(int level)
        {
            var _data = new DataReturn();
            try
            {
                var stateFromDb = await _db.designationLists.Where(m => m.Level >= level).OrderBy(m => m.DESIGNATION_ID).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Designation List.";
                _data.Result = stateFromDb;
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
