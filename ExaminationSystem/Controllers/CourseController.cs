using AutoMapper;
using ExaminationSystem.DTOs.CourseDTOs;
using ExaminationSystem.Models.Enums;
using ExaminationSystem.Services.Abstract;
using ExaminationSystem.ViewModels;
using ExaminationSystem.ViewModels.Course;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _service;
        private readonly IMapper _mapper;

        public CourseController(ICourseService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        // GET: Course/GetAll
        [HttpGet]
        public async Task<ResponseViewModel<IEnumerable<CourseReadVm>>> GetAll()
        {
            var dtos = await _service.GetAllAsync();
            var vms = _mapper.Map<IEnumerable<CourseReadVm>>(dtos);

            // هنا اعتبرت إن مفيش كورسات مش "خطأ" HTTP، فخليتها 200
            if (!vms.Any())
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return ResponseViewModel<IEnumerable<CourseReadVm>>
                    .Fail("No courses found.", ErrorCode.CourseNotFound, vms);
            }

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<IEnumerable<CourseReadVm>>
                .Success(vms, "Courses retrieved successfully.");
        }

        // GET: Course/GetById/5
        [HttpGet("{id:int}")]
        public async Task<ResponseViewModel<CourseReadVm>> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto is null)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return ResponseViewModel<CourseReadVm>
                    .Fail("Course not found.", ErrorCode.CourseNotFound);
            }

            var vm = _mapper.Map<CourseReadVm>(dto);

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<CourseReadVm>
                .Success(vm, "Course retrieved successfully.");
        }

        // POST: Course/Create
        [HttpPost]
        public async Task<ResponseViewModel<int>> Create([FromBody] CourseCreateVm vm)
        {
            if (!ModelState.IsValid)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ResponseViewModel<int>
                    .Fail("Validation error.", ErrorCode.InvalidCouseID);
            }

            var dto = _mapper.Map<CourseCreateDto>(vm);
            var newId = await _service.CreateAsync(dto);

            Response.StatusCode = StatusCodes.Status201Created;
            return ResponseViewModel<int>
                .Success(newId, "Course created successfully.");
        }

        // PUT: Course/Update/5
        [HttpPut("{id:int}")]
        public async Task<ResponseViewModel<object>> Update(int id, [FromBody] CourseUpdateVm vm)
        {
            if (id != vm.Id)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ResponseViewModel<object>
                    .Fail("Id mismatch.", ErrorCode.InvalidCouseID);
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ResponseViewModel<object>
                    .Fail("Validation error.", ErrorCode.InvalidCouseID);
            }

            var dto = _mapper.Map<CourseUpdateDto>(vm);
            var success = await _service.UpdateAsync(dto);

            if (!success)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return ResponseViewModel<object>
                    .Fail("Course not found.", ErrorCode.CourseNotFound);
            }

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<object>
                .Success(null!, "Course updated successfully.");
        }

        // DELETE: Course/Delete/5
        [HttpDelete("{id:int}")]
        public async Task<ResponseViewModel<object>> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
            {
                Response.StatusCode = StatusCodes.Status404NotFound;
                return ResponseViewModel<object>
                    .Fail("Course not found.", ErrorCode.CourseNotFound);
            }

            Response.StatusCode = StatusCodes.Status200OK;
            return ResponseViewModel<object>
                .Success(null!, "Course deleted successfully.");
        }
    }
}
